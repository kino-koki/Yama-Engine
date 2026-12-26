# API 参考 · VFX

> 源码目录 `VFX` 下 11 个 C# 文件、177 个类型声明、1509 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 11 |
| 类型声明 | 177 |
| 公开/受保护成员 | 1509 |
| 带 XML/行注释的类型 | 170 |
| 源码行数（含注释与空行） | 9470 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.VFX` — 177 个类型

## 类型与成员

### 源文件 `YamaEngine/VFX/BeamTrailSystem.cs`

该文件 857 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.VFX.BeamAnimationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>光束动画模式。</summary>

#### `YamaEngine.VFX.BeamBendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>光束弯曲模式。</summary>

#### `YamaEngine.VFX.BeamComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：40
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 光束组件。定义单个光束的视觉属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 46 |  |
| `bool IsEnabled` | 47 |  |
| `bool IsVisible` | 48 |  |
| `Vector3 StartPosition` | 51 |  |
| `Vector3 EndPosition` | 52 |  |
| `TransformSpace StartSpace` | 53 |  |
| `TransformSpace EndSpace` | 54 |  |
| `float Width` | 57 |  |
| `float WidthStart` | 58 |  |
| `float WidthEnd` | 59 |  |
| `Vector4 Color` | 60 |  |
| `Vector4 ColorStart` | 61 |  |
| `Vector4 ColorEnd` | 62 |  |
| `string Texture` | 63 |  |
| `float TileCount` | 64 |  |
| `BeamAnimationMode AnimationMode` | 67 |  |
| `float AnimationSpeed` | 68 |  |
| `float AnimationPhase` | 69 |  |
| `BeamBendMode BendMode` | 73 |  |
| `float BendAmount` | 74 |  |
| `float BendFrequency` | 75 |  |
| `float BendSeed` | 76 |  |
| `float NoiseStrength` | 79 |  |
| `float NoiseFrequency` | 80 |  |
| `float NoiseSpeed` | 81 |  |
| `float FadeInDuration` | 84 |  |
| `float FadeOutDuration` | 85 |  |
| `float Lifetime` | 86 |  |
| `bool CastShadows` | 90 |  |
| `bool ReceiveShadows` | 91 |  |
| `bool AffectDynamic` | 92 |  |
| `bool EnableCollision` | 95 |  |
| `float CollisionRadius` | 96 |  |
| `float MaxRange` | 97 |  |
| `void Update(float dt)` | 100 | summary>更新光束。</summary> |
| `float GetCurrentAlpha()` | 113 | summary>获取当前透明度。</summary> |
| `float GetAnimationOffset()` | 128 | summary>获取动画 UV 偏移。</summary> |
| `List<Vector3> GetBentPoints(int segmentCount)` | 146 | summary>获取弯曲后的中间点列表。</summary> |
| `float GetWidthAt(float t)` | 195 | summary>在指定 t 处获取宽度。</summary> |
| `Vector4 GetColorAt(float t)` | 201 | summary>在指定 t 处获取颜色。</summary> |

#### `YamaEngine.VFX.TransformSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>变换空间。</summary>

#### `YamaEngine.VFX.BeamEmitMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:225`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>光束发射模式。</summary>

#### `YamaEngine.VFX.BeamEmitter`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:235`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 光束发射器。管理光束的发射逻辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 237 |  |
| `bool IsEnabled` | 238 |  |
| `BeamEmitMode EmitMode` | 239 |  |
| `float PulseInterval` | 242 |  |
| `float PulseDuration` | 243 |  |
| `float PulseFadeIn` | 244 |  |
| `float PulseFadeOut` | 245 |  |
| `BeamComponent BeamTemplate` | 248 |  |
| `Func<Vector3> GetStartPosition` | 251 |  |
| `Func<Vector3> GetEndPosition` | 252 |  |
| `readonly List<BeamComponent> ActiveBeams = new List<BeamComponent>()` | 258 |  |
| `void Update(float dt)` | 261 | summary>更新发射器。</summary> |
| `void TriggerEvent()` | 326 | summary>触发事件光束。</summary> |

#### `YamaEngine.VFX.TrailDataExtended`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:370`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 拖尾数据。记录位置/颜色/宽度的历史轨迹。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxPoints` | 379 |  |
| `float PointLifetime` | 380 |  |
| `float UpdateInterval` | 381 |  |
| `int PointCount` | 385 |  |
| `bool IsActive` | 386 |  |
| `float WidthStart` | 389 |  |
| `float WidthEnd` | 390 |  |
| `Vector4 ColorStart` | 391 |  |
| `Vector4 ColorEnd` | 392 |  |
| `float WidthMultiplier` | 393 |  |
| `bool UseColorOverLife` | 394 |  |
| `bool UseWidthOverLife` | 395 |  |
| `void AddPoint(Vector3 position, Vector4 color, float width)` | 398 | summary>添加新点。</summary> |
| `void Update(float dt)` | 418 | summary>更新拖尾数据。</summary> |
| `bool ShouldAddPoint()` | 440 | summary>是否需要添加新点。</summary> |
| `void ResetUpdateTimer()` | 442 |  |
| `void Reset()` | 445 | summary>重置。</summary> |
| `void GetRibbonVertices(List<RibbonVertex> vertices, Vector3 cameraForward)` | 455 | summary>获取带状渲染顶点 (每段 4 个顶点)。</summary> |

#### `YamaEngine.VFX.RibbonVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:514`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>飘带顶点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 516 |  |
| `Vector2 UV` | 517 |  |
| `Vector4 Color` | 518 |  |
| `Vector3 Normal` | 519 |  |

#### `YamaEngine.VFX.TrailRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 拖尾渲染器。将 TrailData 渲染为带状几何体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 531 |  |
| `bool IsEnabled` | 532 |  |
| `string Material` | 533 |  |
| `string Texture` | 534 |  |
| `float WidthMultiplier` | 535 |  |
| `bool FaceCamera` | 536 |  |
| `bool WorldSpaceTrail` | 537 |  |
| `Vector4 ColorOverLifeStart` | 540 |  |
| `Vector4 ColorOverLifeEnd` | 541 |  |
| `float WidthOverLifeStart` | 542 |  |
| `float WidthOverLifeEnd` | 543 |  |
| `TrailDataExtended Trail` | 546 |  |
| `void Update(float dt, Vector3 currentPosition, Vector4 color, float width, Vector3 cameraForward)` | 550 | summary>更新拖尾 (每帧调用)。</summary> |
| `IReadOnlyList<RibbonVertex> GetRenderData(Vector3 cameraForward)` | 564 | summary>获取渲染数据。</summary> |
| `void ResetTrail()` | 571 | summary>重置拖尾。</summary> |

#### `YamaEngine.VFX.RibbonRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:584`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 飘带渲染器。多顶点宽度的平滑飘带。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 586 |  |
| `bool IsEnabled` | 587 |  |
| `string Material` | 588 |  |
| `string Texture` | 589 |  |
| `int VertexCount` | 592 |  |
| `float Width` | 593 |  |
| `float Length` | 594 |  |
| `int Segments` | 595 |  |
| `float WidthTaper` | 596 |  |
| `bool Closed` | 597 |  |
| `float WaveAmplitude` | 600 |  |
| `float WaveFrequency` | 601 |  |
| `float WaveSpeed` | 602 |  |
| `Vector4 ColorStart` | 605 |  |
| `Vector4 ColorEnd` | 606 |  |
| `void GenerateMesh(Vector3 start, Vector3 end, Vector3 up, float time)` | 612 | summary>生成飘带网格。</summary> |
| `IReadOnlyList<RibbonVertex> GetVertices()` | 688 |  |
| `IReadOnlyList<ushort> GetIndices()` | 689 |  |

#### `YamaEngine.VFX.SplineBeam`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:699`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 样条光束。沿样条曲线生成光束，支持噪声扰动和宽度变化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 701 |  |
| `bool IsEnabled` | 702 |  |
| `bool IsVisible` | 703 |  |
| `readonly List<Vector3> ControlPoints = new List<Vector3>()` | 706 |  |
| `int Segments` | 707 |  |
| `float Width` | 710 |  |
| `Vector4 Color` | 711 |  |
| `Vector4 ColorStart` | 712 |  |
| `Vector4 ColorEnd` | 713 |  |
| `string Texture` | 714 |  |
| `bool WidthOverLength` | 717 |  |
| `float WidthStart` | 718 |  |
| `float WidthEnd` | 719 |  |
| `bool PulsingWidth` | 720 |  |
| `float PulseSpeed` | 721 |  |
| `float NoiseStrength` | 724 |  |
| `float NoiseFrequency` | 725 |  |
| `float NoiseSpeed` | 726 |  |
| `float NoiseSeed` | 727 |  |
| `float ScrollSpeed` | 730 |  |
| `float AnimationTime` | 731 |  |
| `float FadeInDuration` | 734 |  |
| `float FadeOutDuration` | 735 |  |
| `float Lifetime` | 736 |  |
| `void AddControlPoint(Vector3 point)` | 740 | summary>添加控制点。</summary> |
| `Vector3 EvaluateSpline(float t)` | 746 | summary>Catmull-Rom 样条插值。</summary> |
| `List<BeamPoint> GetBeamPoints()` | 778 | summary>获取光束点列表 (含噪声扰动)。</summary> |
| `void Update(float dt)` | 820 | summary>更新。</summary> |

#### `YamaEngine.VFX.BeamPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:837`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>光束点数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 839 |  |
| `float Width` | 840 |  |
| `Vector4 Color` | 841 |  |
| `Vector2 UV` | 842 |  |

#### `YamaEngine.VFX.MathHelperExt`

- 类别：`internal static class`
- 声明位置：`YamaEngine/VFX/BeamTrailSystem.cs:850`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>数学辅助 (如已在 ParticleSystem 中定义则忽略, 此处仅为保证编译)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Lerp(float a, float b, float t)` | 853 |  |

### 源文件 `YamaEngine/VFX/DecalSystem.cs`

该文件 425 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.VFX.DecalSortOrder`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/DecalSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>贴花渲染排序顺序。</summary>

#### `YamaEngine.VFX.DecalProjectionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/DecalSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>贴花投影类型。</summary>

#### `YamaEngine.VFX.DecalMaterial`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/DecalSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 贴花材质。支持漫射/法线/粗糙度/自发光贴花通道。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 59 |  |
| `string DiffuseTexture` | 60 |  |
| `string NormalTexture` | 61 |  |
| `string RoughnessTexture` | 62 |  |
| `string EmissiveTexture` | 63 |  |
| `string ORMTexture` | 64 |  |
| `Vector4 DiffuseColor` | 67 |  |
| `Vector3 EmissiveColor` | 68 |  |
| `float EmissiveIntensity` | 69 |  |
| `float Opacity` | 72 |  |
| `float NormalIntensity` | 73 |  |
| `float RoughnessScale` | 74 |  |
| `float MetallicScale` | 75 |  |
| `float AOIntensity` | 76 |  |
| `bool UseDitheredOpacity` | 79 |  |
| `float FadeStart` | 80 |  |
| `float FadeEnd` | 81 |  |
| `float FadePower` | 82 |  |
| `Vector2 Tiling` | 85 |  |
| `Vector2 Offset` | 86 |  |
| `float Rotation` | 87 |  |
| `bool HasNormal` | 90 | summary>是否包含法线贴图。</summary> |
| `bool HasRoughness` | 93 | summary>是否包含粗糙度贴图。</summary> |
| `bool HasEmissive` | 96 | summary>是否包含自发光贴图。</summary> |

#### `YamaEngine.VFX.DecalComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/DecalSystem.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 贴花组件。挂载到 Actor 上实现贴花投影。 / 类似 UE UDecalComponent。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 110 |  |
| `Guid Id` | 111 |  |
| `bool IsEnabled` | 112 |  |
| `bool IsVisible` | 113 |  |
| `Vector3 Position` | 116 |  |
| `Quaternion Rotation` | 117 |  |
| `Vector3 Forward` | 118 |  |
| `Vector3 Up` | 119 |  |
| `Vector3 Right` | 120 |  |
| `DecalProjectionType ProjectionType` | 123 |  |
| `DecalSortOrder SortOrder` | 124 |  |
| `Vector3 DecalSize` | 127 |  |
| `float BoxWidth` | 128 |  |
| `float BoxHeight` | 129 |  |
| `float BoxDepth` | 130 |  |
| `float SphereRadius` | 131 |  |
| `DecalMaterial Material` | 134 |  |
| `string MaterialAsset` | 135 |  |
| `float FadeScreenSize` | 138 |  |
| `float FadeStartDelay` | 139 |  |
| `float FadeDuration` | 140 |  |
| `float Lifetime` | 141 |  |
| `int SortOrderValue` | 145 |  |
| `float Priority` | 148 |  |
| `void Update(float dt)` | 151 |  |
| `float GetCurrentOpacity()` | 164 | summary>获取当前透明度 (考虑衰减)。</summary> |
| `Matrix4x4 GetProjectionMatrix()` | 192 | summary>获取投影方向矩阵。</summary> |
| `void SetDirection(Vector3 forward)` | 203 | summary>设置朝向 (投影方向)。</summary> |
| `void SetNormal(Vector3 normal)` | 213 | summary>设置朝向 (从法线)。</summary> |
| `void ResetAge()` | 219 | summary>重置年龄。</summary> |

#### `YamaEngine.VFX.DecalActor`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/DecalSystem.cs:230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 贴花 Actor。自动创建 DecalComponent。 / 类似 UE DecalActor。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActorName` | 233 |  |
| `Guid Id` | 234 |  |
| `string ActorTag` | 235 |  |
| `Vector3 Position` | 238 |  |
| `Quaternion Rotation` | 243 |  |
| `DecalComponent Decal` | 250 |  |
| `DecalActor()` | 253 | summary>创建贴花 Actor 并设置材质。</summary> |
| `DecalActor(string materialAsset, Vector3 position, Vector3 normal)` | 255 |  |
| `void Initialize()` | 263 | summary>初始化 (设置投影)。</summary> |
| `void Update(float dt)` | 270 | summary>更新。</summary> |
| `bool IsValid` | 276 | summary>是否仍然有效。</summary> |

