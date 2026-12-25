# 搭积木食谱 · Physics

> 200 个可复现搭建场景；每个场景用到的组件、配置、预算与验证清单均来自同一目录。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 通用搭建骨架

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("积木模板");
// With(...) 挂组件 → Instantiate(...) 生成实体 → TickBudgeted(...) 分帧执行
var entity = prefab.Instantiate(scene, "实例");
int done = scene.TickBudgeted(typeof(/* 组件类型 */), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

说明：`BrickScene` 复用实体池与类型查询缓存；`BrickPrefab` 逐组件 `Clone`；`TickBudgeted` 按登记预算切片，避免单帧尖峰。

## 场景清单

### 场景 `RigidBodyCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyRigidBodyFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyRigidBodyDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyColliderVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderVerified());
var entity = prefab.Instantiate(scene, "RigidBodyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRigidBodyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyRigidBodyPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyRigidBodyIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyJointCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCompact());
var entity = prefab.Instantiate(scene, "RigidBodyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRigidBodyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyRigidBodyBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyRigidBodyVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyJointFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointFast());
var entity = prefab.Instantiate(scene, "RigidBodyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRigidBodyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyBatched`

**目标**：用「批处理」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyRigidBodyCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyColliderCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyJointPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointPooled());
var entity = prefab.Instantiate(scene, "RigidBodyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyRigidBodyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyRigidBodyStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyColliderFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyJointBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointBatched());
var entity = prefab.Instantiate(scene, "RigidBodyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRigidBodyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyRigidBodyShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyColliderPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyJointCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCached());
var entity = prefab.Instantiate(scene, "RigidBodyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRigidBodyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyShared`

**目标**：用「共享配置」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyRigidBodyDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyColliderBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyJointStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointStreamed());
var entity = prefab.Instantiate(scene, "RigidBodyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRigidBodyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyRigidBodyIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyColliderCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyJointShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointShared());
var entity = prefab.Instantiate(scene, "RigidBodyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRigidBodyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyRigidBodyVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyColliderStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyJointDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointDeterministic());
var entity = prefab.Instantiate(scene, "RigidBodyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyRigidBodyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigidBodyVerified`

**目标**：用「强校验」策略搭建 Physics 域的 RigidBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRigidBodyVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyColliderCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyColliderShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyJointIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigidBodyVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointIncremental());
var entity = prefab.Instantiate(scene, "RigidBodyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRigidBodyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyColliderFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyColliderDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyJointVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointVerified());
var entity = prefab.Instantiate(scene, "ColliderCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyColliderCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyColliderPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyColliderIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhySpringCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCompact());
var entity = prefab.Instantiate(scene, "ColliderFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyColliderFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyColliderBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyColliderVerified` | 强校验 | 125 | 状态记录 |
| `BkPhySpringFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringFast());
var entity = prefab.Instantiate(scene, "ColliderPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyColliderPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyColliderCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyJointCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhySpringPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringPooled());
var entity = prefab.Instantiate(scene, "ColliderBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyColliderBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyColliderStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyJointFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhySpringBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringBatched());
var entity = prefab.Instantiate(scene, "ColliderCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyColliderCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyColliderShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyJointPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhySpringCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCached());
var entity = prefab.Instantiate(scene, "ColliderStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyColliderStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyColliderDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyJointBatched` | 批处理 | 70 | 状态记录 |
| `BkPhySpringStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringStreamed());
var entity = prefab.Instantiate(scene, "ColliderShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyColliderShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyColliderIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyJointCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhySpringShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringShared());
var entity = prefab.Instantiate(scene, "ColliderDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyColliderDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyColliderVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyJointStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhySpringDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringDeterministic());
var entity = prefab.Instantiate(scene, "ColliderIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyColliderIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ColliderVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Collider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyColliderVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyJointCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyJointShared` | 共享配置 | 54 | 状态记录 |
| `BkPhySpringIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ColliderVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringIncremental());
var entity = prefab.Instantiate(scene, "ColliderVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyColliderVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyColliderVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyJointFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyJointDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhySpringVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringVerified());
var entity = prefab.Instantiate(scene, "JointCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyJointCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyJointPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyJointIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyDamperCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCompact());
var entity = prefab.Instantiate(scene, "JointFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyJointFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyJointBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyJointVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyDamperFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperFast());
var entity = prefab.Instantiate(scene, "JointPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyJointPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyJointCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhySpringCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyDamperPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperPooled());
var entity = prefab.Instantiate(scene, "JointBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyJointBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyJointStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhySpringFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyDamperBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperBatched());
var entity = prefab.Instantiate(scene, "JointCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyJointCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyJointShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhySpringPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyDamperCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCached());
var entity = prefab.Instantiate(scene, "JointStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyJointStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyJointDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhySpringBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyDamperStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperStreamed());
var entity = prefab.Instantiate(scene, "JointShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyJointShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyJointIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhySpringCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyDamperShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperShared());
var entity = prefab.Instantiate(scene, "JointDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyJointDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyJointVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhySpringStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyDamperDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperDeterministic());
var entity = prefab.Instantiate(scene, "JointIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyJointIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `JointVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Joint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyJointVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhySpringCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhySpringShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyDamperIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("JointVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyJointVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperIncremental());
var entity = prefab.Instantiate(scene, "JointVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyJointVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyJointVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhySpringFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhySpringDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyDamperVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperVerified());
var entity = prefab.Instantiate(scene, "SpringCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySpringCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhySpringPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhySpringIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyFrictionCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCompact());
var entity = prefab.Instantiate(scene, "SpringFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySpringFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhySpringBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhySpringVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyFrictionFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionFast());
var entity = prefab.Instantiate(scene, "SpringPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySpringPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhySpringCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyDamperCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyFrictionPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionPooled());
var entity = prefab.Instantiate(scene, "SpringBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhySpringBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhySpringStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyDamperFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyFrictionBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionBatched());
var entity = prefab.Instantiate(scene, "SpringCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySpringCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhySpringShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyDamperPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyFrictionCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCached());
var entity = prefab.Instantiate(scene, "SpringStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySpringStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhySpringDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyDamperBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyFrictionStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionStreamed());
var entity = prefab.Instantiate(scene, "SpringShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySpringShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhySpringIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyDamperCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyFrictionShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionShared());
var entity = prefab.Instantiate(scene, "SpringDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySpringDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhySpringVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyDamperStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyFrictionDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic());
var entity = prefab.Instantiate(scene, "SpringIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhySpringIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpringVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Spring 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySpringVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyDamperCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyDamperShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyFrictionIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpringVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySpringVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionIncremental());
var entity = prefab.Instantiate(scene, "SpringVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySpringVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySpringVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyDamperFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyDamperDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyFrictionVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionVerified());
var entity = prefab.Instantiate(scene, "DamperCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyDamperCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyDamperPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyDamperIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyRestitutionCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCompact());
var entity = prefab.Instantiate(scene, "DamperFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyDamperFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyDamperBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyDamperVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyRestitutionFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionFast());
var entity = prefab.Instantiate(scene, "DamperPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyDamperPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyDamperCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyFrictionCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyRestitutionPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionPooled());
var entity = prefab.Instantiate(scene, "DamperBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyDamperBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyDamperStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyFrictionFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyRestitutionBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionBatched());
var entity = prefab.Instantiate(scene, "DamperCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyDamperCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyDamperShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyFrictionPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyRestitutionCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCached());
var entity = prefab.Instantiate(scene, "DamperStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyDamperStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyDamperDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyFrictionBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyRestitutionStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed());
var entity = prefab.Instantiate(scene, "DamperShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyDamperShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyDamperIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyFrictionCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyRestitutionShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionShared());
var entity = prefab.Instantiate(scene, "DamperDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyDamperDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyDamperVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyFrictionStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyRestitutionDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic());
var entity = prefab.Instantiate(scene, "DamperIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyDamperIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DamperVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Damper 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyDamperVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyFrictionCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyFrictionShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyRestitutionIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DamperVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyDamperVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental());
var entity = prefab.Instantiate(scene, "DamperVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyDamperVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyDamperVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyFrictionFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyFrictionDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyRestitutionVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionVerified());
var entity = prefab.Instantiate(scene, "FrictionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyFrictionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyFrictionPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyFrictionIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyMassCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCompact());
var entity = prefab.Instantiate(scene, "FrictionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFrictionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyFrictionBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyFrictionVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyMassFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassFast());
var entity = prefab.Instantiate(scene, "FrictionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFrictionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyFrictionCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyRestitutionCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyMassPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassPooled());
var entity = prefab.Instantiate(scene, "FrictionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyFrictionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyFrictionStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyRestitutionFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyMassBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassBatched());
var entity = prefab.Instantiate(scene, "FrictionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyFrictionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyFrictionShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyRestitutionPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyMassCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCached());
var entity = prefab.Instantiate(scene, "FrictionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFrictionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyFrictionDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyRestitutionBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyMassStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassStreamed());
var entity = prefab.Instantiate(scene, "FrictionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFrictionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyFrictionIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyRestitutionCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyMassShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassShared());
var entity = prefab.Instantiate(scene, "FrictionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyFrictionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyFrictionVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyRestitutionStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyMassDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassDeterministic());
var entity = prefab.Instantiate(scene, "FrictionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyFrictionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrictionVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Friction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFrictionVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyRestitutionCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyRestitutionShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyMassIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrictionVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFrictionVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassIncremental());
var entity = prefab.Instantiate(scene, "FrictionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFrictionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFrictionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyRestitutionFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyRestitutionDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyMassVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassVerified());
var entity = prefab.Instantiate(scene, "RestitutionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRestitutionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyRestitutionPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyRestitutionIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyInertiaCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCompact());
var entity = prefab.Instantiate(scene, "RestitutionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRestitutionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyRestitutionBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyRestitutionVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyInertiaFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaFast());
var entity = prefab.Instantiate(scene, "RestitutionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRestitutionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyRestitutionCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyMassCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyInertiaPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaPooled());
var entity = prefab.Instantiate(scene, "RestitutionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyRestitutionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyRestitutionStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyMassFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyInertiaBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaBatched());
var entity = prefab.Instantiate(scene, "RestitutionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRestitutionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyRestitutionShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyMassPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyInertiaCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCached());
var entity = prefab.Instantiate(scene, "RestitutionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRestitutionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyRestitutionDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyMassBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyInertiaStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaStreamed());
var entity = prefab.Instantiate(scene, "RestitutionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRestitutionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyRestitutionIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyMassCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyInertiaShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaShared());
var entity = prefab.Instantiate(scene, "RestitutionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRestitutionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyRestitutionVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyMassStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyInertiaDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic());
var entity = prefab.Instantiate(scene, "RestitutionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyRestitutionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RestitutionVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Restitution 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRestitutionVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyMassCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyMassShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyInertiaIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RestitutionVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRestitutionVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaIncremental());
var entity = prefab.Instantiate(scene, "RestitutionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRestitutionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRestitutionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyMassFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyMassDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyInertiaVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaVerified());
var entity = prefab.Instantiate(scene, "MassCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyMassCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyMassPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyMassIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyConstraintCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCompact());
var entity = prefab.Instantiate(scene, "MassFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMassFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyMassBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyMassVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyConstraintFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintFast());
var entity = prefab.Instantiate(scene, "MassPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMassPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyMassCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyInertiaCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyConstraintPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintPooled());
var entity = prefab.Instantiate(scene, "MassBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyMassBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyMassStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyInertiaFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyConstraintBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintBatched());
var entity = prefab.Instantiate(scene, "MassCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyMassCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyMassShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyInertiaPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyConstraintCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCached());
var entity = prefab.Instantiate(scene, "MassStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMassStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyMassDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyInertiaBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyConstraintStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintStreamed());
var entity = prefab.Instantiate(scene, "MassShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMassShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyMassIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyInertiaCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyConstraintShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintShared());
var entity = prefab.Instantiate(scene, "MassDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyMassDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyMassVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyInertiaStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyConstraintDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic());
var entity = prefab.Instantiate(scene, "MassIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyMassIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MassVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Mass 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMassVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyInertiaCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyInertiaShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyConstraintIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MassVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMassVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintIncremental());
var entity = prefab.Instantiate(scene, "MassVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMassVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMassVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyInertiaFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyInertiaDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyConstraintVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintVerified());
var entity = prefab.Instantiate(scene, "InertiaCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyInertiaCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyInertiaPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyInertiaIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyTriggerCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCompact());
var entity = prefab.Instantiate(scene, "InertiaFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyInertiaFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyInertiaBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyInertiaVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyTriggerFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerFast());
var entity = prefab.Instantiate(scene, "InertiaPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyInertiaPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyInertiaCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyConstraintCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyTriggerPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerPooled());
var entity = prefab.Instantiate(scene, "InertiaBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyInertiaBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyInertiaStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyConstraintFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyTriggerBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerBatched());
var entity = prefab.Instantiate(scene, "InertiaCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyInertiaCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyInertiaShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyConstraintPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyTriggerCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCached());
var entity = prefab.Instantiate(scene, "InertiaStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyInertiaStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyInertiaDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyConstraintBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyTriggerStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerStreamed());
var entity = prefab.Instantiate(scene, "InertiaShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyInertiaShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyInertiaIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyConstraintCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyTriggerShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerShared());
var entity = prefab.Instantiate(scene, "InertiaDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyInertiaDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyInertiaVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyConstraintStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyTriggerDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic());
var entity = prefab.Instantiate(scene, "InertiaIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyInertiaIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InertiaVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Inertia 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyInertiaVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyConstraintCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyConstraintShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyTriggerIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InertiaVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyInertiaVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerIncremental());
var entity = prefab.Instantiate(scene, "InertiaVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyInertiaVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyInertiaVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyConstraintFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyConstraintDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyTriggerVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerVerified());
var entity = prefab.Instantiate(scene, "ConstraintCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyConstraintCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyConstraintPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyConstraintIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyRaycastCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCompact());
var entity = prefab.Instantiate(scene, "ConstraintFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyConstraintFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyConstraintBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyConstraintVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyRaycastFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastFast());
var entity = prefab.Instantiate(scene, "ConstraintPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyConstraintPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyConstraintCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyTriggerCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyRaycastPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastPooled());
var entity = prefab.Instantiate(scene, "ConstraintBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyConstraintBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyConstraintStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyTriggerFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyRaycastBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastBatched());
var entity = prefab.Instantiate(scene, "ConstraintCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyConstraintCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyConstraintShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyTriggerPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyRaycastCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCached());
var entity = prefab.Instantiate(scene, "ConstraintStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyConstraintStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyConstraintDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyTriggerBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyRaycastStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastStreamed());
var entity = prefab.Instantiate(scene, "ConstraintShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyConstraintShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyConstraintIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyTriggerCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyRaycastShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastShared());
var entity = prefab.Instantiate(scene, "ConstraintDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyConstraintDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyConstraintVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyTriggerStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyRaycastDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic());
var entity = prefab.Instantiate(scene, "ConstraintIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyConstraintIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ConstraintVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Constraint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyConstraintVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyTriggerCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyTriggerShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyRaycastIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ConstraintVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyConstraintVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastIncremental());
var entity = prefab.Instantiate(scene, "ConstraintVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyConstraintVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyConstraintVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyTriggerFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyTriggerDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyRaycastVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastVerified());
var entity = prefab.Instantiate(scene, "TriggerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyTriggerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyTriggerPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyTriggerIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyBuoyancyCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact());
var entity = prefab.Instantiate(scene, "TriggerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyTriggerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyTriggerBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyTriggerVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyBuoyancyFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyFast());
var entity = prefab.Instantiate(scene, "TriggerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyTriggerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyTriggerCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyRaycastCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyBuoyancyPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled());
var entity = prefab.Instantiate(scene, "TriggerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyTriggerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyTriggerStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyRaycastFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyBuoyancyBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched());
var entity = prefab.Instantiate(scene, "TriggerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyTriggerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyTriggerShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyRaycastPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyBuoyancyCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCached());
var entity = prefab.Instantiate(scene, "TriggerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyTriggerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyTriggerDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyRaycastBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyBuoyancyStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed());
var entity = prefab.Instantiate(scene, "TriggerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyTriggerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyTriggerIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyRaycastCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyBuoyancyShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyShared());
var entity = prefab.Instantiate(scene, "TriggerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyTriggerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyTriggerVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyRaycastStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyBuoyancyDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic());
var entity = prefab.Instantiate(scene, "TriggerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyTriggerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyTriggerVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyRaycastCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyRaycastShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyBuoyancyIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyTriggerVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental());
var entity = prefab.Instantiate(scene, "TriggerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyTriggerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyTriggerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyRaycastFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyRaycastDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyBuoyancyVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified());
var entity = prefab.Instantiate(scene, "RaycastCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRaycastCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyRaycastPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyRaycastIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhySoftBodyCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCompact());
var entity = prefab.Instantiate(scene, "RaycastFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRaycastFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyRaycastBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyRaycastVerified` | 强校验 | 125 | 状态记录 |
| `BkPhySoftBodyFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyFast());
var entity = prefab.Instantiate(scene, "RaycastPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRaycastPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyRaycastCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyBuoyancyCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhySoftBodyPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyPooled());
var entity = prefab.Instantiate(scene, "RaycastBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyRaycastBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyRaycastStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyBuoyancyFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhySoftBodyBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyBatched());
var entity = prefab.Instantiate(scene, "RaycastCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRaycastCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyRaycastShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyBuoyancyPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhySoftBodyCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCached());
var entity = prefab.Instantiate(scene, "RaycastStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRaycastStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyRaycastDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyBuoyancyBatched` | 批处理 | 70 | 状态记录 |
| `BkPhySoftBodyStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed());
var entity = prefab.Instantiate(scene, "RaycastShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRaycastShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyRaycastIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyBuoyancyCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhySoftBodyShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyShared());
var entity = prefab.Instantiate(scene, "RaycastDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyRaycastDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyRaycastVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyBuoyancyStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhySoftBodyDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic());
var entity = prefab.Instantiate(scene, "RaycastIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyRaycastIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RaycastVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Raycast 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyRaycastVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyBuoyancyCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyBuoyancyShared` | 共享配置 | 54 | 状态记录 |
| `BkPhySoftBodyIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RaycastVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRaycastVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental());
var entity = prefab.Instantiate(scene, "RaycastVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyRaycastVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyRaycastVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyBuoyancyFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyBuoyancyDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhySoftBodyVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyVerified());
var entity = prefab.Instantiate(scene, "BuoyancyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyBuoyancyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyBuoyancyPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyBuoyancyIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyClothCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCompact());
var entity = prefab.Instantiate(scene, "BuoyancyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBuoyancyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyBuoyancyBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyBuoyancyVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyClothFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothFast());
var entity = prefab.Instantiate(scene, "BuoyancyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBuoyancyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyBuoyancyCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhySoftBodyCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyClothPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothPooled());
var entity = prefab.Instantiate(scene, "BuoyancyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyBuoyancyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyBuoyancyStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhySoftBodyFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyClothBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothBatched());
var entity = prefab.Instantiate(scene, "BuoyancyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyBuoyancyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyBuoyancyShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhySoftBodyPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyClothCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCached());
var entity = prefab.Instantiate(scene, "BuoyancyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBuoyancyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyBuoyancyDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhySoftBodyBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyClothStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothStreamed());
var entity = prefab.Instantiate(scene, "BuoyancyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBuoyancyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyBuoyancyIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhySoftBodyCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyClothShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothShared());
var entity = prefab.Instantiate(scene, "BuoyancyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyBuoyancyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyBuoyancyVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhySoftBodyStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyClothDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothDeterministic());
var entity = prefab.Instantiate(scene, "BuoyancyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyBuoyancyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuoyancyVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Buoyancy 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBuoyancyVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhySoftBodyCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhySoftBodyShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyClothIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuoyancyVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothIncremental());
var entity = prefab.Instantiate(scene, "BuoyancyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBuoyancyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhySoftBodyFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhySoftBodyDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyClothVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothVerified());
var entity = prefab.Instantiate(scene, "SoftBodyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySoftBodyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhySoftBodyPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhySoftBodyIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyFluidCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCompact());
var entity = prefab.Instantiate(scene, "SoftBodyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySoftBodyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhySoftBodyBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhySoftBodyVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyFluidFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidFast());
var entity = prefab.Instantiate(scene, "SoftBodyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySoftBodyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyBatched`

**目标**：用「批处理」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhySoftBodyCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyClothCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyFluidPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidPooled());
var entity = prefab.Instantiate(scene, "SoftBodyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhySoftBodyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhySoftBodyStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyClothFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyFluidBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidBatched());
var entity = prefab.Instantiate(scene, "SoftBodyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySoftBodyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhySoftBodyShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyClothPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyFluidCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCached());
var entity = prefab.Instantiate(scene, "SoftBodyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySoftBodyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyShared`

**目标**：用「共享配置」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhySoftBodyDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyClothBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyFluidStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidStreamed());
var entity = prefab.Instantiate(scene, "SoftBodyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySoftBodyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhySoftBodyIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyClothCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyFluidShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidShared());
var entity = prefab.Instantiate(scene, "SoftBodyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySoftBodyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhySoftBodyVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyClothStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyFluidDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidDeterministic());
var entity = prefab.Instantiate(scene, "SoftBodyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhySoftBodyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SoftBodyVerified`

**目标**：用「强校验」策略搭建 Physics 域的 SoftBody 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySoftBodyVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyClothCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyClothShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyFluidIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SoftBodyVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySoftBodyVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidIncremental());
var entity = prefab.Instantiate(scene, "SoftBodyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySoftBodyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySoftBodyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyClothFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyClothDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyFluidVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidVerified());
var entity = prefab.Instantiate(scene, "ClothCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyClothCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyClothPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyClothIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyContactCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCompact());
var entity = prefab.Instantiate(scene, "ClothFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyClothFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyClothBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyClothVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyContactFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactFast());
var entity = prefab.Instantiate(scene, "ClothPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyClothPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyClothCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyFluidCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyContactPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactPooled());
var entity = prefab.Instantiate(scene, "ClothBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyClothBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyClothStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyFluidFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyContactBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactBatched());
var entity = prefab.Instantiate(scene, "ClothCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyClothCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyClothShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyFluidPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyContactCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCached());
var entity = prefab.Instantiate(scene, "ClothStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyClothStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyClothDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyFluidBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyContactStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactStreamed());
var entity = prefab.Instantiate(scene, "ClothShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyClothShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyClothIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyFluidCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyContactShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactShared());
var entity = prefab.Instantiate(scene, "ClothDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyClothDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyClothVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyFluidStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyContactDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactDeterministic());
var entity = prefab.Instantiate(scene, "ClothIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyClothIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClothVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Cloth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyClothVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyFluidCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyFluidShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyContactIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClothVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyClothVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactIncremental());
var entity = prefab.Instantiate(scene, "ClothVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyClothVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyClothVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyFluidFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyFluidDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyContactVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactVerified());
var entity = prefab.Instantiate(scene, "FluidCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyFluidCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyFluidPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyFluidIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhySolverCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCompact());
var entity = prefab.Instantiate(scene, "FluidFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFluidFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyFluidBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyFluidVerified` | 强校验 | 125 | 状态记录 |
| `BkPhySolverFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverFast());
var entity = prefab.Instantiate(scene, "FluidPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFluidPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyFluidCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyContactCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhySolverPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverPooled());
var entity = prefab.Instantiate(scene, "FluidBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyFluidBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyFluidStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyContactFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhySolverBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverBatched());
var entity = prefab.Instantiate(scene, "FluidCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyFluidCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyFluidShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyContactPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhySolverCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCached());
var entity = prefab.Instantiate(scene, "FluidStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFluidStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyFluidDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyContactBatched` | 批处理 | 70 | 状态记录 |
| `BkPhySolverStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverStreamed());
var entity = prefab.Instantiate(scene, "FluidShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFluidShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyFluidIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyContactCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhySolverShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverShared());
var entity = prefab.Instantiate(scene, "FluidDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyFluidDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyFluidVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyContactStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhySolverDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverDeterministic());
var entity = prefab.Instantiate(scene, "FluidIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyFluidIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FluidVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Fluid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyFluidVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyContactCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyContactShared` | 共享配置 | 54 | 状态记录 |
| `BkPhySolverIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FluidVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyFluidVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverIncremental());
var entity = prefab.Instantiate(scene, "FluidVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyFluidVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyFluidVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyContactFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyContactDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhySolverVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverVerified());
var entity = prefab.Instantiate(scene, "ContactCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyContactCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyContactPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyContactIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyBroadphaseCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact());
var entity = prefab.Instantiate(scene, "ContactFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyContactFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyContactBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyContactVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyBroadphaseFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseFast());
var entity = prefab.Instantiate(scene, "ContactPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyContactPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyContactCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhySolverCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyBroadphasePooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphasePooled());
var entity = prefab.Instantiate(scene, "ContactBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyContactBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyContactStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhySolverFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyBroadphaseBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched());
var entity = prefab.Instantiate(scene, "ContactCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyContactCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyContactShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhySolverPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyBroadphaseCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCached());
var entity = prefab.Instantiate(scene, "ContactStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyContactStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyContactDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhySolverBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyBroadphaseStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed());
var entity = prefab.Instantiate(scene, "ContactShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyContactShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyContactIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhySolverCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyBroadphaseShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseShared());
var entity = prefab.Instantiate(scene, "ContactDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyContactDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyContactVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhySolverStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyBroadphaseDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic());
var entity = prefab.Instantiate(scene, "ContactIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyContactIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ContactVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Contact 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyContactVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhySolverCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhySolverShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyBroadphaseIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ContactVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyContactVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental());
var entity = prefab.Instantiate(scene, "ContactVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyContactVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyContactVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhySolverFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhySolverDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyBroadphaseVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified());
var entity = prefab.Instantiate(scene, "SolverCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySolverCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhySolverPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhySolverIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyMotorCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCompact());
var entity = prefab.Instantiate(scene, "SolverFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySolverFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhySolverBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhySolverVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyMotorFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorFast());
var entity = prefab.Instantiate(scene, "SolverPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySolverPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhySolverCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyBroadphaseCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyMotorPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorPooled());
var entity = prefab.Instantiate(scene, "SolverBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhySolverBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhySolverStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyBroadphaseFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyMotorBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorBatched());
var entity = prefab.Instantiate(scene, "SolverCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySolverCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhySolverShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyBroadphasePooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyMotorCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphasePooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCached());
var entity = prefab.Instantiate(scene, "SolverStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySolverStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhySolverDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyBroadphaseBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyMotorStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorStreamed());
var entity = prefab.Instantiate(scene, "SolverShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySolverShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhySolverIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyBroadphaseCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyMotorShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorShared());
var entity = prefab.Instantiate(scene, "SolverDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhySolverDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhySolverVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyBroadphaseStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyMotorDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorDeterministic());
var entity = prefab.Instantiate(scene, "SolverIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhySolverIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SolverVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Solver 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhySolverVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyBroadphaseCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyBroadphaseShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyMotorIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SolverVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhySolverVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorIncremental());
var entity = prefab.Instantiate(scene, "SolverVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhySolverVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhySolverVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyBroadphaseFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyBroadphaseDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyMotorVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorVerified());
var entity = prefab.Instantiate(scene, "BroadphaseCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyBroadphaseCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyBroadphasePooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyBroadphaseIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyRigidBodyCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphasePooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact());
var entity = prefab.Instantiate(scene, "BroadphaseFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBroadphaseFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphasePooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphasePooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyBroadphaseBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyBroadphaseVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyRigidBodyFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphasePooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphasePooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyFast());
var entity = prefab.Instantiate(scene, "BroadphasePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphasePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBroadphasePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyBroadphaseCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyMotorCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyRigidBodyPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled());
var entity = prefab.Instantiate(scene, "BroadphaseBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyBroadphaseBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyBroadphaseStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyMotorFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyRigidBodyBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched());
var entity = prefab.Instantiate(scene, "BroadphaseCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyBroadphaseCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyBroadphaseShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyMotorPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyRigidBodyCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCached());
var entity = prefab.Instantiate(scene, "BroadphaseStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBroadphaseStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyBroadphaseDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyMotorBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyRigidBodyStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed());
var entity = prefab.Instantiate(scene, "BroadphaseShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBroadphaseShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyBroadphaseIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyMotorCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyRigidBodyShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyShared());
var entity = prefab.Instantiate(scene, "BroadphaseDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyBroadphaseDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyBroadphaseVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyMotorStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyRigidBodyDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic());
var entity = prefab.Instantiate(scene, "BroadphaseIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyBroadphaseIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BroadphaseVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Broadphase 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyBroadphaseVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyMotorCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyMotorShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyRigidBodyIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BroadphaseVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental());
var entity = prefab.Instantiate(scene, "BroadphaseVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyBroadphaseVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorCompact`

**目标**：用「紧凑布局」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkPhyMotorFast` | 热路径优先 | 76 | 辅助输入 |
| `BkPhyMotorDeterministic` | 确定性 | 90 | 状态记录 |
| `BkPhyRigidBodyVerified` | 强校验 | 125 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorCompact");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified());
var entity = prefab.Instantiate(scene, "MotorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 76 + 90 + 125 = **361 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.166%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyMotorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorFast`

**目标**：用「热路径优先」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkPhyMotorPooled` | 池化复用 | 83 | 辅助输入 |
| `BkPhyMotorIncremental` | 增量更新 | 76 | 状态记录 |
| `BkPhyColliderCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorFast");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCompact());
var entity = prefab.Instantiate(scene, "MotorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 83 + 76 + 70 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMotorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorPooled`

**目标**：用「池化复用」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorPooled` | 池化复用 | 83 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkPhyMotorBatched` | 批处理 | 70 | 辅助输入 |
| `BkPhyMotorVerified` | 强校验 | 125 | 状态记录 |
| `BkPhyColliderFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorPooled");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderFast());
var entity = prefab.Instantiate(scene, "MotorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 83 ticks + 辅助 70 + 125 + 76 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMotorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorBatched`

**目标**：用「批处理」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorBatched` | 批处理 | 70 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkPhyMotorCached` | 缓存结果 | 91 | 辅助输入 |
| `BkPhyRigidBodyCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkPhyColliderPooled` | 池化复用 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorBatched");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderPooled());
var entity = prefab.Instantiate(scene, "MotorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 70 ticks + 辅助 91 + 70 + 83 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkPhyMotorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorCached`

**目标**：用「缓存结果」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorCached` | 缓存结果 | 91 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkPhyMotorStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkPhyRigidBodyFast` | 热路径优先 | 76 | 状态记录 |
| `BkPhyColliderBatched` | 批处理 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorCached");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyFast());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderBatched());
var entity = prefab.Instantiate(scene, "MotorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 91 ticks + 辅助 94 + 76 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyMotorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorStreamed`

**目标**：用「流式加载」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkPhyMotorShared` | 共享配置 | 54 | 辅助输入 |
| `BkPhyRigidBodyPooled` | 池化复用 | 83 | 状态记录 |
| `BkPhyColliderCached` | 缓存结果 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorStreamed");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderCached());
var entity = prefab.Instantiate(scene, "MotorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 94 ticks + 辅助 54 + 83 + 91 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMotorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorShared`

**目标**：用「共享配置」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorShared` | 共享配置 | 54 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkPhyMotorDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkPhyRigidBodyBatched` | 批处理 | 70 | 状态记录 |
| `BkPhyColliderStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorShared");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderStreamed());
var entity = prefab.Instantiate(scene, "MotorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 54 ticks + 辅助 90 + 70 + 94 = **308 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.848%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMotorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorDeterministic`

**目标**：用「确定性」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkPhyMotorIncremental` | 增量更新 | 76 | 辅助输入 |
| `BkPhyRigidBodyCached` | 缓存结果 | 91 | 状态记录 |
| `BkPhyColliderShared` | 共享配置 | 54 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorDeterministic");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorDeterministic());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCached());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderShared());
var entity = prefab.Instantiate(scene, "MotorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 90 ticks + 辅助 76 + 91 + 54 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkPhyMotorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorIncremental`

**目标**：用「增量更新」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorIncremental` | 增量更新 | 76 | 主功能块：只处理变更集，避免全量遍历 |
| `BkPhyMotorVerified` | 强校验 | 125 | 辅助输入 |
| `BkPhyRigidBodyStreamed` | 流式加载 | 94 | 状态记录 |
| `BkPhyColliderDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorIncremental");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorIncremental());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderDeterministic());
var entity = prefab.Instantiate(scene, "MotorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 76 ticks + 辅助 125 + 94 + 90 = **385 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.31%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkPhyMotorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MotorVerified`

**目标**：用「强校验」策略搭建 Physics 域的 Motor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkPhyMotorVerified` | 强校验 | 125 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkPhyRigidBodyCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkPhyRigidBodyShared` | 共享配置 | 54 | 状态记录 |
| `BkPhyColliderIncremental` | 增量更新 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MotorVerified");
prefab.With(new YamaEngine.Bricks.Physics.BkPhyMotorVerified());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyRigidBodyShared());
prefab.With(new YamaEngine.Bricks.Physics.BkPhyColliderIncremental());
var entity = prefab.Instantiate(scene, "MotorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Physics.BkPhyMotorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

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

**预算合计**

- 主块 125 ticks + 辅助 70 + 54 + 76 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkPhyMotorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Physics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

