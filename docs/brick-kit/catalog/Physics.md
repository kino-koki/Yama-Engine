# 组件目录 · Physics

> 200 个组件，命名空间 `YamaEngine.Bricks.Physics`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkPhyRigidBodyCompact` | RigidBody | 紧凑布局 | 70 |
| 2 | `BkPhyRigidBodyFast` | RigidBody | 热路径优先 | 76 |
| 3 | `BkPhyRigidBodyPooled` | RigidBody | 池化复用 | 83 |
| 4 | `BkPhyRigidBodyBatched` | RigidBody | 批处理 | 70 |
| 5 | `BkPhyRigidBodyCached` | RigidBody | 缓存结果 | 91 |
| 6 | `BkPhyRigidBodyStreamed` | RigidBody | 流式加载 | 94 |
| 7 | `BkPhyRigidBodyShared` | RigidBody | 共享配置 | 54 |
| 8 | `BkPhyRigidBodyDeterministic` | RigidBody | 确定性 | 90 |
| 9 | `BkPhyRigidBodyIncremental` | RigidBody | 增量更新 | 76 |
| 10 | `BkPhyRigidBodyVerified` | RigidBody | 强校验 | 125 |
| 11 | `BkPhyColliderCompact` | Collider | 紧凑布局 | 70 |
| 12 | `BkPhyColliderFast` | Collider | 热路径优先 | 76 |
| 13 | `BkPhyColliderPooled` | Collider | 池化复用 | 83 |
| 14 | `BkPhyColliderBatched` | Collider | 批处理 | 70 |
| 15 | `BkPhyColliderCached` | Collider | 缓存结果 | 91 |
| 16 | `BkPhyColliderStreamed` | Collider | 流式加载 | 94 |
| 17 | `BkPhyColliderShared` | Collider | 共享配置 | 54 |
| 18 | `BkPhyColliderDeterministic` | Collider | 确定性 | 90 |
| 19 | `BkPhyColliderIncremental` | Collider | 增量更新 | 76 |
| 20 | `BkPhyColliderVerified` | Collider | 强校验 | 125 |
| 21 | `BkPhyJointCompact` | Joint | 紧凑布局 | 70 |
| 22 | `BkPhyJointFast` | Joint | 热路径优先 | 76 |
| 23 | `BkPhyJointPooled` | Joint | 池化复用 | 83 |
| 24 | `BkPhyJointBatched` | Joint | 批处理 | 70 |
| 25 | `BkPhyJointCached` | Joint | 缓存结果 | 91 |
| 26 | `BkPhyJointStreamed` | Joint | 流式加载 | 94 |
| 27 | `BkPhyJointShared` | Joint | 共享配置 | 54 |
| 28 | `BkPhyJointDeterministic` | Joint | 确定性 | 90 |
| 29 | `BkPhyJointIncremental` | Joint | 增量更新 | 76 |
| 30 | `BkPhyJointVerified` | Joint | 强校验 | 125 |
| 31 | `BkPhySpringCompact` | Spring | 紧凑布局 | 70 |
| 32 | `BkPhySpringFast` | Spring | 热路径优先 | 76 |
| 33 | `BkPhySpringPooled` | Spring | 池化复用 | 83 |
| 34 | `BkPhySpringBatched` | Spring | 批处理 | 70 |
| 35 | `BkPhySpringCached` | Spring | 缓存结果 | 91 |
| 36 | `BkPhySpringStreamed` | Spring | 流式加载 | 94 |
| 37 | `BkPhySpringShared` | Spring | 共享配置 | 54 |
| 38 | `BkPhySpringDeterministic` | Spring | 确定性 | 90 |
| 39 | `BkPhySpringIncremental` | Spring | 增量更新 | 76 |
| 40 | `BkPhySpringVerified` | Spring | 强校验 | 125 |
| 41 | `BkPhyDamperCompact` | Damper | 紧凑布局 | 70 |
| 42 | `BkPhyDamperFast` | Damper | 热路径优先 | 76 |
| 43 | `BkPhyDamperPooled` | Damper | 池化复用 | 83 |
| 44 | `BkPhyDamperBatched` | Damper | 批处理 | 70 |
| 45 | `BkPhyDamperCached` | Damper | 缓存结果 | 91 |
| 46 | `BkPhyDamperStreamed` | Damper | 流式加载 | 94 |
| 47 | `BkPhyDamperShared` | Damper | 共享配置 | 54 |
| 48 | `BkPhyDamperDeterministic` | Damper | 确定性 | 90 |
| 49 | `BkPhyDamperIncremental` | Damper | 增量更新 | 76 |
| 50 | `BkPhyDamperVerified` | Damper | 强校验 | 125 |
| 51 | `BkPhyFrictionCompact` | Friction | 紧凑布局 | 70 |
| 52 | `BkPhyFrictionFast` | Friction | 热路径优先 | 76 |
| 53 | `BkPhyFrictionPooled` | Friction | 池化复用 | 83 |
| 54 | `BkPhyFrictionBatched` | Friction | 批处理 | 70 |
| 55 | `BkPhyFrictionCached` | Friction | 缓存结果 | 91 |
| 56 | `BkPhyFrictionStreamed` | Friction | 流式加载 | 94 |
| 57 | `BkPhyFrictionShared` | Friction | 共享配置 | 54 |
| 58 | `BkPhyFrictionDeterministic` | Friction | 确定性 | 90 |
| 59 | `BkPhyFrictionIncremental` | Friction | 增量更新 | 76 |
| 60 | `BkPhyFrictionVerified` | Friction | 强校验 | 125 |
| 61 | `BkPhyRestitutionCompact` | Restitution | 紧凑布局 | 70 |
| 62 | `BkPhyRestitutionFast` | Restitution | 热路径优先 | 76 |
| 63 | `BkPhyRestitutionPooled` | Restitution | 池化复用 | 83 |
| 64 | `BkPhyRestitutionBatched` | Restitution | 批处理 | 70 |
| 65 | `BkPhyRestitutionCached` | Restitution | 缓存结果 | 91 |
| 66 | `BkPhyRestitutionStreamed` | Restitution | 流式加载 | 94 |
| 67 | `BkPhyRestitutionShared` | Restitution | 共享配置 | 54 |
| 68 | `BkPhyRestitutionDeterministic` | Restitution | 确定性 | 90 |
| 69 | `BkPhyRestitutionIncremental` | Restitution | 增量更新 | 76 |
| 70 | `BkPhyRestitutionVerified` | Restitution | 强校验 | 125 |
| 71 | `BkPhyMassCompact` | Mass | 紧凑布局 | 70 |
| 72 | `BkPhyMassFast` | Mass | 热路径优先 | 76 |
| 73 | `BkPhyMassPooled` | Mass | 池化复用 | 83 |
| 74 | `BkPhyMassBatched` | Mass | 批处理 | 70 |
| 75 | `BkPhyMassCached` | Mass | 缓存结果 | 91 |
| 76 | `BkPhyMassStreamed` | Mass | 流式加载 | 94 |
| 77 | `BkPhyMassShared` | Mass | 共享配置 | 54 |
| 78 | `BkPhyMassDeterministic` | Mass | 确定性 | 90 |
| 79 | `BkPhyMassIncremental` | Mass | 增量更新 | 76 |
| 80 | `BkPhyMassVerified` | Mass | 强校验 | 125 |
| 81 | `BkPhyInertiaCompact` | Inertia | 紧凑布局 | 70 |
| 82 | `BkPhyInertiaFast` | Inertia | 热路径优先 | 76 |
| 83 | `BkPhyInertiaPooled` | Inertia | 池化复用 | 83 |
| 84 | `BkPhyInertiaBatched` | Inertia | 批处理 | 70 |
| 85 | `BkPhyInertiaCached` | Inertia | 缓存结果 | 91 |
| 86 | `BkPhyInertiaStreamed` | Inertia | 流式加载 | 94 |
| 87 | `BkPhyInertiaShared` | Inertia | 共享配置 | 54 |
| 88 | `BkPhyInertiaDeterministic` | Inertia | 确定性 | 90 |
| 89 | `BkPhyInertiaIncremental` | Inertia | 增量更新 | 76 |
| 90 | `BkPhyInertiaVerified` | Inertia | 强校验 | 125 |
| 91 | `BkPhyConstraintCompact` | Constraint | 紧凑布局 | 70 |
| 92 | `BkPhyConstraintFast` | Constraint | 热路径优先 | 76 |
| 93 | `BkPhyConstraintPooled` | Constraint | 池化复用 | 83 |
| 94 | `BkPhyConstraintBatched` | Constraint | 批处理 | 70 |
| 95 | `BkPhyConstraintCached` | Constraint | 缓存结果 | 91 |
| 96 | `BkPhyConstraintStreamed` | Constraint | 流式加载 | 94 |
| 97 | `BkPhyConstraintShared` | Constraint | 共享配置 | 54 |
| 98 | `BkPhyConstraintDeterministic` | Constraint | 确定性 | 90 |
| 99 | `BkPhyConstraintIncremental` | Constraint | 增量更新 | 76 |
| 100 | `BkPhyConstraintVerified` | Constraint | 强校验 | 125 |
| 101 | `BkPhyTriggerCompact` | Trigger | 紧凑布局 | 70 |
| 102 | `BkPhyTriggerFast` | Trigger | 热路径优先 | 76 |
| 103 | `BkPhyTriggerPooled` | Trigger | 池化复用 | 83 |
| 104 | `BkPhyTriggerBatched` | Trigger | 批处理 | 70 |
| 105 | `BkPhyTriggerCached` | Trigger | 缓存结果 | 91 |
| 106 | `BkPhyTriggerStreamed` | Trigger | 流式加载 | 94 |
| 107 | `BkPhyTriggerShared` | Trigger | 共享配置 | 54 |
| 108 | `BkPhyTriggerDeterministic` | Trigger | 确定性 | 90 |
| 109 | `BkPhyTriggerIncremental` | Trigger | 增量更新 | 76 |
| 110 | `BkPhyTriggerVerified` | Trigger | 强校验 | 125 |
| 111 | `BkPhyRaycastCompact` | Raycast | 紧凑布局 | 70 |
| 112 | `BkPhyRaycastFast` | Raycast | 热路径优先 | 76 |
| 113 | `BkPhyRaycastPooled` | Raycast | 池化复用 | 83 |
| 114 | `BkPhyRaycastBatched` | Raycast | 批处理 | 70 |
| 115 | `BkPhyRaycastCached` | Raycast | 缓存结果 | 91 |
| 116 | `BkPhyRaycastStreamed` | Raycast | 流式加载 | 94 |
| 117 | `BkPhyRaycastShared` | Raycast | 共享配置 | 54 |
| 118 | `BkPhyRaycastDeterministic` | Raycast | 确定性 | 90 |
| 119 | `BkPhyRaycastIncremental` | Raycast | 增量更新 | 76 |
| 120 | `BkPhyRaycastVerified` | Raycast | 强校验 | 125 |
| 121 | `BkPhyBuoyancyCompact` | Buoyancy | 紧凑布局 | 70 |
| 122 | `BkPhyBuoyancyFast` | Buoyancy | 热路径优先 | 76 |
| 123 | `BkPhyBuoyancyPooled` | Buoyancy | 池化复用 | 83 |
| 124 | `BkPhyBuoyancyBatched` | Buoyancy | 批处理 | 70 |
| 125 | `BkPhyBuoyancyCached` | Buoyancy | 缓存结果 | 91 |
| 126 | `BkPhyBuoyancyStreamed` | Buoyancy | 流式加载 | 94 |
| 127 | `BkPhyBuoyancyShared` | Buoyancy | 共享配置 | 54 |
| 128 | `BkPhyBuoyancyDeterministic` | Buoyancy | 确定性 | 90 |
| 129 | `BkPhyBuoyancyIncremental` | Buoyancy | 增量更新 | 76 |
| 130 | `BkPhyBuoyancyVerified` | Buoyancy | 强校验 | 125 |
| 131 | `BkPhySoftBodyCompact` | SoftBody | 紧凑布局 | 70 |
| 132 | `BkPhySoftBodyFast` | SoftBody | 热路径优先 | 76 |
| 133 | `BkPhySoftBodyPooled` | SoftBody | 池化复用 | 83 |
| 134 | `BkPhySoftBodyBatched` | SoftBody | 批处理 | 70 |
| 135 | `BkPhySoftBodyCached` | SoftBody | 缓存结果 | 91 |
| 136 | `BkPhySoftBodyStreamed` | SoftBody | 流式加载 | 94 |
| 137 | `BkPhySoftBodyShared` | SoftBody | 共享配置 | 54 |
| 138 | `BkPhySoftBodyDeterministic` | SoftBody | 确定性 | 90 |
| 139 | `BkPhySoftBodyIncremental` | SoftBody | 增量更新 | 76 |
| 140 | `BkPhySoftBodyVerified` | SoftBody | 强校验 | 125 |
| 141 | `BkPhyClothCompact` | Cloth | 紧凑布局 | 70 |
| 142 | `BkPhyClothFast` | Cloth | 热路径优先 | 76 |
| 143 | `BkPhyClothPooled` | Cloth | 池化复用 | 83 |
| 144 | `BkPhyClothBatched` | Cloth | 批处理 | 70 |
| 145 | `BkPhyClothCached` | Cloth | 缓存结果 | 91 |
| 146 | `BkPhyClothStreamed` | Cloth | 流式加载 | 94 |
| 147 | `BkPhyClothShared` | Cloth | 共享配置 | 54 |
| 148 | `BkPhyClothDeterministic` | Cloth | 确定性 | 90 |
| 149 | `BkPhyClothIncremental` | Cloth | 增量更新 | 76 |
| 150 | `BkPhyClothVerified` | Cloth | 强校验 | 125 |
| 151 | `BkPhyFluidCompact` | Fluid | 紧凑布局 | 70 |
| 152 | `BkPhyFluidFast` | Fluid | 热路径优先 | 76 |
| 153 | `BkPhyFluidPooled` | Fluid | 池化复用 | 83 |
| 154 | `BkPhyFluidBatched` | Fluid | 批处理 | 70 |
| 155 | `BkPhyFluidCached` | Fluid | 缓存结果 | 91 |
| 156 | `BkPhyFluidStreamed` | Fluid | 流式加载 | 94 |
| 157 | `BkPhyFluidShared` | Fluid | 共享配置 | 54 |
| 158 | `BkPhyFluidDeterministic` | Fluid | 确定性 | 90 |
| 159 | `BkPhyFluidIncremental` | Fluid | 增量更新 | 76 |
| 160 | `BkPhyFluidVerified` | Fluid | 强校验 | 125 |
| 161 | `BkPhyContactCompact` | Contact | 紧凑布局 | 70 |
| 162 | `BkPhyContactFast` | Contact | 热路径优先 | 76 |
| 163 | `BkPhyContactPooled` | Contact | 池化复用 | 83 |
| 164 | `BkPhyContactBatched` | Contact | 批处理 | 70 |
| 165 | `BkPhyContactCached` | Contact | 缓存结果 | 91 |
| 166 | `BkPhyContactStreamed` | Contact | 流式加载 | 94 |
| 167 | `BkPhyContactShared` | Contact | 共享配置 | 54 |
| 168 | `BkPhyContactDeterministic` | Contact | 确定性 | 90 |
| 169 | `BkPhyContactIncremental` | Contact | 增量更新 | 76 |
| 170 | `BkPhyContactVerified` | Contact | 强校验 | 125 |
| 171 | `BkPhySolverCompact` | Solver | 紧凑布局 | 70 |
| 172 | `BkPhySolverFast` | Solver | 热路径优先 | 76 |
| 173 | `BkPhySolverPooled` | Solver | 池化复用 | 83 |
| 174 | `BkPhySolverBatched` | Solver | 批处理 | 70 |
| 175 | `BkPhySolverCached` | Solver | 缓存结果 | 91 |
| 176 | `BkPhySolverStreamed` | Solver | 流式加载 | 94 |
| 177 | `BkPhySolverShared` | Solver | 共享配置 | 54 |
| 178 | `BkPhySolverDeterministic` | Solver | 确定性 | 90 |
| 179 | `BkPhySolverIncremental` | Solver | 增量更新 | 76 |
| 180 | `BkPhySolverVerified` | Solver | 强校验 | 125 |
| 181 | `BkPhyBroadphaseCompact` | Broadphase | 紧凑布局 | 70 |
| 182 | `BkPhyBroadphaseFast` | Broadphase | 热路径优先 | 76 |
| 183 | `BkPhyBroadphasePooled` | Broadphase | 池化复用 | 83 |
| 184 | `BkPhyBroadphaseBatched` | Broadphase | 批处理 | 70 |
| 185 | `BkPhyBroadphaseCached` | Broadphase | 缓存结果 | 91 |
| 186 | `BkPhyBroadphaseStreamed` | Broadphase | 流式加载 | 94 |
| 187 | `BkPhyBroadphaseShared` | Broadphase | 共享配置 | 54 |
| 188 | `BkPhyBroadphaseDeterministic` | Broadphase | 确定性 | 90 |
| 189 | `BkPhyBroadphaseIncremental` | Broadphase | 增量更新 | 76 |
| 190 | `BkPhyBroadphaseVerified` | Broadphase | 强校验 | 125 |
| 191 | `BkPhyMotorCompact` | Motor | 紧凑布局 | 70 |
| 192 | `BkPhyMotorFast` | Motor | 热路径优先 | 76 |
| 193 | `BkPhyMotorPooled` | Motor | 池化复用 | 83 |
| 194 | `BkPhyMotorBatched` | Motor | 批处理 | 70 |
| 195 | `BkPhyMotorCached` | Motor | 缓存结果 | 91 |
| 196 | `BkPhyMotorStreamed` | Motor | 流式加载 | 94 |
| 197 | `BkPhyMotorShared` | Motor | 共享配置 | 54 |
| 198 | `BkPhyMotorDeterministic` | Motor | 确定性 | 90 |
| 199 | `BkPhyMotorIncremental` | Motor | 增量更新 | 76 |
| 200 | `BkPhyMotorVerified` | Motor | 强校验 | 125 |

## 逐组件规格

### `BkPhyRigidBodyCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147764326588918`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyCompact
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172198654170874`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyFast
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267004567349860`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyPooled
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89171233850091`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyBatched
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206833084231478`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyCached
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236005552898786`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyStreamed
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46741645243735`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyShared
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272557326461916`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyDeterministic
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18681434466202`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyIncremental
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRigidBodyVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：RigidBody / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164344149267330`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRigidBodyVerified
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107461726479868`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderCompact
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245534965315481`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderFast
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265219777206108`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderPooled
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77370804694591`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderBatched
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230757268133959`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderCached
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251749756137495`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderStreamed
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276369457904682`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderShared
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260513720069740`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderDeterministic
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172259668721634`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderIncremental
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyColliderVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Collider / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10526073254466`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyColliderVerified
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`181488116050932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointCompact
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228069579370606`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointFast
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235526195380154`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointPooled
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121426323934681`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointBatched
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276847556403209`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointCached
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35632186445506`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointStreamed
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73445307751914`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointShared
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172373637101204`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointDeterministic
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262058218219152`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointIncremental
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyJointVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Joint / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172998556566769`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyJointVerified
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`176347351075242`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringCompact
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`118500213328351`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringFast
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191393191158294`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringPooled
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187862926394266`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringBatched
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213649373113424`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringCached
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62360900982710`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringStreamed
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196489790304935`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringShared
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112563905036743`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringDeterministic
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245794727819304`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringIncremental
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySpringVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Spring / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`208076923700078`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySpringVerified
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91837190679355`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperCompact
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81064815682917`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperFast
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34180741596152`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperPooled
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`249015392181543`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperBatched
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134709999999996`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperCached
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92240746761307`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperStreamed
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239213569969397`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperShared
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268728458672120`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperDeterministic
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174416598034927`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperIncremental
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyDamperVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Damper / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30933411084095`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyDamperVerified
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89020705159243`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionCompact
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69712742105203`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionFast
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49834230119136`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionPooled
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91758913411558`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionBatched
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172270920514783`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionCached
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240662017487211`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionStreamed
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66311697976073`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionShared
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212596961370980`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionDeterministic
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277590731778417`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionIncremental
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFrictionVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Friction / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98088734860271`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFrictionVerified
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`15515840415630`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionCompact
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`289512390205`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionFast
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270128738497534`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionPooled
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160149483015814`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionBatched
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54379315356670`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionCached
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21594381847074`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionStreamed
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200693280473534`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionShared
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146815502569031`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionDeterministic
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217641760352871`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionIncremental
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRestitutionVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Restitution / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69132501253017`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRestitutionVerified
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`53435828242381`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassCompact
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235853104008810`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassFast
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107780340306597`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassPooled
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87850113626675`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassBatched
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`274658477769518`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassCached
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136325609780860`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassStreamed
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165064777738322`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassShared
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140504654132006`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassDeterministic
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171976708659399`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassIncremental
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMassVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Mass / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44809912977023`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMassVerified
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126138978039273`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaCompact
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190854514643348`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaFast
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1915229506831`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaPooled
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221287797476131`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaBatched
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217540930343739`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaCached
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107288735929148`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaStreamed
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21591633512808`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaShared
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239455951392132`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaDeterministic
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142392574198551`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaIncremental
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyInertiaVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Inertia / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237077103900429`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyInertiaVerified
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188603468814638`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintCompact
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257965190996756`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintFast
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127940406202412`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintPooled
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217258139235411`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintBatched
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113296044370316`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintCached
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73920524401254`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintStreamed
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162695544309268`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintShared
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248108542009416`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintDeterministic
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88427492325550`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintIncremental
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyConstraintVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Constraint / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`156648954713232`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyConstraintVerified
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`37117503505862`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerCompact
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158505869652058`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerFast
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126104891281943`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerPooled
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236219908438166`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerBatched
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48933294586274`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerCached
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180980951024963`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerStreamed
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142995946883404`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerShared
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199519068514192`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerDeterministic
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265517258391754`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerIncremental
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyTriggerVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Trigger / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212063935451658`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyTriggerVerified
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`50020884522798`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastCompact
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217203969200143`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastFast
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277159894060274`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastPooled
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238200853700623`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastBatched
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140329125898348`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastCached
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49758757636256`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastStreamed
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270929191441048`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastShared
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30038578679595`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastDeterministic
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106694859401101`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastIncremental
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyRaycastVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Raycast / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`229530321400929`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyRaycastVerified
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265666944473093`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyCompact
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150113319337322`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyFast
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105972413467620`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyPooled
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174267512465912`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyBatched
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`166823036811423`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyCached
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276287400700604`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyStreamed
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160703210165705`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyShared
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22663034348467`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyDeterministic
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251206692008834`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyIncremental
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBuoyancyVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Buoyancy / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159072349712819`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBuoyancyVerified
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60870085028326`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyCompact
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48935754656857`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyFast
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267976287958940`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyPooled
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`211003935716447`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyBatched
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5293628752827`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyCached
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`156379811099659`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyStreamed
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21040908502990`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyShared
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23667135810490`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyDeterministic
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`211692019691967`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyIncremental
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySoftBodyVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：SoftBody / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93602545475394`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySoftBodyVerified
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244348803298447`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothCompact
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111118398973490`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothFast
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`76766540433034`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothPooled
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73306275494552`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothBatched
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159434029507783`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothCached
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78131442808918`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothStreamed
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113038610269844`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothShared
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142420941030643`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothDeterministic
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`176411458338962`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothIncremental
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyClothVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Cloth / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24953811263380`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyClothVerified
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8880271055733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidCompact
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173311622638995`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidFast
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75031772817153`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidPooled
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21744278599389`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidBatched
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27784748243955`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidCached
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227346501043816`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidStreamed
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271670833706926`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidShared
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188310640736120`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidDeterministic
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78785425908261`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidIncremental
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyFluidVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Fluid / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`179769879089260`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyFluidVerified
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240376963498291`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactCompact
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189117342943246`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactFast
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227044558045504`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactPooled
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169692577168215`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactBatched
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3151496946925`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactCached
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105253226693063`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactStreamed
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178699792804602`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactShared
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174195165632618`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactDeterministic
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160887745742372`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactIncremental
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyContactVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Contact / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186391880179467`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyContactVerified
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71484592899161`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverCompact
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5359863805867`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverFast
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80189821664939`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverPooled
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175541691412118`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverBatched
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28782279257929`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverCached
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7796272352482`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverStreamed
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17279653128749`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverShared
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9038567867359`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverDeterministic
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221450768428502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverIncremental
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhySolverVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Solver / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153500570644914`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhySolverVerified
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125715793560241`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseCompact
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105585220784562`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseFast
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphasePooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236502719243260`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphasePooled
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265529898298547`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseBatched
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145764117906730`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseCached
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1503728970998`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseStreamed
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23815044087396`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseShared
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`211534021474431`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseDeterministic
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137530509763350`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseIncremental
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyBroadphaseVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Broadphase / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58895950690852`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyBroadphaseVerified
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorCompact`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33179900531955`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorCompact
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorFast`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212340167101722`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorFast
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorPooled`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126345236760281`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorPooled
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorBatched`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278385074539095`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorBatched
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `70/88/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorCached`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127344926232797`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorCached
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
Threshold=0.01f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `91/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorStreamed`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185318376264264`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Restitution` | `float` | `0.2f` | - | 0f .. 1f | Contact | 弹性系数 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Restitution`：默认值 `0.2f`，序列化键 `Restitution`，校验规则 范围 0f .. 1f，分组 Contact。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorStreamed
Mass=1f
Iterations=8
Version=1
Restitution=0.2f
Priority=0
Stiffness=100f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorShared`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71529607274080`（用于校验目录与实现同源）
- 登记预算：CPU ticks `54`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.324%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorShared
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `54/80/0`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorDeterministic`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276302815686928`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorDeterministic
Friction=0.5f
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorIncremental`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169840627277361`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Substeps` | `int` | `2` | count | 1 .. 64 | Solver | 子步数 |
| `Mass` | `float` | `1f` | kg | 0.001f .. 1e6f | Body | 质量 |
| `Iterations` | `int` | `8` | count | 1 .. 256 | Solver | 求解迭代次数 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Substeps`：默认值 `2`，序列化键 `Substeps`，校验规则 范围 1 .. 64，分组 Solver。
- `Mass`：默认值 `1f`，序列化键 `Mass`，校验规则 范围 0.001f .. 1e6f，分组 Body。
- `Iterations`：默认值 `8`，序列化键 `Iterations`，校验规则 范围 1 .. 256，分组 Solver。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorIncremental
Enabled=true
Damping=0.1f
Substeps=2
Mass=1f
Iterations=8
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkPhyMotorVerified`

- 命名空间：`YamaEngine.Bricks.Physics`
- 概念 / 变体：Motor / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`PhysicsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`254027705158189`（用于校验目录与实现同源）
- 登记预算：CPU ticks `125`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.75%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stiffness` | `float` | `100f` | N/m | 0f .. 1e6f | Dynamics | 刚度 |
| `Threshold` | `float` | `0.01f` | m | 0f .. 100f | Solver | 收敛阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Friction` | `float` | `0.5f` | - | 0f .. 2f | Contact | 摩擦系数 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与求解 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 阻尼 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Stiffness`：默认值 `100f`，序列化键 `Stiffness`，校验规则 范围 0f .. 1e6f，分组 Dynamics。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 100f，分组 Solver。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Friction`：默认值 `0.5f`，序列化键 `Friction`，校验规则 范围 0f .. 2f，分组 Contact。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkPhyMotorVerified
Stiffness=100f
Threshold=0.01f
Tag=""
Friction=0.5f
Enabled=true
Damping=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `125/80/24`。
- 对应回归用例：`TestBrick_Physics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