#### `YamaEngine.VFX.DecalManager`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/DecalSystem.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>贴花池化管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxActiveDecals` | 291 |  |
| `float MaxDrawDistance` | 292 |  |
| `float CullDistance` | 293 |  |
| `bool EnableCulling` | 294 |  |
| `int ActiveCount` | 297 |  |
| `int PoolCount` | 298 |  |
| `int CulledCount` | 299 |  |
| `DecalComponent SpawnDecal(Vector3 position, Vector3 normal, Vector3 size,` | 302 | summary>生成贴花 (从池获取或新建)。</summary> |
| `void RemoveDecal(DecalComponent decal)` | 340 | summary>移除贴花。</summary> |
| `void Update(float dt, Vector3 cameraPosition)` | 350 | summary>更新所有贴花。</summary> |
| `List<DecalComponent> GetVisibleDecals()` | 389 | summary>获取可见贴花列表 (用于渲染)。</summary> |
| `void SortVisibleDecals()` | 401 | summary>按优先级排序可见贴花。</summary> |
| `void ClearAll()` | 407 | summary>清除所有贴花。</summary> |
| `void PreallocatePool(int count)` | 415 | summary>预分配池。</summary> |

### 源文件 `YamaEngine/VFX/FlowVFXRenderBridge.cs`

该文件 84 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Particles`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Rendering.ParticleRenderer = ParticleRenderer`

#### `YamaEngine.VFX.FlowVFXRenderBridge`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXRenderBridge.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / FlowVFX → 渲染桥接器。将 FlowVFXParticleSimulationReal 的粒子数据转换为 GPU 可用的格式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlowVFXRenderBridge(YamaEngine.Rendering.ParticleRenderer particleRenderer)` | 26 |  |
| `void UpdateAndRender(RHICommandList cmd, FlowVFXParticleSimulationReal simulation, in CameraData camera)` | 34 | summary> |

### 源文件 `YamaEngine/VFX/FlowVFXStackSystem.cs`

该文件 1518 行；下列 20 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.VFX.Matrix3x3`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 3x3 矩阵（Shader/PinDataType Matrix3x3 占位类型）。只保留单位阵与 9 个分量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float M11, M12, M13` | 14 |  |
| `float M21, M22, M23` | 15 |  |
| `float M31, M32, M33` | 16 |  |
| `static readonly Matrix3x3 Identity = new Matrix3x3` | 19 | summary>单位矩阵。</summary> |
| `Matrix3x3(` | 24 |  |

#### `YamaEngine.VFX.PinDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>引脚数据类型。</summary>

#### `YamaEngine.VFX.ModuleInputPin`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块输入引脚。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 73 |  |
| `string DisplayName` | 74 |  |
| `PinDataType DataType` | 75 |  |
| `object? DefaultValue` | 76 |  |
| `bool IsRequired` | 77 |  |
| `bool IsConnected` | 78 |  |
| `ModuleOutputPin? ConnectedSource` | 79 |  |
| `string Description` | 82 | summary>引脚描述。</summary> |
| `float MinValue` | 85 | summary>最小/最大值约束 (仅数值类型)。</summary> |
| `float MaxValue` | 86 |  |
| `void Connect(ModuleOutputPin source)` | 89 | summary>连接到输出引脚。</summary> |
| `void Disconnect()` | 97 | summary>断开连接。</summary> |
| `object? GetValue(StackParameterCollection parameters)` | 108 | summary>获取当前值 (如果已连接则从源获取)。</summary> |

#### `YamaEngine.VFX.ModuleOutputPin`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块输出引脚。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 135 |  |
| `string DisplayName` | 136 |  |
| `PinDataType DataType` | 137 |  |
| `object? Value` | 138 |  |
| `string Description` | 139 |  |
| `IReadOnlyList<ModuleInputPin> Connections` | 142 |  |
| `void AddConnection(ModuleInputPin target)` | 144 |  |
| `void RemoveConnection(ModuleInputPin target)` | 145 |  |
| `object? GetValue(StackParameterCollection parameters)` | 147 |  |

#### `YamaEngine.VFX.ModuleDependency`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块依赖关系。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StackModule Source` | 172 |  |
| `StackModule Target` | 173 |  |
| `string DependencyType` | 174 |  |
| `bool IsOptional` | 175 |  |
| `ModuleDependency(StackModule source, StackModule target, string depType = "Data")` | 177 |  |

#### `YamaEngine.VFX.ModuleDependencyGraph`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块依赖图 (有向无环图)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddModule(StackModule module)` | 194 | summary>添加模块到图中。</summary> |
| `void AddDependency(ModuleDependency dep)` | 204 | summary>添加依赖边。</summary> |
| `List<StackModule> TopologicalSort()` | 217 | summary>拓扑排序 (Kahn 算法)。</summary> |
| `bool HasCycle()` | 261 | summary>检测是否存在循环依赖。</summary> |
| `List<StackModule> GetDependencies(string moduleId)` | 296 | summary>获取模块的所有直接依赖。</summary> |
| `void Clear()` | 308 | summary>清除。</summary> |

#### `YamaEngine.VFX.StackParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>参数类型枚举。</summary>

#### `YamaEngine.VFX.StackParameter`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:336`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>堆栈参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 338 |  |
| `string DisplayName` | 339 |  |
| `StackParameterType Type` | 340 |  |
| `object? Value` | 341 |  |
| `object? DefaultValue` | 342 |  |
| `string Description` | 343 |  |
| `bool IsExposed` | 344 |  |
| `float MinFloat` | 345 |  |
| `float MaxFloat` | 346 |  |
| `int MinInt` | 347 |  |
| `int MaxInt` | 348 |  |
| `StackParameter(string name, StackParameterType type, object? defaultValue)` | 350 |  |
| `T GetValue<T>()` | 359 |  |
| `void SetValue(object? value)` | 365 |  |
| `void Reset()` | 370 |  |

#### `YamaEngine.VFX.StackParameterCollection`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:377`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>参数集合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 382 |  |
| `void AddParameter(StackParameter param)` | 385 | summary>添加参数。</summary> |
| `StackParameter? GetParameter(string name)` | 391 | summary>获取参数。</summary> |
| `T GetParameterValue<T>(string name)` | 398 | summary>获取参数值。</summary> |
| `void SetParameterValue(string name, object? value)` | 408 | summary>设置参数值。</summary> |
| `IEnumerable<StackParameter> GetAllParameters()` | 416 | summary>获取所有参数。</summary> |
| `void ResetAll()` | 419 | summary>重置所有参数到默认值。</summary> |
| `StackParameterCollection Clone()` | 427 | summary>复制参数集合。</summary> |

#### `YamaEngine.VFX.StackDataInterface`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:457`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 数据接口: 桥接用户数据到模块数据。 / 类似 UE FlowVFX Data Interface。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string InterfaceName` | 459 |  |
| `bool IsBound` | 460 |  |
| `abstract bool Bind(object dataSource)` | 463 | summary>绑定到外部数据源。</summary> |
| `abstract void Unbind()` | 466 | summary>解绑。</summary> |
| `abstract object? GetData(int index)` | 469 | summary>获取数据 (按索引)。</summary> |
| `abstract int GetDataCount()` | 472 | summary>获取数据数量。</summary> |
| `virtual bool IsValid()` | 475 | summary>接口是否有效。</summary> |

#### `YamaEngine.VFX.ArrayDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:479`
- 继承/泛型尾缀：`: StackDataInterface`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>数组数据接口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ArrayDataInterface()` | 483 |  |
| `void SetArray(Array? array)` | 488 |  |
| `override bool Bind(object dataSource)` | 494 |  |
| `override void Unbind()` | 505 |  |
| `override object? GetData(int index)` | 511 |  |
| `override int GetDataCount()` | 518 |  |

#### `YamaEngine.VFX.CurveDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:522`
- 继承/泛型尾缀：`: StackDataInterface`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>曲线数据接口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CurveDataInterface()` | 526 |  |
| `void AddCurve(string name, FloatCurve curve)` | 531 |  |
| `float SampleCurve(string name, float time)` | 537 |  |
| `override bool Bind(object dataSource)` | 544 |  |
| `override void Unbind()` | 555 |  |
| `override object? GetData(int index)` | 561 |  |
| `override int GetDataCount()` | 562 |  |

#### `YamaEngine.VFX.TextureDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:566`
- 继承/泛型尾缀：`: StackDataInterface`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>纹理数据接口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureDataInterface()` | 572 |  |
| `void SetTexture(object? texture, int width, int height)` | 577 |  |
| `override bool Bind(object dataSource)` | 585 |  |
| `override void Unbind()` | 592 |  |
| `override object? GetData(int index)` | 598 |  |
| `override int GetDataCount()` | 599 |  |

#### `YamaEngine.VFX.StackModuleStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块执行阶段。</summary>

#### `YamaEngine.VFX.ModuleComputeTarget`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块计算目标。</summary>

#### `YamaEngine.VFX.StackModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:626`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 堆栈模块。FlowVFX 风格的可视化模块节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModuleId` | 629 |  |
| `string ModuleName` | 630 |  |
| `string DisplayName` | 631 |  |
| `string Description` | 632 |  |
| `string Category` | 633 |  |
| `int Version` | 634 |  |
| `StackModuleStage Stage` | 637 |  |
| `ModuleComputeTarget ComputeTarget` | 638 |  |
| `int ExecutionOrder` | 639 |  |
| `bool Enabled` | 640 |  |
| `readonly List<ModuleInputPin> Inputs = new List<ModuleInputPin>()` | 643 |  |
| `readonly List<ModuleOutputPin> Outputs = new List<ModuleOutputPin>()` | 644 |  |
| `readonly List<string> DependencyIds = new List<string>()` | 647 |  |
| `Dictionary<string, StackDataInterface> DataInterfaces = new Dictionary<string, StackDataInterface>()` | 650 |  |
| `ModuleInputPin AddInput(string name, PinDataType type, object? defaultValue = null, bool required = true)` | 656 | summary>添加输入引脚。</summary> |
| `ModuleOutputPin AddOutput(string name, PinDataType type, object? value = null)` | 671 | summary>添加输出引脚。</summary> |
| `ModuleInputPin? GetInput(string name)` | 685 | summary>获取输入引脚。</summary> |
| `ModuleOutputPin? GetOutput(string name)` | 693 | summary>获取输出引脚。</summary> |
| `void RegisterDataInterface(string name, StackDataInterface dataInterface)` | 701 | summary>注册数据接口。</summary> |
| `virtual void OnInitialize(StackParameterCollection parameters)` | 707 | summary>模块初始化 (每系统初始化时调用一次)。</summary> |
| `virtual void OnSpawn(ref Particle particle, StackParameterCollection parameters)` | 710 | summary>模块 Spawn 阶段执行。</summary> |
| `virtual void OnUpdate(ref Particle particle, float dt, StackParameterCollection parameters)` | 713 | summary>模块 Update 阶段执行。</summary> |
| `virtual void OnRender(ref Particle particle, StackParameterCollection parameters)` | 716 | summary>模块 Render 阶段执行。</summary> |
| `virtual void OnEvent(string eventType, ref Particle particle, StackParameterCollection parameters)` | 719 | summary>模块事件执行。</summary> |
| `virtual void OnTick(float systemTime, float dt, StackParameterCollection parameters)` | 722 | summary>模块全局 Tick。</summary> |
| `virtual void OnReset()` | 725 | summary>重置模块。</summary> |
| `virtual List<string> GetDependencies()` | 728 | summary>获取模块依赖。</summary> |

#### `YamaEngine.VFX.ExecutionPipelineMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:736`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块执行管线模式。</summary>

#### `YamaEngine.VFX.StackEmitter`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:748`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 堆栈发射器。管理模块堆栈和参数集合。 / 类似 UE FlowVFX Emitter + Module Stack。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EmitterName` | 751 |  |
| `string EmitterId` | 752 |  |
| `readonly List<StackModule> ModuleStack = new List<StackModule>()` | 755 |  |
| `ModuleDependencyGraph DependencyGraph` | 756 |  |
| `ExecutionPipelineMode PipelineMode` | 757 |  |
| `StackParameterCollection Parameters` | 760 |  |
| `float SpawnRate` | 763 |  |
| `int BurstCount` | 764 |  |
| `float MaxParticles` | 765 |  |
| `bool IsEnabled` | 766 |  |
| `float EmitterTime` | 769 |  |
| `StackEmitter()` | 776 |  |
| `void AddModule(StackModule module)` | 787 | summary>添加模块到堆栈。</summary> |
| `bool RemoveModule(string moduleId)` | 796 | summary>移除模块。</summary> |
| `T? FindModule<T>(string name) where T : StackModule` | 811 | summary>查找模块。</summary> |
| `void BindParameter(string gameParamName, string emitterParamName)` | 822 | summary>绑定参数 (游戏参数名 → 发射器参数名)。</summary> |
| `void UpdateBindings(Dictionary<string, object> gameParams)` | 828 | summary>更新绑定参数值。</summary> |
| `List<StackModule> GetSortedModules()` | 862 | summary>获取排序后的模块列表。</summary> |
| `void Initialize()` | 870 | summary>初始化发射器。</summary> |
| `void Reset()` | 879 | summary>重置发射器。</summary> |
| `void Tick(float dt)` | 888 | summary>发射器 Tick。</summary> |
| `int GetSpawnCount(float dt)` | 901 | summary>获取本帧应发射粒子数。</summary> |
| `void SpawnParticle(ref Particle particle)` | 911 | summary>Spawn 粒子。</summary> |
| `void UpdateParticle(ref Particle particle, float dt)` | 927 | summary>Update 粒子。</summary> |
| `void RenderParticle(ref Particle particle)` | 943 | summary>Render 粒子。</summary> |
| `void TriggerEvent(string eventType, ref Particle particle)` | 956 | summary>触发事件。</summary> |

#### `YamaEngine.VFX.HLSLGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:974`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>HLSL 代码生成器。将堆栈模块转换为 GPU 着色器代码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GenerateComputeShader(StackEmitter emitter, string csVersion = "5_0")` | 992 | summary>生成完整的粒子计算着色器。</summary> |
| `string GenerateVertexShader(StackEmitter emitter, string vsVersion = "5_0")` | 1028 | summary>生成顶点着色器 (用于渲染)。</summary> |
| `string GenerateParameterBuffer(StackParameterCollection parameters)` | 1387 | summary>生成参数常量缓冲区 (为特定模块)。</summary> |

