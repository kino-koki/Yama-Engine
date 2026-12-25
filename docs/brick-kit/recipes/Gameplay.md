# 搭积木食谱 · Gameplay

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

### 场景 `HealthCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamHealthFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamHealthDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamStaminaVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaVerified());
var entity = prefab.Instantiate(scene, "HealthCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthCompact
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamHealthCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamHealthPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamHealthIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamInventoryCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCompact());
var entity = prefab.Instantiate(scene, "HealthFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamHealthFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamHealthBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamHealthVerified` | 强校验 | 122 | 状态记录 |
| `BkGamInventoryFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryFast());
var entity = prefab.Instantiate(scene, "HealthPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthPooled
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamHealthPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamHealthCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamStaminaCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamInventoryPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryPooled());
var entity = prefab.Instantiate(scene, "HealthBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthBatched
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamHealthBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamHealthStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamStaminaFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamInventoryBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryBatched());
var entity = prefab.Instantiate(scene, "HealthCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamHealthCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamHealthShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamStaminaPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamInventoryCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCached());
var entity = prefab.Instantiate(scene, "HealthStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamHealthStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamHealthDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamStaminaBatched` | 批处理 | 61 | 状态记录 |
| `BkGamInventoryStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed());
var entity = prefab.Instantiate(scene, "HealthShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthShared
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamHealthShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamHealthIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamStaminaCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamInventoryShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryShared());
var entity = prefab.Instantiate(scene, "HealthDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamHealthDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamHealthVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamStaminaStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamInventoryDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic());
var entity = prefab.Instantiate(scene, "HealthIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthIncremental
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamHealthIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HealthVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Health 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamHealthVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamStaminaCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamStaminaShared` | 共享配置 | 53 | 状态记录 |
| `BkGamInventoryIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HealthVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental());
var entity = prefab.Instantiate(scene, "HealthVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamHealthVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamHealthVerified
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamHealthVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamStaminaFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamStaminaDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamInventoryVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryVerified());
var entity = prefab.Instantiate(scene, "StaminaCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaCompact
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamStaminaCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamStaminaPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamStaminaIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamQuestCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCompact());
var entity = prefab.Instantiate(scene, "StaminaFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaFast
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStaminaFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamStaminaBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamStaminaVerified` | 强校验 | 122 | 状态记录 |
| `BkGamQuestFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestFast());
var entity = prefab.Instantiate(scene, "StaminaPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaPooled
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStaminaPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamStaminaCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamInventoryCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamQuestPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestPooled());
var entity = prefab.Instantiate(scene, "StaminaBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaBatched
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamStaminaBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamStaminaStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamInventoryFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamQuestBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestBatched());
var entity = prefab.Instantiate(scene, "StaminaCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaCached
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamStaminaCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamStaminaShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamInventoryPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamQuestCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCached());
var entity = prefab.Instantiate(scene, "StaminaStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaStreamed
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStaminaStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamStaminaDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamInventoryBatched` | 批处理 | 61 | 状态记录 |
| `BkGamQuestStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestStreamed());
var entity = prefab.Instantiate(scene, "StaminaShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaShared
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStaminaShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamStaminaIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamInventoryCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamQuestShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestShared());
var entity = prefab.Instantiate(scene, "StaminaDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaDeterministic
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamStaminaDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamStaminaVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamInventoryStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamQuestDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic());
var entity = prefab.Instantiate(scene, "StaminaIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamStaminaIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StaminaVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Stamina 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStaminaVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamInventoryCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamInventoryShared` | 共享配置 | 53 | 状态记录 |
| `BkGamQuestIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StaminaVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestIncremental());
var entity = prefab.Instantiate(scene, "StaminaVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStaminaVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStaminaVerified
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStaminaVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamInventoryFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamInventoryDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamQuestVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestVerified());
var entity = prefab.Instantiate(scene, "InventoryCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryCompact
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamInventoryCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamInventoryPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamInventoryIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamScoreCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCompact());
var entity = prefab.Instantiate(scene, "InventoryFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryFast
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamInventoryFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamInventoryBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamInventoryVerified` | 强校验 | 122 | 状态记录 |
| `BkGamScoreFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreFast());
var entity = prefab.Instantiate(scene, "InventoryPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryPooled
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamInventoryPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamInventoryCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamQuestCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamScorePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScorePooled());
var entity = prefab.Instantiate(scene, "InventoryBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryBatched
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamInventoryBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamInventoryStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamQuestFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamScoreBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreBatched());
var entity = prefab.Instantiate(scene, "InventoryCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamInventoryCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamInventoryShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamQuestPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamScoreCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCached());
var entity = prefab.Instantiate(scene, "InventoryStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamInventoryStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamInventoryDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamQuestBatched` | 批处理 | 61 | 状态记录 |
| `BkGamScoreStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreStreamed());
var entity = prefab.Instantiate(scene, "InventoryShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamInventoryShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamInventoryIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamQuestCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamScoreShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreShared());
var entity = prefab.Instantiate(scene, "InventoryDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryDeterministic
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamInventoryDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamInventoryVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamQuestStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamScoreDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic());
var entity = prefab.Instantiate(scene, "InventoryIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryIncremental
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamInventoryIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InventoryVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Inventory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamInventoryVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamQuestCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamQuestShared` | 共享配置 | 53 | 状态记录 |
| `BkGamScoreIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InventoryVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamInventoryVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreIncremental());
var entity = prefab.Instantiate(scene, "InventoryVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamInventoryVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamInventoryVerified
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamInventoryVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamQuestFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamQuestDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamScoreVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreVerified());
var entity = prefab.Instantiate(scene, "QuestCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestCompact
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamQuestCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamQuestPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamQuestIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamSpawnCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCompact());
var entity = prefab.Instantiate(scene, "QuestFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestFast
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamQuestFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamQuestBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamQuestVerified` | 强校验 | 122 | 状态记录 |
| `BkGamSpawnFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnFast());
var entity = prefab.Instantiate(scene, "QuestPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestPooled
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamQuestPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamQuestCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamScoreCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamSpawnPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnPooled());
var entity = prefab.Instantiate(scene, "QuestBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestBatched
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamQuestBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamQuestStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamScoreFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamSpawnBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnBatched());
var entity = prefab.Instantiate(scene, "QuestCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestCached
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamQuestCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamQuestShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamScorePooled` | 池化复用 | 91 | 状态记录 |
| `BkGamSpawnCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScorePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCached());
var entity = prefab.Instantiate(scene, "QuestStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamQuestStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamQuestDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamScoreBatched` | 批处理 | 61 | 状态记录 |
| `BkGamSpawnStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed());
var entity = prefab.Instantiate(scene, "QuestShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamQuestShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamQuestIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamScoreCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamSpawnShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnShared());
var entity = prefab.Instantiate(scene, "QuestDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamQuestDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamQuestVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamScoreStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamSpawnDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic());
var entity = prefab.Instantiate(scene, "QuestIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestIncremental
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamQuestIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `QuestVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Quest 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamQuestVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamScoreCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamScoreShared` | 共享配置 | 53 | 状态记录 |
| `BkGamSpawnIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("QuestVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamQuestVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental());
var entity = prefab.Instantiate(scene, "QuestVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamQuestVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamQuestVerified
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamQuestVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamScoreFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamScoreDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamSpawnVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnVerified());
var entity = prefab.Instantiate(scene, "ScoreCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreCompact
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamScoreCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamScorePooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamScoreIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamCheckpointCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScorePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact());
var entity = prefab.Instantiate(scene, "ScoreFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreFast
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamScoreFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScorePooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScorePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamScoreBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamScoreVerified` | 强校验 | 122 | 状态记录 |
| `BkGamCheckpointFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScorePooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScorePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointFast());
var entity = prefab.Instantiate(scene, "ScorePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScorePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScorePooled
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamScorePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamScoreCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamSpawnCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamCheckpointPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled());
var entity = prefab.Instantiate(scene, "ScoreBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreBatched
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamScoreBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamScoreStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamSpawnFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamCheckpointBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched());
var entity = prefab.Instantiate(scene, "ScoreCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreCached
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamScoreCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamScoreShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamSpawnPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamCheckpointCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCached());
var entity = prefab.Instantiate(scene, "ScoreStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamScoreStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamScoreDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamSpawnBatched` | 批处理 | 61 | 状态记录 |
| `BkGamCheckpointStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed());
var entity = prefab.Instantiate(scene, "ScoreShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamScoreShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamScoreIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamSpawnCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamCheckpointShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointShared());
var entity = prefab.Instantiate(scene, "ScoreDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamScoreDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamScoreVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamSpawnStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamCheckpointDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic());
var entity = prefab.Instantiate(scene, "ScoreIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreIncremental
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamScoreIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScoreVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Score 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamScoreVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamSpawnCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamSpawnShared` | 共享配置 | 53 | 状态记录 |
| `BkGamCheckpointIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScoreVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamScoreVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental());
var entity = prefab.Instantiate(scene, "ScoreVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamScoreVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamScoreVerified
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamScoreVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamSpawnFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamSpawnDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamCheckpointVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified());
var entity = prefab.Instantiate(scene, "SpawnCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnCompact
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamSpawnCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamSpawnPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamSpawnIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamTimerCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCompact());
var entity = prefab.Instantiate(scene, "SpawnFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnFast
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamSpawnFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamSpawnBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamSpawnVerified` | 强校验 | 122 | 状态记录 |
| `BkGamTimerFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerFast());
var entity = prefab.Instantiate(scene, "SpawnPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnPooled
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamSpawnPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamSpawnCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamCheckpointCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamTimerPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerPooled());
var entity = prefab.Instantiate(scene, "SpawnBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnBatched
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamSpawnBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamSpawnStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamCheckpointFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamTimerBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerBatched());
var entity = prefab.Instantiate(scene, "SpawnCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnCached
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamSpawnCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamSpawnShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamCheckpointPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamTimerCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCached());
var entity = prefab.Instantiate(scene, "SpawnStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamSpawnStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamSpawnDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamCheckpointBatched` | 批处理 | 61 | 状态记录 |
| `BkGamTimerStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerStreamed());
var entity = prefab.Instantiate(scene, "SpawnShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnShared
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamSpawnShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamSpawnIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamCheckpointCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamTimerShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerShared());
var entity = prefab.Instantiate(scene, "SpawnDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamSpawnDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamSpawnVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamCheckpointStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamTimerDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic());
var entity = prefab.Instantiate(scene, "SpawnIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamSpawnIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpawnVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Spawn 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamSpawnVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamCheckpointCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamCheckpointShared` | 共享配置 | 53 | 状态记录 |
| `BkGamTimerIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpawnVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamSpawnVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerIncremental());
var entity = prefab.Instantiate(scene, "SpawnVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamSpawnVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamSpawnVerified
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamSpawnVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamCheckpointFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamCheckpointDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamTimerVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerVerified());
var entity = prefab.Instantiate(scene, "CheckpointCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointCompact
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCheckpointCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamCheckpointPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamCheckpointIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamTriggerCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCompact());
var entity = prefab.Instantiate(scene, "CheckpointFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointFast
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCheckpointFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamCheckpointBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamCheckpointVerified` | 强校验 | 122 | 状态记录 |
| `BkGamTriggerFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerFast());
var entity = prefab.Instantiate(scene, "CheckpointPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCheckpointPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamCheckpointCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamTimerCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamTriggerPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerPooled());
var entity = prefab.Instantiate(scene, "CheckpointBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointBatched
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamCheckpointBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamCheckpointStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamTimerFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamTriggerBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerBatched());
var entity = prefab.Instantiate(scene, "CheckpointCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCheckpointCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamCheckpointShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamTimerPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamTriggerCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCached());
var entity = prefab.Instantiate(scene, "CheckpointStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointStreamed
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCheckpointStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamCheckpointDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamTimerBatched` | 批处理 | 61 | 状态记录 |
| `BkGamTriggerStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed());
var entity = prefab.Instantiate(scene, "CheckpointShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCheckpointShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamCheckpointIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamTimerCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamTriggerShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerShared());
var entity = prefab.Instantiate(scene, "CheckpointDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointDeterministic
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCheckpointDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamCheckpointVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamTimerStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamTriggerDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic());
var entity = prefab.Instantiate(scene, "CheckpointIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamCheckpointIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CheckpointVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Checkpoint 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCheckpointVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamTimerCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamTimerShared` | 共享配置 | 53 | 状态记录 |
| `BkGamTriggerIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CheckpointVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental());
var entity = prefab.Instantiate(scene, "CheckpointVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCheckpointVerified
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCheckpointVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamTimerFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamTimerDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamTriggerVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerVerified());
var entity = prefab.Instantiate(scene, "TimerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerCompact
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamTimerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamTimerPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamTimerIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamRewardCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCompact());
var entity = prefab.Instantiate(scene, "TimerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTimerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamTimerBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamTimerVerified` | 强校验 | 122 | 状态记录 |
| `BkGamRewardFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardFast());
var entity = prefab.Instantiate(scene, "TimerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerPooled
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTimerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamTimerCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamTriggerCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamRewardPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardPooled());
var entity = prefab.Instantiate(scene, "TimerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerBatched
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamTimerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamTimerStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamTriggerFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamRewardBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardBatched());
var entity = prefab.Instantiate(scene, "TimerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamTimerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamTimerShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamTriggerPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamRewardCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCached());
var entity = prefab.Instantiate(scene, "TimerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerStreamed
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTimerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamTimerDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamTriggerBatched` | 批处理 | 61 | 状态记录 |
| `BkGamRewardStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardStreamed());
var entity = prefab.Instantiate(scene, "TimerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerShared
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTimerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamTimerIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamTriggerCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamRewardShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardShared());
var entity = prefab.Instantiate(scene, "TimerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerDeterministic
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamTimerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamTimerVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamTriggerStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamRewardDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic());
var entity = prefab.Instantiate(scene, "TimerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamTimerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTimerVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamTriggerCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamTriggerShared` | 共享配置 | 53 | 状态记录 |
| `BkGamRewardIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTimerVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardIncremental());
var entity = prefab.Instantiate(scene, "TimerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTimerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTimerVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTimerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamTriggerFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamTriggerDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamRewardVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardVerified());
var entity = prefab.Instantiate(scene, "TriggerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerCompact
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamTriggerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamTriggerPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamTriggerIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamCurrencyCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact());
var entity = prefab.Instantiate(scene, "TriggerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerFast
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTriggerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamTriggerBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamTriggerVerified` | 强校验 | 122 | 状态记录 |
| `BkGamCurrencyFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyFast());
var entity = prefab.Instantiate(scene, "TriggerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerPooled
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTriggerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamTriggerCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamRewardCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamCurrencyPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled());
var entity = prefab.Instantiate(scene, "TriggerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerBatched
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamTriggerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamTriggerStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamRewardFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamCurrencyBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched());
var entity = prefab.Instantiate(scene, "TriggerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerCached
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamTriggerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamTriggerShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamRewardPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamCurrencyCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCached());
var entity = prefab.Instantiate(scene, "TriggerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerStreamed
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTriggerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamTriggerDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamRewardBatched` | 批处理 | 61 | 状态记录 |
| `BkGamCurrencyStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed());
var entity = prefab.Instantiate(scene, "TriggerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerShared
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTriggerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamTriggerIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamRewardCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamCurrencyShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyShared());
var entity = prefab.Instantiate(scene, "TriggerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerDeterministic
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamTriggerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamTriggerVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamRewardStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamCurrencyDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic());
var entity = prefab.Instantiate(scene, "TriggerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerIncremental
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamTriggerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TriggerVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Trigger 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamTriggerVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamRewardCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamRewardShared` | 共享配置 | 53 | 状态记录 |
| `BkGamCurrencyIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TriggerVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamTriggerVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental());
var entity = prefab.Instantiate(scene, "TriggerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamTriggerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamTriggerVerified
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamTriggerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamRewardFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamRewardDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamCurrencyVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified());
var entity = prefab.Instantiate(scene, "RewardCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardCompact
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamRewardCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamRewardPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamRewardIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamAbilityCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCompact());
var entity = prefab.Instantiate(scene, "RewardFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardFast
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRewardFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamRewardBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamRewardVerified` | 强校验 | 122 | 状态记录 |
| `BkGamAbilityFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityFast());
var entity = prefab.Instantiate(scene, "RewardPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRewardPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamRewardCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamCurrencyCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamAbilityPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityPooled());
var entity = prefab.Instantiate(scene, "RewardBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardBatched
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamRewardBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamRewardStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamCurrencyFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamAbilityBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityBatched());
var entity = prefab.Instantiate(scene, "RewardCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardCached
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamRewardCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamRewardShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamCurrencyPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamAbilityCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCached());
var entity = prefab.Instantiate(scene, "RewardStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardStreamed
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRewardStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamRewardDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamCurrencyBatched` | 批处理 | 61 | 状态记录 |
| `BkGamAbilityStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed());
var entity = prefab.Instantiate(scene, "RewardShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardShared
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRewardShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamRewardIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamCurrencyCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamAbilityShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityShared());
var entity = prefab.Instantiate(scene, "RewardDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamRewardDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamRewardVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamCurrencyStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamAbilityDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic());
var entity = prefab.Instantiate(scene, "RewardIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardIncremental
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamRewardIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RewardVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Reward 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRewardVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamCurrencyCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamCurrencyShared` | 共享配置 | 53 | 状态记录 |
| `BkGamAbilityIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RewardVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRewardVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental());
var entity = prefab.Instantiate(scene, "RewardVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRewardVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRewardVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRewardVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamCurrencyFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamCurrencyDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamAbilityVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityVerified());
var entity = prefab.Instantiate(scene, "CurrencyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyCompact
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCurrencyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamCurrencyPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamCurrencyIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamCooldownCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCompact());
var entity = prefab.Instantiate(scene, "CurrencyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyFast
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCurrencyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamCurrencyBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamCurrencyVerified` | 强校验 | 122 | 状态记录 |
| `BkGamCooldownFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownFast());
var entity = prefab.Instantiate(scene, "CurrencyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyPooled
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCurrencyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamCurrencyCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamAbilityCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamCooldownPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownPooled());
var entity = prefab.Instantiate(scene, "CurrencyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyBatched
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamCurrencyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamCurrencyStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamAbilityFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamCooldownBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownBatched());
var entity = prefab.Instantiate(scene, "CurrencyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCurrencyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamCurrencyShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamAbilityPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamCooldownCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCached());
var entity = prefab.Instantiate(scene, "CurrencyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCurrencyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamCurrencyDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamAbilityBatched` | 批处理 | 61 | 状态记录 |
| `BkGamCooldownStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed());
var entity = prefab.Instantiate(scene, "CurrencyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCurrencyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamCurrencyIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamAbilityCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamCooldownShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownShared());
var entity = prefab.Instantiate(scene, "CurrencyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCurrencyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamCurrencyVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamAbilityStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamCooldownDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic());
var entity = prefab.Instantiate(scene, "CurrencyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyIncremental
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamCurrencyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurrencyVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Currency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCurrencyVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamAbilityCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamAbilityShared` | 共享配置 | 53 | 状态记录 |
| `BkGamCooldownIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurrencyVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental());
var entity = prefab.Instantiate(scene, "CurrencyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCurrencyVerified
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCurrencyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamAbilityFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamAbilityDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamCooldownVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownVerified());
var entity = prefab.Instantiate(scene, "AbilityCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityCompact
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamAbilityCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamAbilityPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamAbilityIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamBuffCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCompact());
var entity = prefab.Instantiate(scene, "AbilityFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamAbilityFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamAbilityBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamAbilityVerified` | 强校验 | 122 | 状态记录 |
| `BkGamBuffFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffFast());
var entity = prefab.Instantiate(scene, "AbilityPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamAbilityPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamAbilityCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamCooldownCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamBuffPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffPooled());
var entity = prefab.Instantiate(scene, "AbilityBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityBatched
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamAbilityBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamAbilityStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamCooldownFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamBuffBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffBatched());
var entity = prefab.Instantiate(scene, "AbilityCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityCached
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamAbilityCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamAbilityShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamCooldownPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamBuffCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCached());
var entity = prefab.Instantiate(scene, "AbilityStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityStreamed
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamAbilityStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamAbilityDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamCooldownBatched` | 批处理 | 61 | 状态记录 |
| `BkGamBuffStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffStreamed());
var entity = prefab.Instantiate(scene, "AbilityShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityShared
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamAbilityShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamAbilityIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamCooldownCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamBuffShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffShared());
var entity = prefab.Instantiate(scene, "AbilityDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamAbilityDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamAbilityVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamCooldownStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamBuffDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic());
var entity = prefab.Instantiate(scene, "AbilityIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityIncremental
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamAbilityIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AbilityVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Ability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamAbilityVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamCooldownCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamCooldownShared` | 共享配置 | 53 | 状态记录 |
| `BkGamBuffIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AbilityVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamAbilityVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffIncremental());
var entity = prefab.Instantiate(scene, "AbilityVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamAbilityVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamAbilityVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamAbilityVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamCooldownFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamCooldownDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamBuffVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffVerified());
var entity = prefab.Instantiate(scene, "CooldownCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownCompact
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCooldownCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamCooldownPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamCooldownIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamLootCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCompact());
var entity = prefab.Instantiate(scene, "CooldownFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownFast
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCooldownFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamCooldownBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamCooldownVerified` | 强校验 | 122 | 状态记录 |
| `BkGamLootFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootFast());
var entity = prefab.Instantiate(scene, "CooldownPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCooldownPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamCooldownCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamBuffCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamLootPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootPooled());
var entity = prefab.Instantiate(scene, "CooldownBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownBatched
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamCooldownBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamCooldownStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamBuffFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamLootBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootBatched());
var entity = prefab.Instantiate(scene, "CooldownCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownCached
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCooldownCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamCooldownShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamBuffPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamLootCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCached());
var entity = prefab.Instantiate(scene, "CooldownStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCooldownStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamCooldownDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamBuffBatched` | 批处理 | 61 | 状态记录 |
| `BkGamLootStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootStreamed());
var entity = prefab.Instantiate(scene, "CooldownShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownShared
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCooldownShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamCooldownIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamBuffCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamLootShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootShared());
var entity = prefab.Instantiate(scene, "CooldownDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownDeterministic
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCooldownDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamCooldownVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamBuffStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamLootDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootDeterministic());
var entity = prefab.Instantiate(scene, "CooldownIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownIncremental
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamCooldownIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CooldownVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Cooldown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCooldownVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamBuffCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamBuffShared` | 共享配置 | 53 | 状态记录 |
| `BkGamLootIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CooldownVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCooldownVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootIncremental());
var entity = prefab.Instantiate(scene, "CooldownVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCooldownVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCooldownVerified
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCooldownVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamBuffFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamBuffDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamLootVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootVerified());
var entity = prefab.Instantiate(scene, "BuffCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffCompact
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamBuffCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamBuffPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamBuffIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamDialogueCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCompact());
var entity = prefab.Instantiate(scene, "BuffFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamBuffFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamBuffBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamBuffVerified` | 强校验 | 122 | 状态记录 |
| `BkGamDialogueFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueFast());
var entity = prefab.Instantiate(scene, "BuffPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamBuffPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamBuffCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamLootCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamDialoguePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialoguePooled());
var entity = prefab.Instantiate(scene, "BuffBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffBatched
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamBuffBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamBuffStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamLootFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamDialogueBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueBatched());
var entity = prefab.Instantiate(scene, "BuffCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffCached
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamBuffCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamBuffShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamLootPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamDialogueCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCached());
var entity = prefab.Instantiate(scene, "BuffStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffStreamed
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamBuffStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamBuffDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamLootBatched` | 批处理 | 61 | 状态记录 |
| `BkGamDialogueStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed());
var entity = prefab.Instantiate(scene, "BuffShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamBuffShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamBuffIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamLootCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamDialogueShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueShared());
var entity = prefab.Instantiate(scene, "BuffDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffDeterministic
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamBuffDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamBuffVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamLootStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamDialogueDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic());
var entity = prefab.Instantiate(scene, "BuffIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffIncremental
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamBuffIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BuffVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Buff 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamBuffVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamLootCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamLootShared` | 共享配置 | 53 | 状态记录 |
| `BkGamDialogueIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BuffVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamBuffVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental());
var entity = prefab.Instantiate(scene, "BuffVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamBuffVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamBuffVerified
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamBuffVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamLootFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamLootDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamDialogueVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueVerified());
var entity = prefab.Instantiate(scene, "LootCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootCompact
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamLootCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamLootPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamLootIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamCameraCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCompact());
var entity = prefab.Instantiate(scene, "LootFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootFast
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamLootFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamLootBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamLootVerified` | 强校验 | 122 | 状态记录 |
| `BkGamCameraFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraFast());
var entity = prefab.Instantiate(scene, "LootPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootPooled
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamLootPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamLootCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamDialogueCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamCameraPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraPooled());
var entity = prefab.Instantiate(scene, "LootBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootBatched
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamLootBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamLootStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamDialogueFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamCameraBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraBatched());
var entity = prefab.Instantiate(scene, "LootCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootCached
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamLootCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamLootShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamDialoguePooled` | 池化复用 | 91 | 状态记录 |
| `BkGamCameraCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialoguePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCached());
var entity = prefab.Instantiate(scene, "LootStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootStreamed
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamLootStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamLootDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamDialogueBatched` | 批处理 | 61 | 状态记录 |
| `BkGamCameraStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraStreamed());
var entity = prefab.Instantiate(scene, "LootShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamLootShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamLootIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamDialogueCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamCameraShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraShared());
var entity = prefab.Instantiate(scene, "LootDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootDeterministic
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamLootDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamLootVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamDialogueStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamCameraDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic());
var entity = prefab.Instantiate(scene, "LootIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootIncremental
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamLootIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LootVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Loot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamLootVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamDialogueCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamDialogueShared` | 共享配置 | 53 | 状态记录 |
| `BkGamCameraIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LootVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamLootVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraIncremental());
var entity = prefab.Instantiate(scene, "LootVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamLootVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamLootVerified
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamLootVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamDialogueFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamDialogueDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamCameraVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraVerified());
var entity = prefab.Instantiate(scene, "DialogueCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueCompact
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamDialogueCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamDialoguePooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamDialogueIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamRuleCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialoguePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCompact());
var entity = prefab.Instantiate(scene, "DialogueFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueFast
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamDialogueFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialoguePooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialoguePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamDialogueBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamDialogueVerified` | 强校验 | 122 | 状态记录 |
| `BkGamRuleFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialoguePooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialoguePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleFast());
var entity = prefab.Instantiate(scene, "DialoguePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialoguePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialoguePooled
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamDialoguePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamDialogueCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamCameraCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamRulePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRulePooled());
var entity = prefab.Instantiate(scene, "DialogueBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueBatched
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamDialogueBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamDialogueStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamCameraFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamRuleBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleBatched());
var entity = prefab.Instantiate(scene, "DialogueCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueCached
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamDialogueCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamDialogueShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamCameraPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamRuleCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCached());
var entity = prefab.Instantiate(scene, "DialogueStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueStreamed
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamDialogueStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamDialogueDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamCameraBatched` | 批处理 | 61 | 状态记录 |
| `BkGamRuleStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleStreamed());
var entity = prefab.Instantiate(scene, "DialogueShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueShared
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamDialogueShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamDialogueIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamCameraCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamRuleShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleShared());
var entity = prefab.Instantiate(scene, "DialogueDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamDialogueDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamDialogueVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamCameraStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamRuleDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic());
var entity = prefab.Instantiate(scene, "DialogueIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueIncremental
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamDialogueIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamDialogueVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamCameraCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamCameraShared` | 共享配置 | 53 | 状态记录 |
| `BkGamRuleIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamDialogueVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleIncremental());
var entity = prefab.Instantiate(scene, "DialogueVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamDialogueVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamDialogueVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamDialogueVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamCameraFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamCameraDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamRuleVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleVerified());
var entity = prefab.Instantiate(scene, "CameraCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraCompact
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCameraCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamCameraPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamCameraIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamStateCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCompact());
var entity = prefab.Instantiate(scene, "CameraFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraFast
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCameraFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamCameraBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamCameraVerified` | 强校验 | 122 | 状态记录 |
| `BkGamStateFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateFast());
var entity = prefab.Instantiate(scene, "CameraPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraPooled
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCameraPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamCameraCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamRuleCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamStatePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStatePooled());
var entity = prefab.Instantiate(scene, "CameraBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraBatched
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamCameraBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamCameraStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamRuleFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamStateBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateBatched());
var entity = prefab.Instantiate(scene, "CameraCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCameraCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamCameraShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamRulePooled` | 池化复用 | 91 | 状态记录 |
| `BkGamStateCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRulePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCached());
var entity = prefab.Instantiate(scene, "CameraStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraStreamed
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCameraStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamCameraDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamRuleBatched` | 批处理 | 61 | 状态记录 |
| `BkGamStateStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateStreamed());
var entity = prefab.Instantiate(scene, "CameraShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCameraShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamCameraIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamRuleCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamStateShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateShared());
var entity = prefab.Instantiate(scene, "CameraDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamCameraDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamCameraVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamRuleStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamStateDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateDeterministic());
var entity = prefab.Instantiate(scene, "CameraIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraIncremental
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamCameraIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CameraVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Camera 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamCameraVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamRuleCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamRuleShared` | 共享配置 | 53 | 状态记录 |
| `BkGamStateIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CameraVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamCameraVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateIncremental());
var entity = prefab.Instantiate(scene, "CameraVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamCameraVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamCameraVerified
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamCameraVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamRuleFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamRuleDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamStateVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateVerified());
var entity = prefab.Instantiate(scene, "RuleCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleCompact
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamRuleCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamRulePooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamRuleIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamEventCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRulePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCompact());
var entity = prefab.Instantiate(scene, "RuleFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleFast
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRuleFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RulePooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRulePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamRuleBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamRuleVerified` | 强校验 | 122 | 状态记录 |
| `BkGamEventFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RulePooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRulePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventFast());
var entity = prefab.Instantiate(scene, "RulePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRulePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRulePooled
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRulePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamRuleCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamStateCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamEventPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventPooled());
var entity = prefab.Instantiate(scene, "RuleBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleBatched
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamRuleBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamRuleStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamStateFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamEventBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventBatched());
var entity = prefab.Instantiate(scene, "RuleCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamRuleCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamRuleShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamStatePooled` | 池化复用 | 91 | 状态记录 |
| `BkGamEventCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStatePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCached());
var entity = prefab.Instantiate(scene, "RuleStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRuleStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamRuleDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamStateBatched` | 批处理 | 61 | 状态记录 |
| `BkGamEventStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventStreamed());
var entity = prefab.Instantiate(scene, "RuleShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRuleShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamRuleIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamStateCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamEventShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventShared());
var entity = prefab.Instantiate(scene, "RuleDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleDeterministic
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamRuleDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamRuleVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamStateStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamEventDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventDeterministic());
var entity = prefab.Instantiate(scene, "RuleIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleIncremental
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamRuleIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RuleVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Rule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamRuleVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamStateCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamStateShared` | 共享配置 | 53 | 状态记录 |
| `BkGamEventIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RuleVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamRuleVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventIncremental());
var entity = prefab.Instantiate(scene, "RuleVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamRuleVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamRuleVerified
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamRuleVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamStateFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamStateDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamEventVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventVerified());
var entity = prefab.Instantiate(scene, "StateCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateCompact
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamStateCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamStatePooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamStateIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamHealthCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStatePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCompact());
var entity = prefab.Instantiate(scene, "StateFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateFast
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStateFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StatePooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStatePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamStateBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamStateVerified` | 强校验 | 122 | 状态记录 |
| `BkGamHealthFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StatePooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStatePooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthFast());
var entity = prefab.Instantiate(scene, "StatePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStatePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStatePooled
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStatePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamStateCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamEventCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamHealthPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthPooled());
var entity = prefab.Instantiate(scene, "StateBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateBatched
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamStateBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamStateStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamEventFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamHealthBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthBatched());
var entity = prefab.Instantiate(scene, "StateCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateCached
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamStateCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamStateShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamEventPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamHealthCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCached());
var entity = prefab.Instantiate(scene, "StateStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateStreamed
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStateStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamStateDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamEventBatched` | 批处理 | 61 | 状态记录 |
| `BkGamHealthStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthStreamed());
var entity = prefab.Instantiate(scene, "StateShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateShared
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStateShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamStateIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamEventCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamHealthShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthShared());
var entity = prefab.Instantiate(scene, "StateDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateDeterministic
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamStateDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamStateVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamEventStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamHealthDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic());
var entity = prefab.Instantiate(scene, "StateIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateIncremental
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamStateIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamStateVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamEventCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamEventShared` | 共享配置 | 53 | 状态记录 |
| `BkGamHealthIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStateVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthIncremental());
var entity = prefab.Instantiate(scene, "StateVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamStateVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamStateVerified
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamStateVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventCompact`

**目标**：用「紧凑布局」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventCompact` | 紧凑布局 | 77 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkGamEventFast` | 热路径优先 | 76 | 辅助输入 |
| `BkGamEventDeterministic` | 确定性 | 85 | 状态记录 |
| `BkGamHealthVerified` | 强校验 | 122 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventCompact");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthVerified());
var entity = prefab.Instantiate(scene, "EventCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventCompact
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PackFlags=0
```

**预算合计**

- 主块 77 ticks + 辅助 76 + 85 + 122 = **360 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.16%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamEventCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventFast`

**目标**：用「热路径优先」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventFast` | 热路径优先 | 76 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkGamEventPooled` | 池化复用 | 91 | 辅助输入 |
| `BkGamEventIncremental` | 增量更新 | 81 | 状态记录 |
| `BkGamStaminaCompact` | 紧凑布局 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventFast");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCompact());
var entity = prefab.Instantiate(scene, "EventFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventFast
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
InlineBudget=8
```

**预算合计**

- 主块 76 ticks + 辅助 91 + 81 + 77 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamEventFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventPooled`

**目标**：用「池化复用」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkGamEventBatched` | 批处理 | 61 | 辅助输入 |
| `BkGamEventVerified` | 强校验 | 122 | 状态记录 |
| `BkGamStaminaFast` | 热路径优先 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventPooled");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaFast());
var entity = prefab.Instantiate(scene, "EventPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 61 + 122 + 76 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamEventPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventBatched`

**目标**：用「批处理」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventBatched` | 批处理 | 61 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkGamEventCached` | 缓存结果 | 100 | 辅助输入 |
| `BkGamHealthCompact` | 紧凑布局 | 77 | 状态记录 |
| `BkGamStaminaPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventBatched");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaPooled());
var entity = prefab.Instantiate(scene, "EventBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventBatched
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 61 ticks + 辅助 100 + 77 + 91 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkGamEventBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventCached`

**目标**：用「缓存结果」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkGamEventStreamed` | 流式加载 | 103 | 辅助输入 |
| `BkGamHealthFast` | 热路径优先 | 76 | 状态记录 |
| `BkGamStaminaBatched` | 批处理 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventCached");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthFast());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaBatched());
var entity = prefab.Instantiate(scene, "EventCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 103 + 76 + 61 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamEventCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventStreamed`

**目标**：用「流式加载」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventStreamed` | 流式加载 | 103 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkGamEventShared` | 共享配置 | 53 | 辅助输入 |
| `BkGamHealthPooled` | 池化复用 | 91 | 状态记录 |
| `BkGamStaminaCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventStreamed");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthPooled());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaCached());
var entity = prefab.Instantiate(scene, "EventStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventStreamed
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 103 ticks + 辅助 53 + 91 + 100 = **347 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.082%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamEventStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventShared`

**目标**：用「共享配置」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkGamEventDeterministic` | 确定性 | 85 | 辅助输入 |
| `BkGamHealthBatched` | 批处理 | 61 | 状态记录 |
| `BkGamStaminaStreamed` | 流式加载 | 103 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventShared");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthBatched());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed());
var entity = prefab.Instantiate(scene, "EventShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventShared
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 85 + 61 + 103 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamEventShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventDeterministic`

**目标**：用「确定性」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventDeterministic` | 确定性 | 85 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkGamEventIncremental` | 增量更新 | 81 | 辅助输入 |
| `BkGamHealthCached` | 缓存结果 | 100 | 状态记录 |
| `BkGamStaminaShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventDeterministic");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventDeterministic());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCached());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaShared());
var entity = prefab.Instantiate(scene, "EventDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventDeterministic
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 85 ticks + 辅助 81 + 100 + 53 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkGamEventDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventIncremental`

**目标**：用「增量更新」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventIncremental` | 增量更新 | 81 | 主功能块：只处理变更集，避免全量遍历 |
| `BkGamEventVerified` | 强校验 | 122 | 辅助输入 |
| `BkGamHealthStreamed` | 流式加载 | 103 | 状态记录 |
| `BkGamStaminaDeterministic` | 确定性 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventIncremental");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventIncremental());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthStreamed());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic());
var entity = prefab.Instantiate(scene, "EventIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

**预算合计**

- 主块 81 ticks + 辅助 122 + 103 + 85 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkGamEventIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventVerified`

**目标**：用「强校验」策略搭建 Gameplay 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkGamEventVerified` | 强校验 | 122 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkGamHealthCompact` | 紧凑布局 | 77 | 辅助输入 |
| `BkGamHealthShared` | 共享配置 | 53 | 状态记录 |
| `BkGamStaminaIncremental` | 增量更新 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventVerified");
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamEventVerified());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthCompact());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamHealthShared());
prefab.With(new YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental());
var entity = prefab.Instantiate(scene, "EventVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Gameplay.BkGamEventVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkGamEventVerified
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

**预算合计**

- 主块 122 ticks + 辅助 77 + 53 + 81 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkGamEventVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Gameplay_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

