# API 参考 · Reality

> 源码目录 `Reality` 下 45 个 C# 文件、80 个类型声明、688 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 45 |
| 类型声明 | 80 |
| 公开/受保护成员 | 688 |
| 带 XML/行注释的类型 | 67 |
| 源码行数（含注释与空行） | 7967 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Reality` — 80 个类型

## 类型与成员

### 源文件 `YamaEngine/Reality/ConservationLedger.cs`

该文件 98 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.ConservationLedger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/ConservationLedger.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 质量·元素·能量·动量四本账。任何物理事件都必须显式记账； / ClosedResidual() 返回四本账中的最大失衡，用于逐项核算而非画面拟真。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double MassStored` | 20 |  |
| `double EnergyStored` | 21 |  |
| `RVec3 MomentumStored` | 22 |  |
| `void Supply(double mass, string element, double energy, RVec3 momentum)` | 24 |  |
| `void Sink(double mass, string element, double energy, RVec3 momentum)` | 32 |  |
| `void React(string from, string to, double mass, double energyDelta, RVec3 momentumDelta)` | 41 | summary>封闭系统内的化学反应：质量与元素总量不变，只在元素间转移，并记账能量。</summary> |
| `void BoundaryWork(double energy, RVec3 momentum)` | 52 | summary>外界对系统做功/传热（开放边界，必须显式调用，不能隐式产生能量）。</summary> |
| `double ReactionHeat` | 63 | summary>内部反应累计热（净能量不变，仅用于诊断输出）。</summary> |
| `double ElementSum()` | 72 |  |
| `double ClosedResidual()` | 86 | summary> |
| `bool IsBalanced(double tol = 1e-6)` | 96 |  |

### 源文件 `YamaEngine/Reality/ContactFriction.cs`

该文件 54 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.ContactFriction`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/ContactFriction.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 碰撞冲量求解：法向用恢复系数，切向用库仑摩擦锥投影。 / 与 XPBD 的位置修正互补——它给的是「碰撞瞬间的速度级冲量」，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float NormalImpulse(RVec3 relativeVelocity, RVec3 normal,` | 12 | summary>法向冲量标量：j_n = -(1+e)(v_rel·n)/effMass。</summary> |
| `static RVec3 TangentImpulse(RVec3 relativeVelocity, RVec3 normal,` | 24 | summary> |
| `static RVec3 ApplyImpulse(RVec3 relativeVelocity, RVec3 normal,` | 42 | summary>把冲量施加为速度变化（返回新的相对速度，便于串行验证）。</summary> |
| `static bool InsideCone(RVec3 tangentImpulse, float normalImpulse, float mu)` | 51 | summary>库仑锥判定：切向冲量模长是否超过 μ·\|j_n\|。</summary> |

### 源文件 `YamaEngine/Reality/ContinuousCollision.cs`

该文件 49 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.ContinuousCollision`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/ContinuousCollision.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 连续碰撞检测（CCD）：求最早接触时间 TOI，防止高速物体一帧穿过薄壁。 / 离散检测只在帧末判断重叠，是「子弹穿纸」类 bug 的根源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float SweptSpherePlane(RVec3 p0, RVec3 velocity, float radius,` | 12 | summary>运动球 vs 无限平面 planeNormal·x = planeD（法向单位，指向球运动来的外侧）。</summary> |
| `static float SweptSphereSphere(RVec3 p0, RVec3 v0, float r0,` | 27 | summary>两个运动球（相对运动化为射线 vs 静态球）。</summary> |
| `static float TimeOfImpactClamped(float toi, float dt)` | 46 | summary>按 TOI 把一次位移拆成「碰撞前 + 碰撞后」，用于子步推进。</summary> |

### 源文件 `YamaEngine/Reality/EquationOfState.cs`

该文件 61 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.EquationOfState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/EquationOfState.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 弱可压缩流体的 Tait 状态方程与表面张力。 / PBF 强制 ρ≈ρ0 是「不可压缩」极限；真实流体仍有有限声速与可压缩激波，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RestDensity` | 11 |  |
| `float SoundSpeed` | 12 |  |
| `float Gamma` | 13 |  |
| `float B` | 14 |  |
| `EquationOfState(float restDensity, float soundSpeed, float gamma)` | 16 |  |
| `float Pressure(float density)` | 24 |  |
| `float LocalSoundSpeed(float density)` | 31 | summary>局部声速 c² = dp/dρ = γB/ρ0 · (ρ/ρ0)^(γ−1)。</summary> |
| `static float CohesionFactor(float r, float h, float sigma)` | 43 | summary> |
| `static RVec3 CohesionForce(RVec3 fromI, RVec3 toJ, float h, float sigma, float mass)` | 52 |  |

### 源文件 `YamaEngine/Reality/FractureModel.cs`

该文件 65 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.FractureModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/FractureModel.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 断裂判据：线弹性断裂力学的能量释放率 G = sigma^2 * pi * a / E， / 配合 Miner 疲劳累积 D += (sigma/uts)^m * cycles。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FractureModel(float toughness, float exponent, ConservationLedger ledger)` | 19 |  |
| `int Count` | 26 |  |
| `float[] Fatigue` | 27 |  |
| `bool IsBroken(int i)` | 28 |  |
| `void Initialize(int n, float initialCrack)` | 30 |  |
| `void Accumulate(int i, float stress, float ultimateTensile, float cycles)` | 38 |  |
| `float Evaluate(int i, float stress, float youngModulus, float area)` | 47 | summary>返回本步断裂释放的能量（非负）；未断裂返回 0。</summary> |
| `float EnergyReleaseRate(int i, float stress, float youngModulus)` | 59 |  |

### 源文件 `YamaEngine/Reality/NativeKernel.cs`

该文件 235 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.NativeKernel`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/NativeKernel.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 可选 Rust 数值内核桥接。设计要点： / 1. 不用静态平台调用特性（避免 SYSLIB1054 与 -warnaserror 冲突）；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsAvailable` | 63 |  |
| `static bool IsCsrAvailable` | 64 |  |
| `static bool IsCovarianceAvailable` | 65 |  |
| `static bool HasHandle` | 66 |  |
| `static void DensityPass(float[] positions, float[] densities, int n,` | 69 | summary>密度遍历：有原生库则走 C ABI，否则走逐位可复现的 C# 标量实现。</summary> |
| `static void ScalarDensityPass(float[] positions, float[] densities, int n,` | 92 | summary>C# fallback：与 Rust 内核同一公式、同一遍历顺序，结果逐位一致。</summary> |
| `static (int[] offsets, int[] indices) BuildNeighborCsr(` | 118 | summary>由空间哈希构建 CSR 邻域（offsets 长度 n+1，indices 按 j 升序）。</summary> |
| `static void DensityPassCsr(float[] positions, int[] offsets, int[] indices,` | 139 | summary> |
| `static void ScalarDensityPassCsr(float[] positions, int[] offsets, int[] indices,` | 168 | summary>C# 同构 CSR 实现，与 Rust yr_density_pass_csr 公式/顺序一致，逐位可比对。</summary> |
| `static void CovarianceAccum(float[] p, float[] q, float[] out9, int n)` | 200 | summary> |
| `static void ScalarCovarianceAccum(float[] p, float[] q, float[] out9, int n)` | 221 | summary>C# 同构实现，与 Rust yr_covariance_accum 公式/累加顺序一致。</summary> |

### 源文件 `YamaEngine/Reality/PbfFluid.cs`