#### `YamaEngine.VFX.FlowVFXStackSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/FlowVFXStackSystem.cs:1423`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / FlowVFX 风格堆栈系统管理器。 / 管理所有 StackEmitter 和全局参数绑定。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInitialized` | 1429 |  |
| `int ActiveEmitterCount` | 1430 |  |
| `StackEmitter CreateEmitter(string name = "NewEmitter")` | 1433 | summary>创建新发射器。</summary> |
| `bool RemoveEmitter(string emitterId)` | 1441 | summary>移除发射器。</summary> |
| `StackEmitter? GetEmitter(string emitterId)` | 1455 | summary>获取发射器。</summary> |
| `void SetGlobalParameter(string name, object value)` | 1463 | summary>设置全局参数。</summary> |
| `void UpdateAllBindings()` | 1469 | summary>更新所有发射器的参数绑定。</summary> |
| `void Initialize()` | 1478 | summary>初始化系统。</summary> |
| `void Reset()` | 1486 | summary>重置系统。</summary> |
| `string? GenerateComputeShaderForEmitter(string emitterId)` | 1493 | summary>为发射器生成 GPU 计算着色器。</summary> |
| `string? GenerateVertexShaderForEmitter(string emitterId)` | 1501 | summary>为发射器生成 GPU 顶点着色器。</summary> |
| `void Tick(float dt)` | 1509 | summary>系统 Tick。</summary> |

### 源文件 `YamaEngine/VFX/ParticleDemo.cs`

该文件 276 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.Particles`

#### `YamaEngine.VFX.ParticleDemo`

- 类别：`public static class`
- 声明位置：`YamaEngine/VFX/ParticleDemo.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 演示粒子效果工厂。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static FlowVFXParticleSimulationReal CreateFireEffect(Vector3 position, int maxParticles = 2048)` | 22 | summary> |
| `static FlowVFXParticleSimulationReal CreateSmokeEffect(Vector3 position, int maxParticles = 1536)` | 83 | summary> |
| `static FlowVFXParticleSimulationReal CreateExplosionEffect(Vector3 position, int maxParticles = 4096)` | 144 | summary> |
| `static FlowVFXParticleSimulationReal CreateMagicEffect(Vector3 position, int maxParticles = 1024)` | 203 | summary> |

### 源文件 `YamaEngine/VFX/ParticleModules.cs`

该文件 832 行；下列 19 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.VFX.ModuleExecutionStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 模块执行阶段，决定模块在粒子生命周期的何时执行。 / /summary>

#### `YamaEngine.VFX.CollisionResponse`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 碰撞响应类型。 / /summary>

#### `YamaEngine.VFX.NoiseDomainType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 噪声域类型。 / /summary>

#### `YamaEngine.VFX.SpriteFacingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 精灵面向模式。 / /summary>

#### `YamaEngine.VFX.KillConditionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 销毁条件类型。 / /summary>

#### `YamaEngine.VFX.AttractorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 吸引子类型。 / /summary>

#### `YamaEngine.VFX.ModuleData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 模块间数据传递接口。粒子系统每帧创建一个实例，在各模块间共享。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GlobalTime` | 120 | summary>全局时间（秒）。</summary> |
| `float DeltaTime` | 122 | summary>帧间隔时间。</summary> |
| `Vector3 Wind` | 124 | summary>全局风力。</summary> |
| `Vector3 Gravity` | 126 | summary>全局重力。</summary> |
| `float SizeMultiplier` | 128 | summary>全局大小倍率。</summary> |
| `Vector4 ColorMultiplier` | 130 | summary>全局颜色倍率。</summary> |
| `Vector3 CameraPosition` | 132 | summary>摄像机位置（用于排序和面向）。</summary> |
| `Vector3 EmitterPosition` | 134 | summary>发射器世界位置。</summary> |
| `Quaternion EmitterRotation` | 136 | summary>发射器世界旋转。</summary> |
| `ParticleSimulationSpace SimulationSpace` | 138 | summary>模拟空间。</summary> |
| `Dictionary<string, float> FloatData = new()` | 140 | summary>自定义数据字典。</summary> |
| `Dictionary<string, Vector3> VectorData = new()` | 141 |  |
| `Dictionary<string, object?> ObjectData = new()` | 142 |  |
| `void SetFloat(string key, float value)` | 144 |  |
| `float GetFloat(string key)` | 145 |  |
| `void SetVector(string key, Vector3 value)` | 146 |  |
| `Vector3 GetVector(string key)` | 147 |  |

#### `YamaEngine.VFX.ParticleModule`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子模块基类。所有粒子行为模块继承此基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Module"` | 160 | summary>模块名称。</summary> |
| `bool Enabled = true` | 162 | summary>是否启用。</summary> |
| `abstract ModuleExecutionStage Stage` | 164 | summary>执行阶段。</summary> |
| `virtual void Initialize(ref Particle particle, Random rng, ModuleData data)` | 169 | summary> |
| `virtual void Update(ref Particle particle, float deltaTime, ModuleData data)` | 174 | summary> |
| `virtual void OnSystemInitialize(ModuleData data)` | 179 | summary> |

#### `YamaEngine.VFX.SpawnModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:189`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 生成模块：控制粒子的初始数量/速率/生命周期/大小等参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 191 |  |
| `float LifetimeMin = 1f` | 194 | summary>生命周期最小值。</summary> |
| `float LifetimeMax = 2f` | 196 | summary>生命周期最大值。</summary> |
| `float SizeMin = 0.1f` | 198 | summary>初始大小最小值。</summary> |
| `float SizeMax = 0.2f` | 200 | summary>初始大小最大值。</summary> |
| `float SpeedMin = 1f` | 202 | summary>初始速度最小值。</summary> |
| `float SpeedMax = 5f` | 204 | summary>初始速度最大值。</summary> |
| `float Mass = 1f` | 206 | summary>初始质量（影响物理计算）。</summary> |
| `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | 208 |  |

#### `YamaEngine.VFX.ColorModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:232`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 颜色模块：控制粒子颜色随生命周期的变化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 234 |  |
| `Vector4 ColorStart = new Vector4(1, 1, 1, 1)` | 237 | summary>起始颜色。</summary> |
| `Vector4 ColorEnd = new Vector4(1, 1, 1, 0)` | 239 | summary>结束颜色。</summary> |
| `bool UseCurve = false` | 241 | summary>颜色随生命周期的变化模式：true=使用曲线，false=线性插值。</summary> |
| `List<(float Time, Vector4 Color)> GradientStops = new()` | 243 | summary>颜色梯度停止点（时间->颜色）。</summary> |
| `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | 245 |  |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 253 |  |

#### `YamaEngine.VFX.SizeModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:292`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 大小模块：控制粒子大小随生命周期的变化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 294 |  |
| `List<(float Time, float Scale)> SizeCurve = new()` | 297 | summary>大小倍率随生命周期的曲线停止点。</summary> |
| `bool UseCurve = false` | 299 | summary>是否启用大小曲线。</summary> |
| `float StartScale = 1f` | 301 | summary>起始大小倍率。</summary> |
| `float EndScale = 0f` | 303 | summary>结束大小倍率。</summary> |
| `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | 305 |  |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 317 |  |

#### `YamaEngine.VFX.NoiseModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:370`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 噪声模块：对粒子施加噪声扰动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 372 |  |
| `float Strength = 1f` | 375 | summary>噪声强度。</summary> |
| `float Frequency = 1f` | 377 | summary>噪声频率。</summary> |
| `NoiseDomainType DomainType = NoiseDomainType.ThreeD` | 379 | summary>噪声域类型。</summary> |
| `bool Animated = true` | 381 | summary>噪声是否随时间滚动。</summary> |
| `float ScrollSpeed = 1f` | 383 | summary>滚动速度。</summary> |
| `bool AffectPosition = true` | 385 | summary>是否影响位置。</summary> |
| `bool AffectVelocity = true` | 387 | summary>是否影响速度。</summary> |
| `int Octaves = 1` | 389 | summary>粗糙度（迭代次数越多越精细）。</summary> |
| `float Persistence = 0.5f` | 391 | summary>持久度。</summary> |
| `float Lacunarity = 2f` | 393 | summary>间隙度。</summary> |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 395 |  |

#### `YamaEngine.VFX.SpriteModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:447`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 精灵模块：精灵渲染参数设置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 449 |  |
| `SpriteFacingMode FacingMode = SpriteFacingMode.CameraFacing` | 452 | summary>面向模式。</summary> |
| `Vector3 FixedDirection = Vector3.UnitY` | 454 | summary>固定世界方向（FixedWorld 模式用）。</summary> |
| `float SortOrder = 0f` | 456 | summary>排序顺序偏移。</summary> |
| `bool TwoSided = true` | 458 | summary>是否双面渲染。</summary> |
| `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | 460 |  |

#### `YamaEngine.VFX.RibbonModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:470`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / Ribbon 模块：Ribbon（彩带）渲染参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 472 |  |
| `float Width = 0.1f` | 475 | summary>Ribbon 宽度。</summary> |
| `float WidthScale = 1f` | 477 | summary>宽度随生命周期缩放。</summary> |
| `Vector4 RibbonColor = new Vector4(1, 1, 1, 1)` | 479 | summary>Ribbon 颜色。</summary> |
| `bool UseParticleColor = true` | 481 | summary>是否使用粒子颜色。</summary> |
| `float TextureTiling = 1f` | 483 | summary>Ribbon 纹理平铺。</summary> |
| `int MaxPoints = 100` | 485 | summary>最大点数（Ribbon 长度限制）。</summary> |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 487 |  |

#### `YamaEngine.VFX.MeshModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:497`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 网格粒子模块：使用网格替代精灵渲染粒子。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 499 |  |
| `object? MeshAsset` | 502 | summary>网格资源句柄。</summary> |
| `bool RotateWithVelocity = false` | 504 | summary>是否随速度旋转。</summary> |
| `Vector3 MeshScale = Vector3.One` | 506 | summary>网格缩放。</summary> |
| `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | 508 |  |

#### `YamaEngine.VFX.OrbitModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:517`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 轨道模块：粒子围绕中心点做轨道运动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 519 |  |
| `Vector3 Center = Vector3.Zero` | 522 | summary>轨道中心（局部空间）。</summary> |
| `float RadiusOffset = 0f` | 524 | summary>轨道半径偏移。</summary> |
| `float OrbitSpeed = 1f` | 526 | summary>轨道速度（弧度/秒）。</summary> |
| `float RandomOffset = 0.5f` | 528 | summary>轨道随机偏移。</summary> |
| `Vector3 Axis = Vector3.UnitY` | 530 | summary>轨道轴。</summary> |
| `bool MultiAxis = false` | 532 | summary>是否多轴轨道。</summary> |
| `Vector3 SecondaryAxis = Vector3.UnitX` | 534 | summary>第二轴。</summary> |
| `float SecondarySpeed = 0.5f` | 536 | summary>第二轴速度倍率。</summary> |
| `float AngularSpeed = 1f` | 538 | summary>轨道角速度（弧度/秒，ParticleDemo 兼容配置，优先于 OrbitSpeed 使用）。</summary> |
| `float RadiusDecay = 0f` | 540 | summary>轨道半径衰减率（每秒衰减量，ParticleDemo 兼容配置）。</summary> |
| `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | 542 |  |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 548 |  |

#### `YamaEngine.VFX.AttractorModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:573`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 吸引子模块：将粒子向吸引子位置/线/曲线吸引。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 575 |  |
| `AttractorType Type = AttractorType.Point` | 578 | summary>吸引子类型。</summary> |
| `Vector3 Position = Vector3.Zero` | 580 | summary>吸引子位置。</summary> |
| `Vector3 LineEnd = new Vector3(0, 5, 0)` | 582 | summary>吸引子终点（Line 类型）。</summary> |
| `float Strength = 10f` | 584 | summary>力场强度。</summary> |
| `float Range = 10f` | 586 | summary>作用范围（0=无限）。</summary> |
| `float Falloff = 2f` | 588 | summary>强度衰减曲线。</summary> |
| `bool FollowEmitter = true` | 590 | summary>吸引子是否跟随发射器。</summary> |
| `bool Repulse = false` | 592 | summary>是否排斥（反向吸引）。</summary> |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 594 |  |

#### `YamaEngine.VFX.KillModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:646`
- 继承/泛型尾缀：`: ParticleModule`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 销毁条件模块：按条件销毁粒子。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ModuleExecutionStage Stage` | 648 |  |
| `KillConditionType Condition = KillConditionType.Age` | 651 | summary>销毁条件类型。</summary> |
| `float MinAge = 0f` | 653 | summary>最小年龄（Age 模式：低于此值不销毁）。</summary> |
| `float MaxAge = 10f` | 655 | summary>最大年龄（Age 模式：超过此值销毁）。</summary> |
| `float MinSize = 0f` | 657 | summary>最小大小（Size 模式）。</summary> |
| `float MinSpeed = 0f` | 659 | summary>最小速度（Velocity 模式）。</summary> |
| `int MaxCollisionCount = 5` | 661 | summary>最大碰撞次数（CollisionCount 模式）。</summary> |
| `Func<float, bool>? CustomCondition` | 663 | summary>自定义销毁条件回调（接收归一化年龄）。</summary> |
| `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | 665 |  |

#### `YamaEngine.VFX.ModulePipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleModules.cs:707`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 模块管线：管理模块列表并按顺序执行所有模块。 / 类似 UE FlowVFX 的模块执行管线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ParticleModule> Modules` | 710 | summary>所有模块列表。</summary> |
| `void AddModule(ParticleModule module)` | 718 | summary> |
| `bool RemoveModule(ParticleModule module)` | 727 | summary> |
| `T? GetModule<T>() where T : ParticleModule` | 735 | summary> |
| `List<T> GetModules<T>() where T : ParticleModule` | 747 | summary> |
| `void SetModuleData(ModuleData data)` | 760 | summary> |
| `void Initialize(ModuleData data)` | 768 | summary> |
| `void SpawnParticle(ref Particle particle, Random rng)` | 780 | summary> |
| `void UpdateParticle(ref Particle particle, float deltaTime)` | 795 | summary> |
| `void SpawnParticles(Particle[] particles, int count, Random rng)` | 810 | summary> |
| `void UpdateParticles(Particle[] particles, int count, float deltaTime)` | 822 | summary> |

