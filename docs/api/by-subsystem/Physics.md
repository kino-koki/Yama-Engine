# API 参考 · Physics

> 源码目录 `Physics` 下 92 个 C# 文件、717 个类型声明、6512 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 92 |
| 类型声明 | 717 |
| 公开/受保护成员 | 6512 |
| 带 XML/行注释的类型 | 639 |
| 源码行数（含注释与空行） | 69975 |
| 涉及命名空间 | 6 |

---

## 本组命名空间

- `YamaEngine.Physics` — 630 个类型
- `YamaEngine.Physics.Reality` — 33 个类型
- `YamaEngine.Physics.Real` — 32 个类型
- `YamaEngine.Physics.Advanced` — 20 个类型
- `YamaEngine.Physics.Advanced.Tests` — 1 个类型
- `YamaEngine.Physics.Real.Tests` — 1 个类型

## 类型与成员

### 源文件 `YamaEngine/Physics/Advanced/ClothSimulator.cs`

该文件 788 行；下列 7 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.Advanced.ClothSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 布料模拟器 - 基于真实物理的弹簧-质点系统 / 特点：完全真实的布料物理 + 极致性能优化

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleCount` | 29 |  |
| `int SpringCount` | 30 |  |
| `int Width` | 31 |  |
| `int Height` | 32 |  |
| `float Spacing` | 33 |  |
| `ClothSimulator(int width, int height, float spacing, ClothPhysicsSettings? settings = null)` | 35 |  |
| `void PinEdge(int x, int y, bool pin)` | 211 | summary> |
| `void PinEdge(ClothEdge edge, bool pin)` | 222 | summary> |
| `void PinCorner(ClothCorner corner, bool pin)` | 244 | summary> |
| `void Step(float deltaTime)` | 266 | summary> |
| `ClothParticle GetParticle(int x, int y)` | 561 | summary> |
| `ClothParticle GetParticle(int index)` | 569 | summary> |
| `void ApplyForce(Vector3 force, Vector3 center, float radius)` | 577 | summary> |
| `float GetTotalKineticEnergy()` | 597 | summary> |

#### `YamaEngine.Physics.Advanced.ClothParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:614`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 布料粒子 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 616 |  |
| `Vector3 PreviousPosition` | 617 |  |
| `Vector3 Normal` | 618 |  |
| `Vector2 UV` | 619 |  |
| `float Mass` | 620 |  |
| `bool IsPinned` | 621 |  |
| `Vector3 Acceleration; // 存储加速度用于Verlet积分` | 622 |  |
| `float Temperature` | 623 |  |

#### `YamaEngine.Physics.Advanced.SpringConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:629`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 弹簧约束 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleA` | 631 |  |
| `int ParticleB` | 632 |  |
| `float RestLength` | 633 |  |
| `float Stiffness` | 634 |  |
| `float Damping` | 635 |  |
| `SpringType Type` | 636 |  |

#### `YamaEngine.Physics.Advanced.SpringType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:642`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 弹簧类型 / /summary>

#### `YamaEngine.Physics.Advanced.ClothEdge`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:652`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 布料边缘 / /summary>

#### `YamaEngine.Physics.Advanced.ClothCorner`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:663`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 布料角落 / /summary>

#### `YamaEngine.Physics.Advanced.ClothPhysicsSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Advanced/ClothSimulator.cs:674`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 布料物理设置 - 基于真实材料参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MassPerParticle` | 678 | summary>每个粒子的质量（kg）- 丝绸约1g/m²</summary> |
| `float StructuralStiffness` | 682 | summary>结构弹簧刚度 - 棉布约0.8</summary> |
| `float ShearStiffness` | 685 | summary>剪切弹簧刚度 - 棉布约0.4</summary> |
| `float BendStiffness` | 688 | summary>弯曲弹簧刚度 - 棉布约0.2</summary> |
| `float Damping` | 692 | summary>整体阻尼</summary> |
| `float StructuralDamping` | 695 | summary>结构弹簧阻尼</summary> |
| `float ShearDamping` | 698 | summary>剪切弹簧阻尼</summary> |
| `float BendDamping` | 701 | summary>弯曲弹簧阻尼</summary> |
| `float AirResistance` | 704 | summary>空气阻力系数</summary> |
| `Vector3 WindDirection` | 708 | summary>风向</summary> |
| `float WindStrength` | 711 | summary>风力强度</summary> |
| `float TurbulenceFrequency` | 714 | summary>湍流频率</summary> |
| `float TurbulenceIntensity` | 717 | summary>湍流强度</summary> |
| `float MaxTimeStep` | 721 | summary>最大时间步长</summary> |
| `int ConstraintIterations` | 724 | summary>约束迭代次数</summary> |
| `Vector4? CollisionPlane` | 728 | summary>碰撞平面</summary> |
| `float CollisionMargin` | 731 | summary>碰撞余量</summary> |
| `float SelfCollisionMargin` | 734 | summary>自碰撞余量</summary> |
| `bool EnableSelfCollision` | 737 | summary>启用自碰撞</summary> |
| `bool EnableVelocityDamping` | 740 | summary>启用速度阻尼</summary> |
| `bool FixTopEdge` | 744 | summary>固定顶部边缘</summary> |
| `float InitialTemperature` | 747 | summary>初始温度</summary> |
| `static ClothPhysicsSettings Silk` | 752 | summary> |
| `static ClothPhysicsSettings Cotton` | 765 | summary> |
| `static ClothPhysicsSettings Leather` | 778 | summary> |

### 源文件 `YamaEngine/Physics/Advanced/DestructionSimulator.cs`

该文件 491 行；下列 6 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.Advanced.DestructionSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Advanced/DestructionSimulator.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 破坏系统 - 基于Voronoi断裂的真实破碎物理 / 特点：结构完整性分析、真实破碎模式、碎片动力学

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FragmentCount` | 23 |  |
| `int DebrisCount` | 24 |  |
| `DestructionSimulator(DestructibleBody body, DestructionPhysicsSettings? settings = null)` | 26 |  |
| `void Step(float deltaTime)` | 37 | summary> |
| `void ApplyImpact(Vector3 point, Vector3 force)` | 88 | summary> |
| `Fragment GetFragment(int index)` | 312 | summary> |
| `Debris GetDebris(int index)` | 320 | summary> |

#### `YamaEngine.Physics.Advanced.DestructibleBody`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/DestructionSimulator.cs:329`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 可破坏物体 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 331 |  |
| `float Radius` | 332 |  |
| `float Mass` | 333 |  |
| `DestructionMaterial Material` | 334 |  |

#### `YamaEngine.Physics.Advanced.Fragment`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/DestructionSimulator.cs:340`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 碎片 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 342 |  |
| `Vector3 Velocity` | 343 |  |
| `Vector3 AngularVelocity` | 344 |  |
| `float Mass` | 345 |  |
| `float Radius` | 346 |  |
| `DestructionMaterial Material` | 347 |  |
| `void Update(float deltaTime, Vector3 gravity)` | 349 |  |

#### `YamaEngine.Physics.Advanced.Debris`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/DestructionSimulator.cs:366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 碎片 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 368 |  |
| `Vector3 Velocity` | 369 |  |
| `float Size` | 370 |  |
| `Vector3 Rotation` | 371 |  |
| `Vector3 AngularVelocity` | 372 |  |
| `void Update(float deltaTime, Vector3 gravity)` | 374 |  |

#### `YamaEngine.Physics.Advanced.DestructionMaterial`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/DestructionSimulator.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 破坏材料 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Strength` | 393 | summary>抗拉强度（Pa）</summary> |
| `float Density` | 396 | summary>密度（kg/m³）</summary> |
| `float ElasticModulus` | 399 | summary>弹性模量（Pa）</summary> |
| `float CrossSectionArea` | 402 | summary>横截面积（m²）</summary> |
| `float Restitution` | 405 | summary>弹性系数</summary> |
| `static DestructionMaterial Wood` | 410 | summary> |
| `static DestructionMaterial Concrete` | 422 | summary> |
| `static DestructionMaterial Glass` | 434 | summary> |
| `static DestructionMaterial Steel` | 446 | summary> |

#### `YamaEngine.Physics.Advanced.DestructionPhysicsSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Advanced/DestructionSimulator.cs:459`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 破坏物理设置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTimeStep` | 462 | summary>最大时间步长</summary> |
| `float Restitution` | 465 | summary>碎片恢复系数</summary> |
| `float GroundFriction` | 468 | summary>地面摩擦</summary> |
| `float DebrisPerStress` | 471 | summary>每个应力单位的碎片数</summary> |
| `float MinDebrisSize` | 474 | summary>最小碎片大小</summary> |
| `float MaxDebrisSize` | 477 | summary>最大碎片大小</summary> |
| `float DespawnHeight` | 480 | summary>碎片销毁高度</summary> |
| `bool EnableFragmentCollisions` | 483 | summary>启用碎片碰撞</summary> |
| `Random Random` | 486 | summary>随机数生成器</summary> |
| `Action<DestructibleBody, System.Collections.Generic.List<Fragment>, System.Collections.Generic.List<Debris>>? OnDestruction` | 489 | summary>破坏回调</summary> |

### 源文件 `YamaEngine/Physics/Advanced/SoftBodySimulator.cs`

该文件 688 行；下列 7 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.Advanced.SoftBodySimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 软体动力学模拟器 - 基于压力-体积模型的真实软体物理 / 特点：体积保持、弹性变形、碰撞响应

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleCount` | 30 |  |
| `float CurrentVolume` | 31 |  |
| `float RestVolume` | 32 |  |
| `float Pressure` | 33 |  |
| `SoftBodySimulator(int particleCount, float radius, SoftBodyPhysicsSettings? settings = null)` | 35 |  |
| `void InitializeAsSphere(Vector3 center, float radius)` | 55 | summary> |
| `void Step(float deltaTime)` | 237 | summary> |
| `SoftBodyParticle GetParticle(int index)` | 478 | summary> |
| `Vector3 GetCentroid()` | 486 | summary> |
| `float GetTotalKineticEnergy()` | 501 | summary> |
| `float GetDeformationRatio()` | 517 | summary> |
| `void ApplyImpulse(Vector3 impulse, Vector3 point)` | 525 | summary> |

#### `YamaEngine.Physics.Advanced.SoftBodyParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:540`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 软体粒子 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 542 |  |
| `Vector3 PreviousPosition` | 543 |  |
| `Vector3 Velocity` | 544 |  |
| `Vector3 Acceleration` | 545 |  |
| `float Mass` | 546 |  |
| `float Radius` | 547 |  |

#### `YamaEngine.Physics.Advanced.DistanceConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:553`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 距离约束 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleA` | 555 |  |
| `int ParticleB` | 556 |  |
| `float RestLength` | 557 |  |
| `float Stiffness` | 558 |  |

#### `YamaEngine.Physics.Advanced.VolumeConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:564`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 体积约束 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] Particles` | 566 |  |
| `float RestVolume` | 567 |  |
| `float Stiffness` | 568 |  |

#### `YamaEngine.Physics.Advanced.PressureConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:574`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 压力约束 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] Particles` | 576 |  |
| `float RestVolume` | 577 |  |
| `float Pressure` | 578 |  |
| `float Stiffness` | 579 |  |

#### `YamaEngine.Physics.Advanced.CollisionSphere`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:585`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 球体碰撞体 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 587 |  |
| `float Radius` | 588 |  |

#### `YamaEngine.Physics.Advanced.SoftBodyPhysicsSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Advanced/SoftBodySimulator.cs:594`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics.Advanced`
- 源码注释摘要：summary> / 软体物理设置 - 基于真实材料参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MassPerParticle` | 598 | summary>每个粒子的质量（kg）</summary> |
| `float DistanceStiffness` | 602 | summary>距离约束刚度 - 果冻约0.8</summary> |
| `float VolumeStiffness` | 605 | summary>体积约束刚度</summary> |
| `float PressureStiffness` | 608 | summary>压力刚度</summary> |
| `float InitialPressure` | 611 | summary>初始压力</summary> |
| `float SurfaceTension` | 615 | summary>表面张力系数</summary> |
| `float AirResistance` | 618 | summary>空气阻力</summary> |
| `float Damping` | 621 | summary>整体阻尼</summary> |
| `Vector4? CollisionPlane` | 625 | summary>碰撞平面</summary> |
| `CollisionSphere? CollisionSphere` | 628 | summary>碰撞球体</summary> |
| `float Restitution` | 631 | summary>弹性系数</summary> |
| `float ImpulseResponse` | 634 | summary>冲量响应</summary> |
| `float MaxTimeStep` | 638 | summary>最大时间步长</summary> |
| `int ConstraintIterations` | 641 | summary>约束迭代次数</summary> |
| `float PressureResponse` | 644 | summary>压力响应系数</summary> |
| `static SoftBodyPhysicsSettings Jelly` | 649 | summary> |
| `static SoftBodyPhysicsSettings Rubber` | 663 | summary> |
| `static SoftBodyPhysicsSettings Flesh` | 677 | summary> |

### 源文件 `YamaEngine/Physics/Advanced/Tests.cs`

该文件 623 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.Advanced.Tests.AdvancedPhysicsTests`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Advanced/Tests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Advanced.Tests`
- 源码注释摘要：summary> / 高级物理效果测试套件 - 验证布料/软体/破坏系统的物理正确性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestClothGravity(string tempRoot)` | 16 | summary> |
| `static void TestClothElasticity(string tempRoot)` | 74 | summary> |
| `static void TestClothEnergyConservation(string tempRoot)` | 118 | summary> |
| `static void TestSoftBodyVolumeConservation(string tempRoot)` | 173 | summary> |
| `static void TestSoftBodyCollision(string tempRoot)` | 227 | summary> |
| `static void TestSoftBodyMaterials(string tempRoot)` | 299 | summary> |
| `static void TestDestructionStressCalculation(string tempRoot)` | 342 | summary> |
| `static void TestDestructionFragmentGeneration(string tempRoot)` | 384 | summary> |
| `static void TestDestructionMaterials(string tempRoot)` | 438 | summary> |
| `static void TestPerformanceBenchmark(string tempRoot)` | 481 | summary> |
| `static void RunAllTests(string tempRoot)` | 569 | summary> |

### 源文件 `YamaEngine/Physics/BroadphaseReal.cs`

该文件 1031 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.DynamicTreeNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>动态AABB树节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AABBShape AABB` | 29 |  |
| `int Left` | 30 |  |
| `int Right` | 31 |  |
| `int Parent` | 32 |  |
| `int Height` | 33 |  |
| `object UserData` | 34 |  |
| `AABBShape FatAABB` | 35 |  |
| `int TouchCount` | 36 |  |
| `bool IsLeaf` | 37 |  |

#### `YamaEngine.Physics.DynamicAABBTree`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>动态AABB树 —— 基于表面面积启发式（SAH）的自平衡二叉树。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DynamicAABBTree()` | 52 |  |
| `void Clear()` | 68 | summary>清空树中所有节点。</summary> |
| `int Insert(AABBShape aabb, object userData)` | 76 | summary>插入一个AABB到树中。返回代理ID。</summary> |
| `void Remove(int proxyId)` | 101 | summary>从树中移除代理。</summary> |
| `bool Update(int proxyId, AABBShape newAABB)` | 110 | summary>更新代理的AABB。</summary> |
| `void Query(AABBShape aabb, Action<int, object> callback)` | 130 | summary>查询与给定AABB重叠的所有代理。</summary> |
| `void QueryMultiple(AABBShape[] aabbs, Action<int, object> callback)` | 158 | summary>批量查询多个AABB。</summary> |
| `void Raycast(PhysicsVector3 origin, PhysicsVector3 direction, float maxDistance,` | 167 | summary>光线投射查询。</summary> |
| `void OverlapPairs(Action<int, int> callback)` | 213 | summary>获取所有重叠AABB对。</summary> |
| `int Count` | 245 | summary>当前节点数量。</summary> |
| `int Root` | 248 | summary>根节点索引。</summary> |

#### `YamaEngine.Physics.SAPInterval`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:544`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>SAP区间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIndex` | 546 |  |
| `float Min` | 547 |  |
| `float Max` | 548 |  |
| `bool IsMin` | 549 |  |

#### `YamaEngine.Physics.SweepAndPrune`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:553`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>扫掠与剪枝（Sweep and Prune）—— 基于排序的宽相位算法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SAPInterval> Intervals` | 559 |  |
| `PhysicsVector3 AxisDirection` | 560 |  |
| `SweepAndPrune(int maxBodies = 4096)` | 567 |  |
| `List<(int a, int b)> UpdateAndQuery(` | 581 | summary>更新所有AABB并执行SAP检测。</summary> |
| `void IncrementalUpdate(` | 670 | summary>增量更新（只重排序变化的物体）。</summary> |

#### `YamaEngine.Physics.SpatialHashGrid`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:743`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>空间哈希网格 —— 适用于大量等大小物体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpatialHashGrid(float cellSize)` | 750 |  |
| `void Insert(int objectId, AABBShape aabb)` | 773 | summary>插入物体到网格。</summary> |
| `void Remove(int objectId)` | 798 | summary>移除物体。</summary> |
| `void Query(AABBShape aabb, Action<int> callback)` | 820 | summary>查询与AABB重叠的物体。</summary> |
| `List<(int a, int b)> QueryOverlapPairs()` | 849 | summary>查询重叠对。</summary> |
| `void Clear()` | 869 | summary>清除所有数据。</summary> |
| `int CellCount` | 876 | summary>当前格子数。</summary> |
| `SpatialHashGrid(float cellSize, int capacity)` | 881 | summary>创建网格（cellSize 亦作为邻域搜索半径）。</summary> |
| `void Build<T>(T[] particles, int count)` | 887 | summary>根据粒子位置重建格子（T 需具有 PhysicsVector3 类型字段/属性 Position）。</summary> |
| `void FindNeighbors<T>(T[] particles, int index, List<int> result)` | 908 | summary>查找 index 粒子在其邻域范围（半径 = cellSize）内的邻居，写入 result。</summary> |

#### `YamaEngine.Physics.CollisionFilter`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:939`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞过滤信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Layer` | 942 | summary>所属碰撞层（位标志）。</summary> |
| `int Mask` | 945 | summary>碰撞掩码（与目标Layer做AND操作）。</summary> |
| `int Group` | 948 | summary>碰撞组（同组不碰撞）。</summary> |
| `CollisionFilter(int layer, int mask, int group = 0)` | 950 |  |
| `CollisionFilter(CollisionChannel channel)` | 956 | summary>按碰撞通道构造默认过滤（层 = 通道位，掩码 = 全部）。</summary> |
| `bool Passes(CollisionFilter other)` | 962 | summary>判断本过滤器与另一过滤器是否应发生碰撞。</summary> |
| `static readonly CollisionFilter Default = new CollisionFilter(1, unchecked((int)0xFFFFFFFF), 0)` | 964 |  |

#### `YamaEngine.Physics.CollisionFilterUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:968`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞过滤工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool ShouldCollide(CollisionFilter a, CollisionFilter b)` | 972 |  |
| `static bool ShouldCollide(int layerA, int maskA, int groupA,` | 984 |  |

#### `YamaEngine.Physics.CollisionFilterMatrix`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/BroadphaseReal.cs:993`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞矩阵（N x N 布尔矩阵，自定义哪些层之间碰撞）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionFilterMatrix(int numLayers)` | 998 |  |
| `void SetCollision(int layerA, int layerB, bool collide)` | 1009 | summary>设置两个层之间是否碰撞。</summary> |
| `bool ShouldCollide(int layerA, int layerB)` | 1019 | summary>查询两个层之间是否碰撞。</summary> |
| `int NumLayers` | 1027 | summary>层数。</summary> |

### 源文件 `YamaEngine/Physics/BroadphaseSystem.cs`

该文件 1204 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.BroadphaseAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/BroadphaseSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>宽相位算法类型。</summary>

#### `YamaEngine.Physics.CandidatePair`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BroadphaseSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>候选碰撞对。AABB重叠，但未必真碰上了。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 37 |  |
| `int BodyB` | 38 |  |
| `CandidatePair(int a, int b)` | 40 |  |

#### `YamaEngine.Physics.AABB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BroadphaseSystem.cs:49`
- 继承/泛型尾缀：`: IEquatable<AABB>`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>AABB结构。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 51 |  |
| `Vector3 Max` | 52 |  |
| `AABB(Vector3 min, Vector3 max)` | 54 |  |
| `Vector3 Center` | 56 |  |
| `Vector3 HalfExtents` | 57 |  |
| `Vector3 Size` | 58 |  |
| `float Volume` | 59 |  |
| `float SurfaceArea` | 67 |  |
| `static AABB Union(in AABB a, in AABB b)` | 76 |  |
| `static AABB Merge(in AABB a, in AABB b)` | 83 |  |
| `bool Contains(in AABB other)` | 88 |  |
| `bool Intersects(in AABB other)` | 95 |  |
| `static bool operator ==(AABB a, AABB b)` | 103 |  |
| `static bool operator !=(AABB a, AABB b)` | 104 |  |
| `bool Equals(AABB other)` | 105 |  |
| `override bool Equals(object? obj)` | 106 |  |
| `override int GetHashCode()` | 107 |  |
| `bool Raycast(Vector3 origin, Vector3 dir, out float tmin)` | 110 | summary>射线和AABB的相交测试(Slab法)。返回是否命中以及tmin。</summary> |

#### `YamaEngine.Physics.BroadphaseSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BroadphaseSystem.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：47
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 宽相位系统主类。统一接口，内部根据算法类型分派到具体实现。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetAlgorithm(BroadphaseAlgorithm algo)` | 182 | summary>选择宽相位算法。</summary> |
| `void SyncBounds(List<BodySlot> bodies)` | 193 | summary>从PhysicsWorld同步所有body的AABB。</summary> |
| `List<CandidatePair> FindPairs(List<BodySlot> bodies)` | 265 | summary>找出所有可能碰撞的对。</summary> |
| `List<int> QueryAABB(Vector3 min, Vector3 max)` | 313 | summary>AABB查询，返回所有重叠的body索引。</summary> |
| `List<int> RaycastAll(Vector3 origin, Vector3 dir, float maxDist)` | 336 | summary>射线检测，返回所有命中的body索引(未排序)。</summary> |
| `bool Raycast(List<BodySlot> bodies, ShapeDatabase shapes,` | 367 | summary>射线检测，返回最近命中。</summary> |
| `AABB Box;             // 节点的AABB(可能是叶子=物体AABB，或内部=子树并集)` | 439 |  |
| `int Parent` | 440 |  |
| `int Left;             // 内部节点的两个子节点` | 441 |  |
| `int Right` | 442 |  |
| `int BodyId;           // 叶子节点存的body索引，内部节点为-1` | 443 |  |
| `int Height;           // 子树高度，平衡用` | 444 |  |
| `bool IsLeaf` | 445 |  |
| `static TreeNode NewLeaf(int bodyId, AABB box)` | 447 |  |
| `static TreeNode NewInternal()` | 460 |  |
| `DynamicAABBTree()` | 473 |  |
| `void Clear()` | 484 |  |
| `void Update(int bodyId, AABB box)` | 523 |  |
| `void QueryPairs(List<CandidatePair> results)` | 792 |  |
| `void QueryAABB(AABB aabb, List<int> results)` | 842 |  |
| `int BodyId` | 870 |  |
| `float Min` | 871 |  |
| `float Max` | 872 |  |
| `AABB Box` | 873 |  |
| `int CompareTo(SAPEntry other)` | 875 |  |
| `void Clear()` | 881 |  |
| `void BeginUpdate()` | 887 |  |
| `void AddOrUpdate(int bodyId, AABB box)` | 889 |  |
| `void EndUpdate()` | 906 |  |
| `void QueryPairs(List<CandidatePair> results)` | 915 |  |
| `void QueryAABB(AABB aabb, List<int> results)` | 937 |  |
| `UniformGrid()` | 962 |  |
| `void Clear()` | 967 |  |
| `void SetCellSize(Vector3 size)` | 969 |  |
| `void Insert(int bodyId, AABB box)` | 971 |  |
| `void QueryPairs(List<CandidatePair> results)` | 1011 |  |
| `void QueryAABB(AABB aabb, List<int> results)` | 1030 |  |
| `AABB Box` | 1064 |  |
| `int Left;       // 内部节点` | 1065 |  |
| `int Right` | 1066 |  |
| `int BodyId;     // 叶子节点` | 1067 |  |
| `bool IsLeaf` | 1068 |  |
| `void Clear()` | 1076 |  |
| `void Build(List<(int id, AABB box)> prims)` | 1083 |  |
| `void QueryPairs(List<CandidatePair> results)` | 1151 |  |
| `void QueryAABB(AABB aabb, List<int> results)` | 1179 |  |
| `string GetStats()` | 1199 | summary>获取宽相位统计信息（调试用）。</summary> |

### 源文件 `YamaEngine/Physics/BuoyancySystem.cs`

该文件 1356 行；下列 18 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.FluidType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 流体类型。不同流体的密度和阻力差别很大。 / /summary>

#### `YamaEngine.Physics.FluidProperties`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 流体属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FluidType Type` | 45 |  |
| `float Density;           // kg/m³` | 46 |  |
| `float LinearDrag;        // 线性阻力系数` | 47 |  |
| `float QuadraticDrag;     // 二次阻力系数` | 48 |  |
| `float AngularDrag;       // 角阻力系数` | 49 |  |
| `float Viscosity;         // 粘度(影响阻力)` | 50 |  |
| `float SurfaceTension;    // 表面张力(简化)` | 51 |  |
| `float FlowVelocity;      // 流速(简化:单方向)` | 52 |  |
| `Vector3 FlowDirection;   // 流向` | 53 |  |
| `float WaveHeight;        // 波浪高度` | 54 |  |
| `float WaveFrequency;     // 波浪频率` | 55 |  |
| `float WaveSpeed;         // 波浪传播速度` | 56 |  |
| `bool HasWaves` | 57 |  |
| `float Depth;             // 流体深度(无限=负值)` | 58 |  |
| `float DamagePerSecond;   // 伤害(岩浆/酸液)` | 59 |  |
| `static FluidProperties Water` | 61 |  |
| `static FluidProperties SeaWater` | 80 |  |
| `static FluidProperties Oil` | 99 |  |
| `static FluidProperties Lava` | 118 |  |
| `static FluidProperties Mud` | 137 |  |
| `static FluidProperties Acid` | 156 |  |
| `static FluidProperties Mercury` | 175 |  |
| `static FluidProperties Get(FluidType type)` | 194 |  |

#### `YamaEngine.Physics.WaterBody`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:210`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 水体定义。一个水体是一个有边界的流体区域。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 212 |  |
| `string Name = ""` | 213 |  |
| `FluidProperties Fluid` | 214 |  |
| `Vector3 Center;          // 水体中心` | 215 |  |
| `Vector3 HalfExtents;     // 包围盒半尺寸(长方体水体)` | 216 |  |
| `float BaseWaterLevel;    // 基准水面高度(Y)` | 217 |  |
| `bool IsInfinite;         // 无限大水体(海洋)` | 218 |  |
| `float CurrentTime;       // 内部时间(波浪相位)` | 219 |  |
| `Vector4 Color = new(0.1f, 0.3f, 0.7f, 0.7f)` | 220 |  |
| `Vector4 DeepColor = new(0.01f, 0.05f, 0.2f, 0.9f)` | 221 |  |
| `bool IsEnabled = true` | 222 |  |
| `float WaveAmplitudeMultiplier = 1f` | 223 |  |
| `List<BuoyancyForceField>? LocalCurrents;  // 局部水流` | 224 |  |
| `WaterBody()` | 226 |  |
| `bool IsInHorizontalRange(Vector3 point)` | 232 | summary>检查点是否在水体XZ范围内。</summary> |
| `bool Contains(Vector3 point)` | 240 | summary>检查点是否在水体内(包括深度)。</summary> |
| `float GetSurfaceHeight(Vector3 point)` | 251 | summary>获取某点的水面高度(考虑波浪)。</summary> |
| `Vector3 GetSurfaceNormal(Vector3 point)` | 272 | summary>获取某点的水面法线(数值微分)。</summary> |
| `Vector3 GetFlowVelocity(Vector3 point)` | 285 | summary>获取某点的流速。</summary> |
| `float GetDepthAt(Vector3 point)` | 307 | summary>获取某点的流体深度(从水面到水底)。</summary> |
| `float GetSubmersion(Vector3 point)` | 319 | summary>获取某点的浸没系数(0=水面, 1=完全浸没)。</summary> |
| `void Update(float dt)` | 330 |  |

#### `YamaEngine.Physics.BuoyancyForceField`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>局部水流(涡流、瀑布)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 339 |  |
| `float Radius` | 340 |  |
| `Vector3 Direction` | 341 |  |
| `float Strength` | 342 |  |
| `BuoyancyForceFieldType Type` | 343 |  |

#### `YamaEngine.Physics.BuoyancyForceFieldType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:347`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>力场类型。</summary>

#### `YamaEngine.Physics.BuoyantBody`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 浮力物体。需要施加浮力的物体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 360 |  |
| `float Mass` | 361 |  |
| `float Volume;            // 物体总体积` | 362 |  |
| `Vector3 CenterOfMass;    // 质心(物体局部系)` | 363 |  |
| `Vector3 CenterOfBuoyancy;// 浮心(物体局部系，浸没部分的形心)` | 364 |  |
| `float SubmersionDepth;   // 当前浸没深度(0~1)` | 365 |  |
| `bool IsFloating` | 366 |  |
| `float BuoyancyForce` | 367 |  |
| `Vector3 LastForceApplied` | 368 |  |
| `Vector3 LastTorqueApplied` | 369 |  |
| `BuoyancyShapeType ShapeType` | 370 |  |
| `float SphereRadius` | 371 |  |
| `Vector3 BoxHalfExtents` | 372 |  |
| `float CapsuleRadius` | 373 |  |
| `float CapsuleHeight` | 374 |  |
| `float CustomBuoyancyFactor;  // 自定义浮力倍率(船>1, 重物<1)` | 375 |  |
| `float WaterDragMultiplier;   // 水阻力倍率` | 376 |  |
| `bool CanFloat` | 377 |  |
| `float FloatLevel;        // 期望浮在水面下的比例(0~1)` | 378 |  |
| `float EffectiveDensity` | 380 |  |

#### `YamaEngine.Physics.BuoyancyShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:384`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>浮力形状类型。</summary>

#### `YamaEngine.Physics.BuoyancySamplePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:397`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 浮力采样点。对复杂形状，用多个采样点近似。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPosition;   // 物体局部系位置` | 399 |  |
| `float Volume;            // 该采样点代表的体积` | 400 |  |
| `float Submersion;        // 当前浸没系数` | 401 |  |

#### `YamaEngine.Physics.BuoyancySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:407`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 浮力系统。管理所有水体和浮力物体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<WaterBody> WaterBodies` | 419 |  |
| `int BodyCount` | 420 |  |
| `int ActiveBodyCount` | 421 |  |
| `Vector3 Gravity` | 422 |  |
| `WaterBody AddWaterBody(FluidType fluidType, Vector3 center, Vector3 halfExtents, float baseLevel)` | 433 | summary>添加水体。</summary> |
| `WaterBody AddOcean(FluidType fluidType, float baseLevel)` | 449 | summary>添加无限水体(海洋)。</summary> |
| `bool RemoveWaterBody(int waterId)` | 466 | summary>移除水体。</summary> |
| `WaterBody? GetWaterBodyAt(Vector3 point)` | 484 | summary>获取某点所在的水体。</summary> |
| `float GetSurfaceHeightAt(Vector3 point)` | 496 | summary>获取某点的水面高度(取最高)。</summary> |
| `bool IsUnderwater(Vector3 point)` | 514 | summary>检查点是否在水下。</summary> |
| `float GetSubmersionAt(Vector3 point)` | 525 | summary>获取点的浸没深度。</summary> |
| `void RegisterBody(BuoyantBody body)` | 542 | summary>注册一个浮力物体。</summary> |
| `void RegisterBody(int bodyId, float mass, float volume, BuoyancyShapeType shapeType,` | 550 | summary>注册一个简化形状的物体。</summary> |
| `void GenerateSamplePoints(int bodyId, int sampleCount)` | 573 | summary>为复杂形状生成采样点。</summary> |
| `bool UnregisterBody(int bodyId)` | 648 | summary>移除物体。</summary> |
| `BuoyantBody? GetBody(int bodyId)` | 657 | summary>获取物体。</summary> |
| `void UpdateBodyState(int bodyId, Vector3 position, Quaternion orientation,` | 663 | summary>更新物体状态(由外部物理引擎调用)。</summary> |
| `void Update(float dt, Func<int, (Vector3 pos, Quaternion rot, Vector3 linVel, Vector3 angVel)> getState,` | 678 | summary> |
| `FluidProperties? GetFluidAt(Vector3 point)` | 929 | summary>获取某点的流体属性。</summary> |
| `Vector3 GetFlowAt(Vector3 point)` | 936 | summary>获取某点的流速。</summary> |
| `Vector3 GetSurfaceNormalAt(Vector3 point)` | 943 | summary>获取某点的水面法线。</summary> |
| `bool RaycastSurface(Vector3 origin, Vector3 direction, float maxDistance, out Vector3 hitPoint)` | 955 | summary>射线投射到水面。</summary> |
| `float TotalForceApplied` | 993 |  |
| `float TotalTorqueApplied` | 994 |  |
| `void GetStats(out int waterBodyCount, out int bodyCount, out int activeBodies,` | 996 |  |
| `void Dispose()` | 1006 |  |

#### `YamaEngine.Physics.ShipConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1023`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>船舶配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Length` | 1025 |  |
| `float Width` | 1026 |  |
| `float Height` | 1027 |  |
| `float Mass` | 1028 |  |
| `float Draft;             // 吃水深度` | 1029 |  |
| `float MetacenterHeight;  // 稳心高度(越大越稳)` | 1030 |  |
| `float HullDragX = 0.3f;  // 船体X方向阻力` | 1031 |  |
| `float HullDragZ = 0.3f;  // 船体Z方向阻力` | 1032 |  |
| `float HullDragY = 0.8f;  // 船体Y方向阻力(上下)` | 1033 |  |
| `float AngularDrag = 0.5f` | 1034 |  |
| `float RudderArea = 2f` | 1035 |  |
| `float RudderMaxAngle = 0.5f; // 弧度` | 1036 |  |
| `float PropellerThrust = 5000f` | 1037 |  |
| `float PropellerRpm` | 1038 |  |
| `float MaxPropellerRpm = 3000f` | 1039 |  |
| `float TurnRate` | 1040 |  |
| `float Speed` | 1041 |  |
| `Vector3 CenterOfMass;    // 局部坐标系` | 1042 |  |
| `float WaterlineOffset;   // 水线相对船底的高度` | 1043 |  |

#### `YamaEngine.Physics.ShipPhysics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1047`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>船舶物理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShipConfig Config` | 1060 |  |
| `float RudderAngle` | 1061 |  |
| `float Throttle` | 1066 |  |
| `Vector3 Position` | 1071 |  |
| `Quaternion Orientation` | 1072 |  |
| `Vector3 LinearVelocity` | 1073 |  |
| `Vector3 AngularVelocity` | 1074 |  |
| `float Speed` | 1075 |  |
| `float PropellerRpm` | 1076 |  |
| `ShipPhysics(ShipConfig config, BuoyancySystem buoyancy, int bodyId)` | 1078 |  |
| `void Initialize(Vector3 position, Quaternion orientation)` | 1094 | summary>设置船的初始位置和朝向。</summary> |
| `void Update(float dt, Action<Vector3, Vector3, Vector3, Vector3> applyForceTorque)` | 1103 | summary>更新船舶物理。</summary> |
| `void UpdateState(Vector3 pos, Quaternion rot, Vector3 linVel, Vector3 angVel)` | 1137 | summary>更新船的状态(从外部物理引擎)。</summary> |

#### `YamaEngine.Physics.WaveGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>水面波浪生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Choppiness` | 1158 |  |
| `int WaveCount` | 1164 |  |
| `float Time` | 1165 |  |
| `void AddWave(Wave wave)` | 1167 |  |
| `void ClearWaves()` | 1172 |  |
| `void GenerateDefaultOcean()` | 1178 | summary>生成默认的海浪。</summary> |
| `void Update(float dt)` | 1188 |  |
| `float GetHeight(Vector2 position)` | 1194 | summary>获取某点的水面高度。</summary> |
| `Vector3 GetNormal(Vector2 position)` | 1208 | summary>获取某点的水面法线。</summary> |
| `Vector3 GetGerstnerDisplacement(Vector2 position)` | 1219 | summary>获取Gerstner波的位移(让水面有横向移动，更真实)。</summary> |

#### `YamaEngine.Physics.Wave`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1240`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>单个波浪。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Amplitude;     // 振幅` | 1242 |  |
| `float Wavelength;    // 波长` | 1243 |  |
| `Vector2 Direction;   // 方向` | 1244 |  |
| `float Speed;         // 速度` | 1245 |  |
| `float Steepness;     // 陡度(0~1)` | 1246 |  |

#### `YamaEngine.Physics.BuoyancyDebugDraw`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>浮力调试可视化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BodyPosition` | 1256 |  |
| `Quaternion BodyOrientation` | 1257 |  |
| `Vector3 ForceVector` | 1258 |  |
| `Vector3 TorqueVector` | 1259 |  |
| `float Submersion` | 1260 |  |
| `Vector3[] SamplePoints` | 1261 |  |
| `float[] SampleSubmersions` | 1262 |  |
| `int BodyId` | 1263 |  |

#### `YamaEngine.Physics.BuoyancyDebugExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>浮力调试扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void CollectDebugDraw(this BuoyancySystem system, List<BuoyancyDebugDraw> output)` | 1269 |  |

#### `YamaEngine.Physics.WaterSoundEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1281`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>水声事件类型。</summary>

#### `YamaEngine.Physics.WaterSoundEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1291`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>水声事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterSoundEventType Type` | 1293 |  |
| `Vector3 Position` | 1294 |  |
| `float Intensity` | 1295 |  |
| `int BodyId` | 1296 |  |

#### `YamaEngine.Physics.WaterSoundDetector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/BuoyancySystem.cs:1300`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>水声事件检测器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterSoundDetector(BuoyancySystem buoyancy)` | 1307 |  |
| `bool TryDequeueEvent(out WaterSoundEvent evt)` | 1312 |  |
| `void Update(float dt, Dictionary<int, (Vector3 pos, Quaternion rot)> bodyStates)` | 1317 |  |

### 源文件 `YamaEngine/Physics/CCDSystem.cs`

该文件 322 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.CCDConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CCDSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>CCD 系统配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 34 |  |
| `float VelocityThreshold` | 35 |  |
| `int MaxCCDSteps` | 36 |  |
| `float TOITolerance` | 37 |  |
| `int MaxTOIIterations` | 38 |  |
| `int MaxCCDBodiesPerFrame` | 39 |  |
| `static readonly CCDConfig Default = new CCDConfig` | 41 |  |

#### `YamaEngine.Physics.CCDHit`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CCDSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIndex` | 58 |  |
| `float TOI` | 59 |  |
| `PhysicsVector3 Point` | 60 |  |
| `PhysicsVector3 Normal` | 61 |  |
| `float Penetration` | 62 |  |

#### `YamaEngine.Physics.CCDSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CCDSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 连续碰撞检测 (CCD) 系统。 / 每个 PhysicsWorldReal 可持有此系统的一个实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<CCDHit> CCDHits = new List<CCDHit>()` | 83 |  |
| `bool HasCCDThisFrame` | 84 |  |
| `CCDConfig Config` | 85 |  |
| `CCDSystem(CCDConfig config, DynamicAABBTree broadphase,` | 87 |  |
| `void SetConfig(CCDConfig config)` | 96 |  |
| `void RunCCD(float dt, List<ContactManifold> allManifolds,` | 100 |  |
| `IReadOnlyList<int> GetCCDCandidates()` | 310 |  |
| `void Reset()` | 311 |  |

### 源文件 `YamaEngine/Physics/CharacterController.cs`

该文件 453 行；下列 4 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.CharacterGroundState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterController.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Result of a character ground check.</summary>

#### `YamaEngine.Physics.CharacterSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterController.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Configuration for a character controller.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius = 0.3f` | 44 | summary>Radius of the capsule (metres).</summary> |
| `float HalfHeight = 0.6f` | 50 | summary> |
| `float MaxSlopeAngle = 50f * MathF.PI / 180f` | 53 | summary>Maximum slope angle the character can walk on (radians). Default ~50 degrees.</summary> |
| `float StepHeight = 0.3f` | 56 | summary>Maximum step height the character can climb without jumping (metres).</summary> |
| `float WalkSpeed = 5.0f` | 59 | summary>Walk speed (m/s).</summary> |
| `float SprintMultiplier = 1.8f` | 62 | summary>Sprint speed multiplier applied to WalkSpeed.</summary> |
| `float Acceleration = 40.0f` | 65 | summary>How quickly the character accelerates toward the target horizontal velocity (m/s²).</summary> |
| `float Deceleration = 60.0f` | 68 | summary>How quickly the character decelerates when no input is given (m/s²).</summary> |
| `float JumpSpeed = 6.0f` | 71 | summary>Initial jump velocity (m/s). Applied as an upward impulse on Jump().</summary> |
| `Vector3? OverrideGravity` | 74 | summary>Gravity applied to the character when airborne (m/s²). Overrides world gravity if set.</summary> |
| `float Mass = 70.0f` | 77 | summary>Mass used when pushing dynamic bodies (kg). Higher = pushes harder.</summary> |
| `float StickToFloorDistance = 0.05f` | 80 | summary>How strongly the character sticks to the floor (metres). Prevents bouncing on stairs.</summary> |
| `ushort ObjectLayer = 1` | 83 | summary>Collision layer for the character's own queries.</summary> |
| `ushort CollisionMask = 0xFFFF` | 86 | summary>Collision mask (which layers the character collides with).</summary> |
| `bool AutoRotate = true` | 89 | summary>Whether the character can rotate to face movement direction. Off for top-down games.</summary> |
| `float RotationSpeed = 12.0f` | 92 | summary>How fast the character rotates to face the movement direction (rad/s).</summary> |

#### `YamaEngine.Physics.CharacterStateSnapshot`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/CharacterController.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Snapshot of the character controller's state after an update. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Position` | 101 | summary>World position of the character's center.</summary> |
| `readonly Quaternion Rotation` | 104 | summary>Current rotation.</summary> |
| `readonly Vector3 Velocity` | 107 | summary>Current linear velocity (m/s).</summary> |
| `readonly CharacterGroundState GroundState` | 110 | summary>Ground state this frame.</summary> |
| `readonly Vector3 GroundNormal` | 113 | summary>Surface normal of the ground beneath the character (Up if airborne).</summary> |
| `readonly Vector3 GroundPosition` | 116 | summary>World position of the ground contact point (if grounded).</summary> |
| `readonly bool Jumped` | 119 | summary>Whether a jump was triggered this frame.</summary> |
| `readonly float HorizontalSpeed` | 122 | summary>Actual horizontal speed (m/s), useful for animation.</summary> |
| `CharacterStateSnapshot(Vector3 pos, Quaternion rot, Vector3 vel,` | 124 |  |

#### `YamaEngine.Physics.CharacterController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterController.cs:143`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / A capsule-based character controller that moves through the physics world using / collision queries, with built-in slope handling, step climbing, and jumping.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSystemHandle System` | 157 | summary>The physics system this controller belongs to.</summary> |
| `CharacterHandle Handle` | 160 | summary>The native character handle.</summary> |
| `CharacterSettings Settings` | 163 | summary>The settings used to create this controller (mutable fields are read live).</summary> |
| `bool IsDisposed` | 166 | summary>Whether the controller has been disposed.</summary> |
| `CharacterStateSnapshot State` | 169 | summary>Last computed state after an Update.</summary> |
| `bool IsGrounded` | 172 | summary>Whether the character is currently grounded.</summary> |
| `Vector3 Position` | 175 | summary>Current world position.</summary> |
| `Quaternion Rotation` | 178 | summary>Current rotation.</summary> |
| `Vector3 Velocity` | 181 | summary>Current velocity (m/s).</summary> |
| `void SetPosition(Vector3 position)` | 213 | summary>Teleport the character to a world position (bypasses collision).</summary> |
| `void SetRotation(Quaternion rotation)` | 222 | summary>Set the character's rotation directly.</summary> |
| `Vector3 GetNativePosition()` | 229 | summary>Get the current world position from the native side.</summary> |
| `void Jump()` | 242 | summary> |
| `void Move(Vector3 worldDirection, bool sprint = false)` | 253 | summary> |
| `CharacterStateSnapshot Update(float dt, Vector3 worldGravity)` | 279 | summary> |
| `CharacterGroundState GetGroundState()` | 397 | summary>Get the raw native ground state byte.</summary> |
| `Vector3 GetGroundNormal()` | 411 | summary>Get the ground normal beneath the character.</summary> |
| `uint GetGroundBodyId()` | 418 | summary>Get the body ID the character is standing on (0 if airborne).</summary> |
| `void SetEnhancedEdgeRemoval(bool enabled)` | 425 | summary>Enable or disable enhanced internal edge removal (reduces catching on mesh seams).</summary> |
| `void Dispose()` | 436 | summary>Destroy the native character controller.</summary> |

### 源文件 `YamaEngine/Physics/CharacterControllerReal.cs`

该文件 784 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.CharacterControllerState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerReal.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>角色控制器状态。</summary>

#### `YamaEngine.Physics.CharacterControllerConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerReal.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>角色控制器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 45 | summary>胶囊体半径。</summary> |
| `float HalfHeight` | 48 | summary>胶囊体半高度（总高度 = 2 * (Radius + HalfHeight)）。</summary> |
| `float StepHeight` | 51 | summary>步骤高度（自动上台阶的最大高度）。</summary> |
| `float MaxSlopeAngle` | 54 | summary>最大可行走斜坡角度（弧度）。</summary> |
| `float SkinWidth` | 57 | summary>Skin宽度（避免卡入几何体）。</summary> |
| `float MinMoveDistance` | 60 | summary>最小移动距离（低于此距离不移动）。</summary> |
| `PhysicsVector3 Gravity` | 63 | summary>重力。</summary> |
| `float MaxFallSpeed` | 66 | summary>最大下落速度。</summary> |
| `float PushMass` | 69 | summary>推挤质量（推动动态物体的等效质量）。</summary> |
| `float MaxSlopeCos` | 72 | summary>斜坡最大cos值（cos(MaxSlopeAngle)）。</summary> |
| `static readonly CharacterControllerConfig Default = new CharacterControllerConfig` | 74 |  |

#### `YamaEngine.Physics.CharacterMoveResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerReal.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>角色控制器移动结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 ActualMotion` | 93 | summary>实际移动向量。</summary> |
| `PhysicsVector3 RemainingMotion` | 96 | summary>剩余未移动向量。</summary> |
| `PhysicsVector3 GroundNormal` | 99 | summary>接触地面的法线。</summary> |
| `bool IsGrounded` | 102 | summary>是否在地面上。</summary> |
| `List<int> HitBodies` | 105 | summary>碰撞到的物体列表。</summary> |
| `CharacterMoveResult()` | 107 |  |

#### `YamaEngine.Physics.CharacterControllerReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CharacterControllerReal.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器 —— 基于胶囊形状的运动学碰撞控制器。 / 通过扫掠检测实现精确的移动、台阶攀登、斜坡处理和地面检测。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterControllerReal(PhysicsWorld world, CharacterControllerConfig config = default)` | 151 |  |
| `PhysicsVector3 Position` | 173 |  |
| `PhysicsVector3 Velocity` | 174 |  |
| `PhysicsVector3 GroundNormal` | 175 |  |
| `CharacterControllerState State` | 176 |  |
| `bool IsGrounded` | 177 |  |
| `CharacterControllerConfig Config` | 178 |  |
| `CharacterMoveResult Move(PhysicsVector3 motion)` | 185 | summary>执行移动（包含完整的扫掠+台阶+斜坡处理）。</summary> |
| `void Jump(PhysicsVector3 jumpVelocity)` | 551 | summary>执行跳跃。</summary> |
| `void JumpWithForce(float force)` | 564 | summary>按力跳跃。</summary> |
| `void UpdatePlatformFollow(float dt)` | 709 | summary>更新平台跟随。</summary> |
| `AABBShape GetCapsuleAABB()` | 758 | summary>获取胶囊体世界空间AABB。</summary> |
| `void Reset(PhysicsVector3 position)` | 769 | summary>重置控制器状态。</summary> |

### 源文件 `YamaEngine/Physics/CharacterControllerSystem.cs`

该文件 2505 行；下列 27 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.CharacterShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器的形状类型。 / 胶囊适合大多数人形角色，Box适合一些方形物体(比如推箱子小游戏)。

#### `YamaEngine.Physics.CharacterState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器的状态。外面读取这个来判断角色现在在地上/空中/爬墙。 / /summary>

#### `YamaEngine.Physics.MovementMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色移动模式。Walk是正常走，Run是跑步，Crouch是蹲下，Slide是滑铲。 / 滑铲时胶囊变矮变长，可以钻缝。

#### `YamaEngine.Physics.CharacterConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：45
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器的配置参数。一堆可调的常量，调参用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterShapeType ShapeType` | 89 | summary>形状类型。默认胶囊。</summary> |
| `float CapsuleRadius` | 92 | summary>胶囊半径。</summary> |
| `float CapsuleHeight` | 95 | summary>胶囊高度(从脚到头顶，不含两个半球)。</summary> |
| `Vector3 BoxHalfExtents` | 98 | summary>盒子半尺寸(XZ平面)。</summary> |
| `float MaxWalkSpeed` | 101 | summary>最大行走速度(m/s)。</summary> |
| `float MaxRunSpeed` | 104 | summary>最大奔跑速度(m/s)。</summary> |
| `float MaxCrouchSpeed` | 107 | summary>蹲下时的最大速度。</summary> |
| `float MaxAirSpeed` | 110 | summary>空中最大速度(控制力比地面弱)。</summary> |
| `float GroundAcceleration` | 113 | summary>加速度。地面加速度一般比较大。</summary> |
| `float AirAcceleration` | 116 | summary>空中加速度。比地面小很多，不然就是个飞行游戏了。</summary> |
| `float GroundDeceleration` | 119 | summary>减速度(松开方向键时)。</summary> |
| `float JumpHeight` | 122 | summary>跳跃高度(米)。</summary> |
| `int MaxJumpCount` | 125 | summary>跳跃次数。2 = 二段跳。</summary> |
| `float GravityScale` | 128 | summary>重力倍率。1.0 = 正常重力。</summary> |
| `bool CanAirControl` | 131 | summary>能否在空中变向。</summary> |
| `float AirControlFactor` | 134 | summary>空中控制力度(0~1)。</summary> |
| `bool CanWallSlide` | 137 | summary>能否滑墙(贴墙时按方向能贴住)。</summary> |
| `float WallSlideMaxSpeed` | 140 | summary>滑墙速度上限。</summary> |
| `bool CanWallJump` | 143 | summary>能否蹬墙跳。</summary> |
| `float WallJumpHorizontalSpeed` | 146 | summary>蹬墙跳的水平速度。</summary> |
| `float WallJumpVerticalSpeed` | 149 | summary>蹬墙跳的垂直速度。</summary> |
| `float MaxSlopeAngle` | 152 | summary>最大爬坡角度(度)。超过这个角度就上不去。</summary> |
| `float StepHeight` | 155 | summary>自动踏步高度。低于这个高度的台阶自动跨过去。</summary> |
| `float GroundCheckDistance` | 158 | summary>地面检测距离。从脚底向下多少距离算"接触地面"。</summary> |
| `float GroundProbeRadius` | 161 | summary>地面检测球半径(用球扫更稳)。</summary> |
| `bool CanPushBodies` | 164 | summary>能否推动Dynamic刚体。</summary> |
| `float PushForce` | 167 | summary>推力大小。太大会推飞所有东西。</summary> |
| `float Mass` | 170 | summary>角色质量(用于计算推力)。</summary> |
| `ushort CollisionLayer` | 173 | summary>碰撞层(对外是哪个层)。</summary> |
| `ushort CollisionMask` | 176 | summary>碰撞掩码(和哪些层碰撞)。</summary> |
| `float CrouchHeightReduction` | 179 | summary>蹲下时的高度缩减。</summary> |
| `float SlideMinSpeed` | 182 | summary>滑铲最小速度。低于这个速度自动停止滑铲。</summary> |
| `float SlideAcceleration` | 185 | summary>滑铲加速度(重力分量+人为加成)。</summary> |
| `float SlideDeceleration` | 188 | summary>滑铲减速度(平地时减速)。</summary> |
| `float Friction` | 191 | summary>摩擦系数(和地面材质有关)。</summary> |
| `bool CanClimbLadder` | 194 | summary>是否能爬梯子。</summary> |
| `float ClimbSpeed` | 197 | summary>爬梯子速度。</summary> |
| `bool CanSwim` | 200 | summary>是否能游水。</summary> |
| `float SwimSpeed` | 203 | summary>游水速度。</summary> |
| `float Buoyancy` | 206 | summary>浮力强度。1=中性浮力，>1上浮，<1下沉。</summary> |
| `float WaterDrag` | 209 | summary>水阻力。</summary> |
| `float MaxFallSpeed` | 212 | summary>最大坠落速度(terminal velocity)，防止下落速度无限增长。</summary> |
| `float TurnSpeed` | 215 | summary>转向速度(度/秒)。控制角色朝向变化的快慢。</summary> |
| `bool AutoFaceMoveDirection` | 218 | summary>是否自动转向到移动方向。</summary> |
| `static CharacterConfig Default` | 221 | summary>默认配置。</summary> |

#### `YamaEngine.Physics.CharacterCollisionInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色碰撞信息。每次碰撞检测都填充这个，外面可以读取来播放音效/触发事件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int HitEntityId` | 276 | summary>碰到的物体ID。0表示没有。</summary> |
| `Vector3 Point` | 279 | summary>接触点(世界坐标)。</summary> |
| `Vector3 Normal` | 282 | summary>接触法线(从被碰物体指向角色)。</summary> |
| `float Penetration` | 285 | summary>穿透深度。</summary> |
| `float Distance` | 288 | summary>接触距离（沿法线到表面的距离）。</summary> |
| `Vector3 OtherVelocity` | 291 | summary>碰撞运动学物体时该物体的速度。</summary> |
| `bool IsDynamicBody` | 294 | summary>接触的物体是否是Dynamic刚体。</summary> |
| `bool IsPlatform` | 297 | summary>接触的物体是否可踩(比如移动平台)。</summary> |
| `SurfaceType SurfaceKind` | 300 | summary>所属表面类型(地面/墙/天花板)。</summary> |

#### `YamaEngine.Physics.SurfaceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:304`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>表面类型分类。</summary>

#### `YamaEngine.Physics.ICharacterWorldQuery`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:319`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色与世界的交互查询接口。 / 实现这个接口来连接角色控制器和实际的物理世界。

#### `YamaEngine.Physics.CharacterInput`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器输入。由外部游戏代码填充。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 MoveDirection` | 360 | summary>移动方向(XZ平面，已归一化)。零向量表示不动。</summary> |
| `Quaternion CameraRotation` | 363 | summary>视角朝向(用于把MoveDirection从屏幕空间转到世界空间)。</summary> |
| `bool IsRunning` | 366 | summary>是否按住奔跑键。</summary> |
| `bool IsCrouching` | 369 | summary>是否按住蹲下键。</summary> |
| `bool JumpPressed` | 372 | summary>是否在当前帧按下了跳跃键(边缘触发，按住不算)。</summary> |
| `bool JumpHeld` | 375 | summary>是否按住跳跃键(持续按住)。</summary> |
| `bool InteractPressed` | 378 | summary>是否按下了互动键(用于爬梯子、抓边缘)。</summary> |
| `bool SlidePressed` | 381 | summary>是否按下了滑铲键。</summary> |
| `bool IsAiming` | 384 | summary>是否按住瞄准键(瞄准时移动慢)。</summary> |
| `Vector3 ExternalForce` | 387 | summary>外部施加的力(比如被爆炸推开)。</summary> |
| `Vector3 ExternalVelocity` | 390 | summary>外部施加的速度(瞬间改变速度，比如被击退)。</summary> |

#### `YamaEngine.Physics.CharacterOutput`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:396`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器输出。每帧更新后返回给外部代码。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 399 | summary>更新后的世界位置。</summary> |
| `Quaternion Orientation` | 402 | summary>更新后的朝向。</summary> |
| `Vector3 HorizontalVelocity` | 405 | summary>当前水平速度(XZ)。</summary> |
| `float VerticalVelocity` | 408 | summary>当前垂直速度(Y)。</summary> |
| `CharacterState State` | 411 | summary>当前状态。</summary> |
| `MovementMode Mode` | 414 | summary>当前移动模式。</summary> |
| `Vector3 GroundNormal` | 417 | summary>当前地面法线。零表示不在地面。</summary> |
| `int GroundEntityId` | 420 | summary>当前踩的物体ID。0表示地面。</summary> |
| `int JumpsRemaining` | 423 | summary>剩余跳跃次数。</summary> |
| `bool DidJump` | 426 | summary>是否在本帧起跳。</summary> |
| `bool DidLand` | 429 | summary>是否在本帧落地。</summary> |
| `List<CharacterCollisionInfo> Collisions` | 432 | summary>本帧所有碰撞信息(用于音效/特效)。</summary> |
| `float CurrentHeight` | 435 | summary>当前实际形状高度(蹲下时变小)。</summary> |
| `bool IsInWater` | 438 | summary>是否在水中。</summary> |
| `float WaterDepth` | 441 | summary>当前水深(0=没水, 1=脚, 2=腰, 3=完全浸没)。</summary> |
| `bool IsOnLadder` | 444 | summary>是否在爬梯子。</summary> |
| `bool IsWallSliding` | 447 | summary>是否在滑墙。</summary> |
| `bool IsLedgeHanging` | 450 | summary>是否在抓边缘。</summary> |
| `float Speed` | 453 | summary>当前移动速度大小。</summary> |

#### `YamaEngine.Physics.CharacterControllerSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:460`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器。一个完整的Kinematic角色控制器实现。 / 继承IDisposable因为可能有非托管资源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ref CharacterConfig Config` | 504 | summary>当前配置。</summary> |
| `Vector3 Position` | 507 | summary>当前位置(只读)。</summary> |
| `Quaternion Orientation` | 510 | summary>当前朝向(只读)。</summary> |
| `Vector3 HorizontalVelocity` | 513 | summary>当前水平速度(只读)。</summary> |
| `float VerticalVelocity` | 516 | summary>当前垂直速度(只读)。</summary> |
| `CharacterState State` | 519 | summary>当前状态。</summary> |
| `MovementMode Mode` | 522 | summary>当前移动模式。</summary> |
| `bool IsOnGround` | 525 | summary>是否在地面。</summary> |
| `int JumpsRemaining` | 528 | summary>剩余跳跃次数。</summary> |
| `Vector3 GroundNormal` | 531 | summary>当前地面法线。</summary> |
| `IReadOnlyList<CharacterCollisionInfo> Collisions` | 534 | summary>本帧碰撞列表。</summary> |
| `CharacterControllerSystem() : this(CharacterConfig.Default)` | 541 | summary>用默认配置创建角色控制器。</summary> |
| `CharacterControllerSystem(CharacterConfig config)` | 544 | summary>用自定义配置创建角色控制器。</summary> |
| `void BindWorld(ICharacterWorldQuery world)` | 553 | summary>绑定到物理世界。</summary> |
| `void SetPosition(Vector3 position)` | 559 | summary>设置初始位置。</summary> |
| `void SetOrientation(Quaternion orientation)` | 565 | summary>设置初始朝向。</summary> |
| `void SetVelocity(Vector3 horizontal, float vertical)` | 571 | summary>强制设置速度(比如被传送后清零)。</summary> |
| `void Reset()` | 578 | summary>重置状态(比如角色死亡后重生)。</summary> |
| `CharacterOutput Update(CharacterInput input, float dt)` | 603 | summary> |
| `void GetStats(out int sweeps, out int overlaps, out float updateTimeMs)` | 1483 | summary>获取最近一帧的性能统计。</summary> |
| `void ApplyKnockback(Vector3 direction, float strength)` | 1491 | summary>手动施加一个冲量(被击退等)。</summary> |
| `void Teleport(Vector3 position, Quaternion? orientation = null)` | 1500 | summary>手动设置位置(传送)。</summary> |
| `void Stop()` | 1512 | summary>强制停止移动。</summary> |
| `void Dispose()` | 1518 |  |

#### `YamaEngine.Physics.MathHelper`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:1532`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Lerp(float a, float b, float t)` | 1535 |  |
| `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | 1538 |  |
| `static float WrapAngle(float angle)` | 1542 |  |
| `static float WrapAnglePositive(float angle)` | 1551 |  |
| `static float SmoothDamp(float current, float target, ref float velocity,` | 1559 |  |

#### `YamaEngine.Physics.CharacterControllerManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:1591`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器管理器。管理一个场景里所有的角色控制器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 1599 | summary>控制器数量。</summary> |
| `void BindWorld(ICharacterWorldQuery world)` | 1602 | summary>绑定物理世界。</summary> |
| `int Create(CharacterConfig config)` | 1610 | summary>创建一个新控制器。</summary> |
| `int Create()` | 1622 | summary>创建一个默认配置的控制器。</summary> |
| `CharacterControllerSystem? Get(int id)` | 1628 | summary>获取控制器。</summary> |
| `bool Remove(int id)` | 1634 | summary>移除控制器。</summary> |
| `void UpdateAll(Dictionary<int, CharacterInput> inputs, float dt)` | 1647 | summary>更新所有控制器。</summary> |
| `void UpdateAll(CharacterInput input, float dt)` | 1659 | summary>更新所有控制器(用同一个输入，调试用)。</summary> |
| `void Clear()` | 1666 | summary>清空所有控制器。</summary> |

#### `YamaEngine.Physics.CharacterPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:1681`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>一些预设的角色配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CharacterConfig FPSCharacter` | 1684 | summary>标准FPS角色: 中等身高，速度适中，能跳。</summary> |
| `static CharacterConfig ActionCharacter` | 1729 | summary>第三人称动作游戏角色: 能跑能跳能滑铲。</summary> |
| `static CharacterConfig PlatformerCharacter` | 1777 | summary>平台游戏角色: 跳跃能力强，操作感强。</summary> |
| `static CharacterConfig DriverCharacter` | 1825 | summary>载具驾驶员: 站立，速度低，不能跳。</summary> |
| `static CharacterConfig SmallCreature` | 1870 | summary>小怪/动物: 矮小，速度快，跳跃强。</summary> |
| `static CharacterConfig LargeBoss` | 1915 | summary>大型Boss: 高大，移动慢，推力强。</summary> |

#### `YamaEngine.Physics.CharacterEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:1968`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色事件类型。外部可以监听这些事件来播放音效/特效/动画。 / /summary>

#### `YamaEngine.Physics.CharacterEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:1990`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>角色事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterEventType Type` | 1992 |  |
| `Vector3 Position` | 1993 |  |
| `Vector3 Normal` | 1994 |  |
| `float Speed` | 1995 |  |
| `int EntityId` | 1996 |  |

#### `YamaEngine.Physics.CharacterEventQueue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2002`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 事件队列。CharacterControllerSystem每帧产生事件，外面读取。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterEventQueue(int maxEvents = 64)` | 2007 |  |
| `void Enqueue(CharacterEvent evt)` | 2012 |  |
| `bool TryDequeue(out CharacterEvent evt)` | 2019 |  |
| `void Clear()` | 2024 |  |
| `int Count` | 2026 |  |

#### `YamaEngine.Physics.CharacterDebugInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2036`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色调试信息。给PhysicsDebugger用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 2038 |  |
| `Quaternion Orientation` | 2039 |  |
| `Vector3 Velocity` | 2040 |  |
| `Vector3 GroundNormal` | 2041 |  |
| `CharacterState State` | 2042 |  |
| `MovementMode Mode` | 2043 |  |
| `float CurrentHeight` | 2044 |  |
| `float CurrentRadius` | 2045 |  |
| `bool IsOnGround` | 2046 |  |
| `bool IsWallSliding` | 2047 |  |
| `bool IsInWater` | 2048 |  |
| `int JumpsRemaining` | 2049 |  |
| `Vector3 WallNormal` | 2050 |  |
| `Vector3 MoveDirection` | 2051 |  |

#### `YamaEngine.Physics.CharacterDebugExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2057`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 调试信息扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CharacterDebugInfo GetDebugInfo(this CharacterControllerSystem controller)` | 2059 |  |

#### `YamaEngine.Physics.ZoneEffectType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2090`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>区域效果类型。</summary>

#### `YamaEngine.Physics.ZoneEffect`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>区域效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ZoneEffectType Type` | 2105 |  |
| `float Strength` | 2106 |  |
| `Vector3 Direction` | 2107 |  |
| `float Radius` | 2108 |  |
| `Vector3 Center` | 2109 |  |

#### `YamaEngine.Physics.CharacterZoneManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>区域效果管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ZoneCount` | 2118 |  |
| `void AddZone(ZoneEffect zone)` | 2120 |  |
| `void RemoveZone(ZoneEffect zone)` | 2125 |  |
| `void Clear()` | 2130 |  |
| `List<ZoneEffect> GetActiveZones(int characterId, Vector3 position)` | 2137 | summary>查询某个角色当前处于哪些区域内。</summary> |
| `void ApplyZones(ref CharacterInput input, Vector3 position, ref Vector3 externalForce)` | 2151 | summary>把区域效果应用到角色输入上。</summary> |

#### `YamaEngine.Physics.AICharacterController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / AI角色控制器。封装了寻路+输入生成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterControllerSystem Controller` | 2215 |  |
| `Vector3 Target` | 2216 |  |
| `bool HasTarget` | 2217 |  |
| `float StopDistance` | 2218 |  |
| `bool IsRunning` | 2224 |  |
| `AICharacterController(CharacterControllerSystem controller)` | 2230 |  |
| `void SetTarget(Vector3 target, bool run = false)` | 2236 | summary>设置目标点。</summary> |
| `void ClearTarget()` | 2244 | summary>清除目标。</summary> |
| `CharacterOutput Update(Quaternion cameraRotation, float dt)` | 2250 | summary>更新AI，生成输入并交给控制器。</summary> |

#### `YamaEngine.Physics.CharacterStateSnapshotNetwork`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 2307 |  |
| `Quaternion Orientation` | 2308 |  |
| `Vector3 HorizontalVelocity` | 2309 |  |
| `float VerticalVelocity` | 2310 |  |
| `CharacterState State` | 2311 |  |
| `MovementMode Mode` | 2312 |  |
| `int JumpsRemaining` | 2313 |  |
| `float CurrentHeight` | 2314 |  |
| `int SequenceNumber;  // 帧序号，用于回滚` | 2315 |  |
| `float Timestamp` | 2316 |  |

#### `YamaEngine.Physics.CharacterStateHistory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色状态历史记录。用于客户端预测和回滚。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterStateHistory(int maxSize = 120)` | 2327 |  |
| `void Record(CharacterControllerSystem controller, int sequence, float timestamp)` | 2332 |  |
| `bool TryGetSnapshot(int sequence, out CharacterStateSnapshotNetwork snapshot)` | 2352 | summary>获取指定帧序号的状态快照。</summary> |
| `CharacterStateSnapshotNetwork Latest` | 2367 | summary>获取最近的状态。</summary> |
| `int Count` | 2370 |  |
| `void Clear()` | 2372 |  |

#### `YamaEngine.Physics.CharacterInputFrame`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Timestamp` | 2384 |  |
| `CharacterInput Input` | 2385 |  |
| `Vector3 Position` | 2386 |  |
| `Quaternion Orientation` | 2387 |  |

#### `YamaEngine.Physics.CharacterInputRecorder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2391`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>角色输入录制器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRecording` | 2397 |  |
| `int FrameCount` | 2398 |  |
| `void StartRecording()` | 2400 |  |
| `void StopRecording()` | 2407 |  |
| `void RecordFrame(CharacterInput input, Vector3 pos, Quaternion ori, float dt)` | 2412 |  |
| `IReadOnlyList<CharacterInputFrame> Frames` | 2425 |  |
| `void SaveToFile(string path)` | 2427 |  |
| `void LoadFromFile(string path)` | 2433 |  |

#### `YamaEngine.Physics.ThirdPersonFollowCamera`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CharacterControllerSystem.cs:2445`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>第三人称跟随相机。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 2458 |  |
| `Vector3 LookAt` | 2459 |  |
| `float Yaw` | 2460 |  |
| `float Pitch` | 2465 |  |
| `float Distance` | 2470 |  |
| `ThirdPersonFollowCamera(Vector3 initialPos)` | 2476 |  |
| `void Update(Vector3 targetPos, float dt, Vector2 lookDelta)` | 2482 |  |
| `Quaternion GetCameraRotation()` | 2500 |  |

### 源文件 `YamaEngine/Physics/ClothDestructionSystem.cs`

该文件 879 行；下列 15 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Physics.ClothSpringType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 弹簧类型。质点-弹簧布料模型中三类弹簧对应不同力学行为： / - Structural：结构弹簧，连接相邻行列粒子，抵抗拉伸；

#### `YamaEngine.Physics.ClothParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 63 | summary>当前位置</summary> |
| `Vector3 PrevPosition` | 65 | summary>上一帧位置（Verlet 积分用）</summary> |
| `Vector3 Velocity` | 67 | summary>速度</summary> |
| `float InvMass` | 69 | summary>逆质量（0 = 钉住的固定点）</summary> |
| `int Pinned` | 71 | summary>是否固定（钉住）</summary> |
| `bool Movable` | 74 | summary>是否可移动</summary> |

#### `YamaEngine.Physics.ClothSpring`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int A` | 84 | summary>粒子 A 索引</summary> |
| `int B` | 86 | summary>粒子 B 索引</summary> |
| `float RestLength` | 88 | summary>静止长度</summary> |
| `float Stiffness` | 90 | summary>弹簧刚度系数</summary> |
| `ClothSpringType Type` | 92 | summary>弹簧类型</summary> |

#### `YamaEngine.Physics.ClothConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料配置。描述一块布料的网格分辨率、物理参数等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Cols = 20` | 101 | summary>网格列数（横向粒子数）</summary> |
| `int Rows = 20` | 103 | summary>网格行数（纵向粒子数）</summary> |
| `float Spacing = 0.1f` | 105 | summary>粒子间距（米）</summary> |
| `float ParticleMass = 0.02f` | 107 | summary>粒子质量（千克）</summary> |
| `float StructuralStiffness = 0.9f` | 109 | summary>结构弹簧刚度</summary> |
| `float ShearStiffness = 0.7f` | 111 | summary>剪切弹簧刚度</summary> |
| `float BendStiffness = 0.4f` | 113 | summary>弯曲弹簧刚度</summary> |
| `float Damping = 0.02f` | 115 | summary>全局阻尼（空气阻力）</summary> |
| `Vector3 WindDirection = new(1, 0, 0)` | 117 | summary>风力方向（世界空间）</summary> |
| `float WindStrength = 0.5f` | 119 | summary>风力强度</summary> |
| `bool PinCorners = true` | 121 | summary>是否固定四角</summary> |
| `bool PinTopRow = true` | 123 | summary>是否固定顶边</summary> |
| `int ConstraintIterations = 8` | 125 | summary>距离约束求解迭代次数</summary> |
| `float CollisionRadius = 0.3f` | 127 | summary>碰撞体半径（简化球体碰撞）</summary> |

#### `YamaEngine.Physics.ClothAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:134`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 137 | summary>资产名称</summary> |
| `ClothConfig Config = new()` | 139 | summary>布料配置</summary> |

#### `YamaEngine.Physics.ClothComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:145`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料组件。挂载到实体上，引用布料资产并持有运行时粒子数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClothAsset? Asset` | 148 | summary>布料资产</summary> |
| `ClothParticle[]? Particles` | 150 | summary>运行时粒子数组</summary> |
| `ClothSpring[]? Springs` | 152 | summary>运行时弹簧数组</summary> |
| `Vector3 CollisionCenter` | 154 | summary>碰撞体中心（世界空间，单球近似）</summary> |
| `bool UseGPU` | 156 | summary>是否使用 GPU 模拟</summary> |
| `bool Enabled` | 158 | summary>是否启用</summary> |

#### `YamaEngine.Physics.ClothSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料模拟器。实现质点-弹簧模型 + 位置约束求解（PBD 风格）。 / 支持风力、阻尼、碰撞体交互、自碰撞（粒子间距下限）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClothConfig Config` | 169 | summary>配置</summary> |
| `ClothParticle[]? Particles` | 171 | summary>粒子数组</summary> |
| `ClothSpring[]? Springs` | 173 | summary>弹簧数组</summary> |
| `bool IsInitialized` | 178 | summary>是否已初始化</summary> |
| `ClothSimulator(ClothConfig config)` | 180 |  |
| `void Initialize(Vector3 origin)` | 185 | summary> |
| `void StepCPU(float dt, Vector3 gravity, Vector3 collisionCenter)` | 256 | summary> |
| `void InitializeGPU(RHIDevice device)` | 393 | summary>初始化 GPU 模拟路径（延迟创建 RHI 资源）。</summary> |
| `void StepGPU(float dt, Vector3 gravity, Vector3 collisionCenter, RHICommandList cmd)` | 401 | summary>GPU 求解：调度计算着色器进行积分与约束。</summary> |
| `Vector3[] GetPositions()` | 409 | summary>获取渲染用粒子位置（用于上传到顶点缓冲）。</summary> |

#### `YamaEngine.Physics.ClothGPUSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:422`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / GPU 布料模拟器。通过 RHI 计算着色器并行求解质点-弹簧系统。 / 维护粒子/弹簧的结构化缓冲，每帧 Dispatch 积分 + 约束求解。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 439 |  |
| `float DeltaTime` | 440 |  |
| `Vector3 Wind` | 441 |  |
| `float Damping` | 442 |  |
| `Vector3 CollisionCenter` | 443 |  |
| `float CollisionRadius` | 444 |  |
| `int ParticleCount` | 445 |  |
| `int SpringCount` | 446 |  |
| `int ConstraintIterations` | 447 |  |
| `float Padding` | 448 |  |
| `ClothGPUSimulator(RHIDevice device, int particleCount, int springCount)` | 451 |  |
| `void UploadParticles(ClothParticle[] particles, ClothSpring[] springs)` | 507 | summary>上传粒子与弹簧数据到 GPU。</summary> |
| `void Dispatch(float dt, Vector3 gravity, Vector3 collisionCenter,` | 518 | summary>调度 GPU 布料积分与约束求解。</summary> |
| `void ReadbackParticles(ClothParticle[] dst)` | 563 | summary>回读粒子数据到 CPU（用于渲染或同步）。</summary> |

#### `YamaEngine.Physics.DestructibleMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:578`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 581 | summary>材料名称</summary> |
| `float Hardness = 5f` | 583 | summary>硬度：抗冲击阈值（冲击动能低于此值不碎裂）</summary> |
| `float Brittleness = 1f` | 585 | summary>脆性：高于阈值后碎块数量倍率（越大越碎）</summary> |
| `float Density = 2500f` | 587 | summary>密度（kg/m³），用于碎块质量计算</summary> |
| `int MaxDestructibleDepth = 2` | 589 | summary>最大破坏深度（0 = 不可再碎，控制层级递归）</summary> |
| `int DebrisParticleCount = 20` | 591 | summary>碎屑粒子数量</summary> |
| `float ChunkFriction = 0.6f` | 593 | summary>碎块间摩擦力</summary> |
| `float ChunkRestitution = 0.2f` | 595 | summary>碎块弹性</summary> |

#### `YamaEngine.Physics.DestructibleChunk`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碎块（Chunk）。破坏层级中的一个碎块节点，包含几何与层级关系。 / 断裂时为可见碎块生成刚体，断裂前作为整体的一部分存在。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 605 | summary>碎块唯一 ID</summary> |
| `int ParentId = -1` | 607 | summary>父碎块 ID（-1 为根）</summary> |
| `int Depth` | 609 | summary>层级深度</summary> |
| `Vector3 Center` | 611 | summary>中心位置（局部空间）</summary> |
| `Vector3 HalfExtents` | 613 | summary>半尺寸（AABB）</summary> |
| `List<Vector3> Vertices = new()` | 615 | summary>顶点（相对于碎块中心）</summary> |
| `List<int> Indices = new()` | 617 | summary>三角形索引</summary> |
| `List<int> Children = new()` | 619 | summary>子碎块 ID 列表</summary> |
| `bool IsFractured` | 621 | summary>是否已断裂</summary> |
| `float Stress` | 623 | summary>当前应力值</summary> |
| `float BreakThreshold` | 625 | summary>断裂阈值</summary> |
| `int PhysicsEntityId = -1` | 627 | summary>断裂后生成的物理实体 ID</summary> |
| `bool IsVisible = true` | 629 | summary>是否可见（未断裂时为整体，断裂后子块可见）</summary> |

#### `YamaEngine.Physics.DestructibleAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:637`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 640 | summary>资产名称</summary> |
| `List<DestructibleChunk> Chunks = new()` | 642 | summary>所有碎块（按 Id 索引）</summary> |
| `int RootChunkId = -1` | 644 | summary>根碎块 Id</summary> |
| `DestructibleMaterial Material = new()` | 646 | summary>材质</summary> |
| `Vector3 HalfExtents = new(0.5f, 0.5f, 0.5f)` | 648 | summary>原始包围盒半尺寸</summary> |

#### `YamaEngine.Physics.DestructibleComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:654`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 可破坏组件。挂载到实体上，引用资产并持有运行时碎块状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DestructibleAsset? Asset` | 657 | summary>资产</summary> |
| `List<DestructibleChunk>? RuntimeChunks` | 659 | summary>运行时碎块副本（可被修改）</summary> |
| `bool Enabled` | 661 | summary>是否启用</summary> |
| `int DebrisSpawned` | 663 | summary>已生成碎屑粒子数（用于统计）</summary> |

#### `YamaEngine.Physics.DebrisParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:669`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碎屑粒子。断裂时生成的视觉效果粒子。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 672 | summary>位置</summary> |
| `Vector3 Velocity` | 674 | summary>速度</summary> |
| `float Size` | 676 | summary>大小</summary> |
| `float Lifetime` | 678 | summary>剩余寿命（秒）</summary> |

#### `YamaEngine.Physics.VoronoiFracture`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:686`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Voronoi 碎裂器。基于随机种子点生成 Voronoi 剖分， / 将原始几何分割为若干凸碎块。此处采用简化实现：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<DestructibleChunk> Fracture(Vector3 halfExtents, int seedCount,` | 698 | summary> |

#### `YamaEngine.Physics.ClothSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothDestructionSystem.cs:803`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料系统。实现 ECS 的 ISystem 接口，统一驱动所有布料组件。 / 根据组件配置选择 CPU 或 GPU 求解路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 806 | summary>系统名称</summary> |
| `PhysicsWorld? PhysicsWorld` | 809 | summary>物理世界引用（用于碰撞查询）</summary> |
| `RHIDevice? Device` | 811 | summary>RHI 设备引用（GPU 路径）</summary> |
| `RHICommandList? ComputeCmd` | 813 | summary>计算命令列表（GPU 路径复用）</summary> |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 815 | summary>重力</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 821 | summary>每帧更新：推进所有布料。</summary> |
| `void AssignCloth(EntityComponentSystem ecs, int entityId, ClothAsset asset, bool useGPU = false)` | 863 | summary>为实体挂载布料。</summary> |
| `void BindPhysics(PhysicsWorld world)` | 875 | summary>绑定物理世界。</summary> |
| `void BindDevice(RHIDevice device)` | 877 | summary>绑定 RHI 设备（启用 GPU 布料）。</summary> |

### 源文件 `YamaEngine/Physics/ClothSimulationSystem.cs`

该文件 488 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.ClothPBDParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothSimulationSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>布料质点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 34 |  |
| `Vector3 PreviousPosition` | 35 |  |
| `Vector3 Velocity` | 36 |  |
| `Vector3 AccumulatedForce` | 37 |  |
| `float Mass` | 38 |  |
| `float InvMass` | 39 |  |
| `bool Pinned` | 40 |  |
| `Vector3 PinnedPosition` | 41 |  |
| `float Radius` | 42 |  |

#### `YamaEngine.Physics.ClothPBDConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ClothSimulationSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>布料约束类型。</summary>

#### `YamaEngine.Physics.ClothPBDConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ClothSimulationSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>距离约束 (可断裂)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleA` | 57 |  |
| `int ParticleB` | 58 |  |
| `float RestLength` | 59 |  |
| `float Stiffness` | 60 |  |
| `ClothPBDConstraintType Type` | 61 |  |
| `bool Torn` | 62 |  |
| `float TearThreshold` | 63 |  |
| `ClothPBDConstraint(int a, int b, float restLength, float stiffness, ClothPBDConstraintType type, float tearThreshold = float.MaxValue)` | 65 |  |

#### `YamaEngine.Physics.ClothSimulationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ClothSimulationSystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料模拟系统主类 —— PBD求解。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 91 |  |
| `int SolverIterations` | 92 |  |
| `int SubSteps` | 93 |  |
| `float VelocityDamping` | 94 |  |
| `float WindDragCoefficient` | 95 |  |
| `float SelfCollisionRadius` | 96 |  |
| `float GlobalStiffness` | 97 |  |
| `Vector3? BoundaryMin` | 104 |  |
| `Vector3? BoundaryMax` | 105 |  |
| `float BoundaryRestitution` | 106 |  |
| `int ParticleCount` | 108 |  |
| `int ConstraintCount` | 109 |  |
| `int ActiveConstraintCount` | 110 |  |
| `void SetWindField(WindFieldSystem? windField)` | 122 | summary>设置风场系统 (可选, 用于风力交互)。</summary> |
| `void SetParticles(ClothPBDParticle[] particles)` | 125 | summary>设置质点数组。</summary> |
| `ClothPBDParticle[] Particles` | 130 |  |
| `void AddConstraint(int a, int b, float stiffness, ClothPBDConstraintType type, float tearThreshold = float.MaxValue)` | 133 | summary>添加约束。</summary> |
| `void AddTriangle(int a, int b, int c)` | 141 | summary>添加三角形 (用于法线计算和渲染)。</summary> |
| `void PinParticle(int index, Vector3? position = null)` | 144 | summary>钉住质点 (固定点约束/钉子约束)。</summary> |
| `void UnpinParticle(int index, float mass)` | 153 | summary>解除钉住。</summary> |
| `static ClothSimulationSystem CreateFromGrid(` | 162 | summary>从网格创建布料。</summary> |
| `void Step(float deltaTime)` | 247 | summary>执行布料模拟步。</summary> |
| `Vector3[] GetPositions()` | 464 | summary>获取所有质点位置。</summary> |
| `int GetTornConstraintCount()` | 473 | summary>获取断裂的约束数量。</summary> |
| `void ApplyForce(int index, Vector3 force)` | 482 | summary>对外部施加力到质点。</summary> |

### 源文件 `YamaEngine/Physics/CollisionBaker.cs`

该文件 1817 行；下列 12 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Physics.CollisionShapeKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞形状类型。</summary>

#### `YamaEngine.Physics.CollisionCookingOptions`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞烘焙选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionShapeKind TargetShape = CollisionShapeKind.Auto` | 44 | summary>目标碰撞形状类型。Auto 表示自动选择最优形状。</summary> |
| `int MaxCollisionShapes = 4` | 47 | summary>最大简化碰撞体数量 (SimplifiedCollisionGenerator)。</summary> |
| `int SampleVertexCount = 64` | 50 | summary>随机采样顶点数 (用于从高模生成简化碰撞体)。</summary> |
| `int MaxConvexHullVertices = 256` | 53 | summary>凸包最大顶点数。</summary> |
| `int MaxTrianglesPerSubMesh = 256` | 56 | summary>子网格最大三角形数 (TriangleMesh 子网格分解)。</summary> |
| `int HeightfieldResolution = 64` | 59 | summary>高度场分辨率 (每边的采样点数)。</summary> |
| `float HeightfieldScale = 1.0f` | 62 | summary>高度场高度缩放因子。</summary> |
| `bool MergeCoplanarFaces = true` | 65 | summary>是否使用共面合并 (减少三角形数量)。</summary> |
| `float CoplanarThreshold = 0.999f` | 68 | summary>共面合并阈值 (法线点积)。</summary> |
| `bool FixDegenerateTriangles = true` | 71 | summary>是否自动检测退化三角形并修复。</summary> |
| `float AspectRatioTolerance = 0.3f` | 74 | summary>自动选择形状时的阈值参数 (AABB 长宽比容忍度)。</summary> |

#### `YamaEngine.Physics.CollisionShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞形状数据容器, 存储烘焙生成的碰撞几何体。 / 可直接传递给 PhysicsWorld 创建物理体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionShapeKind Kind` | 88 | summary>形状类型。</summary> |
| `Vector3 HalfExtents` | 91 |  |
| `float SphereRadius` | 94 |  |
| `float CapsuleRadius` | 97 |  |
| `float CapsuleHalfHeight` | 98 |  |
| `Vector3[] ConvexVertices = Array.Empty<Vector3>()` | 101 |  |
| `int[] ConvexIndices = Array.Empty<int>()` | 102 |  |
| `Vector3[] MeshVertices = Array.Empty<Vector3>()` | 105 |  |
| `uint[] MeshIndices = Array.Empty<uint>()` | 106 |  |
| `TriangleMeshSubMesh[] SubMeshes = Array.Empty<TriangleMeshSubMesh>()` | 107 |  |
| `BVHNode[] BvhNodes = Array.Empty<BVHNode>()` | 108 |  |
| `float[] HeightfieldHeights = Array.Empty<float>()` | 111 |  |
| `int HeightfieldWidth` | 112 |  |
| `int HeightfieldHeight` | 113 |  |
| `Vector3 HeightfieldOrigin` | 114 |  |
| `float HeightfieldCellSize` | 115 |  |
| `float HeightfieldHeightScale` | 116 |  |
| `CollisionShape[] SubShapes = Array.Empty<CollisionShape>()` | 119 |  |
| `Vector3[] SubShapeOffsets = Array.Empty<Vector3>()` | 120 |  |
| `Quaternion[] SubShapeRotations = Array.Empty<Quaternion>()` | 121 |  |
| `ShapeType Type` | 125 | summary>形状类型（对应 ShapeType 枚举）。</summary> |
| `Vector3 Offset` | 128 | summary>形状相对质心的偏移。</summary> |
| `float Radius` | 131 | summary>形状半径（球体/胶囊使用）。</summary> |
| `Vector3 Size` | 134 | summary>盒体尺寸。</summary> |
| `AABB ComputeBounds(Vector3 position, Quaternion rotation)` | 137 | summary>计算形状世界包围盒。</summary> |
| `static CollisionShape CreateBox(Vector3 halfExtents)` | 185 | summary>创建 Box 碰撞形状。</summary> |
| `static CollisionShape CreateSphere(float radius)` | 195 | summary>创建 Sphere 碰撞形状。</summary> |
| `static CollisionShape CreateCapsule(float radius, float halfHeight)` | 205 | summary>创建 Capsule 碰撞形状。</summary> |
| `static CollisionShape CreateConvexHull(Vector3[] vertices, int[] indices)` | 216 | summary>创建 ConvexHull 碰撞形状。</summary> |
| `static CollisionShape CreateTriangleMesh(` | 227 | summary>创建 TriangleMesh 碰撞形状。</summary> |
| `static CollisionShape CreateHeightfield(` | 242 | summary>创建 Heightfield 碰撞形状。</summary> |
| `static CollisionShape CreateCompound(` | 259 | summary>创建 Compound 碰撞形状。</summary> |
| `BodyDescriptor ToBodyDescriptor(int entityId = 0,` | 274 | summary> |

#### `YamaEngine.Physics.TriangleMeshSubMesh`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:315`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>三角形网格子网格描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartTriangle` | 318 | summary>起始三角形索引 (索引缓冲区中的偏移, 以3个索引为一个三角形)。</summary> |
| `int TriangleCount` | 321 | summary>三角形数量。</summary> |
| `Vector3 BoundsMin` | 324 | summary>AABB 最小值。</summary> |
| `Vector3 BoundsMax` | 327 | summary>AABB 最大值。</summary> |

#### `YamaEngine.Physics.BVHNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>BVH 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 334 | summary>AABB 最小值。</summary> |
| `Vector3 Max` | 337 | summary>AABB 最大值。</summary> |
| `int LeftChild` | 340 | summary>左子节点索引 (叶节点时为 -1)。</summary> |
| `int RightChild` | 343 | summary>右子节点索引 (叶节点时为 -1)。</summary> |
| `int StartTriangle` | 346 | summary>叶节点时: 起始三角形索引。</summary> |
| `int TriangleCount` | 349 | summary>叶节点时: 三角形数量。</summary> |
| `bool IsLeaf` | 352 | summary>是否为叶节点。</summary> |

#### `YamaEngine.Physics.CollisionMeshData`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:362`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞烘焙使用的网格数据。与渲染网格解耦, 仅保留几何信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices = Array.Empty<Vector3>()` | 365 | summary>顶点位置数组。</summary> |
| `int[] Indices = Array.Empty<int>()` | 368 | summary>三角形索引数组 (每3个索引构成一个三角形)。</summary> |
| `static CollisionMeshData FromDCCMeshData(DCC.DCCMeshData dccMesh)` | 371 | summary>从 DCCMeshData 创建 CollisionMeshData。</summary> |
| `static CollisionMeshData Create(Vector3[] vertices, int[] indices)` | 387 | summary>从原始数组创建。</summary> |
| `Assets.AABB ComputeAABB()` | 397 | summary>计算 AABB。</summary> |
| `int TriangleCount` | 403 | summary>获取三角形数量。</summary> |

#### `YamaEngine.Physics.ConvexHullBuilder`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:414`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 3D QuickHull 凸包生成器。 / 算法步骤: 初始四面体 -> 迭代添加最远点 -> 面分裂 -> 邻接面删除 -> 合并共面。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int A, B, C;          // 顶点索引 (逆时针方向, 从外侧看)` | 421 |  |
| `Vector3 Normal;       // 外法线` | 422 |  |
| `float Distance;       // 原点到平面的有符号距离` | 423 |  |
| `List<int> VisiblePoints; // 面外侧可见的点` | 424 |  |
| `int From, To` | 429 |  |
| `ConvexHullBuilder(bool mergeCoplanar = true, float coplanarThreshold = 0.999f)` | 440 | summary> |
| `int[] Build(Vector3[] inputVertices, int maxVertices = 0)` | 452 | summary> |
| `void Build(Vector3[] inputVertices, out Vector3[] hullVertices, out int[] hullIndices, int maxVertices = 0)` | 491 | summary>构建凸包并返回简化顶点和索引。</summary> |

#### `YamaEngine.Physics.TriangleMeshCollisionBaker`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:1008`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 三角形网格碰撞体生成器。 / 从索引三角形列表创建 BVH 加速结构, 支持分解为子网格。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionShape Bake(CollisionMeshData meshData, int maxTrianglesPerSubMesh = 256)` | 1013 | summary> |

#### `YamaEngine.Physics.SimplifiedCollisionGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:1284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 简化碰撞体生成器。从高模网格生成简化的碰撞体, / 使用随机采样顶点 + ConvexHull, 自动选择最优碰撞形状。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionShape Generate(CollisionMeshData meshData, CollisionCookingOptions options)` | 1294 | summary> |
| `CollisionShape GenerateCompound(CollisionMeshData meshData, CollisionCookingOptions options)` | 1318 | summary> |
| `CollisionMeshData MeshData` | 1438 |  |
| `Vector3 Offset` | 1439 |  |

#### `YamaEngine.Physics.HeightFieldBaker`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:1495`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 高度场碰撞体生成器。从地形网格均匀采样高度值, 生成 HeightField 数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionShape Bake(CollisionMeshData meshData, CollisionCookingOptions options)` | 1503 | summary> |

#### `YamaEngine.Physics.CookingProgressEventArgs`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:1643`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>烘焙进度信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Progress` | 1646 | summary>当前阶段 (0-1)。</summary> |
| `string Stage` | 1649 | summary>阶段描述。</summary> |
| `bool IsComplete` | 1652 | summary>是否完成。</summary> |

#### `YamaEngine.Physics.CollisionCooker`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionBaker.cs:1658`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 完整碰撞烘焙管线。统一调用各个子系统, 支持同步/异步烘焙和进度回调。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler<CookingProgressEventArgs>? OnProgress` | 1666 | summary>烘焙进度事件。</summary> |
| `CollisionShape Cook(CollisionMeshData meshData, CollisionCookingOptions? options = null)` | 1674 | summary> |
| `Task<CollisionShape> CookAsync(` | 1733 | summary> |
| `CollisionShape CookFromDCCMesh(DCC.DCCMeshData dccMesh, CollisionCookingOptions? options = null)` | 1750 | summary> |
| `CollisionShape[] CookBatch(` | 1759 | summary> |

### 源文件 `YamaEngine/Physics/CollisionDetectionReal.cs`

该文件 2683 行；下列 33 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.PhysicsVector3`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：42
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理专用向量（扩展 System.Numerics.Vector3 不足的功能）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Z` | 33 |  |
| `PhysicsVector3(float x, float y, float z)` | 36 |  |
| `PhysicsVector3(float s)` | 40 |  |
| `PhysicsVector3(Vector3 v)` | 43 |  |
| `static readonly PhysicsVector3 Zero = new PhysicsVector3(0f)` | 46 | summary>零向量。</summary> |
| `static readonly PhysicsVector3 UnitX = new PhysicsVector3(1f, 0f, 0f)` | 49 | summary>单位X向量。</summary> |
| `static readonly PhysicsVector3 UnitY = new PhysicsVector3(0f, 1f, 0f)` | 52 | summary>单位Y向量。</summary> |
| `static readonly PhysicsVector3 UnitZ = new PhysicsVector3(0f, 0f, 1f)` | 55 | summary>单位Z向量。</summary> |
| `static implicit operator Vector3(PhysicsVector3 v)` | 58 |  |
| `static implicit operator PhysicsVector3(Vector3 v)` | 61 |  |
| `static PhysicsVector3 operator +(PhysicsVector3 a, PhysicsVector3 b)` | 64 |  |
| `static PhysicsVector3 operator -(PhysicsVector3 a, PhysicsVector3 b)` | 68 |  |
| `static PhysicsVector3 operator +(PhysicsVector3 a, Vector3 b)` | 73 |  |
| `static PhysicsVector3 operator +(Vector3 a, PhysicsVector3 b)` | 77 |  |
| `static PhysicsVector3 operator -(PhysicsVector3 a, Vector3 b)` | 81 |  |
| `static PhysicsVector3 operator -(Vector3 a, PhysicsVector3 b)` | 85 |  |
| `static PhysicsVector3 operator -(PhysicsVector3 v)` | 89 |  |
| `static PhysicsVector3 operator *(PhysicsVector3 v, float s)` | 93 |  |
| `static PhysicsVector3 operator *(float s, PhysicsVector3 v)` | 97 |  |
| `static PhysicsVector3 operator *(PhysicsVector3 a, PhysicsVector3 b)` | 101 |  |
| `static PhysicsVector3 operator /(PhysicsVector3 v, float s)` | 105 |  |
| `float Dot(PhysicsVector3 b)` | 112 |  |
| `PhysicsVector3 Cross(PhysicsVector3 b)` | 115 |  |
| `float LengthSquared()` | 122 |  |
| `float Length()` | 125 |  |
| `PhysicsVector3 Normalized()` | 128 |  |
| `PhysicsVector3 Reflect(PhysicsVector3 normal)` | 137 |  |
| `PhysicsVector3 Project(PhysicsVector3 b)` | 145 |  |
| `PhysicsVector3 Perpendicular()` | 154 |  |
| `static PhysicsVector3 Abs(PhysicsVector3 v)` | 165 |  |
| `PhysicsVector3 Abs()` | 169 |  |
| `static PhysicsVector3 Min(PhysicsVector3 a, PhysicsVector3 b)` | 172 |  |
| `static PhysicsVector3 Max(PhysicsVector3 a, PhysicsVector3 b)` | 176 |  |
| `static PhysicsVector3 Lerp(PhysicsVector3 a, PhysicsVector3 b, float t)` | 180 |  |
| `static PhysicsVector3 Slerp(PhysicsVector3 a, PhysicsVector3 b, float t)` | 187 | summary>球面线性插值。</summary> |
| `PhysicsVector3 RotateBy(PhysicsVector3 axis, float angleRadians)` | 203 | summary>绕任意轴旋转（Rodrigues公式）。</summary> |
| `static float Angle(PhysicsVector3 from, PhysicsVector3 to)` | 212 | summary>绕任意轴旋转角度。</summary> |
| `static PhysicsVector3 Axis(PhysicsVector3 from, PhysicsVector3 to)` | 222 | summary>两向量之间的旋转轴。</summary> |
| `static readonly PhysicsVector3 One = new PhysicsVector3(1, 1, 1)` | 230 |  |
| `static readonly PhysicsVector3 MaxValue = new PhysicsVector3(float.MaxValue, float.MaxValue, float.MaxValue)` | 231 |  |
| `static readonly PhysicsVector3 MinValue = new PhysicsVector3(float.MinValue, float.MinValue, float.MinValue)` | 232 |  |
| `override string ToString()` | 234 |  |

#### `YamaEngine.Physics.PhysicsVector2`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理专用二维向量（与 <see cref="PhysicsVector3"/> 同风格，用于切线冲量等二维量）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y` | 240 |  |
| `PhysicsVector2(float x, float y)` | 243 |  |
| `PhysicsVector2(Vector2 v)` | 246 |  |
| `static implicit operator Vector2(PhysicsVector2 v)` | 249 |  |
| `static implicit operator PhysicsVector2(Vector2 v)` | 252 |  |
| `static PhysicsVector2 operator +(PhysicsVector2 a, PhysicsVector2 b)` | 255 |  |
| `static PhysicsVector2 operator -(PhysicsVector2 a, PhysicsVector2 b)` | 259 |  |
| `static PhysicsVector2 operator -(PhysicsVector2 v)` | 263 |  |
| `static PhysicsVector2 operator *(PhysicsVector2 v, float s)` | 267 |  |
| `static PhysicsVector2 operator *(float s, PhysicsVector2 v)` | 271 |  |
| `static PhysicsVector2 operator *(PhysicsVector2 a, PhysicsVector2 b)` | 275 |  |
| `static PhysicsVector2 operator /(PhysicsVector2 v, float s)` | 279 |  |
| `float Dot(PhysicsVector2 b)` | 286 |  |
| `float LengthSquared()` | 289 |  |
| `float Length()` | 292 |  |
| `static readonly PhysicsVector2 Zero = new PhysicsVector2(0, 0)` | 294 |  |
| `static readonly PhysicsVector2 One = new PhysicsVector2(1, 1)` | 295 |  |
| `static readonly PhysicsVector2 UnitX = new PhysicsVector2(1, 0)` | 296 |  |
| `static readonly PhysicsVector2 UnitY = new PhysicsVector2(0, 1)` | 297 |  |
| `override string ToString()` | 299 |  |

#### `YamaEngine.Physics.PhysicsVector4`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理四维齐次向量（用于矩阵/四元数变换）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Z, W` | 305 |  |
| `PhysicsVector4(float x, float y, float z, float w)` | 308 |  |
| `PhysicsVector4(PhysicsVector3 v, float w)` | 311 |  |
| `static implicit operator Vector4(PhysicsVector4 v)` | 314 |  |
| `static implicit operator PhysicsVector4(Vector4 v)` | 317 |  |
| `PhysicsVector3 ToPhysicsVector3()` | 320 |  |
| `static PhysicsVector4 operator *(PhysicsQuaternion q, PhysicsVector4 v)` | 323 |  |

#### `YamaEngine.Physics.PhysicsQuaternion`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理四元数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Z, W` | 333 |  |
| `PhysicsQuaternion(float x, float y, float z, float w)` | 336 |  |
| `PhysicsQuaternion(Quaternion q)` | 339 |  |
| `static implicit operator Quaternion(PhysicsQuaternion q)` | 342 |  |
| `static implicit operator PhysicsQuaternion(Quaternion q)` | 345 |  |
| `static PhysicsQuaternion operator *(PhysicsQuaternion a, PhysicsQuaternion b)` | 348 |  |
| `PhysicsQuaternion Conjugate()` | 358 |  |
| `float LengthSquared()` | 361 |  |
| `float Length()` | 364 |  |
| `PhysicsQuaternion Normalized()` | 367 |  |
| `PhysicsQuaternion Inverse()` | 376 |  |
| `PhysicsVector3 Rotate(PhysicsVector3 v)` | 386 |  |
| `static PhysicsQuaternion FromAxisAngle(PhysicsVector3 axis, float angleRadians)` | 396 | summary>从轴-角构造四元数。</summary> |
| `PhysicsMatrix3x3 ToMatrix3x3()` | 406 | summary>转换为3x3旋转矩阵。</summary> |
| `static PhysicsQuaternion Lerp(PhysicsQuaternion a, PhysicsQuaternion b, float t)` | 418 | summary>线性插值（需要归一化）。</summary> |
| `static PhysicsQuaternion Slerp(PhysicsQuaternion a, PhysicsQuaternion b, float t)` | 429 | summary>球面线性插值。</summary> |
| `static readonly PhysicsQuaternion Identity = new PhysicsQuaternion(0, 0, 0, 1)` | 447 |  |
| `void ToAxisAngle(out PhysicsVector3 axis, out float angle)` | 466 | summary>转换为轴-角表示。</summary> |
| `PhysicsVector3 ToAxisAngle()` | 480 | summary>转换为轴-角向量（返回 axis * angle，便于约束误差计算）。</summary> |

#### `YamaEngine.Physics.PhysicsMatrix3x3`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:488`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理3x3矩阵（列主序存储）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float M00, M01, M02; // Column 0` | 490 |  |
| `float M10, M11, M12; // Column 1` | 491 |  |
| `float M20, M21, M22; // Column 2` | 492 |  |
| `PhysicsMatrix3x3(` | 495 |  |
| `PhysicsVector3 Multiply(PhysicsVector3 v)` | 507 |  |
| `static PhysicsVector3 operator *(PhysicsMatrix3x3 m, Vector3 v)` | 517 |  |
| `PhysicsMatrix3x3 Multiply(PhysicsMatrix3x3 b)` | 522 |  |
| `PhysicsMatrix3x3 Transpose()` | 538 |  |
| `float Determinant()` | 548 |  |
| `PhysicsMatrix3x3 Inverse()` | 556 | summary>逆矩阵（3x3伴随矩阵法）。</summary> |
| `static PhysicsMatrix3x3 SetBasis(PhysicsVector3 col0, PhysicsVector3 col1, PhysicsVector3 col2)` | 575 |  |
| `void ExtractBasis(out PhysicsVector3 col0, out PhysicsVector3 col1, out PhysicsVector3 col2)` | 580 |  |
| `static readonly PhysicsMatrix3x3 Identity = new PhysicsMatrix3x3(` | 587 |  |

#### `YamaEngine.Physics.PhysicsMatrix4x4`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:592`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理4x4变换矩阵（列主序）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float M00, M01, M02, M03` | 594 |  |
| `float M10, M11, M12, M13` | 595 |  |
| `float M20, M21, M22, M23` | 596 |  |
| `float M30, M31, M32, M33` | 597 |  |
| `PhysicsMatrix4x4(` | 600 |  |
| `PhysicsVector3 MultiplyPoint(PhysicsVector3 v)` | 614 |  |
| `PhysicsVector3 MultiplyDirection(PhysicsVector3 v)` | 624 |  |
| `PhysicsMatrix4x4 Multiply(PhysicsMatrix4x4 b)` | 633 | summary>矩阵 × 矩阵。</summary> |
| `PhysicsMatrix3x3 ToMatrix3x3()` | 656 |  |
| `static PhysicsMatrix4x4 FromTRS(PhysicsVector3 translation, PhysicsQuaternion rotation, PhysicsVector3 scale)` | 660 | summary>从位置/旋转/缩放构造。</summary> |
| `void ExtractTRS(out PhysicsVector3 translation, out PhysicsQuaternion rotation, out PhysicsVector3 scale)` | 676 | summary>提取TRS分量。</summary> |
| `PhysicsMatrix4x4 Inverse()` | 691 | summary>4x4矩阵的逆（分块法）。</summary> |
| `static readonly PhysicsMatrix4x4 Identity = new PhysicsMatrix4x4(` | 747 |  |

#### `YamaEngine.Physics.PhysicsTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体变换（位置 + 旋转 + 缩放）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Position` | 754 |  |
| `PhysicsQuaternion Rotation` | 755 |  |
| `PhysicsVector3 Scale` | 756 |  |
| `PhysicsTransform(PhysicsVector3 position, PhysicsQuaternion rotation, PhysicsVector3 scale)` | 758 |  |
| `PhysicsTransform(PhysicsVector3 position, PhysicsQuaternion rotation)` | 763 |  |
| `PhysicsMatrix4x4 ToMatrix()` | 766 |  |
| `PhysicsTransform Inverse()` | 768 |  |
| `PhysicsVector3 TransformPoint(PhysicsVector3 p)` | 780 | summary>变换一个点（w=1）。</summary> |
| `PhysicsVector3 TransformDirection(PhysicsVector3 d)` | 783 | summary>变换一个方向（w=0，忽略平移）。</summary> |
| `PhysicsVector3 TransformVector(PhysicsVector3 v)` | 787 | summary>变换一个向量（方向+缩放，无平移）。</summary> |
| `static readonly PhysicsTransform Identity = new PhysicsTransform(` | 790 |  |
| `delegate PhysicsVector3 GJKSupportFunction(PhysicsVector3 direction)` | 799 | summary>GJK支持函数委托。给定方向d，返回物体上沿d最远的点。</summary> |

#### `YamaEngine.Physics.GJKSimplex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:802`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>GJK单纯形（1~4个顶点）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 805 |  |
| `PhysicsVector3 A, B, C, D` | 806 |  |
| `void Clear()` | 809 |  |
| `void AddVertex(PhysicsVector3 v)` | 812 |  |
| `PhysicsVector3 GetVertex(int idx)` | 827 |  |
| `void RemoveVertex(int idx)` | 833 |  |
| `bool ClosestToOrigin(out PhysicsVector3 closest, out PhysicsVector3 direction)` | 841 | summary>计算单纯形上离原点最近的点，以及搜索方向。返回 true 表示单纯形包含原点。</summary> |
| `bool IsDegenerate(float epsilon = 1e-6f)` | 1012 | summary>退化检测：检查单纯形是否退化（顶点重合或共线/共面冗余）。</summary> |

#### `YamaEngine.Physics.GJKResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1023`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>GJK碰撞检测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Intersecting` | 1025 |  |
| `bool Separated` | 1026 |  |
| `PhysicsVector3 SeparationDirection` | 1027 |  |
| `float SeparationDistance` | 1028 |  |
| `GJKSimplex Simplex` | 1029 |  |

#### `YamaEngine.Physics.GJK`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1033`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>GJK算法实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GJKResult Intersect(GJKSupportFunction supportA, GJKSupportFunction supportB)` | 1048 | summary>GJK碰撞检测。</summary> |
| `static float Distance(GJKSupportFunction supportA, GJKSupportFunction supportB, out PhysicsVector3 closestA, out PhysicsVector3 closestB)` | 1114 | summary>GJK距离计算（基于GJK子步骤 + EPA辅助或直接迭代）。</summary> |
| `static bool Raycast(` | 1152 | summary>GJK射线检测：沿射线步进，用点-到-凸体GJK求Q到B最近点，距离归零即命中。</summary> |

#### `YamaEngine.Physics.EPAEdge`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>EPA边。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VertexA` | 1209 |  |
| `int VertexB` | 1210 |  |
| `PhysicsVector3 Normal` | 1211 |  |
| `float Length` | 1212 |  |

#### `YamaEngine.Physics.EPATriangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1216`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>EPA三角形。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VertexA, VertexB, VertexC` | 1218 |  |
| `PhysicsVector3 Normal` | 1219 |  |
| `float Distance` | 1220 |  |
| `bool IsFeasible` | 1221 |  |
| `int AdjacentEdgeAB` | 1222 |  |
| `int AdjacentEdgeBC` | 1223 |  |
| `int AdjacentEdgeCA` | 1224 |  |

#### `YamaEngine.Physics.EPAMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>EPA网格。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<PhysicsVector3> Vertices = new List<PhysicsVector3>()` | 1230 |  |
| `List<EPATriangle> Triangles = new List<EPATriangle>()` | 1231 |  |
| `void Clear()` | 1233 |  |
| `void AddVertex(PhysicsVector3 v)` | 1235 |  |
| `int AddTriangle(int a, int b, int c)` | 1237 |  |
| `void RemoveInvalidTriangles()` | 1260 |  |
| `List<(int a, int b)> ExtractHorizon(PhysicsVector3 direction)` | 1266 | summary>提取轮廓（所有外露边）。</summary> |

#### `YamaEngine.Physics.EPAContactInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>EPA接触信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Normal` | 1310 |  |
| `float Distance` | 1311 |  |
| `PhysicsVector3 ContactPoint` | 1312 |  |

#### `YamaEngine.Physics.EPA`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1316`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>EPA（Expanding Polytope Algorithm）实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EPAContactInfo Expand(` | 1322 | summary>从GJK单纯形扩展EPA，计算穿透深度和接触信息。</summary> |

#### `YamaEngine.Physics.AABBShape`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1481`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>方向包围盒（AABB）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Min` | 1483 |  |
| `PhysicsVector3 Max` | 1484 |  |
| `PhysicsVector3 Center` | 1485 |  |
| `PhysicsVector3 Extents` | 1486 |  |
| `AABBShape(PhysicsVector3 min, PhysicsVector3 max)` | 1489 |  |
| `bool Contains(PhysicsVector3 p)` | 1492 |  |
| `PhysicsVector3 ClosestPoint(PhysicsVector3 p)` | 1496 |  |
| `float SurfaceArea()` | 1500 |  |
| `float Volume()` | 1507 |  |
| `void Expand(PhysicsVector3 v)` | 1514 |  |
| `static AABBShape Union(AABBShape a, AABBShape b)` | 1517 |  |

#### `YamaEngine.Physics.OBBShape`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1522`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>有向包围盒（OBB）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Center` | 1524 |  |
| `PhysicsVector3 HalfExtents` | 1525 |  |
| `PhysicsQuaternion Rotation` | 1526 |  |
| `OBBShape(PhysicsVector3 center, PhysicsVector3 halfExtents, PhysicsQuaternion rotation)` | 1528 |  |
| `void GetAxes(out PhysicsVector3 axisX, out PhysicsVector3 axisY, out PhysicsVector3 axisZ)` | 1534 | summary>获取3个局部轴。</summary> |
| `AABBShape ToAABB()` | 1541 | summary>OBB → AABB（近似）。</summary> |
| `PhysicsVector3[] GetVertices()` | 1552 | summary>获取所有8个顶点。</summary> |
| `PhysicsVector3 ClosestPoint(PhysicsVector3 p)` | 1567 | summary>最近点到OBB表面的距离。</summary> |

#### `YamaEngine.Physics.SphereShapeData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1576`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>球体形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Center` | 1578 |  |
| `float Radius` | 1579 |  |
| `SphereShapeData(PhysicsVector3 center, float radius)` | 1581 |  |

#### `YamaEngine.Physics.CapsuleShapeData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1588`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>胶囊体形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 PointA` | 1590 |  |
| `PhysicsVector3 PointB` | 1591 |  |
| `float Radius` | 1592 |  |
| `CapsuleShapeData(PhysicsVector3 pointA, PhysicsVector3 pointB, float radius)` | 1594 |  |

#### `YamaEngine.Physics.SAT`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1601`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>SAT（分离轴定理）碰撞检测。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IntersectOBBvsOBB(OBBShape a, OBBShape b,` | 1604 | summary>OBB vs OBB 碰撞检测（15轴测试）。</summary> |
| `static bool IntersectAABBvsAABB(AABBShape a, AABBShape b,` | 1663 | summary>AABB vs AABB。</summary> |
| `static bool IntersectOBBvsAABB(OBBShape obb, AABBShape aabb,` | 1685 | summary>OBB vs AABB。</summary> |
| `static bool IntersectSpherevsOBB(SphereShapeData sphere, OBBShape obb,` | 1694 | summary>Sphere vs OBB。</summary> |
| `static bool IntersectSpherevsSphere(SphereShapeData a, SphereShapeData b,` | 1729 | summary>Sphere vs Sphere。</summary> |
| `static bool IntersectSpherevsAABB(SphereShapeData sphere, AABBShape aabb,` | 1756 | summary>Sphere vs AABB。</summary> |
| `static bool IntersectCapsulevsCapsule(CapsuleShapeData a, CapsuleShapeData b,` | 1789 | summary>Capsule vs Capsule（线段最近点 + 半径）。</summary> |

#### `YamaEngine.Physics.RaycastHitData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1858`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>射线检测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Point` | 1860 |  |
| `PhysicsVector3 Normal` | 1861 |  |
| `float Distance` | 1862 |  |
| `float T` | 1863 |  |
| `object HitObject` | 1864 |  |

#### `YamaEngine.Physics.Raycast`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:1868`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>射线检测工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool RaycastSphere(PhysicsVector3 origin, PhysicsVector3 direction,` | 1871 | summary>射线 vs 球体（二次方程求解）。</summary> |
| `static bool RaycastAABB(PhysicsVector3 origin, PhysicsVector3 direction,` | 1889 | summary>射线 vs AABB（Slab方法）。</summary> |
| `static bool RaycastOBB(PhysicsVector3 origin, PhysicsVector3 direction,` | 1920 | summary>射线 vs OBB（变换到OBB局部空间 + Slab）。</summary> |
| `static bool RaycastTriangle(PhysicsVector3 origin, PhysicsVector3 direction,` | 1947 | summary>射线 vs 三角形（Moller-Trumbore算法）。</summary> |
| `static bool RaycastConvexMesh(PhysicsVector3 origin, PhysicsVector3 direction,` | 1971 | summary>射线 vs 凸多面体（遍历面法线SAT）。</summary> |
| `static bool RaycastCapsule(PhysicsVector3 origin, PhysicsVector3 direction,` | 2023 | summary>射线 vs 胶囊体（线段最近点 + 球体检测）。</summary> |
| `static bool RaycastHeightField(PhysicsVector3 origin, PhysicsVector3 direction,` | 2062 | summary>射线 vs 高度图（双线性插值列遍历）。</summary> |

#### `YamaEngine.Physics.RealShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>形状类型枚举。</summary>

#### `YamaEngine.Physics.Shape`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞形状基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract ShapeType Type` | 2143 |  |
| `virtual AABBShape ComputeAABB(PhysicsTransform transform)` | 2144 |  |
| `virtual PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2145 |  |
| `virtual float ComputeVolume()` | 2148 | summary>计算体积。</summary> |
| `virtual ISupportShape GetSupportShape(Vector3 position, Quaternion rotation)` | 2154 | summary> |
| `object GetVolume(params object[] __args)` | 2158 |  |
| `object ComputeInertia(params object[] __args)` | 2159 |  |
| `virtual Matrix4x4 ComputeInertia(float mass)` | 2162 | summary>计算转动惯量（默认：质点近似，球体/盒体由派生类覆盖）。</summary> |

#### `YamaEngine.Physics.RealSphereShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2173`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>球体形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 2175 |  |
| `RealSphereShape(float radius)` | 2177 |  |
| `override ShapeType Type` | 2179 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2181 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2189 |  |
| `override float ComputeVolume()` | 2196 |  |

#### `YamaEngine.Physics.RealBoxShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2200`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>长方体形状（中心在原点的AABB）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 HalfExtents` | 2202 |  |
| `RealBoxShape(PhysicsVector3 halfExtents)` | 2204 |  |
| `override ShapeType Type` | 2206 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2208 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2221 |  |
| `override float ComputeVolume()` | 2231 |  |

#### `YamaEngine.Physics.ConvexMeshShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2236`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>凸多面体形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3[] Vertices` | 2238 |  |
| `int[][] Faces` | 2239 |  |
| `PhysicsVector3[] Normals` | 2240 |  |
| `AABBShape LocalAABB` | 2241 |  |
| `ConvexMeshShape(PhysicsVector3[] vertices, int[][] faces)` | 2243 |  |
| `override ShapeType Type` | 2275 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2277 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2291 |  |
| `override float ComputeVolume()` | 2305 |  |

#### `YamaEngine.Physics.HeightFieldShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2320`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>高度图形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] Heights` | 2322 |  |
| `int Width` | 2323 |  |
| `int HeightCount` | 2324 |  |
| `PhysicsVector3 Scale` | 2325 |  |
| `PhysicsVector3 Offset` | 2326 |  |
| `HeightFieldShape(float[] heights, int width, int heightCount,` | 2328 |  |
| `override ShapeType Type` | 2336 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2338 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2352 |  |
| `override float ComputeVolume()` | 2364 |  |
| `float SampleHeight(float x, float z)` | 2375 | summary>采样高度（双线性插值）。</summary> |
| `PhysicsVector3 ComputeNormal(float x, float z)` | 2392 | summary>计算指定位置的法线（中心差分）。</summary> |

#### `YamaEngine.Physics.RealCapsuleShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2404`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>胶囊体形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 2406 |  |
| `float HalfHeight` | 2407 |  |
| `RealCapsuleShape(float radius, float halfHeight)` | 2409 |  |
| `override ShapeType Type` | 2415 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2417 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2426 |  |
| `override float ComputeVolume()` | 2443 |  |

#### `YamaEngine.Physics.RealPlaneShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2452`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>平面形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Normal` | 2454 |  |
| `float Distance` | 2455 |  |
| `RealPlaneShape(PhysicsVector3 normal, float distance)` | 2457 |  |
| `override ShapeType Type` | 2462 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2464 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2472 |  |
| `override float ComputeVolume()` | 2480 |  |

#### `YamaEngine.Physics.CompositeShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2484`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>复合形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(Shape Shape, PhysicsTransform LocalTransform)> Children = new List<(Shape, PhysicsTransform)>()` | 2486 |  |
| `override ShapeType Type` | 2488 |  |
| `void AddChild(Shape shape, PhysicsTransform localTransform)` | 2490 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 2493 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 2507 |  |
| `override float ComputeVolume()` | 2521 |  |

#### `YamaEngine.Physics.ShapeCollisionDispatcher`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2543`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞检测分发器 —— 根据形状对选择对应碰撞算法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate bool CollisionTest(Shape a, PhysicsTransform tA, Shape b, PhysicsTransform tB,` | 2545 |  |
| `ShapeCollisionDispatcher()` | 2551 |  |
| `void Register(RealShapeType a, RealShapeType b, CollisionTest test)` | 2557 | summary>注册碰撞测试。</summary> |
| `bool TestCollision(Shape a, PhysicsTransform tA, Shape b, PhysicsTransform tB,` | 2569 | summary>分发碰撞检测。</summary> |

#### `YamaEngine.Physics.Vector4Extensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/CollisionDetectionReal.cs:2671`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>扩展 System.Numerics.Vector4 用于矩阵运算的辅助方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysicsVector3 ToPhysicsVector3(this Vector4 v)` | 2674 |  |
| `static Vector4 ToVector4(this PhysicsVector3 v, float w = 1.0f)` | 2678 |  |

### 源文件 `YamaEngine/Physics/CollisionDispatcher.cs`

该文件 1883 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.CollisionShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞形状类型。</summary>

#### `YamaEngine.Physics.CollisionAlgorithmType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞检测算法类型。</summary>

#### `YamaEngine.Physics.CollisionQueryInput`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞查询输入。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PosA` | 77 |  |
| `Quaternion RotA` | 78 |  |
| `ICollisionShape ShapeA` | 79 |  |
| `Vector3 PosB` | 81 |  |
| `Quaternion RotB` | 82 |  |
| `ICollisionShape ShapeB` | 83 |  |
| `float AllowedPenetration` | 85 |  |
| `bool UseContinuous;  // CCD` | 86 |  |
| `Vector3 VelocityA` | 87 |  |
| `Vector3 VelocityB` | 88 |  |

#### `YamaEngine.Physics.CollisionQueryOutput`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞查询输出(接触点)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasCollision` | 94 |  |
| `Vector3 ClosestPointA;   // A上的最近点` | 95 |  |
| `Vector3 ClosestPointB;   // B上的最近点` | 96 |  |
| `Vector3 Normal;          // 从A指向B` | 97 |  |
| `float Distance;          // 负数=穿透` | 98 |  |
| `int ContactCount` | 99 |  |
| `Vector4[] Contacts;      // xyz=点, w=穿透` | 100 |  |
| `CollisionAlgorithmType Algorithm` | 101 |  |

#### `YamaEngine.Physics.ICollisionShape`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞形状接口。所有形状实现这个。</summary>

#### `YamaEngine.Physics.CollisionDispatcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞分派器。根据形状对类型选择碰撞算法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableCaching` | 132 |  |
| `int CacheHits` | 142 |  |
| `int CacheMisses` | 143 |  |
| `int TotalDispatches` | 144 |  |
| `CollisionDispatcher()` | 146 |  |
| `CollisionAlgorithmType GetAlgorithm(CollisionShapeType a, CollisionShapeType b)` | 250 | summary>获取两个形状类型对应的算法。</summary> |
| `delegate void CollisionDetector(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 260 | summary>碰撞检测函数委托。</summary> |
| `void RegisterDetector(CollisionShapeType a, CollisionShapeType b, CollisionDetector detector)` | 263 | summary>注册一个形状对的检测函数。</summary> |
| `void Dispatch(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 305 | summary> |
| `static void SphereSphere(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 396 | summary>球-球碰撞。</summary> |
| `static void SphereBox(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 436 | summary>球-盒碰撞。</summary> |
| `static void SphereCapsule(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 491 | summary>球-胶囊碰撞。</summary> |
| `static void SpherePlane(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 539 | summary>球-平面碰撞。</summary> |
| `static void BoxBox(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 576 | summary>盒-盒碰撞(SAT)。</summary> |
| `static void CapsuleCapsule(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 659 | summary>胶囊-胶囊碰撞。</summary> |
| `static void BoxCapsule(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 710 | summary>盒-胶囊碰撞(简化: 把胶囊当线段处理)。</summary> |
| `static void ConvexConvexGjk(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 788 | summary>凸包-凸包碰撞(GJK+EPA)。</summary> |
| `static void CompoundDispatch(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 921 | summary>Compound形状分派。</summary> |
| `static void MeshDispatch(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | 984 | summary>Mesh分派。</summary> |
| `static Vector3 ClosestPointOnSegment(Vector3 point, Vector3 a, Vector3 b)` | 995 |  |
| `static void ClosestPointsSegmentSegment(` | 1007 |  |
| `void ClearCache()` | 1055 | summary>清除缓存。</summary> |
| `void GetStats(out int dispatches, out int cacheHits, out int cacheMisses,` | 1063 | summary>获取统计。</summary> |

#### `YamaEngine.Physics.SphereShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1078`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>球形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 1080 |  |
| `Vector3 LocalCenter = Vector3.Zero` | 1081 |  |
| `override ShapeType Type` | 1084 |  |
| `float Volume` | 1086 |  |
| `SphereShape(float radius)` | 1088 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1090 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1097 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1104 |  |

#### `YamaEngine.Physics.BoxShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1124`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>盒形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 HalfExtents` | 1126 |  |
| `Vector3 LocalCenter = Vector3.Zero` | 1127 |  |
| `override ShapeType Type` | 1130 |  |
| `float Volume` | 1132 |  |
| `BoxShape(Vector3 halfExtents)` | 1134 |  |
| `BoxShape(float x, float y, float z)` | 1135 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1137 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1157 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1168 |  |

#### `YamaEngine.Physics.CapsuleShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1210`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>胶囊形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 1212 |  |
| `float HalfHeight` | 1213 |  |
| `Vector3 LocalCenter` | 1214 |  |
| `float Height` | 1217 | summary>胶囊总高度（= 2 * HalfHeight）。</summary> |
| `override ShapeType Type` | 1220 |  |
| `float Volume` | 1222 |  |
| `CapsuleShape(float radius, float height)` | 1226 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1232 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1244 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1256 |  |

#### `YamaEngine.Physics.PlaneShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1366`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>平面形状(无限大)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Normal = Vector3.UnitY` | 1368 |  |
| `Vector3 LocalCenter = Vector3.Zero` | 1369 |  |
| `override ShapeType Type` | 1372 |  |
| `float Volume` | 1374 |  |
| `PlaneShape(Vector3 normal)` | 1376 |  |
| `PlaneShape(float a, float b, float c)` | 1377 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1379 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1385 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1390 |  |

#### `YamaEngine.Physics.ConvexHullShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1403`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>凸包形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices` | 1405 |  |
| `Vector3 LocalCenter = Vector3.Zero` | 1406 |  |
| `override ShapeType Type` | 1409 |  |
| `float Volume` | 1411 |  |
| `ConvexHullShape(Vector3[] vertices)` | 1413 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1439 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1451 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1468 |  |

#### `YamaEngine.Physics.MeshShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1478`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>网格形状(凹形)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices` | 1480 |  |
| `int[] Indices` | 1481 |  |
| `Vector3 LocalCenter = Vector3.Zero` | 1482 |  |
| `Vector3 AABBHalfExtents` | 1483 |  |
| `override ShapeType Type` | 1486 |  |
| `float Volume` | 1488 |  |

#### `YamaEngine.Physics.MeshTriangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1491`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>三角形索引结构，供窄相位逐三角形检测。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MeshTriangle[] Triangles` | 1494 | summary>顶点索引三角形列表（由Indices三个一组解析出来）。</summary> |
| `MeshShape(Vector3[] vertices, int[] indices)` | 1496 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1526 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1547 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1560 |  |

#### `YamaEngine.Physics.CompoundShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1621`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>复合形状。</summary>

#### `YamaEngine.Physics.ChildShape`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1623`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ICollisionShape Shape` | 1625 |  |
| `Vector3 Offset` | 1626 |  |
| `Quaternion Rotation` | 1627 |  |
| `Vector3 LocalPos;      // 子形状局部位置（world变换用）` | 1628 |  |
| `Quaternion LocalRot;   // 子形状局部旋转` | 1629 |  |
| `int ShapeId;           // 子形状在ShapeDatabase中的ID` | 1630 |  |
| `List<ChildShape> Children = new()` | 1633 |  |
| `Vector3 LocalCenter = Vector3.Zero` | 1634 |  |
| `override ShapeType Type` | 1637 |  |
| `float Volume` | 1639 |  |
| `void AddChild(ICollisionShape shape, Vector3 offset, Quaternion? rotation = null)` | 1644 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1671 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1685 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1703 |  |

#### `YamaEngine.Physics.HeightfieldShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1724`
- 继承/泛型尾缀：`: Shape, ICollisionShape`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>高度场形状(地形)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[,]? Heights` | 1726 |  |
| `float CellSize` | 1727 |  |
| `Vector3 Origin` | 1728 |  |
| `float HeightScale = 1.0f` | 1729 |  |
| `Vector3 LocalCenter` | 1730 |  |
| `override ShapeType Type` | 1733 |  |
| `float Volume` | 1735 |  |
| `int GridSizeX` | 1738 | summary>X方向网格数（Heights.GetLength(0)）。</summary> |
| `int GridSizeZ` | 1740 | summary>Z方向网格数（Heights.GetLength(1)）。</summary> |
| `float GetHeight(int x, int z)` | 1743 | summary>取第(x,z)格的高度值（已乘HeightScale，越界返回0）。</summary> |
| `HeightfieldShape(float[,] heights, float cellSize, Vector3 origin)` | 1750 |  |
| `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | 1765 |  |
| `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | 1781 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 1796 |  |

#### `YamaEngine.Physics.ShapeSupport`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Physics/CollisionDispatcher.cs:1866`
- 继承/泛型尾缀：`: ISupportShape`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>把 ICollisionShape 包装成 ISupportShape（GJK/EPA 用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShapeSupport(ICollisionShape shape, Vector3 position, Quaternion rotation)` | 1872 |  |
| `Vector3 GetSupport(Vector3 dir)` | 1879 |  |
| `Vector3 GetCenter()` | 1881 |  |

### 源文件 `YamaEngine/Physics/CollisionSolverReal.cs`

该文件 1401 行；下列 16 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.ContactPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>单个接触点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Position` | 32 | summary>接触点在世界空间的位置。</summary> |
| `PhysicsVector3 Normal` | 35 | summary>接触法线（从B指向A）。</summary> |
| `float PenetrationDepth` | 38 | summary>穿透深度。</summary> |
| `int ContactID` | 41 | summary>接触点ID（用于持久化流形匹配）。</summary> |
| `int ShapeIndexA` | 44 | summary>形状A索引。</summary> |
| `int ShapeIndexB` | 47 | summary>形状B索引。</summary> |
| `float NormalImpulse` | 50 | summary>累积法线冲量（用于warmstarting）。</summary> |
| `PhysicsVector2 TangentImpulse` | 53 | summary>累积切线冲量[0/1]（用于warmstarting）。</summary> |
| `int BodyAIndex` | 57 | summary>物体A的刚体索引。</summary> |
| `int BodyBIndex` | 59 | summary>物体B的刚体索引。</summary> |
| `Vector3 Point` | 61 | summary>接触点在世界空间的位置（System.Numerics.Vector3）。</summary> |
| `float Penetration` | 63 | summary>穿透深度（与 PenetrationDepth 相互独立，供 V2 求解器使用）。</summary> |
| `float Restitution` | 65 | summary>恢复系数。</summary> |
| `float Friction` | 67 | summary>摩擦系数。</summary> |
| `Vector3 Tangent1` | 69 | summary>第一个切向量。</summary> |
| `Vector3 Tangent2` | 71 | summary>第二个切向量。</summary> |
| `float TangentImpulse1` | 73 | summary>累积第一切线冲量。</summary> |
| `float TangentImpulse2` | 75 | summary>累积第二切线冲量。</summary> |
| `bool Valid` | 79 | summary>本接触是否有效。</summary> |
| `int IslandId = -1` | 81 | summary>所属岛屿ID（-1 表示未分配）。</summary> |
| `int BodyIndexA` | 85 | summary>物体A的引用索引。</summary> |
| `int BodyIndexB` | 87 | summary>物体B的引用索引。</summary> |
| `int EntityIdA` | 89 | summary>物体A的实体ID。</summary> |
| `int EntityIdB` | 91 | summary>物体B的实体ID。</summary> |
| `ContactPoint()` | 94 | summary>显式构造（字段初始值设定项要求）。</summary> |

#### `YamaEngine.Physics.ContactManifold`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>接触流形（两个形状之间的所有接触点集合）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ContactPoint> Points = new List<ContactPoint>()` | 125 | summary>接触点列表。</summary> |
| `PhysicsVector3 Normal` | 128 | summary>接触法线（从B指向A）。</summary> |
| `int BodyIndexA` | 131 | summary>物体A的引用索引。</summary> |
| `int BodyIndexB` | 134 | summary>物体B的引用索引。</summary> |
| `float Timestamp` | 137 | summary>创建时间戳。</summary> |
| `void Normalize()` | 140 | summary>归一化接触点（限制数量、合并相近点）。</summary> |
| `void PruneOldContacts(float maxAge)` | 151 | summary>缩减流形（移除过旧的接触点）。</summary> |
| `void PersistFrom(ContactManifold oldManifold, float positionTolerance = 0.01f)` | 157 | summary>持久化：从旧流形匹配新接触点，保留冲量。</summary> |
| `bool IsEmpty` | 189 | summary>是否为空。</summary> |

#### `YamaEngine.Physics.SolverSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序贯冲量求解器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VelocityIterations` | 200 | summary>速度迭代次数（默认8）。</summary> |
| `int PositionIterations` | 203 | summary>位置迭代次数（默认4）。</summary> |
| `float BaumgarteFactor` | 206 | summary>Baumgarte系数（位置修正强度，默认0.2）。</summary> |
| `float Softness` | 209 | summary>Softness系数（0=硬约束，>0=软约束，默认0）。</summary> |
| `float Slop` | 212 | summary>穿透容忍度/Slop（避免微小穿透震荡，默认0.005）。</summary> |
| `float RestitutionVelocityThreshold` | 215 | summary>速度阈值（低于此值的速度不计恢复系数，默认1.0）。</summary> |
| `float WarmstartFactor` | 218 | summary>Warmstarting缩放系数（默认0.8）。</summary> |
| `static readonly SolverSettings Default = new SolverSettings` | 220 |  |

#### `YamaEngine.Physics.IRigidBodyProxy`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:233`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体引用（由外部物理世界提供）。</summary>

#### `YamaEngine.Physics.SequentialImpulseSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:259`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序贯冲量求解器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SequentialImpulseSolver(SolverSettings settings)` | 263 |  |
| `void SolveVelocityConstraints(` | 269 | summary>求解速度约束（所有接触流形）。</summary> |
| `float SolveNormalImpulse(` | 359 | summary>法线冲量求解（含恢复系数和warmstarting）。</summary> |
| `PhysicsVector3 SolveFrictionImpulse(` | 407 | summary>切线摩擦冲量求解（库仑摩擦模型，两个切线方向）。</summary> |
| `PhysicsVector3 SolveRollingFriction(` | 446 | summary>滚动摩擦冲量。</summary> |
| `void SolveDamping(IRigidBodyProxy body, float dt)` | 466 | summary>阻尼力应用（线性+角速度阻尼）。</summary> |

#### `YamaEngine.Physics.PositionConstraintSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:483`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>位置约束求解器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PositionConstraintSolver(SolverSettings settings)` | 487 |  |
| `void SolvePositionConstraints(` | 493 | summary>求解位置约束（Baumgarte稳定化 + 位置投影）。</summary> |
| `static float BaumgarteStabilization(` | 543 | summary>Baumgarte稳定化：基于穿透深度的位置修正。</summary> |
| `static void ProjectPosition(` | 551 | summary>直接位置投影（PBD风格）。</summary> |

#### `YamaEngine.Physics.SolverConstraint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:583`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 序贯冲量求解器使用的约束基类。与 Jolt 后端的 <c>Constraint</c> 解耦： / 本基类面向手写求解器，提供速度/位置求解的虚方法钩子与刚体索引。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIndexA = -1` | 586 | summary>物体A在 bodies 数组中的索引（-1 表示世界/静态）。</summary> |
| `int BodyIndexB = -1` | 588 | summary>物体B在 bodies 数组中的索引（-1 表示世界/静态）。</summary> |
| `virtual void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | 591 | summary>在速度求解阶段前初始化缓存（质量矩阵、r 向量等）。默认空实现，子类按需重写。</summary> |
| `abstract void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 594 | summary>单次速度迭代求解。</summary> |
| `abstract void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 597 | summary>单次位置迭代求解（Baumgarte / 位置投影）。</summary> |
| `virtual int GetNumSolverIterations()` | 600 | summary>该约束建议的求解迭代次数（可被求解器覆盖）。</summary> |

#### `YamaEngine.Physics.PointConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:606`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>点约束（球铰 / 球-套节 / 3DOF约束）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAnchorA` | 608 |  |
| `PhysicsVector3 LocalAnchorB` | 609 |  |
| `float BiasFactor = 0.2f` | 610 |  |
| `float Softness = 0.0f` | 611 |  |
| `PointConstraint(int bodyA, int bodyB,` | 615 |  |
| `override void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | 622 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 630 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 654 |  |

#### `YamaEngine.Physics.SolverHingeConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:680`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>铰链约束（1旋转轴，5DOF约束）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAnchorA` | 682 |  |
| `PhysicsVector3 LocalAnchorB` | 683 |  |
| `PhysicsVector3 LocalAxisA` | 684 |  |
| `PhysicsVector3 LocalAxisB` | 685 |  |
| `float MinAngle` | 686 |  |
| `float MaxAngle` | 687 |  |
| `bool HasAngleLimits` | 688 |  |
| `float MotorSpeed` | 689 |  |
| `float MaxMotorTorque` | 690 |  |
| `bool MotorEnabled` | 691 |  |
| `SolverHingeConstraint(int bodyA, int bodyB,` | 695 |  |
| `override void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | 707 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 715 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 781 |  |
| `override int GetNumSolverIterations()` | 805 |  |

#### `YamaEngine.Physics.SolverSliderConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:809`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>滑块约束（1平移轴，5DOF约束）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAnchorA` | 811 |  |
| `PhysicsVector3 LocalAnchorB` | 812 |  |
| `PhysicsVector3 LocalAxis` | 813 |  |
| `float MinDistance` | 814 |  |
| `float MaxDistance` | 815 |  |
| `bool HasLimits` | 816 |  |
| `float MotorSpeed` | 817 |  |
| `float MaxMotorForce` | 818 |  |
| `bool MotorEnabled` | 819 |  |
| `SolverSliderConstraint(int bodyA, int bodyB,` | 823 |  |
| `override void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | 833 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 838 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 895 |  |

#### `YamaEngine.Physics.ConeTwistConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:923`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>锥扭转约束（3DOF旋转约束，摆动锥角+扭转限制）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAnchorA` | 925 |  |
| `PhysicsVector3 LocalAnchorB` | 926 |  |
| `PhysicsVector3 LocalAxisA` | 927 |  |
| `PhysicsVector3 LocalAxisB` | 928 |  |
| `float SwingSpan` | 929 |  |
| `float TwistSpan` | 930 |  |
| `float Softness = 0.8f` | 931 |  |
| `float BiasFactor = 0.3f` | 932 |  |
| `float RelaxationFactor = 1.0f` | 933 |  |
| `ConeTwistConstraint(int bodyA, int bodyB,` | 935 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 947 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 1002 |  |

#### `YamaEngine.Physics.SolverDistanceConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:1028`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>距离约束。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAnchorA` | 1030 |  |
| `PhysicsVector3 LocalAnchorB` | 1031 |  |
| `float TargetDistance` | 1032 |  |
| `float MinDistance = 0` | 1033 |  |
| `float MaxDistance = float.MaxValue` | 1034 |  |
| `float Stiffness = 1.0f` | 1035 |  |
| `float Damping = 0.0f` | 1036 |  |
| `SolverDistanceConstraint(int bodyA, int bodyB,` | 1038 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 1047 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 1080 |  |

#### `YamaEngine.Physics.Dof6SpringConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:1112`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>6自由度弹簧约束（3线性弹簧 + 3角弹簧）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAnchorA` | 1114 |  |
| `PhysicsVector3 LocalAnchorB` | 1115 |  |
| `PhysicsQuaternion LocalRotationA` | 1116 |  |
| `PhysicsQuaternion LocalRotationB` | 1117 |  |
| `float LinearStiffnessX = 1, LinearStiffnessY = 1, LinearStiffnessZ = 1` | 1119 |  |
| `float AngularStiffnessX = 1, AngularStiffnessY = 1, AngularStiffnessZ = 1` | 1120 |  |
| `float LinearDamping = 0` | 1121 |  |
| `float AngularDamping = 0` | 1122 |  |
| `float LinearLowerLimitX = float.MinValue, LinearLowerLimitY = float.MinValue, LinearLowerLimitZ = float.MinValue` | 1124 |  |
| `float LinearUpperLimitX = float.MaxValue, LinearUpperLimitY = float.MaxValue, LinearUpperLimitZ = float.MaxValue` | 1125 |  |
| `float AngularLowerLimitX = -MathF.PI, AngularLowerLimitY = -MathF.PI, AngularLowerLimitZ = -MathF.PI` | 1126 |  |
| `float AngularUpperLimitX = MathF.PI, AngularUpperLimitY = MathF.PI, AngularUpperLimitZ = MathF.PI` | 1127 |  |
| `Dof6SpringConstraint(int bodyA, int bodyB,` | 1129 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 1147 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 1211 |  |
| `override int GetNumSolverIterations()` | 1234 |  |

#### `YamaEngine.Physics.GearConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:1238`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>齿轮约束（两个旋转体耦合）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAxisA` | 1240 |  |
| `PhysicsVector3 LocalAxisB` | 1241 |  |
| `float Ratio` | 1242 |  |
| `float MaxTorque = float.MaxValue` | 1243 |  |
| `GearConstraint(int bodyA, int bodyB,` | 1245 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 1254 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 1275 |  |

#### `YamaEngine.Physics.PulleyConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:1282`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>滑轮约束。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 WorldAnchorA` | 1284 |  |
| `PhysicsVector3 WorldAnchorB` | 1285 |  |
| `PhysicsVector3 LocalAnchorA` | 1286 |  |
| `PhysicsVector3 LocalAnchorB` | 1287 |  |
| `float Ratio = 1.0f` | 1288 |  |
| `float MaxForce = float.MaxValue` | 1289 |  |
| `PulleyConstraint(int bodyA, int bodyB,` | 1291 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 1302 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 1339 |  |

#### `YamaEngine.Physics.ContactConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/CollisionSolverReal.cs:1372`
- 继承/泛型尾缀：`: SolverConstraint`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>接触约束（法线 + 摩擦 + 滚动）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ContactConstraint(ContactManifold manifold, SolverSettings settings)` | 1378 |  |
| `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 1385 |  |
| `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 1391 |  |
| `override int GetNumSolverIterations()` | 1397 |  |

### 源文件 `YamaEngine/Physics/ConstraintSolver.cs`

该文件 644 行；下列 2 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.ConstraintSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ConstraintSolver.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 约束求解器主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 44 |  |
| `int BodyB` | 45 |  |
| `ConstraintType Type` | 46 |  |
| `Vector3 AnchorAWorld` | 49 |  |
| `Vector3 AnchorBWorld` | 50 |  |
| `Vector3 RA` | 53 |  |
| `Vector3 RB` | 54 |  |
| `Vector3 Axis1;        // 约束轴1` | 58 |  |
| `Vector3 Axis2;        // 约束轴2` | 59 |  |
| `Vector3 Axis3;        // 约束轴3` | 60 |  |
| `Vector3 Axis4;        // 角度约束轴(铰链用)` | 61 |  |
| `Vector3 Axis5` | 62 |  |
| `float InvMass1;       // 各轴有效质量的倒数` | 64 |  |
| `float InvMass2` | 65 |  |
| `float InvMass3` | 66 |  |
| `float InvMass4` | 67 |  |
| `float InvMass5` | 68 |  |
| `float Bias1;          // 位置修正bias` | 70 |  |
| `float Bias2` | 71 |  |
| `float Bias3` | 72 |  |
| `float Bias4` | 73 |  |
| `float Bias5` | 74 |  |
| `float Lambda1;        // 累积冲量` | 76 |  |
| `float Lambda2` | 77 |  |
| `float Lambda3` | 78 |  |
| `float Lambda4` | 79 |  |
| `float Lambda5` | 80 |  |
| `float MinLimit;       // 不等式约束下限` | 82 |  |
| `float MaxLimit;       // 上限` | 83 |  |
| `float Softness;       // 软约束系数` | 85 |  |
| `float Damping;        // 阻尼` | 86 |  |
| `ConstraintSolver() : this(DefaultIterations)` | 89 |  |
| `ConstraintSolver(int iterations)` | 91 |  |
| `void SolveIsland(List<BodySlot> bodies, List<ConstraintData> constraints,` | 100 |  |
| `void Solve(System.Span<Vector3> positions, System.Span<Quaternion> rotations, float dt)` | 132 | summary>按简化位置/朝向跨度求解约束（未注册约束时为空操作）。</summary> |
| `int GetLastSolverCount()` | 608 |  |
| `IEnumerable<(int bodyA, int bodyB, float totalLambda)> GetLambdas()` | 611 | summary>获取某次求解的所有累积冲量(调试可视化)。</summary> |

#### `YamaEngine.Physics.ConstraintDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ConstraintSolver.cs:630`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 约束的描述结构，用于创建约束。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BodyHandle BodyA` | 632 |  |
| `BodyHandle BodyB` | 633 |  |
| `ConstraintType Type` | 634 |  |
| `Vector3 AnchorA;     // A局部系锚点` | 635 |  |
| `Vector3 AnchorB;     // B局部系锚点` | 636 |  |
| `Vector3 Axis;        // 约束轴(局部系)` | 637 |  |
| `float MinLimit` | 638 |  |
| `float MaxLimit` | 639 |  |
| `float Softness` | 640 |  |
| `float Damping` | 641 |  |
| `bool EnableCollisionBetweenBodies;  // 关联的两个体是否互碰` | 642 |  |

### 源文件 `YamaEngine/Physics/ConstraintSystem.cs`

该文件 1468 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.JointType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>关节类型。</summary>

#### `YamaEngine.Physics.PhysicsJoint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理关节基类。连接两个刚体并限制它们的相对运动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `JointType Type` | 65 | summary>关节类型。</summary> |
| `RigidBody BodyA` | 68 | summary>刚体A引用（可为null，表示世界固定点）。</summary> |
| `RigidBody BodyB` | 71 | summary>刚体B引用（可为null，表示世界固定点）。</summary> |
| `PhysicsVector3 LocalAnchorA` | 74 | summary>Body A本地空间锚点。</summary> |
| `PhysicsVector3 LocalAnchorB` | 77 | summary>Body B本地空间锚点。</summary> |
| `float BreakForce` | 80 | summary>断裂力阈值。超过此力时关节断开（0 = 不断裂）。</summary> |
| `float BreakTorque` | 83 | summary>断裂力矩阈值。超过此力矩时关节断开（0 = 不断裂）。</summary> |
| `bool Enabled` | 86 | summary>关节是否启用。</summary> |
| `bool CollisionEnabled` | 89 | summary>连接的刚体之间是否参与碰撞检测。</summary> |
| `float _accumulatedForce` | 92 | summary>上一帧累计约束力（用于断裂检测）。</summary> |
| `float _accumulatedTorque` | 93 |  |
| `bool IsBroken` | 96 | summary>关节是否已断裂。</summary> |
| `event Action<PhysicsJoint> OnBreak` | 99 | summary>断裂时触发的事件。</summary> |
| `PhysicsJoint(JointType type, RigidBody bodyA, RigidBody bodyB,` | 101 |  |
| `bool CheckBreak()` | 114 | summary>检查是否应断裂。</summary> |
| `virtual void ResetAccumulators()` | 132 | summary>重置累积约束力。</summary> |
| `PhysicsVector3 GetWorldAnchorA()` | 142 |  |
| `PhysicsVector3 GetWorldAnchorB()` | 153 |  |
| `PhysicsVector3 GetRelativePosition()` | 164 |  |

#### `YamaEngine.Physics.DistanceJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:178`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 距离关节：保持两个锚点之间的距离在 [MinDistance, MaxDistance] 范围内。 / 求解：F = -stiffness * (distance - targetDistance) - damping * relativeVelocity

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDistance` | 181 | summary>最小距离。</summary> |
| `float MaxDistance` | 184 | summary>最大距离。</summary> |
| `float Stiffness` | 187 | summary>弹簧刚度系数。</summary> |
| `float Damping` | 190 | summary>弹簧阻尼系数。</summary> |
| `DistanceJoint(RigidBody bodyA, RigidBody bodyB,` | 198 |  |
| `void Solve(float dt)` | 209 | summary>求解距离约束。</summary> |
| `override void ResetAccumulators()` | 280 |  |

#### `YamaEngine.Physics.HingeJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:296`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 铰链关节：允许两个刚体围绕一个公共轴旋转。 / 投影速度到铰链轴，约束其他轴自由度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAxisA` | 299 | summary>Body A本地空间旋转轴（归一化）。</summary> |
| `PhysicsVector3 LocalAxisB` | 302 | summary>Body B本地空间旋转轴（归一化）。</summary> |
| `float MinAngle` | 305 | summary>最小旋转角度（弧度）。</summary> |
| `float MaxAngle` | 308 | summary>最大旋转角度（弧度）。</summary> |
| `float MotorSpeed` | 311 | summary>马达目标角速度（弧度/秒）。0 = 马达关闭。</summary> |
| `float MotorMaxTorque` | 314 | summary>马达最大力矩。</summary> |
| `float LimitSoftness` | 317 | summary>角度限制的软度系数（0=硬限制, 1=软限制）。</summary> |
| `float LimitBiasFactor` | 320 | summary>角度限制的偏置因子（Baumgarte）。</summary> |
| `float LimitRelaxation` | 323 | summary>角度限制的松弛系数。</summary> |
| `HingeJoint(RigidBody bodyA, RigidBody bodyB,` | 328 |  |
| `void Solve(float dt)` | 340 | summary>求解铰链约束。</summary> |
| `override void ResetAccumulators()` | 527 |  |

#### `YamaEngine.Physics.SliderJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:542`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 滑动关节：允许两个刚体沿一个轴平移，限制其他方向的运动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 LocalAxisA` | 545 | summary>Body A本地空间滑动轴（归一化）。</summary> |
| `PhysicsVector3 LocalAxisB` | 548 | summary>Body B本地空间滑动轴（归一化）。</summary> |
| `float MinPosition` | 551 | summary>最小滑动位置。</summary> |
| `float MaxPosition` | 554 | summary>最大滑动位置。</summary> |
| `float MotorForce` | 557 | summary>马达驱动力。</summary> |
| `float MotorSpeed` | 560 | summary>马达目标速度。</summary> |
| `SliderJoint(RigidBody bodyA, RigidBody bodyB,` | 565 |  |
| `void Solve(float dt)` | 575 | summary>求解滑动约束。</summary> |
| `override void ResetAccumulators()` | 709 |  |

#### `YamaEngine.Physics.SpringJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:725`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 弹簧关节：基于Hooke定律的弹性连接。 / F = -k * (x - x0) - c * v

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RestLength` | 728 | summary>弹簧自然长度。</summary> |
| `float Stiffness` | 731 | summary>弹簧刚度（k）。</summary> |
| `float Damping` | 734 | summary>阻尼系数（c）。</summary> |
| `SpringJoint(RigidBody bodyA, RigidBody bodyB,` | 738 |  |
| `void Solve(float dt)` | 749 | summary>求解弹簧约束（Hooke定律）。</summary> |
| `override void ResetAccumulators()` | 800 |  |

#### `YamaEngine.Physics.FixedJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:815`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 固定关节：焊接两个刚体，保持相对位置和旋转不变。 / 约束方程：x_A + R_A * localAnchorA = x_B + R_B * localAnchorB

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FixedJoint(RigidBody bodyA, RigidBody bodyB,` | 826 |  |
| `void Solve(float dt)` | 838 | summary>求解固定约束。</summary> |
| `override void ResetAccumulators()` | 915 |  |

#### `YamaEngine.Physics.ConeTwistJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:930`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 锥形扭转关节：限制摆动和扭转范围，用于布娃娃肩关节、髋关节等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SwingSpan` | 933 | summary>摆动范围（弧度，绕两个正交轴的最大旋转）。</summary> |
| `float TwistSpan` | 936 | summary>扭转范围（弧度，绕主轴的最大旋转）。</summary> |
| `float Softness` | 939 | summary>软度系数（0=硬限制, 1=完全软）。</summary> |
| `float BiasFactor` | 942 | summary>偏置因子。</summary> |
| `float RelaxationFactor` | 945 | summary>松弛系数。</summary> |
| `PhysicsVector3 TwistAxisA` | 948 | summary>Body A的扭转轴参考方向。</summary> |
| `ConeTwistJoint(RigidBody bodyA, RigidBody bodyB,` | 953 |  |
| `void Solve(float dt)` | 962 | summary>求解锥形扭转约束。</summary> |
| `override void ResetAccumulators()` | 1068 |  |

#### `YamaEngine.Physics.BallSocketJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:1084`
- 继承/泛型尾缀：`: PhysicsJoint`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 球窝关节（BallSocket / Point / Spherical）：允许自由旋转，仅约束位置。 / 两个锚点在世界空间中保持重合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BallSocketJoint(RigidBody bodyA, RigidBody bodyB,` | 1088 |  |
| `void Solve(float dt)` | 1095 | summary>求解球窝位置约束。</summary> |
| `override void ResetAccumulators()` | 1137 |  |

#### `YamaEngine.Physics.SphericalJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:1145`
- 继承/泛型尾缀：`: BallSocketJoint`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>球关节（SphericalJoint）：与BallSocketJoint相同。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SphericalJoint(RigidBody bodyA, RigidBody bodyB,` | 1147 |  |

#### `YamaEngine.Physics.PointJoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:1155`
- 继承/泛型尾缀：`: BallSocketJoint`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>点关节（PointJoint）：与BallSocketJoint相同。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PointJoint(RigidBody bodyA, RigidBody bodyB,` | 1157 |  |

#### `YamaEngine.Physics.JacobianSolver`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:1172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Jacobian构建器与Sequential Impulse求解器。 / 支持Warm Starting（热启动），使用上一帧的拉格朗日乘数加速收敛。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxIterationsPerJoint` | 1175 | summary>最大迭代次数（每关节）。</summary> |
| `int MaxGlobalIterations` | 1178 | summary>全局最大求解迭代次数。</summary> |
| `float WarmStartFactor` | 1181 | summary>Warm Starting缩放系数（0=不使用, 1=完全使用）。</summary> |
| `float BaumgarteFactor` | 1184 | summary>Baumgarte位置校正因子。</summary> |
| `float SolverTolerance` | 1187 | summary>求解容差。</summary> |
| `bool LastSolveConverged` | 1193 | summary>每帧求解结果（是否全部满足约束）。</summary> |
| `int LastIterationCount` | 1196 | summary>上一帧求解迭代数。</summary> |
| `void AddJoint(PhysicsJoint joint)` | 1199 | summary>添加关节到求解器。</summary> |
| `bool RemoveJoint(PhysicsJoint joint)` | 1206 | summary>移除关节。</summary> |
| `IReadOnlyList<PhysicsJoint> Joints` | 1212 | summary>获取所有关节（只读）。</summary> |
| `void Clear()` | 1215 | summary>清空所有关节。</summary> |
| `static void BuildJacobianRow(` | 1225 | summary> |
| `static float ComputeConstraintError(` | 1254 | summary> |
| `void SolveAll(float dt)` | 1266 | summary> |
| `List<PhysicsJoint> GetBrokenJoints()` | 1342 | summary> |
| `int RemoveBrokenJoints()` | 1356 | summary> |

#### `YamaEngine.Physics.JointFactory`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/ConstraintSystem.cs:1378`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 关节约束工厂：简化创建各种类型关节。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static DistanceJoint CreateDistance(` | 1381 | summary>创建距离关节。</summary> |
| `static HingeJoint CreateHinge(` | 1395 | summary>创建铰链关节。</summary> |
| `static SliderJoint CreateSlider(` | 1413 | summary>创建滑动关节。</summary> |
| `static SpringJoint CreateSpring(` | 1428 | summary>创建弹簧关节。</summary> |
| `static FixedJoint CreateFixed(` | 1437 | summary>创建固定关节。</summary> |
| `static ConeTwistJoint CreateConeTwist(` | 1445 | summary>创建锥形扭转关节。</summary> |
| `static BallSocketJoint CreateBallSocket(` | 1459 | summary>创建球窝关节。</summary> |

### 源文件 `YamaEngine/Physics/Constraints.cs`

该文件 494 行；下列 9 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.ConstraintMotorMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Constraints.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Motor drive mode for hinge and slider constraints. / /summary>

#### `YamaEngine.Physics.ConstraintKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Constraints.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Describes the kind of a constraint, mirroring the native Jolt constraint types. / /summary>

#### `YamaEngine.Physics.Constraint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:54`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Base class for all physics constraints. A constraint is a native object identified by / a non-zero uint handle. Constraints are owned by the <see cref="PhysicsWorld"/> that

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSystemHandle System` | 57 | summary>The physics system this constraint lives in.</summary> |
| `uint NativeId` | 60 | summary>Native Jolt constraint ID. Zero means destroyed / not created.</summary> |
| `uint BodyA` | 63 | summary>The first body connected by this constraint.</summary> |
| `uint BodyB` | 66 | summary>The second body connected by this constraint (0 if world-space constraint).</summary> |
| `ConstraintKind Kind` | 69 | summary>Type of this constraint.</summary> |
| `bool IsDisposed` | 72 | summary>Whether the constraint has been disposed.</summary> |
| `object? Tag` | 75 | summary>Optional user tag for game-side bookkeeping.</summary> |
| `bool IsBroken` | 78 | summary>是否已断裂（超过强度极限自动断裂）。</summary> |
| `int BodyIndexA` | 81 | summary>约束在物理世界刚体列表中的索引 A（用于求解岛连通判定）。</summary> |
| `int BodyIndexB` | 84 | summary>约束在物理世界刚体列表中的索引 B。</summary> |
| `Constraint(PhysicsSystemHandle system, ConstraintKind kind, uint bodyA, uint bodyB, uint nativeId)` | 88 |  |
| `void SetFrequency(float frequencyHz)` | 108 | summary> |
| `void SetDamping(float damping)` | 115 | summary>Set the spring damping ratio (0 = no damping, 1 = critical damping).</summary> |
| `void Dispose()` | 122 | summary>Remove and destroy the native constraint. Safe to call multiple times.</summary> |
| `void ThrowIfDisposed()` | 134 |  |
| `virtual void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | 141 | summary>速度约束预求解（子类可重写）。</summary> |
| `virtual void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | 144 | summary>速度约束迭代求解（子类可重写）。</summary> |
| `virtual void InitPositionSolve(IRigidBodyProxy[] bodies, float dt)` | 147 | summary>位置约束预求解（子类可重写）。</summary> |
| `virtual void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | 150 | summary>位置约束迭代求解（子类可重写）。</summary> |
| `virtual void CheckBreak()` | 153 | summary>断裂检测（子类可重写）。</summary> |

#### `YamaEngine.Physics.BallConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:173`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Ball-and-socket (point) constraint. The two pivot points are kept coincident, but the / bodies may rotate freely around that shared point.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPivotA` | 176 | summary>Pivot in body A's local space.</summary> |
| `Vector3 LocalPivotB` | 179 | summary>Pivot in body B's local space.</summary> |

#### `YamaEngine.Physics.FixedConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:194`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Fixed (weld) constraint. The two bodies are rigidly welded together at their / current relative transform.

#### `YamaEngine.Physics.HingeConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:203`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Hinge constraint. Allows rotation only around a single axis through a shared pivot. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPivotA` | 206 | summary>枢轴在 body A 本地空间。</summary> |
| `Vector3 LocalAxisA` | 209 | summary>旋转轴在 body A 本地空间。</summary> |
| `Vector3 LocalPivotB` | 212 | summary>枢轴在 body B 本地空间。</summary> |
| `Vector3 LocalAxisB` | 215 | summary>旋转轴在 body B 本地空间。</summary> |
| `float Angle` | 218 | summary>当前约束角度（弧度）。</summary> |

#### `YamaEngine.Physics.SliderConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:235`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Slider constraint. Allows translation only along a single axis. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPivotA` | 238 | summary>枢轴在 body A 本地空间。</summary> |
| `Vector3 LocalAxisA` | 241 | summary>滑动轴在 body A 本地空间。</summary> |
| `Vector3 LocalPivotB` | 244 | summary>枢轴在 body B 本地空间。</summary> |
| `Vector3 LocalAxisB` | 247 | summary>滑动轴在 body B 本地空间。</summary> |
| `float MinLimit` | 250 | summary>最小滑动距离。</summary> |
| `float MaxLimit` | 253 | summary>最大滑动距离。</summary> |

#### `YamaEngine.Physics.DistanceConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:273`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Distance constraint. Keeps the two pivot points within [minDistance, maxDistance]. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPivotA` | 276 | summary>锚点在 body A 的本地空间。</summary> |
| `Vector3 LocalPivotB` | 279 | summary>锚点在 body B 的本地空间。</summary> |
| `float MinDistance` | 282 | summary>最小距离。</summary> |
| `float MaxDistance` | 285 | summary>最大距离。</summary> |

#### `YamaEngine.Physics.ConstraintFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Constraints.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Factory that creates native Jolt constraints and wraps them in managed objects. / Instances are held by <see cref="PhysicsWorld"/>; you normally obtain constraints

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BallConstraint CreateBall(uint bodyA, uint bodyB, Vector3 worldPivot)` | 343 | summary> |
| `BallConstraint CreateBallLocal(uint bodyA, uint bodyB, Vector3 localPivotA, Vector3 localPivotB)` | 362 | summary> |
| `HingeConstraint CreateHinge(uint bodyA, uint bodyB, Vector3 worldPivot, Vector3 hingeAxis)` | 380 | summary> |
| `HingeConstraint CreateHingeLocal(` | 397 | summary> |
| `SliderConstraint CreateSlider(` | 422 | summary> |
| `SliderConstraint CreateSliderLocal(` | 444 | summary> |
| `DistanceConstraint CreateDistance(` | 470 | summary> |
| `FixedConstraint CreateFixed(uint bodyA, uint bodyB)` | 486 | summary> |

### 源文件 `YamaEngine/Physics/ContactSolver.cs`

该文件 433 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.ContactSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ContactSolver.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 接触求解器。每个岛屿独立调用SolveIsland。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 40 |  |
| `int BodyB` | 41 |  |
| `Vector3 Normal` | 42 |  |
| `Vector3 Tangent1` | 43 |  |
| `Vector3 Tangent2` | 44 |  |
| `Vector3 ContactPoint` | 45 |  |
| `Vector3 RA` | 48 |  |
| `Vector3 RB` | 49 |  |
| `float NormalMass` | 52 |  |
| `float TangentMass1` | 53 |  |
| `float TangentMass2` | 54 |  |
| `float NormalImpulse` | 57 |  |
| `float TangentImpulse1` | 58 |  |
| `float TangentImpulse2` | 59 |  |
| `float Restitution` | 61 |  |
| `float Friction` | 62 |  |
| `float Penetration` | 63 |  |
| `float VelocityBias` | 64 |  |
| `ContactSolver(int velocityIterations = 8, int positionIterations = 3)` | 67 |  |
| `void SolveIsland(List<BodySlot> bodies, List<ContactPoint> contacts,` | 76 | summary> |
| `int GetLastConstraintCount()` | 379 | summary>获取上一次求解的约束数。</summary> |
| `float DebugSolveSingle(ref BodySlot a, ref BodySlot b,` | 382 | summary>调试用：单独求解一对body的单个接触，返回法向冲量。</summary> |

### 源文件 `YamaEngine/Physics/ContactSolverEnhanced.cs`

该文件 451 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.FrictionConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ContactSolverEnhanced.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>接触求解的摩擦参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float StaticFriction` | 33 | summary>静摩擦系数（典型值 0.3~0.8）。</summary> |
| `float DynamicFriction` | 36 | summary>动摩擦系数（典型值 0.1~0.6）。</summary> |
| `float StictionSpeedThreshold` | 39 | summary>静摩擦→动摩擦的过渡速度阈值。</summary> |
| `float RollingFriction` | 42 | summary>滚动摩擦系数（扭矩阻力）。</summary> |
| `static readonly FrictionConfig Default = new FrictionConfig` | 44 |  |

#### `YamaEngine.Physics.EnhancedContactSolverData`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Physics/ContactSolverEnhanced.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>单个接触点的预计算求解数据（增强版）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 60 |  |
| `int BodyB` | 61 |  |
| `Vector3 ContactPoint;      // 世界系接触位置` | 64 |  |
| `Vector3 Normal;            // 法线（从B指向A）` | 65 |  |
| `float Penetration;         // 穿透深度` | 66 |  |
| `Vector3 RA` | 69 |  |
| `Vector3 RB` | 70 |  |
| `float NormalMass;          // 法线方向有效质量` | 73 |  |
| `Vector3 TangentMass;       // 切线两个轴的有效质量` | 74 |  |
| `float NormalImpulse` | 77 |  |
| `Vector3 TangentImpulse;    // 切线冲量（xy两轴）` | 78 |  |
| `float RollingImpulse;      // 滚动摩擦冲量` | 79 |  |
| `float StaticFriction` | 82 |  |
| `float DynamicFriction` | 83 |  |
| `float StictionSpeedThreshold` | 85 | summary>静摩擦→动摩擦的过渡速度阈值。</summary> |
| `float RollingFriction` | 86 |  |
| `float Restitution` | 89 |  |
| `float WarmStartFactor` | 92 |  |

#### `YamaEngine.Physics.ContactSolverEnhanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ContactSolverEnhanced.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 增强接触求解器。 / 替代基础的 SequentialImpulseSolver，提供：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ContactSolverEnhanced(SolverSettings settings)` | 127 |  |
| `void SolveVelocityConstraints(` | 142 | summary>求解岛屿的速度约束（法线 + 摩擦 + 滚动摩擦）。</summary> |
| `void SolvePositionConstraints(` | 313 | summary>位置约束求解：NGS 迭代修正穿透。</summary> |
| `void SolveDamping(IRigidBodyProxy body, float dt)` | 432 | summary>对单个刚体应用线性阻尼和角阻尼。</summary> |

### 源文件 `YamaEngine/Physics/DestructibleSystem.cs`

该文件 934 行；下列 6 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Audio`, `YamaEngine.ECS`, `YamaEngine.Modeling`, `YamaEngine.Particles`

#### `YamaEngine.Physics.FractureMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/DestructibleSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 破碎方法。决定 <see cref="FractureProcessor"/> 如何切分网格。 / /summary>

#### `YamaEngine.Physics.FractureRequest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/DestructibleSystem.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 破碎请求。描述一次网格破碎的全部输入参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditableMesh? Mesh` | 67 | summary>待破碎的网格（局部空间顶点）。</summary> |
| `FractureMethod Method = FractureMethod.Voronoi` | 70 | summary>破碎方法。</summary> |
| `Vector3 Point` | 73 | summary>冲击点 / 破碎原点（网格局部空间）。</summary> |
| `float Force` | 76 | summary>冲击力大小（影响碎块数量与飞溅强度）。</summary> |
| `int ChunkCount = 8` | 79 | summary>期望碎块数量（实际数量可能略少）。</summary> |
| `int Seed` | 82 | summary>随机种子（0 = 非确定性）。</summary> |

#### `YamaEngine.Physics.FractureResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/DestructibleSystem.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 破碎结果。包含生成的碎块网格与各碎块在原始网格局部空间中的中心位置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<EditableMesh> ChunkMeshes = new()` | 91 | summary>碎块网格列表（每个为独立 EditableMesh）。</summary> |
| `List<Vector3> ChunkPositions = new()` | 94 | summary>各碎块中心（局部空间，与 ChunkMeshes 一一对应）。</summary> |
| `bool Success` | 97 | summary>是否成功。</summary> |
| `int OriginalVertexCount` | 100 | summary>原始网格顶点数。</summary> |
| `int OriginalFaceCount` | 103 | summary>原始网格面数。</summary> |
| `int ChunkCount` | 106 | summary>实际生成的碎块数。</summary> |

#### `YamaEngine.Physics.FractureProcessor`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/DestructibleSystem.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 破碎处理器。对 <see cref="EditableMesh"/> 执行程序化破碎的静态工具集。 / 支持 Voronoi / Radial / Uniform（最近种子归簇）与 Slicing（平面递归二分）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static FractureResult Fracture(FractureRequest? request)` | 118 | summary> |
| `static (Vector3 min, Vector3 max) MeshBounds(EditableMesh mesh)` | 456 | summary>计算网格 AABB（最小/最大点）。</summary> |

#### `YamaEngine.Physics.DestructibleSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/DestructibleSystem.cs:491`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 可破坏系统。实现 ECS 的 <see cref="ISystem"/> 接口，统一驱动运行时可破坏实体。 / 职责：累积伤害、触发程序化破碎、生成碎片刚体、播放粒子与音效、管理碎片生命周期

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 494 | summary>系统名称。</summary> |
| `PhysicsScene? Scene` | 499 | summary>物理场景（用于创建/移除碎片刚体、施加冲量、查询速度）。</summary> |
| `ParticleSystemCore? Particles` | 502 | summary>粒子系统（破碎碎屑特效）。由本系统每帧推进。</summary> |
| `AudioSystem? Audio` | 505 | summary>音频系统（破碎音效）。由本系统每帧推进。</summary> |
| `Vector3 CameraPosition = new(0, 0, -10f)` | 508 | summary>渲染摄像机位置（粒子排序/距离用）。</summary> |
| `Random RNG = new(1337)` | 511 | summary>随机数生成器。</summary> |
| `float SleepSpeedThreshold = 0.25f` | 516 | summary>低于此线速度（m/s）视为低速，开始累计休眠计时。</summary> |
| `float SleepTimeRequired = 1.5f` | 519 | summary>低速持续达到该时长（秒）后进入休眠。</summary> |
| `float SleepingLifetime = 10f` | 522 | summary>休眠碎片存活时长（秒），到期后合并或移除。</summary> |
| `float MergeDistance = 0.4f` | 525 | summary>同属主的休眠碎片间距小于此值时可合并。</summary> |
| `int MaxChunksPerOwner = 64` | 528 | summary>单次破碎每个属主生成的最大碎片数。</summary> |
| `float ImpulseScale = 1.0f` | 531 | summary>碎片飞溅冲量缩放。</summary> |
| `float MinMassForChunk = 0.05f` | 534 | summary>碎片刚体最小质量（kg）。</summary> |
| `string FractureSoundName = "Fracture"` | 537 | summary>破碎音效在音频系统中的注册名。</summary> |
| `event Action<int, Vector3, FractureResult>? OnFractured` | 542 | summary>破碎发生时触发（属主实体Id, 冲击点, 破碎结果）。</summary> |
| `event Action<int, int>? OnChunkMerged` | 545 | summary>碎片被合并时触发（属主实体Id, 碎片实体Id）。</summary> |

#### `YamaEngine.Physics.ChunkState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/DestructibleSystem.cs:550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碎片生命周期状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 565 |  |
| `int OwnerId` | 566 |  |
| `Vector3 HalfExtents` | 567 |  |
| `float Mass` | 568 |  |
| `ChunkState State = ChunkState.Active` | 569 |  |
| `float LowSpeedTimer` | 570 |  |
| `float SleepingTimer` | 571 |  |
| `float Age` | 572 |  |
| `int ActiveChunkCount` | 587 | summary>当前活跃+休眠的碎片总数。</summary> |
| `void Register(int entityId, EditableMesh mesh,` | 606 | summary> |
| `void SetFractureMethod(int entityId, FractureMethod method)` | 617 | summary>设置某实体的破碎方法。</summary> |
| `void Unregister(int entityId)` | 623 | summary>注销属主（不销毁已生成的碎片实体）。</summary> |
| `void Clear()` | 632 | summary>清空所有注册与碎片追踪（不销毁 ECS 实体或物理刚体）。</summary> |
| `void ApplyDamage(EntityComponentSystem ecs, int entityId, Vector3 worldPoint, float impulse)` | 652 | summary> |
| `void FractureEntity(EntityComponentSystem ecs, int entityId, Vector3 worldPoint, float impulse)` | 672 | summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 817 | summary> |

### 源文件 `YamaEngine/Physics/DestructionSystem.cs`

该文件 565 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.DestructionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/DestructionSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>破坏类型。</summary>

#### `YamaEngine.Physics.Fragment`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/DestructionSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碎片数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices;     // 凸包顶点` | 36 |  |
| `int[] Indices;          // 三角形索引` | 37 |  |
| `Vector3 CenterOfMass` | 38 |  |
| `float Mass` | 39 |  |
| `Matrix4x4 InertiaTensor` | 40 |  |
| `Vector3 InitialVelocity` | 41 |  |
| `Vector3 InitialAngularVelocity` | 42 |  |
| `Vector3 Position` | 43 |  |
| `Quaternion Orientation` | 44 |  |

#### `YamaEngine.Physics.DestructionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/DestructionSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 破坏系统主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FragmentCount` | 62 |  |
| `void SetMaxFragments(int n)` | 64 |  |
| `void SetImpulseThreshold(float t)` | 65 |  |
| `void SetStressThreshold(float t)` | 66 |  |
| `void SetFragmentLifetime(float t)` | 67 |  |
| `void EnableStressAccumulation(bool enable)` | 68 |  |
| `List<Fragment> VoronoiFracture(Vector3[] sourceVertices, int[] sourceIndices,` | 79 | summary> |
| `List<Fragment> RadialFracture(Vector3[] sourceVertices, int[] sourceIndices,` | 135 | summary> |
| `(Fragment? positive, Fragment? negative) SliceConvexHull(` | 204 | summary> |
| `List<Fragment> SliceMultiple(Vector3[] vertices, int[] indices,` | 261 | summary>多次切片模拟木头/金属的断裂。</summary> |
| `bool ShouldFracture(float impulse, Vector3 impactPoint, Vector3 impactNormal)` | 300 | summary> |
| `void AccumulateStress(int bodyId, float impulse)` | 310 |  |
| `bool CheckStressFracture(int bodyId)` | 319 |  |
| `void ClearStress(int bodyId)` | 326 |  |
| `float GetStress(int bodyId)` | 331 |  |
| `Vector3[] ClipConvexHullWithPlane(Vector3[] vertices, Vector3 planePoint, Vector3 planeNormal)` | 341 | summary>用平面切割凸包，返回正侧的顶点。</summary> |
| `Vector3[] ClipConvexHullWithAABB(Vector3[] vertices, Vector3 min, Vector3 max)` | 372 | summary>用AABB切割凸包。</summary> |
| `IEnumerable<Fragment> GetFragments()` | 453 | summary>获取所有碎片(给物理世界创建刚体用)。</summary> |
| `void ClearFragments()` | 456 | summary>清除所有碎片。</summary> |
| `void RemoveFragment(int idx)` | 459 | summary>移除某个碎片。</summary> |
| `void UpdateLifetimes(float dt)` | 466 | summary>更新碎片存活时间，过期的移除。</summary> |
| `List<Fragment> BreakGlass(Vector3[] vertices, int[] indices,` | 477 | summary>玻璃破碎预设：碎成很多小片。</summary> |
| `List<Fragment> BreakWood(Vector3[] vertices, int[] indices,` | 485 | summary>木头断裂预设：沿一个方向裂成几条。</summary> |
| `List<Fragment> Shatter(Vector3[] vertices, int[] indices,` | 525 | summary>完全粉碎预设：碎成小颗粒。</summary> |
| `DestructionStats GetStats()` | 544 |  |

#### `YamaEngine.Physics.DestructionStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/DestructionSystem.cs:558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalFragments` | 560 |  |
| `int TrackedBodies` | 561 |  |
| `float TotalMass` | 562 |  |

### 源文件 `YamaEngine/Physics/EnhancedFluidSystem.cs`

该文件 811 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.FoamParticleType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/EnhancedFluidSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 泡沫粒子类型 / /summary>

#### `YamaEngine.Physics.FoamParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/EnhancedFluidSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 泡沫/飞溅粒子 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 54 |  |
| `Vector3 Velocity` | 55 |  |
| `float Life;           // 剩余生命 (秒)` | 56 |  |
| `float MaxLife;        // 总生命` | 57 |  |
| `float Size;           // 粒子半径` | 58 |  |
| `FoamParticleType Type` | 59 |  |
| `float Density;        // 所在水体密度` | 60 |  |
| `Vector3 SourceVelocity; // 产生时的源速度 (用于方向)` | 61 |  |

#### `YamaEngine.Physics.RippleField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/EnhancedFluidSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 水面交互波纹系统 —— 基于高度场的 2D 波动方程 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridWidth` | 83 | summary>网格宽度</summary> |
| `int GridHeight` | 85 | summary>网格高度</summary> |
| `float CellSize` | 87 | summary>单元格大小</summary> |
| `RippleField(int gridW, int gridH, float cellSize = 0.1f, float waveSpeed = 2.0f, float damping = 0.995f)` | 89 |  |
| `void CreateRipple(float x, float z, float strength, float radius = 1f)` | 105 | summary> |
| `void Update(float deltaTime)` | 134 | summary> |
| `float GetHeightAt(float x, float z)` | 171 | summary> |
| `Vector3 GetNormalAt(float x, float z)` | 183 | summary> |
| `void Clear()` | 198 | summary>清空波纹场</summary> |
| `float[] GetHeightField()` | 205 | summary>获取高度场数据 (用于渲染器读取)</summary> |

#### `YamaEngine.Physics.CausticsApproximator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/EnhancedFluidSystem.cs:216`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 焦散近似器 —— 模拟水下光线聚焦图案 / 使用多层正弦波叠加 + 时间动画, 不需要真正的光线追踪

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Intensity` | 227 |  |
| `float Scale` | 228 |  |
| `float AnimationSpeed` | 229 |  |
| `CausticsApproximator(int gridSize = 64)` | 231 |  |
| `void Update(float deltaTime)` | 247 | summary>推进时间</summary> |
| `float SampleCaustics(float x, float z, float depth = 0f)` | 253 | summary> |
| `float[] GenerateCausticsTexture()` | 278 | summary> |

#### `YamaEngine.Physics.EnhancedFluidSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/EnhancedFluidSystem.cs:301`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 增强型流体系统 —— 在 SPH 基础上增加视觉效果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FoamParticleCount` | 335 |  |
| `IReadOnlyList<FoamParticle> FoamParticles` | 336 |  |
| `RippleField? Ripples` | 337 |  |
| `CausticsApproximator Caustics` | 338 |  |
| `float WaterLevel` | 341 |  |
| `float WaterDepth` | 342 |  |
| `Vector3 WaterColor` | 343 |  |
| `Vector3 ShallowColor` | 344 |  |
| `Vector3 FoamColor` | 345 |  |
| `float Transparency` | 346 |  |
| `float RefractionStrength` | 347 |  |
| `float ReflectionStrength` | 348 |  |
| `float FoamThreshold` | 349 |  |
| `float SprayThreshold` | 350 |  |
| `EnhancedFluidSystem(` | 358 | summary> |
| `void Update(float deltaTime)` | 371 | summary> |
| `void OnObjectEnteredWater(Vector3 position, Vector3 velocity, float radius)` | 613 | summary> |
| `Vector3 GetWaterColorAt(Vector3 position)` | 653 | summary> |
| `Vector2 GetRefractionOffset(Vector3 position, Vector3 viewDir)` | 671 | summary> |
| `float GetFoamCoverageAt(Vector3 position)` | 687 | summary> |
| `Vector3 GetWaterSurfaceNormal(float x, float z)` | 713 | summary> |
| `float GetWaterSurfaceHeight(float x, float z)` | 725 | summary> |
| `(Vector3 buoyancyForce, Vector3 dragForce) ComputeFluidForces(` | 733 | summary> |
| `EnhancedFluidStats GetStats()` | 769 | summary> |

#### `YamaEngine.Physics.EnhancedFluidStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/EnhancedFluidSystem.cs:798`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 增强流体统计信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FluidParticleCount` | 800 |  |
| `int FoamParticleCount` | 801 |  |
| `int BubbleCount` | 802 |  |
| `int SprayCount` | 803 |  |
| `int MistCount` | 804 |  |
| `int TotalVisualParticles` | 805 |  |
| `override string ToString()` | 807 |  |

### 源文件 `YamaEngine/Physics/FluidParticleSystem.cs`

该文件 683 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.FluidParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/FluidParticleSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 流体粒子：SPH模拟的基本单位。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Position` | 32 | summary>位置。</summary> |
| `PhysicsVector3 Velocity` | 35 | summary>速度。</summary> |
| `PhysicsVector3 Force` | 38 | summary>加速度/力（累积）。</summary> |
| `float Pressure` | 41 | summary>压力。</summary> |
| `float Density` | 44 | summary>密度。</summary> |
| `bool IsSurface` | 47 | summary>是否为表面粒子。</summary> |
| `float Mass` | 50 | summary>粒子质量。</summary> |
| `int Index` | 53 | summary>粒子索引（用于空间哈希）。</summary> |
| `PhysicsVector3 VelocityHalf` | 56 | summary>上一帧速度（Leapfrog积分用）。</summary> |
| `int NeighborCount` | 59 | summary>邻居数量（用于表面检测）。</summary> |

#### `YamaEngine.Physics.SPHKernel`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/FluidParticleSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / SPH核函数集。 / 包含三种常用核函数：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Poly6(float rSquared, float h)` | 80 |  |
| `static float SpikyGradient(float r, float h)` | 96 |  |
| `static float ViscosityLaplacian(float r, float h)` | 110 |  |
| `static float SurfaceNormalKernel(float r, float h)` | 122 |  |

#### `YamaEngine.Physics.FluidConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/FluidParticleSystem.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 流体模拟配置参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ParticleRadius` | 150 | summary>粒子半径（米）。</summary> |
| `float SmoothingRadius` | 153 | summary>SPH光滑核半径（米，通常为粒子直径的2倍）。</summary> |
| `float RestDensity` | 156 | summary>静止密度（kg/m^3）。</summary> |
| `float GasConstant` | 159 | summary>气体常数（压力刚度系数）。</summary> |
| `float Viscosity` | 162 | summary>粘性系数。</summary> |
| `PhysicsVector3 Gravity` | 165 | summary>重力加速度。</summary> |
| `int ParticleCount` | 168 | summary>粒子数量。</summary> |
| `PhysicsVector3 DomainSize` | 171 | summary>模拟域大小（米）。</summary> |
| `float TimeStep` | 174 | summary>时间步长（秒）。</summary> |
| `float SurfaceTension` | 177 | summary>表面张力系数。</summary> |
| `int SurfaceNeighborThreshold` | 180 | summary>表面粒子邻居阈值。</summary> |
| `float BoundaryStiffness` | 183 | summary>边界惩罚力刚度。</summary> |
| `float BoundaryDamping` | 186 | summary>边界阻尼系数。</summary> |
| `float ParticleMass` | 189 | summary>粒子质量（千克）。</summary> |
| `float MaxVelocity` | 192 | summary>最大速度限制。</summary> |
| `static FluidConfig Water` | 195 | summary>默认配置（水）。</summary> |
| `static FluidConfig Honey` | 208 | summary>粘稠流体配置（蜂蜜）。</summary> |

#### `YamaEngine.Physics.SPHSimulator`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/FluidParticleSystem.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / SPH（光滑粒子流体动力学）模拟器。 / 模拟步骤：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FluidConfig Config` | 237 | summary>流体配置。</summary> |
| `FluidParticle[] Particles` | 240 | summary>粒子数组。</summary> |
| `int ParticleCount` | 243 | summary>粒子数量。</summary> |
| `float SimulationTime` | 252 | summary>每帧模拟时间。</summary> |
| `bool IsInitialized` | 255 | summary>是否已初始化。</summary> |
| `event Action<float> OnStepComplete` | 258 | summary>事件：模拟步完成。</summary> |
| `SPHSimulator(FluidConfig config)` | 260 |  |
| `void Initialize(PhysicsVector3 startPosition, PhysicsVector3 size)` | 270 | summary> |
| `void Step(float dt)` | 323 | summary> |
| `void ApplyExternalForce(PhysicsVector3 center, float radius, PhysicsVector3 force)` | 617 | summary> |
| `List<int> GetSurfaceParticleIndices()` | 635 | summary>获取所有表面粒子。</summary> |
| `List<int> GetParticlesInRange(PhysicsVector3 center, float radius)` | 647 | summary>获取指定位置附近的粒子。</summary> |
| `void Reset()` | 663 | summary>重置模拟。</summary> |

### 源文件 `YamaEngine/Physics/FluidSimulationSystem.cs`

该文件 557 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.SPHFluidType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/FluidSimulationSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>流体类型。</summary>

#### `YamaEngine.Physics.SPHFluidParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/FluidSimulationSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>流体粒子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 51 |  |
| `Vector3 Velocity` | 52 |  |
| `Vector3 Acceleration` | 53 |  |
| `Vector3 ForceAccumulator` | 54 |  |
| `float Density` | 55 |  |
| `float Pressure` | 56 |  |
| `float Mass` | 57 |  |
| `float InvMass` | 58 |  |
| `Vector3 OldPosition` | 59 |  |
| `bool Boundary` | 60 |  |
| `SPHFluidType SPHFluidType` | 61 |  |

#### `YamaEngine.Physics.SPHFluidStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/FluidSimulationSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>流体统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleCount` | 67 |  |
| `float AverageDensity` | 68 |  |
| `float MaxPressure` | 69 |  |
| `float MinPressure` | 70 |  |
| `float AverageVelocity` | 71 |  |
| `float KineticEnergy` | 72 |  |

#### `YamaEngine.Physics.FluidSimulationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/FluidSimulationSystem.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 流体模拟系统主类 —— SPH求解。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 101 |  |
| `float VelocityDamping` | 102 |  |
| `Vector3 BoundaryMin` | 105 |  |
| `Vector3 BoundaryMax` | 106 |  |
| `float BoundaryRestitution` | 107 |  |
| `bool AbsorbBoundary` | 108 |  |
| `int ParticleCount` | 110 |  |
| `IReadOnlyList<SPHFluidParticle> Particles` | 113 | summary>获取粒子列表 (只读引用)。</summary> |
| `FluidSimulationSystem(` | 123 | summary> |
| `void SetFluidType(SPHFluidType type)` | 167 | summary>设置流体类型参数预设。</summary> |
| `int AddParticle(Vector3 position, Vector3 velocity, SPHFluidType SPHFluidType = SPHFluidType.Water)` | 193 | summary>添加流体粒子。</summary> |
| `void AddParticleCloud(Vector3 center, Vector3 size, int count, SPHFluidType type = SPHFluidType.Water)` | 214 | summary>批量添加粒子 (在区域内随机分布)。</summary> |
| `void Clear()` | 228 | summary>清空所有粒子。</summary> |
| `void Step(float deltaTime)` | 233 | summary> |
| `float Poly6Kernel(float rSquared)` | 440 | summary>Poly6核函数 W(r,h) = 315/(64πh^9) * (h²-r²)³。</summary> |
| `float SpikyKernelGradient(float r)` | 448 | summary>Spiky核梯度 ∇W(r,h) = -45/(πh^6) * (h-r)² * r̂。</summary> |
| `float ViscosityKernelLaplacian(float r)` | 456 | summary>粘性核拉普拉斯 ∇²W(r,h) = 45/(πh^6) * (h-r)。</summary> |
| `float CubicSplineKernel(float r)` | 463 | summary>Cubic Spline核函数 W(q) = α * f(q), q = r/h。</summary> |
| `SPHFluidStats GetStats()` | 493 | summary>获取统计信息。</summary> |
| `Vector3[] GetPositions()` | 525 | summary>获取所有粒子位置 (用于渲染)。</summary> |
| `Vector3[] GetVelocities()` | 534 | summary>获取所有粒子速度。</summary> |
| `float[] GetDensities()` | 543 | summary>获取所有粒子密度。</summary> |
| `void RemoveAbsorbedParticles()` | 552 | summary>移除被标记为边界的粒子 (吸收模式)。</summary> |

### 源文件 `YamaEngine/Physics/ForceFieldSystem.cs`

该文件 1330 行；下列 13 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Physics.ForceFieldType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:44`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场类型。决定力场如何计算施加到刚体上的力向量。 / /summary>

#### `YamaEngine.Physics.ForceFieldFalloffType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:63`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场距离衰减类型。控制力场强度随到中心距离的衰减方式。 / /summary>

#### `YamaEngine.Physics.ForceFieldShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:76`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场形状类型。限定力场在空间中的作用体积。 / /summary>

#### `YamaEngine.Physics.ForceFieldShape`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场形状。定义力场在空间中的作用范围，并提供点包含检测和归一化距离计算。 / 归一化距离 [0,1] 用于衰减计算：0=中心，1=边缘。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceFieldShapeType Type` | 99 | summary>形状类型。</summary> |
| `Vector3 Center` | 102 | summary>形状中心位置（世界空间）。</summary> |
| `float Radius` | 105 | summary>球/胶囊/圆柱的半径。</summary> |
| `Vector3 BoxHalfExtents` | 108 | summary>盒体的半尺寸（Box 类型有效）。</summary> |
| `float Height` | 111 | summary>圆柱体的高度（Cylinder 类型有效）。</summary> |
| `Vector3 Axis` | 114 | summary>圆柱/胶囊的轴线方向（需归一化，Cylinder/Capsule 类型有效）。</summary> |
| `Vector3 CapsuleP1` | 117 | summary>胶囊体的端点 A（Capsule 类型有效，与 Center 无关）。</summary> |
| `Vector3 CapsuleP2` | 120 | summary>胶囊体的端点 B（Capsule 类型有效，与 Center 无关）。</summary> |
| `static ForceFieldShape Sphere(Vector3 center, float radius)` | 123 | summary>创建球形力场。</summary> |
| `static ForceFieldShape Box(Vector3 center, Vector3 halfExtents)` | 134 | summary>创建盒体力场。</summary> |
| `static ForceFieldShape Capsule(Vector3 p1, Vector3 p2, float radius)` | 145 | summary>创建胶囊体力场。</summary> |
| `static ForceFieldShape Cylinder(Vector3 center, Vector3 axis, float radius, float height)` | 158 | summary>创建圆柱体力场。</summary> |
| `readonly bool Contains(Vector3 position)` | 172 | summary>计算某点是否在形状内。</summary> |
| `readonly float NormalizedDistance(Vector3 position)` | 185 | summary>计算归一化距离 [0,1]（0=中心，1=边缘，>1=外部）。</summary> |
| `readonly float EvaluateFalloff(Vector3 position, ForceFieldFalloffType falloffType, float lambda = 0.3f)` | 198 | summary>计算衰减系数 [0,1]（1=全力，0=无力）。</summary> |
| `readonly (Vector3 min, Vector3 max) GetAABB()` | 212 | summary>计算形状的轴对齐包围盒（AABB）。</summary> |

#### `YamaEngine.Physics.ForceFieldComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:312`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场 ECS 组件。附加到实体上使其成为力场源，对范围内的刚体施加力。 / 组件存储力场类型、强度、衰减、形状、方向等全部参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceFieldType FieldType` | 315 | summary>力场类型。</summary> |
| `float Strength` | 318 | summary>力场基础强度（力的量纲取决于类型）。</summary> |
| `ForceFieldFalloffType Falloff` | 321 | summary>距离衰减类型。</summary> |
| `float FalloffLambda` | 324 | summary>指数衰减波长（仅 Exponential 衰减使用）。</summary> |
| `ForceFieldShape Shape` | 327 | summary>力场形状。</summary> |
| `Vector3 Direction` | 330 | summary>方向力/漩涡力/浮力的方向或轴线（需归一化）。</summary> |
| `bool RadialOutward` | 333 | summary>径向力是否向外推（true=向外推/爆炸，false=向内吸/引力）。</summary> |
| `float DragCoefficient` | 336 | summary>阻力系数（Drag 类型有效，控制减速强度）。</summary> |
| `float TurbulenceFrequency` | 339 | summary>湍流力的噪声频率。</summary> |
| `float TurbulenceEvolutionSpeed` | 342 | summary>湍流力的噪声演化速度。</summary> |
| `bool Enabled` | 345 | summary>是否启用。</summary> |
| `bool FollowEntity` | 348 | summary>力场是否跟随实体位置（true=跟随，false=固定世界空间）。</summary> |
| `uint TargetBodyMask` | 351 | summary>是否只施加力到特定标签的刚体（0=所有刚体）。</summary> |
| `float NoiseTime` | 354 | summary>湍流噪声内部时间状态。</summary> |
| `static ForceFieldComponent CreateDefault()` | 357 | summary>初始化默认值。</summary> |

#### `YamaEngine.Physics.FieldBVHNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:388`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / BVH（Bounding Volume Hierarchy）层次包围盒节点。 / 用于加速力场范围查询：将场景中的刚体位置组织为树结构，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 391 | summary>AABB 最小角。</summary> |
| `Vector3 Max` | 393 | summary>AABB 最大角。</summary> |
| `int BodyIndex = -1` | 395 | summary>叶子节点时存储的刚体 ID（内部节点为 -1）。</summary> |
| `FieldBVHNode Left` | 397 | summary>左子节点。</summary> |
| `FieldBVHNode Right` | 399 | summary>右子节点。</summary> |
| `bool IsLeaf` | 401 | summary>是否为叶子节点。</summary> |

#### `YamaEngine.Physics.FieldQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / BVH 加速的空间查询器。维护场景中所有刚体位置的 BVH 树， / 提供 AABB 范围查询和球形范围查询，用于快速找到力场范围内的刚体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 416 | summary>当前 BVH 中的刚体数量。</summary> |
| `void Rebuild(IEnumerable<(uint bodyId, Vector3 position)> bodies)` | 419 | summary>清空并重新填充刚体位置数据。</summary> |
| `List<uint> QueryAABB(Vector3 min, Vector3 max)` | 520 | summary>查询 AABB 范围内的所有刚体 ID。</summary> |
| `List<uint> QuerySphere(Vector3 center, float radius)` | 549 | summary>查询球形范围内的所有刚体 ID。</summary> |
| `List<uint> QueryShape(ForceFieldShape shape)` | 572 | summary>查询力场形状范围内的所有刚体 ID。</summary> |

#### `YamaEngine.Physics.WindField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:604`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 全局风场。在整个场景中施加方向风 + Curl Noise 湍流。 / 风场不受力场形状限制，对所有刚体生效（或通过 TargetBodyMask 过滤）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 WindDirection = new(1, 0, 0)` | 607 | summary>方向风方向（需归一化）。</summary> |
| `float Strength = 5f` | 610 | summary>方向风强度。</summary> |
| `float TurbulenceStrength = 0.3f` | 613 | summary>湍流强度（0=纯方向风，1=强湍流）。</summary> |
| `float TurbulenceFrequency = 0.3f` | 616 | summary>湍流噪声频率。</summary> |
| `float EvolutionSpeed = 0.15f` | 619 | summary>湍流噪声时间演化速度。</summary> |
| `bool Enabled = true` | 622 | summary>是否启用。</summary> |
| `float MaxHeight = 0f` | 625 | summary>风场作用的高度上限（高于此高度无风，0=无限高度）。</summary> |
| `float MinHeight = 0f` | 628 | summary>风场作用的高度下限（低于此高度无风，0=无限高度）。</summary> |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 635 | summary> |
| `void ApplyTo(PhysicsWorld world, IEnumerable<uint> bodyIds, float deltaTime)` | 669 | summary> |

#### `YamaEngine.Physics.ForceFieldSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:698`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场 ECS 系统。每帧遍历所有 ForceFieldComponent，对力场形状范围内的 / RigidBody 施加力。使用 FieldQuery（BVH）加速范围查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WindField Wind` | 704 | summary>全局风场。</summary> |
| `string Name` | 707 | summary>系统名称。</summary> |
| `bool EnableWind` | 710 | summary>是否启用全局风场。</summary> |
| `ForceFieldSystem(PhysicsWorld world)` | 715 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 721 | summary>每帧更新所有力场组件。</summary> |
| `FieldQuery GetQuery()` | 866 | summary>获取 FieldQuery 实例（用于外部调试或自定义查询）。</summary> |

#### `YamaEngine.Physics.ForceFieldRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:885`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场编辑器可视化器。在编辑器模式下绘制力场的范围和力方向 Gizmo， / 帮助开发者直观了解力场的空间分布和作用方向。

#### `YamaEngine.Physics.GizmoLine`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:888`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Gizmo 线段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Start` | 891 | summary>线段起点。</summary> |
| `Vector3 End` | 893 | summary>线段终点。</summary> |
| `Vector4 Color` | 895 | summary>线段颜色（RGBA）。</summary> |

#### `YamaEngine.Physics.GizmoArrow`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:899`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Gizmo 箭头。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 902 | summary>起点。</summary> |
| `Vector3 Direction` | 904 | summary>方向（需归一化）。</summary> |
| `float Length` | 906 | summary>长度。</summary> |
| `Vector4 Color` | 908 | summary>颜色。</summary> |
| `Vector4 RangeColor = new(0.2f, 0.8f, 1.0f, 0.6f)` | 912 | summary>力场范围的线框颜色（半透明青色）。</summary> |
| `Vector4 DirectionColor = new(1.0f, 0.9f, 0.2f, 1.0f)` | 915 | summary>力方向箭头颜色（亮黄色）。</summary> |
| `Vector4 OutwardColor = new(1.0f, 0.3f, 0.3f, 1.0f)` | 918 | summary>径向力箭头颜色（红色=向外，蓝色=向内）。</summary> |
| `Vector4 InwardColor = new(0.3f, 0.5f, 1.0f, 1.0f)` | 919 |  |
| `int WireSegments` | 922 | summary>力场线框的经线/纬线分段数。</summary> |
| `float ArrowLengthScale` | 925 | summary>箭头长度系数（相对于力场半径）。</summary> |
| `void BuildGizmo(ForceFieldComponent fc, List<GizmoLine> lines, List<GizmoArrow> arrows)` | 930 | summary> |

#### `YamaEngine.Physics.ForceFieldSystemManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ForceFieldSystem.cs:1190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场系统管理器。提供力场创建的便捷工厂方法，统一管理力场系统资源。 / 封装 ForceFieldSystem 的初始化和 WindField 配置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceFieldSystem System` | 1196 | summary>获取力场系统实例。</summary> |
| `ForceFieldRenderer Renderer` | 1199 | summary>获取力场可视化渲染器。</summary> |
| `WindField Wind` | 1202 | summary>获取全局风场。</summary> |
| `ForceFieldSystemManager(PhysicsWorld world)` | 1204 |  |
| `int CreateRadialField(EntityComponentSystem ecs, Vector3 center, float radius,` | 1210 | summary>在 ECS 中创建一个径向力场实体。</summary> |
| `int CreateDirectionalField(EntityComponentSystem ecs, Vector3 center, Vector3 halfExtents,` | 1229 | summary>在 ECS 中创建一个方向力场实体。</summary> |
| `int CreateVortexField(EntityComponentSystem ecs, Vector3 center, float radius,` | 1248 | summary>在 ECS 中创建一个漩涡力场实体。</summary> |
| `int CreateTurbulenceField(EntityComponentSystem ecs, Vector3 center, float radius,` | 1267 | summary>在 ECS 中创建一个湍流力场实体。</summary> |
| `int CreateDragField(EntityComponentSystem ecs, Vector3 center, float radius,` | 1286 | summary>在 ECS 中创建一个阻力场实体。</summary> |
| `int CreateBuoyancyField(EntityComponentSystem ecs, Vector3 center, Vector3 halfExtents,` | 1305 | summary>在 ECS 中创建一个浮力场实体。</summary> |
| `void ConfigureWind(Vector3 direction, float strength, float turbulence = 0.3f)` | 1323 | summary>配置全局风场。</summary> |

### 源文件 `YamaEngine/Physics/IPhysicsWorld.cs`

该文件 62 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.IPhysicsWorld`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/IPhysicsWorld.cs:32`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理世界统一接口。封装物理模拟、碰撞检测、射线查询等核心能力。 / PhysicsWorldReal 和 PhysicsWorldV2 都实现了此接口，

### 源文件 `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs`

该文件 92 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.AdaptiveSubstepper`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>自适应子步进器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MinSubsteps` | 21 | summary>最小子步数。</summary> |
| `int MaxSubsteps` | 23 | summary>最大子步数（防止极端情况炸性能）。</summary> |
| `float MinBodyExtent` | 25 | summary>最小体半径估计（米）。用于算穿透风险。可由注册体时设置。</summary> |
| `float SafetyFactor` | 27 | summary>速度安全系数（>1 更保守，多算子步）。</summary> |
| `int HysteresisBand` | 29 | summary>滞后窗口：新值与上帧差 ≤ 此值且未达上限则保持上帧。</summary> |
| `int LastSubsteps` | 32 | summary>上一帧实际使用的子步数。</summary> |
| `void RegisterBodyExtent(uint bodyId, float minExtent)` | 37 | summary>注册某体的最小半径（创建体时调用，提高 rMin 估计精度）。</summary> |
| `void UnregisterBody(uint bodyId)` | 46 | summary>注销。</summary> |
| `int ComputeSubsteps(PhysicsWorld world, float dt)` | 49 | summary>计算本帧应使用的子步数。</summary> |
| `void StepAdaptive(PhysicsWorld world, float dt)` | 83 | summary>自适应步进。供 PhysicsWorld.Step(dt) 在挂接后调用。</summary> |

### 源文件 `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs`

该文件 67 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.OriginShiftCoordinator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>大世界流动原点协调器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 23 | summary>当前原点（世界坐标）。Jolt 内部存储的是 world - origin。</summary> |
| `float ShiftThreshold` | 25 | summary>触发重基址的距离阈值（米）。默认 2km。</summary> |
| `bool ReactivateOnShift` | 27 | summary>重基址时是否激活受影响的体。</summary> |
| `OriginShiftCoordinator(PhysicsWorld world, Vector3 initialOrigin)` | 29 |  |
| `Vector3 Local(Vector3 worldPos)` | 36 | summary>世界坐标 → Jolt 局部坐标（减去当前原点）。</summary> |
| `Vector3 World(Vector3 localPos)` | 38 | summary>Jolt 局部坐标 → 世界坐标（加回原点）。</summary> |
| `void UpdateFocus(Vector3 focusWorldPos)` | 41 | summary>每帧用焦点世界坐标更新。偏离原点超阈值则整体重基址。</summary> |
| `void ShiftOrigin(Vector3 newOriginWorld)` | 49 | summary>把原点移到 newOriginWorld。所有 body 位置重基址（减去 delta），速度不变。</summary> |

### 源文件 `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs`

该文件 57 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Physics.EdgeFilterPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>SmartEdgeFilter 预设。</summary>

#### `YamaEngine.Physics.SmartEdgeFilterSettings`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>SmartEdgeFilter 配置助手。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float DefaultThresholdRadians = 5f * MathF.PI / 180f` | 27 |  |
| `static float PresetToRadians(EdgeFilterPreset preset)` | 29 |  |
| `static float DegreesToRadians(float degrees)` | 37 |  |
| `static float RadiansToDegrees(float radians)` | 38 |  |
| `static void ApplyToWorld(PhysicsWorld world, float angleThresholdRadians, bool enableFilter = true)` | 41 | summary>对世界中所有已注册动态体批量应用阈值。</summary> |
| `static void ApplyPreset(PhysicsWorld world, EdgeFilterPreset preset)` | 54 | summary>按预设批量应用。</summary> |

### 源文件 `YamaEngine/Physics/Innovations/StackStabilizer.cs`

该文件 73 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.StackStabilizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Innovations/StackStabilizer.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>堆叠稳定器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RestLinearThreshold` | 20 | summary>线速度大小低于此值视为"近静止"（米/秒）。</summary> |
| `float RestAngularThreshold` | 22 | summary>角速度大小低于此值视为"近静止"（弧度/秒）。</summary> |
| `int RequiredRestFrames` | 24 | summary>持续多少帧近静止才施加阻尼。</summary> |
| `float DampFactor` | 26 | summary>阻尼系数（0.5 = 速度减半）。1.0 = 无阻尼。</summary> |
| `bool DampAngular` | 28 | summary>是否同时阻尼角速度。</summary> |
| `void AfterStep(PhysicsWorld world, float dt)` | 33 | summary>Step 后调用。扫描活动体，对持续近静止的体施加阻尼。</summary> |
| `void ResetBody(uint bodyId)` | 68 | summary>清除某体的静止计数（体被强制激活时调用）。</summary> |
| `void Reset()` | 71 | summary>清除全部。</summary> |

### 源文件 `YamaEngine/Physics/JoltPhysicsBridge.cs`

该文件 1128 行；下列 22 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.JoltNativeLib`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Name of the native Jolt wrapper library (without extension). The loader resolves this / to "YamaJolt.dll" on Windows.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Name = "YamaJolt"` | 40 |  |

#### `YamaEngine.Physics.NativeVec3`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X` | 52 |  |
| `float Y` | 53 |  |
| `float Z` | 54 |  |
| `NativeVec3(float x, float y, float z)` | 56 |  |
| `static implicit operator NativeVec3(Vector3 v)` | 58 |  |
| `static implicit operator Vector3(NativeVec3 v)` | 59 |  |
| `static implicit operator PhysicsVector3(NativeVec3 v)` | 60 |  |
| `float LengthSquared()` | 63 | summary>长度的平方（平方根前的快速比较）。</summary> |

#### `YamaEngine.Physics.NativeQuat`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X` | 70 |  |
| `float Y` | 71 |  |
| `float Z` | 72 |  |
| `float W` | 73 |  |
| `NativeQuat(float x, float y, float z, float w)` | 75 |  |
| `static implicit operator NativeQuat(Quaternion q)` | 77 |  |
| `static implicit operator Quaternion(NativeQuat q)` | 78 |  |

#### `YamaEngine.Physics.NativePhysicsSettings`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxBodies` | 88 |  |
| `int MaxBodyPairs` | 89 |  |
| `int MaxContactConstraints` | 90 |  |
| `int NumBodyMutexes` | 91 |  |
| `int BroadPhaseLayerCount` | 92 |  |
| `int ObjectLayerCount` | 93 |  |
| `NativeVec3 Gravity` | 94 |  |
| `float FixedTimestep` | 95 |  |
| `float Baumgarte;              // Position correction factor (0..1)` | 96 |  |
| `float SpeculativeContactDistance` | 97 |  |
| `float PenetrationSlop` | 98 |  |
| `float LinearCastThreshold;    // Use continuous collision detection above this speed` | 99 |  |
| `float MaxInflightBodyPairs` | 100 |  |
| `byte DeterministicSimulation; // 1 = deterministic, 0 = not` | 101 |  |

#### `YamaEngine.Physics.NativeBodyCreationSettings`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr Shape;                 // Immutable Shape* (from SJ_Shape_Finalize)` | 110 |  |
| `NativeVec3 Position` | 111 |  |
| `NativeQuat Rotation` | 112 |  |
| `float Mass;                   // 0 for static` | 113 |  |
| `NativeVec3 LinearVelocity` | 114 |  |
| `NativeVec3 AngularVelocity` | 115 |  |
| `float Restitution` | 116 |  |
| `float Friction` | 117 |  |
| `float LinearDamping` | 118 |  |
| `float AngularDamping` | 119 |  |
| `float MaxLinearVelocity` | 120 |  |
| `float MaxAngularVelocity` | 121 |  |
| `float GravityFactor;          // 1.0 = full gravity, 0.0 = no gravity` | 122 |  |
| `int MotionType;               // SJ_MotionType` | 123 |  |
| `ushort ObjectLayer;           // Collision layer` | 124 |  |
| `ushort CollisionMask;         // Mask for filtering` | 125 |  |
| `byte IsSensor;                // 1 = trigger/sensor body` | 126 |  |
| `byte AllowSleeping` | 127 |  |
| `byte EnhancedInternalEdgeRemoval` | 128 |  |

#### `YamaEngine.Physics.NativeRaycastResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint BodyId;                  // Jolt BodyID value` | 135 |  |
| `NativeVec3 Position` | 136 |  |
| `NativeVec3 Normal` | 137 |  |
| `float Fraction;               // 0..1 along the ray` | 138 |  |
| `float Distance;               // World-space distance` | 139 |  |
| `byte SubShapeId;              // triangle / face id within compound/mesh` | 140 |  |

#### `YamaEngine.Physics.NativeContactManifold`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint BodyIdA` | 147 |  |
| `uint BodyIdB` | 148 |  |
| `ushort SubShapeIdA` | 149 |  |
| `ushort SubShapeIdB` | 150 |  |
| `NativeVec3 AverageContactPoint` | 151 |  |
| `NativeVec3 AverageNormal;      // Points from B to A` | 152 |  |
| `float PenetrationDepth` | 153 |  |
| `int ContactPointCount` | 154 |  |
| `int BodyIndexB` | 157 | summary>对方（B）刚体索引（由 BodyIdB 派生）。</summary> |
| `NativeContactPoint[]? Points` | 160 | summary>接触点数组（由上层在回调中填充，供 C# 侧读取）。</summary> |

#### `YamaEngine.Physics.NativeContactPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NativeVec3 Position` | 167 |  |
| `NativeVec3 Normal` | 168 |  |
| `float Separation` | 169 |  |

#### `YamaEngine.Physics.NativeGroundState`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte GroundState;              // SJ_GroundState` | 176 |  |
| `NativeVec3 GroundPosition` | 177 |  |
| `NativeVec3 GroundNormal` | 178 |  |
| `float GroundY;                 // Y coordinate of ground at character position` | 179 |  |
| `uint GroundBodyId` | 180 |  |
| `float SlopeCosAngle;           // Cosine of slope angle` | 181 |  |

#### `YamaEngine.Physics.NativeCharacterUpdateSettings`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxSlopeAngle;           // Max walkable slope angle (radians)` | 188 |  |
| `float UpStandHeight;           // Step height that can be climbed` | 189 |  |
| `float DownStandHeight;         // Step height that can be descended` | 190 |  |
| `float StickToFloorDistance;    // Keep character stuck to floor within this distance` | 191 |  |
| `float WalkStairsExtraDistance` | 192 |  |
| `float WalkStairsUpExtraHeight` | 193 |  |
| `NativeVec3 Up;                 // Up direction (usually 0,1,0)` | 194 |  |

#### `YamaEngine.Physics.SJ_MotionQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:202`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Motion quality (discrete vs. continuous collision detection).</summary>

#### `YamaEngine.Physics.SJ_MotionType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:209`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Body motion type.</summary>

#### `YamaEngine.Physics.SJ_Activation`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:217`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Activation mode for body interface operations.</summary>

#### `YamaEngine.Physics.SJ_GroundState`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:225`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Character controller ground state.</summary>

#### `YamaEngine.Physics.SJ_ConstraintType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:234`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Constraint / joint types.</summary>

#### `YamaEngine.Physics.SJ_ValidateResult`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:251`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Validate result returned by the contact listener (collision accept/reject).</summary>

#### `YamaEngine.Physics.PhysicsSystemHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:265`
- 继承/泛型尾缀：`: IEquatable<PhysicsSystemHandle>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Opaque handle to a native Jolt PhysicsSystem.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IntPtr Value` | 267 |  |
| `PhysicsSystemHandle(IntPtr v)` | 268 |  |
| `bool IsNull` | 269 |  |
| `bool IsValid` | 270 |  |
| `bool Equals(PhysicsSystemHandle o)` | 271 |  |
| `override bool Equals(object? obj)` | 272 |  |
| `override int GetHashCode()` | 273 |  |
| `static bool operator ==(PhysicsSystemHandle a, PhysicsSystemHandle b)` | 274 |  |
| `static bool operator !=(PhysicsSystemHandle a, PhysicsSystemHandle b)` | 275 |  |

#### `YamaEngine.Physics.ShapeSettingsHandle`

- 类别：`internal readonly struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:278`
- 继承/泛型尾缀：`: IEquatable<ShapeSettingsHandle>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IntPtr Value` | 280 |  |
| `ShapeSettingsHandle(IntPtr v)` | 281 |  |
| `bool IsNull` | 282 |  |
| `bool Equals(ShapeSettingsHandle o)` | 283 |  |
| `override bool Equals(object? obj)` | 284 |  |
| `override int GetHashCode()` | 285 |  |

#### `YamaEngine.Physics.ShapeHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:289`
- 继承/泛型尾缀：`: IEquatable<ShapeHandle>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Opaque handle to an immutable native Jolt Shape.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IntPtr Value` | 291 |  |
| `ShapeHandle(IntPtr v)` | 292 |  |
| `bool IsNull` | 293 |  |
| `bool Equals(ShapeHandle o)` | 294 |  |
| `override bool Equals(object? obj)` | 295 |  |
| `override int GetHashCode()` | 296 |  |

#### `YamaEngine.Physics.CharacterHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:300`
- 继承/泛型尾缀：`: IEquatable<CharacterHandle>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Opaque handle to a native Jolt character controller.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IntPtr Value` | 302 |  |
| `CharacterHandle(IntPtr v)` | 303 |  |
| `bool IsNull` | 304 |  |
| `bool Equals(CharacterHandle o)` | 305 |  |
| `override bool Equals(object? obj)` | 306 |  |
| `override int GetHashCode()` | 307 |  |

#### `YamaEngine.Physics.JoltNative`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:342`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：92
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern bool SJ_Init(int maxJobs, int maxBarriers, uint tempAllocatorSize)` | 355 |  |
| `static extern void SJ_Shutdown()` | 359 |  |
| `static extern IntPtr SJ_GetVersion()` | 363 |  |
| `static extern PhysicsSystemHandle SJ_PhysicsSystem_Create(in NativePhysicsSettings settings)` | 369 |  |
| `static extern void SJ_PhysicsSystem_Destroy(PhysicsSystemHandle system)` | 373 |  |
| `static extern int SJ_PhysicsSystem_Step(PhysicsSystemHandle system, float deltaTime, int collisionSteps)` | 380 |  |
| `static extern void SJ_PhysicsSystem_SetGravity(PhysicsSystemHandle system, NativeVec3 gravity)` | 384 |  |
| `static extern NativeVec3 SJ_PhysicsSystem_GetGravity(PhysicsSystemHandle system)` | 388 |  |
| `static extern int SJ_PhysicsSystem_GetActiveBodyCount(PhysicsSystemHandle system)` | 392 |  |
| `static extern int SJ_PhysicsSystem_GetBodyCount(PhysicsSystemHandle system)` | 396 |  |
| `static extern void SJ_PhysicsSystem_SetContactListener(` | 400 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Box_Create(NativeVec3 halfExtent)` | 410 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Sphere_Create(float radius)` | 413 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Capsule_Create(float halfHeightOfCylinder, float radius)` | 416 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Cylinder_Create(float halfHeight, float radius)` | 419 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Plane_Create(NativeVec3 normal, float constant)` | 422 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Mesh_Create(` | 429 |  |
| `static extern ShapeSettingsHandle SJ_Shape_Compound_Create()` | 435 |  |
| `static extern int SJ_Compound_AddChild(ShapeSettingsHandle compound, ShapeHandle shape, NativeVec3 pos, NativeQuat rot)` | 441 |  |
| `static extern ShapeHandle SJ_Shape_Finalize(ShapeSettingsHandle settings)` | 448 |  |
| `static extern void SJ_ShapeSettings_Destroy(ShapeSettingsHandle settings)` | 452 |  |
| `static extern void SJ_Shape_Destroy(ShapeHandle shape)` | 456 |  |
| `static extern uint SJ_Body_CreateAndAdd(PhysicsSystemHandle system, in NativeBodyCreationSettings settings)` | 464 |  |
| `static extern void SJ_Body_RemoveAndDestroy(PhysicsSystemHandle system, uint bodyId)` | 468 |  |
| `static extern bool SJ_Body_IsValid(PhysicsSystemHandle system, uint bodyId)` | 473 |  |
| `static extern void SJ_Body_SetPosition(PhysicsSystemHandle system, uint bodyId, NativeVec3 pos, NativeQuat rot, int activation)` | 477 |  |
| `static extern void SJ_Body_GetPosition(PhysicsSystemHandle system, uint bodyId, out NativeVec3 pos, out NativeQuat rot)` | 481 |  |
| `static extern NativeVec3 SJ_Body_GetPositionOnly(PhysicsSystemHandle system, uint bodyId)` | 485 |  |
| `static extern NativeQuat SJ_Body_GetRotation(PhysicsSystemHandle system, uint bodyId)` | 489 |  |
| `static extern void SJ_Body_SetLinearVelocity(PhysicsSystemHandle system, uint bodyId, NativeVec3 vel)` | 493 |  |
| `static extern NativeVec3 SJ_Body_GetLinearVelocity(PhysicsSystemHandle system, uint bodyId)` | 497 |  |
| `static extern void SJ_Body_SetAngularVelocity(PhysicsSystemHandle system, uint bodyId, NativeVec3 vel)` | 501 |  |
| `static extern NativeVec3 SJ_Body_GetAngularVelocity(PhysicsSystemHandle system, uint bodyId)` | 505 |  |
| `static extern void SJ_Body_AddForce(PhysicsSystemHandle system, uint bodyId, NativeVec3 force, int activation)` | 509 |  |
| `static extern void SJ_Body_AddImpulse(PhysicsSystemHandle system, uint bodyId, NativeVec3 impulse, int activation)` | 513 |  |
| `static extern void SJ_Body_AddImpulseAtPosition(PhysicsSystemHandle system, uint bodyId, NativeVec3 impulse, NativeVec3 worldPos, int activation)` | 517 |  |
| `static extern void SJ_Body_AddTorque(PhysicsSystemHandle system, uint bodyId, NativeVec3 torque, int activation)` | 521 |  |
| `static extern void SJ_Body_SetRestitution(PhysicsSystemHandle system, uint bodyId, float restitution)` | 525 |  |
| `static extern void SJ_Body_SetFriction(PhysicsSystemHandle system, uint bodyId, float friction)` | 529 |  |
| `static extern float SJ_Body_GetRestitution(PhysicsSystemHandle system, uint bodyId)` | 533 |  |
| `static extern float SJ_Body_GetFriction(PhysicsSystemHandle system, uint bodyId)` | 537 |  |
| `static extern void SJ_Body_SetMotionType(PhysicsSystemHandle system, uint bodyId, int motionType, int activation)` | 541 |  |
| `static extern int SJ_Body_GetMotionType(PhysicsSystemHandle system, uint bodyId)` | 545 |  |
| `static extern void SJ_Body_SetMotionQuality(PhysicsSystemHandle system, uint bodyId, int quality)` | 549 |  |
| `static extern void SJ_Body_Activate(PhysicsSystemHandle system, uint bodyId)` | 553 |  |
| `static extern void SJ_Body_Deactivate(PhysicsSystemHandle system, uint bodyId)` | 557 |  |
| `static extern bool SJ_Body_IsActive(PhysicsSystemHandle system, uint bodyId)` | 562 |  |
| `static extern void SJ_Body_SetGravityFactor(PhysicsSystemHandle system, uint bodyId, float factor)` | 566 |  |
| `static extern void SJ_Body_SetIsSensor(PhysicsSystemHandle system, uint bodyId, [MarshalAs(UnmanagedType.U1)] bool isSensor)` | 570 |  |
| `static extern void SJ_Body_SetObjectLayer(PhysicsSystemHandle system, uint bodyId, ushort layer, ushort mask)` | 574 |  |
| `static extern void SJ_Body_GetWorldBounds(PhysicsSystemHandle system, uint bodyId, out NativeVec3 min, out NativeVec3 max)` | 578 |  |
| `static extern int SJ_Body_GetUserData(PhysicsSystemHandle system, uint bodyId)` | 584 |  |
| `static extern void SJ_Body_SetUserData(PhysicsSystemHandle system, uint bodyId, int entityId)` | 588 |  |
| `static extern bool SJ_Query_Raycast(` | 597 |  |
| `static extern int SJ_Query_RaycastMulti(` | 610 |  |
| `static extern int SJ_Query_OverlapSphere(` | 624 |  |
| `static extern int SJ_Query_OverlapBox(` | 635 |  |
| `static extern int SJ_Query_OverlapCapsule(` | 646 |  |
| `static extern int SJ_Query_OverlapShape(` | 658 |  |
| `static extern int SJ_Query_CollideShape(` | 673 |  |
| `static extern uint SJ_Constraint_CreateFixed(PhysicsSystemHandle system, uint bodyA, uint bodyB)` | 687 |  |
| `static extern uint SJ_Constraint_CreatePoint(` | 691 |  |
| `static extern uint SJ_Constraint_CreateHinge(` | 697 |  |
| `static extern uint SJ_Constraint_CreateSlider(` | 704 |  |
| `static extern uint SJ_Constraint_CreateDistance(` | 712 |  |
| `static extern void SJ_Constraint_Activate(PhysicsSystemHandle system, uint constraintId)` | 719 |  |
| `static extern void SJ_Constraint_Destroy(PhysicsSystemHandle system, uint constraintId)` | 723 |  |
| `static extern void SJ_Constraint_Hinge_SetLimits(PhysicsSystemHandle system, uint constraintId, float minAngle, float maxAngle)` | 727 |  |
| `static extern void SJ_Constraint_Slider_SetLimits(PhysicsSystemHandle system, uint constraintId, float minLimit, float maxLimit)` | 731 |  |
| `static extern void SJ_Constraint_SetFrequency(PhysicsSystemHandle system, uint constraintId, float frequencyHz)` | 735 |  |
| `static extern void SJ_Constraint_SetDamping(PhysicsSystemHandle system, uint constraintId, float damping)` | 739 |  |
| `static extern void SJ_Constraint_SetMotorState(PhysicsSystemHandle system, uint constraintId, int motorState)` | 743 |  |
| `static extern void SJ_Constraint_SetTargetVelocity(PhysicsSystemHandle system, uint constraintId, float velocity)` | 747 |  |
| `static extern void SJ_Constraint_SetMaxMotorForce(PhysicsSystemHandle system, uint constraintId, float maxForce)` | 751 |  |
| `static extern CharacterHandle SJ_Character_Create(` | 761 |  |
| `static extern void SJ_Character_Destroy(PhysicsSystemHandle system, CharacterHandle character)` | 775 |  |
| `static extern NativeVec3 SJ_Character_Update(` | 782 |  |
| `static extern void SJ_Character_SetPosition(PhysicsSystemHandle system, CharacterHandle character, NativeVec3 position)` | 794 |  |
| `static extern NativeVec3 SJ_Character_GetPosition(PhysicsSystemHandle system, CharacterHandle character)` | 798 |  |
| `static extern NativeQuat SJ_Character_GetRotation(PhysicsSystemHandle system, CharacterHandle character)` | 802 |  |
| `static extern void SJ_Character_SetRotation(PhysicsSystemHandle system, CharacterHandle character, NativeQuat rotation)` | 806 |  |
| `static extern NativeVec3 SJ_Character_GetLinearVelocity(PhysicsSystemHandle system, CharacterHandle character)` | 810 |  |
| `static extern void SJ_Character_SetLinearVelocity(PhysicsSystemHandle system, CharacterHandle character, NativeVec3 velocity)` | 814 |  |
| `static extern byte SJ_Character_GetGroundState(PhysicsSystemHandle system, CharacterHandle character)` | 818 |  |
| `static extern NativeVec3 SJ_Character_GetGroundNormal(PhysicsSystemHandle system, CharacterHandle character)` | 822 |  |
| `static extern NativeVec3 SJ_Character_GetGroundPosition(PhysicsSystemHandle system, CharacterHandle character)` | 826 |  |
| `static extern uint SJ_Character_GetGroundBodyId(PhysicsSystemHandle system, CharacterHandle character)` | 830 |  |
| `static extern void SJ_Character_SetEnhancedInternalEdgeRemoval(PhysicsSystemHandle system, CharacterHandle character, [MarshalAs(UnmanagedType.U1)] bool enabled)` | 834 |  |
| `static extern int SJ_Debug_GetBodyStats(PhysicsSystemHandle system, [Out] uint[] bodyIds, int maxCount)` | 840 |  |
| `static extern void SJ_SmartEdgeFilter_SetBodyThreshold(PhysicsSystemHandle system, uint bodyId, float angleThresholdRadians)` | 846 |  |
| `static extern float SJ_SmartEdgeFilter_GetBodyThreshold(PhysicsSystemHandle system, uint bodyId)` | 850 |  |
| `static extern void SJ_SmartEdgeFilter_Enable(PhysicsSystemHandle system, [MarshalAs(UnmanagedType.U1)] bool enabled)` | 854 |  |

#### `YamaEngine.Physics.JoltBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/JoltPhysicsBridge.cs:867`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Static bootstrap helper for the Jolt native library. Call <see cref="Initialize"/> once / at engine start-up; <see cref="Shutdown"/> at engine tear-down.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsInitialized` | 873 | summary>Whether the native library has been successfully initialised.</summary> |
| `static string? Version` | 876 | summary>The Jolt version string reported by the native library (or null if not loaded).</summary> |
| `static bool Initialize(int maxJobs = 0, uint tempAllocatorSize = 16 * 1024 * 1024)` | 885 | summary> |
| `static void Shutdown()` | 913 | summary>Decrement the init ref-count and shut down Jolt when it reaches zero.</summary> |
| `static ushort[] CreateLayerCollisionMatrix(PhysicsLayerCollisionMatrix? matrix = null)` | 1008 | summary> |
| `static PhysicsSceneManager CreateSceneManager()` | 1016 | summary> |
| `static RaycastSystem CreateRaycastSystem(PhysicsWorld world)` | 1024 | summary> |
| `static CollisionEventSystem CreateCollisionEventSystem(PhysicsWorld world)` | 1033 | summary> |
| `static RigidbodyComponent CreateRigidbodyComponent(PhysicsWorld world, uint bodyId, int entityId)` | 1047 | summary> |
| `static ColliderSystem CreateColliderSystem(PhysicsWorld world)` | 1055 | summary> |
| `static UnityCharacterController CreateCharacterController(` | 1063 | summary> |
| `static UnityCharacterController CreateCharacterController(` | 1072 | summary> |
| `static JointFactory CreateJointFactory(PhysicsSystemHandle system)` | 1083 | summary> |
| `static UnityClothSystemManager CreateClothSystemManager()` | 1091 | summary> |
| `static PhysicsSceneManager CreateDefaultSceneManager(out PhysicsSceneHandle defaultScene)` | 1099 | summary> |

### 源文件 `YamaEngine/Physics/ListAsSpanExtensions.cs`

该文件 29 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.ListAsSpanExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/ListAsSpanExtensions.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / List&lt;T&gt; 的 AsSpan 扩展。把 List 当作 Span 访问（读写直达内部数组）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Span<T> AsSpan<T>(this List<T> list)` | 24 | summary>把 List 直接当作 Span 访问（需确保使用期内不增删元素）。</summary> |

### 源文件 `YamaEngine/Physics/MagnetismSystem.cs`

该文件 946 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.MagneticPole`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>磁极类型。</summary>

#### `YamaEngine.Physics.MagneticSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>磁源类型。</summary>

#### `YamaEngine.Physics.MagneticSource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>磁源。产生磁场的物体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 57 |  |
| `string Name = ""` | 58 |  |
| `MagneticSourceType Type` | 59 |  |
| `Vector3 Position` | 60 |  |
| `Quaternion Orientation = Quaternion.Identity` | 61 |  |
| `float Strength;          // 磁场强度(A/m或自定义单位)` | 62 |  |
| `MagneticPole Pole = MagneticPole.Dipole` | 63 |  |
| `Vector3 DipoleMoment;    // 磁偶极矩(对Dipole类型)` | 64 |  |
| `float Range = float.MaxValue; // 影响范围` | 65 |  |
| `float FalloffPower = 2f;  // 衰减幂(2=平方反比)` | 66 |  |
| `bool IsEnabled = true` | 67 |  |
| `Vector3 FieldDirection = Vector3.UnitY; // 对UniformField` | 68 |  |
| `Vector3 RegionSize = Vector3.One;       // 对FieldRegion` | 69 |  |
| `float Current;           // 电流(对Electromagnet)` | 70 |  |
| `int CoilCount;           // 线圈匝数` | 71 |  |
| `List<MagneticPole> ActivePoles = new(); // 多极磁体` | 72 |  |
| `Vector3 GetFieldAt(Vector3 point)` | 75 | summary>获取某点的磁场强度向量。</summary> |
| `Vector3 GetFieldGradientAt(Vector3 point)` | 156 | summary>获取某点的磁场梯度(用于算磁化力)。</summary> |

#### `YamaEngine.Physics.MagneticBodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>受磁物体类型。</summary>

#### `YamaEngine.Physics.MagneticBody`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>受磁物体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 194 |  |
| `MagneticBodyType Type` | 195 |  |
| `float Mass` | 196 |  |
| `float MagneticSusceptibility;  // 磁化率(铁磁>1000, 顺磁~0.001, 抗磁~-0.001)` | 197 |  |
| `float Volume` | 198 |  |
| `Vector3 PermanentMagneticMoment;   // 永磁体的磁矩` | 199 |  |
| `float Charge;                      // 带电粒子的电荷` | 200 |  |
| `float MagnetizationStrength;       // 磁化强度(被磁化后的磁矩)` | 201 |  |
| `Vector3 CurrentMagneticMoment;     // 当前磁矩(永磁+感应)` | 202 |  |
| `bool IsEnabled = true` | 203 |  |
| `float ForceMultiplier = 1f` | 204 |  |
| `Vector3 LastForce` | 205 |  |
| `Vector3 LastTorque` | 206 |  |
| `float LastFieldStrength` | 207 |  |
| `MagneticBody()` | 209 |  |

#### `YamaEngine.Physics.MagnetismSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:226`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 磁力系统。管理所有磁源和受磁物体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<MagneticSource> Sources` | 243 |  |
| `int BodyCount` | 244 |  |
| `int ActiveSourceCount` | 245 |  |
| `float Time` | 246 |  |
| `float TotalForceApplied` | 247 |  |
| `float TotalTorqueApplied` | 248 |  |
| `bool CacheEnabled` | 250 |  |
| `float CacheCellSize` | 260 |  |
| `MagneticSource AddPointCharge(Vector3 position, float strength, MagneticPole pole, float range = 20f)` | 275 | summary>添加点磁荷磁源。</summary> |
| `MagneticSource AddDipole(Vector3 position, Vector3 moment, float strength, float range = 20f)` | 293 | summary>添加磁偶极子。</summary> |
| `MagneticSource AddUniformField(Vector3 direction, float strength, Vector3 regionCenter, Vector3 regionSize)` | 312 | summary>添加均匀磁场。</summary> |
| `MagneticSource AddElectromagnet(Vector3 position, float current, int coils, float range = 15f)` | 330 | summary>添加电磁铁。</summary> |
| `bool RemoveSource(int sourceId)` | 348 | summary>移除磁源。</summary> |
| `MagneticSource? GetSource(int sourceId)` | 358 | summary>获取磁源。</summary> |
| `void ClearSources()` | 364 | summary>清除所有磁源。</summary> |
| `void RegisterBody(MagneticBody body)` | 375 | summary>注册受磁物体。</summary> |
| `void RegisterFerromagnetic(int bodyId, float mass, float volume, float multiplier = 1f)` | 381 | summary>注册铁磁性物体(简化)。</summary> |
| `void RegisterPermanentMagnet(int bodyId, float mass, Vector3 magneticMoment, float multiplier = 1f)` | 396 | summary>注册永磁体。</summary> |
| `void RegisterChargedParticle(int bodyId, float mass, float charge)` | 411 | summary>注册带电粒子。</summary> |
| `bool UnregisterBody(int bodyId)` | 425 | summary>移除物体。</summary> |
| `MagneticBody? GetBody(int bodyId)` | 431 | summary>获取物体。</summary> |
| `void Update(float dt, Func<int, (Vector3 pos, Quaternion rot, Vector3 vel)> getState,` | 441 | summary>每帧更新。</summary> |
| `Vector3 ComputeFieldAt(Vector3 point)` | 518 | summary>计算某点的总磁场强度。</summary> |
| `float GetFieldStrengthAt(Vector3 point)` | 636 | summary>获取某点的磁场强度。</summary> |
| `Vector3 GetFieldDirectionAt(Vector3 point)` | 642 | summary>获取某点的磁场方向(归一化)。</summary> |
| `Vector3 GetForceBetweenSources(int sourceA, int sourceB)` | 649 | summary>获取两磁源之间的作用力(简化)。</summary> |
| `void SetElectromagnetCurrent(int sourceId, float current)` | 666 | summary>设置电磁铁电流(开关磁力)。</summary> |
| `(MagneticSource north, MagneticSource south) CreateBarMagnet(Vector3 center, Vector3 axis,` | 681 | summary>创建条形磁铁(N极一个点，S极一个点)。</summary> |
| `List<MagneticSource> CreateHorseshoeMagnet(Vector3 center, float size, float strength)` | 693 | summary>创建U形磁铁。</summary> |
| `List<MagneticSource> CreateSolenoid(Vector3 center, Vector3 axis, float length,` | 712 | summary>创建螺线管(简化为多个电磁铁)。</summary> |
| `void GetStats(out int sourceCount, out int bodyCount, out int activeSources,` | 735 |  |
| `void Dispose()` | 745 |  |

#### `YamaEngine.Physics.MagneticFieldLine`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:760`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>磁力线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Points` | 762 |  |
| `float Strength` | 763 |  |

#### `YamaEngine.Physics.MagneticFieldLineGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:767`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>磁力线生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MagneticFieldLineGenerator(MagnetismSystem system)` | 771 |  |
| `MagneticFieldLine TraceFieldLine(Vector3 start, int maxSteps, float stepSize)` | 777 | summary>从某个起点追踪一条磁力线。</summary> |
| `List<MagneticFieldLine> GenerateFieldLines(Vector3 center, float radius, int lineCount,` | 803 | summary>生成多条磁力线。</summary> |

#### `YamaEngine.Physics.ElectromagneticInduction`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:829`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>电磁感应数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 831 |  |
| `float InducedEMF;        // 感应电动势` | 832 |  |
| `Vector3 InducedCurrent;  // 感应电流方向` | 833 |  |
| `float Power;             // 功率` | 834 |  |

#### `YamaEngine.Physics.ElectromagneticInductionCalculator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:838`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>电磁感应计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ElectromagneticInductionCalculator(MagnetismSystem system)` | 843 |  |
| `void Update(int bodyId, Vector3 pos, Vector3 vel, Quaternion rot, Vector3 angVel,` | 849 | summary>更新一个导体的感应电动势。</summary> |
| `ElectromagneticInduction? GetInduction(int bodyId)` | 877 |  |

#### `YamaEngine.Physics.MagneticMaterials`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/MagnetismSystem.cs:888`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>磁性材质预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static MagneticBody Iron` | 890 |  |
| `static MagneticBody Cobalt` | 897 |  |
| `static MagneticBody Nickel` | 904 |  |
| `static MagneticBody Aluminum` | 911 |  |
| `static MagneticBody Copper` | 918 |  |
| `static MagneticBody Gold` | 925 |  |
| `static MagneticBody Water` | 932 |  |
| `static MagneticBody Superconductor` | 939 |  |

### 源文件 `YamaEngine/Physics/NarrowphaseSystem.cs`

该文件 1246 行；下列 5 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.ManifoldPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/NarrowphaseSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 窄相位输出的单个接触点信息(还没组装成ContactPoint)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Point;        // 世界系接触点` | 30 |  |
| `Vector3 Normal;       // 从A指向B` | 31 |  |
| `float Penetration;    // 正值表示穿透` | 32 |  |

#### `YamaEngine.Physics.NarrowphaseContactManifold`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/NarrowphaseSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 接触流形。一次碰撞可能产生1~4个接触点(2D是1~2个)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 40 |  |
| `int BodyB` | 41 |  |
| `Vector3 Normal;       // 从A指向B` | 42 |  |
| `float Penetration;    // 最大穿透` | 43 |  |
| `int PointCount` | 44 |  |
| `ManifoldPoint Point0` | 45 |  |
| `ManifoldPoint Point1` | 46 |  |
| `ManifoldPoint Point2` | 47 |  |
| `ManifoldPoint Point3` | 48 |  |
| `bool Valid` | 49 |  |
| `void AddPoint(Vector3 p, Vector3 n, float pen)` | 51 |  |

#### `YamaEngine.Physics.ISupportShape`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/NarrowphaseSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 支持映射(Support Mapping)的抽象。GJK/EPA需要形状提供这个。 / 给定方向d，返回形状上沿d方向最远的点。

#### `YamaEngine.Physics.NarrowphaseSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/NarrowphaseSystem.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 窄相位系统主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void GenerateContacts(List<BodySlot> bodies, List<CandidatePair> pairs,` | 98 | summary> |
| `bool GJKEPA(ISupportShape shapeA, ISupportShape shapeB, ref NarrowphaseContactManifold m)` | 538 | summary> |
| `bool GJKIntersect(ISupportShape a, ISupportShape b, out Vector3 closest)` | 574 | summary> |
| `Vector3[] Vertices = new Vector3[4]` | 634 |  |
| `int Count` | 635 |  |
| `void AddVertex(Vector3 v)` | 638 |  |
| `bool ContainsOrigin()` | 652 |  |
| `Vector3 ClosestPointToOrigin()` | 678 |  |
| `bool Update(ref Vector3 dir)` | 696 | summary> |
| `Vector3 A, B, C` | 822 |  |
| `Vector3 Normal` | 823 |  |
| `float Dist` | 824 |  |
| `bool EPA(ISupportShape a, ISupportShape b, Vector3 initial,` | 827 |  |
| `bool TestSphereSphere(Vector3 posA, float rA, Vector3 posB, float rB,` | 1163 |  |
| `bool TestGJK(ISupportShape a, ISupportShape b, out Vector3 normal, out float pen)` | 1175 |  |

#### `YamaEngine.Physics.TriangleShape`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Physics/NarrowphaseSystem.cs:1189`
- 继承/泛型尾缀：`: Shape`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TriangleShape(Vector3 a, Vector3 b, Vector3 c)` | 1193 |  |
| `override ShapeType Type` | 1198 |  |
| `override AABBShape ComputeAABB(PhysicsTransform transform)` | 1200 |  |
| `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | 1207 |  |
| `override float ComputeVolume()` | 1213 |  |
| `override ISupportShape GetSupportShape(Vector3 pos, Quaternion rot)` | 1215 |  |
| `TriangleSupport(Vector3 a, Vector3 b, Vector3 c, Vector3 pos, Quaternion rot)` | 1224 |  |
| `Vector3 GetSupport(Vector3 dir)` | 1229 |  |
| `Vector3 GetCenter()` | 1240 |  |

### 源文件 `YamaEngine/Physics/PBDSolver.cs`

该文件 598 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.PBDParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>PBD粒子 —— 位置、预测位置、速度、逆质量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 36 |  |
| `Vector3 PredictedPosition` | 37 |  |
| `Vector3 Velocity` | 38 |  |
| `Vector3 ForceAccumulator` | 39 |  |
| `float InverseMass` | 40 |  |
| `float Radius` | 41 |  |
| `bool Pinned` | 42 |  |
| `readonly float Mass` | 44 |  |
| `PBDParticle(Vector3 position, float mass, float radius = 0.05f)` | 46 |  |

#### `YamaEngine.Physics.PBDConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>约束类型枚举。</summary>

#### `YamaEngine.Physics.IPBDConstraint`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / PBD约束接口。每个约束实现 Project 方法, 在高斯-赛德尔迭代中被调用。 / /summary>

#### `YamaEngine.Physics.DistancePBDConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:86`
- 继承/泛型尾缀：`: IPBDConstraint`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 距离约束: 保持两个粒子之间的距离为 restLength。 / C = \|x_i - x_j\| - restLength = 0

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IndexA` | 88 |  |
| `int IndexB` | 89 |  |
| `float RestLength` | 90 |  |
| `float Stiffness` | 91 |  |
| `PBDConstraintType Type` | 92 |  |
| `DistancePBDConstraint(int a, int b, float restLength, float stiffness = 1.0f)` | 94 |  |
| `void Project(PBDParticle[] particles, float stiffnessScale)` | 102 |  |

#### `YamaEngine.Physics.CollisionPBDConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:129`
- 继承/泛型尾缀：`: IPBDConstraint`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞约束: 粒子之间或粒子与静态边界的非穿透约束。 / C = (r_i + r_j) - \|x_i - x_j\| >= 0

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IndexA` | 131 |  |
| `int IndexB` | 132 |  |
| `float SumRadius` | 133 |  |
| `float Stiffness` | 134 |  |
| `PBDConstraintType Type` | 135 |  |
| `CollisionPBDConstraint(int a, int b, float sumRadius, float stiffness = 1.0f)` | 137 |  |
| `void Project(PBDParticle[] particles, float stiffnessScale)` | 145 |  |

#### `YamaEngine.Physics.VolumePBDConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:182`
- 继承/泛型尾缀：`: IPBDConstraint`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 体积约束: 保持一组粒子围成的四面体体积不变 (用于不可压缩软体/流体)。 / C = V - V_rest,  V = (1/6) * \|((x1-x0) x (x2-x0)) . (x3-x0)\|

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int I0, I1, I2, I3` | 184 |  |
| `float RestVolume` | 185 |  |
| `float Stiffness` | 186 |  |
| `PBDConstraintType Type` | 187 |  |
| `VolumePBDConstraint(int i0, int i1, int i2, int i3, float restVolume, float stiffness = 1.0f)` | 189 |  |
| `void Project(PBDParticle[] particles, float stiffnessScale)` | 196 |  |

#### `YamaEngine.Physics.ShapeMatchingPBDConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:249`
- 继承/泛型尾缀：`: IPBDConstraint`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 形状匹配约束 (Müller et al. 2005): 将变形后的粒子群旋转/平移回原始形状。 / 适用于刚体PBD和可变形体恢复形状。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] Indices` | 251 |  |
| `Vector3[] RestPositions;  // 相对质心的静止位置` | 252 |  |
| `float RestVolume` | 253 |  |
| `float Stiffness` | 254 |  |
| `float Beta; // 体积保持系数 (0=刚体, 1=完全可塑)` | 255 |  |
| `PBDConstraintType Type` | 256 |  |
| `ShapeMatchingPBDConstraint(int[] indices, Vector3[] restPositions, float stiffness = 1.0f, float beta = 0f)` | 258 |  |
| `void Project(PBDParticle[] particles, float stiffnessScale)` | 269 |  |

#### `YamaEngine.Physics.PBDSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PBDSolver.cs:402`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / PBD求解器 —— 管理粒子集和约束集, 执行PBD积分循环。 / 支持子步进(Sub-stepping)提高稳定性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Iterations` | 408 | summary>求解器迭代次数 (高斯-赛德尔)。</summary> |
| `int SubSteps` | 411 | summary>子步数 (将一个物理步分成 subSteps 个小步)。</summary> |
| `float VelocityDamping` | 414 | summary>速度阻尼 (0~1, 每步速度乘以此系数)。</summary> |
| `Vector3 Gravity` | 417 | summary>重力加速度。</summary> |
| `int ParticleCount` | 420 | summary>粒子数量。</summary> |
| `int ConstraintCount` | 423 | summary>约束数量。</summary> |
| `PBDParticle[] Particles` | 426 | summary>粒子数组引用 (外部可读取, 修改需通过接口)。</summary> |
| `void SetParticles(PBDParticle[] particles)` | 429 | summary>初始化粒子数组。</summary> |
| `void AddConstraint(IPBDConstraint constraint)` | 435 | summary>添加约束。</summary> |
| `void ClearConstraints()` | 442 | summary>清空所有约束。</summary> |
| `void PinParticle(int index)` | 445 | summary>钉住粒子 (设置逆质量为0)。</summary> |
| `void UnpinParticle(int index, float mass)` | 455 | summary>解除钉住 (恢复原始逆质量)。</summary> |
| `void ApplyForce(int index, Vector3 force)` | 465 | summary>对外力求和 (重力等)。</summary> |
| `void Step(float deltaTime)` | 474 | summary> |
| `DistancePBDConstraint AddDistanceConstraint(int a, int b, float restLength, float stiffness = 1f)` | 539 | summary>在指定位置创建并添加距离约束。</summary> |
| `void AddCollisionConstraint(int a, int b, float sumRadius, float stiffness = 1f)` | 547 | summary>添加碰撞约束。</summary> |
| `void AddVolumeConstraint(int i0, int i1, int i2, int i3, float restVolume, float stiffness = 1f)` | 553 | summary>添加体积约束。</summary> |
| `int GenerateCollisionConstraints()` | 562 | summary> |
| `Vector3[] GetPositions()` | 583 | summary>获取粒子位置数组 (用于渲染)。</summary> |
| `void ResetVelocities()` | 592 | summary>重置所有粒子速度。</summary> |

### 源文件 `YamaEngine/Physics/ParticlePhysicsSystem.cs`

该文件 1466 行；下列 15 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.ParticleType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>粒子类型。</summary>

#### `YamaEngine.Physics.ParticleBehavior`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>粒子物理行为。</summary>

#### `YamaEngine.Physics.ParticleSystemConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子系统配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxParticles` | 82 |  |
| `Vector3 Gravity` | 83 |  |
| `float GlobalDamping` | 84 |  |
| `float AirDensity` | 85 |  |
| `bool EnableCollision` | 86 |  |
| `bool EnableSelfCollision` | 87 |  |
| `float CollisionRadius` | 88 |  |
| `int SpatialGridCellSize` | 89 |  |
| `bool EnableSleeping` | 90 |  |
| `float SleepVelocity` | 91 |  |
| `float SleepTime` | 92 |  |
| `bool EnableLOD` | 93 |  |
| `float LODDistance1` | 94 |  |
| `float LODDistance2` | 95 |  |
| `float MaxLifetime` | 96 |  |
| `bool EnableWind` | 97 |  |
| `float WindMultiplier` | 98 |  |
| `bool EnableBouncing` | 99 |  |
| `float DefaultRestitution` | 100 |  |
| `float DefaultFriction` | 101 |  |
| `static ParticleSystemConfig Default` | 103 |  |

#### `YamaEngine.Physics.ParticleEmitterConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子发射器配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 133 |  |
| `Vector3 Direction = Vector3.UnitY` | 134 |  |
| `float EmitRate = 10f;            // 每秒发射数` | 135 |  |
| `float EmitSpeed = 5f` | 136 |  |
| `float SpeedVariance = 1f` | 137 |  |
| `float ConeAngle = 0.3f;          // 发射锥角(弧度)` | 138 |  |
| `float Lifetime = 3f` | 139 |  |
| `float LifetimeVariance = 0.5f` | 140 |  |
| `float Mass = 0.001f` | 141 |  |
| `float MassVariance = 0.0001f` | 142 |  |
| `float StartSize = 0.05f` | 143 |  |
| `float EndSize = 0.01f` | 144 |  |
| `Vector3 StartColor = new(1f, 0.8f, 0.2f)` | 145 |  |
| `Vector3 EndColor = new(0.5f, 0.1f, 0f)` | 146 |  |
| `float Drag = 0.5f` | 147 |  |
| `ParticleType Type = ParticleType.Spark` | 148 |  |
| `ParticleBehavior Behavior = ParticleBehavior.Standard` | 149 |  |
| `float Restitution = 0.3f` | 150 |  |
| `float Friction = 0.5f` | 151 |  |
| `int MaxEmit = -1;                // 最大发射数(-1无限)` | 152 |  |
| `bool IsLooping = true` | 153 |  |
| `float BurstCount;                // 一次性发射数量(0=持续发射)` | 154 |  |
| `Vector3 InheritVelocity;          // 继承发射器速度` | 155 |  |
| `bool EmitOnStart = true` | 156 |  |
| `ParticleEmitterConfig()` | 158 |  |

#### `YamaEngine.Physics.ParticleContact`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子接触信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleIndex` | 169 |  |
| `Vector3 Point` | 170 |  |
| `Vector3 Normal` | 171 |  |
| `float Penetration` | 172 |  |
| `int OtherEntityId` | 173 |  |
| `float Restitution` | 174 |  |
| `float Friction` | 175 |  |

#### `YamaEngine.Physics.IParticleWorldQuery`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子碰撞世界查询。 / /summary>

#### `YamaEngine.Physics.ParticleData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子数据(SoA布局，cache友好)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 192 |  |
| `int Capacity` | 193 |  |
| `Vector3[] Positions` | 196 |  |
| `Vector3[] Velocities` | 197 |  |
| `Vector3[] Forces` | 198 |  |
| `float[] Masses` | 199 |  |
| `float[] InverseMasses` | 200 |  |
| `float[] Lifetimes` | 201 |  |
| `float[] MaxLifetimes` | 202 |  |
| `float[] Sizes` | 203 |  |
| `Vector3[] Colors` | 204 |  |
| `ParticleType[] Types` | 205 |  |
| `ParticleBehavior[] Behaviors` | 206 |  |
| `int[] CollisionGroups` | 207 |  |
| `float[] Restitutions` | 208 |  |
| `float[] Frictions` | 209 |  |
| `bool[] IsActive` | 210 |  |
| `bool[] IsSleeping` | 211 |  |
| `float[] SleepTimers` | 212 |  |
| `float[] Charges` | 213 |  |
| `int[] LODLevels` | 214 |  |
| `ParticleData(int capacity)` | 219 |  |
| `int Allocate()` | 247 | summary>分配一个粒子索引。</summary> |
| `void Free(int idx)` | 259 | summary>释放一个粒子。</summary> |
| `List<int> GetActiveIndices()` | 269 | summary>获取活跃粒子索引列表。</summary> |
| `int ActiveCount` | 280 |  |

#### `YamaEngine.Physics.ParticleEmitter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子发射器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 288 |  |
| `string Name = ""` | 289 |  |
| `ParticleEmitterConfig Config` | 290 |  |
| `float EmitAccumulator` | 291 |  |
| `int EmittedCount` | 292 |  |
| `bool IsEnabled = true` | 293 |  |
| `float ElapsedTime` | 294 |  |
| `Vector3 CurrentPosition` | 295 |  |
| `Vector3 CurrentVelocity` | 296 |  |
| `Quaternion CurrentRotation = Quaternion.Identity` | 297 |  |
| `bool IsFinished` | 299 |  |
| `void UpdatePosition(Vector3 pos, Vector3 vel, Quaternion rot)` | 301 |  |
| `void Emit(float dt, ParticleData data, List<int> emittedIndices)` | 309 | summary>尝试发射粒子，返回发射的索引列表。</summary> |

#### `YamaEngine.Physics.ParticleSpatialGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 空间网格。用于粒子-粒子碰撞检测。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CellCount` | 421 |  |
| `float CellSize` | 422 |  |
| `ParticleSpatialGrid(float cellSize)` | 432 |  |
| `void Clear()` | 437 |  |
| `void Insert(int particleIndex, Vector3 position)` | 442 |  |
| `void Query(Vector3 position, float radius, List<int> results)` | 454 | summary>查询某点附近的粒子。</summary> |
| `void QueryNeighbors(Vector3 position, List<int> results)` | 477 | summary>查询某点所在单元格及邻居的粒子。</summary> |

#### `YamaEngine.Physics.ParticlePhysicsSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:508`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子物理系统。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleData Data` | 530 |  |
| `ParticleSystemConfig Config` | 531 |  |
| `IReadOnlyList<ParticleEmitter> Emitters` | 536 |  |
| `int ActiveCount` | 537 |  |
| `int MaxActiveParticles` | 538 |  |
| `float Time` | 539 |  |
| `Vector3 WindVelocity` | 540 |  |
| `float LastStepTimeMs` | 545 |  |
| `int CollisionChecks` | 546 |  |
| `int CollisionsFound` | 547 |  |
| `ParticlePhysicsSystem() : this(ParticleSystemConfig.Default)` | 549 |  |
| `ParticlePhysicsSystem(ParticleSystemConfig config)` | 551 |  |
| `void BindWorld(IParticleWorldQuery world)` | 558 |  |
| `ParticleEmitter AddEmitter(ParticleEmitterConfig config)` | 567 |  |
| `bool RemoveEmitter(int emitterId)` | 579 |  |
| `ParticleEmitter? GetEmitter(int emitterId)` | 587 |  |
| `void ClearEmitters()` | 592 |  |
| `int AddParticle(Vector3 position, Vector3 velocity, float mass, float lifetime,` | 602 | summary>手动添加一个粒子。</summary> |
| `void EmitBurst(Vector3 center, int count, float speed, float lifetime,` | 629 | summary>批量发射(爆炸)。</summary> |
| `void RemoveParticle(int idx)` | 641 | summary>移除粒子。</summary> |
| `void ClearParticles()` | 647 | summary>清除所有粒子。</summary> |
| `void Update(float dt)` | 660 |  |
| `List<int> GetParticlesInRadius(Vector3 center, float radius)` | 1028 | summary>获取某半径内的所有粒子。</summary> |
| `void ApplyExplosion(Vector3 center, float radius, float force, float damageRadius = 0f)` | 1042 | summary>对附近粒子施加冲量(爆炸)。</summary> |
| `void ApplyForceToAll(Vector3 force)` | 1064 | summary>对所有粒子施加力。</summary> |
| `void ApplyImpulse(int particleIndex, Vector3 impulse)` | 1074 | summary>对某个粒子施加冲量。</summary> |
| `void GetRenderData(List<(Vector3 pos, Vector3 color, float size, ParticleType type)> output)` | 1083 | summary>获取粒子数据(用于渲染)。</summary> |
| `void GetStats(out int activeCount, out int maxActive, out float stepTime,` | 1097 |  |
| `void Dispose()` | 1119 |  |

#### `YamaEngine.Physics.ParticleEffectPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:1136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>粒子特效预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ParticleEmitterConfig Explosion` | 1139 | summary>爆炸特效。</summary> |
| `static ParticleEmitterConfig Sparks` | 1162 | summary>火花特效。</summary> |
| `static ParticleEmitterConfig Smoke` | 1184 | summary>烟雾特效。</summary> |
| `static ParticleEmitterConfig Fire` | 1206 | summary>火焰特效。</summary> |
| `static ParticleEmitterConfig Rain` | 1228 | summary>雨水。</summary> |
| `static ParticleEmitterConfig Snow` | 1251 | summary>雪花。</summary> |
| `static ParticleEmitterConfig Splash` | 1274 | summary>水花。</summary> |
| `static ParticleEmitterConfig Dust` | 1298 | summary>灰尘。</summary> |

#### `YamaEngine.Physics.ParticleGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:1327`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子组。把多个粒子分组，方便批量操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 1329 |  |
| `string Name = ""` | 1330 |  |
| `HashSet<int> ParticleIndices = new()` | 1331 |  |
| `Vector3 GroupVelocity` | 1332 |  |
| `bool IsEnabled = true` | 1333 |  |

#### `YamaEngine.Physics.ParticleGroupManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:1339`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 粒子组管理器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleGroupManager(ParticlePhysicsSystem system)` | 1345 |  |
| `int CreateGroup(string name)` | 1350 |  |
| `bool AddToGroup(int groupId, int particleIndex)` | 1357 |  |
| `bool RemoveFromGroup(int groupId, int particleIndex)` | 1364 |  |
| `void ApplyForceToGroup(int groupId, Vector3 force)` | 1370 |  |
| `void SetGroupVelocity(int groupId, Vector3 velocity)` | 1379 |  |
| `bool RemoveGroup(int groupId)` | 1389 |  |

#### `YamaEngine.Physics.ParticleConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:1400`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>粒子约束。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleA` | 1402 |  |
| `int ParticleB` | 1403 |  |
| `float RestLength` | 1404 |  |
| `float Stiffness` | 1405 |  |
| `float Damping` | 1406 |  |
| `bool IsEnabled` | 1407 |  |

#### `YamaEngine.Physics.ParticleConstraintSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ParticlePhysicsSystem.cs:1411`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>粒子约束系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 1416 |  |
| `ParticleConstraintSystem(ParticleData data)` | 1418 |  |
| `void AddConstraint(int a, int b, float restLength, float stiffness = 1f, float damping = 0.1f)` | 1423 |  |
| `void Clear()` | 1436 |  |
| `void Solve(float dt)` | 1441 |  |

### 源文件 `YamaEngine/Physics/PhysXIntegration.cs`

该文件 497 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.PhysXNative`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>PhysX 5 原生 API P/Invoke 声明（最小子集）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint PX_PHYSICS_VERSION = 0x00050000` | 28 | summary>PhysX 版本号（5.0）。</summary> |
| `const uint PxActorTypeFlagRigidDynamic = 1 << 1` | 118 |  |
| `const uint PxActorTypeFlagRigidStatic = 1 << 2` | 119 |  |
| `const uint PxForceModeForce = 0` | 120 |  |
| `const uint PxForceModeImpulse = 1` | 121 |  |
| `const uint PxForceModeVelocityChange = 2` | 122 |  |
| `const uint PxForceModeAcceleration = 3` | 123 |  |
| `const uint PxShapeFlagSimulationShape = 1 << 0` | 124 |  |
| `const uint PxShapeFlagSceneQueryShape = 1 << 1` | 125 |  |
| `const uint PxShapeFlagTriggerShape = 1 << 2` | 126 |  |
| `const uint PxRigidBodyFlagKinematic = 1 << 0` | 127 |  |
| `const uint PxHitFlagPosition = 1 << 0` | 128 |  |
| `const uint PxHitFlagNormal = 1 << 1` | 129 |  |
| `const uint PxHitFlagDistance = 1 << 2` | 130 |  |
| `const uint PxHitFlagDefault = PxHitFlagPosition \| PxHitFlagNormal \| PxHitFlagDistance` | 131 |  |

#### `YamaEngine.Physics.FilterData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:134`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.QueryFilterData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.RaycastHit`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 138 |  |
| `Vector3 Normal` | 139 |  |
| `float Distance` | 140 |  |
| `float U, V` | 141 |  |
| `uint FaceIndex` | 142 |  |
| `IntPtr Actor` | 143 |  |
| `IntPtr Shape` | 144 |  |
| `uint Flags` | 145 |  |

#### `YamaEngine.Physics.PhysXForceMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.ContactEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.PhysXWorld`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:162`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：49
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>PhysX 5 物理世界 —— 与 PhysicsWorldReal API 兼容的封装层</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 184 |  |
| `float FixedTimestep` | 185 |  |
| `int VelocityIterations` | 186 |  |
| `int PositionIterations` | 187 |  |
| `int MaxSubSteps` | 188 |  |
| `bool EnableCCD` | 189 |  |
| `bool IsPaused` | 190 |  |
| `int BodyCount` | 193 |  |
| `int StaticBodyCount` | 194 |  |
| `bool IsInitialized` | 195 |  |
| `event Action<int, int>? OnCollisionEnter` | 197 |  |
| `event Action<int, int>? OnCollisionStay` | 198 |  |
| `event Action<int, int>? OnCollisionExit` | 199 |  |
| `event Action<int, int>? OnTriggerEnter` | 200 |  |
| `event Action<int, int>? OnTriggerExit` | 201 |  |
| `void Initialize()` | 204 |  |
| `IntPtr CreateMaterial(float staticFriction, float dynamicFriction, float restitution)` | 240 |  |
| `IntPtr GetDefaultMaterial()` | 247 |  |
| `IntPtr CreateDynamicBody(Vector3 position, Quaternion rotation, float mass, IntPtr shape, bool isKinematic = false)` | 250 |  |
| `IntPtr CreateStaticBody(Vector3 position, Quaternion rotation, IntPtr shape)` | 265 |  |
| `IntPtr CreateSphereShape(float radius, IntPtr? material = null)` | 280 |  |
| `IntPtr CreateBoxShape(Vector3 halfExtents, IntPtr? material = null)` | 289 |  |
| `IntPtr CreateCapsuleShape(float radius, float halfHeight, IntPtr? material = null)` | 298 |  |
| `IntPtr CreateTriggerShape(IntPtr geometry, IntPtr? material = null)` | 307 |  |
| `void BindEntity(int entityId, IntPtr actor)` | 316 |  |
| `IntPtr GetActorForEntity(int entityId)` | 322 |  |
| `int GetEntityForActor(IntPtr actor)` | 323 |  |
| `void RemoveEntityBinding(int entityId)` | 325 |  |
| `void Step(float deltaTime)` | 335 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, out RaycastHit hit)` | 382 |  |
| `void SetActorPosition(IntPtr actor, Vector3 position)` | 391 |  |
| `void SetActorRotation(IntPtr actor, Quaternion rotation)` | 397 |  |
| `Vector3 GetActorPosition(IntPtr actor)` | 404 |  |
| `void SetLinearVelocity(IntPtr actor, Vector3 velocity)` | 411 |  |
| `void GetLinearVelocity(IntPtr actor, out Vector3 velocity)` | 412 |  |
| `void SetAngularVelocity(IntPtr actor, Vector3 velocity)` | 413 |  |
| `void AddForce(IntPtr actor, Vector3 force, PhysXForceMode mode = PhysXForceMode.Force)` | 414 |  |
| `void AddTorque(IntPtr actor, Vector3 torque, PhysXForceMode mode = PhysXForceMode.Force)` | 415 |  |
| `void SetMass(IntPtr actor, float mass)` | 416 |  |
| `float GetMass(IntPtr actor)` | 417 |  |
| `void SetLinearDamping(IntPtr actor, float damping)` | 418 |  |
| `void SetAngularDamping(IntPtr actor, float damping)` | 419 |  |
| `bool IsSleeping(IntPtr actor)` | 420 |  |
| `void WakeUp(IntPtr actor)` | 421 |  |
| `void PutToSleep(IntPtr actor)` | 422 |  |
| `void DestroyActor(IntPtr actor)` | 425 |  |
| `void DestroyShape(IntPtr shape)` | 434 |  |
| `void Clear()` | 442 |  |
| `void Dispose()` | 452 |  |

#### `YamaEngine.Physics.PhysXPhysicsSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysXIntegration.cs:466`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>PhysX 物理系统管理器 —— 与现有 PhysicsSystem 接口兼容</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysXPhysicsSystem Instance` | 468 |  |
| `PhysXWorld World` | 469 |  |
| `bool IsRunning` | 470 |  |
| `void Initialize()` | 472 |  |
| `void Update(float deltaTime)` | 478 |  |
| `void Shutdown()` | 484 |  |
| `void SetGravity(Vector3 gravity)` | 490 |  |
| `Vector3 GetGravity()` | 491 |  |
| `void Pause()` | 492 |  |
| `void Resume()` | 493 |  |
| `int GetBodyCount()` | 494 |  |
| `int GetStaticBodyCount()` | 495 |  |

### 源文件 `YamaEngine/Physics/PhysicsDebugger.cs`

该文件 2572 行；下列 24 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Numerics`, `System.Text`

#### `YamaEngine.Physics.DebugPrimitiveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:30`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试绘制图元类型。</summary>

#### `YamaEngine.Physics.DebugRenderLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:45`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试绘制通道(分层)。</summary>

#### `YamaEngine.Physics.DebugColors`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试绘制颜色(预定义)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly Vector4 White = new(1, 1, 1, 1)` | 74 |  |
| `static readonly Vector4 Black = new(0, 0, 0, 1)` | 75 |  |
| `static readonly Vector4 Red = new(1, 0, 0, 1)` | 76 |  |
| `static readonly Vector4 Green = new(0, 1, 0, 1)` | 77 |  |
| `static readonly Vector4 Blue = new(0, 0.4f, 1, 1)` | 78 |  |
| `static readonly Vector4 Yellow = new(1, 1, 0, 1)` | 79 |  |
| `static readonly Vector4 Cyan = new(0, 1, 1, 1)` | 80 |  |
| `static readonly Vector4 Magenta = new(1, 0, 1, 1)` | 81 |  |
| `static readonly Vector4 Orange = new(1, 0.5f, 0, 1)` | 82 |  |
| `static readonly Vector4 Purple = new(0.6f, 0, 0.8f, 1)` | 83 |  |
| `static readonly Vector4 Gray = new(0.5f, 0.5f, 0.5f, 1)` | 84 |  |
| `static readonly Vector4 DarkGray = new(0.25f, 0.25f, 0.25f, 1)` | 85 |  |
| `static readonly Vector4 LightGray = new(0.75f, 0.75f, 0.75f, 1)` | 86 |  |
| `static readonly Vector4 Brown = new(0.5f, 0.3f, 0.1f, 1)` | 87 |  |
| `static readonly Vector4 Pink = new(1, 0.5f, 0.7f, 1)` | 88 |  |
| `static readonly Vector4 Lime = new(0.5f, 1, 0, 1)` | 89 |  |
| `static readonly Vector4 Teal = new(0, 0.5f, 0.5f, 1)` | 90 |  |
| `static readonly Vector4 Navy = new(0, 0, 0.5f, 1)` | 91 |  |
| `static readonly Vector4 Maroon = new(0.5f, 0, 0, 1)` | 92 |  |
| `static readonly Vector4 Olive = new(0.5f, 0.5f, 0, 1)` | 93 |  |
| `static Vector4 ForBodyState(BodyDebugState state)` | 96 | summary>根据状态/类型返回对应颜色。</summary> |
| `static Vector4 ForCollisionSeverity(CollisionSeverity severity)` | 111 | summary>根据碰撞响应类型返回颜色。</summary> |

#### `YamaEngine.Physics.BodyDebugState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体的调试状态。</summary>

#### `YamaEngine.Physics.CollisionSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞严重程度。</summary>

#### `YamaEngine.Physics.DebugVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试绘制顶点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 150 |  |
| `Vector4 Color` | 151 |  |
| `Vector2 UV` | 152 |  |

#### `YamaEngine.Physics.DebugPrimitive`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>单个调试绘制图元。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DebugPrimitiveType Type` | 158 |  |
| `DebugRenderLayer Layer` | 159 |  |
| `DebugVertex V0` | 160 |  |
| `DebugVertex V1` | 161 |  |
| `DebugVertex V2` | 162 |  |
| `float Size;          // 线宽/点大小` | 163 |  |
| `float DepthBias;     // 用来避免Z-fighting` | 164 |  |
| `bool DepthTest;      // 是否做深度测试` | 165 |  |
| `int UserData;        // 关联的body/constraint id` | 166 |  |
| `double Timestamp;    // 创建时间(用于超时清理)` | 167 |  |

#### `YamaEngine.Physics.DebugText`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试文本元素。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position;        // 世界坐标(nullptr表示屏幕坐标)` | 173 |  |
| `Vector2 ScreenPos;       // 屏幕坐标(像素)` | 174 |  |
| `string Text` | 175 |  |
| `Vector4 Color` | 176 |  |
| `float Size` | 177 |  |
| `DebugRenderLayer Layer` | 178 |  |
| `bool WorldSpace;         // true=3D世界空间, false=屏幕空间` | 179 |  |
| `double Timestamp` | 180 |  |
| `float Lifetime;          // 存活时间(秒)` | 181 |  |

#### `YamaEngine.Physics.DebugDrawConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：91
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enable = true` | 189 | summary>总开关。关掉之后啥都不画。</summary> |
| `bool ShowAABBs = false` | 192 |  |
| `bool ShowShapes = true` | 193 |  |
| `bool ShowContacts = true` | 194 |  |
| `bool ShowContactNormals = true` | 195 |  |
| `bool ShowContactImpulses = false` | 196 |  |
| `bool ShowConstraints = false` | 197 |  |
| `bool ShowConstraintLimits = false` | 198 |  |
| `bool ShowVelocities = false` | 199 |  |
| `bool ShowAngularVelocities = false` | 200 |  |
| `bool ShowForces = false` | 201 |  |
| `bool ShowTorques = false` | 202 |  |
| `bool ShowIslands = false` | 203 |  |
| `bool ShowSleepingBodies = true` | 204 |  |
| `bool ShowActiveBodies = true` | 205 |  |
| `bool ShowCenterOfMass = false` | 206 |  |
| `bool ShowInertiaAxes = false` | 207 |  |
| `bool ShowBodyInfo = false` | 208 |  |
| `bool ShowStats = true` | 209 |  |
| `bool ShowRaycasts = false` | 210 |  |
| `bool ShowOverlaps = false` | 211 |  |
| `bool ShowSweptShapes = false` | 212 |  |
| `bool ShowBroadphasePairs = false` | 213 |  |
| `bool ShowNormals = false` | 214 |  |
| `bool ShowGrid = false` | 215 |  |
| `bool ShowAxes = true` | 216 |  |
| `bool ShowWarnings = true` | 217 |  |
| `Vector4 AABBColor = DebugColors.Lime` | 220 |  |
| `Vector4 ShapeColor = DebugColors.White` | 221 |  |
| `Vector4 ShapeColorSleeping = DebugColors.Blue` | 222 |  |
| `Vector4 ShapeColorKinematic = DebugColors.Green` | 223 |  |
| `Vector4 ShapeColorStatic = DebugColors.Gray` | 224 |  |
| `Vector4 ShapeColorTrigger = DebugColors.Yellow` | 225 |  |
| `Vector4 ShapeColorSelected = DebugColors.Magenta` | 226 |  |
| `Vector4 ContactColor = DebugColors.Red` | 227 |  |
| `Vector4 ContactNormalColor = DebugColors.Cyan` | 228 |  |
| `Vector4 ConstraintColor = DebugColors.Yellow` | 229 |  |
| `Vector4 VelocityColor = DebugColors.Green` | 230 |  |
| `Vector4 AngularVelocityColor = DebugColors.Cyan` | 231 |  |
| `Vector4 ForceColor = DebugColors.Orange` | 232 |  |
| `Vector4 TorqueColor = DebugColors.Purple` | 233 |  |
| `Vector4 IslandColors0 = DebugColors.Red` | 234 |  |
| `Vector4 IslandColors1 = DebugColors.Green` | 235 |  |
| `Vector4 IslandColors2 = DebugColors.Blue` | 236 |  |
| `Vector4 IslandColors3 = DebugColors.Yellow` | 237 |  |
| `Vector4 IslandColors4 = DebugColors.Magenta` | 238 |  |
| `Vector4 IslandColors5 = DebugColors.Cyan` | 239 |  |
| `Vector4 COMColor = DebugColors.Pink` | 240 |  |
| `Vector4 InertiaAxisColor = DebugColors.Orange` | 241 |  |
| `Vector4 GridColor = new(0.3f, 0.3f, 0.3f, 0.5f)` | 242 |  |
| `Vector4 AxisXColor = DebugColors.Red` | 243 |  |
| `Vector4 AxisYColor = DebugColors.Green` | 244 |  |
| `Vector4 AxisZColor = DebugColors.Blue` | 245 |  |
| `Vector4 RaycastColor = DebugColors.Cyan` | 246 |  |
| `Vector4 RaycastHitColor = DebugColors.Red` | 247 |  |
| `Vector4 OverlapColor = DebugColors.Yellow` | 248 |  |
| `Vector4 SweptShapeColor = new(1, 1, 0, 0.3f)` | 249 |  |
| `Vector4 BroadphasePairColor = new(1, 1, 0, 0.2f)` | 250 |  |
| `Vector4 NormalColor = DebugColors.Cyan` | 251 |  |
| `Vector4 WarningColor = DebugColors.Orange` | 252 |  |
| `float LineWidth = 1.5f` | 255 |  |
| `float ContactPointSize = 6f` | 256 |  |
| `float COMPointSize = 8f` | 257 |  |
| `float VelocityScale = 0.1f;      // 1m/s画多长` | 258 |  |
| `float ForceScale = 0.001f;       // 1N画多长` | 259 |  |
| `float AngularVelocityScale = 0.1f` | 260 |  |
| `float NormalLength = 0.5f` | 261 |  |
| `float ArrowHeadSize = 0.1f` | 262 |  |
| `float GridSize = 1f` | 263 |  |
| `int GridExtent = 50;              // 网格延伸多少格` | 264 |  |
| `float AxisLength = 1f` | 265 |  |
| `float DepthBias = 0.001f` | 266 |  |
| `float TextSize = 14f` | 267 |  |
| `int FilterBodyId = 0` | 271 | summary>只显示指定body id的调试信息。0=显示所有。</summary> |
| `int FilterLayer = -1` | 273 | summary>只显示指定碰撞层的body。-1=所有层。</summary> |
| `int MaxPrimitives = 50000` | 275 | summary>最大绘制图元数量(防止爆掉)。</summary> |
| `int MaxTexts = 1000` | 277 | summary>最大文本数量。</summary> |
| `float MinContactImpulse = 0f` | 279 | summary>接触点的最小冲量阈值。低于此值不画。</summary> |
| `float MinVelocity = 0.1f` | 281 | summary>速度的最小值。低于此值不画。</summary> |
| `float MinForce = 0.1f` | 283 | summary>力的最小值。低于此值不画。</summary> |
| `bool DepthTest = true` | 286 |  |
| `bool PersistentContacts = false;   // 接触点持续显示` | 287 |  |
| `float ContactLifetime = 0.1f;       // 接触点显示时长` | 288 |  |
| `bool FadeOldPrimitives = false;     // 老图元淡出` | 289 |  |
| `bool ShowStatistics = true;         // 显示统计信息` | 290 |  |
| `bool ColorByIsland = false;         // 按岛屿着色` | 291 |  |
| `bool ColorBySpeed = false;          // 按速度着色` | 292 |  |
| `bool ColorByMass = false;           // 按质量着色` | 293 |  |
| `float SpeedColorMax = 20f;          // 速度着色的最大值` | 294 |  |
| `float MassColorMax = 100f;          // 质量着色的最大值` | 295 |  |
| `DebugDrawConfig Clone()` | 298 | summary>复制配置。</summary> |

#### `YamaEngine.Physics.DebugStatsSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试统计快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyCount` | 307 |  |
| `int ActiveBodyCount` | 308 |  |
| `int SleepingBodyCount` | 309 |  |
| `int StaticBodyCount` | 310 |  |
| `int KinematicBodyCount` | 311 |  |
| `int ContactCount` | 312 |  |
| `int ConstraintCount` | 313 |  |
| `int IslandCount` | 314 |  |
| `int BroadphasePairCount` | 315 |  |
| `int NarrowphasePairCount` | 316 |  |
| `int CCDCheckCount` | 317 |  |
| `float TotalMass` | 318 |  |
| `float AvgSpeed` | 319 |  |
| `float MaxSpeed` | 320 |  |
| `float StepTimeMs` | 321 |  |
| `float BroadphaseTimeMs` | 322 |  |
| `float NarrowphaseTimeMs` | 323 |  |
| `float SolverTimeMs` | 324 |  |
| `float IntegrateTimeMs` | 325 |  |
| `long MemoryUsageBytes` | 326 |  |
| `int DrawnPrimitives` | 327 |  |
| `int DrawnTexts` | 328 |  |
| `int FrameNumber` | 329 |  |
| `float Fps` | 330 |  |

#### `YamaEngine.Physics.SelectedBodyInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>选中body的信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 336 |  |
| `Vector3 Position` | 337 |  |
| `Quaternion Orientation` | 338 |  |
| `Vector3 Velocity` | 339 |  |
| `Vector3 AngularVelocity` | 340 |  |
| `float Mass` | 341 |  |
| `float InverseMass` | 342 |  |
| `Matrix4x4 InertiaTensor` | 343 |  |
| `BodyDebugState State` | 344 |  |
| `int CollisionLayer` | 345 |  |
| `int CollisionMask` | 346 |  |
| `int IslandId` | 347 |  |
| `float SleepTimer` | 348 |  |
| `string ShapeName = string.Empty` | 349 |  |
| `int ContactCount` | 350 |  |
| `int ConstraintCount` | 351 |  |
| `Vector3 Force` | 352 |  |
| `Vector3 Torque` | 353 |  |
| `Vector3 CenterOfMass` | 354 |  |
| `Vector3 LinearDamping` | 355 |  |
| `float AngularDamping` | 356 |  |
| `bool UseCCD` | 357 |  |
| `bool IsTrigger` | 358 |  |
| `bool IsSleeping` | 359 |  |
| `List<int> Contacts = new()` | 360 |  |
| `List<int> Constraints = new()` | 361 |  |

#### `YamaEngine.Physics.PhysicsDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:367`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：83
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理调试可视化器。负责把物理世界的状态画成线框/点/文本，方便调试。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DebugDrawConfig Config` | 378 |  |
| `void SetConfig(DebugDrawConfig cfg)` | 379 |  |
| `IReadOnlyDictionary<int, SelectedBodyInfo> SelectedBodies` | 399 |  |
| `bool HasSelection` | 400 |  |
| `int PrimitiveCount` | 403 | summary>当前帧的图元数量。</summary> |
| `int TextCount` | 405 | summary>当前帧的文本数量。</summary> |
| `IReadOnlyList<DebugPrimitive> RenderBuffer` | 407 | summary>渲染缓冲(只读访问)。</summary> |
| `IReadOnlyList<DebugText> TextBuffer` | 408 |  |
| `IReadOnlyList<DebugPrimitive> PersistentPrimitives` | 409 |  |
| `IReadOnlyList<DebugText> PersistentTexts` | 410 |  |
| `PhysicsDebugger()` | 416 |  |
| `PhysicsDebugger(DebugDrawConfig config)` | 418 |  |
| `void Dispose()` | 423 |  |
| `void BeginFrame()` | 440 | summary>开始一帧。清空缓冲。</summary> |
| `void EndFrame()` | 462 | summary>结束一帧。</summary> |
| `void UpdateTime(double time)` | 493 | summary>更新时间(用于过期清理)。</summary> |
| `void DrawLine(Vector3 a, Vector3 b, Vector4 color,` | 503 | summary>画一条线。</summary> |
| `void DrawLineGradient(Vector3 a, Vector3 b, Vector4 colorA, Vector4 colorB,` | 525 | summary>画一条带渐变色的线。</summary> |
| `void DrawPoint(Vector3 pos, Vector4 color, float size = 0f,` | 546 | summary>画一个点。</summary> |
| `void DrawTriangle(Vector3 a, Vector3 b, Vector3 c, Vector4 color,` | 565 | summary>画一个三角形(线框)。</summary> |
| `void DrawTriangleFilled(Vector3 a, Vector3 b, Vector3 c, Vector4 color,` | 575 | summary>画一个填充三角形。</summary> |
| `void DrawCross(Vector3 pos, float size, Vector4 color,` | 596 | summary>画一个十字(标记位置)。</summary> |
| `void DrawArrow(Vector3 start, Vector3 end, Vector4 color,` | 606 | summary>画一个箭头。</summary> |
| `void DrawCircle(Vector3 center, Vector3 normal, float radius, Vector4 color,` | 636 | summary>画一个圆(在指定平面上)。</summary> |
| `void DrawText3D(Vector3 pos, string text, Vector4 color,` | 663 | summary>画一个3D文字。</summary> |
| `void DrawTextScreen(Vector2 screenPos, string text, Vector4 color,` | 685 | summary>画一个屏幕空间文本。</summary> |
| `void DrawAABB(Vector3 min, Vector3 max, Vector4 color,` | 711 | summary>画一个AABB(轴对齐包围盒)。</summary> |
| `void DrawOBB(Vector3 center, Quaternion rotation, Vector3 halfExtents, Vector4 color,` | 742 | summary>画一个OBB(有向包围盒)。</summary> |
| `void DrawSphere(Vector3 center, float radius, Vector4 color,` | 777 | summary>画一个球体(经纬线)。</summary> |
| `void DrawCapsule(Vector3 center, Quaternion rotation,` | 792 | summary>画一个胶囊体。</summary> |
| `void DrawCylinder(Vector3 center, Quaternion rotation,` | 823 | summary>画一个圆柱体。</summary> |
| `void DrawPlane(Vector3 point, Vector3 normal, float size, Vector4 color,` | 845 | summary>画一个平面(有限大小)。</summary> |
| `void DrawAxes(Vector3 origin, float length = 1f, bool depthTest = true)` | 868 | summary>画世界坐标轴。</summary> |
| `void DrawGrid(Vector3 center, float cellSize, int extent,` | 879 | summary>画一个网格(XZ平面)。</summary> |
| `void DrawConvexHull(Vector3[] vertices, Vector4 color,` | 900 | summary>画一个凸包(用顶点列表)。</summary> |
| `void DrawLineStrip(Vector3[] points, Vector4 color, bool closed = false,` | 935 | summary>画一条折线。</summary> |
| `void AddPersistentLine(Vector3 a, Vector3 b, Vector4 color, float lifetime,` | 955 | summary>添加一个persistent线(会在多帧内显示，直到过期)。</summary> |
| `void AddPersistentPoint(Vector3 pos, Vector4 color, float lifetime, float size = 0f,` | 975 | summary>添加一个persistent点。</summary> |
| `void AddPersistentText(Vector3 pos, string text, Vector4 color, float lifetime,` | 993 | summary>添加一个persistent文本。</summary> |
| `void ClearPersistent()` | 1012 | summary>清空所有persistent元素。</summary> |
| `void LogWarning(string message, Vector3? position = null)` | 1042 | summary>记录一个警告。</summary> |
| `void SetWarningLifetime(float seconds)` | 1049 | summary>设置警告显示时长。</summary> |
| `void DrawWarnings(Vector2 screenStart)` | 1066 | summary>绘制所有警告。</summary> |
| `int WarningCount` | 1079 |  |
| `void SelectBody(int bodyId, SelectedBodyInfo info)` | 1086 | summary>选中一个body。</summary> |
| `void DeselectBody(int bodyId)` | 1093 | summary>取消选中。</summary> |
| `void ClearSelection()` | 1099 | summary>清空所有选中。</summary> |
| `void DrawSelectedBodyInfo(Vector2 screenStart)` | 1105 | summary>绘制选中body的详细信息。</summary> |
| `void UpdateStats(DebugStatsSnapshot stats)` | 1181 | summary>更新统计快照。</summary> |
| `void DrawStats(Vector2 screenStart)` | 1187 | summary>绘制统计信息(左上角)。</summary> |
| `void DrawWorld(IPhysicsDebugDataProvider world)` | 1231 | summary> |
| `void DrawBody(BodyDebugData body)` | 1312 | summary>绘制单个body的调试信息。</summary> |
| `void DrawShapeWireframe(BodyDebugData body, Vector4 color)` | 1430 | summary>绘制形状线框。</summary> |
| `void DrawInertiaAxes(BodyDebugData body, Vector4 color)` | 1498 | summary>画惯性主轴。</summary> |
| `void DrawContact(ContactDebugData contact)` | 1513 | summary>绘制接触点。</summary> |
| `void DrawConstraint(ConstraintDebugData constraint)` | 1557 | summary>绘制约束。</summary> |
| `void DrawIsland(IslandDebugData island)` | 1654 | summary>绘制岛屿。</summary> |
| `void DrawRaycast(RaycastDebugData raycast)` | 1676 | summary>绘制射线检测结果。</summary> |
| `void DrawBroadphasePair(BroadphasePairDebugData pair)` | 1701 | summary>绘制宽相位pair。</summary> |
| `Dictionary<DebugRenderLayer, List<DebugPrimitive>> GetPrimitivesByLayer()` | 1730 | summary>获取所有图元(按layer分组)。</summary> |
| `int ExtractLines(Span<DebugVertex> outVertices)` | 1746 | summary>获取所有线段图元(展开成顶点对)。</summary> |
| `int ExtractTriangles(Span<DebugVertex> outVertices)` | 1760 | summary>获取所有三角形图元。</summary> |
| `int ExtractPoints(Span<DebugVertex> outVertices, Span<float> outSizes)` | 1775 | summary>获取所有点图元。</summary> |
| `IReadOnlyList<DebugText> GetTexts()` | 1791 | summary>获取所有文本。</summary> |
| `List<DebugText> GetScreenTexts()` | 1797 | summary>获取屏幕空间文本。</summary> |
| `List<DebugText> GetWorldTexts()` | 1809 | summary>获取世界空间文本。</summary> |
| `void QuickDrawBody(int bodyId, Vector3 pos, Quaternion rot,` | 1825 | summary>快速画一个body的调试信息(不依赖world)。</summary> |
| `void DrawForceField(Vector3 center, float radius, Vector3 fieldDirection,` | 1843 | summary>画一个力场可视化。</summary> |
| `void DrawExplosion(Vector3 center, float currentRadius, float maxRadius,` | 1873 | summary>画一个爆炸冲击波。</summary> |
| `void DrawTrajectory(Vector3[] points, Vector4 color, bool showVelocities = false)` | 1897 | summary>画一条运动轨迹。</summary> |
| `void RecordCommand(string command, params object[] args)` | 1933 | summary>录制一个调试命令(可以回放)。</summary> |
| `DebugSnapshot TakeSnapshot()` | 1950 | summary>生成一个调试快照(可以保存或对比)。</summary> |
| `static string CompareSnapshots(DebugSnapshot a, DebugSnapshot b)` | 1975 | summary>对比两个快照(用于检测异常变化)。</summary> |
| `void ApplyPreset_Profiling()` | 2000 | summary>应用预设配置: 性能分析模式。</summary> |
| `void ApplyPreset_CollisionDebug()` | 2014 | summary>应用预设配置: 碰撞调试模式。</summary> |
| `void ApplyPreset_KinematicsDebug()` | 2029 | summary>应用预设配置: 运动学调试模式。</summary> |
| `void ApplyPreset_IslandDebug()` | 2045 | summary>应用预设配置: 岛屿/休眠调试模式。</summary> |
| `void ApplyPreset_Minimal()` | 2056 | summary>应用预设配置: 最小化(只画基本线框)。</summary> |
| `void ApplyPreset_All()` | 2071 | summary>应用预设配置: 全部打开(调试用，性能差)。</summary> |
| `bool IsLayerEnabled(DebugRenderLayer layer)` | 2101 | summary>检查某个layer是否启用。</summary> |
| `void Clear()` | 2119 | summary>清空所有缓冲。</summary> |
| `int GetPrimitiveCount(DebugPrimitiveType type)` | 2126 | summary>获取当前帧的图元数量(按类型)。</summary> |
| `int GetPrimitiveCount(DebugRenderLayer layer)` | 2137 | summary>获取当前帧的图元数量(按layer)。</summary> |

#### `YamaEngine.Physics.IPhysicsDebugDataProvider`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理调试数据提供者接口。</summary>

#### `YamaEngine.Physics.DebugShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试形状类型。</summary>

#### `YamaEngine.Physics.DebugConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试约束类型。</summary>

#### `YamaEngine.Physics.BodyDebugData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2193`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Body调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 2195 |  |
| `Vector3 Position` | 2196 |  |
| `Quaternion Orientation` | 2197 |  |
| `Vector3 Velocity` | 2198 |  |
| `Vector3 AngularVelocity` | 2199 |  |
| `Vector3 Force` | 2200 |  |
| `Vector3 Torque` | 2201 |  |
| `Vector3 CenterOfMass` | 2202 |  |
| `float Mass` | 2203 |  |
| `BodyDebugState State` | 2204 |  |
| `int CollisionLayer` | 2205 |  |
| `int CollisionMask` | 2206 |  |
| `int IslandId` | 2207 |  |
| `float SleepTimer` | 2208 |  |
| `bool UseCCD` | 2209 |  |
| `bool IsTrigger` | 2210 |  |
| `Vector3 AABBMin` | 2211 |  |
| `Vector3 AABBMax` | 2212 |  |
| `DebugShapeType ShapeType` | 2215 |  |
| `Vector3 BoxHalfExtents` | 2216 |  |
| `float SphereRadius` | 2217 |  |
| `float CapsuleRadius` | 2218 |  |
| `float CapsuleHalfHeight` | 2219 |  |
| `float CylinderRadius` | 2220 |  |
| `float CylinderHalfHeight` | 2221 |  |
| `Vector3 PlaneNormal` | 2222 |  |
| `Vector3[]? ConvexVertices` | 2223 |  |
| `int SubShapeCount` | 2224 |  |

#### `YamaEngine.Physics.ContactDebugData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>接触点调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIdA` | 2230 |  |
| `int BodyIdB` | 2231 |  |
| `Vector3 Point` | 2232 |  |
| `Vector3 Normal;          // 从B指向A` | 2233 |  |
| `float PenetrationDepth` | 2234 |  |
| `float NormalImpulse` | 2235 |  |
| `Vector3 TangentImpulse` | 2236 |  |
| `float Friction` | 2237 |  |
| `float Restitution` | 2238 |  |
| `bool IsPersistent` | 2239 |  |

#### `YamaEngine.Physics.ConstraintDebugData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>约束调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConstraintId` | 2245 |  |
| `int BodyIdA` | 2246 |  |
| `int BodyIdB` | 2247 |  |
| `DebugConstraintType Type` | 2248 |  |
| `Vector3 AnchorA` | 2249 |  |
| `Vector3 AnchorB` | 2250 |  |
| `Vector3 AxisA` | 2251 |  |
| `Vector3 AxisB` | 2252 |  |
| `float MinLimit` | 2253 |  |
| `float MaxLimit` | 2254 |  |
| `float CurrentValue` | 2255 |  |

#### `YamaEngine.Physics.IslandDebugData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2259`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>岛屿调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IslandId` | 2261 |  |
| `int BodyCount` | 2262 |  |
| `Vector3 AABBMin` | 2263 |  |
| `Vector3 AABBMax` | 2264 |  |
| `bool IsSleeping` | 2265 |  |
| `float SleepTimer` | 2266 |  |

#### `YamaEngine.Physics.RaycastDebugData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2270`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>射线检测调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 2272 |  |
| `Vector3 End` | 2273 |  |
| `Vector3 Direction` | 2274 |  |
| `float MaxDistance` | 2275 |  |
| `bool HasHit` | 2276 |  |
| `Vector3 HitPoint` | 2277 |  |
| `Vector3 HitNormal` | 2278 |  |
| `float HitDistance` | 2279 |  |
| `int HitBodyId` | 2280 |  |

#### `YamaEngine.Physics.BroadphasePairDebugData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>宽相位pair调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIdA` | 2286 |  |
| `int BodyIdB` | 2287 |  |
| `Vector3 AABBMinA` | 2288 |  |
| `Vector3 AABBMaxA` | 2289 |  |
| `Vector3 AABBMinB` | 2290 |  |
| `Vector3 AABBMaxB` | 2291 |  |

#### `YamaEngine.Physics.DebugSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2299`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>调试快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameNumber` | 2301 |  |
| `double Timestamp` | 2302 |  |
| `DebugStatsSnapshot Stats` | 2303 |  |
| `int PrimitiveCount` | 2304 |  |
| `int TextCount` | 2305 |  |
| `int WarningCount` | 2306 |  |
| `DebugPrimitive[]? Primitives` | 2307 |  |
| `int[]? SelectedBodyIds` | 2308 |  |
| `override string ToString()` | 2310 |  |

#### `YamaEngine.Physics.PhysicsDebugOverlay`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2323`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 调试覆盖层。在屏幕上画各种调试信息(统计、警告、选中body信息等)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 StatsPosition` | 2333 |  |
| `Vector2 SelectedInfoPosition` | 2334 |  |
| `Vector2 WarningPosition` | 2335 |  |
| `bool ShowStats` | 2336 |  |
| `bool ShowSelectedInfo` | 2337 |  |
| `bool ShowWarnings` | 2338 |  |
| `PhysicsDebugOverlay(PhysicsDebugger debugger)` | 2340 |  |
| `void Draw()` | 2346 | summary>绘制覆盖层。</summary> |

#### `YamaEngine.Physics.PhysicsDebugConsole`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDebugger.cs:2371`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 调试控制台。可以通过命令行控制调试选项。 / 比如在游戏运行时输入 "show aabb" 就能打开AABB显示。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsDebugConsole(PhysicsDebugger debugger)` | 2378 |  |
| `string Execute(string input)` | 2402 | summary>执行一条命令。</summary> |
| `IReadOnlyList<string> History` | 2567 | summary>获取命令历史。</summary> |
| `IEnumerable<string> AvailableCommands` | 2570 | summary>获取所有可用命令。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsDemoScene.cs`

该文件 316 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.PhysicsDemoScene`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsDemoScene.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理演示场景工厂。 / 创建一堆物体在重力下下落/碰撞/堆叠，用于验证物理→渲染管线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysicsDemoSetup CreatePhysicsDemo()` | 39 | summary> |
| `static PhysicsDemoSetup CreateSimpleDemo()` | 177 | summary> |

#### `YamaEngine.Physics.PhysicsDemoSetup`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsDemoScene.cs:285`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理演示场景的完整配置。 / 包含物理世界、桥接器和渲染目标列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsWorldReal World` | 288 | summary>物理世界实例。</summary> |
| `PhysicsRenderBridge Bridge` | 291 | summary>物理→渲染桥接器。</summary> |
| `List<PhysicsRenderTarget> RenderTargets` | 294 | summary>所有渲染目标列表（与 PhysicsWorld 中的刚体一一对应）。</summary> |
| `void StepAndSync(float dt)` | 300 | summary> |
| `void StepAndSyncWithAccumulator(float frameDt)` | 310 | summary> |

### 源文件 `YamaEngine/Physics/PhysicsEngineEnhanced.cs`

该文件 607 行；下列 9 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.EnhancedBodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.EnhancedColliderShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.PhysicsMaterialEnhanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理材质: 摩擦/弹性/密度组合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 19 |  |
| `float StaticFriction` | 20 |  |
| `float DynamicFriction` | 21 |  |
| `float Restitution` | 22 |  |
| `float Density` | 23 |  |
| `static (float friction, float restitution) Combine(PhysicsMaterialEnhanced a, PhysicsMaterialEnhanced b)` | 25 |  |
| `static PhysicsMaterialEnhanced Rubber` | 28 |  |
| `static PhysicsMaterialEnhanced Ice` | 29 |  |
| `static PhysicsMaterialEnhanced Metal` | 30 |  |

#### `YamaEngine.Physics.EnhancedPhysicsBody`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>增强物理体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 36 |  |
| `string Name = ""` | 37 |  |
| `EnhancedBodyType BodyType = EnhancedBodyType.Dynamic` | 38 |  |
| `EnhancedColliderShape Shape` | 39 |  |
| `Vector3 Position` | 40 |  |
| `Quaternion Orientation = Quaternion.Identity` | 41 |  |
| `Vector3 Velocity` | 42 |  |
| `Vector3 AngularVelocity` | 43 |  |
| `Vector3 ForceAccumulator` | 44 |  |
| `Vector3 TorqueAccumulator` | 45 |  |
| `float Mass = 1f` | 46 |  |
| `float InverseMass = 1f` | 47 |  |
| `float Radius` | 48 |  |
| `Vector3 HalfExtents` | 49 |  |
| `float Height` | 50 |  |
| `PhysicsMaterialEnhanced? Material` | 51 |  |
| `bool IsTrigger` | 52 |  |
| `float LinearDamping = 0.01f` | 53 |  |
| `float AngularDamping = 0.01f` | 54 |  |
| `bool IsSleeping` | 55 |  |
| `float SleepTimer` | 56 |  |
| `Vector3 LastAcceleration` | 57 |  |
| `bool IsStatic` | 59 |  |
| `bool IsKinematic` | 60 |  |
| `EnhancedPhysicsBody(int id)` | 61 |  |
| `void ApplyForce(Vector3 force)` | 63 |  |
| `void ApplyImpulse(Vector3 impulse, Vector3 contactPoint)` | 65 |  |
| `void WakeUp()` | 73 |  |
| `Vector3 GetVelocityAtPoint(Vector3 point)` | 75 |  |

#### `YamaEngine.Physics.ContactConstraintEnhanced`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA, BodyB` | 81 |  |
| `Vector3 ContactPoint, Normal` | 82 |  |
| `float Penetration, AccumulatedNormalImpulse, AccumulatedTangentImpulse, Restitution, Friction` | 83 |  |

#### `YamaEngine.Physics.EnhancedCollisionEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnhancedPhysicsBody BodyA, BodyB` | 88 |  |
| `Vector3 ContactPoint, Normal` | 89 |  |
| `float Penetration` | 90 |  |

#### `YamaEngine.Physics.RayHitEnhanced`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnhancedPhysicsBody? Body` | 95 |  |
| `Vector3 Point, Normal` | 96 |  |
| `float Distance, TimeOfImpact` | 97 |  |

#### `YamaEngine.Physics.DebugLine`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.PhysicsEngineEnhanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsEngineEnhanced.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理引擎增强系统: 多体动力学 + CCD + 休眠 + 回调 + 射线检测 + 调试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 112 |  |
| `int SolverIterations` | 113 |  |
| `bool EnableSleep` | 114 |  |
| `float SleepVelocityThreshold` | 115 |  |
| `float SleepAccelerationThreshold` | 116 |  |
| `float SleepTimeRequired` | 117 |  |
| `bool EnableCCD` | 118 |  |
| `float CCDSkinWidth` | 119 |  |
| `float Baumgarte` | 120 |  |
| `float Slop` | 121 |  |
| `int BodyCount` | 122 |  |
| `Action<EnhancedCollisionEvent>? OnCollisionEnter, OnCollisionStay, OnCollisionExit` | 124 |  |
| `Action<EnhancedCollisionEvent>? OnTriggerEnter, OnTriggerExit` | 125 |  |
| `EnhancedPhysicsBody CreateBody(EnhancedColliderShape shape, Vector3 position,` | 127 |  |
| `EnhancedPhysicsBody CreateStaticBody(EnhancedColliderShape shape, Vector3 position,` | 142 |  |
| `void Step(float dt)` | 152 | summary>执行物理模拟步: 力→速度积分→碰撞→CCD→冲量求解→位置积分→修正→休眠→回调。</summary> |
| `RayHitEnhanced? Raycast(Vector3 origin, Vector3 direction, float maxDist = float.MaxValue)` | 489 |  |
| `RayHitEnhanced? SphereCast(Vector3 origin, float radius, Vector3 direction, float maxDist)` | 538 |  |
| `List<DebugLine> GenerateDebugLines()` | 561 |  |

### 源文件 `YamaEngine/Physics/PhysicsField.cs`

该文件 1260 行；下列 19 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Physics.PhysicsFieldType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:38`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场类型。区分场返回的是"力"（加速度积分前）还是"速度" / （直接设定或叠加的速度）。力场需要乘以质量倒数才得到加速度，

#### `YamaEngine.Physics.FalloffType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:49`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 衰减函数类型。控制物理场强度随到体积中心距离的衰减方式。 / /summary>

#### `YamaEngine.Physics.Falloff`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 衰减函数工具类。提供各种衰减曲线的计算，输入归一化距离 [0,1]， / 返回衰减系数 [0,1]。0 表示完全在场中心（无衰减），1 表示在体积边缘（完全衰减）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Evaluate(float normalizedDistance, FalloffType type, float lambda = 0.3f)` | 78 | summary> |
| `static float Smoothstep(float t)` | 92 | summary>smoothstep 函数：t*t*(3-2t)。</summary> |
| `static float InvSmoothstep(float t)` | 99 | summary>反向 smoothstep：1 - smoothstep(t)。</summary> |

#### `YamaEngine.Physics.FieldVolumeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:109`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场体积类型。限定物理场的作用空间范围。 / /summary>

#### `YamaEngine.Physics.PhysicsFieldVolume`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场体积。定义物理场在空间中的作用范围，并计算某点是否在范围内 / 及其归一化距离（用于衰减）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FieldVolumeType Type` | 126 | summary>体积类型。</summary> |
| `Vector3 Center` | 129 | summary>体积中心位置（世界空间）。</summary> |
| `float SphereRadius` | 132 | summary>球形体积的半径（Type=Sphere 时有效）。</summary> |
| `Vector3 BoxHalfExtents` | 135 | summary>盒体体积的半尺寸（Type=Box 时有效，从中心到各面的距离）。</summary> |
| `FalloffType Falloff` | 138 | summary>衰减类型。</summary> |
| `float FalloffLambda` | 141 | summary>指数衰减波长。</summary> |
| `static PhysicsFieldVolume Sphere(Vector3 center, float radius,` | 144 | summary>创建球形体积。</summary> |
| `static PhysicsFieldVolume Box(Vector3 center, Vector3 halfExtents,` | 159 | summary>创建盒体体积。</summary> |
| `static PhysicsFieldVolume Infinite()` | 174 | summary>创建无限体积（全局有效，无衰减）。</summary> |
| `readonly bool Contains(Vector3 position)` | 190 | summary> |
| `readonly float NormalizedDistance(Vector3 position)` | 212 | summary> |
| `readonly float EvaluateFalloff(Vector3 position)` | 241 | summary> |

#### `YamaEngine.Physics.IPhysicsField`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场统一接口。所有物理场（力场、矢量场等）实现此接口。 / see cref="Sample"/> 在给定世界位置采样场，返回力或速度向量。

#### `YamaEngine.Physics.ForceFieldMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:287`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场类型。决定 ForceField 如何施加力。 / /summary>

#### `YamaEngine.Physics.ForceField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:303`
- 继承/泛型尾缀：`: IPhysicsField`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 力场。可配置为方向力、径向力、旋涡力或噪声力四种模式。 / 这是游戏中最常用的物理场类型，适用于风、爆炸冲击波、引力井、龙卷风等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceFieldMode Mode` | 306 | summary>力场模式。</summary> |
| `PhysicsFieldType FieldType` | 308 |  |
| `PhysicsFieldVolume Volume` | 310 |  |
| `float Strength` | 312 |  |
| `bool IsEnabled` | 314 |  |
| `Vector3 Direction` | 317 | summary>方向力模式下的力方向（需归一化）。</summary> |
| `bool RadialOutward` | 320 | summary>径向力模式：true=向外推，false=向内吸。</summary> |
| `Vector3 VortexAxis` | 323 | summary>旋涡力模式下的旋转轴（需归一化）。</summary> |
| `float NoiseFrequency` | 326 | summary>噪声力模式下的噪声频率。</summary> |
| `float NoiseEvolutionSpeed` | 329 | summary>噪声力模式下的噪声演化速度（时间动画）。</summary> |
| `ForceField()` | 334 |  |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 339 |  |

#### `YamaEngine.Physics.CurlNoise`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Curl Noise（旋度噪声）生成器。通过对一个 3D 标量噪声场取旋度， / 得到一个无散度（divergence-free）的矢量场。无散度特性保证了

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Sample(Vector3 pos, Vector3 timeOffset)` | 449 | summary> |

#### `YamaEngine.Physics.UniformVectorField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:537`
- 继承/泛型尾缀：`: IPhysicsField`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 均匀矢量场。全场范围内速度恒定，最简单的矢量场。 / 适用于全局风向、恒定水流等场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldType FieldType` | 539 |  |
| `PhysicsFieldVolume Volume` | 541 |  |
| `float Strength` | 543 |  |
| `bool IsEnabled` | 545 |  |
| `Vector3 Velocity` | 548 | summary>均匀速度向量。</summary> |
| `UniformVectorField()` | 550 |  |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 555 |  |

#### `YamaEngine.Physics.RadialVectorField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:568`
- 继承/泛型尾缀：`: IPhysicsField`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 径向矢量场。速度方向从中心向外发散（或向内汇聚）， / 速度大小可随距离衰减或保持恒定。适用于爆炸冲击波、吸力场等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldType FieldType` | 570 |  |
| `PhysicsFieldVolume Volume` | 572 |  |
| `float Strength` | 574 |  |
| `bool IsEnabled` | 576 |  |
| `bool Outward` | 579 | summary>true=向外发散，false=向内汇聚。</summary> |
| `bool FalloffWithDistance` | 582 | summary>速度大小是否随距离线性衰减。</summary> |
| `RadialVectorField()` | 584 |  |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 589 |  |

#### `YamaEngine.Physics.VortexField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:615`
- 继承/泛型尾缀：`: IPhysicsField`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 涡旋场。速度方向绕固定轴旋转，形成涡旋。 / 速度大小随到轴的距离变化（典型龙卷风模型：中心风速低，外围风速高，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldType FieldType` | 617 |  |
| `PhysicsFieldVolume Volume` | 619 |  |
| `float Strength` | 621 |  |
| `bool IsEnabled` | 623 |  |
| `Vector3 Axis` | 626 | summary>旋转轴方向（需归一化）。</summary> |
| `float MaxVelocityRadius` | 629 | summary>涡旋最大速度半径（在此半径处速度最大）。</summary> |
| `VortexField()` | 631 |  |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 636 |  |

#### `YamaEngine.Physics.NoiseField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:673`
- 继承/泛型尾缀：`: IPhysicsField`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 噪声力场。基于 Curl Noise 的湍流力场，产生无散度的随机扰动力。 / 适用于烟雾扰动、风场细节、粒子湍流等效果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldType FieldType` | 675 |  |
| `PhysicsFieldVolume Volume` | 677 |  |
| `float Strength` | 679 |  |
| `bool IsEnabled` | 681 |  |
| `float Frequency` | 684 | summary>噪声空间频率。</summary> |
| `float EvolutionSpeed` | 687 | summary>噪声时间演化速度。</summary> |
| `NoiseField()` | 691 |  |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 696 |  |

#### `YamaEngine.Physics.VectorField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:724`
- 继承/泛型尾缀：`: IPhysicsField, IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 3D 纹理矢量场。将速度场数据存储在 3D 纹理中，支持 GPU 采样。 / 适用于从流体模拟导入的速度场、外部烘焙的风场数据等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldType FieldType` | 726 |  |
| `PhysicsFieldVolume Volume` | 728 |  |
| `float Strength` | 730 |  |
| `bool IsEnabled` | 732 |  |
| `int ResolutionX` | 735 | summary>3D 纹理分辨率（各轴）。</summary> |
| `int ResolutionY` | 736 |  |
| `int ResolutionZ` | 737 |  |
| `Vector3[] Data` | 740 | summary>速度场数据（展平的 [Z][Y][X] 数组）。</summary> |
| `VectorField()` | 749 |  |
| `void InitializeData()` | 757 | summary> |
| `void SetVoxel(int x, int y, int z, Vector3 velocity)` | 763 | summary>设置某个体素的速度值。</summary> |
| `Vector3 GetVoxel(int x, int y, int z)` | 772 | summary>获取某个体素的速度值。</summary> |
| `void UploadToGPU(RHIDevice device)` | 784 | summary> |
| `RHIDescriptorHandle GetSRV()` | 817 | summary>获取 3D 纹理的 SRV 句柄（用于 GPU 采样）。</summary> |
| `RHITexture? GetTexture()` | 824 | summary>获取 3D 纹理资源（用于直接绑定）。</summary> |
| `Vector3 Sample(Vector3 position, float deltaTime)` | 826 |  |
| `void Dispose()` | 907 |  |

#### `YamaEngine.Physics.PhysicsFieldManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:934`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场管理器。管理场景中所有激活的物理场，并在物理模拟的力施加阶段 / 采样场并将力/速度施加到 PhysicsWorld 中的刚体。

#### `YamaEngine.Physics.VelocityApplicationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:940`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>速度场施加模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VelocityApplicationMode VelocityMode` | 951 | summary>速度场施加模式。</summary> |
| `float DragCoefficient` | 954 | summary>AsForce 模式下的阻力系数（速度转力的转换系数）。</summary> |
| `PhysicsFieldManager(PhysicsWorld? world = null)` | 956 |  |
| `void AddField(IPhysicsField field)` | 962 | summary>添加一个物理场。</summary> |
| `bool RemoveField(IPhysicsField field)` | 969 | summary>移除一个物理场。</summary> |
| `void ClearFields()` | 972 | summary>清空所有物理场。</summary> |
| `IReadOnlyList<IPhysicsField> Fields` | 975 | summary>获取所有物理场。</summary> |
| `int FieldCount` | 978 | summary>当前注册的物理场数量。</summary> |
| `(Vector3 totalForce, Vector3 totalVelocity) SampleAt(Vector3 position, float deltaTime)` | 986 | summary> |
| `void ApplyFields(float deltaTime, IEnumerable<uint> bodyIds)` | 1011 | summary> |
| `(Vector3 force, Vector3 velocity) ApplyToBody(Vector3 position, float deltaTime)` | 1051 | summary> |
| `void Update(float deltaTime)` | 1060 | summary> |

#### `YamaEngine.Physics.PhysicsFieldComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:1075`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场 ECS 组件。将一个物理场附加到实体上，场的体积中心会跟随实体的 / TransformComponent 位置。适用于跟随角色移动的风场、爆炸点等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IPhysicsField? Field` | 1078 | summary>该实体持有的物理场实例。</summary> |
| `bool Enabled` | 1081 | summary>是否启用。</summary> |
| `bool FollowEntity` | 1084 | summary>场体积是否跟随实体位置移动（true=跟随，false=固定在世界空间）。</summary> |
| `bool RegisterToManager` | 1087 | summary>是否将场注册到全局 PhysicsFieldManager。</summary> |

#### `YamaEngine.Physics.PhysicsFieldUpdateSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:1094`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场更新系统。每帧同步场体积中心到实体位置（如果 FollowEntity）， / 并确保场已注册到 PhysicsFieldManager。该系统应在物理步进之前更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldManager? Manager` | 1097 | summary>关联的物理场管理器（用于注册/注销场）。</summary> |
| `string Name` | 1100 | summary>系统名称。</summary> |
| `PhysicsFieldUpdateSystem(PhysicsFieldManager? manager = null)` | 1102 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 1107 |  |

#### `YamaEngine.Physics.PhysicsFieldSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsField.cs:1143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场系统管理器。提供场创建的便捷工厂方法，统一管理场资源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsFieldSystem(PhysicsWorld? world = null)` | 1147 |  |
| `PhysicsFieldManager Manager` | 1153 | summary>获取物理场管理器。</summary> |
| `ForceField CreateDirectionalForceField(Vector3 direction, float strength,` | 1156 | summary>创建并添加一个方向力场（如风）。</summary> |
| `ForceField CreateRadialForceField(Vector3 center, float radius, float strength,` | 1171 | summary>创建并添加一个径向力场（如爆炸）。</summary> |
| `ForceField CreateVortexForceField(Vector3 center, float radius, Vector3 axis,` | 1186 | summary>创建并添加一个旋涡力场（如龙卷风）。</summary> |
| `NoiseField CreateNoiseField(float frequency, float strength,` | 1201 | summary>创建并添加一个噪声湍流力场。</summary> |
| `UniformVectorField CreateUniformVectorField(Vector3 velocity, float strength,` | 1215 | summary>创建并添加一个均匀矢量场（如恒定风）。</summary> |
| `VortexField CreateVortexVectorField(Vector3 center, float radius, Vector3 axis,` | 1229 | summary>创建并添加一个涡旋矢量场。</summary> |
| `VectorField CreateTextureVectorField(int resolution, PhysicsFieldVolume volume)` | 1243 | summary>创建并添加一个 3D 纹理矢量场（需后续 UploadToGPU）。</summary> |
| `void ClearAll()` | 1258 | summary>移除所有物理场。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsJobSystem.cs`

该文件 1818 行；下列 28 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Threading`

#### `YamaEngine.Physics.JobPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:35`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>任务优先级。</summary>

#### `YamaEngine.Physics.JobState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:46`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>任务状态。</summary>

#### `YamaEngine.Physics.JobStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>任务统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalJobsScheduled` | 65 |  |
| `int TotalJobsCompleted` | 66 |  |
| `int TotalJobsFailed` | 67 |  |
| `int TotalJobsCancelled` | 68 |  |
| `double TotalTimeMs` | 69 |  |
| `double AvgJobTimeMs` | 70 |  |
| `double MaxJobTimeMs` | 71 |  |
| `long TotalBytesAllocated` | 72 |  |
| `int CurrentQueueLength` | 73 |  |
| `int ActiveWorkers` | 74 |  |
| `int IdleWorkers` | 75 |  |
| `void Reset()` | 77 |  |

#### `YamaEngine.Physics.IPhysicsJob`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理任务接口。所有并行执行的物理任务都要实现这个。</summary>

#### `YamaEngine.Physics.IPhysicsJob`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:111`
- 继承/泛型尾缀：`<T> : IPhysicsJob`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>带返回值的任务接口。</summary>

#### `YamaEngine.Physics.ParallelForJob`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:122`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>并行for循环任务。把一段循环拆成多段并行执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<int> Body` | 124 |  |
| `int StartIndex` | 125 |  |
| `int EndIndex` | 126 |  |
| `string JobName` | 127 |  |
| `readonly string Name` | 129 |  |
| `readonly JobPriority Priority` | 130 |  |
| `ParallelForJob(string name, int start, int end, Action<int> body)` | 132 |  |
| `void Execute()` | 140 |  |

#### `YamaEngine.Physics.IntegrateIslandJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:150`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>岛屿积分任务。对一个岛屿内的所有body做积分。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IslandId` | 152 |  |
| `int[] BodyIds` | 153 |  |
| `Vector3[] Positions` | 154 |  |
| `Quaternion[] Orientations` | 155 |  |
| `Vector3[] Velocities` | 156 |  |
| `Vector3[] AngularVelocities` | 157 |  |
| `float[] InverseMasses` | 158 |  |
| `Matrix4x4[] InverseInertias` | 159 |  |
| `Vector3 Gravity` | 160 |  |
| `float Dt` | 161 |  |
| `float LinearDamping` | 162 |  |
| `float AngularDamping` | 163 |  |
| `string Name` | 165 |  |
| `JobPriority Priority` | 166 |  |
| `IntegrateIslandJob()` | 168 |  |
| `void Execute()` | 179 |  |

#### `YamaEngine.Physics.BroadphaseJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:221`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>宽相位检测任务。对一组body做AABB更新和重叠检测。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartIndex` | 223 |  |
| `int EndIndex` | 224 |  |
| `Vector3[] Positions = Array.Empty<Vector3>()` | 225 |  |
| `Quaternion[] Orientations = Array.Empty<Quaternion>()` | 226 |  |
| `Vector3[] HalfExtents = Array.Empty<Vector3>(); // 简化: 用AABB` | 227 |  |
| `int[] BodyIds = Array.Empty<int>()` | 228 |  |
| `ConcurrentBag<(int a, int b)> OutputPairs` | 229 |  |
| `string Name` | 231 |  |
| `JobPriority Priority` | 232 |  |
| `BroadphaseJob()` | 234 |  |
| `void Execute()` | 239 |  |

#### `YamaEngine.Physics.NarrowphaseJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:266`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>窄相位检测任务。对一组候选pair做精确碰撞检测。</summary>

#### `YamaEngine.Physics.CollisionPair`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 270 |  |
| `int BodyB` | 271 |  |
| `Vector3 PosA` | 272 |  |
| `Quaternion RotA` | 273 |  |
| `Vector3 PosB` | 274 |  |
| `Quaternion RotB` | 275 |  |
| `CollisionPair[] Pairs = Array.Empty<CollisionPair>()` | 278 |  |
| `int StartIndex` | 279 |  |
| `int EndIndex` | 280 |  |
| `ConcurrentBag<NarrowphaseResult> Results` | 281 |  |
| `string Name` | 283 |  |
| `JobPriority Priority` | 284 |  |
| `NarrowphaseJob()` | 286 |  |
| `void Execute()` | 291 |  |

#### `YamaEngine.Physics.NarrowphaseResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:317`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>窄相位结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 319 |  |
| `int BodyB` | 320 |  |
| `bool HasCollision` | 321 |  |
| `Vector3 ContactPoint` | 322 |  |
| `Vector3 ContactNormal` | 323 |  |
| `float PenetrationDepth` | 324 |  |

#### `YamaEngine.Physics.ContactSolverJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:328`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>接触求解任务。对一组接触约束做迭代求解。</summary>

#### `YamaEngine.Physics.ContactConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 332 |  |
| `int BodyB` | 333 |  |
| `Vector3 ContactPoint` | 334 |  |
| `Vector3 ContactNormal` | 335 |  |
| `float PenetrationDepth` | 336 |  |
| `float InvMassA` | 337 |  |
| `float InvMassB` | 338 |  |
| `Matrix4x4 InvInertiaA` | 339 |  |
| `Matrix4x4 InvInertiaB` | 340 |  |
| `Vector3 PosA` | 341 |  |
| `Vector3 PosB` | 342 |  |
| `Vector3 VelA` | 343 |  |
| `Vector3 VelB` | 344 |  |
| `Vector3 AngVelA` | 345 |  |
| `Vector3 AngVelB` | 346 |  |
| `float Restitution` | 347 |  |
| `float Friction` | 348 |  |
| `float Slope` | 349 |  |
| `ContactConstraint[] Constraints = Array.Empty<ContactConstraint>()` | 352 |  |
| `int StartIndex` | 353 |  |
| `int EndIndex` | 354 |  |
| `int Iterations` | 355 |  |
| `Vector3[] LinearVelocityDeltaA = Array.Empty<Vector3>()` | 356 |  |
| `Vector3[] LinearVelocityDeltaB = Array.Empty<Vector3>()` | 357 |  |
| `Vector3[] AngularVelocityDeltaA = Array.Empty<Vector3>()` | 358 |  |
| `Vector3[] AngularVelocityDeltaB = Array.Empty<Vector3>()` | 359 |  |
| `string Name` | 361 |  |
| `JobPriority Priority` | 362 |  |
| `void Execute()` | 364 |  |

#### `YamaEngine.Physics.UpdateAabbJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:419`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>AABB更新任务。批量更新body的AABB。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] BodyIds = Array.Empty<int>()` | 421 |  |
| `Vector3[] Positions = Array.Empty<Vector3>()` | 422 |  |
| `Quaternion[] Orientations = Array.Empty<Quaternion>()` | 423 |  |
| `Vector3[] HalfExtents = Array.Empty<Vector3>()` | 424 |  |
| `Vector3[] AabbMin = Array.Empty<Vector3>()` | 425 |  |
| `Vector3[] AabbMax = Array.Empty<Vector3>()` | 426 |  |
| `int StartIndex` | 427 |  |
| `int EndIndex` | 428 |  |
| `float Margin` | 429 |  |
| `string Name` | 431 |  |
| `JobPriority Priority` | 432 |  |
| `void Execute()` | 434 |  |

#### `YamaEngine.Physics.IntegrateVelocityJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:460`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>速度积分任务(不含位置积分)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartIndex` | 462 |  |
| `int EndIndex` | 463 |  |
| `Vector3[] Velocities = Array.Empty<Vector3>()` | 464 |  |
| `Vector3[] AngularVelocities = Array.Empty<Vector3>()` | 465 |  |
| `Vector3[] Forces = Array.Empty<Vector3>()` | 466 |  |
| `Vector3[] Torques = Array.Empty<Vector3>()` | 467 |  |
| `float[] InverseMasses = Array.Empty<float>()` | 468 |  |
| `Matrix4x4[] InverseInertias = Array.Empty<Matrix4x4>()` | 469 |  |
| `Vector3 Gravity` | 470 |  |
| `float Dt` | 471 |  |
| `float LinearDamping` | 472 |  |
| `float AngularDamping` | 473 |  |
| `string Name` | 475 |  |
| `JobPriority Priority` | 476 |  |
| `void Execute()` | 478 |  |

#### `YamaEngine.Physics.IntegratePositionJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:500`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>位置积分任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartIndex` | 502 |  |
| `int EndIndex` | 503 |  |
| `Vector3[] Positions = Array.Empty<Vector3>()` | 504 |  |
| `Quaternion[] Orientations = Array.Empty<Quaternion>()` | 505 |  |
| `Vector3[] Velocities = Array.Empty<Vector3>()` | 506 |  |
| `Vector3[] AngularVelocities = Array.Empty<Vector3>()` | 507 |  |
| `float[] InverseMasses = Array.Empty<float>()` | 508 |  |
| `float Dt` | 509 |  |
| `string Name` | 511 |  |
| `JobPriority Priority` | 512 |  |
| `void Execute()` | 514 |  |

#### `YamaEngine.Physics.SleepCheckJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:545`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>睡眠检测任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartIndex` | 547 |  |
| `int EndIndex` | 548 |  |
| `Vector3[] Velocities = Array.Empty<Vector3>()` | 549 |  |
| `Vector3[] AngularVelocities = Array.Empty<Vector3>()` | 550 |  |
| `float[] InverseMasses = Array.Empty<float>()` | 551 |  |
| `bool[] Sleeping = Array.Empty<bool>()` | 552 |  |
| `float[] SleepTimers = Array.Empty<float>()` | 553 |  |
| `float LinearThreshold = 0.05f` | 554 |  |
| `float AngularThreshold = 0.1f` | 555 |  |
| `float SleepTime = 1f` | 556 |  |
| `float Dt` | 557 |  |
| `string Name` | 559 |  |
| `JobPriority Priority` | 560 |  |
| `void Execute()` | 562 |  |

#### `YamaEngine.Physics.PhysicsWorker`

- 类别：`internal class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:598`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>工作线程。从队列里取任务执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WorkerId` | 607 |  |
| `bool IsRunning` | 608 |  |
| `bool IsBusy` | 609 |  |
| `long JobsExecuted` | 610 |  |
| `double TotalActiveTimeMs` | 611 |  |
| `double TotalIdleTimeMs` | 612 |  |
| `PhysicsWorker(PhysicsJobSystem system, int id)` | 614 |  |
| `void Wake()` | 629 | summary>唤醒工作线程。</summary> |
| `void Stop()` | 673 |  |
| `void Dispose()` | 680 |  |

#### `YamaEngine.Physics.PhysicsJobBatch`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:694`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Job批处理。一组job的集合，可以一起调度和等待。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int JobCount` | 703 |  |
| `bool IsCompleted` | 704 |  |
| `double TotalTimeMs` | 705 |  |
| `void Schedule(IPhysicsJob job)` | 713 | summary>添加一个任务到批处理。</summary> |
| `void Commit()` | 723 | summary>提交批处理，开始执行所有任务。</summary> |
| `void Wait()` | 755 | summary>等待所有任务完成。</summary> |
| `bool Wait(int timeoutMs)` | 763 | summary>等待所有任务完成(带超时)。</summary> |
| `bool Wait(TimeSpan timeout)` | 771 | summary>等待并返回是否超时。</summary> |
| `void Dispose()` | 776 |  |

#### `YamaEngine.Physics.PhysicsJobSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:796`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理多线程任务系统。管理worker线程池，调度和执行物理job。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WorkerCount` | 800 |  |
| `ref JobStats Stats` | 812 |  |
| `event Action<IPhysicsJob>? JobCompleted` | 823 |  |
| `event Action<IPhysicsJob, Exception>? JobFailed` | 824 |  |
| `int PendingJobCount` | 827 | summary>队列里等待的任务数量。</summary> |
| `int BusyWorkerCount` | 831 | summary>正在执行的worker数量。</summary> |
| `int IdleWorkerCount` | 843 | summary>空闲的worker数量。</summary> |
| `bool IsRunning` | 846 | summary>是否在运行。</summary> |
| `IPhysicsJob Job` | 851 |  |
| `Action<IPhysicsJob>? Callback` | 852 |  |
| `PhysicsJobSystem(int workerCount = 0)` | 861 | summary>创建Job系统。</summary> |
| `void Initialize()` | 868 | summary>初始化并启动工作线程。</summary> |
| `void Shutdown()` | 880 | summary>关闭并等待所有worker退出。</summary> |
| `void Dispose()` | 900 |  |
| `void EnqueueJob(IPhysicsJob job, Action<IPhysicsJob>? callback = null)` | 912 | summary>把任务放入队列。</summary> |
| `PhysicsJobBatch CreateBatch()` | 1015 | summary>创建一个批处理。</summary> |
| `void ParallelFor(string name, int count, Action<int> body, int batchSize = 0)` | 1021 | summary>并行for循环。把循环拆成多个job并行执行。</summary> |
| `T[] ParallelForCollect<T>(string name, int count, Func<int, T> body, int batchSize = 0)` | 1052 | summary>并行for循环(带返回值收集)。</summary> |
| `int WaitIdle(int timeoutMs = 10000)` | 1092 | summary>等待所有队列里的任务完成，返回剩余未完成任务数(0 表示已空闲)。</summary> |
| `bool WaitIdle(TimeSpan timeout)` | 1105 | summary>等待直到队列空了。</summary> |
| `JobStats GetStats()` | 1115 | summary>获取统计信息。</summary> |
| `void ResetStats()` | 1133 | summary>重置统计。</summary> |
| `(int id, long jobs, double activeMs, double idleMs, double utilization)[] GetWorkerStats()` | 1142 | summary>获取各worker的统计信息。</summary> |
| `string GenerateReport()` | 1165 | summary>生成统计报告字符串。</summary> |

#### `YamaEngine.Physics.JobNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Job依赖节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IPhysicsJob Job` | 1197 |  |
| `List<JobNode> Dependencies = new()` | 1198 |  |
| `List<JobNode> Dependents = new()` | 1199 |  |
| `JobState State = JobState.Created` | 1200 |  |
| `int UnresolvedDependencies` | 1201 |  |
| `JobNode(IPhysicsJob job)` | 1203 |  |

#### `YamaEngine.Physics.JobGraph`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1210`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Job依赖图。管理job之间的执行顺序。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeCount` | 1217 |  |
| `JobGraph(PhysicsJobSystem system)` | 1219 |  |
| `JobNode AddNode(string key, IPhysicsJob job)` | 1225 | summary>添加一个job节点。</summary> |
| `void AddDependency(string dependent, string dependsOn)` | 1235 | summary>添加依赖关系: dependsOn 必须在 dependent 之前执行。</summary> |
| `void Execute()` | 1247 | summary>执行整个图。</summary> |
| `void Dispose()` | 1307 |  |

#### `YamaEngine.Physics.PhysicsPipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1320`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理步进流水线。把一帧的物理模拟拆成多个阶段并行执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 1343 |  |
| `float LinearDamping = 0.01f` | 1344 |  |
| `float AngularDamping = 0.05f` | 1345 |  |
| `float LinearSleepThreshold = 0.05f` | 1346 |  |
| `float AngularSleepThreshold = 0.1f` | 1347 |  |
| `float SleepTime = 1f` | 1348 |  |
| `float AabbMargin = 0.05f` | 1349 |  |
| `int SolverIterations = 8` | 1350 |  |

#### `YamaEngine.Physics.PipelineStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TotalTimeMs` | 1355 |  |
| `double BroadphaseTimeMs` | 1356 |  |
| `double NarrowphaseTimeMs` | 1357 |  |
| `double SolverTimeMs` | 1358 |  |
| `double IntegrateTimeMs` | 1359 |  |
| `double SleepTimeMs` | 1360 |  |
| `int BodyCount` | 1361 |  |
| `int ContactCount` | 1362 |  |
| `int SleepingCount` | 1363 |  |
| `PipelineStats Stats` | 1365 |  |
| `PhysicsPipeline(PhysicsJobSystem jobSystem)` | 1367 |  |
| `void SetBodies(int count)` | 1373 | summary>设置body数据。</summary> |
| `void Step(float dt)` | 1404 | summary>执行一次物理步进。</summary> |
| `ReadOnlySpan<Vector3> Positions` | 1537 | summary>获取body数据(只读)。</summary> |
| `ReadOnlySpan<Quaternion> Orientations` | 1538 |  |
| `ReadOnlySpan<Vector3> Velocities` | 1539 |  |
| `ReadOnlySpan<Vector3> AngularVelocities` | 1540 |  |
| `ReadOnlySpan<Vector3> AabbMin` | 1541 |  |
| `ReadOnlySpan<Vector3> AabbMax` | 1542 |  |
| `ReadOnlySpan<bool> Sleeping` | 1543 |  |
| `void SetBodyState(int index, Vector3 pos, Quaternion rot, Vector3 vel,` | 1546 | summary>设置body状态。</summary> |
| `void ApplyForce(int index, Vector3 force)` | 1559 | summary>施加力。</summary> |
| `void ApplyTorque(int index, Vector3 torque)` | 1566 | summary>施加扭矩。</summary> |
| `void ClearForces()` | 1573 | summary>清空所有力和扭矩。</summary> |
| `void WakeAll()` | 1583 | summary>唤醒所有body。</summary> |
| `void Dispose()` | 1592 |  |

#### `YamaEngine.Physics.ScheduleStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1603`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>任务调度策略。</summary>

#### `YamaEngine.Physics.JobScheduler`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>任务调度器。根据策略把任务分配给worker。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScheduleStrategy Strategy` | 1622 |  |
| `int TargetBatchSize` | 1628 |  |
| `JobScheduler(PhysicsJobSystem system)` | 1634 |  |
| `void ScheduleIslandIntegration(List<(int islandId, int bodyCount)> islands,` | 1640 | summary>调度一批岛屿积分任务。</summary> |

#### `YamaEngine.Physics.SimpleActionJob`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1728`
- 继承/泛型尾缀：`: IPhysicsJob`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>简单的Action包装job。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1733 |  |
| `JobPriority Priority` | 1734 |  |
| `SimpleActionJob(string name, Action action)` | 1736 |  |
| `void Execute()` | 1742 |  |

#### `YamaEngine.Physics.JobSystemMonitor`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsJobSystem.cs:1750`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Job系统性能监控。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double CurrentUtilization` | 1758 |  |
| `double AvgUtilization` | 1759 |  |
| `double MaxUtilization` | 1760 |  |
| `int PeakQueueLength` | 1761 |  |
| `JobSystemMonitor(PhysicsJobSystem system)` | 1763 |  |
| `void Update()` | 1770 | summary>每帧更新。</summary> |
| `void Reset()` | 1796 | summary>重置。</summary> |
| `double[] GetHistory()` | 1807 | summary>获取利用率历史(用于画图表)。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsLayers.cs`

该文件 27 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Physics.PhysicsLayers`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsLayers.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞层 / 碰撞掩码常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const ushort Default = 1 << 0` | 16 | summary>默认层 (位 0)。</summary> |
| `const ushort Character = 1 << 1` | 19 | summary>角色层 (位 1)。</summary> |
| `const ushort Enemy = 1 << 2` | 22 | summary>敌人层 (位 2)。</summary> |
| `const ushort All = 0xFFFF` | 25 | summary>所有层（全 1 掩码）。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsMaterial.cs`

该文件 594 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.PhysicsMaterialCombineMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsMaterial.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 材质参数组合模式。当两个不同材质的物体发生碰撞时，决定如何从两者的 / 摩擦/弹性值计算出最终使用的接触参数。

#### `YamaEngine.Physics.PhysicsMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsMaterial.cs:42`
- 继承/泛型尾缀：`: IEquatable<PhysicsMaterial>, ICloneable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理材质。描述刚体表面的摩擦、弹性与密度属性，以及碰撞时的组合规则。 / 每个刚体可关联一个 PhysicsMaterial，碰撞求解器根据双方的材质参数

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Friction` | 47 | summary>动摩擦系数 (0=无摩擦/冰面, 1=高摩擦/橡胶)。默认 0.6。</summary> |
| `float StaticFriction` | 50 | summary>静摩擦系数 (0=无摩擦, 1=极高静摩擦)。默认等于动摩擦。</summary> |
| `float RollingFriction` | 53 | summary>滚动摩擦系数（影响滚动刚体的减速）。默认 0.001。</summary> |
| `PhysicsMaterialCombineMode FrictionCombine` | 56 | summary>摩擦组合模式。默认 Average。</summary> |
| `float Restitution` | 61 | summary>恢复系数/弹性 (0=完全非弹性碰撞/泥, 1=完全弹性碰撞/完美弹球)。默认 0.2。</summary> |
| `PhysicsMaterialCombineMode RestitutionCombine` | 64 | summary>弹性组合模式。默认 Average。</summary> |
| `float Density` | 73 | summary> |
| `float ExtraLinearDamping` | 78 | summary>线性阻尼额外系数（叠加到刚体自身的 LinearDamping 上）。默认 0。</summary> |
| `float ExtraAngularDamping` | 81 | summary>角阻尼额外系数（叠加到刚体自身的 AngularDamping 上）。默认 0。</summary> |
| `string Name` | 84 | summary>材质名称（用于调试与序列化）。</summary> |
| `PhysicsMaterial()` | 91 | summary>创建一个默认物理材质（摩擦0.6/弹性0.2/密度1000）。</summary> |
| `PhysicsMaterial(float friction, float restitution, float density = 1000f)` | 94 | summary>创建指定摩擦与弹性的物理材质（密度默认1000）。</summary> |
| `PhysicsMaterial(string name, float friction, float restitution, float density,` | 103 | summary>创建完整参数的物理材质。</summary> |
| `static float CombineFriction(PhysicsMaterial a, PhysicsMaterial b)` | 128 | summary> |
| `static float CombineStaticFriction(PhysicsMaterial a, PhysicsMaterial b)` | 136 | summary>计算两个材质的等效静摩擦系数。</summary> |
| `static float CombineRestitution(PhysicsMaterial a, PhysicsMaterial b)` | 144 | summary>计算两个材质的等效恢复系数（弹性）。</summary> |
| `static float CombineRollingFriction(PhysicsMaterial a, PhysicsMaterial b)` | 152 | summary>计算两个材质的等效滚动摩擦系数（取平均）。</summary> |
| `static ContactMaterialParams ComputeContact(PhysicsMaterial a, PhysicsMaterial b)` | 161 | summary> |
| `float CalculateMass(float volumeCubicMeters)` | 242 | summary>根据密度和体积计算质量 (kg)。</summary> |
| `float CalculateMassSphere(float radius)` | 248 | summary>根据密度和球体半径计算质量。</summary> |
| `float CalculateMassBox(Vector3 halfExtents)` | 255 | summary>根据密度和盒体半尺寸计算质量。</summary> |
| `float CalculateMassCapsule(float radius, float height)` | 262 | summary>根据密度和胶囊体参数计算质量。</summary> |
| `void ApplyToBody(PhysicsWorld world, uint bodyId)` | 280 | summary> |
| `void ApplyToDescriptor(BodyDescriptor descriptor)` | 291 | summary> |
| `void ApplyMassToDescriptor(BodyDescriptor descriptor)` | 304 | summary> |
| `bool Equals(PhysicsMaterial? other)` | 321 |  |
| `override bool Equals(object? obj)` | 333 |  |
| `override int GetHashCode()` | 335 |  |
| `PhysicsMaterial Clone()` | 341 |  |
| `override string ToString()` | 360 |  |
| `static bool operator ==(PhysicsMaterial? left, PhysicsMaterial? right)` | 365 |  |
| `static bool operator !=(PhysicsMaterial? left, PhysicsMaterial? right)` | 368 |  |

#### `YamaEngine.Physics.ContactMaterialParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsMaterial.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 两个材质碰撞后的综合接触参数。由 PhysicsMaterial.ComputeContact 计算得出， / 供碰撞求解器在接触点使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Friction` | 379 | summary>等效动摩擦系数。</summary> |
| `float StaticFriction` | 381 | summary>等效静摩擦系数。</summary> |
| `float Restitution` | 383 | summary>等效恢复系数（弹性）。</summary> |
| `float RollingFriction` | 385 | summary>等效滚动摩擦系数。</summary> |
| `PhysicsMaterialCombineMode CombinedFrictionCombine` | 387 | summary>最终采用的摩擦组合模式。</summary> |
| `PhysicsMaterialCombineMode CombinedRestitutionCombine` | 389 | summary>最终采用的弹性组合模式。</summary> |
| `override string ToString()` | 391 |  |

#### `YamaEngine.Physics.PhysicsMaterialPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsMaterial.cs:403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 预设物理材质库。提供游戏开发中常用的标准材质，可直接使用或作为自定义材质的基础。 / 所有预设均为不可变单例（Clone 后可修改）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly PhysicsMaterial Default = new("Default", 0.6f, 0.2f, 1000f)` | 406 | summary>默认材质：摩擦0.6/弹性0.2/密度1000。</summary> |
| `static readonly PhysicsMaterial Metal = new("Metal", 0.3f, 0.3f, 7800f,` | 409 | summary>金属：摩擦0.3/弹性0.3/密度7800（铁密度）。</summary> |
| `static readonly PhysicsMaterial PolishedMetal = new("PolishedMetal", 0.15f, 0.4f, 7800f,` | 413 | summary>抛光金属：摩擦0.15/弹性0.4/密度7800。</summary> |
| `static readonly PhysicsMaterial Wood = new("Wood", 0.5f, 0.25f, 600f,` | 417 | summary>木材：摩擦0.5/弹性0.25/密度600。</summary> |
| `static readonly PhysicsMaterial Rubber = new("Rubber", 0.9f, 0.8f, 1100f,` | 421 | summary>橡胶：摩擦0.9/弹性0.8/密度1100。高摩擦高弹性。</summary> |
| `static readonly PhysicsMaterial Ice = new("Ice", 0.02f, 0.1f, 920f,` | 425 | summary>冰：摩擦0.02/弹性0.1/密度920。极低摩擦。</summary> |
| `static readonly PhysicsMaterial Concrete = new("Concrete", 0.7f, 0.15f, 2400f,` | 430 | summary>混凝土：摩擦0.7/弹性0.15/密度2400。</summary> |
| `static readonly PhysicsMaterial Glass = new("Glass", 0.4f, 0.5f, 2500f,` | 434 | summary>玻璃：摩擦0.4/弹性0.5/密度2500。</summary> |
| `static readonly PhysicsMaterial Flesh = new("Flesh", 0.8f, 0.05f, 1050f,` | 438 | summary>肉体/皮革：摩擦0.8/弹性0.05/密度1050。近水密度，几乎无弹性。</summary> |
| `static readonly PhysicsMaterial Grass = new("Grass", 0.6f, 0.2f, 1200f,` | 442 | summary>草地：摩擦0.6/弹性0.2/密度1200。</summary> |
| `static readonly PhysicsMaterial Sand = new("Sand", 0.65f, 0.05f, 1600f,` | 446 | summary>沙地：摩擦0.65/弹性0.05/密度1600。低弹性高摩擦。</summary> |
| `static readonly PhysicsMaterial Mud = new("Mud", 0.5f, 0.02f, 1700f,` | 450 | summary>泥地：摩擦0.5/弹性0.02/密度1700。极低弹性。</summary> |
| `static readonly PhysicsMaterial Plastic = new("Plastic", 0.5f, 0.35f, 950f,` | 454 | summary>塑料：摩擦0.5/弹性0.35/密度950。</summary> |
| `static readonly PhysicsMaterial Sponge = new("Sponge", 0.7f, 0.1f, 50f,` | 458 | summary>海绵：摩擦0.7/弹性0.1/密度50。极低密度。</summary> |
| `static readonly PhysicsMaterial Frictionless = new("Frictionless", 0f, 0f, 1000f,` | 462 | summary>无摩擦材质（用于零摩擦轨道/导轨）：摩擦0/弹性0/密度1000。</summary> |
| `static readonly PhysicsMaterial Bouncy = new("Bouncy", 0.3f, 1.0f, 1200f,` | 468 | summary>完美弹性材质（用于弹球/弹力球）：摩擦0.3/弹性1.0/密度1200。</summary> |
| `static PhysicsMaterial? FindByName(string name)` | 474 | summary> |
| `static IReadOnlyList<PhysicsMaterial> All` | 499 | summary>获取全部预设材质的只读列表。</summary> |

#### `YamaEngine.Physics.PhysicsMaterialTable`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsMaterial.cs:514`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理材质注册表。管理命名材质的注册、查找与碰撞材质对缓存。 / 使用双字典加速材质对（A,B）的接触参数查询，避免每次碰撞重复计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(string name, PhysicsMaterial material)` | 520 | summary>注册一个命名材质。同名材质会被覆盖。</summary> |
| `PhysicsMaterial? Find(string name)` | 529 | summary>按名称查找材质。找不到返回 null。</summary> |
| `bool Remove(string name)` | 533 | summary>移除一个材质。</summary> |
| `int Count` | 541 | summary>已注册材质数量。</summary> |
| `IEnumerable<string> MaterialNames` | 544 | summary>获取全部已注册材质名。</summary> |
| `ContactMaterialParams GetContactParams(string nameA, string nameB)` | 550 | summary> |
| `ContactMaterialParams GetContactParams(PhysicsMaterial a, PhysicsMaterial b)` | 560 | summary> |
| `void RegisterAllPresets()` | 581 | summary>注册全部预设材质到注册表。</summary> |
| `void Clear()` | 588 | summary>清空全部材质与缓存。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsOptimizationSystem.cs`

该文件 2049 行；下列 19 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Physics.CcdMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>CCD方法类型。</summary>

#### `YamaEngine.Physics.CcdConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>CCD配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CcdMethod Method = CcdMethod.SphereSweep` | 55 | summary>全局CCD方法。</summary> |
| `float VelocityThreshold = 5f` | 58 | summary>启用CCD的速度阈值。速度低于此值的body不做CCD。</summary> |
| `float Precision = 0.9f` | 61 | summary>CCD的精度(0-1)。越高越精确但越慢。</summary> |
| `int MaxIterations = 16` | 64 | summary>最大CCD迭代次数。</summary> |
| `int MaxSubsteps = 8` | 67 | summary>最大子步数量。</summary> |
| `float MinSubstepTime = 1f / 240f` | 70 | summary>最小子步时间。</summary> |
| `float PenetrationTolerance = 0.01f` | 73 | summary>穿透容差。</summary> |
| `float ConservativeFactor = 1.1f` | 76 | summary>球面扫掠的保守系数(>1表示更保守)。</summary> |
| `bool DecelerateBeforeImpact = false` | 79 | summary>是否在碰撞前减速(而不是瞬间停止)。</summary> |
| `float DecelerationFactor = 0.5f` | 82 | summary>减速系数。</summary> |
| `bool RecordEvents = true` | 85 | summary>是否记录CCD的碰撞事件。</summary> |
| `int MaxRecordedEvents = 1000` | 88 | summary>最大事件记录数量。</summary> |
| `static CcdConfig Default` | 90 |  |
| `static CcdConfig HighPrecision` | 91 |  |
| `static CcdConfig Fast` | 98 |  |

#### `YamaEngine.Physics.CcdResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>CCD查询结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasCollision` | 111 | summary>是否检测到碰撞。</summary> |
| `float TimeOfImpact` | 114 | summary>碰撞时刻(Time of Impact)，相对于本帧开始的时间。</summary> |
| `Vector3 ContactPoint` | 117 | summary>碰撞点(世界坐标)。</summary> |
| `Vector3 ContactNormal` | 120 | summary>碰撞法线。</summary> |
| `float PenetrationDepth` | 123 | summary>穿透深度。</summary> |
| `CcdMethod Method` | 126 | summary>使用的检测方法。</summary> |
| `int Iterations` | 129 | summary>实际迭代次数。</summary> |
| `long TimeMicroseconds` | 132 | summary>检测耗时(微秒)。</summary> |
| `int BodyIdA` | 135 | summary>参与碰撞的两个body id。</summary> |
| `int BodyIdB` | 136 |  |
| `static CcdResult NoCollision` | 138 |  |

#### `YamaEngine.Physics.CcdEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>CCD事件(记录一次CCD检测到的碰撞)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIdA` | 148 |  |
| `int BodyIdB` | 149 |  |
| `float TimeOfImpact` | 150 |  |
| `Vector3 ContactPoint` | 151 |  |
| `Vector3 ContactNormal` | 152 |  |
| `float SpeedAtImpact` | 153 |  |
| `float FrameTime` | 154 |  |
| `double Timestamp` | 155 |  |
| `CcdMethod Method` | 156 |  |

#### `YamaEngine.Physics.ContinuousCollisionDetector`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 连续碰撞检测器。防止快速移动的物体穿透。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CcdConfig Config` | 176 |  |
| `IReadOnlyList<CcdEvent> Events` | 182 |  |
| `long TotalChecks` | 183 |  |
| `long TotalCollisions` | 184 |  |
| `double AvgTimeMs` | 185 |  |
| `double MaxTimeMs` | 186 |  |
| `void EnableCcd(int bodyId)` | 193 | summary>给body启用CCD。</summary> |
| `void DisableCcd(int bodyId)` | 199 | summary>给body禁用CCD。</summary> |
| `bool IsCcdEnabled(int bodyId)` | 205 | summary>检查body是否启用了CCD。</summary> |
| `void ClearCcdEnabled()` | 211 | summary>清除所有CCD启用。</summary> |
| `CcdResult ComputeSphereSphereToi(` | 221 | summary>计算两个球体的Time of Impact。</summary> |
| `CcdResult ComputeSpherePlaneToi(` | 331 | summary>计算球体与静态平面的Time of Impact。</summary> |
| `CcdResult ComputeSphereAabbToi(` | 417 | summary>计算球体扫掠与AABB的碰撞。</summary> |
| `CcdResult ComputeAabbAabbToi(` | 520 | summary>计算两个AABB的扫掠碰撞。</summary> |
| `CcdResult ComputeGenericToi(` | 627 | summary>通用的ToI计算(用二分法/牛顿法)。</summary> |
| `int ComputeSubstepCount(float dt, float maxVelocity, float minBodySize)` | 698 | summary>计算需要的子步数量。</summary> |
| `void SubstepUpdate(float dt, Action<float> stepCallback)` | 711 | summary>子步进更新。把一帧拆成多个子步执行。</summary> |
| `void AdaptiveSubstep(float dt, float maxSpeed, float minBodyRadius,` | 726 | summary>自适应子步进。根据当前最大速度决定子步数量。</summary> |
| `void RecordEvent(CcdEvent evt)` | 745 | summary>记录CCD事件。</summary> |
| `void ClearEvents()` | 756 | summary>清空事件。</summary> |
| `void ResetStats()` | 762 | summary>重置统计。</summary> |
| `string GenerateReport()` | 781 | summary>生成统计报告。</summary> |

#### `YamaEngine.Physics.SweepResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:799`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>形状扫掠结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasHit` | 801 |  |
| `float HitFraction;    // 0-1` | 802 |  |
| `Vector3 HitPoint` | 803 |  |
| `Vector3 HitNormal` | 804 |  |
| `float HitDistance` | 805 |  |
| `int HitBodyId` | 806 |  |

#### `YamaEngine.Physics.SweepTester`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:810`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>扫掠检测器。对各种形状做扫掠测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SweepResult SphereSweep(` | 813 | summary>球体扫掠。</summary> |
| `static SweepResult AabbSweep(` | 847 | summary>AABB扫掠。</summary> |

#### `YamaEngine.Physics.PhysicsLOD`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:918`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理LOD(细节层次)级别。</summary>

#### `YamaEngine.Physics.LODConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:931`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>LOD配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsLOD DefaultLOD = PhysicsLOD.High` | 933 |  |
| `bool DistanceBasedLOD = true` | 936 | summary>根据距离决定LOD。</summary> |
| `float MediumDistance = 30f` | 939 | summary>LOD切换距离。</summary> |
| `float LowDistance = 60f` | 940 |  |
| `float VeryLowDistance = 100f` | 941 |  |
| `bool ScreenSizeBasedLOD = false` | 944 | summary>根据屏幕大小决定LOD。</summary> |
| `int HighIterations = 10` | 947 | summary>各LOD级别的求解器迭代次数。</summary> |
| `int MediumIterations = 6` | 948 |  |
| `int LowIterations = 3` | 949 |  |
| `int VeryLowIterations = 1` | 950 |  |
| `int HighSubsteps = 4` | 953 | summary>各LOD级别的子步数量。</summary> |
| `int MediumSubsteps = 2` | 954 |  |
| `int LowSubsteps = 1` | 955 |  |
| `int VeryLowSubsteps = 1` | 956 |  |
| `bool HighCcd = true` | 959 | summary>各LOD是否启用CCD。</summary> |
| `bool MediumCcd = false` | 960 |  |
| `bool LowCcd = false` | 961 |  |
| `bool VeryLowCcd = false` | 962 |  |
| `int GetIterations(PhysicsLOD lod)` | 965 | summary>获取指定LOD的迭代次数。</summary> |
| `int GetSubsteps(PhysicsLOD lod)` | 975 | summary>获取指定LOD的子步数量。</summary> |
| `bool GetCcdEnabled(PhysicsLOD lod)` | 985 | summary>获取指定LOD是否启用CCD。</summary> |
| `PhysicsLOD GetLODByDistance(float distance)` | 995 | summary>根据距离获取LOD。</summary> |

#### `YamaEngine.Physics.BodyLODInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1005`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>Body的LOD信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 1007 |  |
| `PhysicsLOD CurrentLOD` | 1008 |  |
| `float DistanceToCamera` | 1009 |  |
| `float ScreenSize` | 1010 |  |
| `bool IsImportant;  // 玩家、重要物体永远High` | 1011 |  |
| `int LastUpdateFrame` | 1012 |  |

#### `YamaEngine.Physics.PhysicsOptimizationSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1018`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理优化系统。管理LOD、时间步优化、空间哈希等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LODConfig LODConfig` | 1029 |  |
| `Vector3 CameraPosition` | 1030 |  |
| `float CameraFov` | 1031 |  |
| `int FrameNumber` | 1032 |  |
| `long TotalOptimizationTimeMs` | 1033 |  |
| `int BodiesOptimized` | 1034 |  |
| `int BodiesSimplified` | 1035 |  |
| `void RegisterBody(int bodyId, bool isImportant = false)` | 1042 | summary>注册body到LOD系统。</summary> |
| `void UnregisterBody(int bodyId)` | 1053 | summary>注销body。</summary> |
| `void SetBodyImportant(int bodyId, bool important)` | 1059 | summary>设置body为重要(永远High LOD)。</summary> |
| `void UpdateLODs(Dictionary<int, Vector3> bodyPositions)` | 1069 | summary>更新所有body的LOD。</summary> |
| `PhysicsLOD GetBodyLOD(int bodyId)` | 1104 | summary>获取body的LOD。</summary> |
| `int GetBodyIterations(int bodyId)` | 1112 | summary>获取body的迭代次数。</summary> |
| `int GetBodySubsteps(int bodyId)` | 1118 | summary>获取body的子步数量。</summary> |
| `bool GetBodyCcdEnabled(int bodyId)` | 1124 | summary>获取body是否启用CCD。</summary> |
| `(int high, int medium, int low, int veryLow) GetLODCounts()` | 1130 | summary>获取各LOD级别的body数量。</summary> |
| `float ComputeOptimalTimestep(float targetFps, float maxVelocity,` | 1151 | summary>计算最优时间步。</summary> |
| `int ComputeOptimalSubsteps(float dt, float maxVelocity, float minBodySize)` | 1169 | summary>计算需要的子步数量。</summary> |

#### `YamaEngine.Physics.SpatialHash`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>空间哈希。用于快速邻居查询。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize` | 1189 |  |
| `int CellCount` | 1190 |  |
| `SpatialHash(float cellSize = 4f)` | 1192 |  |
| `void Insert(int bodyId, Vector3 position)` | 1208 | summary>添加body。</summary> |
| `void Update(int bodyId, Vector3 newPosition)` | 1221 | summary>更新body位置。</summary> |
| `void Remove(int bodyId)` | 1235 | summary>移除body。</summary> |
| `List<int> QueryNearby(Vector3 position, int radius = 1)` | 1249 | summary>查询某个位置附近的body。</summary> |
| `List<int> QueryAABB(Vector3 min, Vector3 max)` | 1276 | summary>查询AABB范围内的body。</summary> |
| `void Clear()` | 1306 | summary>清空。</summary> |
| `List<(Vector3 center, int bodyCount)> GetCellInfo()` | 1313 | summary>获取所有cell的信息(调试用)。</summary> |
| `SpatialHash Hash` | 1333 | summary>空间哈希实例。</summary> |
| `PhysicsOptimizationSystem(float hashCellSize = 4f)` | 1336 | summary>创建优化系统。</summary> |

#### `YamaEngine.Physics.StabilityParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>稳定化参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PositionCorrectionFactor` | 1349 | summary>位置修正系数。</summary> |
| `float PositionSlop` | 1351 | summary>位置修正slop。</summary> |
| `float VelocityCorrectionFactor` | 1353 | summary>速度修正系数。</summary> |
| `float VelocitySlop` | 1355 | summary>速度slop。</summary> |
| `float MaxPositionCorrection` | 1357 | summary>最大位置修正。</summary> |
| `float MaxVelocityCorrection` | 1359 | summary>最大速度修正。</summary> |
| `bool EnablePseudoVelocity` | 1361 | summary>是否启用伪速度(Pseudo Velocity)。</summary> |
| `bool EnableWarmStarting` | 1363 | summary>是否启用预热(warm starting)。</summary> |
| `float WarmStartingFactor` | 1365 | summary>预热系数。</summary> |
| `static StabilityParams Default` | 1367 |  |
| `void StabilizeBody(` | 1382 | summary>对刚体做稳定性优化。</summary> |
| `Vector3 ComputePositionCorrection(` | 1416 | summary>位置修正(Baumgarte)。</summary> |

#### `YamaEngine.Physics.PredictCorrectState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1435`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>预测-校正积分器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PredictedPosition` | 1437 |  |
| `Quaternion PredictedOrientation` | 1438 |  |
| `Vector3 PredictedVelocity` | 1439 |  |
| `Vector3 PredictedAngularVelocity` | 1440 |  |
| `Vector3 CorrectedPosition` | 1441 |  |
| `Quaternion CorrectedOrientation` | 1442 |  |
| `Vector3 CorrectedVelocity` | 1443 |  |
| `Vector3 CorrectedAngularVelocity` | 1444 |  |
| `void PredictStep(` | 1448 | summary>预测步: 用当前速度预测下一步位置。</summary> |
| `void CorrectStep(` | 1479 | summary>校正步: 根据碰撞结果修正预测的位置和速度。</summary> |

#### `YamaEngine.Physics.CollisionPair`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1494`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞对(用于管理持久碰撞信息)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 1496 |  |
| `int BodyB` | 1497 |  |
| `Vector3 LastContactPoint` | 1498 |  |
| `Vector3 LastContactNormal` | 1499 |  |
| `float LastNormalImpulse` | 1500 |  |
| `float LastTangentImpulse` | 1501 |  |
| `int FramesSinceLastContact` | 1502 |  |
| `bool IsActive` | 1503 |  |
| `long PairKey` | 1505 |  |
| `void UpdateCollisionPairs(List<(int a, int b, Vector3 point, Vector3 normal)> currentContacts)` | 1511 | summary>更新持久碰撞对。</summary> |
| `int PersistentPairCount` | 1559 | summary>获取持久碰撞对的数量。</summary> |
| `CollisionPair? GetPersistentPair(int bodyA, int bodyB)` | 1562 | summary>获取持久碰撞对(用于warm starting)。</summary> |

#### `YamaEngine.Physics.TuningAdvice`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1575`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能调优建议。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ReduceIterations` | 1577 |  |
| `bool IncreaseIterations` | 1578 |  |
| `bool EnableSleeping` | 1579 |  |
| `bool DisableCcdForSlowBodies` | 1580 |  |
| `bool UseSimplerShapes` | 1581 |  |
| `bool ReduceSubsteps` | 1582 |  |
| `bool IncreaseBroadphaseEfficiency` | 1583 |  |
| `string Description` | 1584 |  |
| `static TuningAdvice None` | 1586 |  |
| `TuningAdvice GetTuningAdvice(` | 1590 | summary>根据性能数据给出调优建议。</summary> |
| `void ResetStats()` | 1654 | summary>重置统计。</summary> |
| `string GenerateReport()` | 1662 | summary>生成报告。</summary> |

#### `YamaEngine.Physics.SleepManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1679`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>休眠管理器。管理body的休眠和唤醒。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LinearSleepThreshold = 0.05f;     // m/s` | 1685 |  |
| `float AngularSleepThreshold = 0.1f;      // rad/s` | 1686 |  |
| `float SleepTimeThreshold = 1f;           // 秒` | 1687 |  |
| `float WakeUpRadius = 2f;                  // 唤醒半径` | 1688 |  |
| `float EnergySleepThreshold = 0.005f` | 1691 | summary>能量休眠阈值。</summary> |
| `bool SleepEnabled = true` | 1694 | summary>是否启用休眠。</summary> |
| `SleepManager(SleepSettings settings)` | 1697 | summary>初始化（读取休眠配置）。</summary> |
| `int SleepingCount` | 1706 |  |
| `int TrackedCount` | 1707 |  |
| `void Register(int bodyId)` | 1710 | summary>注册body。</summary> |
| `void Unregister(int bodyId)` | 1716 | summary>注销body。</summary> |
| `void SetNeverSleep(int bodyId, bool neverSleep)` | 1724 | summary>设置body不允许休眠。</summary> |
| `void Update(int bodyId, Vector3 velocity, Vector3 angularVelocity, float dt)` | 1739 | summary>更新休眠状态。</summary> |
| `bool IsSleeping(int bodyId)` | 1769 | summary>检查body是否在休眠。</summary> |
| `void WakeUp(int bodyId)` | 1775 | summary>唤醒body。</summary> |
| `void WakeUpInRange(Dictionary<int, Vector3> positions, Vector3 center, float radius)` | 1782 | summary>唤醒指定范围内的所有body。</summary> |
| `void WakeUpAll()` | 1795 | summary>唤醒所有body。</summary> |
| `void WakeUpAll(List<RigidBody> bodies)` | 1805 | summary>唤醒所有刚体（同步置为清醒状态）。</summary> |
| `void WakeOnCollision(RigidBody bodyA, RigidBody bodyB)` | 1821 | summary>碰撞发生时唤醒两个刚体。</summary> |
| `void UpdateSleep(List<RigidBody> bodies, float dt)` | 1836 | summary>根据速度更新一批刚体的休眠状态。</summary> |
| `void Reset()` | 1879 | summary>重置休眠管理器。</summary> |
| `IEnumerable<int> GetSleepingBodies()` | 1887 | summary>获取所有休眠body的id。</summary> |
| `void Clear()` | 1893 | summary>清空所有数据。</summary> |

#### `YamaEngine.Physics.ShapeSimplifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1906`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>碰撞形状简化器。把复杂形状简化为简单形状以提升性能。</summary>

#### `YamaEngine.Physics.SimplifyStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsOptimizationSystem.cs:1909`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>简化策略。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (Vector3 center, float radius) SimplifyToSphere(Vector3[] vertices)` | 1924 | summary>把凸包简化为包围球。</summary> |
| `static (Vector3 min, Vector3 max) SimplifyToBox(Vector3[] vertices)` | 1946 | summary>把凸包简化为AABB。</summary> |
| `static (Vector3 center, Vector3 axis, float radius, float halfHeight) SimplifyToCapsule(` | 1962 | summary>把凸包简化为胶囊(近似)。</summary> |
| `static Vector3[] SimplifyConvexHull(Vector3[] vertices, int targetCount)` | 2000 | summary>凸包顶点数量简化(降采样)。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsProfiler.cs`

该文件 1001 行；下列 16 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.Physics.ProfileSectionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能分析节段类型。</summary>

#### `YamaEngine.Physics.ProfileEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能统计条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 63 |  |
| `ProfileSectionType Type` | 64 |  |
| `double TotalTimeMs` | 65 |  |
| `double MaxTimeMs` | 66 |  |
| `double MinTimeMs = double.MaxValue` | 67 |  |
| `long CallCount` | 68 |  |
| `long FrameCount` | 69 |  |
| `double LastTimeMs` | 70 |  |
| `double AvgTimeMs` | 71 |  |
| `DateTime FirstRecord` | 72 |  |
| `DateTime LastRecord` | 73 |  |
| `ProfileEntry(string name, ProfileSectionType type)` | 75 |  |
| `void Record(double timeMs)` | 83 |  |
| `void Reset()` | 94 |  |

#### `YamaEngine.Physics.FrameStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>帧统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 111 |  |
| `double TotalTimeMs` | 112 |  |
| `double BroadphaseMs` | 113 |  |
| `double NarrowphaseMs` | 114 |  |
| `double SolverMs` | 115 |  |
| `double IntegrationMs` | 116 |  |
| `double OtherMs` | 117 |  |
| `int BodyCount` | 118 |  |
| `int ActiveBodyCount` | 119 |  |
| `int ContactCount` | 120 |  |
| `int ConstraintCount` | 121 |  |
| `int IslandCount` | 122 |  |
| `int PairCount` | 123 |  |
| `long MemoryUsageBytes` | 124 |  |
| `DateTime Timestamp` | 125 |  |

#### `YamaEngine.Physics.CounterEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>计数器条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 131 |  |
| `long Value` | 132 |  |
| `long MinValue = long.MaxValue` | 133 |  |
| `long MaxValue` | 134 |  |
| `long TotalValue` | 135 |  |
| `long SampleCount` | 136 |  |
| `double AvgValue` | 137 |  |
| `CounterEntry(string name)` | 139 |  |
| `void Set(long value)` | 141 |  |
| `void Increment(long delta = 1)` | 150 |  |
| `void Reset()` | 155 |  |

#### `YamaEngine.Physics.ProfileScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:168`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 作用域计时器。用using语法自动计时段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProfileScope(PhysicsProfiler profiler, string name, ProfileSectionType type)` | 176 |  |
| `void Dispose()` | 185 |  |

#### `YamaEngine.Physics.PhysicsProfiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理性能分析器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<FrameStats>? FrameCompleted` | 219 |  |
| `event Action<string, ProfileSectionType, double>? SectionRecorded` | 220 |  |
| `event Action<string, long>? CounterChanged` | 221 |  |
| `bool Enabled` | 223 |  |
| `int FrameCount` | 228 |  |
| `int HistoryCount` | 229 |  |
| `long CurrentMemoryBytes` | 230 |  |
| `long PeakMemoryBytes` | 231 |  |
| `long BaselineMemoryBytes` | 232 |  |
| `PhysicsProfiler(int maxFrameHistory = 300)` | 234 |  |
| `void BeginFrame()` | 245 | summary>开始一帧。</summary> |
| `void EndFrame()` | 259 | summary>结束一帧。</summary> |
| `void RecordSection(string name, ProfileSectionType type, double timeMs)` | 292 | summary>记录section耗时。</summary> |
| `ProfileScope BeginScope(string name, ProfileSectionType type = ProfileSectionType.Custom)` | 332 | summary>开始一个作用域(用using语法)。</summary> |
| `void BeginManualScope(string name, ProfileSectionType type = ProfileSectionType.Custom)` | 339 | summary>开始计时(手动)。</summary> |
| `void EndManualScope()` | 346 | summary>结束计时(手动)。</summary> |
| `void SetCounter(string name, long value)` | 360 | summary>设置计数器值。</summary> |
| `void IncrementCounter(string name, long delta = 1)` | 376 | summary>增加计数器。</summary> |
| `CounterEntry? GetCounter(string name)` | 391 | summary>获取计数器。</summary> |
| `void SetBodyCount(int count)` | 401 | summary>设置当前帧的body数。</summary> |
| `void SetActiveBodyCount(int count)` | 402 |  |
| `void SetContactCount(int count)` | 403 |  |
| `void SetConstraintCount(int count)` | 404 |  |
| `void SetIslandCount(int count)` | 405 |  |
| `void SetPairCount(int count)` | 406 |  |
| `string GenerateReport(int lastNFrames = 60)` | 413 | summary>生成文本报告。</summary> |
| `FrameStats[] GetRecentFrames(int count)` | 498 | summary>获取最近N帧的统计。</summary> |
| `IReadOnlyDictionary<string, ProfileEntry> GetSections()` | 508 | summary>获取所有section。</summary> |
| `IReadOnlyDictionary<string, CounterEntry> GetCounters()` | 511 | summary>获取所有计数器。</summary> |
| `void Reset()` | 518 | summary>重置所有统计。</summary> |
| `void Clear()` | 534 | summary>清除所有section和counter。</summary> |
| `string ExportCSV()` | 550 | summary>导出为CSV。</summary> |
| `string ExportSectionsCSV()` | 567 | summary>导出section统计为CSV。</summary> |

#### `YamaEngine.Physics.PerformanceWarningType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:584`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能警告类型。</summary>

#### `YamaEngine.Physics.PerformanceWarning`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:600`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能警告。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PerformanceWarningType Type` | 602 |  |
| `string Message` | 603 |  |
| `double Value` | 604 |  |
| `double Threshold` | 605 |  |
| `int FrameIndex` | 606 |  |
| `DateTime Timestamp` | 607 |  |

#### `YamaEngine.Physics.PerformanceWarningConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:611`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能警告配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double FrameTimeThreshold = 20.0;       // ms` | 613 |  |
| `double BroadphaseThreshold = 5.0` | 614 |  |
| `double NarrowphaseThreshold = 8.0` | 615 |  |
| `double SolverThreshold = 6.0` | 616 |  |
| `double IntegrationThreshold = 3.0` | 617 |  |
| `int MaxBodies = 20000` | 618 |  |
| `int MaxContacts = 50000` | 619 |  |
| `int MaxPairs = 100000` | 620 |  |
| `double MemoryThresholdMB = 500.0` | 621 |  |
| `double SpikeMultiplier = 3.0;           // 超过平均N倍算spike` | 622 |  |
| `bool EnableWarnings = true` | 623 |  |

#### `YamaEngine.Physics.PerformanceWarningSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:627`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能警告系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PerformanceWarningConfig Config` | 636 |  |
| `event Action<PerformanceWarning>? WarningRaised` | 642 |  |
| `PerformanceWarningSystem(PhysicsProfiler profiler)` | 644 |  |
| `PerformanceWarning[] GetWarnings()` | 731 |  |
| `int WarningCount` | 732 |  |
| `void ClearWarnings()` | 733 |  |

#### `YamaEngine.Physics.PhysicsProfilerExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:741`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能分析扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static double Time(this PhysicsProfiler profiler, string name, Action action)` | 744 | summary>用scope计时一段代码。</summary> |
| `static (T result, double ms) Time<T>(this PhysicsProfiler profiler, string name, Func<T> func)` | 755 | summary>用scope计时并返回结果。</summary> |
| `static ProfileScope BroadphaseScope(this PhysicsProfiler p)` | 766 | summary>开始一个标准section。</summary> |
| `static ProfileScope NarrowphaseScope(this PhysicsProfiler p)` | 769 |  |
| `static ProfileScope SolverScope(this PhysicsProfiler p)` | 772 |  |
| `static ProfileScope IntegrationScope(this PhysicsProfiler p)` | 775 |  |
| `static ProfileScope SleepScope(this PhysicsProfiler p)` | 778 |  |
| `static ProfileScope IslandScope(this PhysicsProfiler p)` | 781 |  |
| `static ProfileScope CCDScope(this PhysicsProfiler p)` | 784 |  |

#### `YamaEngine.Physics.GlobalProfiler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:795`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 全局Profiler实例。简单使用时直接用这个。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysicsProfiler Instance` | 800 |  |
| `static ProfileScope Scope(string name, ProfileSectionType type = ProfileSectionType.Custom)` | 815 |  |
| `static void BeginFrame()` | 820 |  |
| `static void EndFrame()` | 821 |  |
| `static void SetCounter(string name, long value)` | 822 |  |
| `static void IncrementCounter(string name, long delta = 1)` | 823 |  |
| `static string Report()` | 824 |  |

#### `YamaEngine.Physics.HotspotAnalyzer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:832`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>热点分析。找出最耗时的section。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HotspotAnalyzer(PhysicsProfiler profiler)` | 837 |  |
| `List<HotspotInfo> Analyze(int topN = 10)` | 843 | summary>分析热点。</summary> |
| `string GenerateReport()` | 872 |  |

#### `YamaEngine.Physics.HotspotInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:887`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>热点信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 889 |  |
| `ProfileSectionType Type` | 890 |  |
| `double TotalMs` | 891 |  |
| `double AvgMs` | 892 |  |
| `double MaxMs` | 893 |  |
| `long CallCount` | 894 |  |
| `double Percentage` | 895 |  |

#### `YamaEngine.Physics.PerformanceTarget`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:903`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能目标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TargetFrameTime = 16.67;     // 60FPS` | 905 |  |
| `double MaxFrameTime = 33.33;        // 最低30FPS` | 906 |  |
| `double TargetBroadphase = 2.0` | 907 |  |
| `double TargetNarrowphase = 4.0` | 908 |  |
| `double TargetSolver = 3.0` | 909 |  |
| `double TargetIntegration = 1.0` | 910 |  |
| `int TargetBodyCount = 5000` | 911 |  |
| `int TargetContactCount = 10000` | 912 |  |
| `PerformanceTarget()` | 914 |  |
| `static PerformanceTarget VR` | 916 |  |
| `static PerformanceTarget Mobile` | 926 |  |

#### `YamaEngine.Physics.PerformanceTargetChecker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsProfiler.cs:940`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>性能目标检查器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PerformanceTarget Target` | 948 |  |
| `double ComplianceRate` | 953 |  |
| `PerformanceTargetChecker(PhysicsProfiler profiler, PerformanceTarget target)` | 955 |  |
| `string GenerateReport()` | 974 |  |

### 源文件 `YamaEngine/Physics/PhysicsRenderBridge.cs`

该文件 127 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.Assets`

#### `YamaEngine.Physics.PhysicsRenderBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsRenderBridge.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理→渲染桥接器。维护物理体索引与场景对象实例的映射, / 在物理步进完成后批量同步变换数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsRenderBridge(PhysicsWorldReal physicsWorld, AssetDatabase? assets = null)` | 39 | summary> |
| `void Register(int bodyIndex, SceneObject sceneObject)` | 50 | summary> |
| `void Register(int bodyIndex, PhysicsRenderTarget renderTarget)` | 61 | summary> |
| `void Unregister(int bodyIndex)` | 70 | summary> |
| `void Clear()` | 78 | summary> |
| `int Count` | 86 | summary> |
| `void SyncTransforms()` | 92 | summary> |

### 源文件 `YamaEngine/Physics/PhysicsSerialization.cs`

该文件 2544 行；下列 28 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Numerics`, `System.Text`

#### `YamaEngine.Physics.PhysicsSerializationFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:30`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化格式。</summary>

#### `YamaEngine.Physics.PhysicsSerializationVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化版本号。向后兼容用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Current = 1` | 43 |  |
| `const int MinCompatible = 1` | 44 |  |

#### `YamaEngine.Physics.SerializationOptions`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSerializationFormat Format = PhysicsSerializationFormat.Binary` | 51 | summary>格式。</summary> |
| `bool IncludeDebugInfo = false` | 54 | summary>是否包含调试信息。</summary> |
| `bool IncludeProfilingData = false` | 57 | summary>是否包含性能数据。</summary> |
| `bool Compress = false` | 60 | summary>是否压缩。</summary> |
| `bool SaveShapeGeometry = true` | 63 | summary>是否保存形状的原始顶点数据(对于mesh/convex hull)。</summary> |
| `bool SaveDynamicState = true` | 66 | summary>是否保存body的速度和力。</summary> |
| `bool SaveContacts = false` | 69 | summary>是否保存接触点(一般不存，运行时重新算)。</summary> |
| `bool SaveConstraints = true` | 72 | summary>是否保存约束。</summary> |
| `bool SaveMaterials = true` | 75 | summary>是否保存材质。</summary> |
| `bool SaveIslands = false` | 78 | summary>是否保存岛屿信息。</summary> |
| `bool SaveSleepState = true` | 81 | summary>是否保存休眠状态。</summary> |
| `Encoding TextEncoding = Encoding.UTF8` | 84 | summary>字符串编码。</summary> |
| `int FloatPrecision = 6` | 87 | summary>浮点数精度(JSON用)。小数位数。</summary> |
| `bool ValidateOnLoad = true` | 90 | summary>是否验证序列化数据。</summary> |
| `int MaxBodies = 1000000` | 93 | summary>最大允许的body数量(防止加载恶意文件导致OOM)。</summary> |
| `int MaxShapes = 100000` | 96 | summary>最大允许的形状数量。</summary> |
| `int MaxConstraints = 100000` | 99 | summary>最大允许的约束数量。</summary> |
| `long MaxFileSize = 1024 * 1024 * 1024; // 1GB` | 102 | summary>最大文件大小(字节)。</summary> |
| `static SerializationOptions Default` | 104 |  |
| `static SerializationOptions Json` | 105 |  |
| `static SerializationOptions Compact` | 106 |  |

#### `YamaEngine.Physics.SerializationResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 119 |  |
| `string? ErrorMessage` | 120 |  |
| `int BodyCount` | 121 |  |
| `int ShapeCount` | 122 |  |
| `int ConstraintCount` | 123 |  |
| `int MaterialCount` | 124 |  |
| `long DataSizeBytes` | 125 |  |
| `double TimeMs` | 126 |  |
| `static SerializationResult Ok(int bodies, int shapes, int constraints, int materials,` | 128 |  |
| `static SerializationResult Fail(string error)` | 143 |  |

#### `YamaEngine.Physics.DeserializationResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>反序列化结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 152 |  |
| `string? ErrorMessage` | 153 |  |
| `int BodiesLoaded` | 154 |  |
| `int ShapesLoaded` | 155 |  |
| `int ConstraintsLoaded` | 156 |  |
| `int MaterialsLoaded` | 157 |  |
| `int Version` | 158 |  |
| `double TimeMs` | 159 |  |
| `List<string>? Warnings` | 160 |  |
| `static DeserializationResult Ok(int bodies, int shapes, int constraints,` | 162 |  |
| `static DeserializationResult Fail(string error)` | 178 |  |

#### `YamaEngine.Physics.PhysicsSceneData`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理场景的序列化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version = PhysicsSerializationVersion.Current` | 191 |  |
| `string EngineName = "YamaEngine.Physics"` | 192 |  |
| `DateTime CreatedTime = DateTime.Now` | 193 |  |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 194 |  |
| `float FixedTimestep = 1f / 60f` | 195 |  |
| `List<SerializedShape> Shapes = new()` | 197 |  |
| `List<SerializedMaterial> Materials = new()` | 198 |  |
| `List<SerializedBody> Bodies = new()` | 199 |  |
| `List<SerializedConstraint> Constraints = new()` | 200 |  |
| `Dictionary<string, string> Metadata = new()` | 201 |  |
| `SerializedStats? Stats` | 204 |  |

#### `YamaEngine.Physics.SerializedShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的形状数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 210 |  |
| `string Name = string.Empty` | 211 |  |
| `CollisionShapeType Type` | 212 |  |
| `Vector3 BoxHalfExtents` | 213 |  |
| `float SphereRadius` | 214 |  |
| `float CapsuleRadius` | 215 |  |
| `float CapsuleHalfHeight` | 216 |  |
| `float CylinderRadius` | 217 |  |
| `float CylinderHalfHeight` | 218 |  |
| `float ConeRadius` | 219 |  |
| `float ConeHeight` | 220 |  |
| `Vector3[]? ConvexVertices` | 221 |  |
| `int[]? ConvexIndices` | 222 |  |
| `Vector3[]? MeshVertices` | 223 |  |
| `int[]? MeshIndices` | 224 |  |
| `SerializedHeightfield? Heightfield` | 225 |  |
| `List<SerializedSubShape>? CompoundChildren` | 226 |  |
| `Vector3 LocalOffset` | 227 |  |
| `Quaternion LocalRotation = Quaternion.Identity` | 228 |  |
| `float Density = 1f` | 229 |  |

#### `YamaEngine.Physics.SerializedSubShape`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:233`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的子形状。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ShapeId` | 235 |  |
| `Vector3 Offset` | 236 |  |
| `Quaternion Rotation = Quaternion.Identity` | 237 |  |

#### `YamaEngine.Physics.SerializedHeightfield`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的高度场。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSizeX` | 243 |  |
| `int GridSizeZ` | 244 |  |
| `Vector2 SampleSpacing` | 245 |  |
| `Vector3 Origin` | 246 |  |
| `float[] Heights` | 247 |  |
| `byte[] MaterialIndices` | 248 |  |
| `float MinHeight` | 249 |  |
| `float MaxHeight` | 250 |  |

#### `YamaEngine.Physics.SerializedMaterial`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的材质。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 256 |  |
| `string Name = string.Empty` | 257 |  |
| `float Friction = 0.6f` | 258 |  |
| `float Restitution = 0.2f` | 259 |  |
| `float Density = 1f` | 260 |  |
| `Vector4 DebugColor = new(1, 1, 1, 1)` | 261 |  |
| `Dictionary<string, string> Properties = new()` | 262 |  |

#### `YamaEngine.Physics.SerializedBody`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:266`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的刚体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 268 |  |
| `string Name = string.Empty` | 269 |  |
| `int EntityId` | 270 |  |
| `RigidbodyType BodyType = RigidbodyType.Dynamic` | 271 |  |
| `Vector3 Position` | 274 |  |
| `Quaternion Orientation = Quaternion.Identity` | 275 |  |
| `Vector3 LinearVelocity` | 278 |  |
| `Vector3 AngularVelocity` | 279 |  |
| `Vector3 Force` | 280 |  |
| `Vector3 Torque` | 281 |  |
| `float Mass = 1f` | 284 |  |
| `Matrix4x4 InertiaTensor = Matrix4x4.Identity` | 285 |  |
| `int ShapeId = -1` | 288 |  |
| `int MaterialId = -1` | 291 |  |
| `float LinearDamping = 0.05f` | 294 |  |
| `float AngularDamping = 0.25f` | 295 |  |
| `float GravityScale = 1f` | 296 |  |
| `bool UseCCD` | 297 |  |
| `bool IsSleeping` | 298 |  |
| `float SleepTimer` | 299 |  |
| `ushort CollisionLayer = 1` | 302 |  |
| `ushort CollisionMask = 0xFFFF` | 303 |  |
| `bool IsSensor` | 304 |  |
| `bool EnableCollision = true` | 305 |  |
| `Dictionary<string, string> CustomProperties = new()` | 308 |  |

#### `YamaEngine.Physics.SerializedConstraint`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:312`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的约束。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 314 |  |
| `string Name = string.Empty` | 315 |  |
| `SerializationConstraintType Type` | 316 |  |
| `int BodyAId = -1` | 317 |  |
| `int BodyBId = -1` | 318 |  |
| `Vector3 AnchorA` | 319 |  |
| `Vector3 AnchorB` | 320 |  |
| `Vector3 AxisA = Vector3.UnitX` | 321 |  |
| `Vector3 AxisB = Vector3.UnitX` | 322 |  |
| `float MinLimit = float.MinValue` | 323 |  |
| `float MaxLimit = float.MaxValue` | 324 |  |
| `bool EnableCollision` | 325 |  |
| `float BreakThreshold = float.MaxValue` | 326 |  |
| `Dictionary<string, string> Properties = new()` | 327 |  |

#### `YamaEngine.Physics.SerializedStats`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化的统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyCount` | 333 |  |
| `int ActiveBodyCount` | 334 |  |
| `int SleepingBodyCount` | 335 |  |
| `int StaticBodyCount` | 336 |  |
| `int ConstraintCount` | 337 |  |
| `int ContactCount` | 338 |  |
| `int IslandCount` | 339 |  |
| `float TotalMass` | 340 |  |
| `float AvgSpeed` | 341 |  |
| `float MaxSpeed` | 342 |  |

#### `YamaEngine.Physics.SerializationConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>约束类型。</summary>

#### `YamaEngine.Physics.PhysicsBinaryWriter`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:364`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>二进制物理数据读写器。处理底层字节读写。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsBinaryWriter()` | 370 |  |
| `byte[] ToArray()` | 376 |  |
| `void Flush()` | 382 |  |
| `long Length` | 384 |  |
| `void Dispose()` | 386 |  |
| `void WriteByte(byte v)` | 394 |  |
| `void WriteSByte(sbyte v)` | 395 |  |
| `void WriteBool(bool v)` | 396 |  |
| `void WriteInt16(short v)` | 397 |  |
| `void WriteUInt16(ushort v)` | 398 |  |
| `void WriteInt32(int v)` | 399 |  |
| `void WriteUInt32(uint v)` | 400 |  |
| `void WriteInt64(long v)` | 401 |  |
| `void WriteUInt64(ulong v)` | 402 |  |
| `void WriteSingle(float v)` | 403 |  |
| `void WriteDouble(double v)` | 404 |  |
| `void WriteVector2(Vector2 v)` | 407 |  |
| `void WriteVector3(Vector3 v)` | 413 |  |
| `void WriteVector4(Vector4 v)` | 420 |  |
| `void WriteQuaternion(Quaternion q)` | 428 |  |
| `void WriteMatrix4x4(Matrix4x4 m)` | 436 |  |
| `void WriteString(string? s)` | 445 |  |
| `void WriteFloatArray(float[]? arr)` | 458 |  |
| `void WriteIntArray(int[]? arr)` | 470 |  |
| `void WriteVector3Array(Vector3[]? arr)` | 482 |  |
| `void WriteByteArray(byte[]? arr)` | 498 |  |
| `void WriteStringDict(Dictionary<string, string>? dict)` | 511 |  |

#### `YamaEngine.Physics.PhysicsBinaryReader`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:528`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>二进制物理数据读取器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsBinaryReader(byte[] data)` | 533 |  |
| `long Position` | 539 |  |
| `long Length` | 540 |  |
| `bool HasMore` | 541 |  |
| `void Dispose()` | 543 |  |
| `byte ReadByte()` | 550 |  |
| `sbyte ReadSByte()` | 551 |  |
| `bool ReadBool()` | 552 |  |
| `short ReadInt16()` | 553 |  |
| `ushort ReadUInt16()` | 554 |  |
| `int ReadInt32()` | 555 |  |
| `uint ReadUInt32()` | 556 |  |
| `long ReadInt64()` | 557 |  |
| `ulong ReadUInt64()` | 558 |  |
| `float ReadSingle()` | 559 |  |
| `double ReadDouble()` | 560 |  |
| `Vector2 ReadVector2()` | 562 |  |
| `Vector3 ReadVector3()` | 564 |  |
| `Vector4 ReadVector4()` | 566 |  |
| `Quaternion ReadQuaternion()` | 569 |  |
| `Matrix4x4 ReadMatrix4x4()` | 572 |  |
| `string? ReadString()` | 581 |  |
| `float[]? ReadFloatArray()` | 594 |  |
| `int[]? ReadIntArray()` | 610 |  |
| `Vector3[]? ReadVector3Array()` | 626 |  |
| `byte[]? ReadByteArray()` | 644 |  |
| `Dictionary<string, string> ReadStringDict()` | 656 |  |
| `long RemainingBytes` | 677 | summary>剩余字节数。</summary> |

#### `YamaEngine.Physics.PhysicsSerializer`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:687`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理序列化器。负责把物理场景存到文件/字节数组，或者从文件/字节数组加载。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SerializationOptions Options` | 690 |  |
| `(byte[] data, SerializationResult result) SerializeToBytes(` | 701 | summary>序列化到字节数组。</summary> |
| `SerializationResult SaveToFile(IPhysicsSerializableWorld world, string path)` | 750 | summary>保存到文件。</summary> |
| `(PhysicsSceneData? scene, DeserializationResult result) DeserializeFromBytes(` | 775 | summary>从字节数组反序列化。</summary> |
| `(PhysicsSceneData? scene, DeserializationResult result) LoadFromFile(string path)` | 875 | summary>从文件加载。</summary> |
| `DeserializationResult LoadAndApply(string path, IPhysicsSerializableWorld world)` | 894 | summary>加载并应用到物理世界。</summary> |
| `void ApplySceneToWorld(PhysicsSceneData scene, IPhysicsSerializableWorld world)` | 1876 | summary>把场景数据应用到物理世界。</summary> |
| `SceneDiff ComputeDiff(PhysicsSceneData a, PhysicsSceneData b)` | 2133 | summary>计算两个场景的差异。</summary> |
| `void ApplyDiff(PhysicsSceneData target, SceneDiff diff)` | 2166 | summary>把差异应用到场景。</summary> |

#### `YamaEngine.Physics.SceneDiff`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>场景差异。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SerializedBody> AddedBodies = new()` | 2189 |  |
| `List<SerializedBody> RemovedBodies = new()` | 2190 |  |
| `List<SerializedBody> ModifiedBodies = new()` | 2191 |  |
| `List<SerializedShape> AddedShapes = new()` | 2192 |  |
| `List<SerializedShape> RemovedShapes = new()` | 2193 |  |
| `List<SerializedConstraint> AddedConstraints = new()` | 2194 |  |
| `List<SerializedConstraint> RemovedConstraints = new()` | 2195 |  |
| `bool HasChanges` | 2197 |  |

#### `YamaEngine.Physics.IPhysicsSerializableWorld`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>可序列化的物理世界接口。</summary>

#### `YamaEngine.Physics.RigidbodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体类型(和Real/Rigidbody.cs里的一致)。</summary>

#### `YamaEngine.Physics.PhysicsBodyInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2242`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理body信息(序列化用)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 2244 |  |
| `string? Name` | 2245 |  |
| `int EntityId` | 2246 |  |
| `RigidbodyType BodyType = RigidbodyType.Dynamic` | 2247 |  |
| `Vector3 Position` | 2248 |  |
| `Quaternion Orientation = Quaternion.Identity` | 2249 |  |
| `Vector3 LinearVelocity` | 2250 |  |
| `Vector3 AngularVelocity` | 2251 |  |
| `Vector3 Force` | 2252 |  |
| `Vector3 Torque` | 2253 |  |
| `float Mass = 1f` | 2254 |  |
| `Matrix4x4 InertiaTensor = Matrix4x4.Identity` | 2255 |  |
| `int ShapeId = -1` | 2256 |  |
| `int MaterialId = -1` | 2257 |  |
| `float LinearDamping = 0.05f` | 2258 |  |
| `float AngularDamping = 0.25f` | 2259 |  |
| `float GravityScale = 1f` | 2260 |  |
| `bool UseCCD` | 2261 |  |
| `bool IsSleeping` | 2262 |  |
| `float SleepTimer` | 2263 |  |
| `ushort CollisionLayer = 1` | 2264 |  |
| `ushort CollisionMask = 0xFFFF` | 2265 |  |
| `bool IsSensor` | 2266 |  |
| `bool EnableCollision = true` | 2267 |  |
| `Dictionary<string, string> CustomProperties = new()` | 2268 |  |

#### `YamaEngine.Physics.PhysicsShapeInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理形状信息(序列化用)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 2274 |  |
| `string? Name` | 2275 |  |
| `CollisionShapeType Type` | 2276 |  |
| `Vector3 BoxHalfExtents = new(0.5f)` | 2277 |  |
| `float SphereRadius = 0.5f` | 2278 |  |
| `float CapsuleRadius = 0.3f` | 2279 |  |
| `float CapsuleHalfHeight = 0.5f` | 2280 |  |
| `float CylinderRadius = 0.3f` | 2281 |  |
| `float CylinderHalfHeight = 0.5f` | 2282 |  |
| `float ConeRadius = 0.3f` | 2283 |  |
| `float ConeHeight = 1f` | 2284 |  |
| `Vector3[]? ConvexVertices` | 2285 |  |
| `int[]? ConvexIndices` | 2286 |  |
| `Vector3[]? MeshVertices` | 2287 |  |
| `int[]? MeshIndices` | 2288 |  |
| `PhysicsHeightfieldInfo? Heightfield` | 2289 |  |
| `List<PhysicsSubShapeInfo>? CompoundChildren` | 2290 |  |
| `Vector3 LocalOffset` | 2291 |  |
| `Quaternion LocalRotation = Quaternion.Identity` | 2292 |  |
| `float Density = 1f` | 2293 |  |

#### `YamaEngine.Physics.PhysicsSubShapeInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2297`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>子形状信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ShapeId` | 2299 |  |
| `Vector3 Offset` | 2300 |  |
| `Quaternion Rotation = Quaternion.Identity` | 2301 |  |

#### `YamaEngine.Physics.PhysicsHeightfieldInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>高度场信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSizeX` | 2307 |  |
| `int GridSizeZ` | 2308 |  |
| `Vector2 SampleSpacing = Vector2.One` | 2309 |  |
| `Vector3 Origin` | 2310 |  |
| `float[] Heights = Array.Empty<float>()` | 2311 |  |
| `byte[]? MaterialIndices` | 2312 |  |
| `float MinHeight` | 2313 |  |
| `float MaxHeight` | 2314 |  |

#### `YamaEngine.Physics.PhysicsMaterialInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理材质信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 2320 |  |
| `string? Name` | 2321 |  |
| `float Friction = 0.6f` | 2322 |  |
| `float Restitution = 0.2f` | 2323 |  |
| `float Density = 1f` | 2324 |  |
| `Vector4 DebugColor = new(1, 1, 1, 1)` | 2325 |  |
| `Dictionary<string, string> Properties = new()` | 2326 |  |

#### `YamaEngine.Physics.PhysicsConstraintInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理约束信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 2332 |  |
| `string? Name` | 2333 |  |
| `SerializationConstraintType Type` | 2334 |  |
| `int BodyAId = -1` | 2335 |  |
| `int BodyBId = -1` | 2336 |  |
| `Vector3 AnchorA` | 2337 |  |
| `Vector3 AnchorB` | 2338 |  |
| `Vector3 AxisA = Vector3.UnitX` | 2339 |  |
| `Vector3 AxisB = Vector3.UnitX` | 2340 |  |
| `float MinLimit = float.MinValue` | 2341 |  |
| `float MaxLimit = float.MaxValue` | 2342 |  |
| `bool EnableCollision` | 2343 |  |
| `float BreakThreshold = float.MaxValue` | 2344 |  |
| `Dictionary<string, string> Properties = new()` | 2345 |  |

#### `YamaEngine.Physics.PhysicsSceneExporter`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>场景导出器。把物理场景导出为各种格式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ExportToBullet(PhysicsSceneData scene)` | 2356 | summary>导出为Bullet的 .bullet 格式(简化版)。</summary> |
| `string ExportToObj(PhysicsSceneData scene)` | 2385 | summary>导出为OBJ格式(只导出碰撞形状的几何)。</summary> |
| `string ExportToCsv(PhysicsSceneData scene)` | 2428 | summary>导出为CSV格式(只导出body的位置和速度)。</summary> |

#### `YamaEngine.Physics.PhysicsAutoSaver`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsSerialization.cs:2451`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>自动保存管理器。定时保存物理场景。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enable` | 2462 |  |
| `int MaxSaves` | 2463 |  |
| `PhysicsAutoSaver(PhysicsSerializer serializer, IPhysicsSerializableWorld world,` | 2465 |  |
| `void Update(float dt)` | 2479 | summary>每帧更新。</summary> |
| `SerializationResult SaveNow()` | 2492 | summary>立即保存。</summary> |
| `string[] GetRecentSaves()` | 2525 | summary>获取最近的保存文件列表。</summary> |
| `void Dispose()` | 2539 |  |

### 源文件 `YamaEngine/Physics/PhysicsSystem.cs`

该文件 243 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.Rendering`

#### `YamaEngine.Physics.ShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.BodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.CollisionChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.CollisionResponse`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.ConstraintTypeKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.RigidBodyConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BodyType Type; public float Mass, LinearDamping, AngularDamping` | 19 |  |
| `float Friction, Restitution; public bool GravityEnabled, CCD` | 20 |  |
| `RigidBodyConfig()` | 21 |  |

#### `YamaEngine.Physics.HitResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Hit; public float Distance; public Vector3 Point, Normal` | 28 |  |
| `int BodyId, ShapeIndex; public CollisionChannel Channel` | 29 |  |

#### `YamaEngine.Physics.ConstraintConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConstraintTypeKind Type; public int BodyA, BodyB` | 34 |  |
| `Vector3 PivotA, PivotB, AxisA, AxisB` | 35 |  |
| `float MinAngle, MaxAngle, MinDistance, MaxDistance` | 36 |  |
| `float Stiffness, Damping, RestLength` | 37 |  |
| `bool EnableLimit, EnableMotor; public float MotorTarget, MotorMaxForce` | 38 |  |

#### `YamaEngine.Physics.DynamicBVH`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Insert(int bodyId, AABB bounds)` | 46 |  |
| `void Remove(int id)` | 69 |  |
| `void Update(int id, AABB b)` | 78 |  |
| `void Query(Frustum f, List<int> r)` | 80 |  |
| `void QueryRay(Ray ray, List<int> r, float maxDist = float.MaxValue)` | 86 |  |
| `void QueryOverlap(AABB b, List<int> r)` | 92 |  |

#### `YamaEngine.Physics.CollisionUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool SphereSphere(Vector3 ca, float ra, Vector3 cb, float rb, out ContactPoint cp)` | 106 |  |
| `static bool AABB_AABB_Test(AABB a, AABB b, out ContactPoint cp)` | 114 |  |
| `static bool RayTriangle(Ray r, Vector3 v0, Vector3 v1, Vector3 v2, out float t)` | 123 |  |
| `static bool RayMesh(Ray r, Vector3[] verts, int[] indices, out float t, out int tri)` | 132 |  |
| `static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)` | 140 |  |

#### `YamaEngine.Physics.PhysicsWorldSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsSystem.cs:160`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 174 |  |
| `int BodyCount` | 175 |  |
| `IReadOnlyList<ContactPoint> Contacts` | 176 |  |
| `ConstraintSolver Constraints` | 177 |  |
| `int CreateBody(RigidBodyConfig cfg, CollisionShape shape, CollisionFilter? filter = null)` | 179 |  |
| `void RemoveBody(int i)` | 188 |  |
| `void SetTransform(int i, Vector3 pos, Quaternion rot)` | 189 |  |
| `void Step(float dt)` | 191 |  |
| `void Dispose()` | 242 |  |

### 源文件 `YamaEngine/Physics/PhysicsWorld.cs`

该文件 556 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.PhysicsWorldSettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsWorld.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxBodies = 4096` | 32 |  |
| `int MaxBodyPairs = 65536` | 33 |  |
| `int MaxContactConstraints = 8192` | 34 |  |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 35 |  |
| `float FixedTimestep = 1f / 60f` | 36 |  |
| `float Baumgarte = 0.2f` | 37 |  |
| `float SpeculativeContactDistance = 0.02f` | 38 |  |
| `float PenetrationSlop = 0.02f` | 39 |  |
| `float LinearCastThreshold = 0.5f` | 40 |  |
| `bool Deterministic = false` | 41 |  |
| `static PhysicsWorldSettings Default` | 43 |  |

#### `YamaEngine.Physics.PhysicsWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsWorld.cs:49`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：86
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Jolt 物理世界。封装 PhysicsSystemHandle，提供 body/shape/query/constraint/character 全套 API。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSystemHandle NativeHandle` | 69 | summary>Native PhysicsSystem 句柄（供 Unity* 系统等直接调用 JoltNative 用）。</summary> |
| `float FixedTimestep` | 72 | summary>固定时间步长（秒）。Step(dt) 用此做累积；StepAdaptive 用此做子步基准。</summary> |
| `Vector3 Gravity` | 75 | summary>重力向量。</summary> |
| `int BodyCount` | 82 | summary>当前体总数（含静态）。</summary> |
| `int ActiveBodyCount` | 85 | summary>当前活动（非睡眠）体数。</summary> |
| `IReadOnlyList<NativeContactManifold> ContactManifolds` | 88 | summary>本帧接触流形列表（由接触回调填充，供上层 CollisionEventSystem / 角色 推断接触）。</summary> |
| `IReadOnlyList<RigidBody> Bodies` | 91 | summary>托管刚体列表（Jolt 世界自身以 uint ID 管理体；托管包装体由上层注册到这里）。</summary> |
| `PhysicsWorld(PhysicsWorldSettings? settings = null)` | 100 | summary>创建物理世界并初始化 Jolt。自动调用 SJ_Init。</summary> |
| `void Dispose()` | 141 |  |
| `void Step(float deltaTime, int collisionSteps)` | 171 | summary>以指定子步数步进。</summary> |
| `void Step(float deltaTime)` | 181 | summary>以固定步长步进（默认 1 子步）。若挂接了 AdaptiveSubstepper，用 StepAdaptive 自动子步。</summary> |
| `ShapeHandle CreateBoxShape(Vector3 halfExtent)` | 192 |  |
| `ShapeHandle CreateSphereShape(float radius)` | 194 |  |
| `ShapeHandle CreateCapsuleShape(float halfHeight, float radius)` | 196 |  |
| `ShapeHandle CreateCylinderShape(float halfHeight, float radius)` | 198 |  |
| `ShapeHandle CreatePlaneShape(Vector3 normal, float constant)` | 200 |  |
| `ShapeHandle CreateMeshShape(ReadOnlySpan<Vector3> vertices, ReadOnlySpan<uint> indices)` | 204 | summary>创建三角网格 shape（用于静态碰撞网格）。</summary> |
| `uint AddDynamicBody(ShapeHandle shape, Vector3 position, float mass,` | 223 | summary>添加动态体。</summary> |
| `uint AddStaticBody(ShapeHandle shape, Vector3 position, Quaternion? rotation = null,` | 232 | summary>添加静态体（如地面/网格）。</summary> |
| `uint AddKinematicBody(ShapeHandle shape, Vector3 position, Quaternion? rotation = null,` | 240 | summary>添加运动学体（由代码驱动位置，不受力影响）。</summary> |
| `uint AddBody(ShapeHandle shape, Vector3 position, Quaternion rotation,` | 247 |  |
| `void RemoveBody(uint bodyId)` | 278 |  |
| `uint CreateBody(global::YamaEngine.BodyDescriptor desc)` | 288 | summary> |
| `ShapeHandle CreateCompoundShape(ShapeHandle[] shapes, Vector3[] positions, Quaternion[] rotations)` | 317 | summary> |
| `RigidBody? GetBody(int bodyIndex)` | 328 | summary>按索引获取托管刚体封装（未注册时返回 null）。</summary> |
| `Vector3 GetPositionByEntity(int entityId)` | 335 | summary>按实体 ID 反查其世界位置；未找到时返回零向量。</summary> |
| `uint CreateBoxBody(int entityId, Vector3 position, Quaternion rotation,` | 343 | summary>创建盒子刚体的便捷方法。把 entityId 绑定为该体的 UserData（供 GetEntityId 反查）。</summary> |
| `bool IsValid(uint bodyId)` | 354 |  |
| `IEnumerable<uint> GetAllBodyIds()` | 357 | summary>本世界管理的所有 body ID（含已移除前的快照）。</summary> |
| `Vector3 GetPosition(uint bodyId)` | 362 |  |
| `Quaternion GetRotation(uint bodyId)` | 363 |  |
| `void SetPosition(uint bodyId, Vector3 position, Quaternion rotation, bool activate = true)` | 365 |  |
| `void SetTransform(uint bodyId, Vector3 position, Quaternion rotation, bool activate = true)` | 370 | summary>设置刚体位置和旋转（便捷别名，等价于带旋转的 SetPosition）。</summary> |
| `Vector3 GetLinearVelocity(uint bodyId)` | 374 |  |
| `void SetLinearVelocity(uint bodyId, Vector3 velocity)` | 375 |  |
| `Vector3 GetAngularVelocity(uint bodyId)` | 377 |  |
| `void SetAngularVelocity(uint bodyId, Vector3 velocity)` | 378 |  |
| `void AddForce(uint bodyId, Vector3 force, bool activate = true)` | 380 |  |
| `void AddImpulse(uint bodyId, Vector3 impulse, bool activate = true)` | 382 |  |
| `void AddImpulseAtPosition(uint bodyId, Vector3 impulse, Vector3 worldPos, bool activate = true)` | 384 |  |
| `void AddTorque(uint bodyId, Vector3 torque, bool activate = true)` | 386 |  |
| `float Restitution` | 389 |  |
| `void SetRestitution(uint bodyId, float r)` | 390 |  |
| `void SetFriction(uint bodyId, float f)` | 391 |  |
| `float GetRestitution(uint bodyId)` | 392 |  |
| `float GetFriction(uint bodyId)` | 393 |  |
| `void SetMotionType(uint bodyId, BodyMotionType type, bool activate = true)` | 395 |  |
| `BodyMotionType GetMotionType(uint bodyId)` | 397 |  |
| `void SetMotionQuality(uint bodyId, SJ_MotionQuality quality)` | 400 |  |
| `void ActivateBody(uint bodyId)` | 401 |  |
| `void DeactivateBody(uint bodyId)` | 402 |  |
| `bool IsBodyActive(uint bodyId)` | 403 |  |
| `void SetGravityFactor(uint bodyId, float factor)` | 404 |  |
| `void SetIsSensor(uint bodyId, bool sensor)` | 405 |  |
| `void SetObjectLayer(uint bodyId, uint layer, uint mask)` | 406 |  |
| `(Vector3 min, Vector3 max) GetWorldBounds(uint bodyId)` | 408 |  |
| `int GetUserData(uint bodyId)` | 414 |  |
| `void SetUserData(uint bodyId, int entityId)` | 415 |  |
| `int GetEntityId(uint bodyId)` | 418 | summary>BodyId(原生刚体ID) → 实体ID。实体ID需在创建时通过 SetUserData 绑定；未绑定时返回刚体ID本身。</summary> |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | 423 |  |
| `int RaycastMulti(Vector3 origin, Vector3 direction, float maxDistance,` | 433 |  |
| `int OverlapSphere(Vector3 center, float radius, uint[] bodyIds, uint mask = 0xFFFF)` | 438 |  |
| `int OverlapBox(Vector3 center, Vector3 halfExtent, uint[] bodyIds, uint mask = 0xFFFF)` | 441 |  |
| `int OverlapCapsule(Vector3 p1, Vector3 p2, float radius, uint[] bodyIds, uint mask = 0xFFFF)` | 444 |  |
| `uint CreateFixedConstraint(uint bodyA, uint bodyB)` | 450 |  |
| `uint CreatePointConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB)` | 451 |  |
| `uint CreateHingeConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB, Vector3 axisA, Vector3 axisB)` | 453 |  |
| `uint CreateSliderConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB, Vector3 axisA, Vector3 axisB, float minLimit, float maxLimit)` | 455 |  |
| `uint CreateDistanceConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB, float minDist, float maxDist)` | 457 |  |
| `void DestroyConstraint(uint constraintId)` | 460 |  |
| `void SetHingeLimits(uint constraintId, float minAngle, float maxAngle)` | 461 |  |
| `void SetSliderLimits(uint constraintId, float min, float max)` | 462 |  |
| `void SetConstraintMotorState(uint constraintId, int motorState)` | 463 |  |
| `void SetConstraintTargetVelocity(uint constraintId, float velocity)` | 464 |  |
| `void SetConstraintMaxMotorForce(uint constraintId, float maxForce)` | 465 |  |
| `void SetEdgeFilterThreshold(uint bodyId, float angleThresholdRadians)` | 471 | summary>为某 body 设置边过滤角度阈值（弧度）。邻接三角面二面角低于此值的边视为近共面，压掉鬼影碰撞。</summary> |
| `float GetEdgeFilterThreshold(uint bodyId)` | 473 |  |
| `void EnableEdgeFilter(bool enabled)` | 475 |  |
| `AdaptiveSubstepper UseAdaptiveSubstepping(AdaptiveSubstepper? existing = null)` | 482 | summary>挂接自适应子步进器。挂接后 Step(dt) 自动用 StepAdaptive。</summary> |
| `OriginShiftCoordinator UseOriginShift(Vector3? initialOrigin = null, OriginShiftCoordinator? existing = null)` | 489 | summary>挂接大世界流动原点协调器。</summary> |
| `StackStabilizer UseStackStabilizer(StackStabilizer? existing = null)` | 496 | summary>挂接堆叠稳定器。</summary> |
| `OriginShiftCoordinator? OriginShift` | 503 | summary>获取（或创建）流动原点协调器，供外部查询当前原点。</summary> |
| `event Action<NativeContactManifold>? OnCollisionEnter` | 508 |  |
| `event Action<NativeContactManifold>? OnCollisionStay` | 509 |  |
| `event Action<uint, uint>? OnCollisionExit` | 510 |  |
| `void ClearContactManifolds()` | 526 | summary>每帧 Step 前清空接触流形列表（供上层在 Step 后读取本帧接触）。</summary> |

#### `YamaEngine.Physics.NativeVectorExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/PhysicsWorld.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ToVector3(this NativeVec3 v)` | 551 |  |
| `static Quaternion ToQuaternion(this NativeQuat q)` | 552 |  |
| `static NativeVec3 ToNative(this Vector3 v)` | 553 |  |
| `static NativeQuat ToNative(this Quaternion q)` | 554 |  |

### 源文件 `YamaEngine/Physics/PhysicsWorldReal.cs`

该文件 831 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.TriggerEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldReal.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>触发器事件信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyIndexA` | 37 |  |
| `int BodyIndexB` | 38 |  |
| `PhysicsVector3 ContactPoint` | 39 |  |

#### `YamaEngine.Physics.PhysicsWorldConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldReal.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理世界配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Gravity` | 46 | summary>重力向量（默认 (0, -9.81, 0)）。</summary> |
| `float FixedTimestep` | 49 | summary>固定步长（默认 1/60）。</summary> |
| `int SubSteps` | 52 | summary>子步数（每步再细分的次数）。</summary> |
| `int VelocityIterations` | 55 | summary>速度迭代次数。</summary> |
| `int PositionIterations` | 58 | summary>位置迭代次数。</summary> |
| `int MaxBodies` | 61 | summary>最大刚体数。</summary> |
| `static readonly PhysicsWorldConfig Default = new PhysicsWorldConfig` | 63 |  |

#### `YamaEngine.Physics.PhysicsWorldReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsWorldReal.cs:75`
- 继承/泛型尾缀：`: IPhysicsWorld`
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>物理世界 —— 所有物理模拟的容器和调度器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysicsWorldReal? Instance` | 78 | summary>全局物理世界单例。由引擎初始化时设置。</summary> |
| `PhysicsWorldReal(PhysicsWorldConfig config = default)` | 118 |  |
| `PhysicsVector3 Gravity` | 144 |  |
| `float FixedTimestep` | 145 |  |
| `int SubSteps` | 146 |  |
| `int BodyCount` | 147 |  |
| `int ActiveBodyCount` | 150 | summary>当前活跃（非休眠）刚体数。</summary> |
| `YamaEngine.Physics.PhysicsSystemHandle NativeHandle` | 162 | summary>原生系统句柄（供 Unity* 桥接系统使用；纯 C# 世界为空输出且不持有原生系统）。</summary> |
| `void Clear()` | 165 | summary>清空世界（移除所有刚体、约束、接触流形与事件缓存）。</summary> |
| `bool IsPaused` | 184 | summary>物理世界暂停状态。暂停时 Step() 为空操作。</summary> |
| `IReadOnlyList<RigidBody> Bodies` | 186 |  |
| `IReadOnlyList<Constraint> Constraints` | 187 |  |
| `IReadOnlyList<ContactManifold> ContactManifolds` | 188 |  |
| `int AddBody(RigidBody body)` | 195 | summary>添加刚体到物理世界。</summary> |
| `void RemoveBody(int bodyIndex)` | 216 | summary>移除刚体。</summary> |
| `RigidBody GetBody(int index)` | 238 | summary>根据索引获取刚体。</summary> |
| `void AddConstraint(Constraint constraint)` | 249 | summary>添加约束。</summary> |
| `void RemoveConstraint(Constraint constraint)` | 256 | summary>移除约束。</summary> |
| `void AddForceField(IForceField field)` | 267 | summary>添加自定义力场。</summary> |
| `void RemoveForceField(IForceField field)` | 270 | summary>移除力场。</summary> |
| `void Step()` | 277 | summary>执行一次物理步进（固定步长）。</summary> |
| `void Step(float dt)` | 283 | summary>执行物理步进。</summary> |
| `bool Raycast(PhysicsVector3 origin, PhysicsVector3 direction, float maxDistance,` | 629 | summary>射线检测。</summary> |
| `bool SweepTest(Shape shape, PhysicsVector3 origin, PhysicsVector3 direction,` | 668 | summary>扫掠测试（移动形状检测）。</summary> |
| `List<int> OverlapTest(AABBShape aabb)` | 715 | summary>重叠测试。</summary> |
| `event Action<CollisionEvent> OnCollisionEnter` | 734 | summary>碰撞进入事件。</summary> |
| `event Action<CollisionEvent> OnCollisionStay` | 736 | summary>碰撞持续事件。</summary> |
| `event Action<CollisionEvent> OnCollisionExit` | 738 | summary>碰撞退出事件。</summary> |
| `event Action<TriggerEvent> OnTriggerEnter` | 740 | summary>触发器进入事件。</summary> |
| `event Action<TriggerEvent> OnTriggerExit` | 742 | summary>触发器退出事件。</summary> |
| `event Action<Constraint> OnConstraintBreak` | 744 | summary>约束断裂事件。</summary> |
| `void FireEvents()` | 747 | summary>触发所有待处理事件。</summary> |
| `void StepWithAccumulator(float frameDt)` | 771 | summary>使用时间累积器步进物理（适配可变帧率）。</summary> |
| `void Dispose()` | 792 | summary>释放物理资源。</summary> |
| `void WakeUpAll()` | 808 | summary>唤醒所有刚体。</summary> |
| `void Reset()` | 811 | summary>重置物理世界。</summary> |

### 源文件 `YamaEngine/Physics/PhysicsWorldV2.cs`

该文件 1254 行；下列 11 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Physics.PhysicsWorldV2Settings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / V2物理世界的配置参数。调参全在这里。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FixedTimeStep = 1f / 60f` | 35 | summary>固定时间步长。默认1/60。改这个会影响整体确定性。</summary> |
| `int MaxSubSteps = 8` | 38 | summary>最大子步数，防止帧率掉得太狠出现"死亡螺旋"。</summary> |
| `Vector3 Gravity = new(0f, -9.81f, 0f)` | 41 | summary>重力。</summary> |
| `int VelocityIterations = 8` | 44 | summary>速度求解迭代次数。越多越稳但越慢。8次一般够用。</summary> |
| `int PositionIterations = 3` | 47 | summary>位置求解迭代次数（位置修正）。</summary> |
| `bool EnableMultithreading = true` | 50 | summary>是否启用多线程并行模拟。</summary> |
| `bool EnableIslandDecomposition = true` | 53 | summary>是否启用岛屿分解。关了就退化成全局串行。</summary> |
| `bool EnableSleeping = true` | 56 | summary>是否启用休眠机制。</summary> |
| `float SleepLinearVelocityThreshold = 0.05f` | 59 | summary>休眠线速度阈值(m/s)。低于这个且持续一段时间就睡。</summary> |
| `float SleepAngularVelocityThreshold = 0.05f` | 62 | summary>休眠角速度阈值(rad/s)。</summary> |
| `float SleepTimeThreshold = 1.0f` | 65 | summary>进入睡眠前需要保持低速的秒数。</summary> |
| `float Baumgarte = 0.2f` | 68 | summary>Baumgarte位置修正系数，0~1。太大会抖，太小穿透回不来。</summary> |
| `float PenetrationSlop = 0.005f` | 71 | summary>穿透容忍度。小于这个值的穿透不修正，避免抖动。</summary> |
| `int MaxParallelIslands = 16` | 74 | summary>最大并行岛屿数。</summary> |
| `bool EnableCCD = false` | 77 | summary>是否开启CCD(连续碰撞检测)。</summary> |
| `bool Deterministic = true` | 80 | summary>是否开启确定性模式（排序+定点累加，慢一点点）。</summary> |
| `static PhysicsWorldV2Settings Default` | 82 |  |

#### `YamaEngine.Physics.BodyHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:88`
- 继承/泛型尾缀：`: IEquatable<BodyHandle>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理体句柄。外部代码拿这个引用刚体，不直接碰内部数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 90 |  |
| `readonly int Generation` | 91 |  |
| `static readonly BodyHandle Null = new(-1, 0)` | 92 |  |
| `BodyHandle(int index, int generation)` | 94 |  |
| `bool IsValid` | 100 |  |
| `bool Equals(BodyHandle other)` | 101 |  |
| `override bool Equals(object? obj)` | 102 |  |
| `override int GetHashCode()` | 103 |  |
| `static bool operator ==(BodyHandle a, BodyHandle b)` | 104 |  |
| `static bool operator !=(BodyHandle a, BodyHandle b)` | 105 |  |

#### `YamaEngine.Physics.BodyMotionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:111`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 刚体运动类型。静态/运动学/动态。 / /summary>

#### `YamaEngine.Physics.BodySlot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / V2物理世界里单个刚体的运行时数据。 / 用class的话GC压力太大，这里拆成SOA(Structure of Arrays)存。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Active;              // 是否参与模拟` | 125 |  |
| `BodyMotionType MotionType` | 126 |  |
| `int Generation;           // 用于句柄校验，删了又加会换代` | 127 |  |
| `Vector3 Position` | 128 |  |
| `Quaternion Orientation` | 129 |  |
| `Vector3 LinearVelocity` | 130 |  |
| `Vector3 AngularVelocity` | 131 |  |
| `Vector3 ForceAccumulator` | 132 |  |
| `Vector3 TorqueAccumulator` | 133 |  |
| `float Mass` | 134 |  |
| `float InvMass` | 135 |  |
| `Matrix4x4 InvInertiaLocal;   // 局部系下的逆惯性张量` | 136 |  |
| `Matrix4x4 InvInertiaWorld;   // 世界系下的逆惯性张量（每帧更新）` | 137 |  |
| `float LinearDamping` | 138 |  |
| `float AngularDamping` | 139 |  |
| `float SleepTimer;         // 持续低速的时间` | 140 |  |
| `bool IsSleeping` | 141 |  |
| `int IslandId;             // 所属岛屿编号，-1表示未分配` | 142 |  |
| `int ShapeId;              // 形状ID，指向ShapeDatabase` | 143 |  |
| `int CollisionLayer;       // 碰撞层` | 144 |  |
| `int CollisionMask;        // 碰撞掩码` | 145 |  |
| `float Restitution;        // 弹性系数` | 146 |  |
| `float Friction;           // 摩擦系数` | 147 |  |
| `bool IsTrigger;           // 触发器不产生碰撞响应` | 148 |  |
| `bool AutoSleep;           // 是否允许自动休眠` | 149 |  |
| `Vector3 AABBMin;          // 世界AABB（宽相位用）` | 150 |  |
| `Vector3 AABBMax` | 151 |  |
| `bool AABBDirty` | 152 |  |
| `float GravityScale;       // 重力缩放，1为正常` | 153 |  |
| `object? UserData;         // 用户数据，引擎层挂EntityId之类` | 154 |  |

#### `YamaEngine.Physics.ConstraintData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 岛屿。一组通过约束/接触连通的刚体。岛屿之间没有依赖，可并行求解。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 162 |  |
| `readonly List<int> BodyIndices = new(16)` | 163 |  |
| `readonly List<int> ContactIndices = new(16)` | 164 |  |
| `readonly List<int> ConstraintIndices = new(16)` | 165 |  |
| `bool AllSleepingCandidate = true;  // 全员低速则整岛睡眠` | 166 |  |
| `int BodyAIndex` | 169 |  |
| `int BodyBIndex` | 170 |  |
| `ConstraintType Type` | 171 |  |
| `bool Enabled = true` | 172 |  |
| `int IslandId = -1` | 173 |  |
| `Vector3 AnchorA;      // A局部系锚点` | 174 |  |
| `Vector3 AnchorB` | 175 |  |
| `Vector3 ExtraAxis;    // 各种约束的额外轴参数` | 176 |  |
| `float ExtraMin` | 177 |  |
| `float ExtraMax` | 178 |  |
| `float Softness` | 179 |  |
| `float Bias` | 180 |  |
| `ConstraintData(int capacity)` | 182 |  |
| `void Clear()` | 191 |  |

#### `YamaEngine.Physics.PhysicsIsland`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 约束（运行时）。约束求解器消费。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyAIndex` | 209 |  |
| `int BodyBIndex` | 210 |  |
| `ConstraintType Type` | 211 |  |
| `Vector3 AnchorA;          // A局部系锚点` | 212 |  |
| `Vector3 AnchorB` | 213 |  |
| `float Bias` | 214 |  |
| `float Softness` | 215 |  |
| `bool Enabled` | 216 |  |
| `int IslandId` | 217 |  |
| `Vector3 ExtraAxis` | 219 |  |
| `float ExtraMin` | 220 |  |
| `float ExtraMax` | 221 |  |
| `int Id` | 225 | summary>岛屿唯一ID。</summary> |
| `readonly List<int> BodyIndices = new(16)` | 227 | summary>本岛屿包含的刚体索引集合。</summary> |
| `readonly List<int> ContactIndices = new(16)` | 229 | summary>本岛屿包含的接触索引集合。</summary> |
| `readonly List<int> ConstraintIndices = new(16)` | 231 | summary>本岛屿包含的约束索引集合。</summary> |
| `bool AllSleepingCandidate = true` | 234 | summary>全员低速则整岛睡眠。</summary> |
| `void Clear()` | 237 | summary>清空岛屿内容（保留ID）。</summary> |

#### `YamaEngine.Physics.ConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:249`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 约束类型枚举。 / /summary>

#### `YamaEngine.Physics.PhysicsWorldV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:269`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsWorldStats Stats = new()` | 304 |  |

#### `YamaEngine.Physics.PhysicsWorldStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:307`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>统计信息，给Profiler用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyCount` | 309 |  |
| `int DynamicBodyCount` | 310 |  |
| `int SleepingBodyCount` | 311 |  |
| `int ContactCount` | 312 |  |
| `int ConstraintCount` | 313 |  |
| `int IslandCount` | 314 |  |
| `int ActiveIslandCount` | 315 |  |
| `long LastStepMicroseconds` | 316 |  |
| `int SubStepsLastFrame` | 317 |  |
| `PhysicsWorldV2() : this(PhysicsWorldV2Settings.Default)` | 320 |  |
| `PhysicsWorldV2(PhysicsWorldV2Settings settings)` | 322 |  |
| `BodyHandle CreateBody(BodyDesc desc)` | 344 | summary>创建一个刚体并加入世界。</summary> |
| `bool DestroyBody(BodyHandle handle)` | 402 | summary>删除刚体。槽位不真正删除，标记换代复用。</summary> |
| `ref readonly BodySlot GetBodyRef(BodyHandle h)` | 423 |  |
| `void Step(float deltaTime)` | 437 | summary> |
| `void WakeUp(BodyHandle handle)` | 880 | summary>唤醒一个刚体。外部施加力或修改位置时调用。</summary> |
| `int AddPointConstraint(BodyHandle a, BodyHandle b, Vector3 worldAnchor)` | 962 |  |
| `int AddDistanceConstraint(BodyHandle a, BodyHandle b, float distance)` | 982 |  |
| `int AddHingeConstraint(BodyHandle a, BodyHandle b, Vector3 worldAnchor, Vector3 axis)` | 1002 |  |
| `bool RemoveConstraint(int constraintId)` | 1023 |  |
| `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, out RaycastResult result)` | 1043 | summary>射线检测。返回最近命中。</summary> |
| `List<BodyHandle> OverlapBox(Vector3 center, Vector3 halfExtents, int layerMask = ~0)` | 1049 | summary>重叠查询。返回所有AABB重叠的body。</summary> |
| `void SetPosition(BodyHandle handle, Vector3 position)` | 1066 | summary>设置刚体的位置（会唤醒）。</summary> |
| `void SetLinearVelocity(BodyHandle handle, Vector3 velocity)` | 1076 | summary>设置刚体的速度（会唤醒）。</summary> |
| `void ApplyLinearImpulse(BodyHandle handle, Vector3 impulse)` | 1085 | summary>施加冲量（会唤醒）。</summary> |
| `void ApplyAngularImpulse(BodyHandle handle, Vector3 angularImpulse)` | 1095 | summary>施加角冲量。</summary> |
| `void ApplyImpulseAtPoint(BodyHandle handle, Vector3 impulse, Vector3 worldPoint)` | 1105 | summary>在指定世界点施加冲量。</summary> |
| `void ApplyForce(BodyHandle handle, Vector3 force)` | 1119 | summary>施加持续力（持续到下一帧清零）。</summary> |
| `void ApplyTorque(BodyHandle handle, Vector3 torque)` | 1129 | summary>施加持续扭矩。</summary> |
| `int GetBodyCount()` | 1142 |  |
| `int GetContactCount()` | 1143 |  |
| `int GetConstraintCount()` | 1144 |  |
| `int GetSleepingCount()` | 1145 |  |
| `IEnumerable<(BodyHandle handle, Vector3 pos, Quaternion rot)> GetBodySnapshot()` | 1148 | summary>获取所有body的快照（调试用，慎用，会alloc很多）。</summary> |
| `IEnumerable<(Vector3 point, Vector3 normal, float penetration)> GetContactSnapshot()` | 1159 | summary>获取所有接触点（调试可视化用）。</summary> |
| `void Dispose()` | 1175 |  |

#### `YamaEngine.Physics.BodyDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:1191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 创建刚体用的描述结构。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BodyMotionType MotionType` | 1193 |  |
| `Vector3 Position` | 1194 |  |
| `Quaternion Orientation` | 1195 |  |
| `Vector3 LinearVelocity` | 1196 |  |
| `Vector3 AngularVelocity` | 1197 |  |
| `float Mass` | 1198 |  |
| `Matrix4x4 InvInertiaTensor` | 1199 |  |
| `float LinearDamping` | 1200 |  |
| `float AngularDamping` | 1201 |  |
| `float Restitution` | 1202 |  |
| `float Friction` | 1203 |  |
| `bool IsTrigger` | 1204 |  |
| `bool AutoSleep` | 1205 |  |
| `int CollisionLayer` | 1206 |  |
| `int CollisionMask` | 1207 |  |
| `float GravityScale` | 1208 |  |
| `int ShapeId` | 1209 |  |
| `object? UserData` | 1210 |  |
| `static BodyDesc DefaultDynamic` | 1212 |  |
| `static BodyDesc DefaultStatic` | 1227 |  |

#### `YamaEngine.Physics.RaycastResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/PhysicsWorldV2.cs:1246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 射线检测结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BodyHandle Body` | 1248 |  |
| `Vector3 Point` | 1249 |  |
| `Vector3 Normal` | 1250 |  |
| `float Distance` | 1251 |  |
| `bool Hit` | 1252 |  |

### 源文件 `YamaEngine/Physics/RagdollPhysicsSystem.cs`

该文件 2100 行；下列 15 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.RagdollBoneType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃骨头类型。用来标识一根骨头在身体上的位置。 / /summary>

#### `YamaEngine.Physics.RagdollJointType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 关节类型。不同关节有不同的自由度限制。 / /summary>

#### `YamaEngine.Physics.RagdollBone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：60
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃骨头。对应一个刚体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 106 |  |
| `RagdollBoneType BoneType` | 107 |  |
| `string Name = ""` | 108 |  |
| `string BoneName = ""` | 112 | summary>骨骼名称（对应动画骨骼名）。</summary> |
| `string ParentBoneName = ""` | 115 | summary>父骨骼名称（空字符串表示根骨骼）。</summary> |
| `BoneColliderShape ColliderShape = BoneColliderShape.Capsule` | 118 | summary>碰撞体形状。</summary> |
| `PhysicsVector3 ColliderHalfExtents = new PhysicsVector3(0.05f, 0.15f, 0.05f)` | 121 | summary>碰撞体半尺寸（Box）或半径（Sphere/Capsule）。</summary> |
| `PhysicsVector3 ColliderOffset = PhysicsVector3.Zero` | 124 | summary>碰撞体在骨骼空间中的位置偏移。</summary> |
| `RagdollJointType JointType = RagdollJointType.BallSocket` | 127 | summary>与父骨骼之间的关节类型。</summary> |
| `PhysicsVector3 AnchorOffsetSelf = new PhysicsVector3(0, 0.15f, 0)` | 130 | summary>关节锚点在当前骨骼本地空间的偏移。</summary> |
| `PhysicsVector3 AnchorOffsetParent = new PhysicsVector3(0, -0.15f, 0)` | 133 | summary>关节锚点在父骨骼本地空间的偏移。</summary> |
| `int CollisionLayer = 1` | 136 | summary>碰撞层。</summary> |
| `string Group = "fullbody"` | 139 | summary>骨骼所属"组"（用于分部位激活）。</summary> |
| `Dictionary<string, float> JointParams = new Dictionary<string, float>()` | 142 | summary>关节参数（可选，用于具体关节配置）。</summary> |
| `int ParentId = -1` | 145 |  |
| `List<int> ChildIds = new(4)` | 146 |  |
| `Vector3 Position` | 149 |  |
| `Quaternion Orientation = Quaternion.Identity` | 150 |  |
| `Vector3 LinearVelocity` | 151 |  |
| `Vector3 AngularVelocity` | 152 |  |
| `Vector3 Force` | 153 |  |
| `Vector3 Torque` | 154 |  |
| `float Mass = 1f` | 157 |  |
| `float InverseMass = 1f` | 158 |  |
| `Matrix4x4 InertiaTensor = Matrix4x4.Identity` | 159 |  |
| `Matrix4x4 InverseInertiaTensor = Matrix4x4.Identity` | 160 |  |
| `Matrix4x4 LocalInertiaTensor = Matrix4x4.Identity` | 161 |  |
| `Vector3 LocalShapeOffset = Vector3.Zero` | 164 |  |
| `float CapsuleRadius = 0.1f` | 165 |  |
| `float CapsuleLength = 0.5f` | 166 |  |
| `Vector3 LocalShapeAxis = Vector3.UnitY;  // 胶囊沿哪个轴` | 167 |  |
| `Vector3 LocalPosition;       // 相对父骨头的位置(骨骼空间)` | 170 |  |
| `Quaternion LocalRotation;    // 相对父骨头的旋转` | 171 |  |
| `float LinearDamping = 0.05f` | 174 |  |
| `float AngularDamping = 0.15f` | 175 |  |
| `bool IsSleeping` | 178 |  |
| `float SleepTimer` | 179 |  |
| `bool EnableSelfCollision` | 182 |  |
| `int CollisionGroup` | 183 |  |
| `int CollisionMask = ~0` | 184 |  |
| `Vector3 LocalAnchorParent;   // 在父骨头坐标系下的关节锚点` | 187 |  |
| `Vector3 LocalAnchorSelf;     // 在自己坐标系下的关节锚点` | 188 |  |
| `Quaternion AnimTargetRotation = Quaternion.Identity` | 191 |  |
| `float AnimBlendWeight` | 192 |  |
| `bool IsHighlighted` | 195 |  |
| `int LastContactCount` | 196 |  |
| `bool IsRoot` | 198 |  |
| `void GetCapsuleEndpoints(out Vector3 p0, out Vector3 p1)` | 201 | summary>获取世界空间下的胶囊端点。</summary> |
| `void GetAABB(out Vector3 min, out Vector3 max)` | 211 | summary>获取胶囊的AABB。</summary> |
| `void SetMass(float mass)` | 220 | summary>设置质量并重算惯性。</summary> |
| `void ComputeInertia()` | 228 | summary>计算胶囊的惯性张量。</summary> |
| `void UpdateWorldInertia()` | 276 | summary>更新世界空间惯性张量。</summary> |
| `void ApplyForce(Vector3 force)` | 284 | summary>应用力到骨头质心。</summary> |
| `void ApplyForceAtPoint(Vector3 force, Vector3 worldPoint)` | 291 | summary>应用力到世界空间某点(产生扭矩)。</summary> |
| `void ApplyImpulse(Vector3 impulse)` | 300 | summary>应用冲量。</summary> |
| `void ApplyImpulseAtPoint(Vector3 impulse, Vector3 worldPoint)` | 308 | summary>应用冲量到世界空间某点。</summary> |
| `void ApplyTorque(Vector3 torque)` | 318 | summary>应用扭矩。</summary> |
| `void WakeUp()` | 325 | summary>唤醒。</summary> |
| `Vector3 GetVelocityAtPoint(Vector3 worldPoint)` | 332 | summary>获取某点的线速度。</summary> |
| `void Integrate(float dt, Vector3 gravity)` | 339 | summary>积分位置和速度。</summary> |

#### `YamaEngine.Physics.RagdollJoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:405`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃关节。连接两根骨头，限制相对运动。 / 参考: Bullet的btConeTwistConstraint, PhysX的D6Joint。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 407 |  |
| `int BoneAId;     // 父骨头` | 408 |  |
| `int BoneBId;     // 子骨头` | 409 |  |
| `RagdollJointType Type` | 410 |  |
| `Vector3 LocalAnchorA` | 413 |  |
| `Vector3 LocalAnchorB` | 414 |  |
| `Quaternion ReferenceRotation = Quaternion.Identity` | 417 |  |
| `float Swing1Limit = MathF.PI * 0.5f;   // 绕X轴摆动角度限制(弧度)` | 420 |  |
| `float Swing2Limit = MathF.PI * 0.5f;   // 绕Z轴摆动角度限制` | 421 |  |
| `float TwistLimit = MathF.PI * 0.3f;    // 绕Y轴扭转限制` | 422 |  |
| `float Swing1Restitution = 0.1f;        // 摆动到极限的反弹` | 423 |  |
| `float Swing2Restitution = 0.1f` | 424 |  |
| `float TwistRestitution = 0.1f` | 425 |  |
| `bool EnableSwingSpring` | 428 |  |
| `float SwingStiffness = 0f` | 429 |  |
| `float SwingDamping = 0f` | 430 |  |
| `Quaternion SwingTargetRotation = Quaternion.Identity` | 431 |  |
| `bool EnableTwistSpring` | 433 |  |
| `float TwistStiffness = 0f` | 434 |  |
| `float TwistDamping = 0f` | 435 |  |
| `float TwistTargetAngle = 0f` | 436 |  |
| `float Softness = 0.1f` | 439 |  |
| `float BiasFactor = 0.2f` | 440 |  |
| `float RelaxationFactor = 1f` | 441 |  |
| `bool EnableDrive` | 444 |  |
| `float DriveStiffness = 50f` | 445 |  |
| `float DriveDamping = 5f` | 446 |  |
| `Quaternion DriveTargetRotation = Quaternion.Identity` | 447 |  |
| `float Friction = 0.1f` | 456 |  |
| `bool CanBreak` | 459 |  |
| `float BreakForce = float.MaxValue` | 460 |  |
| `float BreakTorque = float.MaxValue` | 461 |  |
| `bool IsBroken` | 462 |  |
| `bool CheckBreak(Vector3 force, Vector3 torque)` | 465 | summary>检查是否需要断开。</summary> |

#### `YamaEngine.Physics.RagdollConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:485`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃配置。定义骨头和关节的结构。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<RagdollBone> Bones = new()` | 487 |  |
| `List<RagdollJoint> Joints = new()` | 488 |  |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 489 |  |
| `float TotalMass = 75f` | 490 |  |
| `float GroundFriction = 0.6f` | 491 |  |
| `float GroundRestitution = 0.1f` | 492 |  |
| `float LinearSleepThreshold = 0.1f` | 493 |  |
| `float AngularSleepThreshold = 0.2f` | 494 |  |
| `float SleepTimeThreshold = 1f` | 495 |  |
| `int SolverIterations = 10` | 496 |  |
| `bool EnableSelfCollision = false` | 497 |  |
| `float SelfCollisionBias = 0.01f` | 498 |  |
| `bool UseDefaultHumanoid = true` | 502 | summary>骨骼列表为空时是否自动生成默认人体骨骼。</summary> |
| `float DefaultHeight = 1.8f` | 505 | summary>生成默认人体骨骼时的身高（米）。</summary> |
| `float MassScale = 1f` | 508 | summary>整体质量缩放系数。</summary> |
| `float Friction = 0.6f` | 511 | summary>骨骼刚体摩擦系数。</summary> |
| `float Restitution = 0.1f` | 514 | summary>骨骼刚体弹性系数。</summary> |
| `float LinearDamping = 0.05f` | 517 | summary>骨骼刚体线速度阻尼。</summary> |
| `float AngularDamping = 0.15f` | 520 | summary>骨骼刚体角速度阻尼。</summary> |
| `float ColliderScale = 1f` | 523 | summary>碰撞体整体缩放系数。</summary> |
| `Dictionary<string, string> BoneGroupMapping = new Dictionary<string, string>()` | 526 | summary>骨骼名称到部位组的映射（用于分部位激活）。</summary> |
| `static RagdollConfig CreateHumanoid(float height = 1.8f, float totalMass = 75f)` | 529 | summary>创建标准人形布娃娃。</summary> |
| `static RagdollConfig CreateQuadruped(float length = 1.2f, float totalMass = 30f)` | 635 | summary>创建四足动物布娃娃(狗/狼那种)。</summary> |

#### `YamaEngine.Physics.RagdollContact`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:724`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃碰撞接触信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneId` | 726 |  |
| `Vector3 Point` | 727 |  |
| `Vector3 Normal` | 728 |  |
| `float Penetration` | 729 |  |
| `Vector3 OtherVelocity` | 730 |  |
| `int OtherEntityId` | 731 |  |
| `float Friction` | 732 |  |
| `float Restitution` | 733 |  |

#### `YamaEngine.Physics.IRagdollWorldQuery`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:739`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃世界查询接口。负责碰撞检测和外部刚体交互。 / /summary>

#### `YamaEngine.Physics.RagdollPhysicsSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:757`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃系统。管理一整个布娃娃的所有骨头和关节。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<RagdollBone> Bones` | 775 |  |
| `IReadOnlyList<RagdollJoint> Joints` | 776 |  |
| `IReadOnlyList<RagdollContact> Contacts` | 777 |  |
| `RagdollConfig Config` | 778 |  |
| `bool IsActive` | 779 |  |
| `float ElapsedTime` | 780 |  |
| `int StepCount` | 781 |  |
| `int ContactCount` | 782 |  |
| `float LastStepTimeMs` | 783 |  |
| `float BlendWeight` | 785 |  |
| `RagdollBone? Root` | 791 |  |
| `RagdollPhysicsSystem(RagdollConfig config)` | 797 |  |
| `void BindWorld(IRagdollWorldQuery world)` | 877 |  |
| `void InitializeFromPose(Dictionary<RagdollBoneType, (Vector3 pos, Quaternion rot)> pose)` | 890 | summary> |
| `void ApplyInitialVelocity(Vector3 linear, Vector3 angular)` | 922 | summary> |
| `void ApplyImpulseAtBone(RagdollBoneType boneType, Vector3 impulse, Vector3 worldPoint)` | 935 | summary> |
| `void Pause()` | 969 | summary>暂停(冻结所有骨头)。</summary> |
| `void Resume()` | 980 | summary>恢复。</summary> |
| `void Update(float dt)` | 994 | summary> |
| `RagdollBone? GetBone(RagdollBoneType type)` | 1669 | summary>获取骨头。</summary> |
| `RagdollBone? GetBone(int id)` | 1675 | summary>获取骨头。</summary> |
| `RagdollJoint? GetJoint(int id)` | 1681 | summary>获取关节。</summary> |
| `RagdollJoint? GetJoint(int boneAId, int boneBId)` | 1687 | summary>获取两根骨头之间的关节。</summary> |
| `Vector3 GetCenter()` | 1695 | summary>获取整个布娃娃的中心位置(骨盆位置)。</summary> |
| `Vector3 GetAverageVelocity()` | 1701 | summary>获取整个布娃娃的平均速度。</summary> |
| `void GetAABB(out Vector3 min, out Vector3 max)` | 1715 | summary>获取AABB。</summary> |
| `Dictionary<RagdollBoneType, (Vector3 pos, Quaternion rot)> GetPose()` | 1728 | summary>获取所有骨头的姿态(用于动画系统)。</summary> |
| `void SetAnimTarget(Dictionary<RagdollBoneType, Quaternion> targetRotations, float weight)` | 1739 | summary>设置目标动画姿态(用于active ragdoll混合)。</summary> |
| `bool BreakJoint(int jointId)` | 1765 | summary>断开某个关节(模拟断肢)。</summary> |
| `void RepairAllJoints()` | 1774 | summary>重新连接所有断开的关节。</summary> |
| `void ApplyImpulseToExternal(int bodyId, Vector3 impulse, Vector3 worldPoint)` | 1781 | summary>把布娃娃应用到某个外部刚体(把布娃娃作为一个整体推其他物体)。</summary> |
| `void Dispose()` | 1786 |  |

#### `YamaEngine.Physics.RagdollManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:1805`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃管理器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 1815 |  |
| `int ActiveCount` | 1816 |  |
| `int MaxActiveRagdolls` | 1817 |  |
| `void BindWorld(IRagdollWorldQuery world)` | 1823 |  |
| `int Create(RagdollConfig config)` | 1831 | summary>创建一个布娃娃。</summary> |
| `RagdollPhysicsSystem? Get(int id)` | 1860 | summary>获取布娃娃。</summary> |
| `bool Remove(int id)` | 1866 | summary>移除布娃娃。</summary> |
| `void UpdateAll(float dt)` | 1879 | summary>更新所有布娃娃。</summary> |
| `void Clear()` | 1910 | summary>清空所有。</summary> |
| `void Dispose()` | 1918 |  |

#### `YamaEngine.Physics.RagdollDebugDraw`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:1929`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>布娃娃调试绘制数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CapsuleP0` | 1931 |  |
| `Vector3 CapsuleP1` | 1932 |  |
| `float Radius` | 1933 |  |
| `Vector4 Color` | 1934 |  |
| `bool IsSleeping` | 1935 |  |
| `int BoneId` | 1936 |  |

#### `YamaEngine.Physics.RagdollDebugExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:1942`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 调试绘制扩展。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void CollectDebugDraw(this RagdollPhysicsSystem ragdoll, List<RagdollDebugDraw> output)` | 1945 | summary>收集所有骨头的调试绘制数据。</summary> |
| `static void CollectJointDebugDraw(this RagdollPhysicsSystem ragdoll, List<(Vector3 a, Vector3 b)> output)` | 1964 | summary>收集所有关节的调试绘制数据(连接线)。</summary> |

#### `YamaEngine.Physics.RagdollWound`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:1984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>伤口信息(被攻击的位置)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RagdollBoneType BoneType` | 1986 |  |
| `Vector3 LocalPosition;   // 在骨头局部系下的位置` | 1987 |  |
| `Vector3 ImpulseDirection` | 1988 |  |
| `float ImpulseMagnitude` | 1989 |  |
| `float Damage` | 1990 |  |
| `float Timestamp` | 1991 |  |

#### `YamaEngine.Physics.RagdollWoundExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:1995`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>伤口管理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void ApplyDamage(this RagdollPhysicsSystem ragdoll, RagdollWound wound)` | 1998 | summary>对布娃娃施加伤害。</summary> |
| `static void ApplyExplosion(this RagdollPhysicsSystem ragdoll, Vector3 center, float radius, float force)` | 2013 | summary>施加爆炸冲击。</summary> |

#### `YamaEngine.Physics.RagdollSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:2040`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Positions` | 2042 |  |
| `Quaternion[] Orientations` | 2043 |  |
| `Vector3[] LinearVelocities` | 2044 |  |
| `Vector3[] AngularVelocities` | 2045 |  |
| `bool[] JointBroken` | 2046 |  |
| `float ElapsedTime` | 2047 |  |
| `int StepCount` | 2048 |  |

#### `YamaEngine.Physics.RagdollSerializationExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RagdollPhysicsSystem.cs:2052`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>序列化扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RagdollSnapshot SaveState(this RagdollPhysicsSystem ragdoll)` | 2054 |  |
| `static void LoadState(this RagdollPhysicsSystem ragdoll, in RagdollSnapshot snap)` | 2082 |  |

### 源文件 `YamaEngine/Physics/RagdollSystem.cs`

该文件 899 行；下列 7 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Physics.BoneColliderShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>布娃娃骨骼碰撞体形状类型。</summary>

#### `YamaEngine.Physics.RagdollBoneConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃骨骼配置：描述单个骨骼的物理属性和连接关系。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName` | 48 | summary>骨骼名称（对应动画骨骼名）。</summary> |
| `string ParentBoneName` | 51 | summary>父骨骼名称（空字符串表示根骨骼）。</summary> |
| `BoneColliderShape ColliderShape` | 54 | summary>碰撞体形状。</summary> |
| `PhysicsVector3 ColliderHalfExtents` | 57 | summary>碰撞体半尺寸（Box）或半径（Sphere/Capsule）。</summary> |
| `float CapsuleLength` | 60 | summary>胶囊体长度（仅Capsule有效）。</summary> |
| `PhysicsVector3 ColliderOffset` | 63 | summary>碰撞体在骨骼空间中的位置偏移。</summary> |
| `RagdollJointType JointType` | 66 | summary>与父骨骼之间的关节类型。</summary> |
| `PhysicsVector3 AnchorOffsetSelf` | 69 | summary>关节锚点在当前骨骼本地空间的偏移。</summary> |
| `PhysicsVector3 AnchorOffsetParent` | 72 | summary>关节锚点在父骨骼本地空间的偏移。</summary> |
| `float Mass` | 75 | summary>骨骼刚体质量（千克）。</summary> |
| `int CollisionLayer` | 78 | summary>碰撞层。</summary> |
| `int CollisionMask` | 81 | summary>碰撞掩码。</summary> |
| `string Group` | 84 | summary>是否属于"组"（用于分部位激活）。</summary> |
| `Dictionary<string, float> JointParams` | 87 | summary>关节参数（可选，用于具体关节配置）。</summary> |

#### `YamaEngine.Physics.RagdollInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃实例：运行时的物理骨骼体和关节集合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, RigidBody> BoneBodies` | 104 | summary>骨骼名称到物理刚体的映射。</summary> |
| `Dictionary<string, PhysicsJoint> Joints` | 107 | summary>骨骼名称到关节的映射。</summary> |
| `Dictionary<string, PhysicsTransform> BoneTransforms` | 110 | summary>骨骼名称到骨骼世界变换的缓存。</summary> |
| `bool IsActive` | 113 | summary>布娃娃是否已激活。</summary> |
| `RagdollConfig Config` | 116 | summary>布娃娃配置引用。</summary> |
| `int EntityId` | 119 | summary>所属实体ID。</summary> |
| `JacobianSolver Solver` | 122 | summary>关节求解器。</summary> |
| `RagdollInstance(RagdollConfig config, int entityId)` | 124 |  |
| `bool TryGetBoneBody(string boneName, out RigidBody body)` | 131 | summary>获取指定骨骼的刚体。</summary> |
| `bool TryGetJoint(string boneName, out PhysicsJoint joint)` | 137 | summary>获取指定骨骼的关节。</summary> |
| `void UpdateBoneTransforms()` | 143 | summary>更新骨骼变换缓存。</summary> |
| `void ApplyImpulseToAll(PhysicsVector3 impulse)` | 153 | summary>对所有骨骼施加冲量。</summary> |
| `void ApplyExplosion(PhysicsVector3 center, float force, float radius)` | 165 | summary>在指定世界位置对所有骨骼施加爆炸力。</summary> |

#### `YamaEngine.Physics.RagdollCreator`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 从骨骼配置创建布娃娃实例。 / 为每根骨骼创建碰撞体，在相邻骨骼之间创建关节。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RagdollInstance Create(RagdollConfig config,` | 206 | summary>创建布娃娃实例。</summary> |

#### `YamaEngine.Physics.RagdollState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:578`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>布娃娃状态。</summary>

#### `YamaEngine.Physics.RagdollController`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:591`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布娃娃控制器：管理动画到布娃娃的混合过渡。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RagdollInstance Instance` | 594 | summary>布娃娃实例。</summary> |
| `RagdollState State` | 597 | summary>当前状态。</summary> |
| `float BlendFactor` | 600 | summary>混合因子（0=全动画, 1=全布娃娃）。</summary> |
| `float BlendSpeed` | 603 | summary>混合速度（每秒增加量）。</summary> |
| `Dictionary<string, float> BoneBlendWeights` | 606 | summary>骨骼混合权重（可选，默认全部相同权重）。</summary> |
| `float GroundDampingFactor` | 609 | summary>触地后速度衰减率。</summary> |
| `GroundContactDetection GroundContact` | 612 | summary>地面接触检测器。</summary> |
| `RagdollController(RagdollInstance instance)` | 614 |  |
| `void StartRagdoll(PhysicsVector3 initialVelocity)` | 624 | summary> |
| `void StopRagdoll()` | 645 | summary> |
| `void ActivateGroup(string group, PhysicsVector3 initialVelocity)` | 657 | summary> |
| `void ApplyImpulse(string boneName, PhysicsVector3 impulse)` | 684 | summary> |
| `void ApplyExplosion(PhysicsVector3 center, float force, float radius)` | 695 | summary> |
| `bool GetBoneTransform(string boneName, out PhysicsTransform transform)` | 706 | summary> |
| `void SetBoneTransform(string boneName, PhysicsTransform transform)` | 719 | summary> |
| `void Update(float dt)` | 747 | summary> |
| `void SolveJoints(float dt)` | 769 | summary> |

#### `YamaEngine.Physics.GroundContactDetection`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RagdollSystem.cs:783`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 地面接触检测：检测布娃娃哪些部位接触地面，触地后逐渐降低速度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GroundHeight` | 789 | summary>地面高度（世界Y坐标）。</summary> |
| `float ContactThreshold` | 792 | summary>接触阈值（距离地面多远算接触）。</summary> |
| `float GroundFriction` | 795 | summary>触地摩擦系数。</summary> |
| `float GroundDamping` | 798 | summary>触地阻尼系数（每帧速度衰减）。</summary> |
| `List<string> ContactBones` | 801 | summary>当前帧接触地面的骨骼列表。</summary> |
| `Dictionary<string, float> BoneContactDistances` | 804 | summary>所有骨骼的触地信息。</summary> |
| `GroundContactDetection(RagdollInstance instance)` | 806 |  |
| `void Update(float dt)` | 814 | summary> |
| `bool IsBoneInContact(string boneName)` | 882 | summary> |
| `int ContactCount` | 890 | summary> |
| `bool IsLyingOnGround` | 895 | summary> |

### 源文件 `YamaEngine/Physics/Real/Colliders.cs`

该文件 609 行；下列 10 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.Real.Collider`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 碰撞体基类 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColliderType Type` | 12 |  |
| `Rigidbody? Body` | 13 |  |
| `Vector3 Center` | 14 |  |
| `Quaternion Rotation` | 15 |  |
| `Vector3 Scale` | 16 |  |
| `bool IsTrigger` | 17 |  |
| `PhysicsMaterial? Material` | 18 |  |
| `Collider(ColliderType type)` | 20 |  |
| `abstract AABB GetBoundingBox()` | 25 |  |
| `abstract RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | 26 |  |
| `abstract MassProperties CalculateMassProperties(float density)` | 27 |  |
| `void AttachToBody(Rigidbody body)` | 29 |  |
| `void DetachFromBody()` | 34 |  |
| `Matrix4x4 GetWorldTransform()` | 42 | summary> |

#### `YamaEngine.Physics.Real.AABB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 轴对齐包围盒 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 58 |  |
| `Vector3 Max` | 59 |  |
| `AABB(Vector3 min, Vector3 max)` | 61 |  |
| `Vector3 Center` | 67 |  |
| `Vector3 Extents` | 68 |  |
| `Vector3 Size` | 69 |  |
| `bool Contains(Vector3 point)` | 71 |  |
| `bool Intersects(AABB other)` | 78 |  |
| `static AABB Union(AABB a, AABB b)` | 85 |  |

#### `YamaEngine.Physics.Real.RaycastHit`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 射线检测结果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Collider Collider` | 99 |  |
| `Vector3 Point` | 100 |  |
| `Vector3 Normal` | 101 |  |
| `float Distance` | 102 |  |
| `Rigidbody? Rigidbody` | 103 |  |
| `RaycastHit(Collider collider, Vector3 point, Vector3 normal, float distance, Rigidbody? rigidbody = null)` | 105 |  |

#### `YamaEngine.Physics.Real.ColliderDescription`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 碰撞描述 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColliderType Type` | 120 |  |
| `Vector3 Center` | 121 |  |
| `Quaternion Rotation` | 122 |  |
| `Vector3 Scale` | 123 |  |
| `bool IsTrigger` | 124 |  |
| `PhysicsMaterial? Material` | 125 |  |
| `Vector3 Size` | 128 |  |
| `float Radius` | 129 |  |
| `float Height` | 130 |  |
| `Vector3[]? Vertices` | 131 |  |
| `int[]? Indices` | 132 |  |

#### `YamaEngine.Physics.Real.ColliderType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 碰撞类型 / /summary>

#### `YamaEngine.Physics.Real.MassProperties`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 质量属性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Mass` | 151 |  |
| `Matrix4x4 InertiaTensor` | 152 |  |
| `Vector3 CenterOfMass` | 153 |  |

#### `YamaEngine.Physics.Real.BoxCollider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:159`
- 继承/泛型尾缀：`: Collider`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 盒碰撞体 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Size` | 161 |  |
| `BoxCollider(ColliderDescription desc) : base(ColliderType.Box)` | 163 |  |
| `override AABB GetBoundingBox()` | 173 |  |
| `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | 202 |  |
| `override MassProperties CalculateMassProperties(float density)` | 280 |  |

#### `YamaEngine.Physics.Real.SphereCollider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:308`
- 继承/泛型尾缀：`: Collider`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 球体碰撞体 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 310 |  |
| `SphereCollider(ColliderDescription desc) : base(ColliderType.Sphere)` | 312 |  |
| `override AABB GetBoundingBox()` | 320 |  |
| `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | 333 |  |
| `override MassProperties CalculateMassProperties(float density)` | 364 |  |

#### `YamaEngine.Physics.Real.CapsuleCollider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:389`
- 继承/泛型尾缀：`: Collider`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 胶囊碰撞体 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 391 |  |
| `float Height` | 392 |  |
| `CapsuleCollider(ColliderDescription desc) : base(ColliderType.Capsule)` | 394 |  |
| `override AABB GetBoundingBox()` | 403 |  |
| `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | 420 |  |
| `override MassProperties CalculateMassProperties(float density)` | 471 |  |

#### `YamaEngine.Physics.Real.MeshCollider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Colliders.cs:500`
- 继承/泛型尾缀：`: Collider`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 网格碰撞体（简化实现） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices` | 502 |  |
| `int[] Indices` | 503 |  |
| `MeshCollider(ColliderDescription desc) : base(ColliderType.Mesh)` | 505 |  |
| `override AABB GetBoundingBox()` | 516 |  |
| `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | 539 |  |
| `override MassProperties CalculateMassProperties(float density)` | 583 |  |

### 源文件 `YamaEngine/Physics/Real/CollisionDetection.cs`

该文件 539 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Physics.Real.Vector3MathExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/Real/CollisionDetection.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / Vector3 数学扩展。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 WithComponent(this Vector3 v, int index, float value)` | 14 | summary>将指定分量替换为新值。</summary> |

#### `YamaEngine.Physics.Real.BroadPhase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/CollisionDetection.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 宽相位碰撞检测 - 使用 AABB 树进行快速剔除 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void UpdateColliderBounds()` | 34 |  |
| `void SetColliders(List<Collider> colliders)` | 43 |  |
| `List<(Collider, Collider)> FindPotentialCollisions(List<Collider> colliders)` | 62 |  |
| `AabbTree(List<Collider> colliders)` | 118 |  |
| `List<Collider> Query(AABB query)` | 197 |  |
| `AABB AABB` | 222 |  |
| `Collider? Collider` | 223 |  |
| `Node? Left` | 224 |  |
| `Node? Right` | 225 |  |
| `int Height` | 226 |  |
| `bool IsLeaf` | 227 |  |

#### `YamaEngine.Physics.Real.NarrowPhase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/CollisionDetection.cs:235`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 窄相位碰撞检测 - 精确的碰撞检测 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Contact> GenerateContacts(Collider colliderA, Collider colliderB)` | 237 |  |

### 源文件 `YamaEngine/Physics/Real/Constraints.cs`

该文件 213 行；下列 4 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.Real.Constraint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/Real/Constraints.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 约束基类 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 12 | summary>是否启用该约束。</summary> |
| `Rigidbody? BodyA` | 14 | summary>连接的刚体 A。</summary> |
| `Rigidbody? BodyB` | 16 | summary>连接的刚体 B。</summary> |
| `Constraint(Rigidbody? bodyA, Rigidbody? bodyB)` | 18 |  |
| `abstract void Solve(float deltaTime)` | 25 | summary>对两个刚体施加约束力。</summary> |

#### `YamaEngine.Physics.Real.HingeConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Constraints.cs:31`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 铰链约束 - 限制物体绕特定轴旋转 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HingeConstraint(Rigidbody? bodyA, Rigidbody? bodyB, Vector3 anchorA, Vector3 anchorB, Vector3 axis)` | 37 |  |
| `override void Solve(float deltaTime)` | 45 |  |

#### `YamaEngine.Physics.Real.SpringConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Constraints.cs:87`
- 继承/泛型尾缀：`: Constraint`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 弹簧约束 - 类似于弹簧的弹性连接 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpringConstraint(Rigidbody? bodyA, Rigidbody? bodyB, Vector3 anchorA, Vector3 anchorB, float stiffness, float damping)` | 95 |  |
| `void SetStiffness(float stiffness)` | 105 |  |
| `void SetDamping(float damping)` | 110 |  |
| `void SetRestLength(float length)` | 115 |  |
| `override void Solve(float deltaTime)` | 120 |  |

#### `YamaEngine.Physics.Real.Solver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Constraints.cs:175`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 求解器 - 协调所有约束的求解 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Solver(PhysicsSettings settings)` | 181 |  |
| `void PreSolve(List<Constraint> constraints, float deltaTime)` | 191 | summary> |
| `void Iterate(List<Constraint> constraints, float deltaTime, int iterations)` | 205 | summary> |

### 源文件 `YamaEngine/Physics/Real/ContactManager.cs`

该文件 412 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.Real.Contact`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Real/ContactManager.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 碰撞接触点 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Point;           // 接触点（世界空间）` | 12 |  |
| `Vector3 Normal;          // 接触法线（从A指向B）` | 13 |  |
| `float PenetrationDepth;   // 穿透深度` | 14 |  |
| `Rigidbody? BodyA;        // 刚体A` | 15 |  |
| `Rigidbody? BodyB;        // 刚体B` | 16 |  |
| `Collider? ColliderA;     // 碰撞体A` | 17 |  |
| `Collider? ColliderB;     // 碰撞体B` | 18 |  |
| `Vector3 PointA;          // 刚体A上的接触点（局部空间）` | 19 |  |
| `Vector3 PointB;          // 刚体B上的接触点（局部空间）` | 20 |  |
| `float Friction;          // 摩擦系数` | 21 |  |
| `float Restitution;       // 恢复系数（弹性）` | 22 |  |
| `Vector3 NormalImpulse` | 25 |  |
| `float BiasImpulse` | 28 | summary>Baumgarte 穿透修正冲量（标量，沿法线方向）。Split-impulse：与 NormalImpulse |
| `Vector3 TangentImpulse` | 29 |  |
| `float EffectiveMassNormal` | 30 |  |
| `float EffectiveMassTangent` | 31 |  |
| `float Bias` | 32 |  |
| `int WarmStartIteration` | 33 |  |

#### `YamaEngine.Physics.Real.ContactManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/ContactManager.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 接触管理器 - 管理所有碰撞接触 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LastStepFrictionImpulse = 0f` | 46 | summary>本帧（SolveContacts 期间）所有接触点摩擦冲量绝对值之和。Step 开始时清零。</summary> |
| `float LastStepNormalImpulse = 0f` | 48 | summary>本帧流形法向冲量之和（摩擦上限的实际取值）。Step 开始时清零。</summary> |
| `IReadOnlyList<Contact> Contacts` | 50 |  |
| `int ContactCount` | 51 |  |
| `void AddContact(Contact contact)` | 56 | summary> |
| `void WarmStart(int iterations)` | 89 | summary> |
| `void SolveContacts(float deltaTime)` | 131 | summary> |
| `void Clear()` | 406 | summary> |

### 源文件 `YamaEngine/Physics/Real/EnhancedContactSolver.cs`

该文件 737 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.Real.EnhancedContact`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Real/EnhancedContactSolver.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 增强接触点: 在基础 Contact 上扩展更多真实物理数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Point` | 35 |  |
| `Vector3 Normal` | 36 |  |
| `float PenetrationDepth` | 37 |  |
| `Rigidbody? BodyA` | 38 |  |
| `Rigidbody? BodyB` | 39 |  |
| `Collider? ColliderA` | 40 |  |
| `Collider? ColliderB` | 41 |  |
| `Vector3 PointA` | 42 |  |
| `Vector3 PointB` | 43 |  |
| `float StaticFriction` | 46 |  |
| `float DynamicFriction` | 47 |  |
| `float Restitution` | 48 |  |
| `float RollingFriction` | 49 |  |
| `float NormalImpulse` | 52 |  |
| `Vector2 TangentImpulse;   // 双切线冲量 (t1, t2)` | 53 |  |
| `float EffectiveMassNormal` | 54 |  |
| `Vector2 EffectiveMassTangent` | 55 |  |
| `float PositionBias` | 56 |  |
| `Vector3 Tangent1` | 59 |  |
| `Vector3 Tangent2` | 60 |  |
| `float ImpactSpeed;        // 碰撞瞬间法向相对速度` | 63 |  |
| `float ImpactEnergy;       // 碰撞动能 (用于变形/声效)` | 64 |  |
| `bool IsNewContact;        // 是否为本次 Step 新生成的接触` | 65 |  |
| `ulong FeatureId;          // 接触特征码 (用于跨帧匹配)` | 68 |  |
| `int PersistedFrames;      // 已持续的帧数` | 69 |  |
| `bool HasRollingFriction` | 72 |  |

#### `YamaEngine.Physics.Real.EnhancedSolverSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/EnhancedContactSolver.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 增强型接触求解器配置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Iterations = 10` | 81 | summary>求解器迭代次数 (更多=更稳定但更慢)</summary> |
| `int PositionIterations = 10` | 84 | summary>位置修正迭代次数 (通常等于 Iterations)</summary> |
| `float Baumgarte = 0.2f` | 87 | summary>Baumgarte 速度偏差因子 (0.1~0.3, 越大越激进修正穿透)</summary> |
| `float Slop = 0.005f` | 90 | summary>允许的穿透余量 (m), 防止抖动</summary> |
| `float PositionCorrectionPercent = 0.4f` | 93 | summary>位置修正比例 (0.2~0.8)</summary> |
| `float RestitutionThreshold = 1.0f` | 96 | summary>恢复速度阈值 (m/s): 低于此速度的碰撞不弹跳</summary> |
| `float StaticFrictionThreshold = 0.5f` | 99 | summary>静摩擦速度阈值 (m/s): 低于此速度使用静摩擦</summary> |
| `float StackStabilizationFactor = 0.15f` | 102 | summary>堆叠稳定因子: 额外的位置修正, 防止下沉</summary> |
| `bool EnableRollingFriction = true` | 105 | summary>是否启用滚动摩擦</summary> |
| `bool EnableContactPersistence = true` | 108 | summary>是否启用接触持久性 (跨帧保持接触)</summary> |
| `int MaxPersistedFrames = 60` | 111 | summary>最大持久帧数 (超过后重新匹配)</summary> |
| `int ImpulseDistributionPasses = 1` | 114 | summary>冲量分配次数: 影响堆叠传力均匀性</summary> |

#### `YamaEngine.Physics.Real.EnhancedContactSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/EnhancedContactSolver.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 增强型接触求解器 —— 替代 ContactManager 中的基础求解逻辑 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalContacts` | 127 |  |
| `int PersistentContacts` | 128 |  |
| `float MaxImpactSpeed` | 129 |  |
| `float TotalImpactEnergy` | 130 |  |
| `IReadOnlyList<EnhancedContact> Contacts` | 132 |  |
| `EnhancedContactSolver(EnhancedSolverSettings? settings = null)` | 134 |  |
| `void AddContact(` | 142 | summary> |
| `void WarmStart()` | 212 | summary> |
| `void SolveVelocityConstraints(float deltaTime)` | 233 | summary> |
| `void SolvePositionConstraints()` | 254 | summary> |
| `void ApplyRollingFriction(float deltaTime)` | 269 | summary> |
| `void StorePersistentContacts()` | 288 | summary> |
| `void ClearContacts()` | 303 | summary> |
| `SolverStats GetStats()` | 705 | summary> |

#### `YamaEngine.Physics.Real.SolverStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/Real/EnhancedContactSolver.cs:724`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 求解器统计信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ContactCount` | 726 |  |
| `int PersistentContactCount` | 727 |  |
| `int NewContactCount` | 728 |  |
| `float MaxImpactSpeed` | 729 |  |
| `float TotalImpactEnergy` | 730 |  |
| `float AveragePenetration` | 731 |  |
| `override string ToString()` | 733 |  |

### 源文件 `YamaEngine/Physics/Real/PhysicsComponent.cs`

该文件 275 行；下列 2 个类型声明。
文件级 using（1）：`YamaEngine.Assets`

#### `YamaEngine.Physics.Real.PhysicsComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/PhysicsComponent.cs:8`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 物理组件 - 连接 SceneObject 和物理引擎 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 10 |  |
| `float Mass` | 22 |  |
| `RigidbodyType Type` | 23 |  |
| `bool EnableGravity` | 24 |  |
| `PhysicsMaterial? Material` | 25 |  |
| `int CollisionLayer` | 26 |  |
| `int CollisionMask` | 27 |  |
| `ColliderType MainColliderType` | 30 |  |
| `Vector3 ColliderSize` | 31 |  |
| `float ColliderRadius` | 32 |  |
| `float ColliderHeight` | 33 |  |
| `bool IsTrigger` | 34 |  |
| `bool IsInitialized` | 37 |  |
| `Rigidbody? Rigidbody` | 40 |  |
| `IReadOnlyList<Collider> Colliders` | 41 |  |
| `Vector3 Velocity` | 42 |  |
| `Vector3 AngularVelocity` | 43 |  |
| `bool IsSleeping` | 44 |  |
| `void Initialize(RealPhysicsEngine engine)` | 49 | summary> |
| `void SyncToSceneObject(SceneObject obj)` | 98 | summary> |
| `void SyncFromSceneObject(SceneObject obj)` | 110 | summary> |
| `void ApplyForce(Vector3 force)` | 127 | summary> |
| `void ApplyForceAtPoint(Vector3 force, Vector3 worldPoint)` | 135 | summary> |
| `void ApplyImpulse(Vector3 impulse)` | 143 | summary> |
| `void ApplyImpulseAtPoint(Vector3 impulse, Vector3 worldPoint)` | 151 | summary> |
| `void SetVelocity(Vector3 velocity)` | 159 | summary> |
| `void SetAngularVelocity(Vector3 angularVelocity)` | 171 | summary> |
| `void WakeUp()` | 183 | summary> |
| `void SetStatic()` | 191 | summary> |
| `Collider AddCollider(ColliderType type, Vector3 center, Vector3 size, float radius = 0.5f, float height = 1.0f)` | 200 | summary> |
| `void RemoveCollider(Collider collider)` | 225 | summary> |
| `void Dispose()` | 237 | summary> |
| `void Update(float deltaTime, SceneObject owner)` | 258 | summary> |

#### `YamaEngine.Physics.Real.RealPhysicsEngineExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Real/PhysicsComponent.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / RealPhysicsEngine 扩展方法 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float GetDefaultDensity(this RealPhysicsEngine engine)` | 270 |  |

### 源文件 `YamaEngine/Physics/Real/RealPhysicsEngine.cs`

该文件 478 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.Real.RealPhysicsEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/RealPhysicsEngine.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 真实物理引擎 - 基于牛顿力学，追求真实物理效果而非花哨特性 / 设计原则：可预测、稳定、高性能、真实物理行为

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 28 |  |
| `int BodyCount` | 29 |  |
| `int ColliderCount` | 30 |  |
| `int ConstraintCount` | 31 |  |
| `System.Collections.Generic.IReadOnlyList<Rigidbody> Bodies` | 34 | summary>所有刚体（只读访问，供跨域系统遍历，如爆炸冲击联动）。</summary> |
| `int ApplyExplosion(Vector3 center, float radius, float force)` | 42 | summary> |
| `int LastSubsteps` | 63 | summary>上一步实际使用的子步数（诊断用）。</summary> |
| `bool EnableAdaptiveSubsteps` | 69 | summary> |
| `int MaxSubsteps` | 71 | summary>最大子步数（防极端情况炸性能）。</summary> |
| `float MinBodyExtent` | 73 | summary>最小体半径估计（米）。用于估算穿透风险；可按体精确注册覆盖。</summary> |
| `float SubstepSafetyFactor` | 75 | summary>速度安全系数（>1 更保守，多算子步）。</summary> |
| `int SubstepHysteresisBand` | 77 | summary>滞后窗口：新算子步数与上步差 ≤ 此值且未达上限则保持上步值（防帧间震荡）。</summary> |
| `System.Collections.Generic.IReadOnlyList<Contact> Contacts` | 80 |  |
| `RealPhysicsEngine(PhysicsSettings settings)` | 82 |  |
| `Rigidbody CreateRigidbody(RigidbodyDescription desc)` | 99 | summary> |
| `Collider CreateCollider(ColliderDescription desc, Rigidbody? body = null)` | 112 | summary> |
| `HingeConstraint CreateHingeConstraint(Rigidbody bodyA, Rigidbody bodyB, Vector3 anchorA, Vector3 anchorB, Vector3 axis)` | 143 | summary> |
| `SpringConstraint CreateSpringConstraint(Rigidbody bodyA, Rigidbody bodyB, Vector3 anchorA, Vector3 anchorB, float stiffness, float damping)` | 153 | summary> |
| `void RegisterBodyExtent(Rigidbody body, float minExtent)` | 161 | summary>按体精确注册最小半径（创建体/碰撞体时调用，提高 rMin 估算精度）。</summary> |
| `void Step(float deltaTime)` | 200 | summary> |
| `RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance = float.MaxValue)` | 385 | summary> |
| `void Dispose()` | 406 | summary> |

#### `YamaEngine.Physics.Real.PhysicsSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/RealPhysicsEngine.cs:418`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 物理设置 - 控制物理模拟行为 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 420 |  |
| `int SolverIterations` | 421 |  |
| `float ContactErp` | 422 |  |
| `float ContactSlop` | 423 |  |
| `bool EnableSleep` | 424 |  |
| `float SleepThreshold` | 425 |  |
| `float DefaultDensity` | 426 |  |
| `float DefaultFriction` | 427 |  |
| `float DefaultRestitution` | 428 |  |

#### `YamaEngine.Physics.Real.PhysicsMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/RealPhysicsEngine.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 物理材质 - 定义真实的材质属性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 436 |  |
| `float StaticFriction` | 437 |  |
| `float DynamicFriction` | 438 |  |
| `float Restitution` | 439 |  |
| `float FrictionCombine` | 440 |  |
| `float RestitutionCombine` | 441 |  |
| `static (float friction, float restitution) Combine(PhysicsMaterial materialA, PhysicsMaterial materialB)` | 446 | summary> |
| `static PhysicsMaterial Ice` | 458 |  |
| `static PhysicsMaterial Wood` | 462 |  |
| `static PhysicsMaterial Metal` | 466 |  |
| `static PhysicsMaterial Rubber` | 470 |  |
| `static PhysicsMaterial Concrete` | 474 |  |

### 源文件 `YamaEngine/Physics/Real/Rigidbody.cs`

该文件 372 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.Real.Rigidbody`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Rigidbody.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 刚体 - 遵循牛顿力学的刚体动力学实现 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 13 |  |
| `RigidbodyType Type` | 14 |  |
| `Vector3 Position` | 17 |  |
| `Quaternion Orientation` | 18 |  |
| `Vector3 Velocity` | 19 |  |
| `Vector3 AngularVelocity` | 20 |  |
| `Vector3 Scale` | 23 |  |
| `Vector3 PredictedPosition` | 26 |  |
| `Quaternion PredictedRotation` | 27 |  |
| `float Mass` | 31 |  |
| `float InverseMass` | 41 |  |
| `Matrix4x4 InverseInertiaTensor` | 45 |  |
| `Vector3 Force` | 48 |  |
| `Vector3 Torque` | 49 |  |
| `Vector3 ExternalForce` | 50 |  |
| `Vector3 ExternalTorque` | 51 |  |
| `PhysicsMaterial? Material` | 54 |  |
| `float LinearDamping` | 55 |  |
| `float AngularDamping` | 56 |  |
| `bool IsSleeping` | 59 |  |
| `float SleepTime` | 60 |  |
| `bool EnableCollision` | 63 |  |
| `int CollisionLayer` | 64 |  |
| `int CollisionMask` | 65 |  |
| `List<Collider> Colliders` | 68 |  |
| `Matrix4x4 WorldTransform` | 71 |  |
| `bool IsStatic` | 80 |  |
| `bool IsKinematic` | 81 |  |
| `Rigidbody(RigidbodyDescription desc)` | 83 |  |
| `void ApplyForce(Vector3 force)` | 111 | summary> |
| `void ApplyForceAtPoint(Vector3 force, Vector3 worldPoint)` | 128 | summary> |
| `void ApplyImpulse(Vector3 impulse)` | 141 | summary> |
| `void ApplyImpulseAtPoint(Vector3 impulse, Vector3 worldPoint)` | 157 | summary> |
| `void ApplyTorque(Vector3 torque)` | 172 | summary> |
| `void WakeUp()` | 183 | summary> |
| `void SetStatic()` | 192 | summary> |
| `Vector3 GetVelocityAtPoint(Vector3 worldPoint)` | 204 | summary> |
| `void AddCollider(Collider collider)` | 216 | summary> |
| `void RemoveCollider(Collider collider)` | 228 | summary> |

#### `YamaEngine.Physics.Real.RigidbodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Real/Rigidbody.cs:271`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 刚体类型 / /summary>

#### `YamaEngine.Physics.Real.RigidbodyDescription`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Real/Rigidbody.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 刚体描述 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 286 |  |
| `RigidbodyType Type` | 287 |  |
| `Vector3 Position` | 288 |  |
| `Quaternion Orientation` | 289 |  |
| `Vector3 Velocity` | 290 |  |
| `float Mass` | 291 |  |
| `Matrix4x4? InertiaTensor` | 292 |  |
| `float LinearDamping` | 293 |  |
| `float AngularDamping` | 294 |  |
| `PhysicsMaterial? Material` | 295 |  |
| `bool EnableCollision` | 296 |  |
| `int CollisionLayer` | 297 |  |
| `int CollisionMask` | 298 |  |

#### `YamaEngine.Physics.Real.QuaternionHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Real/Rigidbody.cs:304`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics.Real`
- 源码注释摘要：summary> / 四元数辅助函数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Quaternion Integrate(Quaternion q, Vector3 angularVelocity, float deltaTime)` | 309 | summary> |
| `static Quaternion Normalize(Quaternion q)` | 331 |  |
| `static Matrix4x4 ToMatrix(Quaternion q)` | 350 | summary> |

### 源文件 `YamaEngine/Physics/Real/Tests.cs`

该文件 642 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.IO`, `System.Numerics`, `YamaEngine.Physics.Real`

#### `YamaEngine.Physics.Real.Tests.RealPhysicsTests`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Real/Tests.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Real.Tests`
- 源码注释摘要：summary> / 真实物理引擎测试 - 验证物理行为的正确性和真实性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestFreeFall(string tempRoot)` | 18 | summary> |
| `static void TestSphereCollision(string tempRoot)` | 81 | summary> |
| `static void TestStackingStability(string tempRoot)` | 170 | summary> |
| `static void TestSpringConstraint(string tempRoot)` | 274 | summary> |
| `static void TestFriction(string tempRoot)` | 366 | summary> |
| `static void TestRestitution(string tempRoot)` | 499 | summary> |
| `static void RunAllTests(string tempRoot)` | 613 | summary> |

### 源文件 `YamaEngine/Physics/Reality/RealityActiveSet.cs`

该文件 152 行；下列 3 个类型声明。
文件级 using（1）：`System.Globalization`

#### `YamaEngine.Physics.Reality.ThermalExpansion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityActiveSet.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>完全约束下的热膨胀应力 σ = E·α·ΔT（MPa）。纯函数，可单元测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double ElasticModulusMPa = 200000.0;   // 钢量级` | 13 |  |
| `double LinearExpansionPerK = 12e-6` | 14 |  |
| `double MaxStressMPa = 1e6` | 15 |  |
| `double StressMPa(double deltaK, ChemSubstance? substance = null)` | 17 |  |
| `double ApplyTo(MaterialDegradation degradation, ThermalGrid grid, int cell)` | 25 | summary>把热应力叠加到既有结构单元上（温度高于环境才产生压应力）。</summary> |

#### `YamaEngine.Physics.Reality.ActiveCellSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityActiveSet.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>活跃格集合：温度/燃料/事件变化超过阈值的格子才需要重算。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TemperatureEpsilonK` | 58 |  |
| `double FuelEpsilonKg` | 59 |  |
| `long TotalActivations` | 60 |  |
| `int Count` | 61 |  |
| `IReadOnlyCollection<int> Active` | 62 |  |
| `bool Enabled` | 63 |  |
| `void Initialize(ThermalGrid grid)` | 65 |  |
| `int Refresh(ThermalGrid grid, IReadOnlyList<RealityEvent> recentEvents)` | 74 | summary>比对上一帧状态，刷新活跃集；返回活跃格数。</summary> |
| `bool ShouldCompute(int cell)` | 93 |  |
| `void Capture(IDictionary<string, string> d, string p)` | 95 |  |
| `void Restore(IReadOnlyDictionary<string, string> d, string p)` | 110 |  |

#### `YamaEngine.Physics.Reality.RealitySchema`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityActiveSet.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>快照 schema 版本：Restore 时拒绝未来版本，避免静默错误解码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Current = 2` | 143 |  |
| `const int LegacyUnversioned = 1` | 144 |  |
| `static bool IsSupported(int version)` | 145 |  |
| `static void Validate(int version)` | 146 |  |

### 源文件 `YamaEngine/Physics/Reality/RealityChemistry.cs`

该文件 224 行；下列 5 个类型声明。
文件级 using（1）：`System.Globalization`

#### `YamaEngine.Physics.Reality.ChemFormula`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityChemistry.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Dictionary<string, int> CountAtoms(string formula)` | 12 | summary>解析无括号化学式，如 C6H10O5 / Fe / O2 / C2H6O。</summary> |
| `static Dictionary<string, double> Multiply(Dictionary<string, int> atoms, double coefficient)` | 29 |  |
| `static bool SameBalance(IReadOnlyDictionary<string, double> a,` | 32 |  |

#### `YamaEngine.Physics.Reality.ChemTerm`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/Reality/RealityChemistry.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly double Coefficient` | 48 |  |
| `readonly string Formula` | 49 |  |
| `ChemTerm(double coefficient, string formula)` | 50 |  |

#### `YamaEngine.Physics.Reality.ChemEquation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityChemistry.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text = ""` | 55 |  |
| `IReadOnlyList<ChemTerm> Reactants = Array.Empty<ChemTerm>()` | 56 |  |
| `IReadOnlyList<ChemTerm> Products = Array.Empty<ChemTerm>()` | 57 |  |
| `bool IsBalanced` | 58 |  |
| `string BalanceReport = ""` | 59 |  |
| `static ChemEquation Parse(string text)` | 61 |  |
| `static bool CheckBalance(IReadOnlyList<ChemTerm> reactants,` | 90 |  |
| `static double LimitingExtent(IReadOnlyList<ChemTerm> reactants,` | 114 |  |

#### `YamaEngine.Physics.Reality.ChemReaction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityChemistry.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChemEquation Equation = ChemEquation.Parse("H2 -> H2")` | 130 |  |
| `double ActivationEnergyJPerMol = 50000.0` | 131 |  |
| `double PreExponential = 1.0` | 132 |  |
| `double EnthalpyKJPerMol = 0.0;      // 负 = 放热` | 133 |  |
| `string Catalyst = ""` | 134 |  |
| `double CatalystMultiplier = 1.0` | 135 |  |
| `bool Enabled = true` | 136 |  |
| `double Rate(double kelvin, IReadOnlyDictionary<string, double> moles,` | 139 | summary>Arrhenius 速率 × 反应物浓度驱动，催化剂只改指前因子。</summary> |

#### `YamaEngine.Physics.Reality.ChemReactor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityChemistry.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ChemReaction> Reactions` | 159 |  |
| `readonly ChemSubstanceTable Table` | 160 |  |
| `long TotalReactionSteps` | 161 |  |
| `long RejectedUnbalanced` | 162 |  |
| `ChemReactor(ChemSubstanceTable table)` | 164 |  |
| `bool Register(ChemReaction r)` | 166 |  |
| `double Step(double kelvin, double dt, Dictionary<string, double> moles,` | 173 | summary>推进反应；返回本步释放/吸收的热量（焦耳，正=放热）。</summary> |
| `static double ElementBalanceError(IReadOnlyDictionary<string, double> before,` | 201 | summary>元素守恒核算：反应前后各元素原子摩尔数逐一比对，返回最大相对偏差。</summary> |

### 源文件 `YamaEngine/Physics/Reality/RealityCore.cs`

该文件 163 行；下列 8 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Physics.Reality.ChemPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Reality`

#### `YamaEngine.Physics.Reality.ChemSubstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 14 |  |
| `string Formula = ""` | 15 |  |
| `double MolarMassGPerMol = 18.0;      // g/mol` | 16 |  |
| `double DensityKgM3 = 1000.0` | 17 |  |
| `double SpecificHeatJKgK = 4186.0` | 18 |  |
| `double ConductivityWMK = 0.6` | 19 |  |
| `double MeltingK = 273.15` | 20 |  |
| `double BoilingK = 373.15` | 21 |  |
| `double LatentFusionKJKg = 334.0` | 22 |  |
| `double LatentVaporKJKg = 2260.0` | 23 |  |
| `double AutoignitionK = 0.0;          // 0 = 不可燃` | 24 |  |
| `double HeatOfCombustionMJKg = 0.0` | 25 |  |
| `double DiffusivityM2S = 1e-5` | 26 |  |
| `double YieldStrengthMPa = 0.0` | 27 |  |
| `double CorrosionRatePerMol = 0.0` | 28 |  |
| `bool IsFuel` | 29 |  |
| `ChemPhase PhaseAt(double kelvin)` | 31 |  |

#### `YamaEngine.Physics.Reality.ChemSubstanceTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>内置物质库：数值为工程近似量级，用于守恒与耦合验证，可整体替换。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, ChemSubstance> Items` | 40 |  |
| `ChemSubstanceTable(bool withDefaults = true)` | 42 |  |
| `void Register(ChemSubstance s)` | 46 |  |
| `ChemSubstance Get(string name)` | 47 |  |
| `bool TryGet(string name, out ChemSubstance s)` | 48 |  |

#### `YamaEngine.Physics.Reality.ChemUnits`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const double GasConstant = 8.314462618;       // J/(mol·K)` | 110 |  |
| `const double StefanBoltzmann = 5.670374419e-8; // W/(m²·K⁴)` | 111 |  |
| `const double KelvinZeroC = 273.15` | 112 |  |
| `const double AmbientK = 293.15` | 113 |  |
| `const double AtmospherePa = 101325.0` | 114 |  |
| `const double StandardMolarVolumeM3 = 0.024465; // m³/mol @ 25°C 1atm` | 115 |  |

#### `YamaEngine.Physics.Reality.RealityAssert`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool Near(double a, double b, double relTol = 1e-6, double absTol = 1e-9)` | 120 |  |
| `static double RelativeError(double expected, double actual)` | 126 |  |

#### `YamaEngine.Physics.Reality.RealityEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly double Time` | 132 |  |
| `readonly string Kind;     // ignition / extinction / phase_change / fracture / reaction` | 133 |  |
| `readonly int Cell` | 134 |  |
| `readonly string Detail` | 135 |  |
| `readonly double Value` | 136 |  |
| `RealityEvent(double time, string kind, int cell, string detail, double value)` | 137 |  |
| `override string ToString()` | 139 |  |

#### `YamaEngine.Physics.Reality.RealityRng`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>确定性随机源：同种子同输入必得同结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RealityRng(ulong seed)` | 146 |  |
| `ulong State` | 147 |  |
| `void SetState(ulong s)` | 148 |  |
| `double Next()` | 149 |  |
| `double Range(double a, double b)` | 154 |  |

#### `YamaEngine.Physics.Reality.IRealityBodySink`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/Reality/RealityCore.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>与既有刚体/破坏系统的唯一接缝；明天由你那边实现，核心不依赖具体类。</summary>

### 源文件 `YamaEngine/Physics/Reality/RealityGas.cs`

该文件 176 行；下列 4 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Physics.Reality.IdealGas`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityGas.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>理想气体 PV=nRT 与派生量，全部为纯函数、显式单位。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static double PressurePa(double moles, double kelvin, double volumeM3)` | 17 | param name="moles">总摩尔 mol</param> |
| `static double Moles(double pressurePa, double kelvin, double volumeM3)` | 20 |  |
| `static double VolumeM3(double moles, double kelvin, double pressurePa)` | 23 |  |
| `static double PressureRatio(double t0K, double t1K)` | 27 | summary>定容升温后的压力比（盖-吕萨克定律），用于快速判定。</summary> |
| `static double StandardAirMolesPerM3` | 31 | summary>标准状态下 1 m³ 空气摩尔数（ sanity check 用）。</summary> |

#### `YamaEngine.Physics.Reality.PressureVessel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityGas.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Reality`

#### `YamaEngine.Physics.Reality.Cell`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityGas.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Sealed` | 39 |  |
| `double BurstPressurePa = 5.0 * ChemUnits.AtmospherePa` | 40 |  |
| `bool Burst` | 41 |  |
| `IReadOnlyList<Cell> Cells` | 45 |  |
| `long BurstCount` | 46 |  |
| `double MaxObservedPressurePa` | 47 |  |
| `double ImpulseScale` | 48 |  |
| `PressureVessel(int cellCount)` | 50 |  |
| `void SetSealed(int cell, bool sealedCell = true, double burstPa = 5.0 * ChemUnits.AtmospherePa)` | 53 |  |
| `double PressureAt(int cell, SpeciesField species, double kelvin, double cellVolumeM3)` | 60 |  |
| `int Step(ThermalGrid grid, SpeciesField species,` | 67 | summary> |

#### `YamaEngine.Physics.Reality.ReversibleReaction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityGas.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>可逆反应：van 't Hoff 平衡常数 + 正逆净速率，反应进度双向限位。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChemEquation Equation = ChemEquation.Parse("H2 -> H2")` | 114 |  |
| `double ForwardPreExponential = 1.0` | 115 |  |
| `double ActivationEnergyJPerMol = 50000.0` | 116 |  |
| `double StandardEnthalpyKJPerMol = -50.0;   // van 't Hoff d(lnK)/dT` | 117 |  |
| `double ReferenceK = 1.0;                    // T0 下的平衡常数` | 118 |  |
| `double ReferenceTemperatureK = 298.15` | 119 |  |
| `double EnthalpyKJPerMol = 0.0` | 120 |  |
| `long ForwardSteps` | 121 |  |
| `long ReverseSteps` | 122 |  |
| `double EquilibriumK(double kelvin)` | 124 |  |
| `double Step(double kelvin, double dt, Dictionary<string, double> moles,` | 143 | summary>推进一步；正向 extent>0、逆向 extent&lt;0，返回释放热量（J，正=放热）。</summary> |

### 源文件 `YamaEngine/Physics/Reality/RealityScenarios.cs`

该文件 152 行；下列 5 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Physics.Reality.RealityMassLedger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityScenarios.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>燃烧是开放系统：固体燃料转成气态产物，单独记账，不混进封闭输运守恒。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double FuelConsumedKg` | 12 |  |
| `double O2ConsumedMol` | 13 |  |
| `double CO2ProducedMol` | 14 |  |
| `double H2OProducedMol` | 15 |  |
| `double SmokeProducedMol` | 16 |  |
| `double ReactionExtentMol` | 17 |  |
| `double NetGasMoles` | 18 |  |
| `void RecordCombustion(double dm, double o2Used, double co2, double h2o, double smoke)` | 21 |  |
| `override string ToString()` | 26 |  |

#### `YamaEngine.Physics.Reality.RealityScenarioResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityScenarios.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 34 |  |
| `ConservationReport Conservation` | 35 |  |
| `double MaxTemperatureK` | 36 |  |
| `double FuelRemainingKg` | 37 |  |
| `double WaterProducedMol` | 38 |  |
| `int EventCount` | 39 |  |
| `int Ignitions` | 40 |  |
| `int Fractures` | 41 |  |
| `string Notes = ""` | 42 |  |
| `override string ToString()` | 43 |  |

#### `YamaEngine.Physics.Reality.RealityScenarioLibrary`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityScenarios.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RealityScenarioResult WoodFireSpread()` | 50 |  |
| `static RealityScenarioResult HydrogenCatalyticSynthesis()` | 64 |  |
| `static RealityScenarioResult SteelThermalFracture()` | 81 |  |
| `static IReadOnlyList<RealityScenarioResult> RunAll()` | 93 |  |

#### `YamaEngine.Physics.Reality.RealityStressWalk`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/Reality/RealityScenarios.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>随机 dt / 随机风 / 随机热源的长跑压力：全程有限、守恒、可重放。</summary>

#### `YamaEngine.Physics.Reality.WalkReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityScenarios.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Steps` | 117 |  |
| `double WorstError` | 118 |  |
| `bool AllFinite = true` | 119 |  |
| `bool Deterministic` | 120 |  |
| `override string ToString()` | 121 |  |
| `static WalkReport Run(ulong seed, int steps)` | 125 |  |

### 源文件 `YamaEngine/Physics/Reality/RealityThermodynamics.cs`

该文件 243 行；下列 2 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Physics.Reality.ThermalGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityThermodynamics.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Nx, Ny, Nz` | 12 |  |
| `readonly double CellSize` | 13 |  |
| `readonly double[] T;               // K` | 14 |  |
| `readonly double[] MassKg` | 15 |  |
| `readonly double[] Cp` | 16 |  |
| `readonly double[] Conductivity` | 17 |  |
| `readonly double[] FuelKg` | 18 |  |
| `readonly double[] LatentEnergy;   // 已吸收的潜热（J），计入总能量` | 19 |  |
| `readonly double[] LatentCapacity; // 该格相变总需求（J）` | 20 |  |
| `readonly string[] Substance` | 21 |  |
| `readonly ChemSubstanceTable Table` | 22 |  |
| `double EnergyIn` | 24 |  |
| `double EnergyOut` | 25 |  |
| `double AmbientK = ChemUnits.AmbientK` | 26 |  |
| `double Emissivity = 0.85` | 27 |  |
| `double MaxCflFraction = 0.20` | 28 |  |
| `int LastSubsteps` | 29 |  |
| `ThermalGrid(int nx, int ny, int nz, double cellSize, ChemSubstanceTable table,` | 31 |  |
| `int Count` | 43 |  |
| `int Index(int x, int y, int z)` | 44 |  |
| `(int x, int y, int z) Coords(int i)` | 45 |  |
| `void SetCell(int i, string substanceName, double kelvin)` | 48 |  |
| `void RefreshMaterial(int i)` | 62 | summary>恢复快照后按材料名重算物性，不改动温度/燃料/潜热状态。</summary> |
| `double SensibleEnergy(int i)` | 71 |  |
| `double TotalEnergy()` | 72 |  |
| `void AddHeat(int i, double joules)` | 78 |  |
| `void Step(double dt, List<RealityEvent> events, double time)` | 106 | summary>按 CFL 自动拆子步的显式传导；边界按辐射/对流对外记账。</summary> |
| `double EnergyBalanceError(double initialEnergy)` | 161 | summary>能量账本：\|(E0 + 输入 - 输出) - E1\| / 尺度。</summary> |

#### `YamaEngine.Physics.Reality.CombustionModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityThermodynamics.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Reality`
- 源码注释摘要：summary>燃烧三要素：燃料 + 氧气 + 温度；放热、产物、熄灭与邻格蔓延。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double MinO2Fraction = 0.10` | 171 |  |
| `double BurnRateKgPerS = 0.02` | 172 |  |
| `double OxygenPerKgFuel = 3.0;       // kg O2 / kg fuel（工程近似）` | 173 |  |
| `double SpreadBoostK = 60.0` | 174 |  |
| `long IgnitionCount` | 175 |  |
| `long ExtinctionCount` | 176 |  |
| `double Step(ThermalGrid grid, Func<int, Dictionary<string, double>> molesAt,` | 179 | param name="molesAt">返回该格组分摩尔字典的回调（由 SpeciesField 提供）。</param> |

### 源文件 `YamaEngine/Physics/Reality/RealityTransport.cs`

该文件 172 行；下列 3 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Physics.Reality.SpeciesField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityTransport.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Count` | 13 |  |
| `bool ClampFlux = true` | 14 |  |
| `double LastExchange;   // 本步面通量绝对值之和（监控用，非质量损失）` | 15 |  |
| `SpeciesField(int cellCount, IEnumerable<string> speciesNames,` | 17 |  |
| `Dictionary<string, double> At(int i)` | 30 |  |
| `double Total(string species)` | 31 |  |
| `double TotalAll()` | 37 |  |
| `Dictionary<string, double> SnapshotTotals()` | 43 |  |
| `void Add(int cell, string species, double moles)` | 46 |  |
| `double Step(double dt, double cellSize, Vector3 wind,` | 53 | summary>封闭边界固定步长输运；返回本步面通量绝对值之和，摩尔数严格守恒。</summary> |
| `double BalanceError(IReadOnlyDictionary<string, double> before)` | 106 |  |

#### `YamaEngine.Physics.Reality.DegradationCell`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityTransport.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double StressMPa` | 117 |  |
| `double Damage` | 118 |  |
| `double Corrosion` | 119 |  |
| `double Integrity = 1.0` | 120 |  |
| `bool Broken` | 121 |  |

#### `YamaEngine.Physics.Reality.MaterialDegradation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityTransport.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double MinerExponent = 2.0` | 126 |  |
| `double FatigueRatePerS = 0.01` | 127 |  |
| `double ThermalSofteningK = 2000.0` | 128 |  |
| `double CorrosionScale = 1.0` | 129 |  |
| `long FractureCount` | 130 |  |
| `IReadOnlyList<DegradationCell> Cells` | 133 |  |
| `MaterialDegradation(int cellCount)` | 135 |  |
| `void SetStress(int cell, double mpa)` | 138 |  |
| `void Step(ThermalGrid grid, SpeciesField species, double dt,` | 140 |  |

### 源文件 `YamaEngine/Physics/Reality/RealityWorld.cs`

该文件 328 行；下列 3 个类型声明。
文件级 using（2）：`System.Numerics`, `System.Text.Json`

#### `YamaEngine.Physics.Reality.ConservationReport`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/Reality/RealityWorld.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly double EnergyError` | 12 |  |
| `readonly double MassError` | 13 |  |
| `readonly double ElementError` | 14 |  |
| `readonly double MaxFluxRatio` | 15 |  |
| `ConservationReport(double e, double m, double el, double f)` | 16 |  |
| `bool Within(double tol)` | 18 |  |
| `override string ToString()` | 19 |  |

#### `YamaEngine.Physics.Reality.RealitySnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityWorld.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Schema` | 25 |  |
| `bool[] VesselSealed` | 26 |  |
| `bool[] VesselBurst` | 27 |  |
| `double[] VesselBurstPa` | 28 |  |
| `Dictionary<string, string> ActiveState` | 29 |  |
| `int Nx` | 30 |  |
| `int Ny` | 31 |  |
| `int Nz` | 32 |  |
| `double CellSize` | 33 |  |
| `double Time` | 34 |  |
| `long Step` | 35 |  |
| `ulong Rng` | 36 |  |
| `double EnergyIn` | 37 |  |
| `double EnergyOut` | 38 |  |
| `double WindX` | 39 |  |
| `double WindY` | 40 |  |
| `double WindZ` | 41 |  |
| `double Emissivity` | 42 |  |
| `double AmbientK` | 43 |  |
| `double MaxCflFraction` | 44 |  |
| `double CombustionMinO2` | 45 |  |
| `double CombustionBurnRate` | 46 |  |
| `double CombustionSpreadBoost` | 47 |  |
| `double MinerExponent` | 48 |  |
| `double FatigueRate` | 49 |  |
| `double ThermalSofteningK` | 50 |  |
| `double CorrosionScale` | 51 |  |
| `double[] T` | 52 |  |
| `double[] Fuel` | 53 |  |
| `double[] Latent` | 54 |  |
| `double[] Damage` | 55 |  |
| `double[] Corrosion` | 56 |  |
| `double[] Integrity` | 57 |  |
| `double[] Stress` | 58 |  |
| `string[] Substance` | 59 |  |
| `double[] EventTime` | 60 |  |
| `double[] EventValue` | 61 |  |
| `int[] EventCell` | 62 |  |
| `string[] EventKind` | 63 |  |
| `string[] EventDetail` | 64 |  |
| `Dictionary<string, double[]> Species` | 65 |  |

#### `YamaEngine.Physics.Reality.RealityWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/Reality/RealityWorld.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Physics.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ThermalGrid Grid` | 70 |  |
| `readonly SpeciesField Species` | 71 |  |
| `readonly ChemReactor Reactor` | 72 |  |
| `readonly CombustionModel Combustion` | 73 |  |
| `readonly MaterialDegradation Degradation` | 74 |  |
| `readonly RealityRng Rng` | 75 |  |
| `readonly PressureVessel Vessels` | 76 |  |
| `readonly ActiveCellSet Active = new()` | 77 |  |
| `readonly ThermalExpansion Expansion = new()` | 78 |  |
| `readonly List<ReversibleReaction> Equilibria = new()` | 79 |  |
| `readonly List<RealityEvent> Events = new()` | 80 |  |
| `readonly HashSet<string> Catalysts = new(StringComparer.OrdinalIgnoreCase)` | 81 |  |
| `IRealityBodySink? BodySink` | 83 |  |
| `Vector3 Wind` | 84 |  |
| `double TimeSeconds` | 85 |  |
| `long StepIndex` | 86 |  |
| `double FixedStep` | 87 |  |
| `double InitialEnergy` | 88 |  |
| `double LastEnergyError` | 90 |  |
| `double LastMassError` | 91 |  |
| `double LastElementError` | 92 |  |
| `double LastMaxFluxRatio` | 93 |  |
| `RealityWorld(int nx = 8, int ny = 4, int nz = 8, double cellSize = 0.25,` | 98 |  |
| `void Step(double dt)` | 142 | summary>推进 dt，内部拆成不超过 FixedStep 的确定性子步。</summary> |
| `void StepOnce(double dt)` | 149 |  |
| `ConservationReport Conservation()` | 202 |  |
| `void ResetEnergyBaseline()` | 206 | summary>修改材料/初始温度后重设能量基线，保持账本连续。</summary> |
| `string Snapshot()` | 209 |  |
| `void Restore(string json)` | 249 |  |
| `static bool VerifyDeterminism(string snapshot, double dt, int steps)` | 308 |  |
| `static bool VerifyDeterminism(string snapshot, double dt, int steps,` | 312 | summary>带配置回调的重放：启用可逆反应 / 密闭容器等可选子系统时用这个重载。</summary> |

### 源文件 `YamaEngine/Physics/RigidBodyDynamics.cs`

该文件 696 行；下列 9 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.RigidBodyDynamics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 刚体动力学的纯数学计算工具。无状态，全静态方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4 SphereInertia(float mass, float radius)` | 35 | summary>实心球的惯性张量。I = (2/5) * m * r^2 * 单位阵。</summary> |
| `static Matrix4x4 BoxInertia(float mass, Vector3 halfExtents)` | 47 | summary>实心长方体的惯性张量。假设长宽高分别是hx*2, hy*2, hz*2(半尺寸)。</summary> |
| `static Matrix4x4 CylinderInertia(float mass, float radius, float height)` | 61 | summary>实心圆柱(沿Y轴)的惯性张量。</summary> |
| `static Matrix4x4 CapsuleInertia(float mass, float radius, float height)` | 77 | summary>胶囊(沿Y轴)的惯性张量。近似为圆柱+两个半球。</summary> |
| `static Matrix4x4 ConvexHullInertia(float mass, ReadOnlySpan<Vector3> vertices)` | 116 | summary> |
| `static Matrix4x4 InvertOrIdentity(Matrix4x4 m)` | 135 | summary>求逆矩阵。如果不可逆返回单位阵。</summary> |
| `static Matrix4x4 TransformInertiaToWorld(Matrix4x4 localInertia, Quaternion orientation)` | 142 | summary>把局部系惯性张量转到世界系: Iw = R * Il * R^T</summary> |
| `static void IntegrateSemiImplicitEuler(ref Vector3 position, ref Quaternion orientation,` | 158 | summary> |
| `static void IntegrateExplicitEuler(ref Vector3 position, ref Quaternion orientation,` | 178 | summary> |
| `static void IntegrateVerlet(ref Vector3 position, ref Vector3 velocity,` | 196 | summary> |
| `static void IntegrateRK4(ref Vector3 position, ref Vector3 velocity,` | 211 | summary> |
| `static void IntegrateOrientation(ref Quaternion orientation, Vector3 angularVelocity, float dt)` | 235 | summary> |
| `static void ApplyDamping(ref Vector3 linearVel, ref Vector3 angularVel,` | 248 | summary>施加阻尼。用 MathF.Pow(1-d, dt) 而不是 d*dt，保证帧率无关。</summary> |
| `static void ApplyForceAtPoint(ref Vector3 forceAccum, ref Vector3 torqueAccum,` | 262 | summary>在指定世界点施加力。会同时产生扭矩。</summary> |
| `static void ApplyForceAtCenter(ref Vector3 forceAccum, Vector3 force)` | 271 | summary>在质心施加力(不产生扭矩)。</summary> |
| `static void ApplyTorque(ref Vector3 torqueAccum, Vector3 torque)` | 277 | summary>施加扭矩(不影响线速度)。</summary> |
| `static void ApplyLinearImpulse(ref Vector3 linearVel, Vector3 impulse, float invMass)` | 283 | summary>施加线性冲量(瞬时改变速度)。</summary> |
| `static void ApplyAngularImpulse(ref Vector3 angularVel, Vector3 angularImpulse,` | 289 | summary>施加角冲量。</summary> |
| `static void ApplyImpulseAtPoint(ref Vector3 linearVel, ref Vector3 angularVel,` | 296 | summary>在指定世界点施加冲量(同时改变线速度和角速度)。</summary> |
| `static Vector3 ComputeGravityForce(float mass, Vector3 gravity, float gravityScale = 1f)` | 311 | summary>重力。F = m * g。注意质量不能为0。</summary> |
| `static Vector3 ComputeSpringForce(Vector3 displacement, Vector3 relativeVelocity,` | 320 | summary> |
| `static Vector3 ComputeLinearDragForce(Vector3 velocity, float dragCoefficient)` | 330 | summary> |
| `static Vector3 ComputeQuadraticDragForce(Vector3 velocity, float dragCoefficient)` | 339 | summary> |
| `static Vector3 ComputeCentripetalForce(float mass, Vector3 velocity, Vector3 centerToBody)` | 347 | summary>向心力。F = m * v^2 / r * (-r_hat)。</summary> |
| `static Vector3 TransformByInertia(Vector3 v, Matrix4x4 m)` | 361 |  |
| `static Vector3 ComputeRelativeVelocityAtPoint(` | 370 | summary>算两体碰撞后的相对速度(沿接触点)。</summary> |
| `static Vector3 ComputeCenterOfMass(ReadOnlySpan<Vector3> positions, ReadOnlySpan<float> masses)` | 383 | summary>计算质心。给定一组带质量的点。</summary> |
| `static Matrix4x4 ParallelAxisTheorem(Matrix4x4 inertiaCM, float mass, Vector3 offset)` | 400 | summary>平行轴定理：把绕某轴的惯性张量转到另一个平行轴。</summary> |

#### `YamaEngine.Physics.MassProperties`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:427`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 刚体的质量属性：质量、质心、惯性张量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Mass` | 429 |  |
| `Vector3 CenterOfMass` | 430 |  |
| `Matrix4x4 InertiaTensor;   // 局部系(以质心为原点)` | 431 |  |
| `float InverseMass` | 433 |  |
| `Matrix4x4 InverseInertia` | 434 |  |
| `static MassProperties FromShape(Shape shape, float density)` | 437 | summary>用形状计算质量属性。</summary> |
| `static MassProperties Combine(ReadOnlySpan<MassProperties> parts, ReadOnlySpan<Vector3> positions)` | 447 | summary>组合多个质量属性(用于compound形状)。</summary> |

#### `YamaEngine.Physics.IForceGenerator`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:494`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>力生成器接口。</summary>

#### `YamaEngine.Physics.GravityForce`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:501`
- 继承/泛型尾缀：`: IForceGenerator`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>重力。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 503 |  |
| `GravityForce(Vector3 gravity)` | 504 |  |
| `void ApplyForce(ref BodySlot body, float dt)` | 505 |  |

#### `YamaEngine.Physics.SpringForce`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:513`
- 继承/泛型尾缀：`: IForceGenerator`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>弹簧力(连接两个body或者body和固定点)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Anchor;           // 固定点(世界系)` | 515 |  |
| `Vector3 LocalAttach;      // body局部系上的连接点` | 516 |  |
| `float RestLength` | 517 |  |
| `float Stiffness` | 518 |  |
| `float Damping` | 519 |  |
| `SpringForce(Vector3 anchor, Vector3 localAttach, float restLength,` | 521 |  |
| `void ApplyForce(ref BodySlot body, float dt)` | 531 |  |

#### `YamaEngine.Physics.BodySpringForce`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:559`
- 继承/泛型尾缀：`: IForceGenerator`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>两个body之间的弹簧。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int OtherBodyIndex` | 561 |  |
| `Vector3 LocalAttachA` | 562 |  |
| `Vector3 LocalAttachB` | 563 |  |
| `float RestLength` | 564 |  |
| `float Stiffness` | 565 |  |
| `float Damping` | 566 |  |
| `List<BodySlot> Bodies` | 567 |  |
| `BodySpringForce(List<BodySlot> bodies, int otherIdx,` | 569 |  |
| `void ApplyForce(ref BodySlot body, float dt)` | 582 |  |

#### `YamaEngine.Physics.ConstantForce`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:618`
- 继承/泛型尾缀：`: IForceGenerator`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>恒定力(比如推力)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Force` | 620 |  |
| `Vector3? LocalPoint;  // null表示作用在质心` | 621 |  |
| `ConstantForce(Vector3 force, Vector3? localPoint = null)` | 623 |  |
| `void ApplyForce(ref BodySlot body, float dt)` | 629 |  |

#### `YamaEngine.Physics.DragForce`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:642`
- 继承/泛型尾缀：`: IForceGenerator`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>阻力(线性+二次)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LinearDrag` | 644 |  |
| `float QuadraticDrag` | 645 |  |
| `DragForce(float linear, float quadratic)` | 647 |  |
| `void ApplyForce(ref BodySlot body, float dt)` | 653 |  |

#### `YamaEngine.Physics.ForceRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamics.cs:665`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>力注册表，管理所有力生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Add(BodyHandle body, IForceGenerator generator)` | 669 |  |
| `void Remove(BodyHandle body, IForceGenerator generator)` | 674 |  |
| `void Clear()` | 679 |  |
| `void ApplyForces(List<BodySlot> bodies, float dt)` | 682 | summary>每帧调用，把所有力施加到对应body上。</summary> |

### 源文件 `YamaEngine/Physics/RigidBodyDynamicsReal.cs`

该文件 789 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.BodyState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体状态。</summary>

#### `YamaEngine.Physics.RigidBody`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:35`
- 继承/泛型尾缀：`: IRigidBodyProxy`
- 公开/受保护成员：44
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体 —— 物理模拟的基本单位。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsVector3 Position` | 39 |  |
| `PhysicsQuaternion Rotation` | 40 |  |
| `PhysicsVector3 LinearVelocity` | 41 |  |
| `PhysicsVector3 AngularVelocity` | 42 |  |
| `PhysicsVector3 Force` | 43 |  |
| `PhysicsVector3 Torque` | 44 |  |
| `float Mass` | 55 |  |
| `float InvMass` | 65 |  |
| `PhysicsMatrix3x3 InverseInertiaTensorLocal` | 67 |  |
| `PhysicsMatrix3x3 InvInertiaWorld` | 73 |  |
| `BodyType BodyType` | 85 |  |
| `bool IsStatic` | 86 |  |
| `bool IsKinematic` | 87 |  |
| `BodyState State` | 89 |  |
| `bool IsSleeping` | 90 |  |
| `int IslandIndex` | 92 |  |
| `Shape CollisionShape` | 98 |  |
| `float Friction` | 100 |  |
| `float Restitution` | 101 |  |
| `float RollingFriction` | 102 |  |
| `float LinearDamping` | 103 |  |
| `float AngularDamping` | 104 |  |
| `int CollisionLayer` | 106 |  |
| `int CollisionMask` | 107 |  |
| `int CollisionGroup` | 108 |  |
| `object UserData` | 114 |  |
| `string Tag` | 115 |  |
| `int BodyIndex` | 122 | summary>刚体在物理世界中的索引。</summary> |
| `void ApplyTorqueImpulse(Vector3 impulse)` | 125 | summary>施加扭矩冲量（直接累加进扭矩）。</summary> |
| `RigidBody()` | 134 |  |
| `RigidBody(Shape shape, float mass)` | 148 |  |
| `void UpdateInertiaWorld()` | 167 | summary>更新世界惯性张量（每次旋转改变时调用）。</summary> |
| `PhysicsTransform GetTransform()` | 175 | summary>获取世界空间变换。</summary> |
| `void SetTransform(PhysicsTransform transform)` | 181 | summary>设置世界空间变换。</summary> |
| `AABBShape ComputeWorldAABB()` | 189 | summary>计算AABB。</summary> |
| `void ApplyForceAtPoint(PhysicsVector3 force, PhysicsVector3 worldPoint)` | 199 | summary>在世界坐标点施加力。</summary> |
| `void ApplyCentralForce(PhysicsVector3 force)` | 207 | summary>施加中心力。</summary> |
| `void ApplyImpulse(PhysicsVector3 impulse, PhysicsVector3 contactPoint)` | 213 | summary>在世界坐标点施加冲量。</summary> |
| `void ApplyAngularImpulse(PhysicsVector3 impulse)` | 223 | summary>施加角冲量。</summary> |
| `void ApplyCentralImpulse(PhysicsVector3 impulse)` | 231 | summary>施加中心冲量。</summary> |
| `void ApplyCollisionResponse(ContactManifold manifold)` | 242 | summary>应用碰撞响应（接触冲量 → 速度/角速度变化）。</summary> |
| `void ClearForces()` | 258 | summary>清除累积力和力矩。</summary> |
| `float ComputeKineticEnergy()` | 269 | summary>计算动能。</summary> |
| `float ComputeVelocityMagnitudeSq()` | 279 | summary>计算速度大小的平方。</summary> |

#### `YamaEngine.Physics.IIntegrator`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:306`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>积分器接口。</summary>

#### `YamaEngine.Physics.IForceField`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:312`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>力场接口。</summary>

#### `YamaEngine.Physics.ForceComputer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>广义力计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void ComputeForces(` | 321 | summary>计算所有力：重力 + 风力 + 弹簧力 + 阻尼力 + 自定义力场。</summary> |

#### `YamaEngine.Physics.SymplecticEulerIntegrator`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:379`
- 继承/泛型尾缀：`: IIntegrator`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>辛欧拉积分器（Symplectic Euler / Semi-implicit Euler）。</summary> / remarks> / 先更新速度，再用新速度更新位置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Integrate(RigidBody body, float dt)` | 381 |  |

#### `YamaEngine.Physics.VelocityVerletIntegrator`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:440`
- 继承/泛型尾缀：`: IIntegrator`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>速度Verlet积分器。</summary> / remarks> / x(t+dt) = x(t) + v(t)*dt + 0.5*a(t)*dt^2

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Integrate(RigidBody body, float dt)` | 445 |  |

#### `YamaEngine.Physics.RK4Integrator`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:500`
- 继承/泛型尾缀：`: IIntegrator`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>四阶龙格-库塔积分器（RK4）。</summary> / remarks> / 4次导数评估，加权平均。最高精度但计算量最大。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Integrate(RigidBody body, float dt)` | 502 |  |

#### `YamaEngine.Physics.InertiaTensorComputer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:572`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>惯性张量计算工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysicsMatrix3x3 ComputeSolidBox(PhysicsVector3 halfExtents, float mass)` | 578 | summary>实心长方体惯性张量（主对角线）。</summary> |
| `static PhysicsMatrix3x3 ComputeSolidSphere(float radius, float mass)` | 589 | summary>实心球惯性张量。</summary> |
| `static PhysicsMatrix3x3 ComputeSolidCylinder(float radius, float height, float mass)` | 602 | summary>实心圆柱惯性张量（Y轴对称）。</summary> |
| `static PhysicsMatrix3x3 ComputeSolidCapsule(float radius, float halfHeight, float mass)` | 616 | summary>实心胶囊惯性张量（近似，Y轴对称）。</summary> |
| `static PhysicsMatrix3x3 ComputeHollowSphere(float innerRadius, float outerRadius, float mass)` | 646 | summary>空心球惯性张量。</summary> |
| `static PhysicsMatrix3x3 ComputeConvexMesh(` | 662 | summary>凸多面体惯性张量（基于三角面片的体积积分近似）。</summary> |

#### `YamaEngine.Physics.InertiaTransform`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:724`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>惯性张量变换工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PhysicsMatrix3x3 TransformInertiaTensor(` | 728 | summary>将局部惯性张量变换到世界空间。</summary> |
| `static PhysicsMatrix3x3 ComputeInverseInertia(PhysicsMatrix3x3 inertia)` | 748 | summary>计算逆惯性张量。</summary> |

#### `YamaEngine.Physics.SleepSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RigidBodyDynamicsReal.cs:759`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>休眠配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LinearSleepThreshold` | 762 | summary>线性速度休眠阈值（默认0.1 m/s）。</summary> |
| `float AngularSleepThreshold` | 765 | summary>角速度休眠阈值（默认0.1 rad/s）。</summary> |
| `float EnergySleepThreshold` | 768 | summary>能量休眠阈值（默认0.005）。</summary> |
| `float SleepDelay` | 771 | summary>休眠延迟时间（物体必须在阈值以下保持这么久才休眠，默认0.5s）。</summary> |
| `bool SleepEnabled` | 774 | summary>是否启用休眠。</summary> |
| `static readonly SleepSettings Default = new SleepSettings` | 776 |  |

### 源文件 `YamaEngine/Physics/RopeSimulationSystem.cs`

该文件 623 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.RopeNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RopeSimulationSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>绳索节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 28 |  |
| `Vector3 PreviousPosition` | 29 |  |
| `float Mass` | 30 |  |
| `float InvMass` | 31 |  |
| `bool Pinned` | 32 |  |
| `Vector3 PinnedPosition` | 33 |  |
| `float Radius` | 34 |  |

#### `YamaEngine.Physics.RopeSegment`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/RopeSimulationSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>绳索段(相邻节点间的约束)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeA` | 40 |  |
| `int NodeB` | 41 |  |
| `float RestLength` | 42 |  |
| `float Stiffness;     // 0~1` | 43 |  |
| `float MaxLength;     // 最大允许长度(防过度拉伸)` | 44 |  |
| `bool Broken;         // 断裂标记` | 45 |  |

#### `YamaEngine.Physics.RopeSimulationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/RopeSimulationSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 绳索模拟系统主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeCount` | 69 |  |
| `int SegmentCount` | 70 |  |
| `void SetGravity(Vector3 g)` | 76 |  |
| `void SetDamping(float d)` | 77 |  |
| `void SetWind(float strength, Vector3 dir)` | 78 |  |
| `void SetSolverIterations(int n)` | 83 |  |
| `void SetSubSteps(int n)` | 84 |  |
| `void SetGround(float y)` | 85 |  |
| `void EnableBendConstraint(bool enable, float stiffness = 0.1f)` | 86 |  |
| `int AddNode(Vector3 position, float mass = 0.1f, float radius = 0.02f)` | 97 | summary>从头创建绳索，一节一节加。</summary> |
| `void AddSegment(int a, int b, float stiffness = 1f, float maxLengthFactor = 1.1f)` | 112 |  |
| `void CreateRope(Vector3 start, Vector3 end, int segments,` | 130 | summary> |
| `void CreateHangingRope(Vector3 anchorA, Vector3 anchorB, int segments,` | 153 | summary>创建一条悬垂的绳子(两端固定，中间下垂)。</summary> |
| `void CreateWhip(Vector3 handle, Vector3 tipDir, int segments,` | 175 | summary>创建一条鞭子(一头粗一头细)。</summary> |
| `void Step(float dt)` | 200 |  |
| `Vector3 GetNodePosition(int idx)` | 364 |  |
| `void SetNodePosition(int idx, Vector3 pos)` | 370 |  |
| `void PinNode(int idx)` | 379 |  |
| `void UnpinNode(int idx)` | 389 |  |
| `void ApplyImpulse(int idx, Vector3 impulse)` | 399 | summary>施加冲量(鞭打效果)。</summary> |
| `void ApplyForce(int idx, Vector3 force, float dt)` | 409 | summary>施加一个力到某个节点。</summary> |
| `IEnumerable<Vector3> GetPositions()` | 419 | summary>获取所有节点位置(渲染用)。</summary> |
| `IEnumerable<(Vector3 a, Vector3 b, bool broken)> GetSegments()` | 426 | summary>获取所有线段(渲染用)。</summary> |
| `float GetCurrentLength()` | 433 | summary>获取绳子的总长度(当前实际长度)。</summary> |
| `float GetRestLength()` | 445 | summary>获取绳子的静止长度。</summary> |
| `bool IsBroken()` | 454 | summary>判断绳子是否已断。</summary> |
| `void Cut(int segmentIdx)` | 462 | summary>切断绳子在某段。</summary> |
| `void CutAt(Vector3 worldPos, float threshold = 0.1f)` | 470 | summary>在某个位置切断绳子。</summary> |
| `void Clear()` | 486 |  |
| `void CollideWithSphere(Vector3 center, float radius, float friction = 0.2f)` | 497 | summary>绳子和球体碰撞。</summary> |
| `void CollideWithCapsule(Vector3 p0, Vector3 p1, float radius, float friction = 0.2f)` | 518 | summary>绳子和胶囊体(圆柱+两端球)碰撞。常用于绳子绕杆子缠绕。</summary> |
| `void CollideWithPlane(Vector3 point, Vector3 normal, float friction = 0.2f)` | 539 | summary>绳子和无限平面碰撞。</summary> |
| `Vector3 GetTangentAt(float t)` | 571 | summary>算绳子上某个参数位置的切线方向(渲染/挂东西用)。</summary> |
| `Vector3 GetPositionAt(float t)` | 597 | summary>算绳子上某个参数位置的世界坐标。</summary> |

### 源文件 `YamaEngine/Physics/ShapeDatabase.cs`

该文件 1029 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.ShapeId`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:24`
- 继承/泛型尾缀：`: IEquatable<ShapeId>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>形状标识符。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Value` | 26 |  |
| `bool IsValid` | 27 |  |
| `static ShapeId Invalid` | 28 |  |
| `ShapeId(int value)` | 30 |  |
| `bool Equals(ShapeId other)` | 32 |  |
| `override bool Equals(object? obj)` | 33 |  |
| `override int GetHashCode()` | 34 |  |
| `static bool operator ==(ShapeId a, ShapeId b)` | 35 |  |
| `static bool operator !=(ShapeId a, ShapeId b)` | 36 |  |
| `override string ToString()` | 37 |  |

#### `YamaEngine.Physics.ShapeDatabase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：53
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 形状数据库。管理所有碰撞形状。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 51 |  |
| `int NamedCount` | 52 |  |
| `int CacheCount` | 53 |  |
| `float TotalMemoryUsageMB` | 54 |  |
| `ShapeId Register(ICollisionShape shape, string? name = null)` | 61 | summary>注册一个形状。</summary> |
| `ShapeId GetByName(string name)` | 80 | summary>用名称获取形状。</summary> |
| `ICollisionShape? Get(ShapeId id)` | 86 | summary>用ID获取形状。</summary> |
| `T? Get<T>(ShapeId id) where T : class, ICollisionShape` | 92 | summary>用ID获取形状(强类型)。</summary> |
| `T? Get<T>(int id) where T : class, ICollisionShape` | 98 | summary>用ID获取形状(强类型，int版)。</summary> |
| `Shape? GetShape(int id)` | 104 | summary>用ID获取形状（窄相位用，返回Shape基类）。</summary> |
| `Shape? GetShape(ShapeId id)` | 110 | summary>用ID获取形状（窄相位用，返回Shape基类）。</summary> |
| `bool Unregister(ShapeId id)` | 116 | summary>移除形状。</summary> |
| `void Clear()` | 137 | summary>清空所有形状。</summary> |
| `ShapeId CreateSphere(float radius, string? name = null)` | 151 | summary>创建球。</summary> |
| `ShapeId CreateBox(Vector3 halfExtents, string? name = null)` | 157 | summary>创建盒子。</summary> |
| `ShapeId CreateBox(float halfX, float halfY, float halfZ, string? name = null)` | 163 | summary>创建盒子。</summary> |
| `ShapeId CreateCapsule(float radius, float height, string? name = null)` | 169 | summary>创建胶囊。</summary> |
| `ShapeId CreatePlane(Vector3 normal, string? name = null)` | 175 | summary>创建平面。</summary> |
| `ShapeId CreateConvexHull(Vector3[] vertices, string? name = null)` | 181 | summary>创建凸包。</summary> |
| `ShapeId CreateMesh(Vector3[] vertices, int[] indices, string? name = null)` | 187 | summary>创建网格。</summary> |
| `ShapeId CreateHeightfield(float[,] heights, float cellSize, Vector3 origin, string? name = null)` | 193 | summary>创建高度场。</summary> |
| `ShapeId CreateCompound(Action<CompoundBuilder> configure, string? name = null)` | 199 | summary>创建复合形状。</summary> |
| `ShapeId CreateHumanoidCapsule(float height = 1.8f, string? name = null)` | 211 | summary>预设: 人类角色胶囊。</summary> |
| `ShapeId CreateProjectile(float radius = 0.05f, string? name = null)` | 217 | summary>预设: 球形弹丸。</summary> |
| `ShapeId CreateVehicleChassis(float length = 4f, float width = 2f, float height = 1.5f,` | 223 | summary>预设: 车辆底盘。</summary> |
| `ShapeId CreateUnitCube(string? name = null)` | 230 | summary>预设: 标准立方体(边长1)。</summary> |
| `ShapeId CreateGroundPlane(string? name = null)` | 236 | summary>预设: 地面平面。</summary> |
| `ShapeId CreateStairs(int stepCount, float stepHeight, float stepWidth, float stepDepth,` | 242 | summary>预设: 楼梯形状(复合)。</summary> |
| `ShapeId CreateCylinder(float radius, float height, int segments = 16, string? name = null)` | 257 | summary>预设: 圆柱体(用多边形近似)。</summary> |
| `ShapeId CreateCone(float radius, float height, int segments = 16, string? name = null)` | 273 | summary>预设: 圆锥(用凸包近似)。</summary> |
| `bool GetAABB(ShapeId id, Vector3 position, Quaternion rotation,` | 292 | summary>获取形状的AABB。</summary> |
| `AABB GetLocalAABB(ShapeId id)` | 303 | summary>获取形状的局部AABB（单位原点+单位旋转，未做世界变换）。</summary> |
| `AABB GetLocalAABB(int id)` | 312 | summary>获取形状的局部AABB（int id 重载）。</summary> |
| `float GetVolume(ShapeId id)` | 315 | summary>获取形状的体积。</summary> |
| `Vector3 GetSupportPoint(ShapeId id, Vector3 direction, Vector3 position, Quaternion rotation)` | 322 | summary>获取形状的支持点。</summary> |
| `bool Raycast(ShapeId id, Vector3 origin, Vector3 direction, float maxDistance,` | 330 | summary>射线检测。</summary> |
| `bool Raycast(ShapeId id, Vector3 origin, Vector3 direction, float maxDistance,` | 340 | summary>形状射线检测，额外输出命中点(origin + dir * t)。</summary> |
| `Matrix4x4 ComputeInertiaTensor(ShapeId id, float mass)` | 351 | summary>计算形状的惯性张量(相对局部中心)。</summary> |
| `static Matrix4x4 ComputeInertia(ICollisionShape shape, float mass)` | 359 | summary>静态方法: 计算任意形状的惯性张量。</summary> |
| `static float ComputeVolume(ICollisionShape shape)` | 378 | summary>静态方法: 计算任意形状的体积。</summary> |
| `static Matrix4x4 ComputeSphereInertia(float radius, float mass)` | 388 | summary>球体惯性张量。</summary> |
| `static Matrix4x4 ComputeBoxInertia(Vector3 halfExtents, float mass)` | 395 | summary>盒子惯性张量。</summary> |
| `static Matrix4x4 ComputeCapsuleInertia(float radius, float halfHeight, float mass)` | 405 | summary>胶囊惯性张量。</summary> |
| `static Matrix4x4 ComputeConvexHullInertia(ConvexHullShape hull, float mass)` | 430 | summary>凸包惯性张量(用采样近似)。</summary> |
| `static Matrix4x4 ComputeMeshInertia(MeshShape mesh, float mass)` | 458 | summary>网格惯性张量(用凸包近似)。</summary> |
| `static Matrix4x4 ComputeCompoundInertia(CompoundShape compound, float mass)` | 465 | summary>复合形状惯性张量。</summary> |
| `ShapeId ScaleSphere(ShapeId source, float scale, string? name = null)` | 501 | summary>缩放球。</summary> |
| `ShapeId ScaleBox(ShapeId source, Vector3 scale, string? name = null)` | 509 | summary>缩放盒子。</summary> |
| `ShapeId ScaleConvexHull(ShapeId source, Vector3 scale, string? name = null)` | 517 | summary>缩放凸包。</summary> |
| `ShapeId CreateConvexHullFromPoints(Vector3[] points, string? name = null)` | 532 | summary>从点集生成凸包(QuickHull简化版)。</summary> |
| `void GetStats(out int totalCount, out int namedCount, out int cacheCount,` | 587 |  |
| `IEnumerable<(ShapeId id, ICollisionShape shape, string? name)> EnumerateShapes()` | 604 | summary>枚举所有形状。</summary> |
| `List<ShapeExportData> ExportAll()` | 622 | summary>导出形状信息(用于序列化)。</summary> |

#### `YamaEngine.Physics.CompoundBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:684`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>复合形状构建器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CompoundBuilder AddChild(ICollisionShape shape, Vector3 offset, Quaternion? rotation = null)` | 688 |  |
| `CompoundBuilder AddSphere(float radius, Vector3 offset, Quaternion? rotation = null)` | 699 |  |
| `CompoundBuilder AddBox(Vector3 halfExtents, Vector3 offset, Quaternion? rotation = null)` | 704 |  |
| `CompoundBuilder AddCapsule(float radius, float height, Vector3 offset, Quaternion? rotation = null)` | 709 |  |
| `CompoundShape Build()` | 714 |  |

#### `YamaEngine.Physics.ShapeExportData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:725`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 727 |  |
| `string? Name` | 728 |  |
| `CollisionShapeType Type` | 729 |  |
| `float Volume` | 730 |  |

#### `YamaEngine.Physics.ShapeQuery`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:738`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>形状查询辅助类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool AABBOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB)` | 741 | summary>检查两个AABB是否重叠。</summary> |
| `static bool AABBIntersect(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB,` | 749 | summary>计算两个AABB的交集。</summary> |
| `static void AABBUnion(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB,` | 758 | summary>合并两个AABB。</summary> |
| `static float AABBSurfaceArea(Vector3 min, Vector3 max)` | 766 | summary>计算AABB的表面积。</summary> |
| `static float AABBVolume(Vector3 min, Vector3 max)` | 773 | summary>计算AABB的体积。</summary> |
| `static Vector3 AABBCenter(Vector3 min, Vector3 max)` | 780 | summary>计算AABB中心。</summary> |
| `static bool PointInAABB(Vector3 point, Vector3 min, Vector3 max)` | 786 | summary>点是否在AABB内。</summary> |
| `static Vector3 ClosestPointOnAABB(Vector3 point, Vector3 min, Vector3 max)` | 794 | summary>点到AABB最近点。</summary> |
| `static float DistanceSquaredToAABB(Vector3 point, Vector3 min, Vector3 max)` | 803 | summary>点到AABB距离的平方。</summary> |
| `static bool RayAABB(Vector3 origin, Vector3 direction, Vector3 min, Vector3 max,` | 810 | summary>射线-AABB相交检测(slab method)。</summary> |
| `static bool SphereAABB(Vector3 center, float radius, Vector3 min, Vector3 max)` | 839 | summary>球-AABB相交检测。</summary> |
| `static bool SegmentAABB(Vector3 p0, Vector3 p1, Vector3 min, Vector3 max)` | 845 | summary>线段-AABB相交检测。</summary> |

#### `YamaEngine.Physics.ShapeInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:864`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 形状实例。一个形状+一个变换(相对刚体的偏移)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShapeId ShapeId` | 866 |  |
| `Vector3 LocalOffset` | 867 |  |
| `Quaternion LocalRotation = Quaternion.Identity` | 868 |  |
| `float Density = 1f` | 869 |  |
| `int CollisionGroup = 1` | 870 |  |
| `int CollisionMask = ~0` | 871 |  |
| `bool IsTrigger` | 872 |  |
| `ShapeInstance(ShapeId shapeId, Vector3? offset = null, Quaternion? rotation = null)` | 874 |  |
| `void GetWorldAABB(ShapeDatabase db, Vector3 bodyPos, Quaternion bodyRot,` | 882 | summary>获取世界空间AABB。</summary> |

#### `YamaEngine.Physics.ShapeContainer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/ShapeDatabase.cs:900`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 形状容器。一个刚体可以有多个形状实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ShapeInstance> Instances` | 909 |  |
| `int Count` | 910 |  |
| `ShapeDatabase Database` | 911 |  |
| `ShapeContainer(ShapeDatabase db)` | 913 |  |
| `void Add(ShapeInstance instance)` | 918 |  |
| `void Add(ShapeId shapeId, Vector3? offset = null, Quaternion? rotation = null,` | 924 |  |
| `bool Remove(ShapeInstance instance)` | 931 |  |
| `void Clear()` | 938 |  |
| `float GetTotalMass()` | 945 | summary>计算总质量。</summary> |
| `Vector3 GetCenterOfMass()` | 952 | summary>计算质心(相对刚体局部系)。</summary> |
| `Matrix4x4 GetInertiaTensor()` | 959 | summary>计算惯性张量。</summary> |
| `void GetAABB(Vector3 bodyPos, Quaternion bodyRot, out Vector3 min, out Vector3 max)` | 1013 | summary>获取整体AABB。</summary> |

### 源文件 `YamaEngine/Physics/SoftBodyPhysicsSystem.cs`

该文件 586 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.SoftBodyParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/SoftBodyPhysicsSystem.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>柔体质点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 17 |  |
| `Vector3 Velocity` | 18 |  |
| `Vector3 ForceAccumulator` | 19 |  |
| `float Mass` | 20 |  |
| `float InverseMass` | 21 |  |
| `float Radius` | 22 |  |
| `bool Pinned` | 23 |  |
| `SoftBodyParticle(Vector3 position, float mass, float radius = 0.05f)` | 25 |  |

#### `YamaEngine.Physics.SoftBodySpringType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/SoftBodyPhysicsSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>弹簧类型。</summary>

#### `YamaEngine.Physics.SoftBodySpring`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/SoftBodyPhysicsSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>弹簧连接。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleA` | 48 |  |
| `int ParticleB` | 49 |  |
| `float RestLength` | 50 |  |
| `float Stiffness` | 51 |  |
| `float Damping` | 52 |  |
| `SoftBodySpringType Type` | 53 |  |
| `SoftBodySpring(int a, int b, float restLength, float stiffness, float damping, SoftBodySpringType type)` | 55 |  |

#### `YamaEngine.Physics.SoftBodyTriangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/SoftBodyPhysicsSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>柔体三角形面 (用于压力模型和渲染)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int V0, V1, V2` | 69 |  |

#### `YamaEngine.Physics.RigidColliderProxy`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/SoftBodyPhysicsSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>刚体碰撞代理 (轻量接口, 避免直接依赖Real.Rigidbody)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 75 |  |
| `Quaternion Rotation` | 76 |  |
| `Vector3 HalfExtents;     // 盒半尺寸 (Sphere时X=半径)` | 77 |  |
| `bool IsSphere` | 78 |  |
| `float InverseMass;       // 0=静态` | 79 |  |
| `Vector3 Velocity` | 80 |  |
| `Vector3 AngularVelocity` | 81 |  |
| `static RigidColliderProxy Sphere(Vector3 center, float radius, float inverseMass = 0f)` | 83 |  |
| `static RigidColliderProxy Box(Vector3 center, Quaternion rotation, Vector3 halfExtents, float inverseMass = 0f)` | 87 |  |

#### `YamaEngine.Physics.SoftBodyPhysicsSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/SoftBodyPhysicsSystem.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 柔体物理系统 —— 管理一个柔体的质点、弹簧、面, 执行模拟循环。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 106 |  |
| `float GlobalDamping` | 107 |  |
| `float SelfCollisionStiffness` | 108 |  |
| `float RigidCollisionStiffness` | 109 |  |
| `float RigidCollisionFriction` | 110 |  |
| `bool EnablePressure` | 113 |  |
| `float PressureConstant` | 114 |  |
| `float PressureRestVolume` | 115 |  |
| `int ParticleCount` | 117 |  |
| `int SpringCount` | 118 |  |
| `int TriangleCount` | 119 |  |
| `SoftBodyPhysicsSystem(int maxParticles = 256)` | 121 |  |
| `void SetParticles(SoftBodyParticle[] particles)` | 127 | summary>设置质点数组。</summary> |
| `SoftBodyParticle[] Particles` | 133 | summary>获取质点数组 (可读可写)。</summary> |
| `void AddSpring(int a, int b, float stiffness, float damping, SoftBodySpringType type)` | 136 | summary>添加弹簧。</summary> |
| `void AddTriangle(int v0, int v1, int v2)` | 144 | summary>添加三角形面。</summary> |
| `void AddRigidCollider(RigidColliderProxy collider)` | 150 | summary>添加刚体碰撞代理。</summary> |
| `void ClearRigidColliders()` | 153 | summary>清空刚体碰撞代理。</summary> |
| `void PinParticle(int index)` | 156 | summary>钉住质点。</summary> |
| `static SoftBodyPhysicsSystem CreateFromGrid(` | 169 | summary> |
| `void Step(float deltaTime)` | 231 | summary> |
| `Vector3[] GetPositions()` | 571 | summary>获取所有质点位置 (用于渲染)。</summary> |
| `void ApplyForce(int index, Vector3 force)` | 580 | summary>对质点施加外力。</summary> |

### 源文件 `YamaEngine/Physics/SoftBodySystem.cs`

该文件 639 行；下列 5 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Physics.SoftParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/SoftBodySystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>软体质点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 30 |  |
| `Vector3 OldPosition;       // Verlet用` | 31 |  |
| `Vector3 Velocity` | 32 |  |
| `Vector3 ForceAccumulator` | 33 |  |
| `float Mass` | 34 |  |
| `float InvMass` | 35 |  |
| `float Radius;              // 用于碰撞` | 36 |  |
| `bool Pinned;               // 钉住不动` | 37 |  |
| `Vector3 PinnedPosition` | 38 |  |

#### `YamaEngine.Physics.SoftSpring`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/SoftBodySystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>弹簧。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleA` | 44 |  |
| `int ParticleB` | 45 |  |
| `float RestLength` | 46 |  |
| `float Stiffness;           // 刚度k` | 47 |  |
| `float Damping;             // 阻尼c` | 48 |  |
| `SpringType Type` | 49 |  |
| `SoftSpring(int a, int b, float restLength, float stiffness, float damping, SpringType type)` | 51 |  |

#### `YamaEngine.Physics.SpringType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/SoftBodySystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>弹簧类型。</summary>

#### `YamaEngine.Physics.SoftBodySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/SoftBodySystem.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 软体系统主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleCount` | 87 |  |
| `int SpringCount` | 88 |  |
| `int P0, P1, P2, P3` | 93 |  |
| `float RestVolume` | 94 |  |
| `float Stiffness` | 95 |  |
| `void SetGravity(Vector3 g)` | 98 |  |
| `void SetGlobalDamping(float d)` | 99 |  |
| `void SetGround(float y)` | 100 |  |
| `void SetSubSteps(int n)` | 101 |  |
| `int AddParticle(Vector3 position, float mass, float radius = 0.05f, bool pinned = false)` | 107 |  |
| `void AddSpring(int a, int b, float stiffness, float damping, SpringType type = SpringType.Structural)` | 125 |  |
| `void AddSpringWithRestLength(int a, int b, float restLength,` | 132 |  |
| `void AddVolumeConstraint(int p0, int p1, int p2, int p3, float stiffness = 1f)` | 140 | summary>添加体积约束(四面体)。</summary> |
| `void CreateBoxSoftBody(Vector3 center, Vector3 size, int resolution,` | 158 | summary>创建一个立方体软体。3D网格，6面都有结构/剪切/弯曲弹簧。</summary> |
| `void CreateSphereSoftBody(Vector3 center, float radius, int resolution,` | 223 | summary>创建一个球形软体。</summary> |
| `void Step(float dt)` | 276 |  |
| `Vector3 GetParticlePosition(int idx)` | 475 |  |
| `void SetParticlePosition(int idx, Vector3 pos)` | 481 |  |
| `void PinParticle(int idx)` | 490 |  |
| `void UnpinParticle(int idx)` | 500 |  |
| `void ApplyForceToParticle(int idx, Vector3 force)` | 509 |  |
| `void ApplyImpulseToParticle(int idx, Vector3 impulse)` | 518 | summary>施加一个冲量(瞬时改变速度)。</summary> |
| `IEnumerable<Vector3> GetPositions()` | 530 | summary>获取所有质点位置(给渲染用)。</summary> |
| `IEnumerable<(Vector3 a, Vector3 b, SpringType type)> GetSprings()` | 537 | summary>获取所有弹簧(给渲染用，画线)。</summary> |
| `void Clear()` | 546 | summary>清空。</summary> |

#### `YamaEngine.Physics.SoftBodyRigidbodyCollider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/SoftBodySystem.cs:570`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 软体和外部刚体的碰撞处理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoftBodyRigidbodyCollider(SoftBodySystem softBody)` | 574 |  |
| `void CollideWithSphere(Vector3 sphereCenter, float sphereRadius, float friction = 0.3f)` | 580 | summary>处理软体质点和球体的碰撞。</summary> |
| `void CollideWithPlane(Vector3 planePoint, Vector3 planeNormal, float friction = 0.3f)` | 598 | summary>处理软体质点和无限平面的碰撞。</summary> |
| `void CollideWithBox(Vector3 boxCenter, Vector3 boxHalfExtents, Quaternion boxRotation)` | 614 | summary>处理软体质点和AABB的碰撞。</summary> |

### 源文件 `YamaEngine/Physics/UnityCharacterController.cs`

该文件 411 行；下列 3 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.UnityCharacterSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityCharacterController.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器配置参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius = 0.3f` | 30 | summary>胶囊体半径。</summary> |
| `float HalfHeight = 0.6f` | 33 | summary>胶囊体半高（不含半球）。</summary> |
| `float WalkSpeed = 5f` | 36 | summary>最大行走速度 (m/s)。</summary> |
| `float RunSpeed = 8f` | 39 | summary>最大奔跑速度 (m/s)。</summary> |
| `float JumpSpeed = 6f` | 42 | summary>跳跃初始速度 (m/s)。</summary> |
| `float GravityMultiplier = 2f` | 45 | summary>重力倍率（下落加速倍率）。</summary> |
| `float FallMultiplier = 2.5f` | 48 | summary>下落时的重力倍率（用于更快的下落）。</summary> |
| `float SlopeLimit = 50f` | 51 | summary>最大可攀爬斜坡角度（度）。</summary> |
| `float StepHeight = 0.3f` | 54 | summary>最大可跨越步高 (米)。</summary> |
| `float Acceleration = 40f` | 57 | summary>加速度 (m/s^2)。</summary> |
| `float Deceleration = 60f` | 60 | summary>减速度（无输入时）(m/s^2)。</summary> |
| `float RotationSpeed = 12f` | 63 | summary>旋转速度 (rad/s)。</summary> |
| `float AirControl = 0.3f` | 66 | summary>空中控制倍率（0=空中无法移动，1=与地面相同）。</summary> |
| `float StickToGroundDistance = 0.05f` | 69 | summary>贴地距离 (m)。用于防止在台阶/斜坡上弹跳。</summary> |
| `float Mass = 70f` | 72 | summary>质量（用于推动其他刚体）。</summary> |
| `PhysicsLayer Layer = PhysicsLayer.Player` | 75 | summary>碰撞层。</summary> |
| `uint LayerMask = PhysicsLayerMask.GetMask(` | 78 | summary>碰撞层级掩码。</summary> |
| `bool AutoRotate = true` | 85 | summary>是否自动面向移动方向。</summary> |
| `float WallFriction = 0.1f` | 88 | summary>墙壁滑动的摩擦力倍率（0=完全滑下，1=粘在墙上）。</summary> |

#### `YamaEngine.Physics.UnityCharacterState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityCharacterController.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 角色控制器状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 97 | summary>当前位置。</summary> |
| `Quaternion Rotation` | 100 | summary>当前旋转。</summary> |
| `Vector3 Velocity` | 103 | summary>当前线速度。</summary> |
| `bool IsGrounded` | 106 | summary>是否在地面上。</summary> |
| `Vector3 GroundNormal` | 109 | summary>地面法线。</summary> |
| `Vector3 GroundPoint` | 112 | summary>地面接触点。</summary> |
| `bool IsTouchingWall` | 115 | summary>是否接触墙壁。</summary> |
| `Vector3 WallNormal` | 118 | summary>墙壁法线。</summary> |
| `float HorizontalSpeed` | 121 | summary>当前水平速度 (m/s)。</summary> |
| `float StepHeightClimbed` | 124 | summary>当前攀登的步高。</summary> |

#### `YamaEngine.Physics.UnityCharacterController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityCharacterController.cs:136`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Unity 风格的角色控制器。替代原 CharacterController.cs。 / 基于 Jolt 的 CharacterVirtual，增加 Unity 风格的 API 和功能：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UnityCharacterSettings Settings` | 151 | summary>基础设置（只读）。</summary> |
| `UnityCharacterState State` | 154 | summary>当前状态。</summary> |
| `Vector3 Position` | 157 | summary>当前位置。</summary> |
| `Quaternion Rotation` | 160 | summary>当前旋转。</summary> |
| `Vector3 Velocity` | 163 | summary>当前速度。</summary> |
| `bool IsGrounded` | 166 | summary>是否在地面。</summary> |
| `void Move(Vector3 direction, bool run, float dt, Vector3 gravity)` | 210 | summary> |
| `void SimpleMove(Vector2 input, bool run, float dt, Vector3 gravity)` | 316 | summary> |
| `void Jump()` | 325 | summary> |
| `void Teleport(Vector3 position)` | 333 | summary> |
| `void SetRotation(Quaternion rotation)` | 345 | summary> |
| `uint GetGroundBodyId()` | 359 | summary>获取地面 BodyId。</summary> |
| `void SetEnhancedEdgeRemoval(bool enabled)` | 366 | summary>设置增强内边缘移除（减少网格接缝卡顿）。</summary> |
| `void SetCollisionLayers(PhysicsLayer layer, uint layerMask)` | 380 | summary> |
| `void Dispose()` | 393 |  |

### 源文件 `YamaEngine/Physics/UnityClothSystem.cs`

该文件 631 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.ClothParticleEx`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料粒子。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 29 | summary>当前位置。</summary> |
| `Vector3 PreviousPosition` | 32 | summary>上一帧位置（Verlet 积分用）。</summary> |
| `Vector3 Velocity` | 35 | summary>速度。</summary> |
| `float InverseMass` | 38 | summary>逆质量（0 = 钉住的固定点）。</summary> |
| `bool IsPinned` | 41 | summary>是否钉住。</summary> |
| `bool CanMove` | 44 | summary>是否可移动。</summary> |

#### `YamaEngine.Physics.ClothConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料弹簧类型。 / /summary>

#### `YamaEngine.Physics.ClothConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料约束（弹簧）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int A` | 64 | summary>粒子 A 索引。</summary> |
| `int B` | 67 | summary>粒子 B 索引。</summary> |
| `float RestLength` | 70 | summary>静止长度。</summary> |
| `float Stiffness` | 73 | summary>刚度系数 (0..1)。</summary> |
| `ClothConstraintType Type` | 76 | summary>约束类型。</summary> |

#### `YamaEngine.Physics.ClothCollider`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料碰撞体。用于布料与外部碰撞体的交互。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColliderType Type` | 85 | summary>碰撞体类型（Sphere / Capsule）。</summary> |
| `Vector3 Center` | 88 | summary>中心位置。</summary> |
| `float Radius` | 91 | summary>半径。</summary> |
| `Vector3 PointA` | 94 | summary>胶囊体端点 A。</summary> |
| `Vector3 PointB` | 97 | summary>胶囊体端点 B。</summary> |
| `static ClothCollider Sphere(Vector3 center, float radius)` | 100 | summary>创建球形碰撞体。</summary> |
| `static ClothCollider Capsule(Vector3 pointA, Vector3 pointB, float radius)` | 104 | summary>创建胶囊体碰撞体。</summary> |
| `readonly bool Resolve(ref Vector3 position)` | 109 | summary>检查并推出粒子。</summary> |

#### `YamaEngine.Physics.UnityClothSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料配置参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Columns = 10` | 150 | summary>网格列数（X 方向）。</summary> |
| `int Rows = 10` | 153 | summary>网格行数（Y 方向）。</summary> |
| `float Spacing = 0.1f` | 156 | summary>粒子间距（米）。</summary> |
| `float ParticleMass = 0.02f` | 159 | summary>粒子质量（kg）。</summary> |
| `float StretchStiffness = 0.8f` | 162 | summary>拉伸刚度。</summary> |
| `float BendStiffness = 0.3f` | 165 | summary>弯曲刚度。</summary> |
| `float Damping = 0.02f` | 168 | summary>阻尼系数。</summary> |
| `Vector3 WindDirection = new(1, 0, 0)` | 171 | summary>风力方向。</summary> |
| `float WindStrength = 2f` | 174 | summary>风力强度。</summary> |
| `float WindTurbulence = 0.3f` | 177 | summary>风湍流强度。</summary> |
| `int SolverIterations = 5` | 180 | summary>约束求解迭代次数。</summary> |
| `bool PinTopRow = true` | 183 | summary>是否钉住顶行。</summary> |
| `bool PinCorners = false` | 186 | summary>是否钉住四角。</summary> |
| `float SelfCollisionDistance = 0f` | 189 | summary>自碰撞距离阈值（0 = 禁用自碰撞）。</summary> |
| `float SleepVelocityThreshold = 0.1f` | 192 | summary>布料休眠速度阈值（低于此值一段时间后休眠）。</summary> |
| `float SleepTimeThreshold = 2f` | 195 | summary>布料休眠时间（秒）。</summary> |

#### `YamaEngine.Physics.UnityClothComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料组件。挂载到实体上，包含布料模拟所需的所有数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UnityClothSettings? Settings` | 204 | summary>布料配置。</summary> |
| `ClothParticleEx[]? Particles` | 207 | summary>粒子数组。</summary> |
| `ClothConstraint[]? Constraints` | 210 | summary>约束数组。</summary> |
| `List<ClothCollider>? Colliders` | 213 | summary>外部碰撞体列表。</summary> |
| `Vector3 WorldOffset` | 216 | summary>世界偏移。</summary> |
| `bool Enabled` | 219 | summary>是否启用。</summary> |
| `bool IsSleeping` | 222 | summary>是否休眠中。</summary> |

#### `YamaEngine.Physics.UnityClothSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:232`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料模拟器。实现 PBD 风格的布料求解。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClothParticleEx[] Particles` | 241 | summary>粒子数组。</summary> |
| `ClothConstraint[] Constraints` | 244 | summary>约束数组。</summary> |
| `bool IsInitialized` | 247 | summary>是否已初始化。</summary> |
| `int ParticleCount` | 250 | summary>粒子数。</summary> |
| `int ConstraintCount` | 253 | summary>约束数。</summary> |
| `UnityClothSimulator(UnityClothSettings settings)` | 255 |  |
| `void Initialize(Vector3 origin)` | 263 | summary> |
| `void AddCollider(ClothCollider collider)` | 352 | summary> |
| `void ClearColliders()` | 360 | summary> |
| `void Step(float dt, Vector3 gravity)` | 365 | summary> |
| `bool CheckSleep(float dt)` | 394 | summary> |
| `void WakeUp()` | 411 | summary>唤醒布料。</summary> |
| `Vector3[] GetPositions()` | 417 | summary>获取粒子位置数组（用于渲染）。</summary> |
| `void SetPinnedPosition(int index, Vector3 position)` | 426 | summary>设置所有钉住粒子的位置。</summary> |

#### `YamaEngine.Physics.UnityClothSystemManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityClothSystem.cs:565`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 布料系统 ECS 管理器。驱动所有布料组件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SimulatorCount` | 570 | summary>模拟器数量。</summary> |
| `UnityClothSimulator CreateSimulator(int entityId, UnityClothSettings settings, Vector3 worldPosition)` | 575 | summary> |
| `UnityClothSimulator? GetSimulator(int entityId)` | 589 | summary> |
| `void RemoveSimulator(int entityId)` | 597 | summary> |
| `void StepAll(float dt, Vector3 gravity)` | 605 | summary> |
| `void Step(int entityId, float dt, Vector3 gravity)` | 617 | summary> |
| `void Clear()` | 626 | summary> |

### 源文件 `YamaEngine/Physics/UnityColliderSystem.cs`

该文件 335 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.ColliderType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityColliderSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞体类型。 / /summary>

#### `YamaEngine.Physics.ColliderComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityColliderSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞体组件。描述一个碰撞体的形状、材质和触发属性。 / 类似 Unity 的 Collider 组件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColliderType Type` | 50 | summary>碰撞体类型。</summary> |
| `Vector3 Center` | 53 | summary>碰撞体中心（相对于刚体局部空间）。</summary> |
| `Vector3 HalfExtents` | 56 | summary>盒体碰撞体的半尺寸（Type=Box 时有效）。</summary> |
| `float Radius` | 59 | summary>球体/胶囊体的半径。</summary> |
| `float Height` | 62 | summary>胶囊体/车轮高度。</summary> |
| `Vector3 Direction` | 65 | summary>胶囊体方向（默认为 Y 轴）。</summary> |
| `bool IsTrigger` | 68 | summary>是否为触发器（传感器，不产生物理响应）。</summary> |
| `PhysicsMaterial? Material` | 71 | summary>碰撞体材质。</summary> |
| `bool Enabled` | 74 | summary>是否启用。</summary> |
| `PhysicsLayer Layer` | 77 | summary>碰撞层。</summary> |
| `uint LayerMask` | 80 | summary>碰撞层级掩码。</summary> |
| `bool ScaleWithTransform` | 83 | summary>是否跟随 Transform 缩放。</summary> |
| `List<ColliderComponent>? Children` | 86 | summary>子碰撞体列表（Type=Compound 时有效）。</summary> |
| `Vector3[]? MeshVertices` | 89 | summary>网格顶点（Type=Mesh 时有效）。</summary> |
| `uint[]? MeshIndices` | 92 | summary>网格索引（Type=Mesh 时有效）。</summary> |
| `static ColliderComponent CreateBox(Vector3 halfExtents, Vector3? center = null)` | 95 | summary>创建默认盒体碰撞体。</summary> |
| `static ColliderComponent CreateSphere(float radius, Vector3? center = null)` | 110 | summary>创建默认球体碰撞体。</summary> |
| `static ColliderComponent CreateCapsule(float radius, float height, Vector3? center = null)` | 125 | summary>创建默认胶囊体碰撞体。</summary> |

#### `YamaEngine.Physics.ColliderMaterial`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityColliderSystem.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞体材质参数。包含弹力/摩擦力/硬度及混合模式。 / 可关联到 ColliderComponent 或 PhysicsMaterial 实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Bounciness` | 148 | summary>弹力 (0..1)。</summary> |
| `float Friction` | 151 | summary>动摩擦系数 (0..1)。</summary> |
| `float Hardness` | 154 | summary>硬度（用于破坏系统）。</summary> |
| `PhysicsMaterialCombineMode BounceCombine` | 157 | summary>弹力混合模式。</summary> |
| `PhysicsMaterialCombineMode FrictionCombine` | 160 | summary>摩擦混合模式。</summary> |
| `static ColliderMaterial Default` | 163 | summary>默认碰撞体材质。</summary> |

#### `YamaEngine.Physics.ColliderSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityColliderSystem.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞体系统。管理碰撞体的创建、转换、和形状缓存。 / 负责将 ColliderComponent 转换为 Jolt ShapeHandle。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CachedShapeCount` | 183 | summary>形状缓存大小。</summary> |
| `ShapeHandle ToShape(in ColliderComponent collider)` | 194 | summary> |
| `ShapeHandle ToCompoundShape(IReadOnlyList<ColliderComponent> colliders)` | 218 | summary> |
| `uint CreateBody(int entityId, Vector3 position, Quaternion rotation,` | 239 | summary> |
| `void ClearCache()` | 267 | summary> |

### 源文件 `YamaEngine/Physics/UnityCollisionEventsSystem.cs`

该文件 433 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.CollisionEventStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityCollisionEventsSystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞事件阶段。 / /summary>

#### `YamaEngine.Physics.CollisionEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityCollisionEventsSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞事件数据结构。包含完整的碰撞信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionEventStage Stage` | 40 | summary>事件阶段。</summary> |
| `uint BodyIdA` | 43 | summary>第一个物体的 BodyId。</summary> |
| `uint BodyIdB` | 46 | summary>第二个物体的 BodyId。</summary> |
| `int EntityA` | 49 | summary>第一个物体的实体 ID。</summary> |
| `int EntityB` | 52 | summary>第二个物体的实体 ID。</summary> |
| `Vector3 ContactPoint` | 55 | summary>平均接触点（世界空间）。</summary> |
| `Vector3 Normal` | 58 | summary>接触法线（从 B 指向 A）。</summary> |
| `float PenetrationDepth` | 61 | summary>穿透深度（米）。</summary> |
| `int ContactPointCount` | 64 | summary>接触点数量。</summary> |
| `Vector3 RelativeVelocity` | 67 | summary>相对速度（m/s）。A 相对于 B 的速度。</summary> |
| `float Impulse` | 70 | summary>碰撞脉冲大小。</summary> |
| `bool IsTrigger` | 73 | summary>是否为触发器事件。</summary> |
| `PhysicsLayer LayerA` | 76 | summary>第一个物体的碰撞层。</summary> |
| `PhysicsLayer LayerB` | 79 | summary>第二个物体的碰撞层。</summary> |
| `PhysicsMaterial? MaterialA` | 82 | summary>第一个物体的材质（如可用）。</summary> |
| `PhysicsMaterial? MaterialB` | 85 | summary>第二个物体的材质（如可用）。</summary> |
| `int BodyIndexA` | 88 | summary>碰撞体A在物理世界中的索引。</summary> |
| `int BodyIndexB` | 91 | summary>碰撞体B在物理世界中的索引。</summary> |
| `Vector3 ContactNormal` | 94 | summary>接触法线（从B指向A）。</summary> |
| `override string ToString()` | 96 |  |
| `delegate bool CollisionEventFilterCallback(in CollisionEvent evt)` | 107 | summary> |

#### `YamaEngine.Physics.PersistentContactManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityCollisionEventsSystem.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 持久接触管理器。记录物体对之间的持续接触状态， / 并区分碰撞体与触发器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveContactCount` | 121 | summary>当前活跃接触对数。</summary> |
| `void AddContact(uint bodyA, uint bodyB, bool isSensor)` | 126 | summary> |
| `bool RemoveContact(uint bodyA, uint bodyB)` | 136 | summary> |
| `bool HasContact(uint bodyA, uint bodyB)` | 145 | summary> |
| `bool IsSensorContact(uint bodyA, uint bodyB)` | 154 | summary> |
| `void BeginFrame()` | 163 | summary> |
| `List<(uint a, uint b, bool isSensor)> GetNewContacts()` | 173 | summary> |
| `List<(uint a, uint b)> GetEndedContacts()` | 187 | summary> |
| `void Clear()` | 201 | summary> |

#### `YamaEngine.Physics.CollisionEventSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityCollisionEventsSystem.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 碰撞事件系统。收集碰撞事件并分发。 / 在每帧物理步进后调用 DispatchEvents 触发的回调。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CollisionEventFilterCallback? EventFilter` | 229 | summary>碰撞事件过滤回调（可选）。返回 false 以丢弃事件。</summary> |
| `event Action<int, int, CollisionEvent>? OnCollisionEnter` | 234 | summary>碰撞开始 (entityA, entityB)。</summary> |
| `event Action<int, int, CollisionEvent>? OnCollisionStay` | 237 | summary>碰撞持续 (entityA, entityB, event)。</summary> |
| `event Action<int, int>? OnCollisionExit` | 240 | summary>碰撞结束 (entityA, entityB)。</summary> |
| `event Action<int, int, CollisionEvent>? OnTriggerEnter` | 245 | summary>触发器开始 (entityA, entityB)。</summary> |
| `event Action<int, int, CollisionEvent>? OnTriggerStay` | 248 | summary>触发器持续 (entityA, entityB, event)。</summary> |
| `event Action<int, int>? OnTriggerExit` | 251 | summary>触发器结束 (entityA, entityB)。</summary> |
| `event Action<uint, uint, CollisionEvent>? OnRawCollisionEnter` | 256 | summary>碰撞开始（BodyId 版本）。</summary> |
| `event Action<uint, uint>? OnRawCollisionExit` | 259 | summary>碰撞结束（BodyId 版本）。</summary> |
| `int ActiveContactCount` | 262 | summary>当前活跃接触对数量。</summary> |
| `int BufferedEventCount` | 265 | summary>本帧缓冲中的事件数量。</summary> |
| `void DispatchEvents()` | 368 | summary> |
| `void Clear()` | 378 | summary> |
| `PersistentContactManager GetContactManager()` | 387 | summary> |

### 源文件 `YamaEngine/Physics/UnityJointSystem.cs`

该文件 446 行；下列 8 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.JointDriveMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 驱动模式（用于 ConfigurableJoint 和 HingeJoint 的电机驱动）。 / /summary>

#### `YamaEngine.Physics.JointDrive`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 关节驱动参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `JointDriveMode Mode` | 39 | summary>驱动模式。</summary> |
| `float Spring` | 42 | summary>位置驱动模式下的弹簧刚度。</summary> |
| `float Damper` | 45 | summary>位置驱动模式下的阻尼。</summary> |
| `float MaxForce` | 48 | summary>最大力 / 最大扭矩。</summary> |
| `float Target` | 51 | summary>目标速度（速度驱动模式）或目标位置（位置驱动模式）。</summary> |
| `static JointDrive Default` | 54 | summary>默认驱动（无驱动）。</summary> |

#### `YamaEngine.Physics.ConfigurableJointMotion`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 线性/角运动的约束模式（用于 ConfigurableJoint）。 / /summary>

#### `YamaEngine.Physics.UnityJoint`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:80`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 关节基类。所有关节类型的通用功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSystemHandle System` | 83 | summary>物理系统句柄。</summary> |
| `uint NativeId` | 86 | summary>原生约束 ID。</summary> |
| `uint BodyA` | 89 | summary>第一个 BodyId。</summary> |
| `uint BodyB` | 92 | summary>第二个 BodyId。</summary> |
| `bool IsDisposed` | 95 | summary>是否已销毁。</summary> |
| `float BreakForce` | 98 | summary>断链力（0 = 不断链）。</summary> |
| `float BreakTorque` | 101 | summary>断链扭矩（0 = 不断链）。</summary> |
| `float Frequency` | 104 | summary>弹性频率 (Hz)。0 = 刚性约束。</summary> |
| `float Damping` | 117 | summary>阻尼比 (0..1)。</summary> |
| `object? Tag` | 130 | summary>用户标签。</summary> |
| `UnityJoint(PhysicsSystemHandle system, uint bodyA, uint bodyB, uint nativeId)` | 132 |  |
| `void Activate()` | 141 | summary>激活关节（添加到系统）。</summary> |
| `virtual void Dispose()` | 147 |  |

#### `YamaEngine.Physics.UnityFixedJoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:165`
- 继承/泛型尾缀：`: UnityJoint`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 固定关节。将两个刚体完全焊接在一起。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static UnityFixedJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB)` | 171 | summary>创建固定关节。</summary> |

#### `YamaEngine.Physics.UnityHingeJoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:187`
- 继承/泛型尾缀：`: UnityJoint`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 铰链关节。允许绕指定轴旋转，带角度限制和电机驱动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Axis` | 190 | summary>铰链轴方向（局部）。</summary> |
| `Vector3 Anchor` | 193 | summary>锚点位置（世界空间）。</summary> |
| `float UpperLimit` | 196 | summary>上限角度（度）。</summary> |
| `float LowerLimit` | 199 | summary>下限角度（度）。</summary> |
| `bool UseLimits` | 202 | summary>是否使用角度限制。</summary> |
| `bool UseMotor` | 205 | summary>是否使用电机。</summary> |
| `JointDrive Motor` | 208 | summary>电机驱动参数。</summary> |
| `static UnityHingeJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB,` | 219 | summary>创建铰链关节。</summary> |
| `void SetLimits(float lowerDeg, float upperDeg)` | 235 | summary>设置角度限制（度）。</summary> |
| `void SetMotor(JointDrive drive)` | 247 | summary>配置电机驱动。</summary> |

#### `YamaEngine.Physics.UnitySpringJoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:274`
- 继承/泛型尾缀：`: UnityJoint`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 弹簧关节。通过弹簧力连接两个刚体。 / 弹簧试图将两个锚点保持在目标距离内。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 AnchorA` | 277 | summary>锚点 A（在 BodyA 局部空间）。</summary> |
| `Vector3 AnchorB` | 280 | summary>锚点 B（在 BodyB 局部空间）。</summary> |
| `float SpringStiffness` | 283 | summary>弹簧刚度 (N/m)。</summary> |
| `float SpringDamper` | 286 | summary>弹簧阻尼 (N*s/m)。</summary> |
| `float TargetDistance` | 289 | summary>目标距离。默认使用创建时的初始距离。</summary> |
| `float MinDistance` | 292 | summary>最小距离限制。</summary> |
| `float MaxDistance` | 295 | summary>最大距离限制。</summary> |
| `static UnitySpringJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB,` | 309 | summary>创建弹簧关节。</summary> |

#### `YamaEngine.Physics.UnityConfigurableJoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityJointSystem.cs:347`
- 继承/泛型尾缀：`: UnityJoint`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 可配置关节。提供完全可配置的位置/旋转约束，支持目标驱动。 / 类似 Unity 的 ConfigurableJoint。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Anchor` | 350 | summary>锚点位置。</summary> |
| `ConfigurableJointMotion XMotion` | 353 | summary>X 轴运动约束。</summary> |
| `ConfigurableJointMotion YMotion` | 356 | summary>Y 轴运动约束。</summary> |
| `ConfigurableJointMotion ZMotion` | 359 | summary>Z 轴运动约束。</summary> |
| `ConfigurableJointMotion AngularXMotion` | 362 | summary>X 轴旋转约束。</summary> |
| `ConfigurableJointMotion AngularYMotion` | 365 | summary>Y 轴旋转约束。</summary> |
| `ConfigurableJointMotion AngularZMotion` | 368 | summary>Z 轴旋转约束。</summary> |
| `Vector3 LinearLimitMin` | 371 | summary>线性限位：最小位置。</summary> |
| `Vector3 LinearLimitMax` | 374 | summary>线性限位：最大位置。</summary> |
| `Vector3 AngularLimitMin` | 377 | summary>角度限位：最小角度（度）。</summary> |
| `Vector3 AngularLimitMax` | 380 | summary>角度限位：最大角度（度）。</summary> |
| `Vector3 TargetPosition` | 383 | summary>目标位置（位置驱动用）。</summary> |
| `Vector3 TargetVelocity` | 386 | summary>目标速度（速度驱动用）。</summary> |
| `JointDrive XDrive` | 389 | summary>位置驱动参数（X 轴）。</summary> |
| `JointDrive YDrive` | 392 | summary>位置驱动参数（Y 轴）。</summary> |
| `JointDrive ZDrive` | 395 | summary>位置驱动参数（Z 轴）。</summary> |
| `JointDrive AngularDrive` | 398 | summary>角驱动参数。</summary> |
| `static UnityConfigurableJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB,` | 406 | summary> |
| `void UpdateConfiguration()` | 420 | summary>更新约束配置（在修改运动模式后调用）。</summary> |
| `void SetTargetPosition(Vector3 position)` | 427 | summary>设置目标驱动位置。</summary> |
| `void SetTargetVelocity(Vector3 velocity)` | 433 | summary>设置目标驱动速度。</summary> |

### 源文件 `YamaEngine/Physics/UnityPhysicsLayerSystem.cs`

该文件 410 行；下列 3 个类型声明。
文件级 using（2）：`System`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.PhysicsLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityPhysicsLayerSystem.cs:26`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理层枚举。提供 32 个标准层（0-31）。 / 低 12 位为游戏常用预设层，高 20 位可由用户自定义。

#### `YamaEngine.Physics.PhysicsLayerMask`

- 类别：`public static class`
- 声明位置：`YamaEngine/Physics/UnityPhysicsLayerSystem.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理层级掩码工具。提供位掩码与层枚举之间的便捷转换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint Everything = 0xFFFFFFFF` | 102 | summary>所有 32 层全部开启的掩码。</summary> |
| `const uint Nothing = 0x00000000` | 105 | summary>所有层全部关闭的掩码。</summary> |
| `static uint GetMask(PhysicsLayer layer)` | 109 |  |
| `static uint GetMask(params PhysicsLayer[] layers)` | 113 |  |
| `static uint LayerToMask(int layerIndex)` | 123 |  |
| `static bool ContainsLayer(uint mask, PhysicsLayer layer)` | 132 |  |
| `static bool ContainsLayerIndex(uint mask, int layerIndex)` | 137 |  |

#### `YamaEngine.Physics.PhysicsLayerCollisionMatrix`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityPhysicsLayerSystem.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 层级碰撞矩阵。管理 32 个物理层之间的碰撞关系， / 与 Unity 的 Layer Collision Matrix 功能一致。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint this[int layerIndex]` | 154 | summary>获取某层的碰撞掩码。</summary> |
| `uint this[PhysicsLayer layer]` | 165 | summary>获取某层的碰撞掩码。</summary> |
| `PhysicsLayerCollisionMatrix()` | 172 | summary>创建层级碰撞矩阵，使用默认配置。</summary> |
| `PhysicsLayerCollisionMatrix(uint[] masks)` | 179 | summary>从现有掩码数组创建。</summary> |
| `void EnableCollision(PhysicsLayer layerA, PhysicsLayer layerB)` | 288 | summary> |
| `void DisableCollision(PhysicsLayer layerA, PhysicsLayer layerB)` | 299 | summary> |
| `void SetCollision(PhysicsLayer layerA, PhysicsLayer layerB, bool collide)` | 310 | summary> |
| `bool LayerCollides(PhysicsLayer layerA, PhysicsLayer layerB)` | 321 |  |
| `bool LayerCollides(int layerA, int layerB)` | 334 |  |
| `uint GetCollisionMask(PhysicsLayer layer)` | 348 |  |
| `uint GetCollisionMask(int layerIndex)` | 354 |  |
| `void ConfigureLayer(PhysicsLayer layer, uint collisionMask)` | 379 | summary> |
| `void ResetToDefaults()` | 387 | summary> |
| `uint[] GetAllMasks()` | 397 | summary> |

### 源文件 `YamaEngine/Physics/UnityPhysicsSceneSystem.cs`

该文件 383 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.PhysicsSceneConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityPhysicsSceneSystem.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场景配置。定义每个场景的物理参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 22 | summary>重力向量 (m/s^2)。默认 (0, -9.81, 0)。</summary> |
| `float FixedTimestep` | 25 | summary>固定时间步长 (秒)。默认 1/60。</summary> |
| `int MaxSubSteps` | 28 | summary>最大子步数（防止死亡螺旋）。默认 8。</summary> |
| `int CollisionSubSteps` | 31 | summary>碰撞检测子步数。默认 2。</summary> |
| `float Baumgarte` | 34 | summary>Baumgarte 位置矫正系数 (0..1)。默认 0.2。</summary> |
| `float PenetrationSlop` | 37 | summary>穿透容差 (米)。默认 0.02。</summary> |
| `int MaxBodies` | 40 | summary>最大刚体数。默认 16384。</summary> |
| `bool Deterministic` | 43 | summary>是否启用确定性模拟。默认 true。</summary> |
| `float SimulateSpeed` | 46 | summary>模拟速率倍率 (0=暂停, 0.5=半速, 1=正常, 2=双倍速度)。默认 1.0。</summary> |
| `static PhysicsSceneConfig Default` | 49 | summary>默认配置。</summary> |

#### `YamaEngine.Physics.PhysicsSceneHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Physics/UnityPhysicsSceneSystem.cs:66`
- 继承/泛型尾缀：`: IEquatable<PhysicsSceneHandle>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场景句柄。标识一个独立物理场景。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Value` | 68 |  |
| `PhysicsSceneHandle(int value)` | 70 |  |
| `bool Equals(PhysicsSceneHandle o)` | 71 |  |
| `override bool Equals(object? obj)` | 72 |  |
| `override int GetHashCode()` | 73 |  |
| `static bool operator ==(PhysicsSceneHandle a, PhysicsSceneHandle b)` | 74 |  |
| `static bool operator !=(PhysicsSceneHandle a, PhysicsSceneHandle b)` | 75 |  |
| `bool IsValid` | 76 |  |

#### `YamaEngine.Physics.PhysicsSceneInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityPhysicsSceneSystem.cs:82`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 物理场景实例。封装一个 PhysicsWorld 及其配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsSceneHandle Handle` | 91 | summary>场景句柄。</summary> |
| `PhysicsWorldReal World` | 94 | summary>底层 PhysicsWorld 实例。</summary> |
| `PhysicsSceneConfig Config` | 97 | summary>当前配置（只读副本）。</summary> |
| `bool IsPaused` | 100 | summary>场景是否暂停。</summary> |
| `float SimulateSpeed` | 112 | summary>模拟速率倍率。</summary> |
| `Vector3 Gravity` | 119 | summary>重力向量。</summary> |
| `int BodyCount` | 130 | summary>场景中刚体总数。</summary> |
| `int ActiveBodyCount` | 133 | summary>场景中活跃（未休眠）刚体数。</summary> |
| `int Step(float deltaTime)` | 149 | summary> |
| `void ApplyConfig(in PhysicsSceneConfig config)` | 180 | summary> |
| `void Clear()` | 189 | summary> |
| `void Dispose()` | 195 |  |

#### `YamaEngine.Physics.SceneCollisionFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityPhysicsSceneSystem.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 场景间碰撞过滤配置。管理多场景之间的碰撞关系。 / 默认场景间互不碰撞，可配置为允许特定场景对之间的碰撞。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AllowCollision(PhysicsSceneHandle a, PhysicsSceneHandle b)` | 216 | summary> |
| `void DisallowCollision(PhysicsSceneHandle a, PhysicsSceneHandle b)` | 225 | summary> |
| `bool CanCollide(PhysicsSceneHandle a, PhysicsSceneHandle b)` | 234 | summary> |
| `void Clear()` | 242 | summary>清空所有场景间碰撞配置。</summary> |

#### `YamaEngine.Physics.PhysicsSceneManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityPhysicsSceneSystem.cs:256`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 多物理场景管理器。管理所有 PhysicsSceneInstance，每帧统一步进。 / 类似 Unity 中同时加载多个 PhysicsScene 的能力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneCollisionFilter SceneFilter` | 263 | summary>场景间碰撞过滤器。</summary> |
| `int SceneCount` | 266 | summary>当前管理的场景数量。</summary> |
| `PhysicsSceneHandle CreateScene(PhysicsSceneConfig? config = null)` | 273 | summary> |
| `PhysicsSceneInstance? GetScene(PhysicsSceneHandle handle)` | 287 | summary> |
| `void DestroyScene(PhysicsSceneHandle handle)` | 300 | summary> |
| `void StepAll(float deltaTime)` | 317 | summary> |
| `void StepScene(PhysicsSceneHandle handle, float deltaTime)` | 328 | summary> |
| `void PauseScene(PhysicsSceneHandle handle)` | 337 | summary> |
| `void ResumeScene(PhysicsSceneHandle handle)` | 346 | summary> |
| `void SetSceneSpeed(PhysicsSceneHandle handle, float speed)` | 355 | summary> |
| `void ClearAll()` | 364 | summary> |
| `void Dispose()` | 373 | summary> |

### 源文件 `YamaEngine/Physics/UnityRaycastSystem.cs`

该文件 585 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Physics.RaycastHitEx`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityRaycastSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 光线投射命中结果。包含详细的碰撞信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Point` | 29 | summary>命中点的世界坐标。</summary> |
| `Vector3 Normal` | 32 | summary>命中点处的表面法线。</summary> |
| `float Distance` | 35 | summary>从射线原点到命中点的距离。</summary> |
| `float Fraction` | 38 | summary>沿射线的分数 (0..1)。</summary> |
| `int EntityId` | 41 | summary>被命中碰撞体关联的实体 ID（0 表示无实体）。</summary> |
| `uint BodyId` | 44 | summary>被命中刚体的 Jolt BodyID。</summary> |
| `PhysicsLayer Layer` | 47 | summary>被命中刚体的碰撞层。</summary> |
| `bool HasHit` | 50 | summary>是否命中。</summary> |
| `PhysicsMaterial? Material` | 53 | summary>命中点处的材质（如可用）。</summary> |
| `byte SubShapeId` | 56 | summary>子形状 ID（三角面/子碰撞体索引）。</summary> |
| `override string ToString()` | 58 |  |

#### `YamaEngine.Physics.QueryFilter`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/UnityRaycastSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 光线投射过滤器配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint LayerMask` | 72 | summary>层级掩码：只命中包含在此掩码中的层。</summary> |
| `bool IgnoreTriggers` | 75 | summary>是否忽略触发器（true = 不命中触发器）。</summary> |
| `bool IgnoreDynamic` | 78 | summary>是否忽略动态刚体。默认为 false。</summary> |
| `bool IgnoreStatic` | 81 | summary>是否忽略静态刚体。默认为 false。</summary> |
| `HashSet<uint>? IgnoredBodyIds` | 84 | summary>要忽略的特定 BodyId 集合。</summary> |
| `HashSet<int>? IgnoredEntityIds` | 87 | summary>要忽略的特定 EntityId 集合。</summary> |
| `static QueryFilter Default` | 90 | summary>默认过滤器（命中所有层，包含触发器和所有类型）。</summary> |
| `bool ShouldIgnore(uint bodyId, int entityId, bool isSensor)` | 101 | summary> |

#### `YamaEngine.Physics.RaycastSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityRaycastSystem.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 光线投射系统。提供完整的射线/形状投射查询 API。 / 直接使用 Jolt 原生查询，支持层级过滤和批处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneCollisionFilter? SceneFilter` | 119 | summary>场景间碰撞过滤器引用（可选）。</summary> |
| `int DefaultMaxResults` | 122 | summary>默认单次查询的最大命中结果数。</summary> |
| `RaycastHitEx Raycast(` | 142 | summary> |
| `List<RaycastHitEx> RaycastAll(` | 180 | summary> |
| `bool RaycastAny(` | 220 | summary> |
| `RaycastHitEx SphereCast(` | 239 | summary> |
| `RaycastHitEx BoxCast(` | 294 | summary> |
| `RaycastHitEx CapsuleCast(` | 324 | summary> |
| `RaycastHitEx[] RaycastBatch(` | 359 | summary> |
| `List<int> OverlapSphere(Vector3 center, float radius,` | 382 | summary> |
| `List<int> OverlapBox(Vector3 center, Vector3 halfExtents,` | 413 | summary> |
| `List<int> OverlapCapsule(Vector3 point1, Vector3 point2, float radius,` | 444 | summary> |
| `void DebugDrawRay(Vector3 origin, Vector3 direction, float maxDistance,` | 479 | summary> |
| `void DebugDrawSphereCast(Vector3 origin, float radius, Vector3 direction, float maxDistance,` | 491 | summary> |

### 源文件 `YamaEngine/Physics/UnityRigidbodySystem.cs`

该文件 461 行；下列 5 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Physics.RigidbodySleepMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityRigidbodySystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 刚体睡眠模式。 / /summary>

#### `YamaEngine.Physics.RigidbodyInterpolationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityRigidbodySystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 插值模式。决定刚体位置如何在物理步间插值。 / /summary>

#### `YamaEngine.Physics.CCDMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityRigidbodySystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 连续碰撞检测模式。 / /summary>

#### `YamaEngine.Physics.RigidbodyConstraints`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/UnityRigidbodySystem.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`

#### `YamaEngine.Physics.RigidbodyComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/UnityRigidbodySystem.cs:92`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 刚体组件。封装一个 Jolt 刚体的全部参数和行为。 / 类似 Unity 的 Rigidbody 组件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 111 | summary>关联的实体 ID。</summary> |
| `uint BodyId` | 114 | summary>Jolt BodyID。</summary> |
| `PhysicsWorld World` | 117 | summary>PhysicsWorld 实例。</summary> |
| `bool IsValid` | 120 | summary>刚体是否已创建并有效。</summary> |
| `float Mass` | 127 | summary>质量（kg）。</summary> |
| `Vector3 LinearVelocity` | 134 | summary>线速度。</summary> |
| `Vector3 AngularVelocity` | 141 | summary>角速度。</summary> |
| `float Drag` | 148 | summary>线性阻力（0 = 无阻力）。</summary> |
| `float AngularDrag` | 151 | summary>角阻力（0 = 无阻力）。</summary> |
| `bool UseGravity` | 154 | summary>是否使用重力。</summary> |
| `bool IsKinematic` | 161 | summary>是否为运动学刚体。</summary> |
| `RigidbodyInterpolationMode Interpolation` | 177 | summary>插值模式。</summary> |
| `CCDMode CCD` | 184 | summary>连续碰撞检测模式。</summary> |
| `RigidbodyConstraints Constraints` | 201 | summary>自由度约束。</summary> |
| `Vector3 CenterOfMass` | 208 | summary>质心偏移。</summary> |
| `Vector3 Position` | 215 | summary>当前世界位置。</summary> |
| `Quaternion Rotation` | 218 | summary>当前世界旋转。</summary> |
| `bool IsSleeping` | 221 | summary>是否在睡眠中。</summary> |
| `float Restitution` | 224 | summary>弹性系数。</summary> |
| `float Friction` | 237 | summary>摩擦系数。</summary> |
| `RigidbodySleepMode SleepMode` | 250 | summary>睡眠模式。</summary> |
| `void AddForce(Vector3 force)` | 281 | summary>施加一个力（质心处）。力在下一帧物理步进时生效。</summary> |
| `void AddTorque(Vector3 torque)` | 288 | summary>施加一个扭矩。</summary> |
| `void AddForceAtPosition(Vector3 force, Vector3 position)` | 295 | summary>在指定世界位置施加力（产生力和扭矩）。</summary> |
| `void AddImpulse(Vector3 impulse)` | 310 | summary>施加一个瞬时冲量（质心处）。</summary> |
| `void AddImpulseAtPosition(Vector3 impulse, Vector3 position)` | 317 | summary>在指定世界位置施加冲量（产生冲量和角动量）。</summary> |
| `void AddExplosionForce(float explosionForce, Vector3 explosionPosition,` | 331 | summary> |
| `void WakeUp()` | 361 | summary>唤醒刚体（使其退出睡眠状态）。</summary> |
| `void Sleep()` | 368 | summary>强制刚体进入睡眠状态。</summary> |
| `void SetPositionAndRotation(Vector3 position, Quaternion rotation)` | 379 | summary>设置刚体位置和旋转。</summary> |
| `void MovePosition(Vector3 position)` | 392 | summary>移动刚体到指定位置（运动学体使用 MovePosition 来驱动）。</summary> |
| `Vector3 GetInterpolatedPosition(float t)` | 404 | summary>获取插值后的位置（用于渲染）。</summary> |
| `Quaternion GetInterpolatedRotation(float t)` | 417 | summary>获取插值后的旋转（用于渲染）。</summary> |
| `void Dispose()` | 449 |  |

### 源文件 `YamaEngine/Physics/VehiclePhysics.cs`

该文件 1176 行；下列 18 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Physics.DifferentialType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>差速器类型。</summary>

#### `YamaEngine.Physics.GearboxMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>变速箱换挡模式。</summary>

#### `YamaEngine.Physics.DriveLayout`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>驱动布局。</summary>

#### `YamaEngine.Physics.PacejkaTireModel`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / Pacejka "魔术公式" 轮胎力模型。 / 公式：y(x) = D * sin(C * atan(B * x - E * (B * x - atan(B * x))))

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float B` | 79 | summary>刚度因子 B。</summary> |
| `float C` | 81 | summary>形状因子 C。</summary> |
| `float D` | 83 | summary>峰值因子 D（决定最大力）。</summary> |
| `float E` | 85 | summary>曲率因子 E。</summary> |
| `float LongitudinalFrictionMultiplier` | 88 | summary>纵向滑移率对峰值力的放大（纵向）。</summary> |
| `float LateralFrictionMultiplier` | 90 | summary>侧偏角对峰值力的放大（侧向）。</summary> |
| `static PacejkaTireModel DryAsphalt` | 93 | summary>默认干燥沥青路面参数。</summary> |
| `static PacejkaTireModel WetAsphalt` | 101 | summary>湿滑路面参数。</summary> |
| `static PacejkaTireModel Dirt` | 109 | summary>泥土/越野路面参数。</summary> |
| `readonly float Evaluate(float x)` | 120 | summary> |
| `readonly float ComputeLongitudinalForce(float slipRatio)` | 128 | summary>计算纵向力（归一化，乘以法向力得牛顿）。</summary> |
| `readonly float ComputeLateralForce(float slipAngleRad)` | 135 | summary>计算侧向力（归一化，乘以法向力得牛顿）。</summary> |

#### `YamaEngine.Physics.RaycastSuspension`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 射线悬挂模型。从悬挂起点向下投射射线，命中地面后用弹簧-阻尼公式 / 计算支撑力。相比真实物理车轮，射线悬挂稳定、可控、开销低，是游戏载具主流方案。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTravel = 0.5f` | 152 | summary>悬挂最大行程（米）。</summary> |
| `float SpringStiffness = 35000f` | 155 | summary>弹簧刚度（N/m）。</summary> |
| `float DampingCoefficient = 4500f` | 158 | summary>阻尼系数（N·s/m）。</summary> |
| `float RestLength = 0.3f` | 161 | summary>悬挂静止时长（压缩量，米）。</summary> |
| `Vector3 LocalAnchor = Vector3.Zero` | 164 | summary>射线起点相对载具中心的局部偏移。</summary> |
| `Vector3 LocalRayDir = new(0, -1, 0)` | 167 | summary>射线方向（局部，通常 (0,-1,0)）。</summary> |
| `float Compression` | 171 | summary>当前压缩量（米，0=完全伸展）。</summary> |
| `float CompressionVelocity` | 174 | summary>当前压缩速度（m/s，正=压缩中）。</summary> |
| `bool IsGrounded` | 177 | summary>上一次是否接触地面。</summary> |
| `Vector3 ContactPoint` | 180 | summary>接触点世界坐标。</summary> |
| `Vector3 ContactNormal` | 183 | summary>接触法线（世界坐标）。</summary> |
| `float Simulate(PhysicsWorld world, uint bodyId, Vector3 bodyPos,` | 196 | summary> |

#### `YamaEngine.Physics.WheelComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 车轮组件。每个车轮包含一组悬挂、轮胎模型、转向角/驱动力/制动力， / 并记录与地面的接触状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WheeledVehicleComponent? Vehicle` | 249 | summary>所属载具。</summary> |
| `RaycastSuspension Suspension` | 252 | summary>悬挂。</summary> |
| `PacejkaTireModel TireModel = PacejkaTireModel.DryAsphalt` | 255 | summary>轮胎模型。</summary> |
| `float Radius` | 258 | summary>轮胎半径（米）。</summary> |
| `float Mass` | 261 | summary>轮胎质量（kg，用于转动惯量估算）。</summary> |
| `bool IsSteerable` | 264 | summary>是否受转向控制。</summary> |
| `bool IsPowered` | 267 | summary>是否受驱动力控制。</summary> |
| `bool IsBraked` | 270 | summary>是否受制动控制。</summary> |
| `float SteerAngle` | 273 | summary>当前转向角（度）。</summary> |
| `float AngularVelocity` | 276 | summary>当前角速度（rad/s）。</summary> |
| `float RPM` | 279 | summary>当前转速（RPM，由角速度换算）。</summary> |
| `float SlipRatio` | 282 | summary>本帧纵向滑移率。</summary> |
| `float SlipAngle` | 285 | summary>本帧侧偏角（弧度）。</summary> |
| `float NormalForce` | 288 | summary>本帧接地法向力（N）。</summary> |
| `Vector3 LongitudinalForce` | 291 | summary>本帧纵向力（N，世界方向）。</summary> |
| `Vector3 LateralForce` | 294 | summary>本帧侧向力（N，世界方向）。</summary> |
| `bool IsGrounded` | 297 | summary>是否接地。</summary> |
| `Vector3 ContactPoint` | 300 | summary>接触点。</summary> |
| `Vector3 ContactNormal` | 303 | summary>接触法线。</summary> |
| `float DriveTorque` | 306 | summary>由差速器分配来的驱动力矩（N·m）。</summary> |
| `float BrakeTorque` | 309 | summary>本帧制动力矩（N·m）。</summary> |
| `WheelComponent()` | 314 | summary>构造。</summary> |
| `void Update(Vector3 bodyLinearVel, float dt)` | 325 | summary> |
| `void ApplyForces(PhysicsWorld world, uint bodyId)` | 383 | summary>把车轮力通过接触点施加到载具刚体。</summary> |

#### `YamaEngine.Physics.EngineModel`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:404`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 引擎模型。用扭矩曲线描述发动机在不同转速下输出的扭矩，并维护当前转速。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float IdleRPM = 800f` | 407 | summary>怠速 RPM。</summary> |
| `float MaxRPM = 7000f` | 410 | summary>最大 RPM（红线）。</summary> |
| `float CurrentRPM` | 413 | summary>当前 RPM。</summary> |
| `float Inertia = 0.25f` | 416 | summary>引擎转动惯量（kg·m²）。</summary> |
| `List<(float rpm, float torque)> TorqueCurve = new()` | 419 | summary>扭矩曲线采样点：(RPM, 扭矩 N·m)。</summary> |
| `float Throttle` | 422 | summary>节气门开度 0..1。</summary> |
| `float EngineBrakingTorque = 40f` | 425 | summary>引擎制动（松油门时的阻力扭矩）。</summary> |
| `EngineModel()` | 427 |  |
| `float GetTorqueAtRPM(float rpm)` | 439 | summary>查询某 RPM 下油门全开扭矩（线性插值）。</summary> |
| `float Update(float drivenWheelRPM, float dt)` | 460 | summary>更新引擎转速并输出驱动扭矩。</summary> |

#### `YamaEngine.Physics.Transmission`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:487`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>变速箱（手动 / 自动）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GearboxMode Mode = GearboxMode.Automatic` | 490 | summary>换挡模式。</summary> |
| `float[] GearRatios =` | 493 | summary>各挡齿比（含倒挡，倒挡放最前为负值）。</summary> |
| `float FinalDrive = 3.7f` | 496 | summary>主减速比。</summary> |
| `int CurrentGear = 2` | 499 | summary>当前挡位索引（0=倒挡，1=空挡，2+=前进挡）。</summary> |
| `float ShiftTime = 0.2f` | 502 | summary>换挡延迟（秒）。</summary> |
| `float UpshiftRPM = 6000f` | 505 | summary>自动升挡 RPM 阈值。</summary> |
| `float DownshiftRPM = 2000f` | 508 | summary>自动降挡 RPM 阈值。</summary> |
| `float ShiftTimer` | 511 | summary>换挡计时器（>0 表示正在换挡，输出扭矩为 0）。</summary> |
| `float CurrentRatio` | 514 | summary>当前总齿比（挡位 × 主减速）。</summary> |
| `bool IsShifting` | 517 | summary>是否处于换挡中。</summary> |
| `void ShiftUp()` | 519 |  |
| `void ShiftDown()` | 528 |  |
| `void UpdateAuto(float engineRPM, float throttle, float dt)` | 538 | summary>推进自动换挡逻辑。</summary> |
| `float GetOutputTorque(float engineTorque)` | 563 | summary>把引擎扭矩转换为变速箱输出扭矩。</summary> |

#### `YamaEngine.Physics.Differential`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>差速器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DifferentialType Type = DifferentialType.Open` | 573 |  |
| `float LimitedSlipPreload = 50f` | 576 | summary>限滑差速器预载力（N·m）。</summary> |
| `float LimitedSlipFactor = 0.5f` | 579 | summary>限滑系数（0=开式，1=锁止）。</summary> |
| `void Distribute(float inputTorque, WheelComponent left, WheelComponent right)` | 584 | summary> |

#### `YamaEngine.Physics.SteeringSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:626`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>转向系统（阿克曼转向几何）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxSteerAngle = 35f` | 629 | summary>最大转向角（度）。</summary> |
| `float Input` | 632 | summary>转向输入 -1..1。</summary> |
| `float FrontAxleDistance = 1.3f` | 635 | summary>前轴距（米）。</summary> |
| `float RearAxleDistance = 1.5f` | 638 | summary>后轴距（米）。</summary> |
| `float TrackWidth = 1.6f` | 641 | summary>轮距（米）。</summary> |
| `float LeftWheelAngle` | 644 | summary>当前左轮转向角（度）。</summary> |
| `float RightWheelAngle` | 647 | summary>当前右轮转向角（度）。</summary> |
| `float BaseSteerAngle` | 650 | summary>基础转向角（度）。</summary> |
| `void Update()` | 653 | summary>更新阿克曼转向：内外轮转向角不同。</summary> |

#### `YamaEngine.Physics.BrakeSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:686`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>制动系统（ABS / TCS / ESP）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxBrakeTorque = 2500f` | 689 | summary>最大制动力矩（N·m，每轮）。</summary> |
| `float HandbrakeTorque = 3000f` | 692 | summary>手刹最大制动力矩（仅后轮）。</summary> |
| `bool EnableABS = true` | 695 | summary>是否启用 ABS（防抱死）。</summary> |
| `bool EnableTCS = true` | 698 | summary>是否启用 TCS（牵引力控制）。</summary> |
| `bool EnableESP = true` | 701 | summary>是否启用 ESP（车身电子稳定）。</summary> |
| `float BrakeInput` | 704 | summary>制动输入 0..1。</summary> |
| `float HandbrakeInput` | 707 | summary>手刹输入 0..1。</summary> |
| `void Apply(WheelComponent wheel, float slipRatio, float dt, bool isRear)` | 714 | summary>为每个车轮计算制动力矩，并应用 ABS/TCS/ESP 修正。</summary> |
| `void ApplyESP(float yawRate, float targetYawRate, SteeringSystem steering)` | 745 | summary>ESP：根据车身横摆角速度修正转向与制动（简化版）。</summary> |

#### `YamaEngine.Physics.VehicleAerodynamics`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:755`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>载具空气动力学。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AirDensity = 1.225f` | 758 | summary>空气密度（kg/m³）。</summary> |
| `float FrontalArea = 2.2f` | 761 | summary>迎风面积（m²）。</summary> |
| `float DragCoefficient = 0.32f` | 764 | summary>空气阻力系数 Cd。</summary> |
| `float LiftCoefficient = -0.1f` | 767 | summary>下压力系数 Cl（负值产生下压力）。</summary> |
| `(Vector3 drag, float downforce) Compute(Vector3 velocity, Vector3 up)` | 770 | summary>计算空气阻力与下压力，返回 (阻力向量, 下压力大小)。</summary> |

#### `YamaEngine.Physics.IVehicleExtension`

- 类别：`public interface`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:793`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 轮式载具扩展接口。用于在 WheeledVehicleComponent 之外叠加特殊载具行为 / （摩托车倾倒稳定、坦克履带、飞行载具升力等）。

#### `YamaEngine.Physics.MotorcycleExtension`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:803`
- 继承/泛型尾缀：`: IVehicleExtension`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>摩托车扩展：低速倾倒稳定 + 压弯倾斜。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 805 |  |
| `float LeanSensitivity = 0.5f` | 807 | summary>压弯倾斜灵敏度。</summary> |
| `float StabilizeTorque = 500f` | 809 | summary>低速扶正力（防止倾倒）。</summary> |
| `void Update(WheeledVehicleComponent vehicle, float dt)` | 811 |  |

#### `YamaEngine.Physics.TankExtension`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:832`
- 继承/泛型尾缀：`: IVehicleExtension`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>坦克扩展：履带式差速转向（一侧制动实现原地转向）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 834 |  |
| `float SkidSteerStrength = 2f` | 836 | summary>左右履带速度差转向强度。</summary> |
| `void Update(WheeledVehicleComponent vehicle, float dt)` | 838 |  |

#### `YamaEngine.Physics.FlyingVehicleExtension`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:855`
- 继承/泛型尾缀：`: IVehicleExtension`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>飞行载具扩展：升力面 + 推力矢量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 857 |  |
| `float WingArea = 16f` | 858 |  |
| `float LiftCoefficient = 0.4f` | 859 |  |
| `Vector3 Thrust = Vector3.Zero; // 由输入设置` | 860 |  |
| `void Update(WheeledVehicleComponent vehicle, float dt)` | 862 |  |

#### `YamaEngine.Physics.WheeledVehicleComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:881`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 轮式载具主组件。聚合车轮、引擎、变速箱、差速器、转向、制动、空气动力学， / 并负责与 PhysicsWorld 交互（创建刚体、施加力）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsWorld? PhysicsWorld` | 884 | summary>关联的物理世界。</summary> |
| `uint BodyId` | 887 | summary>载具刚体 ID（由 PhysicsWorld 分配）。</summary> |
| `int EntityId` | 890 | summary>实体 ID。</summary> |
| `DriveLayout Layout = DriveLayout.AllWheelDrive` | 893 | summary>驱动布局。</summary> |
| `List<WheelComponent> Wheels` | 896 | summary>车轮列表。</summary> |
| `EngineModel Engine` | 899 | summary>引擎。</summary> |
| `Transmission Gearbox` | 902 | summary>变速箱。</summary> |
| `Differential Differential` | 905 | summary>差速器（前后各一，简化为单一）。</summary> |
| `SteeringSystem Steering` | 908 | summary>转向系统。</summary> |
| `BrakeSystem Brakes` | 911 | summary>制动系统。</summary> |
| `VehicleAerodynamics Aero` | 914 | summary>空气动力学。</summary> |
| `List<IVehicleExtension> Extensions` | 917 | summary>扩展列表（摩托车 / 坦克 / 飞行）。</summary> |
| `float Mass = 1200f` | 920 | summary>载具质量（kg）。</summary> |
| `Vector3 HalfExtents = new(1f, 0.6f, 2.2f)` | 923 | summary>载具碰撞盒半尺寸。</summary> |
| `Vector3 CenterOfMassOffset = new(0, -0.3f, 0)` | 926 | summary>质心局部偏移（降低重心提升稳定性）。</summary> |
| `Vector3 BodyPosition` | 930 | summary>当前世界位置。</summary> |
| `Quaternion BodyRotation` | 933 | summary>当前世界朝向。</summary> |
| `Vector3 LinearVelocity` | 936 | summary>当前线速度。</summary> |
| `Vector3 AngularVelocity` | 939 | summary>当前角速度。</summary> |
| `float SpeedKmh` | 942 | summary>当前车速（km/h）。</summary> |
| `void Spawn(PhysicsWorld world, Vector3 position, Quaternion rotation)` | 947 | summary> |
| `void Destroy()` | 957 | summary>销毁载具刚体。</summary> |
| `void Update(float dt)` | 967 | summary>每帧更新载具物理。</summary> |
| `WheelComponent AddWheel(Vector3 localAnchor, bool steerable, bool braked)` | 1116 | summary>添加一个车轮。</summary> |

#### `YamaEngine.Physics.VehicleSimulationSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysics.cs:1138`
- 继承/泛型尾缀：`: ECS.ISystem`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 载具模拟系统。集中更新所有注册的 WheeledVehicleComponent。 / 对接 ECS：可从实体查询载具组件引用并集中 tick。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1143 |  |
| `VehicleSimulationSystem(PhysicsWorld world)` | 1145 |  |
| `void Register(WheeledVehicleComponent vehicle)` | 1151 | summary>注册载具。</summary> |
| `bool Unregister(WheeledVehicleComponent vehicle)` | 1154 | summary>注销载具。</summary> |
| `void Update(float dt, ECS.EntityComponentSystem ecs)` | 1156 |  |

### 源文件 `YamaEngine/Physics/VehiclePhysicsSystem.cs`

该文件 506 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.Wheel`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>车轮数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPosition;       // 车辆局部系下的位置` | 31 |  |
| `float Radius` | 32 |  |
| `float SuspensionRestLength;  // 悬挂静止长度` | 33 |  |
| `float SuspensionStiffness;   // 弹簧刚度` | 34 |  |
| `SuspensionDamping SuspensionDamping;           // 阻尼系数` | 35 |  |
| `float MaxSuspensionLength;   // 悬挂最大拉伸` | 36 |  |
| `float MaxSuspensionCompression` | 37 |  |
| `float FrictionSlip;          // 侧滑摩擦` | 38 |  |
| `float RollFriction;          // 滚动摩擦` | 39 |  |
| `bool IsFrontWheel;           // 前轮(转向用)` | 40 |  |
| `bool IsDrivenWheel;          // 驱动轮(引擎扭矩传到这)` | 41 |  |
| `bool IsBrakeWheel;           // 刹车轮` | 42 |  |
| `float SteerAngle;            // 当前转向角(弧度)` | 43 |  |
| `float RotationAngle;         // 当前旋转角(视觉效果)` | 44 |  |
| `float EngineTorque;          // 当前引擎施加的扭矩` | 45 |  |
| `float BrakeTorque;           // 当前刹车扭矩` | 46 |  |
| `bool IsInContact;            // 是否接触地面` | 47 |  |
| `Vector3 ContactPoint;        // 接触点(世界系)` | 48 |  |
| `Vector3 ContactNormal;       // 接触法线` | 49 |  |
| `float SuspensionForce;       // 当前悬挂力` | 50 |  |
| `float SuspensionLength;      // 当前悬挂长度` | 51 |  |
| `float WheelSkidInfo;         // 0~1，1表示完全抓地，0表示完全打滑` | 52 |  |
| `Vector3 WheelForwardDir;     // 当前轮子前向(世界系)` | 53 |  |
| `Vector3 WheelRightDir;       // 当前轮子右向(世界系)` | 54 |  |
| `float ForwardSpeed;          // 沿前向的速度` | 55 |  |
| `float SideSpeed;             // 沿侧向的速度(侧滑)` | 56 |  |
| `float AngularVelocity;       // 轮子自转角速度` | 57 |  |

#### `YamaEngine.Physics.SuspensionDamping`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>悬挂阻尼参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Compression;   // 压缩阻尼` | 63 |  |
| `float Relaxation;    // 回弹阻尼` | 64 |  |

#### `YamaEngine.Physics.Engine`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>引擎数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTorque = 500f;      // 最大扭矩(N·m)` | 70 |  |
| `float MaxRpm = 7000f;        // 最大转速` | 71 |  |
| `float IdleRpm = 800f;        // 怠速` | 72 |  |
| `float CurrentRpm = 800f` | 73 |  |
| `float Throttle;              // 油门 0~1` | 74 |  |
| `float BrakeInput;            // 刹车 0~1` | 75 |  |
| `float CurrentTorque` | 76 |  |
| `Func<float, float> TorqueCurve = rpm` | 79 |  |
| `void Update(float dt, float wheelAngularVel, int drivenWheelCount)` | 81 |  |

#### `YamaEngine.Physics.Drivetrain`

- 类别：`public class`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>传动系。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] GearRatios =` | 94 |  |
| `float ReverseRatio = 3.0f` | 95 |  |
| `float FinalDriveRatio = 3.7f;     // 主减速比` | 96 |  |
| `int CurrentGear = 1;              // 0=倒挡 1~6=前进` | 97 |  |
| `bool IsAutomatic = true` | 98 |  |
| `float AutoUpshiftRpm = 5500f` | 99 |  |
| `float AutoDownshiftRpm = 1500f` | 100 |  |
| `float GetCurrentRatio()` | 102 |  |
| `float GetTotalRatio()` | 110 |  |
| `void ShiftUp()` | 112 |  |
| `void ShiftDown()` | 117 |  |
| `void UpdateAutomatic(float rpm)` | 122 |  |

#### `YamaEngine.Physics.VehiclePhysicsSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BodyHandle ChassisBody` | 139 |  |
| `PhysicsWorldV2? World` | 140 |  |
| `readonly List<Wheel> Wheels = new(4)` | 141 |  |
| `readonly Engine EngineData = new()` | 142 |  |
| `readonly Drivetrain DrivetrainData = new()` | 143 |  |
| `float SteeringInput;     // -1(左) ~ 1(右)` | 146 |  |
| `float ThrottleInput;     // 0 ~ 1` | 147 |  |
| `float BrakeInput;        // 0 ~ 1` | 148 |  |
| `float HandbrakeInput;    // 0 ~ 1` | 149 |  |
| `bool ReverseGear` | 150 |  |
| `float MaxSteerAngle = 0.5f;       // 最大转向角(弧度，约30度)` | 153 |  |
| `float SteerSpeed = 3f;            // 转向回正速度` | 154 |  |
| `float DownForce = 0f;             // 空气下压力系数` | 155 |  |
| `float RollBar = 0.1f;             // 防倾杆系数` | 156 |  |
| `float CenterOfMassOffset = 0f;    // 质心降低偏移(防翻车)` | 157 |  |
| `bool IsAlive = true` | 159 |  |
| `float SpeedKmh` | 160 |  |
| `VehiclePhysicsSystem(PhysicsWorldV2 world, BodyHandle chassis)` | 167 |  |
| `void AddWheel(Vector3 localPos, float radius, bool isFront, bool isDriven, bool isBrake)` | 174 | summary>添加一个车轮。</summary> |
| `void SetupDefaultCar(Vector3 chassisHalfExtents)` | 198 | summary>配置默认的小汽车(4轮)。</summary> |
| `void Update(float dt)` | 215 |  |
| `void SetSteering(float steer)` | 413 | summary>设置转向(-1左, 0中, 1右)。</summary> |
| `void SetThrottle(float throttle)` | 416 | summary>设置油门(0~1)。</summary> |
| `void SetBrake(float brake)` | 419 | summary>设置刹车(0~1)。</summary> |
| `void SetHandbrake(float hb)` | 422 | summary>手刹(0~1)。</summary> |
| `void SetReverse(bool reverse)` | 425 | summary>挂倒挡。</summary> |
| `void ShiftUp()` | 433 | summary>手动换挡。</summary> |
| `void ShiftDown()` | 434 |  |
| `Vector3 GetChassisPosition()` | 440 |  |
| `Quaternion GetChassisOrientation()` | 446 |  |
| `Vector3 GetChassisVelocity()` | 452 |  |
| `int GetGear()` | 458 |  |
| `float GetRpm()` | 459 |  |
| `float GetSpeedKmh()` | 460 |  |
| `IEnumerable<(Vector3 pos, float rotationAngle, float steerAngle, bool inContact, float skid)> GetWheelRenderData()` | 463 | summary>获取所有车轮的渲染数据。</summary> |

#### `YamaEngine.Physics.SpanRefExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:480`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 给Span加AsSpanRef扩展方法(实际.NET里Span<T>不支持foreach ref，这里给个工具)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SpanRef<T> AsSpanRef<T>(this List<T> list) where T : struct` | 482 |  |

#### `YamaEngine.Physics.SpanRef`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:489`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>支持foreach ref的Span包装。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpanRef(List<T> list)` | 492 |  |
| `int Length` | 493 |  |
| `ref T this[int i]` | 494 |  |
| `Enumerator GetEnumerator()` | 495 |  |

#### `YamaEngine.Physics.Enumerator`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/Physics/VehiclePhysicsSystem.cs:497`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Enumerator(SpanRef<T> span)` | 501 |  |
| `ref T Current` | 502 |  |
| `bool MoveNext()` | 503 |  |

### 源文件 `YamaEngine/Physics/WindFieldSystem.cs`

该文件 1124 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Physics.WindZoneType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>风区类型。</summary>

#### `YamaEngine.Physics.WindFalloffMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>风区形状。</summary>

#### `YamaEngine.Physics.WindZone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 风区。定义一个区域内的风。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 72 |  |
| `string Name = ""` | 73 |  |
| `WindZoneType Type` | 74 |  |
| `Vector3 Position` | 75 |  |
| `Vector3 Direction = Vector3.UnitX` | 76 |  |
| `float Strength;          // 基础强度` | 77 |  |
| `float Radius;            // 球形半径` | 78 |  |
| `Vector3 BoxSize;         // 盒形尺寸` | 79 |  |
| `float FanAngle = 0.5f;   // 锥角(弧度)` | 80 |  |
| `float FanRange = 10f;    // 锥距离` | 81 |  |
| `WindFalloffMode Falloff = WindFalloffMode.Linear` | 82 |  |
| `float Turbulence = 0.2f; // 湍流强度(0~1)` | 83 |  |
| `float TurbulenceFrequency = 0.5f` | 84 |  |
| `float PulseDuration;     // 脉冲持续时间` | 85 |  |
| `float PulseTimer;        // 脉冲剩余时间` | 86 |  |
| `float PulseStrength;     // 脉冲强度` | 87 |  |
| `bool IsEnabled = true` | 88 |  |
| `float Priority;          // 优先级(多个风区叠加时用)` | 89 |  |
| `VortexConfig? VortexConfig` | 90 |  |
| `bool Contains(Vector3 point)` | 93 | summary>检查点是否在风区内。</summary> |
| `float GetFalloff(Vector3 point)` | 124 | summary>获取某点的风强度系数(0~1，含衰减)。</summary> |
| `Vector3 GetWindVector(Vector3 point, float time)` | 167 | summary>获取某点的风速向量(不含湍流)。</summary> |
| `void Update(float dt)` | 257 | summary>更新脉冲计时器。</summary> |
| `void TriggerPulse(float strength, float duration)` | 267 | summary>触发脉冲。</summary> |

#### `YamaEngine.Physics.VortexConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>旋风配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Height;            // 旋风高度` | 278 |  |
| `float RotationDirection; // 旋转方向: 1=逆时针, -1=顺时针` | 279 |  |
| `float InwardForce;       // 向心力` | 280 |  |
| `float UpwardForce;       // 向上力` | 281 |  |

#### `YamaEngine.Physics.WindAffectedBody`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:287`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 受风物体。需要风场影响的物体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId` | 289 |  |
| `float Mass` | 290 |  |
| `float DragCoefficient;   // 风阻系数` | 291 |  |
| `float FrontalArea;       // 迎风面积` | 292 |  |
| `float WindMultiplier;    // 风力倍率(轻物体>1, 重物体<1)` | 293 |  |
| `bool UseAABBProjection;  // 用AABB算迎风面` | 294 |  |
| `Vector3 AABBHalfExtents` | 295 |  |
| `WindAffectedShapeType ShapeType` | 296 |  |
| `float SphereRadius` | 297 |  |
| `Vector3 BoxHalfExtents` | 298 |  |
| `float CapsuleRadius` | 299 |  |
| `float CapsuleHeight` | 300 |  |
| `Vector3 LastWindForce` | 301 |  |
| `float LastWindSpeed` | 302 |  |
| `bool IsWindSensitive;    // 是否对风敏感(轻物体)` | 303 |  |

#### `YamaEngine.Physics.WindAffectedShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:307`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>受风物体形状类型。</summary>

#### `YamaEngine.Physics.GlobalWindConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:319`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 全局风配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BaseWind;            // 基础风向` | 321 |  |
| `float BaseStrength;          // 基础强度` | 322 |  |
| `float Turbulence;            // 全局湍流(0~1)` | 323 |  |
| `float GustFrequency;         // 阵风频率` | 324 |  |
| `float GustStrength;          // 阵风强度` | 325 |  |
| `float GustDuration;          // 阵风持续时间` | 326 |  |
| `float HeightFalloff;         // 高度衰减(越高风越大，地面风小)` | 327 |  |
| `float MinHeight` | 328 |  |
| `float MaxHeight` | 329 |  |
| `float WindNoiseScale;        // 噪声尺度` | 330 |  |
| `float WindNoiseSpeed;        // 噪声变化速度` | 331 |  |
| `static GlobalWindConfig Default` | 333 |  |

#### `YamaEngine.Physics.WindFieldSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:352`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary> / 风场系统。管理所有风区和受风物体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<WindZone> WindZones` | 368 |  |
| `GlobalWindConfig GlobalConfig` | 369 |  |
| `int BodyCount` | 374 |  |
| `int ActiveZoneCount` | 375 |  |
| `float Time` | 376 |  |
| `float TotalForceApplied` | 377 |  |
| `Vector3 CurrentGlobalWind` | 378 |  |
| `WindFieldSystem()` | 380 |  |
| `WindZone AddDirectionalWind(Vector3 direction, float strength, float turbulence = 0.2f)` | 395 | summary>添加全局方向风。</summary> |
| `WindZone AddSphericalWind(Vector3 center, float radius, Vector3 direction, float strength,` | 412 | summary>添加球形风区。</summary> |
| `WindZone AddBoxWind(Vector3 center, Vector3 size, Vector3 direction, float strength,` | 432 | summary>添加盒形风区。</summary> |
| `WindZone AddVortex(Vector3 center, float radius, float strength, float height,` | 451 | summary>添加旋风。</summary> |
| `WindZone AddFan(Vector3 position, Vector3 direction, float range, float angle,` | 475 | summary>添加风扇。</summary> |
| `WindZone AddPulseWind(Vector3 center, float radius, Vector3 direction,` | 495 | summary>添加脉冲风(爆炸性气流)。</summary> |
| `bool RemoveWindZone(int zoneId)` | 516 | summary>移除风区。</summary> |
| `WindZone? GetWindZone(int zoneId)` | 525 | summary>获取风区。</summary> |
| `void ClearWindZones()` | 531 | summary>清除所有风区。</summary> |
| `void RegisterBody(WindAffectedBody body)` | 541 | summary>注册受风物体。</summary> |
| `void RegisterBody(int bodyId, float mass, float dragCoef, float frontalArea,` | 547 | summary>简化注册。</summary> |
| `bool UnregisterBody(int bodyId)` | 563 | summary>移除物体。</summary> |
| `WindAffectedBody? GetBody(int bodyId)` | 569 | summary>获取物体。</summary> |
| `void Update(float dt, Func<int, (Vector3 pos, Quaternion rot, Vector3 vel)> getState,` | 581 | summary> |
| `Vector3 ComputeWindAt(Vector3 point, float time)` | 666 | summary>计算某点的总风速(全局+所有风区)。</summary> |
| `Vector3 GetWindAt(Vector3 point)` | 772 | summary>获取某点的风速。</summary> |
| `float GetWindSpeedAt(Vector3 point)` | 778 | summary>获取某点的风速强度。</summary> |
| `Vector3 GetWindDirectionAt(Vector3 point)` | 784 | summary>获取某点的风向(归一化)。</summary> |
| `void TriggerPulse(int zoneId, float strength, float duration)` | 791 | summary>触发某风区的脉冲。</summary> |
| `void SetGlobalWind(Vector3 direction, float strength)` | 801 | summary>设置全局风。</summary> |
| `void ApplyPresetCalmBreeze()` | 812 | summary>应用预设: 晴天微风。</summary> |
| `void ApplyPresetStrongWind()` | 828 | summary>应用预设: 强风。</summary> |
| `void ApplyPresetStorm()` | 844 | summary>应用预设: 暴风雨。</summary> |
| `void ApplyPresetTornado(Vector3 center, float radius = 15f)` | 860 | summary>应用预设: 龙卷风。</summary> |
| `void GetStats(out int zoneCount, out int bodyCount, out float totalForce,` | 874 |  |
| `void CollectVisualizationData(List<WindVisualizationData> output, Vector3 sampleCenter,` | 885 | summary>收集可视化数据。</summary> |
| `void Dispose()` | 916 |  |

#### `YamaEngine.Physics.WindVisualizationData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:926`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>风可视化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 928 |  |
| `Vector3 WindVector` | 929 |  |
| `float Strength` | 930 |  |

#### `YamaEngine.Physics.VegetationWindData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:939`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>植被风影响数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 941 |  |
| `float Stiffness;     // 刚度(越硬越不动)` | 942 |  |
| `float PhaseOffset;   // 相位偏移(让每棵树不同步)` | 943 |  |
| `float MaxBend;       // 最大弯曲角度` | 944 |  |
| `Vector3 CurrentBend` | 945 |  |

#### `YamaEngine.Physics.VegetationWindSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:949`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>植被风系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VegetationWindSystem(WindFieldSystem wind)` | 955 |  |
| `void AddVegetation(Vector3 position, float stiffness, float phaseOffset, float maxBend)` | 960 |  |
| `void Clear()` | 972 |  |
| `void Update(float dt)` | 977 |  |
| `IReadOnlyList<VegetationWindData> Vegetation` | 1002 |  |

#### `YamaEngine.Physics.FlagPhysics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Physics/WindFieldSystem.cs:1011`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Physics`
- 源码注释摘要：summary>简化旗帜物理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 1022 |  |
| `int Height` | 1023 |  |
| `Vector3[] Points` | 1024 |  |
| `FlagPhysics(int width, int height, Vector3 startPos, Vector3 flagDir, Vector3 upDir,` | 1026 |  |
| `void Update(float dt)` | 1051 |  |
| `void SetPinned(int x, int y, bool pinned)` | 1118 | summary>设置固定点。</summary> |