该文件 179 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.PbfFluid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/PbfFluid.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / Position-Based Fluids：以密度约束强制不可压缩性（相对旧格点扩散是本质升级）。 / 预测 → 邻域 → ρ/λ → 含人工压力的 Δp → 位置修正 → XSPH 粘性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RestDensity` | 23 |  |
| `float ParticleMass` | 24 |  |
| `float SmoothingLength` | 25 |  |
| `float Epsilon` | 26 |  |
| `float ArtificialPressureK` | 27 |  |
| `float XsphViscosity` | 28 |  |
| `float[] Density` | 29 |  |
| `void Step(float[] px, float[] py, float[] pz,` | 31 |  |
| `float MaxDensityError()` | 168 |  |

### 源文件 `YamaEngine/Reality/RealityMath.cs`

该文件 62 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.RVec3`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/RealityMath.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>轻量三维向量（结构体，无 GC，便于 SoA 与原生内核共享布局）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float X, Y, Z` | 7 |  |
| `RVec3(float x, float y, float z)` | 8 |  |
| `static RVec3 Zero` | 9 |  |
| `static RVec3 operator +(RVec3 a, RVec3 b)` | 10 |  |
| `static RVec3 operator -(RVec3 a, RVec3 b)` | 11 |  |
| `static RVec3 operator *(RVec3 a, float s)` | 12 |  |
| `static RVec3 operator *(float s, RVec3 a)` | 13 |  |
| `static RVec3 operator -(RVec3 a)` | 14 |  |
| `float Dot(RVec3 b)` | 15 |  |
| `RVec3 Cross(RVec3 b)` | 16 |  |
| `float LengthSq()` | 18 |  |
| `float Length()` | 19 |  |
| `RVec3 Normalized()` | 20 |  |

#### `YamaEngine.Reality.RealityKernels`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/RealityMath.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>SPH 核函数与数值工具。系数均为 3D 标准归一化系数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Poly6Coef(float h)` | 31 | summary>Poly6 核 3D: 315/(64*pi*h^9) * (h^2-r^2)^3, r&lt;h。</summary> |
| `static float SpikyGradCoef(float h)` | 38 | summary>Spiky 梯度系数 3D: -45/(pi*h^6)。</summary> |
| `static float Poly6(float r2, float h, float coef)` | 44 |  |
| `static float SpikyGradFactor(float r, float h, float coef)` | 52 | summary>返回 Spiky 梯度系数乘以 (h-r)^2 / r，再乘方向向量即为梯度。</summary> |
| `static float Clamp(float v, float lo, float hi)` | 59 |  |
| `static float Clamp01(float v)` | 60 |  |

### 源文件 `YamaEngine/Reality/RealityPhysicsWorld.cs`

该文件 119 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.RealityPhysicsWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/RealityPhysicsWorld.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 统一编排：固定步 → 热/化学 → 强度退化与断裂 → XPBD 刚柔体 → PBF 流体 / → 守恒账本校验 → 确定性快照。所有子系统共享一个账本，任何能量/质量

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RealityPhysicsWorld()` | 20 |  |
| `ConservationLedger Ledger` | 26 |  |
| `XpbdSolver Xpbd` | 27 |  |
| `PbfFluid Fluid` | 28 |  |
| `ThermoStructuralCoupler Thermal` | 29 |  |
| `FractureModel Fracture` | 30 |  |
| `YrFixedClock Clock` | 31 |  |
| `YrIslandSolver Islands` | 32 |  |
| `int Tick` | 33 |  |
| `void Step(float dt)` | 35 |  |
| `void StepWithBuoyancy(float[] px, float[] py, float[] pz,` | 53 | summary> |
| `int FixedStepAdvance(float realDt)` | 81 | summary> |
| `void AttachIslands(int particleCount, (int A, int B)[] edges)` | 89 | summary>用约束图重建岛；空图时每个粒子自成一岛。</summary> |
| `float[] Snapshot()` | 93 | summary>按固定顺序拼接状态，用于逐位确定性回放校验。</summary> |

### 源文件 `YamaEngine/Reality/RigidBody3D.cs`

该文件 148 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.RQuat`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/RigidBody3D.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>单位四元数（w 为实部）。避免与引擎既有 Quaternion 类型冲突。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float X, Y, Z, W` | 7 |  |
| `RQuat(float x, float y, float z, float w)` | 8 |  |
| `static RQuat Identity` | 9 |  |
| `static RQuat FromAxisAngle(RVec3 axis, float angle)` | 11 |  |
| `RQuat Normalized()` | 19 |  |
| `static RQuat operator *(RQuat a, RQuat b)` | 25 |  |
| `RVec3 Rotate(RVec3 v)` | 32 | summary>用四元数旋转向量：v + 2w(q×v) + 2 q×(q×v)。</summary> |
| `RVec3 RotateInverse(RVec3 v)` | 47 | summary>旋转的逆作用于向量（世界 → 局部）。</summary> |

#### `YamaEngine.Reality.RigidBody3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/RigidBody3D.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 刚体：以「世界系角动量 L」为状态量而非角速度 ω。 / 无力矩时 L 精确守恒（逐位不变）；各向异性惯性张量下 ω 会随姿态进动，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RVec3 Position` | 62 |  |
| `RQuat Orientation = RQuat.Identity` | 63 |  |
| `RVec3 LinearVelocity` | 64 |  |
| `RVec3 AngularMomentum;      // 世界系` | 65 |  |
| `float Mass = 1f` | 66 |  |
| `RVec3 InvInertiaLocal = new RVec3(1f, 1f, 1f)` | 67 |  |
| `float InvMass` | 71 |  |
| `static RVec3 BoxInertia(float mass, float sx, float sy, float sz)` | 74 | summary>局部系主惯性矩（对角）。盒子解析式。</summary> |
| `static RVec3 SphereInertia(float mass, float radius)` | 79 |  |
| `void SetInertia(RVec3 principal)` | 84 |  |
| `void ApplyForce(RVec3 force, RVec3 worldPoint)` | 92 |  |
| `void ApplyTorque(RVec3 torque)` | 101 |  |
| `void ApplyLinearImpulse(RVec3 impulse)` | 102 |  |
| `void ApplyAngularImpulse(RVec3 impulse)` | 103 |  |
| `RVec3 AngularVelocityWorld()` | 106 | summary>世界系角速度：ω = R · (I_local⁻¹ · (Rᵀ · L))。</summary> |
| `RVec3 WorldInvInertiaApply(RVec3 worldVector)` | 113 |  |
| `void Integrate(float dt)` | 121 | summary>半隐式积分：先更新守恒量 L / v，再由 L 求 ω 推进姿态。</summary> |
| `float KineticEnergy()` | 140 |  |

### 源文件 `YamaEngine/Reality/SpatialHashGrid.cs`

该文件 71 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.SpatialHashGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/SpatialHashGrid.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / SoA 邻域网格。桶按 (dx,dy,dz) 固定顺序遍历、桶内按粒子索引升序插入， / 因此 NeighborsOf(i) 的结果完全确定，可用于回放与快照校验。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 18 |  |
| `float CellSize` | 19 |  |
| `void Build(float[] px, float[] py, float[] pz, int n, float h)` | 28 | summary>用 SoA 位置数组重建网格（确定性）。</summary> |
| `int[] NeighborsOf(int i)` | 55 | summary>返回 i 的 27 邻桶内所有粒子（不含自身），按索引升序。</summary> |

### 源文件 `YamaEngine/Reality/ThermoFluidCoupler.cs`

该文件 133 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.ThermoFluidCoupler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/ThermoFluidCoupler.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 热 ↔ 流体双向耦合： / · Boussinesq 浮力（温度 → 密度扰动 → 体力），让热场真正推动流体；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RVec3 BuoyancyAcceleration(float temperature, float referenceTemperature,` | 16 | summary>Boussinesq：a = −β(T−T0)·g，g 向下时 T&gt;T0 产生向上的浮力。</summary> |
| `static void ApplyBuoyancy(float[] temperatures, float[] vy,` | 22 |  |
| `static RVec3 DefaultGravity` | 33 |  |
| `static float[] AdvectScalar(float[] field, float[] vx, float[] vy, float[] vz,` | 38 | summary> |
| `static void VorticityConfinement(float[] vx, float[] vy, float[] vz,` | 85 | summary> |

### 源文件 `YamaEngine/Reality/ThermoStructuralCoupler.cs`

该文件 137 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.RealityMaterial`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/ThermoStructuralCoupler.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>材料参数（工程量级近似，非材料数据库）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float SpecificHeat` | 7 |  |
| `readonly float Conductivity` | 8 |  |
| `readonly float Expansion` | 9 |  |
| `readonly float YoungModulus` | 10 |  |
| `readonly float YieldStrength` | 11 |  |
| `readonly float MeltingPoint` | 12 |  |
| `readonly float LatentHeat` | 13 |  |
| `readonly float IgnitionPoint` | 14 |  |
| `readonly float HeatOfCombustion` | 15 |  |
| `readonly float Density` | 16 |  |
| `RealityMaterial(float cp, float k, float alpha, float E, float yield,` | 18 |  |
| `static RealityMaterial Steel()` | 26 |  |
| `static RealityMaterial Wood()` | 28 |  |

#### `YamaEngine.Reality.ThermoStructuralCoupler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/ThermoStructuralCoupler.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 热-结构-化学双向耦合：显式热扩散（带 CFL 子步）、相变潜热、热应力、 / 强度退化、燃烧放热与燃料消耗。所有能量流经 ConservationLedger 显式记账。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ThermoStructuralCoupler(RealityMaterial material, ConservationLedger ledger)` | 49 |  |
| `int Count` | 55 |  |
| `float[] Temperature` | 56 |  |
| `float[] Strength` | 57 |  |
| `float[] ThermalStress` | 58 |  |
| `float[] Fuel` | 59 |  |
| `ConservationLedger Ledger` | 60 |  |
| `void Initialize(float[] temperature, float[] fuel)` | 62 |  |
| `void Step(float dt)` | 73 | summary>显式扩散，自动按 CFL 条件 dt &lt;= dx^2/(4*alpha) 拆子步。</summary> |
| `float StrengthAt(int i)` | 134 |  |
| `float StressAt(int i)` | 135 |  |

### 源文件 `YamaEngine/Reality/XpbdSolver.cs`

该文件 116 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.XpbdSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/XpbdSolver.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / XPBD（Extended Position Based Dynamics）统一约束求解器。 / 同一套 Δλ 公式处理距离、关节与地面接触；alphaTilde = compliance / dt^2

#### `YamaEngine.Reality.Particle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Reality/XpbdSolver.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RVec3 Position` | 14 |  |
| `RVec3 Previous` | 15 |  |
| `RVec3 Velocity` | 16 |  |
| `float InvMass` | 17 |  |

#### `YamaEngine.Reality.DistanceConstraint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Reality/XpbdSolver.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int A, B` | 22 |  |
| `float RestLength` | 23 |  |
| `float Compliance` | 24 |  |
| `float Lambda` | 25 |  |
| `int ParticleCount` | 33 |  |
| `int ConstraintCount` | 34 |  |
| `float Gravity` | 35 |  |
| `void SetParticles(Particle[] particles)` | 37 |  |
| `void SetConstraints(DistanceConstraint[] constraints)` | 38 |  |
| `Particle[] Particles` | 39 |  |
| `DistanceConstraint[] Constraints` | 40 |  |
| `void Step(float dt, int substeps, int iterations, float groundY)` | 42 |  |
| `float TotalKineticEnergy()` | 103 |  |

### 源文件 `YamaEngine/Reality/YrAngularMomentumCa.cs`

该文件 226 行；下列 4 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrAngularMomentumCa`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrAngularMomentumCa.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 角动量版 Conservative Advancement（第十二轮）—— 清掉第十一轮 / 「常量 ω 外推」的局限。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-4f` | 27 |  |
| `const int MaxIterations = 128` | 28 |  |
| `const float MaxSubstep = 2.5e-4f` | 29 |  |

#### `YamaEngine.Reality.YrAmCaResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrAngularMomentumCa.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Toi` | 33 |  |
| `readonly int Iterations` | 34 |  |
| `readonly bool Converged` | 35 |  |
| `readonly float Residual` | 36 |  |
| `readonly int Substeps` | 37 |  |
| `YrAmCaResult(float toi, int iterations, bool converged,` | 38 |  |

#### `YamaEngine.Reality.YrAmState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Reality/YrAngularMomentumCa.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float T` | 46 |  |
| `RQuat Q` | 47 |  |
| `YrAmState(RQuat q0)` | 48 |  |
| `static RVec3 OmegaAt(RQuat q, RVec3 angularMomentumWorld,` | 52 | summary>ω(q) = R·diag(invI)·Rᵀ·L，与 RigidBody3D 同口径。</summary> |
| `static void AdvanceTo(ref YrAmState st, RVec3 L,` | 62 | summary>把姿态从 st.T 增量积分到 targetT（t 单调递增，缓存有效）。</summary> |
| `static RQuat OrientationAt(RQuat q0, RVec3 L,` | 84 | summary>便捷入口：从 q0 积分到 T 的姿态（供测试对拍 RigidBody3D）。</summary> |
| `static float MotionBound(in YrObb a, RVec3 va, RVec3 La, RVec3 invIa,` | 96 | summary>运动速率上界：\|v_rel\| + maxInv·\|L_a\|·R_a + maxInv·\|L_b\|·R_b。</summary> |

#### `YamaEngine.Reality.YrAmIntegrator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrAngularMomentumCa.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 增量姿态积分器：持有两体的 (t,q) 状态与守恒量，按 t 单调递增推进。 / Substeps 可观测，便于核算数值成本。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Substeps` | 111 |  |
| `YrAmIntegrator(in YrObb a, RVec3 va, RVec3 La, RVec3 invIa,` | 113 |  |
| `float SeparationAt(float t)` | 123 |  |
| `static YrAmCaResult ComputeToi(in YrObb a, RVec3 va, RVec3 La, RVec3 invIa,` | 151 | summary>单对 L 版 CA。toi∈[0,dt] 或 −1。</summary> |
| `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 189 | summary>全对最早 TOI（确定性：严格更小值胜出）。</summary> |
| `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | 207 | summary>候选对版本（整帧扫掠 BVH 的超集）。</summary> |

### 源文件 `YamaEngine/Reality/YrBlockLinearSolvers.cs`

该文件 329 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrBlockSolveMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Reality/YrBlockLinearSolvers.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>第十八轮：全局块线性系统的求解模式（默认 Direct = 第十七轮逐字不变）。</summary>

#### `YamaEngine.Reality.YrBlockLinearTrace`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrBlockLinearSolvers.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 迭代求解的可观测轨迹（纯观测量，**不进快照**）。 / 把「这个 K 到底适不适合迭代解」变成机器可判定的事实：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly YrBlockSolveMode Mode` | 20 |  |
| `readonly int InnerIterations` | 21 |  |
| `readonly float InitialResidual` | 22 |  |
| `readonly float FinalResidual` | 23 |  |
| `readonly float MaxResidual` | 24 |  |
| `readonly float SolutionDiscrepancy` | 25 |  |
| `readonly bool Converged` | 26 |  |
| `readonly bool UsedFallback` | 27 |  |
| `readonly bool ResidualMonotonic` | 28 |  |
| `YrBlockLinearTrace(YrBlockSolveMode mode, int iters,` | 29 |  |

#### `YamaEngine.Reality.YrBlockLinearSolvers`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrBlockLinearSolvers.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 第十八轮：3m×3m 全局块系统的迭代求解谱系（自研）。 / 第十七轮用一次 Cholesky 直接解 `(K + damp·I)Δλ = rhs`。本轮补上

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float DefaultTolerance = 1e-5f` | 62 |  |
| `const float DefaultSolutionTolerance = 1e-3f` | 63 |  |
| `const int DefaultMaxInnerIterations = 60` | 64 |  |
| `static float[] BuildDampedSystem(float[] k, int n, float damping)` | 67 | summary>A = K + damp·I（与第十七轮 Cholesky 完全同一线性系统）。</summary> |
| `static float[] Multiply(float[] a, int n, float[] x)` | 75 | summary>A·x（行优先 n×n，float32 逐步累加）。</summary> |
| `static float[] Residual(float[] a, int n, float[] b, float[] x)` | 87 |  |
| `static float Norm(float[] v)` | 95 |  |
| `static float Dot(float[] u, float[] v)` | 102 |  |
| `static bool Cholesky3(float[] blk, out float[] lower)` | 113 | summary> |
| `static float[] Solve3(float[] lower, float[] r)` | 135 | summary>解 L Lᵀ y = r（3 维前代 + 回代）。</summary> |
| `static bool BuildBlockPreconditioner(float[] a, int n, int m,` | 158 | summary> |
| `static float[] ApplyPreconditioner(float[] lowers, int m, float[] r)` | 176 | summary>把 M⁻¹ 作用到残差 r 上（逐 3×3 块）。</summary> |
| `static float[] Iterate(YrBlockSolveMode mode, float[] a, int n, int m,` | 199 | summary> |
| `static float MaxAbsDiff(float[] u, float[] v)` | 284 |  |
| `static float[] TrySolve(YrBlockSolveMode mode,` | 298 | summary> |

### 源文件 `YamaEngine/Reality/YrBroadPhase.cs`

该文件 124 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrAabb`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrBroadPhase.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>世界轴对齐包围盒。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RVec3 Min` | 7 |  |
| `readonly RVec3 Max` | 8 |  |
| `YrAabb(RVec3 min, RVec3 max)` | 9 |  |
| `bool Overlaps(in YrAabb o)` | 11 |  |
| `bool Contains(RVec3 p, float tol = 1e-4f)` | 16 |  |

#### `YamaEngine.Reality.YrBroadPhase`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrBroadPhase.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 宽相：Sweep and Prune（沿 X 轴排序 + 增量剪枝）。 / 相对「两两 O(N²) 跑 SAT」，宽相先把候选对压到近邻，是任意物体数下

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static YrAabb FromObb(in YrObb o)` | 34 | summary>由 OBB 的世界姿态计算其 AABB（顶点投影的解析包络）。</summary> |
| `static RVec3[] ObbVertices(in YrObb o)` | 48 | summary>OBB 的 8 个世界顶点（顺序固定：sx,sy,sz ∈ {-1,+1}）。</summary> |
| `static int[] SortByMinX(YrAabb[] boxes)` | 65 | summary>按 minX 升序（同值按索引升序）的确定性插入排序。</summary> |
| `static (int, int)[] SweepAndPrune(YrObb[] obbs)` | 96 | summary> |

### 源文件 `YamaEngine/Reality/YrCombustionScenario.cs`

该文件 152 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrScenarioFrame`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrCombustionScenario.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>场景单帧观测值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Tick` | 7 |  |
| `readonly float PeakTemperature` | 8 |  |
| `readonly float BurnedFuel` | 9 |  |
| `readonly int BrokenCount` | 10 |  |
| `readonly double LedgerResidual` | 11 |  |
| `YrScenarioFrame(int tick, float peak, float burned, int broken, double residual)` | 12 |  |

#### `YamaEngine.Reality.YrCombustionScenario`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrCombustionScenario.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 端到端场景：化学 → 热 → 应力 → 强度退化 → 断裂 → 碎片，全部共用一本账。 / 单一责任划分（避免双重记账）：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YrCombustionScenario(int cells, float ambientTemperature,` | 46 |  |
| `int Tick` | 90 |  |
| `ConservationLedger Ledger` | 91 |  |
| `float BurnedFuel` | 92 |  |
| `ThermoStructuralCoupler Thermal` | 93 |  |
| `FractureModel Fracture` | 94 |  |
| `YrScenarioFrame Step(float dt)` | 96 |  |
| `float[] Snapshot()` | 134 | summary>按固定顺序拼接状态，用于逐位确定性回放校验。</summary> |

### 源文件 `YamaEngine/Reality/YrConservativeAdvancement.cs`

该文件 157 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrConservativeAdvancement`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrConservativeAdvancement.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 迭代式 Conservative Advancement（CA）—— 替换第七轮的「整帧角速度膨胀上界」。 / 第七轮 `AngularInflation(\|ω\|,R,dt) = R·min(1,\|ω\|·dt·√2)` 把**整个 dt**

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-4f` | 28 |  |
| `const int MaxIterations = 32` | 29 |  |

#### `YamaEngine.Reality.YrCaResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrConservativeAdvancement.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Toi` | 33 |  |
| `readonly int Iterations` | 34 |  |
| `readonly bool Converged` | 35 |  |
| `readonly float Residual` | 36 |  |
| `YrCaResult(float toi, int iterations, bool converged, float residual)` | 37 |  |
| `static float MotionBound(in YrObb a, RVec3 va, RVec3 wa,` | 42 | summary>相对运动速率上界：线性 + 两体旋转贡献。</summary> |
| `static float SeparationLowerBound(in YrObb a, RVec3 va, RVec3 wa,` | 54 | summary> |
| `static YrCaResult ComputeToi(in YrObb a, RVec3 va, RVec3 wa,` | 80 | summary> |
| `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 120 | summary>全对最早 CA TOI（确定性：严格更小值胜出，同值取更小下标对）。</summary> |
| `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | 138 | summary>候选对版本（供整帧扫掠 BVH 的宽相超集使用）。</summary> |

### 源文件 `YamaEngine/Reality/YrContactBlockMatrix.cs`

该文件 169 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrContactBlockMatrix`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrContactBlockMatrix.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 第十七轮：跨接触点的全局耦合块矩阵（自研）。 / 第十五轮只解单个接触点内部的 3×3 K；本轮把**同一 (A,B) 对**的 m 个

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float DefaultDamping = 1e-3f` | 30 | summary>默认求解阻尼（只作用于 Cholesky 主元，不写回 K）。</summary> |
| `static bool Cholesky(float[] a, int n, float damping, out float[] lower)` | 36 | summary> |
| `static float[] Solve(float[] lower, int n, float[] b)` | 58 | summary>解 L Lᵀ x = b（前代 + 回代）。</summary> |
| `static float[] BuildGlobalK(YrContact[] contacts, int[] idx, int m,` | 82 | summary> |
| `static float MaxCrossBlockNorm(float[] k, int m)` | 146 | summary>最大跨块 Frobenius 范数（可判定「确实组装了跨点耦合」）。</summary> |

### 源文件 `YamaEngine/Reality/YrContactEffectiveMass.cs`

该文件 151 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrContactMass`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrContactEffectiveMass.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 两体接触上下文（质量 / 惯量 / 姿态 / 质心 / 摩擦系数）。 / 第十二轮的 wrench 行权重是外部标量，本轮改为从两体惯量张量算有效质量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float InvMassA, InvMassB` | 10 |  |
| `readonly RVec3 InvInertiaLocalA, InvInertiaLocalB` | 11 |  |
| `readonly RQuat QA, QB` | 12 |  |
| `readonly RVec3 CenterA, CenterB` | 13 |  |
| `readonly float Mu` | 14 |  |
| `YrContactMass(float invMassA, float invMassB,` | 16 |  |
| `static YrContactMass Uniform(float invMass, RVec3 invInertia,` | 27 | summary>各向同性单位质量 / 球惯量的默认上下文（便于测试构造）。</summary> |

#### `YamaEngine.Reality.YrContactEffectiveMass`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrContactEffectiveMass.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 接触有效质量（sequential impulse 的 K 矩阵对角项）与库仑摩擦锥。 / 对接触方向 d 与接触点 p：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RVec3 ApplyWorldInvInertia(RQuat q, RVec3 invI, RVec3 v)` | 53 | summary>世界系 I⁻¹ 作用于向量：R·diag(invI)·Rᵀ·v。</summary> |
| `static float EffectiveMassReciprocal(in YrContactMass m,` | 60 | summary>有效质量的倒数 K(d)。K 越大 → 越难推动 → m_eff 越小。</summary> |
| `static float EffectiveMass(in YrContactMass m, RVec3 point, RVec3 dir)` | 73 | summary>m_eff = 1/K（K 近零时返回 0，避免除零）。</summary> |
| `static float TangentialConeScale(in YrContactMass m, RVec3 point,` | 80 | summary>切向行在摩擦锥下的缩放因子（一阶近似）。</summary> |
| `static bool InsideFrictionCone(float lambdaNormal,` | 91 | summary>库仑摩擦锥内部性判定（严格 \|λ_t\| ≤ μ·λ_n）。</summary> |
| `static RVec3 ProjectToFrictionCone(float lambdaNormal,` | 100 | summary>把切向冲量投影回摩擦锥（返回缩放后的切向冲量）。</summary> |
| `static float[] WeightedContactRow(in YrContactMass m,` | 114 | summary> |

### 源文件 `YamaEngine/Reality/YrContactManifold.cs`

该文件 61 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrContactManifold`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrContactManifold.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 接触流形生成：把 SAT 的「单个近似接触点」扩成最多 4 个接触点。 / 做法：取入射体 B 的 8 个顶点，计算每个顶点沿 -n 侵入参考体 A 的深度

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxPoints = 4` | 16 |  |
| `static float ProjectedRadius(in YrObb o, RVec3 n)` | 19 | summary>A 在方向 n 上的投影半径。</summary> |
| `static RVec3[] Build(in YrObb a, in YrObb b, in YrSatHit hit)` | 29 |  |

### 源文件 `YamaEngine/Reality/YrContactMassMatrix3x3.cs`

该文件 282 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrMat3Sym`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrContactMassMatrix3x3.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>自研对称 3×3 矩阵（6 个独立分量）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float M00, M01, M02, M11, M12, M22` | 7 |  |
| `YrMat3Sym(float m00, float m01, float m02,` | 8 |  |
| `float At(int i, int j)` | 12 |  |
| `static YrMat3Sym Identity` | 19 |  |

#### `YamaEngine.Reality.YrMat3Full`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrContactMassMatrix3x3.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>自研完整 3×3 矩阵（用于 Cholesky 下三角 / Q 特征向量）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float A00, A01, A02, A10, A11, A12, A20, A21, A22` | 25 |  |
| `YrMat3Full(float a00, float a01, float a02,` | 26 |  |
| `float At(int i, int j)` | 31 |  |

#### `YamaEngine.Reality.YrContactMassMatrix3x3`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrContactMassMatrix3x3.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 完整 3×3 接触有效质量矩阵 K（第十三轮只取对角项，本轮补非对角耦合）。 / 在接触正交基 (n, t1, t2) 下：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int JacobiSweeps = 48` | 58 |  |
| `const float EigenTolerance = 1e-9f` | 59 |  |
| `static void Basis(RVec3 normal, out RVec3 n, out RVec3 t1, out RVec3 t2)` | 61 |  |
| `static YrMat3Sym BuildK(in YrContactMass m, RVec3 point)` | 65 | summary>构造完整 K（6 个独立分量）。</summary> |
| `static YrMat3Sym BuildK(in YrContactMass m, RVec3 point, RVec3 normal)` | 68 |  |
| `static YrMat3Sym BuildK(in YrContactMass m, RVec3 point,` | 80 | summary> |
| `static bool Cholesky(in YrMat3Sym k, out YrMat3Full lower)` | 103 | summary>Cholesky：K = L·Lᵀ，返回下三角 L（上三角为 0）。非正定返回 false。</summary> |
| `static RVec3 Solve(in YrMat3Sym k, RVec3 b)` | 124 | summary>解 Kx=b（前代 + 回代）。</summary> |
| `static bool TrySolve(in YrMat3Sym k, RVec3 b, out RVec3 x)` | 140 | summary> |
| `static void JacobiEigen(in YrMat3Sym k, out RVec3 lambda, out YrMat3Full q)` | 154 | summary>自研 cyclic Jacobi 对称特征分解：QᵀKQ = diag(lambda)。</summary> |
| `static YrMat3Sym InverseSqrt(in YrMat3Sym k)` | 193 | summary>K^{-1/2} = Q·diag(1/√λ)·Qᵀ（对称白化矩阵）。</summary> |
| `static RVec3 Mul(in YrMat3Sym m, RVec3 v)` | 211 |  |
| `static float[] CoupledContactRow(in YrContactMass m,` | 220 | summary> |
| `static YrContactReduction.YrReducedPoint[] ReduceByCoupledMass(` | 258 | summary>按耦合行做严格 MGS 缩减，回填 3D 点。</summary> |

### 源文件 `YamaEngine/Reality/YrContactReduction.cs`

该文件 498 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrContactReduction`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrContactReduction.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 接触流形缩减：把多面裁剪得到的 &gt;4 个点降到求解器可承受的 4 点， / 同时尽量保留几何覆盖（PhysX / Jolt 的 manifold reduction 思路）。

#### `YamaEngine.Reality.YrReducedPoint`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrContactReduction.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RVec3 Point` | 19 |  |
| `readonly int Id` | 20 |  |
| `readonly float Depth` | 21 |  |
| `YrReducedPoint(RVec3 point, int id, float depth)` | 22 |  |
| `const int DefaultMax = 4` | 26 |  |
| `static YrReducedPoint[] Reduce(RVec3[] points, int[] ids,` | 28 |  |
| `static YrReducedPoint[] ReduceByWrench(RVec3[] points, int[] ids,` | 99 | summary> |
| `static float WrenchIndependence(RVec3[] points, RVec3 normal, RVec3 center)` | 211 | summary>供测试：一组选中点的 wrench 行 Gram-Schmidt 残差和（独立性指标）。</summary> |
| `static YrReducedPoint[] ReduceByContactJacobian(` | 242 | summary> |
| `static void TangentBasis(RVec3 normal, out RVec3 n,` | 307 | summary>确定性法向正交基：取与 n 最不平行的坐标轴做 Gram-Schmidt。</summary> |
| `static float[] ContactJacobianRow(RVec3 p, RVec3 center, RVec3 normal,` | 320 | summary>暴露 18D 接触 Jacobian 行，供测试断言切向力臂非零。</summary> |
| `static YrReducedPoint[] ReduceByRows(float[][] rows, int[] ids,` | 388 | summary> |
| `static YrReducedPoint[] ReduceByEffectiveMass(` | 453 | summary> |
| `static float Spread(RVec3[] points)` | 480 | summary>供测试：最远点采样的覆盖度（所选点到最近所选点的最小距离均值）。</summary> |

### 源文件 `YamaEngine/Reality/YrContactSolver.cs`

该文件 560 行；下列 4 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrContact`

- 类别：`public struct`
- 声明位置：`YamaEngine/Reality/YrContactSolver.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>一个接触点。Normal 从 A 指向 B；*Lambda 为 warm starting 累积冲量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyA` | 7 |  |
| `int BodyB` | 8 |  |
| `RVec3 Point` | 9 |  |
| `RVec3 Normal` | 10 |  |
| `float Depth` | 11 |  |
| `float Restitution` | 12 |  |
| `float FrictionStatic` | 13 |  |
| `float FrictionDynamic` | 14 |  |
| `float NormalLambda` | 15 |  |
| `float TangentLambda1` | 16 |  |
| `float TangentLambda2` | 17 |  |
| `float InitialNormalVelocity` | 18 |  |
| `float TargetNormalVelocity` | 19 |  |

#### `YamaEngine.Reality.YrCoupledSolveTrace`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrContactSolver.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 序列冲量（Sequential Impulse）接触求解器：把前三轮分散的 / YrConvex(SAT 法向/深度) + ContactFriction(摩擦锥) + ContinuousCollision(TOI)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int TotalSteps` | 37 |  |
| `readonly int CoupledSteps` | 38 |  |
| `readonly int FallbackSteps` | 39 |  |
| `readonly float MaxOffDiagonal` | 40 |  |
| `readonly YrMat3Sym LastK` | 41 |  |
| `readonly bool LastUsedCoupling` | 42 |  |
| `YrCoupledSolveTrace(int total, int coupled, int fallback,` | 43 |  |

#### `YamaEngine.Reality.YrGlobalBlockTrace`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrContactSolver.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 第十七轮全局块求解的可观测轨迹（纯观测量，**不进快照**）。 / 把「跨接触点耦合是否真的参与了求解」变成可判定事实。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Groups` | 55 |  |
| `readonly int MaxPointsPerGroup` | 56 |  |
| `readonly int TotalIterations` | 57 |  |
| `readonly int SolvedGroups` | 58 |  |
| `readonly int FallbackGroups` | 59 |  |
| `readonly float MaxCrossBlock` | 60 |  |
| `readonly bool LastUsedGlobal` | 61 |  |
| `YrGlobalBlockTrace(int groups, int maxPts, int iters,` | 62 |  |

#### `YamaEngine.Reality.YrContactSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrContactSolver.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool UseGlobalBlockSolve` | 79 | summary> |
| `float GlobalBlockDamping` | 82 | summary>Cholesky 主元阻尼；设 0 可让奇异上下文强制走安全退回路径。</summary> |
| `YrBlockSolveMode GlobalBlockSolveMode` | 89 | summary> |
| `int GlobalBlockInnerIterations` | 90 |  |
| `float GlobalBlockInnerTolerance` | 92 |  |
| `float GlobalBlockSolutionTolerance` | 94 |  |
| `YrBlockLinearTrace LastBlockLinearTrace` | 100 |  |
| `int BlockLinearFallbackCount` | 101 |  |
| `void ResetBlockLinearTrace()` | 102 |  |
| `YrGlobalBlockTrace LastGlobalBlockTrace` | 109 |  |
| `void ResetGlobalBlockTrace()` | 112 |  |
| `bool UseCoupledMassMatrix` | 121 | summary> |
| `YrCoupledSolveTrace LastCoupledTrace` | 128 |  |
| `void ResetCoupledTrace()` | 131 |  |
| `void SetBodies(RigidBody3D[] bodies)` | 135 |  |
| `void SetContacts(YrContact[] contacts)` | 137 |  |
| `YrContact[] Contacts` | 140 |  |
| `RigidBody3D[] Bodies` | 141 |  |
| `static (RVec3 T1, RVec3 T2) Basis(RVec3 normal)` | 148 |  |
| `static (RVec3 T1, RVec3 T2) BasisFromAxis(RVec3 axis)` | 158 |  |
| `RVec3 RelativeVelocityAt(in YrContact c)` | 169 | summary>接触点相对速度（含两体角速度贡献），公开供回归门禁精确观测。</summary> |
| `float EffectiveMass(in YrContact c, RVec3 dir)` | 179 | summary>沿 dir 的广义有效质量：invM_A + invM_B + 两体转动贡献。</summary> |
| `void ApplyImpulsePair(in YrContact c, RVec3 jOnB)` | 189 | summary>jOnB 为作用于 B 的冲量；A 受 -jOnB。同一点作用力与反作用力，合力矩为零。</summary> |
| `void Prepare()` | 204 | summary> |
| `void Solve(int iterations)` | 222 |  |
| `void CorrectPositions(float beta, float slop)` | 511 | summary> |
| `static RVec3 TotalAngularMomentum(RigidBody3D[] bodies)` | 533 | summary> |
| `static RVec3 TotalLinearMomentum(RigidBody3D[] bodies)` | 547 |  |

### 源文件 `YamaEngine/Reality/YrConvex.cs`

该文件 92 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrObb`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrConvex.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>有向包围盒凸体（复用 RigidBody3D 的四元数姿态）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RVec3 Center` | 7 |  |
| `readonly RQuat Orientation` | 8 |  |
| `readonly RVec3 HalfExtents` | 9 |  |
| `YrObb(RVec3 center, RQuat orientation, RVec3 halfExtents)` | 10 |  |
| `static YrObb AxisAligned(RVec3 center, RVec3 halfExtents)` | 12 |  |

#### `YamaEngine.Reality.YrSatHit`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrConvex.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>SAT 命中结果。ContactPoint 为近似点，非完整接触流形。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly bool Hit` | 19 |  |
| `readonly RVec3 Normal;   // 从 a 指向 b` | 20 |  |
| `readonly float Depth` | 21 |  |
| `readonly RVec3 ContactPoint` | 22 |  |
| `YrSatHit(bool hit, RVec3 normal, float depth, RVec3 point)` | 23 |  |
| `static YrSatHit Miss` | 25 |  |

#### `YamaEngine.Reality.YrConvex`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrConvex.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 凸体窄相：15 轴分离轴定理（3 + 3 + 9 叉积），返回最小穿透轴与深度。 / 相对「只做球-球」是本质升级：旋转盒、薄板、斜面都能给出稳定法向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static YrSatHit SatObbObb(in YrObb a, in YrObb b)` | 52 |  |

### 源文件 `YamaEngine/Reality/YrDistributedCombustion.cs`

该文件 289 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrDistributedCombustion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrDistributedCombustion.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 分布式（逐格点）反应–扩散燃烧。 / 相对 YrCombustionScenario 的「集总燃料池」，这里把化学升级为空间分布：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Fuel = 0;       // CH4` | 27 |  |
| `const int Oxidizer = 1;   // O2` | 28 |  |
| `const int ProductA = 2;   // CO2` | 29 |  |
| `const int ProductB = 3;   // H2O` | 30 |  |
| `const int SpeciesCount = 4` | 31 |  |
| `const int ElemC = 0` | 34 |  |
| `const int ElemH = 1` | 35 |  |
| `const int ElemO = 2` | 36 |  |
| `const int ElementCount = 3` | 37 |  |
| `static readonly double[][] SpeciesElements =` | 40 | summary>各物种元素组成 [C, H, O]。</summary> |
| `static readonly float[] Stoich =` | 49 | summary>净计量数（负=反应物，正=产物）：CH4 -1, O2 -2, CO2 +1, H2O +2。</summary> |
| `const float GasConstant = 8.314462618f` | 51 |  |
| `YrDistributedCombustion(` | 74 |  |
| `int Count` | 139 |  |
| `int Tick` | 140 |  |
| `ConservationLedger Ledger` | 141 |  |
| `float[] Temperature` | 142 |  |
| `float TotalHeatReleased` | 143 |  |
| `float Conc(int species, int cell)` | 146 | summary>读取某格点某物种浓度。</summary> |
| `bool IsIgnited(int cell)` | 151 | summary>某格点是否已达到燃点（用于观测火焰锋面）。</summary> |
| `int IgnitedCount()` | 155 | summary>已点燃格点数。</summary> |
| `void Ignite(int cell, float temperature)` | 167 | summary> |
| `double ElementInventory(int element)` | 177 | summary> |
| `float Step(float dt)` | 190 | summary> |
| `float[] Snapshot()` | 277 | summary>按固定顺序拼接状态，用于逐位确定性回放校验。</summary> |

### 源文件 `YamaEngine/Reality/YrDynamicAabbTree.cs`

该文件 359 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrDynamicAabbTree`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrDynamicAabbTree.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 增量动态 AABB 树（Box2D b2DynamicTree 风格的确定性实现）。 / 第七轮的 `YrSweptBroadphase` 每帧从零重建整棵 BVH；这一轮改成真正增量：

#### `YamaEngine.Reality.YrDynNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Reality/YrDynamicAabbTree.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YrAabb Box` | 24 |  |
| `int Parent` | 25 |  |
| `int Child1` | 26 |  |
| `int Child2` | 27 |  |
| `int Body;      // 叶：刚体索引；内部节点：-1` | 28 |  |
| `int Height;    // 叶 = 0` | 29 |  |
| `YrDynamicAabbTree(int capacity = 64)` | 39 |  |
| `int Root` | 48 |  |
| `int NodeCount` | 49 |  |
| `int Height` | 50 |  |
| `YrDynNode[] Nodes` | 51 |  |
| `int LeafOfBody(int body)` | 52 |  |
| `int Insert(int body, in YrAabb box)` | 104 | summary>插入一个刚体的 fat AABB，返回 leaf id。</summary> |
| `void Remove(int body)` | 158 | summary>移除刚体（幂等）。</summary> |
| `int Update(int body, in YrAabb box)` | 192 | summary> |
| `(int, int)[] QueryPairs()` | 301 | summary>返回所有 fat AABB 重叠的候选对 (A&lt;B)，字典序排序去重。</summary> |
| `static YrDynamicAabbTree RebuildFrom(YrAabb[] boxes)` | 352 | summary>由 AABB 数组按索引顺序构建（供 parity 对照与初始化）。</summary> |

### 源文件 `YamaEngine/Reality/YrFaceClipping.cs`

该文件 401 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrFaceClipping`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrFaceClipping.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 完整接触流形：Sutherland-Hodgman 面裁剪。 / 第五轮的 `YrContactManifold.Build` 是「取入射体 8 顶点里侵入最深的至多 4 个」，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxPoints = 4` | 21 |  |
| `float U, V, D` | 26 |  |
| `RVec3 P` | 27 |  |
| `int Id` | 33 | summary> |

#### `YamaEngine.Reality.YrClippedPoint`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrFaceClipping.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>带稳定 Id 的接触点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RVec3 Point` | 39 |  |
| `readonly int Id` | 40 |  |
| `YrClippedPoint(RVec3 point, int id)` | 41 |  |

#### `YamaEngine.Reality.RefFace`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrFaceClipping.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>参考面信息，暴露给测试用于验证裁剪点落在矩形内。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RVec3 Center` | 59 |  |
| `readonly RVec3 T1, T2` | 60 |  |
| `readonly float H1, H2` | 61 |  |
| `readonly RVec3 Normal` | 62 |  |
| `RefFace(RVec3 center, RVec3 t1, RVec3 t2, float h1, float h2, RVec3 normal)` | 63 |  |
| `static RefFace ReferenceFace(in YrObb a, RVec3 n)` | 67 |  |
| `static RVec3[] IncidentFace(in YrObb b, RVec3 n)` | 83 | summary>入射面 4 个顶点（顺序固定：-,- / +,- / +,+ / -,+）。</summary> |
| `static RVec3[] IncidentFaceFor(in YrObb b, RVec3 faceNormal)` | 109 | summary> |
| `static YrClippedPoint[] BuildTagged(in YrObb a, in YrObb b, in YrSatHit hit)` | 171 | summary> |
| `static RVec3[] Build(in YrObb a, in YrObb b, in YrSatHit hit)` | 220 | summary>兼容既有调用：只返回 3D 点（语义与第七轮完全一致）。</summary> |
| `static RefFace RefFaceFor(in YrObb a, int axis, int sign)` | 229 | summary>按显式 (axis,sign) 取 A 的某个面，faceId = axis*2 + (sign>0?1:0)。</summary> |
| `static int FaceId(int axis, int sign)` | 238 |  |
| `static YrClippedPoint[] BuildMultiFace(in YrObb a, in YrObb b,` | 255 | summary> |
| `static YrClippedPoint[] BuildMultiFaceReduced(in YrObb a, in YrObb b,` | 369 | summary>多面 + 缩减的一体入口：返回至多 4 点，Id 保持 (faceId,pointId) 编码。</summary> |
| `static bool InsideReference(in RefFace rf, RVec3 p, float tol = 1e-3f)` | 394 | summary>供测试断言：裁剪点是否落在参考面矩形内（含 Eps 余量）。</summary> |

### 源文件 `YamaEngine/Reality/YrFixedClock.cs`

该文件 56 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrFixedClock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrFixedClock.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 固定物理步累加器（Godot 3 `_physics_process` 语义）： / 真实帧 dt 可变，物理必须按固定 dt 推进并给出渲染插值 alpha。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YrFixedClock(double fixedDt = 1.0 / 60.0, int maxSubSteps = 8)` | 17 |  |
| `float FixedDt` | 24 |  |
| `long Tick` | 25 |  |
| `int MaxSubSteps` | 26 |  |
| `double Accumulator` | 27 |  |
| `float InterpolationAlpha()` | 30 | summary>渲染插值系数 ∈ [0,1)。</summary> |
| `int Advance(double realDt)` | 37 | summary>推进真实帧时间，返回本帧应执行的固定步数。</summary> |
| `void Reset()` | 54 |  |

### 源文件 `YamaEngine/Reality/YrFluidRigid.cs`

该文件 74 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrFluidRigid`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrFluidRigid.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 流体 ↔ 刚体双向耦合（此前 PBF 与 RigidBody3D 是各自求解的）。 / · 流体→刚体：EOS 压力 + 二次阻力，显式过 ConservationLedger；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RVec3 SurfaceVelocity(RigidBody3D body, RVec3 worldPoint)` | 13 | summary>刚体在世界点处的表面速度：v + ω × r。</summary> |
| `static RVec3 DragForce(RVec3 relativeVelocity, float density,` | 24 | summary>二次阻力 F = −½ ρ Cd A \|v_rel\| v_rel。</summary> |
| `static RVec3 PressureForce(float gaugePressure, float area, RVec3 outwardNormal)` | 33 | summary>由 Tait 压力作用在面上产生的法向力（压力为表压）。</summary> |
| `static int ApplyBoundaryVelocity(float[] px, float[] py, float[] pz,` | 40 | summary> |
| `static void ApplyFluidForceToBody(RigidBody3D body, RVec3 worldPoint,` | 65 | summary>把流体作用力施加到刚体，并把能量显式过账（避免隐式产生能量）。</summary> |

### 源文件 `YamaEngine/Reality/YrFullRotationalCa.cs`

该文件 172 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrFullRotationalCa`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrFullRotationalCa.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 完整旋转 Conservative Advancement（第十一轮）—— 清掉第十轮「线性化 CA」的局限。 / 第十轮 `YrConservativeAdvancement` 的姿态轴永远取 t=0 的 15 根轴，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-4f` | 37 |  |
| `const int MaxIterations = 128` | 38 |  |

#### `YamaEngine.Reality.YrFullCaResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrFullRotationalCa.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Toi` | 42 |  |
| `readonly int Iterations` | 43 |  |
| `readonly bool Converged` | 44 |  |
| `readonly float Residual` | 45 |  |
| `YrFullCaResult(float toi, int iterations, bool converged, float residual)` | 46 |  |
| `static RQuat IntegrateOrientation(RQuat q0, RVec3 omega, float t)` | 54 | summary> |
| `static float MotionBound(in YrObb a, RVec3 va, RVec3 wa,` | 64 | summary>相对运动速率上界（含两体旋转的最坏点速度）。</summary> |
| `static float SeparationAt(in YrObb a, RVec3 va, RVec3 wa,` | 74 | summary> |
| `static YrFullCaResult ComputeToi(in YrObb a, RVec3 va, RVec3 wa,` | 97 | summary>单对完整旋转 CA。toi∈[0,dt] 或 −1。</summary> |
| `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 135 | summary>全对最早 TOI（确定性：严格更小值胜出）。</summary> |
| `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | 153 | summary>候选对版本（整帧扫掠 BVH 的超集）。</summary> |

### 源文件 `YamaEngine/Reality/YrIsland.cs`

该文件 103 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrIslandSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrIsland.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 约束岛（并查集按约束图连通分量）+ 休眠。 / 大场景里不分裂岛会让「一个远处物体在动」唤醒整世界，既慢又不正确；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParticleCount` | 20 |  |
| `int IslandCount` | 21 |  |
| `int[] Labels` | 22 |  |
| `void Build(int n, (int A, int B)[] edges)` | 38 |  |
| `int IslandOf(int particle)` | 64 |  |
| `void Update(float[] vx, float[] vy, float[] vz,` | 68 | summary>按岛内最大速度推进休眠状态机。</summary> |
| `void Wake(int particle)` | 90 |  |
| `bool IsSleeping(int particle)` | 97 |  |

### 源文件 `YamaEngine/Reality/YrJoint.cs`

该文件 158 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrJointKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Reality/YrJoint.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Reality`

#### `YamaEngine.Reality.YrJoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Reality/YrJoint.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int A` | 16 |  |
| `int B` | 17 |  |
| `RVec3 LocalAnchorA` | 18 |  |
| `RVec3 LocalAnchorB` | 19 |  |
| `RVec3 Axis;          // 世界系轴，Slider/Hinge 使用` | 20 |  |
| `YrJointKind Kind` | 21 |  |
| `float Beta;          // 速度级位置偏差，默认 0（改用位置投影）` | 22 |  |

#### `YamaEngine.Reality.YrJointSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrJoint.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 双刚体关节：与接触求解器共用「成对冲量 + 广义有效质量」框架。 / Ball 锁 3 轴平移，Slider 只锁 2 轴（保留轴向自由度），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YrJoint[] Joints` | 36 |  |
| `void SetBodies(RigidBody3D[] bodies)` | 38 |  |
| `void SetJoints(YrJoint[] joints)` | 40 |  |
| `float AnchorError(in YrJoint j)` | 73 | summary>锚点世界位置误差（Ball/Slider 的约束值）。</summary> |
| `void Solve(float dt, int iterations)` | 80 |  |
| `void CorrectPositions(float beta)` | 141 | summary>位置投影拉回锚点，同样不改速度，避免注入能量。</summary> |

### 源文件 `YamaEngine/Reality/YrMat3.cs`

该文件 91 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrMat3`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrMat3.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>行主序 3×3 矩阵。用于形状匹配的形变梯度与极分解，避免引入新依赖。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float M00, M01, M02, M10, M11, M12, M20, M21, M22` | 7 |  |
| `YrMat3(float m00, float m01, float m02,` | 8 |  |
| `static YrMat3 Identity` | 13 |  |
| `static YrMat3 Zero` | 14 |  |
| `static YrMat3 operator +(YrMat3 a, YrMat3 b)` | 16 |  |
| `static YrMat3 operator -(YrMat3 a, YrMat3 b)` | 20 |  |
| `static YrMat3 operator *(YrMat3 a, float s)` | 24 |  |
| `static YrMat3 operator *(float s, YrMat3 a)` | 27 |  |
| `YrMat3 Transpose()` | 29 |  |
| `RVec3 Multiply(RVec3 v)` | 31 |  |
| `float Trace()` | 36 |  |
| `float Frobenius()` | 37 |  |
| `float Determinant()` | 41 |  |
| `bool TryInverse(out YrMat3 inv)` | 47 | summary>高斯-约当增广求逆；奇异时返回 false 并给出单位阵。</summary> |
| `static YrMat3 ExtractRotation(YrMat3 a)` | 79 | summary>极分解的旋转因子：Higham 迭代 R ← ½(R + R⁻ᵀ)，收敛到正交部分。</summary> |

### 源文件 `YamaEngine/Reality/YrNarrowPhase.cs`

该文件 292 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrSurface`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrNarrowPhase.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>窄相材质参数（成对默认值，逐对可覆盖）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Restitution` | 7 |  |
| `readonly float FrictionStatic` | 8 |  |
| `readonly float FrictionDynamic` | 9 |  |
| `YrSurface(float restitution, float frictionStatic, float frictionDynamic)` | 10 |  |
| `static YrSurface Default` | 12 |  |

#### `YamaEngine.Reality.YrNarrowPhase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrNarrowPhase.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 窄相编排：宽相候选对 → CCD 包围球预筛/TOI 排序 → SAT → 接触流形 → / YrContact[]（带跨帧 warm start 缓存）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LastEarliestToi` | 31 |  |
| `int LastCandidatePairs` | 32 |  |
| `int LastHitPairs` | 33 |  |
| `bool UseFaceClipping` | 38 | summary> |
| `bool UsePointWarmCache` | 44 | summary> |
| `bool UseMultiFace` | 49 | summary> |
| `bool UseCoupledMassReduction` | 57 | summary> |
| `int LastReducedPoints` | 58 |  |
| `int PointWarmCacheCount` | 59 |  |
| `static (RVec3[] Points, int[] Ids) ReducePointsByCoupledMass(` | 65 | summary> |
| `void ClearWarmCache()` | 78 |  |
| `static float BoundingRadius(in YrObb o)` | 86 | summary>包围球半径（OBB 半尺寸范数），用于 CCD 粗预筛。</summary> |
| `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | 89 | summary>候选对中最早的包围球 TOI；无则 -1。仅作观测，不改接触生成。</summary> |
| `YrContact[] Build((int, int)[] pairs, YrObb[] obbs,` | 107 |  |
| `(int, int, float)[] ExportWarm()` | 228 | summary>按 (A,B) 字典序导出缓存，供快照保存（避免 Dictionary 遍历顺序不定）。</summary> |
| `void ImportWarm((int, int, float)[] entries)` | 240 | summary>从快照恢复缓存；Restore 必须调用它，否则回滚重放会分叉。</summary> |
| `(int, int, int, float)[] ExportWarmPoints()` | 249 | summary>按 (A,B,Id) 字典序导出逐点缓存，供位级快照保存。</summary> |
| `void ImportWarmPoints((int, int, int, float)[] entries)` | 265 | summary>从快照恢复逐点缓存（Restore 必须调用，否则回滚重放会分叉）。</summary> |
| `void CacheWarm(YrContact[] contacts)` | 275 | summary>把本帧求解后的 λ_n 缓存，供下一帧 warm start。</summary> |

### 源文件 `YamaEngine/Reality/YrPhysicsPipeline.cs`

该文件 458 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrFrameStats`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrPhysicsPipeline.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>单帧管线观测值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly long Tick` | 7 |  |
| `readonly int BroadPhasePairs` | 8 |  |
| `readonly int HitPairs` | 9 |  |
| `readonly int ContactPoints` | 10 |  |
| `readonly int IslandCount` | 11 |  |
| `readonly float EarliestToi` | 12 |  |
| `readonly double LedgerResidual` | 13 |  |
| `YrFrameStats(long tick, int broad, int hit, int pts, int islands,` | 14 |  |

#### `YamaEngine.Reality.YrPhysicsPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrPhysicsPipeline.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：59
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 统一物理管线（引擎级编排）：把前四轮各自正确的组件接成一个 Godot / PhysicsServer 式的单一入口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YrPhysicsPipeline(RigidBody3D[] bodies, RVec3[] halfExtents)` | 46 |  |
| `RigidBody3D[] Bodies` | 58 |  |
| `YrObb[] Obbs` | 59 |  |
| `YrFixedClock Clock` | 60 |  |
| `YrIslandSolver Islands` | 61 |  |
| `YrNarrowPhase Narrow` | 62 |  |
| `YrRollbackBuffer Rollback` | 63 |  |
| `ConservationLedger Ledger` | 64 |  |
| `long Tick` | 65 |  |
| `YrFrameStats LastStats` | 66 |  |
| `bool SleepEnabled` | 69 | summary>是否启用按岛休眠；关闭后所有刚体每步都积分（便于守恒断言）。</summary> |
| `float SleepSpeedThreshold` | 70 |  |
| `int SleepFrames` | 71 |  |
| `int SolverIterations` | 72 |  |
| `YrSurface Surface` | 73 |  |
| `bool UseCoupledMassMatrix` | 81 | summary> |
| `YrCoupledSolveTrace LastCoupledTrace` | 86 |  |
| `void ResetCoupledTrace()` | 87 |  |
| `bool UseCoupledMassReduction` | 89 | summary>第十六轮：转发窄相的耦合质量选点缩减开关（默认 false）。</summary> |
| `int LastReducedPoints` | 94 |  |
| `bool UseGlobalBlockSolve` | 99 | summary> |
| `float GlobalBlockDamping` | 104 |  |
| `YrGlobalBlockTrace LastGlobalBlockTrace` | 109 |  |
| `void ResetGlobalBlockTrace()` | 110 |  |
| `YrBlockSolveMode GlobalBlockSolveMode` | 115 | summary> |
| `int GlobalBlockInnerIterations` | 120 |  |
| `float GlobalBlockInnerTolerance` | 125 |  |
| `float GlobalBlockSolutionTolerance` | 130 |  |
| `YrBlockLinearTrace LastBlockLinearTrace` | 135 |  |
| `int BlockLinearFallbackCount` | 136 |  |
| `void ResetBlockLinearTrace()` | 137 |  |
| `float PositionCorrectionBeta` | 143 | summary> |
| `bool UseToiSubsteps` | 149 | summary> |
| `int ToiMaxSubsteps` | 150 |  |
| `bool UseBvhCcdPairs` | 155 | summary> |
| `bool UseAngularSweep` | 157 | summary>启用角速度保守膨胀 CCD（默认 false）。</summary> |
| `bool UseExactCa` | 162 | summary> |
| `bool UseFullRotationalCa` | 171 | summary> |
| `bool UseAngularMomentumCa` | 180 | summary> |
| `bool UseSecantCa` | 189 | summary> |
| `bool UseMultiFace` | 195 | summary>窄相使用多面接触流形（默认 false）。</summary> |
| `bool UseFaceClipping` | 201 | summary>窄相使用 Sutherland-Hodgman 面裁剪流形（默认 false）。</summary> |
| `bool UsePointWarmCache` | 210 | summary> |
| `int PointWarmCacheCount` | 215 |  |
| `bool UseDynamicTree` | 217 | summary>用增量动态 AABB 树给出常规窄相的宽相对（默认 false = SAP）。</summary> |
| `YrDynamicAabbTree? DynamicTree` | 218 |  |
| `int LastDynamicTreeHeight` | 219 |  |
| `int LastCcdPairs` | 220 |  |
| `int LastToiSubsteps` | 221 |  |
| `int LastToiHits` | 222 |  |
| `int LastToiContactPoints` | 223 |  |
| `void SetJoints(YrJoint[] joints)` | 225 |  |
| `int Step(double realDt)` | 256 | summary>真实帧 dt → 固定步数（Godot `_physics_process` 语义）。</summary> |
| `void StepFixedToi(float dt)` | 271 | summary> |
| `void StepFixed(float dt)` | 310 | summary>单个固定步的完整管线（公开以便逐 tick 回放测试）。</summary> |
| `void SaveFrame()` | 359 | summary>记录当前位级快照（含 tick）。</summary> |
| `float[] Snapshot()` | 362 | summary>按固定顺序拼接全部刚体状态，用于逐位确定性校验。</summary> |
| `void Restore(float[] state)` | 400 |  |
| `bool RewindTo(long tick)` | 450 | summary>回滚到指定 tick：恢复状态并丢弃未来帧。</summary> |

### 源文件 `YamaEngine/Reality/YrReactionNet.cs`

该文件 133 行；下列 3 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrSpecies`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrReactionNet.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>物种定义：元素组成向量（用于配平校验与组分守恒）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 7 |  |
| `double[] Elements` | 8 |  |

#### `YamaEngine.Reality.YrReactionStep`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrReactionNet.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 一步反应：Stoich 为净计量数（负=反应物、正=产物）， / ForwardOrder / ReverseOrder 为各物种的反应级数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 17 |  |
| `float[] Stoich` | 18 |  |
| `float[] ForwardOrder` | 19 |  |
| `float[] ReverseOrder` | 20 |  |
| `float PreExponential` | 21 |  |
| `float ActivationEnergy` | 22 |  |
| `float Enthalpy` | 23 |  |
| `float EquilibriumK0` | 24 |  |
| `bool Reversible` | 25 |  |

#### `YamaEngine.Reality.YrReactionNetwork`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrReactionNet.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / Arrhenius 动力学 + van't Hoff 平衡 + 显式子步 + 非负裁剪 + 元素守恒。 / 相对旧 Physics 的「反应式配平 + 单一 k(T)」，这轮把可逆、平衡、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float GasConstant = 8.314462618f` | 35 |  |
| `YrReactionNetwork(YrSpecies[] species, YrReactionStep[] steps, ConservationLedger ledger)` | 40 |  |
| `int SpeciesCount` | 47 |  |
| `int StepCount` | 48 |  |
| `bool IsBalanced(double tol = 1e-6)` | 51 | summary>校验每步每种元素的净计量和为 0（配平）。</summary> |
| `float Rate(int stepIndex, float[] conc, float temperature)` | 71 |  |
| `float Step(float[] conc, float temperature, float dt, int substeps)` | 101 | summary>显式子步推进；返回累计反应进度（供观测）。</summary> |
| `double ElementInventory(int element, float[] conc)` | 124 | summary>按元素组成核算总元素量守恒（反应不应改变它）。</summary> |

### 源文件 `YamaEngine/Reality/YrRollback.cs`

该文件 99 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrRollbackBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrRollback.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 确定性快照/回滚缓冲：把「逐位确定」从断言升级成工程能力。 / 每帧存 state 副本 + FNV-1a 位级校验和；Rewind 丢弃未来帧，

#### `YamaEngine.Reality.Frame`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrRollback.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly long Tick` | 14 |  |
| `readonly float[] State` | 15 |  |
| `readonly ulong Hash` | 16 |  |
| `Frame(long tick, float[] state, ulong hash)` | 17 |  |
| `int Count` | 24 |  |
| `System.Collections.Generic.IReadOnlyList<Frame> Frames` | 25 |  |
| `static ulong Checksum(float[] state, long tick)` | 27 |  |
| `void Push(long tick, float[] state)` | 49 |  |
| `bool TryGet(long tick, out float[] state)` | 56 |  |
| `int Rewind(long tick)` | 71 | summary>丢弃 tick 之后的所有帧，返回被丢弃的帧数。</summary> |
| `static bool VerifyDeterministic(` | 84 | summary> |

### 源文件 `YamaEngine/Reality/YrSecantCa.cs`

该文件 175 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrSecantCa`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrSecantCa.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 割线/根细化加速的 Conservative Advancement（第十三轮）。 / 前几轮 CA 用固定步长 `Δt = (dist − ε)/motion`，其中 motion 是**最坏点

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-4f` | 32 |  |
| `const int MaxIterations = 64` | 33 |  |
| `const float CapMultiplier = 4f` | 34 |  |
| `const float MinSlope = 1e-9f` | 35 |  |

#### `YamaEngine.Reality.YrSecantResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrSecantCa.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Reality`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Toi` | 39 |  |
| `readonly int Iterations` | 40 |  |
| `readonly bool Converged` | 41 |  |
| `readonly float Residual` | 42 |  |
| `readonly int Substeps` | 43 |  |
| `readonly int AcceleratedSteps` | 45 | summary>实际用「实测斜率」而非保守 motion 推进的步数（加速机制观测）。</summary> |
| `YrSecantResult(float toi, int iterations, bool converged,` | 46 |  |
| `static YrSecantResult ComputeToi(` | 53 | summary>单对割线 CA。toi∈[0,dt] 或 −1（本帧确认分离）。</summary> |
| `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 138 | summary>全对最早 TOI（确定性：严格更小值胜出）。</summary> |
| `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | 156 | summary>候选对版本（整帧扫掠 BVH 的超集）。</summary> |

### 源文件 `YamaEngine/Reality/YrShapeMatch.cs`

该文件 125 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrShapeMatch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrShapeMatch.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 线性/刚性形状匹配约束（Müller 2005 的 XPBD 形式）。 / 与「逐对距离约束」不同，它用整体形变梯度 A = (Σ p qᵀ)(Σ q qᵀ)⁻¹

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 20 |  |
| `bool RigidOnly` | 21 |  |
| `float Stiffness` | 22 |  |
| `void Initialize(float[] rx, float[] ry, float[] rz)` | 24 |  |
| `YrMat3 DeformationGradient(float[] px, float[] py, float[] pz)` | 61 | summary>由当前点云计算形变梯度 A（含剪切/体积/旋转）。</summary> |
| `void Solve(float[] px, float[] py, float[] pz)` | 107 | summary>把点云向形状目标修正一次（XPBD 式 stiffness 混合）。</summary> |

### 源文件 `YamaEngine/Reality/YrSweptBroadphase.cs`

该文件 203 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrSweptBroadphase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrSweptBroadphase.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 可规模化宽相：扫掠膨胀 AABB + 每帧重建的静态 BVH（中位分割）。 / 第六轮的 `EarliestToiAll` 是 O(n²) 全对扫掠，正确但无法承载大场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int LeafCapacity = 4` | 18 |  |
| `const float FatMargin = 0.02f` | 19 |  |
| `YrAabb Box` | 23 |  |
| `int Left` | 24 |  |
| `int Right` | 25 |  |
| `int Start` | 26 |  |
| `int Count` | 27 |  |
| `int NodeCount` | 36 |  |
| `int Height` | 37 |  |
| `YrAabb[] Boxes` | 38 |  |
| `static YrAabb Fat(in YrAabb b)` | 48 |  |
| `static YrAabb Union(in YrAabb a, in YrAabb b)` | 54 |  |
| `static YrAabb Translate(in YrAabb b, RVec3 d)` | 61 |  |
| `static YrAabb Inflate(in YrAabb b, float m)` | 64 |  |
| `static YrAabb SweptBox(in YrObb o, RVec3 velocity, float omega, float dt)` | 71 | summary>把 OBB 的整帧轨迹（含角速度保守膨胀）压成一个 AABB。</summary> |
| `static YrAabb[] BuildSweptBoxes(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 81 | summary>构造整帧轨迹 AABB 数组（确定性，按索引升序）。</summary> |
| `void Build(YrAabb[] boxes)` | 95 | summary>用给定 AABB 集合重建 BVH。</summary> |
| `(int, int)[] QueryPairs()` | 149 | summary>返回所有轨迹 AABB 重叠的候选对 (A&lt;B)，按字典序排序去重。</summary> |
| `static (int, int)[] SweptPairs(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 196 | summary>一步到位：由刚体状态得到整帧 CCD 候选对。</summary> |

### 源文件 `YamaEngine/Reality/YrSweptObb.cs`

该文件 184 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrSweptObb`

- 类别：`public static class`
- 声明位置：`YamaEngine/Reality/YrSweptObb.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 连续碰撞检测：15 轴扫掠 SAT（swept slab）。 / 相对第五轮的「包围球 TOI 粗筛」，这里用与窄相 SAT 完全相同的 15 根轴

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RVec3[] EnumerateAxes(in YrObb a, in YrObb b)` | 31 | summary>枚举 15 根归一化轴（与 YrConvex.SatObbObb 同一口径）。</summary> |
| `static float ComputeToi(in YrObb a, RVec3 va,` | 51 | summary>返回 [0,dt] 内首次接触时刻；无碰撞或已在 dt 之后返回 -1。</summary> |
| `static float AngularInflation(float omegaMagnitude, float boundingRadius, float dt)` | 92 | summary> |
| `static float ComputeToiWithAngular(in YrObb a, RVec3 va, RVec3 wa,` | 100 | summary> |
| `static float EarliestToiAllAngular(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 132 | summary>全对扫掠（角速度保守版）。</summary> |
| `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | 149 | summary>全对最早 TOI（确定性：按 (A,B) 字典序取严格更小值）。</summary> |
| `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | 169 | summary>对全体刚体做 O(n²) 扫掠（高速场景的正确入口，不依赖宽相）。</summary> |

### 源文件 `YamaEngine/Reality/YrToiAdvance.cs`

该文件 161 行；下列 2 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrToiStepInfo`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Reality/YrToiAdvance.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary>单个 TOI 子步的观测。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Span` | 7 |  |
| `readonly int Contacts` | 8 |  |
| `readonly float Toi` | 9 |  |
| `YrToiStepInfo(float span, int contacts, float toi)` | 10 |  |

#### `YamaEngine.Reality.YrToiAdvance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrToiAdvance.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 连续碰撞子步回退：把固定步 dt 按首次接触时刻拆成 [0,toi] 与 [toi,dt]， / 在每个子步末用**纯速度级冲量**求解接触，绝不调用 CorrectPositions。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float ToiSlop = 1e-3f` | 29 |  |
| `const float MinStep = 1e-6f` | 30 |  |
| `bool UseAngularInflation` | 33 | summary>启用角速度保守膨胀的 CCD（默认 false）。</summary> |
| `bool UseExactCa` | 38 | summary> |
| `bool UseFullRotationalCa` | 43 | summary> |
| `bool UseAngularMomentumCa` | 48 | summary> |
| `bool UseSecantCa` | 53 | summary> |
| `int LastCcdPairs` | 54 |  |
| `int LastSubsteps` | 55 |  |
| `int LastHits` | 56 |  |
| `int LastContactPoints` | 57 |  |
| `YrToiStepInfo[] LastSteps` | 58 |  |
| `void Advance(RigidBody3D[] bodies, YrObb[] obbs, RVec3[] halfExtents,` | 64 | summary> |

### 源文件 `YamaEngine/Reality/YrVolumeConstraint.cs`

该文件 106 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Reality.YrVolumeConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Reality/YrVolumeConstraint.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Reality`
- 源码注释摘要：summary> / 四面体符号体积约束（XPBD）。距离约束只能保边长，整体仍可压扁到零体积； / 体积约束用 signed volume 的解析梯度直接恢复体积，是软体/可变形体的关键。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TetrahedronCount` | 19 |  |
| `float Compliance` | 20 |  |
| `void Initialize(int[] tetrahedra, float[] px, float[] py, float[] pz,` | 22 |  |
| `float Volume(int t, float[] px, float[] py, float[] pz)` | 36 | summary>单个四面体有符号体积。</summary> |
| `float TotalVolume(float[] px, float[] py, float[] pz)` | 47 |  |
| `RVec3[] Gradients(int t, float[] px, float[] py, float[] pz)` | 55 | summary>暴露四个梯度，用于断言平移不变性 Σg=0。</summary> |
| `void Solve(float[] px, float[] py, float[] pz,` | 70 |  |