### 源文件 `YamaEngine/VFX/ParticleRenderingSystem.cs`

该文件 449 行；下列 12 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.VFX.ParticleRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子渲染模式。 / /summary>

#### `YamaEngine.VFX.ParticleSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子排序模式。 / /summary>

#### `YamaEngine.VFX.ParticleBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子混合模式。 / /summary>

#### `YamaEngine.VFX.ParticleLighting`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子光照模式。 / /summary>

#### `YamaEngine.VFX.TextureAtlas`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 纹理图集：将多个粒子精灵打包到一张纹理中。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 105 | summary>图集名称。</summary> |
| `int Width = 512` | 107 | summary>图集宽度（像素）。</summary> |
| `int Height = 512` | 109 | summary>图集高度（像素）。</summary> |
| `int Columns = 4` | 111 | summary>列数。</summary> |
| `int Rows = 4` | 113 | summary>行数。</summary> |
| `int SubTextureCount` | 115 | summary>子纹理数量。</summary> |
| `object? Texture` | 117 | summary>纹理资源句柄。</summary> |
| `List<TextureAtlasEntry> Entries = new()` | 119 | summary>各子纹理的UV信息。</summary> |
| `bool UseTextureArray = false` | 121 | summary>是否使用纹理数组代替图集。</summary> |
| `void GetSubTextureUV(int index, out Vector2 uvOffset, out Vector2 uvScale)` | 126 | summary> |

#### `YamaEngine.VFX.TextureAtlasEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 图集子纹理条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 141 | summary>索引。</summary> |
| `string Name = ""` | 143 | summary>名称。</summary> |
| `Vector2 UVOffset` | 145 | summary>UV 偏移。</summary> |
| `Vector2 UVScale` | 147 | summary>UV 缩放。</summary> |
| `int Width` | 149 | summary>子纹理宽度（像素）。</summary> |
| `int Height` | 151 | summary>子纹理高度（像素）。</summary> |

#### `YamaEngine.VFX.ParticleLOD`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子LOD配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 164 | summary>LOD 等级。</summary> |
| `float DistanceThreshold` | 166 | summary>距离阈值。</summary> |
| `float ParticleMultiplier = 1f` | 168 | summary>粒子数倍率（0-1）。</summary> |
| `bool UseSimplifiedShader = false` | 170 | summary>是否启用简化着色器。</summary> |
| `ParticleSortMode? OverrideSortMode` | 172 | summary>排序模式降级（高LOD不排序）。</summary> |
| `bool DisableTrails = false` | 174 | summary>是否禁用拖尾/Ribbon。</summary> |
| `bool DisableLighting = false` | 176 | summary>是否禁用光照。</summary> |

#### `YamaEngine.VFX.GPUParticleSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / GPU 粒子系统：使用 Compute Shader 在 GPU 上模拟百万级粒子。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "GPUParticles"` | 189 | summary>系统名称。</summary> |
| `bool Enabled = true` | 191 | summary>是否启用。</summary> |
| `int MaxParticles = 1_000_000` | 193 | summary>最大粒子数（通常百万级）。</summary> |
| `object? ComputeShader` | 195 | summary>Compute Shader 资源句柄。</summary> |
| `object? RenderShader` | 197 | summary>渲染着色器句柄。</summary> |
| `object? ParticleBuffer` | 199 | summary>粒子缓冲区句柄（GPU 端 StructuredBuffer）。</summary> |
| `object? IndirectArgsBuffer` | 201 | summary>间接参数缓冲区（DrawIndirect）。</summary> |
| `GPUEmitParameters EmitParams = new()` | 203 | summary>发射参数（传递给 Compute Shader）。</summary> |
| `GPUSimParameters SimParams = new()` | 205 | summary>模拟参数。</summary> |
| `bool UseIndirectRendering = true` | 207 | summary>是否使用间接渲染。</summary> |
| `int ActiveParticleCount` | 210 |  |
| `bool NeedsCountReadback` | 213 |  |
| `void Initialize()` | 218 | summary> |
| `void Emit(int count)` | 223 | summary> |
| `void Simulate(float deltaTime)` | 228 | summary> |
| `void Render()` | 233 | summary> |
| `void Dispose()` | 238 | summary> |

#### `YamaEngine.VFX.GPUEmitParameters`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / GPU 粒子发射参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 246 |  |
| `float EmitRate` | 247 |  |
| `Vector3 Direction` | 248 |  |
| `float Speed` | 249 |  |
| `float SpeedVariance` | 250 |  |
| `float Size` | 251 |  |
| `float Lifetime` | 252 |  |
| `float LifetimeVariance` | 253 |  |
| `int EmitCount` | 254 |  |
| `int Padding` | 255 |  |

#### `YamaEngine.VFX.GPUSimParameters`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:261`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / GPU 粒子模拟参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 263 |  |
| `float DeltaTime` | 264 |  |
| `Vector3 Wind` | 265 |  |
| `float Drag` | 266 |  |
| `float MaxSpeed` | 267 |  |
| `int Padding1` | 268 |  |
| `int Padding2` | 269 |  |
| `int Padding3` | 270 |  |

#### `YamaEngine.VFX.ParticleRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:280`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子渲染器：负责粒子排序、批量渲染、GPU 实例化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "ParticleRenderer"` | 283 | summary>渲染器名称。</summary> |
| `ParticleRenderMode RenderMode = ParticleRenderMode.Sprite` | 285 | summary>渲染模式。</summary> |
| `ParticleSortMode SortMode = ParticleSortMode.ViewSort` | 287 | summary>排序模式。</summary> |
| `ParticleBlendMode BlendMode = ParticleBlendMode.Alpha` | 289 | summary>混合模式。</summary> |
| `ParticleLighting LightingMode = ParticleLighting.Unlit` | 291 | summary>光照模式。</summary> |
| `bool DepthWrite = false` | 293 | summary>是否启用深度写入。</summary> |
| `bool DepthTest = true` | 295 | summary>是否启用深度测试。</summary> |
| `bool GPUInstancing = true` | 297 | summary>是否启用GPU实例化。</summary> |
| `bool DynamicSorting = true` | 299 | summary>是否使用动态排序。</summary> |
| `object? Material` | 301 | summary>材质句柄。</summary> |
| `TextureAtlas? Atlas` | 303 | summary>纹理图集。</summary> |
| `int MaxVisibleParticles = 10000` | 305 | summary>最大可见粒子数。</summary> |
| `List<ParticleLOD> LODSettings = new()` | 313 | summary>LOD 配置列表。</summary> |
| `int LastDrawCallCount` | 317 |  |
| `int LastRenderedParticleCount` | 319 |  |
| `void SortParticles(Particle[] particles, int count, Vector3 cameraPosition, Vector3 cameraForward)` | 324 | summary> |
| `void PrepareRenderData(Particle[] particles, int count, Matrix4x4 viewProjection, float sizeMultiplier)` | 374 | summary> |
| `void Render()` | 395 | summary> |
| `void BatchRender(List<(Particle[] Particles, int Count)> batches, Vector3 cameraPosition)` | 404 | summary> |
| `int SelectLOD(float cameraDistance)` | 418 | summary> |

#### `YamaEngine.VFX.ParticleSortComparer`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/VFX/ParticleRenderingSystem.cs:434`
- 继承/泛型尾缀：`: IComparer<int>`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子排序比较器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleSortComparer(float[] distances)` | 438 |  |
| `int Compare(int a, int b)` | 443 |  |

### 源文件 `YamaEngine/VFX/ParticleSystem.cs`

该文件 2055 行；下列 42 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.VFX.ParticleSimulationSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>粒子模拟空间。</summary>

#### `YamaEngine.VFX.VFXParticleRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>VFX 粒子渲染模式。</summary>

#### `YamaEngine.VFX.VFXParticleSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>VFX 粒子排序模式。</summary>

#### `YamaEngine.VFX.VFXCollisionResponse`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>VFX 碰撞响应类型。</summary>

#### `YamaEngine.VFX.EmitterShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>发射器形状。</summary>

#### `YamaEngine.VFX.ParticleComputeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>计算模式 (CPU/GPU)。</summary>

#### `YamaEngine.VFX.CurveSamplingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>曲线采样模式。</summary>

#### `YamaEngine.VFX.TrailRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>拖尾渲染模式。</summary>

#### `YamaEngine.VFX.MinMaxCurve`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>最小-最大曲线 (浮点)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Constant` | 109 |  |
| `float Min` | 110 |  |
| `float Max` | 111 |  |
| `bool IsTwoValues` | 112 |  |
| `bool IsCurve` | 113 |  |
| `CurveSamplingMode SamplingMode` | 114 |  |
| `MinMaxCurve(float value)` | 116 |  |
| `MinMaxCurve(float min, float max)` | 126 |  |
| `MinMaxCurve(float min, float max, bool useCurve)` | 136 |  |
| `float Evaluate(float t, float random)` | 147 |  |
| `static implicit operator MinMaxCurve(float v)` | 159 |  |

#### `YamaEngine.VFX.MinMaxColorCurve`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>最小-最大曲线 (颜色)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Constant` | 165 |  |
| `Vector4 Min` | 166 |  |
| `Vector4 Max` | 167 |  |
| `bool IsTwoValues` | 168 |  |
| `MinMaxColorCurve(Vector4 value)` | 170 |  |
| `MinMaxColorCurve(Vector4 min, Vector4 max)` | 178 |  |
| `Vector4 Evaluate(float random)` | 187 |  |
| `Vector4 EvaluateOverLife(float lifeRatio, float random)` | 193 |  |
| `static implicit operator MinMaxColorCurve(Vector4 v)` | 199 |  |

#### `YamaEngine.VFX.FloatCurve`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>简易浮点曲线 (离散采样)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int KeyCount` | 206 |  |
| `void AddKey(float time, float value)` | 208 |  |
| `float Evaluate(float time)` | 210 |  |

#### `YamaEngine.VFX.ColorCurve`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:233`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>简易颜色曲线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int KeyCount` | 236 |  |
| `void AddKey(float time, Vector4 value)` | 238 |  |
| `Vector4 Evaluate(float time)` | 240 |  |

#### `YamaEngine.VFX.Particle`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子数据结构。包含完整的粒子状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 271 |  |
| `Vector3 Velocity` | 272 |  |
| `Vector3 Acceleration` | 273 |  |
| `Vector4 Color` | 276 |  |
| `Vector2 Size` | 277 |  |
| `float Rotation` | 278 |  |
| `float RotationSpeed` | 279 |  |
| `float Alpha` | 280 |  |
| `float Life` | 283 |  |
| `float MaxLife` | 284 |  |
| `Vector4 CustomData` | 287 |  |
| `float RandomSeed` | 288 |  |
| `float Lifetime` | 291 |  |
| `float Age` | 292 |  |
| `float CustomData0` | 293 |  |
| `float CustomData1` | 294 |  |
| `float CustomData2` | 295 |  |
| `float OrbitRadius` | 296 |  |
| `float OrbitAngle` | 297 |  |
| `bool IsAlive` | 300 |  |
| `int EmitterIndex` | 301 |  |
| `Vector3 PreviousPosition` | 304 |  |
| `readonly float LifeRatio` | 307 | summary>生命归一化比例 [0..1]。</summary> |
| `readonly float NormalizedAge` | 310 | summary>归一化年龄 [0..1]，模块系统使用。</summary> |
| `static Particle Dead()` | 313 | summary>创建一个新的死亡粒子。</summary> |
| `void Initialize(float maxLife, float seed)` | 327 | summary>初始化粒子。</summary> |

#### `YamaEngine.VFX.TrailPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>拖尾历史数据点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 360 |  |
| `float Width` | 361 |  |
| `Vector4 Color` | 362 |  |
| `float Life` | 363 |  |

#### `YamaEngine.VFX.TrailData`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:367`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>拖尾数据缓冲。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TrailPoint[] Points` | 369 |  |
| `int Head` | 370 |  |
| `int Count` | 371 |  |
| `int MaxPoints` | 372 |  |
| `bool IsActive` | 373 |  |
| `TrailData(int maxPoints)` | 375 |  |
| `void AddPoint(Vector3 position, float width, Vector4 color, float life)` | 384 |  |
| `void Reset()` | 398 |  |

#### `YamaEngine.VFX.ParticleModuleCore`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:413`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子模块基类。所有粒子行为模块的抽象。 / 类似 UE FlowVFX Module / Unity VFX Graph Block。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 415 |  |
| `string ModuleName` | 416 |  |

#### `YamaEngine.VFX.ModuleStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:419`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>模块类型标记 (Spawn/Update/Render)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModuleStage Stage` | 426 |  |
| `int ExecutionOrder` | 429 | summary>模块执行顺序 (越小越先执行)。</summary> |
| `bool RequiresGPU` | 432 | summary>是否需要GPU支持。</summary> |
| `virtual void InitializeParticle(ref Particle particle, float randomSeed)` | 435 | summary>初始化单个粒子 (在 Spawn 时调用)。</summary> |
| `virtual void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 438 | summary>更新单个粒子 (每帧调用)。</summary> |
| `virtual void Update(float systemTime, float dt)` | 441 | summary>模块 Tick (全局, 非 per-particle)。</summary> |
| `virtual void Reset()` | 444 | summary>重置模块内部状态。</summary> |

#### `YamaEngine.VFX.SpawnBurstModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:452`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>突发发射模块: 一次性发射指定数量粒子。</summary>

#### `YamaEngine.VFX.BurstInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 456 |  |
| `int Count` | 457 |  |
| `float CountVariance` | 458 |  |
| `bool HasFired` | 459 |  |
| `int CycleCount` | 460 |  |
| `float CycleInterval` | 461 |  |
| `List<BurstInfo> Bursts = new List<BurstInfo>()` | 464 |  |
| `int TotalBurstParticlesEmitted` | 465 |  |
| `SpawnBurstModule()` | 467 |  |
| `void AddBurst(float time, int count, float countVariance = 0, int cycleCount = 1, float cycleInterval = 0)` | 474 |  |
| `int GetBurstCount(float systemTime)` | 487 |  |
| `override void Reset()` | 514 |  |

#### `YamaEngine.VFX.SpawnRateModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:531`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>持续发射模块: 按速率持续生成粒子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MinMaxCurve Rate` | 533 |  |
| `float RateOverDistance` | 534 |  |
| `float Accumulator` | 535 |  |
| `float DistanceAccumulator` | 536 |  |
| `SpawnRateModule(float rate = 10f)` | 538 |  |
| `int GetSpawnCount(float dt, float deltaDistance)` | 546 |  |
| `override void Reset()` | 562 |  |

#### `YamaEngine.VFX.LifetimeModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:574`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>生命周期模块: 控制粒子寿命。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MinMaxCurve MinLifetime = new MinMaxCurve(1f)` | 576 |  |
| `MinMaxCurve MaxLifetime = new MinMaxCurve(1f)` | 577 |  |
| `bool UseRandomRange` | 578 |  |
| `LifetimeModule(float minLife = 1f, float maxLife = 1f)` | 580 |  |
| `float GetLifetime(float random)` | 589 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 596 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 602 |  |

#### `YamaEngine.VFX.VelocityModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:615`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>速度模块: 初速度/方向/锥角/速度曲线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MinMaxCurve Speed = new MinMaxCurve(1f)` | 617 |  |
| `EmitterShape Shape = EmitterShape.Cone` | 618 |  |
| `float ConeAngle = 15f; // 度` | 619 |  |
| `Vector3 Direction = Vector3.UnitY` | 620 |  |
| `bool DirectionFromEmitter` | 621 |  |
| `bool RandomDirection` | 622 |  |
| `FloatCurve SpeedOverLife` | 623 |  |
| `VelocityModule(float speed = 1f)` | 625 |  |
| `Vector3 GetInitialVelocity(float randomSeed)` | 633 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 656 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 661 |  |

#### `YamaEngine.VFX.GravityModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:712`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>重力模块: 施加重力加速度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity = new Vector3(0, -9.81f, 0)` | 714 |  |
| `float GravityScale = 1f` | 715 |  |
| `bool WorldGravity` | 716 |  |
| `Vector3 Direction = new Vector3(0, -1, 0)` | 718 | summary>重力方向（ParticleDemo 兼容配置）。</summary> |
| `float Strength = 9.81f` | 720 | summary>重力强度（ParticleDemo 兼容配置）。</summary> |
| `GravityModule(float gravityY = -9.81f)` | 722 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 729 |  |

#### `YamaEngine.VFX.DragModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:737`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>空气阻力模块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LinearDrag` | 739 |  |
| `float QuadraticDrag` | 740 |  |
| `bool DragOverLife` | 741 |  |
| `FloatCurve DragCurve` | 742 |  |
| `float Drag = 0f` | 744 | summary>线性阻力系数（ParticleDemo 兼容配置）。</summary> |
| `bool Quadratic` | 746 | summary>是否启用二次阻力（ParticleDemo 兼容配置）。</summary> |
| `DragModule(float linearDrag = 0f, float quadraticDrag = 0f)` | 748 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 756 |  |

#### `YamaEngine.VFX.RotationModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:772`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>旋转模块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InitialRotationMin` | 774 |  |
| `float InitialRotationMax = MathF.PI * 2` | 775 |  |
| `bool RandomInitialRotation` | 776 |  |
| `MinMaxCurve RotationSpeed = new MinMaxCurve(0f)` | 777 |  |
| `FloatCurve RotationOverLife` | 778 |  |
| `RotationModule()` | 780 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 787 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 795 |  |

#### `YamaEngine.VFX.AlphaModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:806`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>透明度模块: 淡入/淡出曲线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InitialAlpha = 1f` | 808 |  |
| `bool FadeIn` | 809 |  |
| `float FadeInDuration = 0.2f` | 810 |  |
| `bool FadeOut` | 811 |  |
| `float FadeOutDuration = 0.5f` | 812 |  |
| `FloatCurve AlphaOverLife` | 813 |  |
| `AlphaModule()` | 815 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 821 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 826 |  |

#### `YamaEngine.VFX.CollisionModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:852`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>碰撞检测模块: 碰撞 + 弹跳/粘附/杀死。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CollisionRadius = 0.01f` | 854 |  |
| `float CollisionHeight = 0.01f` | 855 |  |
| `VFXCollisionResponse Response = VFXCollisionResponse.Bounce` | 856 |  |
| `float Bounciness = 0.5f` | 857 |  |
| `float Friction = 0.1f` | 858 |  |
| `Vector3 CollisionPlaneNormal = Vector3.UnitY` | 859 |  |
| `float CollisionPlaneOffset` | 860 |  |
| `bool UseWorldCollision` | 861 |  |
| `CollisionModule()` | 863 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 869 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 874 |  |

#### `YamaEngine.VFX.TurbulenceModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:914`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>湍流模块: 3D Curl Noise。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Strength = 1f` | 916 |  |
| `float Frequency = 1f` | 917 |  |
| `int Octaves = 3` | 918 |  |
| `float Lacunarity = 2f` | 919 |  |
| `float Persistence = 0.5f` | 920 |  |
| `float Drag = 0f` | 921 |  |
| `float TimeScale = 1f` | 923 | summary>湍流时间尺度（控制噪声场随时间演化的速度，ParticleDemo 兼容配置）。</summary> |
| `TurbulenceModule(float strength = 1f)` | 927 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 934 |  |

#### `YamaEngine.VFX.ForceModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:988`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>外力模块: 吸引/排斥/旋涡/风力场。</summary>

#### `YamaEngine.VFX.ForceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:990`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceType Type = ForceType.Attract` | 999 |  |
| `Vector3 ForcePosition = Vector3.Zero` | 1000 |  |
| `Vector3 ForceDirection = Vector3.UnitY` | 1001 |  |
| `float Strength = 10f` | 1002 |  |
| `float Radius = 10f` | 1003 |  |
| `float Falloff = 1f; // 0 = 常量, 1 = 线性衰减` | 1004 |  |
| `bool AffectsRotation` | 1005 |  |
| `float RotationStrength = 1f` | 1006 |  |
| `ForceModule()` | 1008 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 1014 |  |

#### `YamaEngine.VFX.LightModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1063`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>粒子发光模块: 粒子作为点光源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EmitLight` | 1065 |  |
| `float LightRadius = 5f` | 1066 |  |
| `float LightIntensity = 1f` | 1067 |  |
| `bool ColorFromParticle = true` | 1068 |  |
| `Vector3 LightColor = Vector3.One` | 1069 |  |
| `float IntensityOverLife = 1f` | 1070 |  |
| `bool AffectsWorld = true` | 1071 |  |
| `LightModule()` | 1073 |  |
| `Vector3 GetLightPosition(ref Particle particle)` | 1080 |  |
| `Vector3 GetLightColor(ref Particle particle)` | 1085 |  |
| `float GetLightIntensity(ref Particle particle)` | 1092 |  |

#### `YamaEngine.VFX.TrailModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1099`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>拖尾模块: 记录历史位置并渲染拖尾。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TrailRenderMode RenderMode = TrailRenderMode.Ribbon` | 1101 |  |
| `int MaxTrailPoints = 64` | 1102 |  |
| `float TrailWidth = 0.5f` | 1103 |  |
| `MinMaxCurve WidthOverLife = new MinMaxCurve(0.5f)` | 1104 |  |
| `bool ColorFromParticle = true` | 1105 |  |
| `float TrailLifetime = 0.5f` | 1106 |  |
| `int TrailSegments = 16` | 1107 |  |
| `float UpdateInterval = 0.01f` | 1108 |  |
| `float _updateTimer` | 1109 |  |
| `TrailModule()` | 1113 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 1120 |  |
| `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | 1125 |  |
| `bool TryGetTrail(int particleHash, out TrailData trail)` | 1143 |  |
| `override void Reset()` | 1148 |  |

#### `YamaEngine.VFX.SubUVModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1156`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>子纹理动画模块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Columns = 4` | 1158 |  |
| `int Rows = 4` | 1159 |  |
| `float FramesPerSecond = 30f` | 1160 |  |
| `bool RandomStartFrame` | 1161 |  |
| `bool Flipbook` | 1162 |  |
| `int RandomStartColumn` | 1163 |  |
| `int RandomStartRow` | 1164 |  |
| `SubUVModule(int columns = 4, int rows = 4)` | 1167 |  |
| `(int Column, int Row, float UVX, float UVY) GetCurrentFrame(float particleLife, float randomSeed)` | 1176 |  |
| `float GetUSize()` | 1197 |  |
| `float GetVSize()` | 1198 |  |

#### `YamaEngine.VFX.EventModule`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1202`
- 继承/泛型尾缀：`: ParticleModuleCore`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>事件模块: 死亡/碰撞事件触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void ParticleEventAction(ref Particle particle)` | 1204 |  |
| `event ParticleEventAction OnParticleDeath` | 1206 |  |
| `event ParticleEventAction OnParticleCollision` | 1207 |  |
| `event ParticleEventAction OnParticleSpawn` | 1208 |  |
| `bool FireOnDeath` | 1210 |  |
| `bool FireOnCollision` | 1211 |  |
| `bool FireOnSpawn` | 1212 |  |
| `int MaxEventsPerFrame = 10` | 1213 |  |
| `EventModule()` | 1216 |  |
| `void NotifyDeath(ref Particle particle)` | 1222 |  |
| `void NotifyCollision(ref Particle particle)` | 1231 |  |
| `void NotifySpawn(ref Particle particle)` | 1240 |  |
| `override void Update(float systemTime, float dt)` | 1248 |  |
| `override void InitializeParticle(ref Particle particle, float randomSeed)` | 1253 |  |

#### `YamaEngine.VFX.ParticleEmitter`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1266`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子发射器。管理发射逻辑和粒子生命周期。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1269 |  |
| `bool IsEnabled` | 1270 |  |
| `EmitterShape Shape` | 1273 |  |
| `float ConeAngle` | 1274 |  |
| `float SphereRadius` | 1275 |  |
| `Vector3 BoxSize` | 1276 |  |
| `float PlaneWidth` | 1277 |  |
| `float PlaneHeight` | 1278 |  |
| `Vector3 PositionOffset` | 1279 |  |
| `Vector3 RotationEuler` | 1280 |  |
| `int MaxParticles` | 1283 |  |
| `ParticleSimulationSpace SimulationSpace` | 1284 |  |
| `VFXParticleRenderMode RenderMode` | 1287 |  |
| `VFXParticleSortMode SortMode` | 1288 |  |
| `bool CastShadows` | 1289 |  |
| `bool ReceiveShadows` | 1290 |  |
| `string MaterialAsset` | 1291 |  |
| `string MeshAsset` | 1292 |  |
| `float SystemTime` | 1295 |  |
| `int ActiveParticleCount` | 1296 |  |
| `Vector3 GetSpawnPosition(float randomSeed)` | 1299 | summary>生成粒子在指定形状内的位置。</summary> |
| `void Tick(float dt)` | 1391 |  |
| `void SetActiveCount(int count)` | 1397 |  |
| `void Reset()` | 1402 |  |

#### `YamaEngine.VFX.ParticleLODLevel`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1414`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>粒子 LOD 级别。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 1416 |  |
| `float MaxDistance` | 1417 |  |
| `float RateMultiplier` | 1418 |  |
| `float SizeMultiplier` | 1419 |  |
| `bool DisableTrails` | 1420 |  |
| `bool DisableCollision` | 1421 |  |

#### `YamaEngine.VFX.ParticleLODSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1425`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>粒子 LOD 系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ParticleLODLevel> LODLevels = new List<ParticleLODLevel>` | 1427 |  |
| `bool ForceLOD` | 1435 |  |
| `int ForcedLODLevel` | 1436 |  |
| `int CurrentLOD` | 1438 |  |
| `ParticleLODLevel EvaluateLOD(float distance)` | 1440 |  |

#### `YamaEngine.VFX.BoundingFrustum`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1467`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>视锥体 (简化)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 Matrix` | 1469 |  |
| `BoundingFrustum(Matrix4x4 viewProjection)` | 1471 |  |
| `bool Contains(Vector3 point)` | 1476 |  |
| `ContainmentType IntersectsSphere(Vector3 center, float radius)` | 1487 |  |

#### `YamaEngine.VFX.ContainmentType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1503`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>包含类型。</summary>

#### `YamaEngine.VFX.ParticleCullingSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>粒子剔除系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxDistance` | 1513 |  |
| `float MinScreenSize` | 1514 |  |
| `bool EnableFrustumCulling` | 1515 |  |
| `bool EnableDistanceCulling` | 1516 |  |
| `bool EnableScreenSizeCulling` | 1517 |  |
| `BoundingFrustum CurrentFrustum` | 1518 |  |
| `int CulledCount` | 1519 |  |
| `int TotalChecked` | 1520 |  |
| `bool IsVisible(ref Particle particle, Vector3 cameraPos, ref Matrix4x4 viewProj)` | 1522 |  |
| `void ResetStats()` | 1550 |  |

#### `YamaEngine.VFX.ParticlePool`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1562`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>循环缓冲区粒子池。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 1570 |  |
| `int AliveCount` | 1571 |  |
| `int DeadCount` | 1572 |  |
| `float Utilization` | 1573 |  |
| `Span<Particle> Particles` | 1574 |  |
| `ParticlePool(int capacity)` | 1576 |  |
| `bool TrySpawn(out int index, out Particle particle)` | 1592 | summary>从池中获取一个死亡粒子槽位，返回索引和引用。</summary> |
| `void Kill(int index)` | 1619 | summary>杀死一个粒子。</summary> |
| `void KillDeadParticles()` | 1630 | summary>批量杀死。</summary> |
| `List<int> GetAliveIndices(List<int> buffer)` | 1643 | summary>获取活着的粒子索引列表。</summary> |
| `void Reset()` | 1655 | summary>重置池。</summary> |

#### `YamaEngine.VFX.ParticleSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ParticleSystem.cs:1675`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 粒子系统。管理发射器列表、模块列表、粒子池和更新逻辑。 / 类似 UE FlowVFX System / Unity VFX Graph。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SystemName` | 1678 |  |
| `bool IsPlaying` | 1679 |  |
| `bool IsPaused` | 1680 |  |
| `ParticleComputeMode ComputeMode` | 1681 |  |
| `bool Looping` | 1682 |  |
| `float Duration` | 1683 |  |
| `readonly List<ParticleEmitter> Emitters = new List<ParticleEmitter>()` | 1685 |  |
| `readonly List<ParticleModuleCore> Modules = new List<ParticleModuleCore>()` | 1686 |  |
| `readonly List<ParticleModuleCore> SpawnModules = new List<ParticleModuleCore>()` | 1687 |  |
| `readonly List<ParticleModuleCore> UpdateModules = new List<ParticleModuleCore>()` | 1688 |  |
| `readonly List<ParticleModuleCore> RenderModules = new List<ParticleModuleCore>()` | 1689 |  |
| `int MaxTotalParticles` | 1692 |  |
| `ParticlePool Pool` | 1693 |  |
| `ParticleLODSystem LODSystem` | 1696 |  |
| `ParticleCullingSystem CullingSystem` | 1697 |  |
| `float SystemTime` | 1700 |  |
| `int TotalActiveParticles` | 1701 |  |
| `Vector3 WorldPosition` | 1702 |  |
| `Quaternion WorldRotation` | 1703 |  |
| `int TotalSpawnedThisFrame` | 1706 |  |
| `int TotalKilledThisFrame` | 1707 |  |
| `float LastFrameGPUTime` | 1708 |  |
| `float LastFrameCPUTime` | 1709 |  |
| `ParticleSystem(int maxParticles = 50000)` | 1715 |  |
| `void AddEmitter(ParticleEmitter emitter)` | 1722 | summary>添加发射器。</summary> |
| `void AddModule(ParticleModuleCore module)` | 1728 | summary>添加模块 (自动分类到对应管线阶段)。</summary> |
| `bool RemoveModule(ParticleModuleCore module)` | 1749 | summary>移除模块。</summary> |
| `T FindModule<T>(string name) where T : ParticleModuleCoreCore` | 1760 | summary>按名称查找模块。</summary> |
| `void Play()` | 1771 | summary>播放系统。</summary> |
| `void Pause()` | 1778 | summary>暂停系统。</summary> |
| `void Stop()` | 1784 | summary>停止并重置系统。</summary> |
| `void Reset()` | 1792 | summary>重置系统。</summary> |
| `void Update(float dt, Vector3 cameraPosition, ref Matrix4x4 viewProjection)` | 1811 | summary> |
| `ref Particle GetParticleRef(int index)` | 1970 |  |
| `void SetParticle(int index, in Particle particle)` | 1977 |  |
| `void GetVisibleParticles(Vector3 cameraPos, ref Matrix4x4 viewProj, List<int> visibleIndices)` | 1983 | summary>获取排序后的可见粒子列表 (用于渲染)。</summary> |
| `void SwitchToGPU()` | 2034 | summary>切换到 GPU 计算模式。</summary> |
| `void SwitchToCPU()` | 2042 | summary>切换到 CPU 计算模式。</summary> |

### 源文件 `YamaEngine/VFX/PostProcessSystem.cs`

该文件 1295 行；下列 35 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Rendering`

#### `YamaEngine.VFX.VolumeShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>后处理体积形状。</summary>

#### `YamaEngine.VFX.VolumeBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>后处理体积混合模式。</summary>

#### `YamaEngine.VFX.PostProcessRenderContext`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>后处理效果渲染上下文。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ScreenWidth` | 51 |  |
| `int ScreenHeight` | 52 |  |
| `float DeltaTime` | 53 |  |
| `float SystemTime` | 54 |  |
| `Matrix4x4 ViewProjection` | 55 |  |
| `Matrix4x4 InverseViewProjection` | 56 |  |
| `Matrix4x4 PrevViewProjection` | 57 |  |
| `Vector3 CameraPosition` | 58 |  |
| `Vector2 CameraForward` | 59 |  |
| `float CurrentExposure` | 60 |  |
| `float BlendWeight` | 61 |  |
| `float GlobalIntensity` | 62 |  |
| `object RenderDevice` | 63 |  |

#### `YamaEngine.VFX.RenderTexture`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>纹理资源 (抽象)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 69 |  |
| `int Height` | 70 |  |
| `string Format` | 71 |  |
| `object NativeResource` | 72 |  |
| `bool IsTemporary` | 73 |  |

#### `YamaEngine.VFX.PostProcessEffect`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 后处理效果基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EffectName` | 81 |  |
| `bool Enabled` | 82 |  |
| `int ExecutionOrder` | 83 |  |
| `float Intensity` | 84 |  |
| `float BlendWeight` | 85 |  |
| `bool RequiresHalfResolution` | 86 |  |
| `bool RequiresMotionVectors` | 87 |  |
| `abstract void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 90 | summary>渲染效果。</summary> |
| `virtual void Release()` | 93 | summary>释放资源。</summary> |
| `virtual string GetConfig()` | 96 | summary>获取配置字符串 (用于序列化)。</summary> |

#### `YamaEngine.VFX.PostProcessVolume`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 后处理体积。决定一片空间内生效的后处理效果集合及其混合权重。 / 全局体积 (IsGlobal=true) 恒有效；局部体积用 AABB 判定点是否包含。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 106 | summary>体积名称。</summary> |
| `bool IsEnabled` | 108 | summary>是否启用。</summary> |
| `int Priority` | 110 | summary>优先级（高者在前，用于混合排序）。</summary> |
| `float BlendWeight` | 112 | summary>整体混合权重。</summary> |
| `float GlobalIntensity` | 114 | summary>全局强度。</summary> |
| `List<PostProcessEffect> Effects` | 116 | summary>体积内生效的效果列表。</summary> |
| `bool IsGlobal` | 119 | summary>是否为全局体积（作用于全场景）。</summary> |
| `Vector3 Center` | 121 | summary>局部体积包围盒中心。</summary> |
| `Vector3 Extent` | 123 | summary>局部体积包围盒半尺寸。</summary> |
| `bool ContainsPoint(Vector3 point)` | 126 | summary>判断某点是否位于体积内。</summary> |
| `void AddEffect(PostProcessEffect effect)` | 134 | summary>添加一个效果到体积。</summary> |

#### `YamaEngine.VFX.BloomEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:142`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>辉光效果 (多 Pass 降采样+升采样)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold` | 144 |  |
| `new float Intensity` | 145 |  |
| `float Scatter` | 146 |  |
| `float DirtIntensity` | 147 |  |
| `string DirtTexture` | 148 |  |
| `Vector3 BloomTint` | 149 |  |
| `float[] MipContributions` | 150 |  |
| `float MaxBlurRadius` | 151 |  |
| `int DownsamplePasses` | 152 |  |
| `bool UseHQ` | 153 |  |
| `BloomEffect()` | 155 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 162 |  |

#### `YamaEngine.VFX.ToneMappingOperator`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>色调映射操作符。</summary>

#### `YamaEngine.VFX.ToneMappingEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:190`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>色调映射效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ToneMappingOperator Operator` | 192 |  |
| `float ExposureBias` | 193 |  |
| `bool ApplySRGB` | 194 |  |
| `float CustomWhitePoint` | 195 |  |
| `float CustomBlackPoint` | 196 |  |
| `float Contrast` | 197 |  |
| `float A = 2.51f, B = 0.03f, C = 2.43f, D = 0.59f, E = 0.14f` | 200 |  |
| `ToneMappingEffect()` | 202 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 209 |  |
| `Vector3 TonemapColor(Vector3 color, float exposure)` | 216 | summary>CPU 端色调映射采样 (用于预览)。</summary> |

#### `YamaEngine.VFX.ExposureEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:273`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>曝光效果 (手动/自动曝光)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ManualEV` | 275 |  |
| `bool AutoExposure` | 276 |  |
| `float TargetBrightness` | 277 |  |
| `float AdaptationSpeed` | 278 |  |
| `float MinEV` | 279 |  |
| `float MaxEV` | 280 |  |
| `float CurrentEV` | 281 |  |
| `float HistogramLowPercent` | 282 |  |
| `float HistogramHighPercent` | 283 |  |
| `float SpeedUp` | 284 |  |
| `float SpeedDown` | 285 |  |
| `ExposureEffect()` | 287 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 293 |  |
| `void UpdateAutoExposure(float dt, float averageLuminance)` | 298 |  |

#### `YamaEngine.VFX.ColorGradingEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:319`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>颜色分级效果 (Lift/Gamma/Gain + 温度/饱和度/对比度)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Lift` | 321 |  |
| `Vector4 Gamma` | 322 |  |
| `Vector4 Gain` | 323 |  |
| `Vector4 Offset` | 324 |  |
| `Vector4 Slope` | 325 |  |
| `Vector4 Power` | 326 |  |
| `float Temperature` | 327 |  |
| `float Tint` | 328 |  |
| `float Saturation` | 329 |  |
| `float Contrast` | 330 |  |
| `float HueShift` | 331 |  |
| `bool UseLegacyMode` | 332 |  |
| `ColorGradingEffect()` | 334 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 340 |  |
| `Vector4 GradeColor(Vector4 color)` | 346 | summary>CPU 端颜色分级 (用于预览/LUT 生成)。</summary> |

#### `YamaEngine.VFX.VignetteEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:397`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>暗角效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new float Intensity` | 399 |  |
| `float Smoothness` | 400 |  |
| `float Roundness` | 401 |  |
| `Vector4 Color` | 402 |  |
| `bool Rounded` | 403 |  |
| `bool Invert` | 404 |  |
| `string CustomMask` | 405 |  |
| `VignetteEffect()` | 407 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 413 |  |

#### `YamaEngine.VFX.DepthOfFieldEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:424`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>景深效果 (散景)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FocusDistance` | 426 |  |
| `float FocusRange` | 427 |  |
| `float NearFocusStart` | 428 |  |
| `float NearFocusEnd` | 429 |  |
| `float FarFocusStart` | 430 |  |
| `float FarFocusEnd` | 431 |  |
| `float FNumber` | 432 |  |
| `float FocalLength` | 433 |  |
| `float MaxBokehRadius` | 434 |  |
| `int BokehQuality` | 435 |  |
| `bool HexagonalBokeh` | 436 |  |
| `bool PhysicalCamera` | 437 |  |
| `float NearTransitionWidth` | 438 |  |
| `float FarTransitionWidth` | 439 |  |
| `DepthOfFieldEffect()` | 441 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 448 |  |
| `float GetCircleOfConfusion(float depth)` | 454 |  |

#### `YamaEngine.VFX.MotionBlurEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:471`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>运动模糊效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new float Intensity` | 473 |  |
| `float MaxRadius` | 474 |  |
| `bool ObjectMotionBlur` | 475 |  |
| `bool CameraMotionBlur` | 476 |  |
| `int SampleCount` | 477 |  |
| `MotionBlurEffect()` | 479 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 486 |  |

#### `YamaEngine.VFX.SSAOEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:497`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>屏幕空间环境光遮蔽。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 499 |  |
| `float Bias` | 500 |  |
| `new float Intensity` | 501 |  |
| `int SampleCount` | 502 |  |
| `float Falloff` | 503 |  |
| `float Thickness` | 504 |  |
| `int Quality` | 505 |  |
| `bool UseDepthNormals` | 506 |  |
| `float DistanceScale` | 507 |  |
| `bool TemporalFilter` | 508 |  |
| `float BlurSharpness` | 509 |  |
| `SSAOEffect()` | 511 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 518 |  |

#### `YamaEngine.VFX.SSREffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:531`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>屏幕空间反射。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxSteps` | 533 |  |
| `float MaxDistance` | 534 |  |
| `float Thickness` | 535 |  |
| `float RoughnessThreshold` | 536 |  |
| `new float Intensity` | 537 |  |
| `bool TemporalFilter` | 538 |  |
| `float StepSize` | 539 |  |
| `int Quality` | 540 |  |
| `bool TraceBehind` | 541 |  |
| `SSREffect()` | 543 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 550 |  |

#### `YamaEngine.VFX.MotionVectorsEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:561`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>运动矢量生成。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool GenerateObjectMotion` | 563 |  |
| `bool GenerateCameraMotion` | 564 |  |
| `MotionVectorsEffect()` | 566 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 572 |  |

#### `YamaEngine.VFX.LensDistortionEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:583`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>镜头畸变效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BarrelIntensity` | 585 |  |
| `float PincushionIntensity` | 586 |  |
| `float Scale` | 587 |  |
| `Vector2 Center` | 588 |  |
| `LensDistortionEffect()` | 590 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 596 |  |

#### `YamaEngine.VFX.LensFlareEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:607`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>镜头光晕效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold` | 609 |  |
| `new float Intensity` | 610 |  |
| `float GhostCount` | 611 |  |
| `float GhostSpread` | 612 |  |
| `float ChromaticAberration` | 613 |  |
| `float HaloIntensity` | 614 |  |
| `float HaloSize` | 615 |  |
| `bool HexagonalDiffraction` | 616 |  |
| `float FlareSize` | 617 |  |
| `bool ScreenSpace` | 618 |  |
| `string FlareTexture` | 619 |  |
| `LensFlareEffect()` | 621 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 627 |  |

#### `YamaEngine.VFX.FilmGrainEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:638`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>胶片颗粒效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new float Intensity` | 640 |  |
| `float Size` | 641 |  |
| `float LuminanceResponse` | 642 |  |
| `float AnimationSpeed` | 643 |  |
| `float MinIntensity` | 644 |  |
| `float MaxIntensity` | 645 |  |
| `FilmGrainEffect()` | 647 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 653 |  |

#### `YamaEngine.VFX.ChromaticAberrationEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:664`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>色差效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new float Intensity` | 666 |  |
| `Vector2 Direction` | 667 |  |
| `bool Radial` | 668 |  |
| `bool FastMode` | 669 |  |
| `ChromaticAberrationEffect()` | 671 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 677 |  |

#### `YamaEngine.VFX.SharpenEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:688`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>锐化效果 (Unsharp Mask)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Amount` | 690 |  |
| `float Radius` | 691 |  |
| `bool OnlyEdgeSharpen` | 692 |  |
| `SharpenEffect()` | 694 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 700 |  |

#### `YamaEngine.VFX.FXAAEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:711`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>快速近似抗锯齿。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SubpixelQuality` | 713 |  |
| `float EdgeThreshold` | 714 |  |
| `float EdgeThresholdMin` | 715 |  |
| `float CornerRounding` | 716 |  |
| `bool FastMode` | 717 |  |
| `FXAAEffect()` | 719 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 725 |  |

#### `YamaEngine.VFX.TAAEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:736`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>时间抗锯齿。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float JitterSpread` | 738 |  |
| `float SharpenStrength` | 739 |  |
| `float SharpenClamp` | 740 |  |
| `int SampleCount` | 741 |  |
| `float BlendFactor` | 742 |  |
| `bool GhostRejection` | 743 |  |
| `float HistoryWeight` | 744 |  |
| `bool UseMotionVectors` | 745 |  |
| `TAAEffect()` | 751 |  |
| `Vector2 GetJitterOffset()` | 758 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 767 |  |

#### `YamaEngine.VFX.CasEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:778`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>对比度自适应锐化 (AMD CAS)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Sharpness` | 780 |  |
| `bool CustomSharpeningPass` | 781 |  |
| `CasEffect()` | 783 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 789 |  |

#### `YamaEngine.VFX.FSREffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:800`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>保真度超分辨率 (AMD FSR 1.0)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Sharpness` | 802 |  |
| `float InputScale` | 803 |  |

#### `YamaEngine.VFX.FSRQualityPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:804`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FSRQualityPreset QualityPreset` | 811 |  |
| `FSREffect()` | 813 |  |
| `void SetPreset(FSRQualityPreset preset)` | 820 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 826 |  |

#### `YamaEngine.VFX.DLSSFakeEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:838`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>DLSS 占位接口 (需要 NVIDIA SDK)。</summary>

#### `YamaEngine.VFX.DLSSQualityPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:840`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DLSSQualityPreset QualityPreset` | 847 |  |
| `bool IsAvailable` | 848 |  |
| `string DriverVersion` | 849 |  |
| `DLSSFakeEffect()` | 851 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 858 |  |

#### `YamaEngine.VFX.MotionVectorBlur`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:870`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>运动矢量模糊。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new float Intensity` | 872 |  |
| `float MaxVelocity` | 873 |  |
| `MotionVectorBlur()` | 875 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 882 |  |

#### `YamaEngine.VFX.ColorLookupEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:893`
- 继承/泛型尾缀：`: PostProcessEffect`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>颜色查找表 (3D LUT)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LutTexture` | 895 |  |
| `float Contribution` | 896 |  |
| `float LutSize` | 897 |  |
| `Vector4 Tint` | 898 |  |
| `bool ConvertToLog` | 899 |  |
| `ColorLookupEffect()` | 901 |  |
| `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 907 |  |

#### `YamaEngine.VFX.PostProcessChain`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:918`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>后处理效果链。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ChainName` | 923 |  |
| `bool Enabled` | 924 |  |
| `void AddEffect(PostProcessEffect effect)` | 927 | summary>添加效果到链。</summary> |
| `bool RemoveEffect(PostProcessEffect effect)` | 934 | summary>移除效果。</summary> |
| `IReadOnlyList<PostProcessEffect> GetEffects()` | 937 | summary>获取所有效果。</summary> |
| `T FindEffect<T>() where T : PostProcessEffect` | 940 | summary>查找效果。</summary> |
| `bool RequiresMotionVectors()` | 948 | summary>检查是否需要运动矢量。</summary> |
| `bool RequiresHalfResolution()` | 956 | summary>检查是否需要半分辨率。</summary> |
| `void Execute(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | 964 | summary>执行效果链。</summary> |
| `void Release()` | 1016 | summary>释放资源。</summary> |

#### `YamaEngine.VFX.PostProcessProfile`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:1029`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>后处理配置文件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProfileName` | 1031 |  |
| `Dictionary<string, Dictionary<string, object>> EffectSettings` | 1032 |  |
| `void SaveEffectSettings(PostProcessEffect effect)` | 1036 | summary>保存效果设置到 Profile。</summary> |
| `bool LoadEffectSettings(PostProcessEffect effect)` | 1048 | summary>加载效果设置。</summary> |
| `PostProcessProfile Clone()` | 1066 | summary>克隆 Profile。</summary> |
| `void Reset()` | 1077 | summary>重置所有效果到默认值。</summary> |

#### `YamaEngine.VFX.PostProcessManager`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:1088`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>全局后处理管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PostProcessChain MasterChain` | 1095 |  |
| `PostProcessProfile CurrentProfile` | 1096 |  |
| `PostProcessProfile PendingProfile` | 1097 |  |
| `bool EnablePostProcessing` | 1100 |  |
| `float ProfileBlendTime` | 1101 |  |
| `float GlobalIntensityMultiplier` | 1106 |  |
| `bool OverrideVolume` | 1107 |  |
| `PostProcessVolume OverrideVolumeInstance` | 1108 |  |
| `PostProcessRenderContext RenderContext` | 1111 |  |
| `int VolumeCount` | 1113 |  |
| `int ActiveVolumeCount` | 1114 |  |
| `void RegisterVolume(PostProcessVolume volume)` | 1117 | summary>注册体积。</summary> |
| `bool UnregisterVolume(PostProcessVolume volume)` | 1123 | summary>注销体积。</summary> |
| `void SetupDefaultChain()` | 1126 | summary>创建默认效果链。</summary> |
| `void CollectActiveVolumes(Vector3 cameraPosition)` | 1150 | summary>收集活动体积 (按优先级排序)。</summary> |
| `void BlendActiveVolumes()` | 1174 | summary>混合活动体积的效果参数到 MasterChain。</summary> |
| `void Render(RenderTexture source, RenderTexture destination, Vector3 cameraPosition)` | 1193 | summary>执行后处理。</summary> |
| `void SwitchProfile(PostProcessProfile newProfile)` | 1229 | summary>切换 Profile (带过渡)。</summary> |
| `void ApplyProfile(PostProcessProfile profile)` | 1257 | summary>从 Profile 应用效果设置。</summary> |
| `void SaveToProfile(PostProcessProfile profile)` | 1266 | summary>保存当前设置到 Profile。</summary> |
| `void UpdateAutoExposure(float dt, float averageLuminance)` | 1275 | summary>更新自动曝光。</summary> |

#### `YamaEngine.VFX.PostProcessChainExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/VFX/PostProcessSystem.cs:1284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>PostProcessChain 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PostProcessEffect FindEffectByType(this PostProcessChain chain, Type effectType)` | 1286 |  |

### 源文件 `YamaEngine/VFX/ScreenEffectSystem.cs`

该文件 881 行；下列 15 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.VFX.ScreenEffect`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 屏幕特效基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EffectName` | 29 |  |
| `bool Enabled` | 30 |  |
| `bool IsActive` | 31 |  |
| `float Intensity` | 32 |  |
| `float Duration` | 33 |  |
| `float Elapsed` | 34 |  |
| `abstract void Update(float dt)` | 37 | summary>更新特效。</summary> |
| `abstract void Render(object renderContext)` | 40 | summary>渲染特效。</summary> |
| `virtual void Trigger()` | 43 | summary>触发特效。</summary> |
| `virtual void Stop()` | 46 | summary>停止特效。</summary> |
| `virtual bool IsFinished` | 49 | summary>特效是否完成。</summary> |
| `void AdvanceTime(float dt)` | 51 |  |

#### `YamaEngine.VFX.DamageIndicatorEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:59`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>受伤方向指示器。</summary>

#### `YamaEngine.VFX.DamageIndicator`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 DamageSourcePosition` | 63 |  |
| `float DamageAmount` | 64 |  |
| `Vector4 Color` | 65 |  |
| `float PulseSpeed` | 66 |  |
| `float PulseIntensity` | 67 |  |
| `float Elapsed` | 68 |  |
| `float Duration` | 69 |  |
| `bool IsCritical` | 70 |  |
| `int MaxIndicators` | 74 |  |
| `float IndicatorRadius` | 75 |  |
| `float IndicatorSize` | 76 |  |
| `float FadeDuration` | 77 |  |
| `float CriticalFlashDuration` | 78 |  |
| `Vector4 NormalColor` | 79 |  |
| `Vector4 CriticalColor` | 80 |  |
| `DamageIndicatorEffect()` | 82 |  |
| `void AddDamage(Vector3 sourcePosition, float damageAmount, bool isCritical = false)` | 89 | summary>添加伤害指示。</summary> |
| `override void Update(float dt)` | 107 |  |
| `override void Render(object renderContext)` | 119 |  |
| `IReadOnlyList<DamageIndicator> GetIndicators()` | 124 |  |

#### `YamaEngine.VFX.ScreenBloodEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:132`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>屏幕血迹效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BloodAmount` | 134 |  |
| `float BloodIntensity` | 135 |  |
| `Vector4 BloodColor` | 136 |  |
| `float DripSpeed` | 137 |  |
| `string BloodTexture` | 138 |  |
| `float DesaturationAmount` | 139 |  |
| `float VignetteIntensity` | 140 |  |
| `float EdgeDarkening` | 141 |  |
| `float RecoverySpeed` | 142 |  |
| `ScreenBloodEffect()` | 144 |  |
| `override void Trigger()` | 150 |  |
| `override void Update(float dt)` | 156 |  |
| `override void Render(object renderContext)` | 169 |  |

#### `YamaEngine.VFX.ScreenFlashEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:180`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>全屏闪光效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 FlashColor` | 182 |  |
| `float FlashIntensity` | 183 |  |
| `float FadeSpeed` | 184 |  |
| `bool FadeOut` | 185 |  |
| `float CurrentAlpha` | 186 |  |
| `ScreenFlashEffect()` | 188 |  |
| `void TriggerFlash(Vector4 color, float intensity, float duration)` | 194 |  |
| `void WhiteFlash(float intensity = 1f, float duration = 0.5f)` | 203 | summary>白色闪光。</summary> |
| `void RedFlash(float intensity = 0.8f, float duration = 0.3f)` | 207 | summary>红色闪光 (受伤反馈)。</summary> |
| `override void Update(float dt)` | 210 |  |
| `override void Render(object renderContext)` | 222 |  |

#### `YamaEngine.VFX.ScreenShakeSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:236`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 屏幕震动系统。 / 支持多震动叠加、衰减、随机偏移。

#### `YamaEngine.VFX.ShakeParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Amplitude` | 240 |  |
| `float Frequency` | 241 |  |
| `float Duration` | 242 |  |
| `float Elapsed` | 243 |  |
| `float Decay` | 244 |  |
| `Vector3 Offset` | 245 |  |
| `Quaternion RotationOffset` | 246 |  |
| `float RandomSeed` | 247 |  |
| `bool UsePerlinNoise` | 248 |  |
| `bool AffectsFOV` | 249 |  |
| `float FOVOffset` | 250 |  |
| `Vector3 CurrentOffset` | 258 |  |
| `Quaternion CurrentRotation` | 259 |  |
| `float CurrentFOVOffset` | 260 |  |
| `bool IsShaking` | 261 |  |
| `ScreenShakeSystem()` | 263 |  |
| `void Shake(float amplitude, float frequency, float duration, float decay = 1f)` | 270 | summary>触发简单屏幕震动。</summary> |
| `void PerlinShake(float amplitude, float frequency, float duration, float decay = 1f)` | 285 | summary>触发 Perlin 噪声震动 (更自然)。</summary> |
| `void ShakeWithFOV(float amplitude, float frequency, float duration, float fovOffset)` | 300 | summary>带 FOV 偏移的震动。</summary> |
| `override void Update(float dt)` | 316 |  |
| `override void Render(object renderContext)` | 375 |  |

#### `YamaEngine.VFX.SlowMotionEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:393`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 慢动作效果。时间缩放/插值/触发/恢复。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeScale` | 395 |  |
| `float TargetTimeScale` | 396 |  |
| `float TransitionSpeed` | 397 |  |
| `float RecoverySpeed` | 398 |  |
| `bool AutoRecover` | 399 |  |
| `float SlowMotionDuration` | 400 |  |
| `float AudioPitchScale` | 405 |  |
| `bool AffectAudio` | 406 |  |
| `float RadialBlurIntensity` | 409 |  |
| `float ChromaticAberration` | 410 |  |
| `float SaturationBoost` | 411 |  |
| `float VignetteBoost` | 412 |  |
| `SlowMotionEffect()` | 414 |  |
| `void EnterSlowMotion(float timeScale = 0.2f, float duration = 2f)` | 421 | summary>触发慢动作。</summary> |
| `void ExitSlowMotion()` | 431 | summary>退出慢动作。</summary> |
| `override void Update(float dt)` | 436 |  |
| `override void Render(object renderContext)` | 466 |  |
| `float GetScaledDeltaTime(float dt)` | 471 |  |

#### `YamaEngine.VFX.RadialBlurEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:481`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 径向模糊效果 (速度线/冲击波)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Center` | 483 |  |
| `new float Intensity` | 484 |  |
| `float Width` | 485 |  |
| `float Falloff` | 486 |  |
| `int SampleCount` | 487 |  |
| `bool Animate` | 488 |  |
| `float AnimationSpeed` | 489 |  |
| `bool IsShockwave` | 490 |  |
| `float ShockwaveRadius` | 491 |  |
| `float ShockwaveWidth` | 492 |  |
| `float ShockwaveSpeed` | 493 |  |
| `RadialBlurEffect()` | 495 |  |
| `void TriggerSpeedLines(float intensity, float duration, Vector2? center = null)` | 502 | summary>触发速度线效果。</summary> |
| `void TriggerShockwave(Vector2 center, float width, float speed, float duration)` | 512 | summary>触发冲击波效果。</summary> |
| `override void Update(float dt)` | 523 |  |
| `override void Render(object renderContext)` | 535 |  |

#### `YamaEngine.VFX.HeatDistortionEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:546`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>热空气扭曲效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DistortionStrength` | 548 |  |
| `float NoiseScale` | 549 |  |
| `float NoiseSpeed` | 550 |  |
| `string NoiseTexture` | 551 |  |
| `Vector4 DistortionMask` | 552 |  |
| `bool UseHeatMap` | 553 |  |
| `Vector3 HeatSourcePosition` | 554 |  |
| `float HeatRadius` | 555 |  |
| `HeatDistortionEffect()` | 557 |  |
| `override void Update(float dt)` | 563 |  |
| `override void Render(object renderContext)` | 569 |  |

#### `YamaEngine.VFX.TransitionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:580`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>屏幕过渡类型。</summary>

#### `YamaEngine.VFX.ScreenTransitionEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:599`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 屏幕过渡效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransitionType Type` | 601 |  |
| `Vector4 Color` | 602 |  |
| `string MaskTexture` | 603 |  |
| `float EdgeSoftness` | 604 |  |
| `float EdgeWidth` | 605 |  |
| `bool UseNoiseDissolve` | 606 |  |
| `float NoiseScale` | 607 |  |
| `Vector2 CircleCenter` | 608 |  |
| `event Action OnTransitionStart` | 611 |  |
| `event Action OnTransitionHalf` | 612 |  |
| `event Action OnTransitionComplete` | 613 |  |
| `ScreenTransitionEffect()` | 616 |  |
| `void FadeToBlack(float duration)` | 623 | summary>执行淡出到黑色。</summary> |
| `void FadeFromBlack(float duration)` | 632 | summary>执行从黑色淡入。</summary> |
| `void DissolveTransition(float duration, string mask = null)` | 641 | summary>执行溶解过渡。</summary> |
| `void CircleOpenTransition(float duration, Vector2? center = null)` | 650 | summary>执行圆形展开过渡。</summary> |
| `override void Trigger()` | 658 |  |
| `override void Update(float dt)` | 665 |  |
| `override void Render(object renderContext)` | 684 |  |
| `float GetProgress()` | 690 | summary>获取当前过渡进度 [0..1]。</summary> |

#### `YamaEngine.VFX.WaterDropletEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:698`
- 继承/泛型尾缀：`: ScreenEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>水滴效果。</summary>

#### `YamaEngine.VFX.WaterDroplet`

- 类别：`public struct`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:700`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.VFX`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 702 |  |
| `float Size` | 703 |  |
| `float RefractionStrength` | 704 |  |
| `float Life` | 705 |  |
| `float MaxLife` | 706 |  |
| `float Velocity` | 707 |  |
| `float RandomSeed` | 708 |  |
| `bool IsDripping` | 709 |  |
| `int MaxDroplets` | 712 |  |
| `float SpawnRate` | 713 |  |
| `float MinSize` | 714 |  |
| `float MaxSize` | 715 |  |
| `float Refraction` | 716 |  |
| `float EvaporationTime` | 717 |  |
| `float DripSpeed` | 718 |  |
| `float DripAcceleration` | 719 |  |
| `WaterDropletEffect()` | 724 |  |
| `void Splash(Vector2 position, int count = 5, float spread = 0.1f)` | 731 | summary>溅射水滴 (从指定位置)。</summary> |
| `override void Update(float dt)` | 753 |  |
| `override void Render(object renderContext)` | 803 |  |
| `IReadOnlyList<WaterDroplet> GetDroplets()` | 808 |  |

#### `YamaEngine.VFX.ScreenEffectManager`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/ScreenEffectSystem.cs:816`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>屏幕特效管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DamageIndicatorEffect DamageIndicator` | 820 |  |
| `ScreenBloodEffect ScreenBlood` | 821 |  |
| `ScreenFlashEffect ScreenFlash` | 822 |  |
| `ScreenShakeSystem ScreenShake` | 823 |  |
| `SlowMotionEffect SlowMotion` | 824 |  |
| `RadialBlurEffect RadialBlur` | 825 |  |
| `HeatDistortionEffect HeatDistortion` | 826 |  |
| `ScreenTransitionEffect ScreenTransition` | 827 |  |
| `WaterDropletEffect WaterDroplets` | 828 |  |
| `ScreenEffectManager()` | 830 |  |
| `void AddEffect(ScreenEffect effect)` | 844 | summary>添加自定义效果。</summary> |
| `bool RemoveEffect(ScreenEffect effect)` | 847 | summary>移除效果。</summary> |
| `void Update(float dt)` | 850 | summary>更新所有效果。</summary> |
| `void Render(object renderContext)` | 861 | summary>渲染所有活跃效果。</summary> |
| `float GetCurrentTimeScale()` | 871 | summary>获取当前时间缩放。</summary> |
| `Vector3 GetCameraOffset()` | 874 | summary>获取当前屏幕偏移 (震动)。</summary> |
| `float GetFOVOffset()` | 877 | summary>获取当前 FOV 偏移 (震动)。</summary> |

### 源文件 `YamaEngine/VFX/WeatherSystem.cs`

该文件 798 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.VFX.WeatherType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>天气类型枚举。</summary>

#### `YamaEngine.VFX.Season`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>季节枚举。</summary>

#### `YamaEngine.VFX.TimeOfDay`

- 类别：`public enum`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>一天中的时段。</summary>

#### `YamaEngine.VFX.WeatherParameters`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>天气参数集合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WeatherType Type` | 69 |  |
| `float Temperature` | 72 |  |
| `float Humidity` | 73 |  |
| `float Pressure` | 74 |  |
| `float Visibility` | 75 |  |
| `float CloudCoverage` | 76 |  |
| `float WindSpeed` | 79 |  |
| `float WindDirection` | 80 |  |
| `float GustSpeed` | 81 |  |
| `float GustInterval` | 82 |  |
| `float Turbulence` | 83 |  |
| `float PrecipitationIntensity` | 86 |  |
| `float PrecipitationSize` | 87 |  |
| `float SnowAccumulation` | 88 |  |
| `float FogDensity` | 91 |  |
| `float FogHeight` | 92 |  |
| `Vector3 FogColor` | 93 |  |
| `float LightningFrequency` | 96 |  |
| `float LightningIntensity` | 97 |  |
| `float SunIntensity` | 100 |  |
| `float AmbientIntensity` | 101 |  |
| `Vector3 SkyColor` | 102 |  |
| `Vector3 SunColor` | 103 |  |
| `float SkyBrightness` | 104 |  |
| `Vector3 GetWindDirectionVector()` | 107 | summary>获取风向向量。</summary> |
| `static WeatherParameters Lerp(WeatherParameters a, WeatherParameters b, float t)` | 114 | summary>线性插值两组天气参数。</summary> |
| `static WeatherParameters CreatePreset(WeatherType type)` | 146 | summary>创建预设天气参数。</summary> |

#### `YamaEngine.VFX.WeatherVolume`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:226`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 天气体积区域。不同区域可以有不同天气。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 228 |  |
| `Guid Id` | 229 |  |
| `bool IsEnabled` | 230 |  |
| `Vector3 Position` | 233 |  |
| `Vector3 BoxExtent` | 234 |  |
| `float SphereRadius` | 235 |  |
| `bool UseBox` | 236 |  |
| `WeatherParameters Weather` | 239 |  |
| `float Priority` | 240 |  |
| `float BlendWeight` | 241 |  |
| `bool ContainsPoint(Vector3 point)` | 244 | summary>检查点是否在体积内。</summary> |

#### `YamaEngine.VFX.RainEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:263`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>雨效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RainIntensity` | 265 |  |
| `float DropSize` | 266 |  |
| `float DropSpeed` | 267 |  |
| `float DropAngle` | 268 |  |
| `float SplashSize` | 269 |  |
| `float RippleLifetime` | 270 |  |
| `bool EnableRipples` | 271 |  |
| `bool EnableSplashes` | 272 |  |
| `string RainTexture` | 273 |  |
| `string SplashTexture` | 274 |  |
| `string RippleTexture` | 275 |  |
| `void ApplyWind(Vector3 windDirection, float windSpeed)` | 278 |  |
| `void Update(float dt, float intensity)` | 283 |  |

#### `YamaEngine.VFX.SnowEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>雪效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SnowIntensity` | 292 |  |
| `float FlakeSize` | 293 |  |
| `float FallSpeed` | 294 |  |
| `float WindEffect` | 295 |  |
| `float WobbleAmount` | 296 |  |
| `float WobbleFrequency` | 297 |  |
| `bool EnableAccumulation` | 298 |  |
| `float AccumulationRate` | 299 |  |
| `float MaxAccumulation` | 300 |  |
| `float CurrentAccumulation` | 301 |  |
| `bool EnableFootprints` | 302 |  |
| `string SnowTexture` | 303 |  |
| `void Update(float dt, float intensity)` | 305 |  |
| `void ResetAccumulation()` | 317 |  |

#### `YamaEngine.VFX.FogEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:321`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>雾效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Density` | 323 |  |
| `float Height` | 324 |  |
| `Vector3 Color` | 325 |  |
| `float StartDistance` | 326 |  |
| `float EndDistance` | 327 |  |
| `bool HeightFog` | 328 |  |
| `float HeightFogDensity` | 329 |  |
| `float HeightFogFalloff` | 330 |  |
| `float TransitionSpeed` | 331 |  |
| `bool VolumetricFog` | 332 |  |
| `float VolumetricFogScattering` | 333 |  |
| `void Update(float dt, float targetDensity)` | 337 |  |

#### `YamaEngine.VFX.DustEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:345`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>沙尘效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DustIntensity` | 347 |  |
| `float ParticleSize` | 348 |  |
| `float Visibility` | 349 |  |
| `Vector3 WindDirection` | 350 |  |
| `float WindSpeed` | 351 |  |
| `string DustTexture` | 352 |  |
| `void Update(float dt, float intensity, Vector3 windDir, float windSpd)` | 354 |  |

#### `YamaEngine.VFX.LightningEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>闪电效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Frequency` | 366 |  |
| `float Intensity` | 367 |  |
| `float FlashDuration` | 368 |  |
| `float DoubleFlashInterval` | 369 |  |
| `bool EnableDoubleFlash` | 370 |  |
| `Vector3 LightColor` | 371 |  |
| `float LightRadius` | 372 |  |
| `float ThunderDelay` | 373 |  |
| `bool IsFlashing` | 374 |  |
| `float FlashTimer` | 375 |  |
| `event Action OnLightningFlash` | 380 |  |
| `event Action OnThunderSound` | 381 |  |
| `void Update(float dt)` | 383 |  |
| `float GetCurrentFlashIntensity()` | 429 |  |

#### `YamaEngine.VFX.WindSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:437`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>风系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Direction` | 439 |  |
| `float Speed` | 440 |  |
| `float GustSpeed` | 441 |  |
| `float GustDuration` | 442 |  |
| `float GustInterval` | 443 |  |
| `float Turbulence` | 444 |  |
| `bool IsGusting` | 445 |  |
| `float CurrentGustSpeed` | 446 |  |
| `bool AffectParticles` | 452 |  |
| `bool AffectVegetation` | 453 |  |
| `bool AffectWater` | 454 |  |
| `bool AffectCloth` | 455 |  |
| `bool AffectFlags` | 456 |  |
| `float GetEffectiveSpeed()` | 459 | summary>获取当前有效风速 (含阵风)。</summary> |
| `Vector3 GetEffectiveDirection(float seed = 0f)` | 465 | summary>获取当前有效风向 (含湍流扰动)。</summary> |
| `void Update(float dt)` | 477 |  |

#### `YamaEngine.VFX.SeasonParameters`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:513`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary>季节系统参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Season CurrentSeason` | 515 |  |
| `float DayLength` | 516 |  |
| `float YearProgress` | 517 |  |
| `float SpringTemp` | 520 |  |
| `float SummerTemp` | 521 |  |
| `float AutumnTemp` | 522 |  |
| `float WinterTemp` | 523 |  |
| `float VegetationGreenness` | 526 |  |
| `float FoliageDensity` | 527 |  |
| `bool HasSnowOnTrees` | 528 |  |
| `float LeafFallAmount` | 529 |  |
| `float GetSeasonTemperature()` | 531 |  |
| `static Season GetSeasonFromProgress(float yearProgress)` | 543 |  |
| `TimeOfDay GetTimeOfDay(float hourOfDay)` | 551 |  |

#### `YamaEngine.VFX.WeatherSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/VFX/WeatherSystem.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.VFX`
- 源码注释摘要：summary> / 天气系统主类。管理当前天气、目标天气、过渡和所有子系统。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WeatherParameters CurrentWeather` | 574 |  |
| `WeatherParameters TargetWeather` | 575 |  |
| `float TransitionProgress` | 576 |  |
| `float TransitionSpeed` | 577 |  |
| `bool IsTransitioning` | 578 |  |
| `RainEffect Rain` | 581 |  |
| `SnowEffect Snow` | 582 |  |
| `FogEffect Fog` | 583 |  |
| `DustEffect Dust` | 584 |  |
| `LightningEffect Lightning` | 585 |  |
| `WindSystem Wind` | 586 |  |
| `bool EnableVolumes` | 590 |  |
| `SeasonParameters Season` | 593 |  |
| `bool EnableSeasons` | 594 |  |
| `float TimeOfDayHours` | 595 |  |
| `float TimeSpeed` | 596 |  |
| `float GroundWetness` | 599 |  |
| `float GroundFriction` | 600 |  |
| `float SoundDampening` | 601 |  |
| `bool VehicleSlippery` | 602 |  |
| `event Action<WeatherType> OnWeatherChanged` | 605 |  |
| `event Action<Season> OnSeasonChanged` | 606 |  |
| `void SetWeather(WeatherType type)` | 611 | summary>设置目标天气 (开始过渡)。</summary> |
| `void SetWeather(WeatherParameters target)` | 617 | summary>设置目标天气参数。</summary> |
| `void SetWeatherImmediate(WeatherType type)` | 624 | summary>立即设置天气 (无过渡)。</summary> |
| `void AddVolume(WeatherVolume volume)` | 633 | summary>添加天气体积。</summary> |
| `bool RemoveVolume(WeatherVolume volume)` | 639 | summary>移除天气体积。</summary> |
| `WeatherParameters GetVolumeWeather(Vector3 position)` | 642 | summary>获取当前体积内的天气 (如果有)。</summary> |
| `void Update(float dt, Vector3? cameraPosition = null)` | 660 | summary>主更新。</summary> |

