# 搭积木食谱 · Network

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

### 场景 `ReplicateCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetReplicateFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetReplicateDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetPredictionVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionVerified());
var entity = prefab.Instantiate(scene, "ReplicateCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetReplicateCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetReplicatePooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetReplicateIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetLagCompCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicatePooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCompact());
var entity = prefab.Instantiate(scene, "ReplicateFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateFast
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReplicateFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicatePooled`

**目标**：用「池化复用」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicatePooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetReplicateBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetReplicateVerified` | 强校验 | 120 | 状态记录 |
| `BkNetLagCompFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicatePooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicatePooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompFast());
var entity = prefab.Instantiate(scene, "ReplicatePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicatePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicatePooled
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReplicatePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateBatched`

**目标**：用「批处理」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetReplicateCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetPredictionCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetLagCompPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompPooled());
var entity = prefab.Instantiate(scene, "ReplicateBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateBatched
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetReplicateBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetReplicateStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetPredictionFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetLagCompBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompBatched());
var entity = prefab.Instantiate(scene, "ReplicateCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetReplicateCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetReplicateShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetPredictionPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetLagCompCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCached());
var entity = prefab.Instantiate(scene, "ReplicateStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateStreamed
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReplicateStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateShared`

**目标**：用「共享配置」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetReplicateDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetPredictionBatched` | 批处理 | 76 | 状态记录 |
| `BkNetLagCompStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompStreamed());
var entity = prefab.Instantiate(scene, "ReplicateShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateShared
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReplicateShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetReplicateIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetPredictionCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetLagCompShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompShared());
var entity = prefab.Instantiate(scene, "ReplicateDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateDeterministic
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetReplicateDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetReplicateVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetPredictionStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetLagCompDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompDeterministic());
var entity = prefab.Instantiate(scene, "ReplicateIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateIncremental
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetReplicateIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReplicateVerified`

**目标**：用「强校验」策略搭建 Network 域的 Replicate 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReplicateVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetPredictionCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetPredictionShared` | 共享配置 | 68 | 状态记录 |
| `BkNetLagCompIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReplicateVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompIncremental());
var entity = prefab.Instantiate(scene, "ReplicateVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReplicateVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReplicateVerified
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReplicateVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetPredictionFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetPredictionDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetLagCompVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompVerified());
var entity = prefab.Instantiate(scene, "PredictionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionCompact
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetPredictionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetPredictionPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetPredictionIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetSnapshotCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCompact());
var entity = prefab.Instantiate(scene, "PredictionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionFast
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPredictionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetPredictionBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetPredictionVerified` | 强校验 | 120 | 状态记录 |
| `BkNetSnapshotFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotFast());
var entity = prefab.Instantiate(scene, "PredictionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionPooled
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPredictionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionBatched`

**目标**：用「批处理」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetPredictionCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetLagCompCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetSnapshotPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotPooled());
var entity = prefab.Instantiate(scene, "PredictionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionBatched
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetPredictionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetPredictionStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetLagCompFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetSnapshotBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotBatched());
var entity = prefab.Instantiate(scene, "PredictionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionCached
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetPredictionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetPredictionShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetLagCompPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetSnapshotCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCached());
var entity = prefab.Instantiate(scene, "PredictionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionStreamed
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPredictionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionShared`

**目标**：用「共享配置」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetPredictionDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetLagCompBatched` | 批处理 | 76 | 状态记录 |
| `BkNetSnapshotStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotStreamed());
var entity = prefab.Instantiate(scene, "PredictionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionShared
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPredictionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetPredictionIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetLagCompCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetSnapshotShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotShared());
var entity = prefab.Instantiate(scene, "PredictionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionDeterministic
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetPredictionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetPredictionVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetLagCompStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetSnapshotDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotDeterministic());
var entity = prefab.Instantiate(scene, "PredictionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionIncremental
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetPredictionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PredictionVerified`

**目标**：用「强校验」策略搭建 Network 域的 Prediction 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPredictionVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetLagCompCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetLagCompShared` | 共享配置 | 68 | 状态记录 |
| `BkNetSnapshotIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PredictionVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotIncremental());
var entity = prefab.Instantiate(scene, "PredictionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPredictionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPredictionVerified
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPredictionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetLagCompFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetLagCompDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetSnapshotVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotVerified());
var entity = prefab.Instantiate(scene, "LagCompCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetLagCompCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompFast`

**目标**：用「热路径优先」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetLagCompPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetLagCompIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetInterpolationCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCompact());
var entity = prefab.Instantiate(scene, "LagCompFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompFast
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLagCompFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompPooled`

**目标**：用「池化复用」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetLagCompBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetLagCompVerified` | 强校验 | 120 | 状态记录 |
| `BkNetInterpolationFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationFast());
var entity = prefab.Instantiate(scene, "LagCompPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompPooled
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLagCompPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompBatched`

**目标**：用「批处理」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetLagCompCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetSnapshotCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetInterpolationPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationPooled());
var entity = prefab.Instantiate(scene, "LagCompBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompBatched
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetLagCompBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompCached`

**目标**：用「缓存结果」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetLagCompStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetSnapshotFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetInterpolationBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationBatched());
var entity = prefab.Instantiate(scene, "LagCompCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompCached
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetLagCompCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetLagCompShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetSnapshotPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetInterpolationCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCached());
var entity = prefab.Instantiate(scene, "LagCompStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompStreamed
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLagCompStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompShared`

**目标**：用「共享配置」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetLagCompDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetSnapshotBatched` | 批处理 | 76 | 状态记录 |
| `BkNetInterpolationStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationStreamed());
var entity = prefab.Instantiate(scene, "LagCompShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompShared
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLagCompShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetLagCompIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetSnapshotCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetInterpolationShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationShared());
var entity = prefab.Instantiate(scene, "LagCompDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompDeterministic
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetLagCompDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetLagCompVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetSnapshotStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetInterpolationDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationDeterministic());
var entity = prefab.Instantiate(scene, "LagCompIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompIncremental
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetLagCompIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LagCompVerified`

**目标**：用「强校验」策略搭建 Network 域的 LagComp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLagCompVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetSnapshotCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetSnapshotShared` | 共享配置 | 68 | 状态记录 |
| `BkNetInterpolationIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LagCompVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetLagCompVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationIncremental());
var entity = prefab.Instantiate(scene, "LagCompVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLagCompVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLagCompVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLagCompVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetSnapshotFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetSnapshotDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetInterpolationVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationVerified());
var entity = prefab.Instantiate(scene, "SnapshotCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotCompact
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSnapshotCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetSnapshotPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetSnapshotIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetAuthorityCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCompact());
var entity = prefab.Instantiate(scene, "SnapshotFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotFast
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSnapshotFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetSnapshotBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetSnapshotVerified` | 强校验 | 120 | 状态记录 |
| `BkNetAuthorityFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityFast());
var entity = prefab.Instantiate(scene, "SnapshotPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotPooled
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSnapshotPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotBatched`

**目标**：用「批处理」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetSnapshotCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetInterpolationCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetAuthorityPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityPooled());
var entity = prefab.Instantiate(scene, "SnapshotBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotBatched
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetSnapshotBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetSnapshotStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetInterpolationFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetAuthorityBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityBatched());
var entity = prefab.Instantiate(scene, "SnapshotCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotCached
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSnapshotCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetSnapshotShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetInterpolationPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetAuthorityCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCached());
var entity = prefab.Instantiate(scene, "SnapshotStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSnapshotStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotShared`

**目标**：用「共享配置」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetSnapshotDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetInterpolationBatched` | 批处理 | 76 | 状态记录 |
| `BkNetAuthorityStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityStreamed());
var entity = prefab.Instantiate(scene, "SnapshotShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotShared
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSnapshotShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetSnapshotIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetInterpolationCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetAuthorityShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityShared());
var entity = prefab.Instantiate(scene, "SnapshotDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotDeterministic
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSnapshotDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetSnapshotVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetInterpolationStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetAuthorityDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityDeterministic());
var entity = prefab.Instantiate(scene, "SnapshotIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetSnapshotIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotVerified`

**目标**：用「强校验」策略搭建 Network 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSnapshotVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetInterpolationCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetInterpolationShared` | 共享配置 | 68 | 状态记录 |
| `BkNetAuthorityIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityIncremental());
var entity = prefab.Instantiate(scene, "SnapshotVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSnapshotVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSnapshotVerified
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSnapshotVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetInterpolationFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetInterpolationDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetAuthorityVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityVerified());
var entity = prefab.Instantiate(scene, "InterpolationCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationCompact
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetInterpolationCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetInterpolationPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetInterpolationIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetSessionCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCompact());
var entity = prefab.Instantiate(scene, "InterpolationFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationFast
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetInterpolationFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetInterpolationBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetInterpolationVerified` | 强校验 | 120 | 状态记录 |
| `BkNetSessionFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionFast());
var entity = prefab.Instantiate(scene, "InterpolationPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationPooled
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetInterpolationPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationBatched`

**目标**：用「批处理」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetInterpolationCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetAuthorityCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetSessionPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionPooled());
var entity = prefab.Instantiate(scene, "InterpolationBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationBatched
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetInterpolationBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetInterpolationStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetAuthorityFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetSessionBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionBatched());
var entity = prefab.Instantiate(scene, "InterpolationCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationCached
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetInterpolationCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetInterpolationShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetAuthorityPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetSessionCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCached());
var entity = prefab.Instantiate(scene, "InterpolationStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationStreamed
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetInterpolationStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationShared`

**目标**：用「共享配置」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetInterpolationDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetAuthorityBatched` | 批处理 | 76 | 状态记录 |
| `BkNetSessionStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionStreamed());
var entity = prefab.Instantiate(scene, "InterpolationShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationShared
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetInterpolationShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetInterpolationIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetAuthorityCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetSessionShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionShared());
var entity = prefab.Instantiate(scene, "InterpolationDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationDeterministic
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetInterpolationDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetInterpolationVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetAuthorityStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetSessionDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionDeterministic());
var entity = prefab.Instantiate(scene, "InterpolationIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetInterpolationIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InterpolationVerified`

**目标**：用「强校验」策略搭建 Network 域的 Interpolation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetInterpolationVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetAuthorityCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetAuthorityShared` | 共享配置 | 68 | 状态记录 |
| `BkNetSessionIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InterpolationVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetInterpolationVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionIncremental());
var entity = prefab.Instantiate(scene, "InterpolationVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetInterpolationVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetInterpolationVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetInterpolationVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetAuthorityFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetAuthorityDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetSessionVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionVerified());
var entity = prefab.Instantiate(scene, "AuthorityCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetAuthorityCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetAuthorityPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetAuthorityIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetChannelCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCompact());
var entity = prefab.Instantiate(scene, "AuthorityFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityFast
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetAuthorityFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetAuthorityBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetAuthorityVerified` | 强校验 | 120 | 状态记录 |
| `BkNetChannelFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelFast());
var entity = prefab.Instantiate(scene, "AuthorityPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityPooled
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetAuthorityPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityBatched`

**目标**：用「批处理」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetAuthorityCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetSessionCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetChannelPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelPooled());
var entity = prefab.Instantiate(scene, "AuthorityBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityBatched
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetAuthorityBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetAuthorityStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetSessionFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetChannelBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelBatched());
var entity = prefab.Instantiate(scene, "AuthorityCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityCached
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetAuthorityCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetAuthorityShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetSessionPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetChannelCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCached());
var entity = prefab.Instantiate(scene, "AuthorityStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityStreamed
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetAuthorityStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityShared`

**目标**：用「共享配置」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetAuthorityDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetSessionBatched` | 批处理 | 76 | 状态记录 |
| `BkNetChannelStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelStreamed());
var entity = prefab.Instantiate(scene, "AuthorityShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityShared
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetAuthorityShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetAuthorityIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetSessionCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetChannelShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelShared());
var entity = prefab.Instantiate(scene, "AuthorityDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityDeterministic
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetAuthorityDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetAuthorityVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetSessionStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetChannelDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelDeterministic());
var entity = prefab.Instantiate(scene, "AuthorityIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetAuthorityIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AuthorityVerified`

**目标**：用「强校验」策略搭建 Network 域的 Authority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetAuthorityVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetSessionCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetSessionShared` | 共享配置 | 68 | 状态记录 |
| `BkNetChannelIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AuthorityVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetAuthorityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelIncremental());
var entity = prefab.Instantiate(scene, "AuthorityVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetAuthorityVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetAuthorityVerified
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetAuthorityVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetSessionFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetSessionDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetChannelVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelVerified());
var entity = prefab.Instantiate(scene, "SessionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionCompact
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSessionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetSessionPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetSessionIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetBandwidthCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCompact());
var entity = prefab.Instantiate(scene, "SessionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionFast
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSessionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetSessionBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetSessionVerified` | 强校验 | 120 | 状态记录 |
| `BkNetBandwidthFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthFast());
var entity = prefab.Instantiate(scene, "SessionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionPooled
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSessionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionBatched`

**目标**：用「批处理」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetSessionCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetChannelCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetBandwidthPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthPooled());
var entity = prefab.Instantiate(scene, "SessionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionBatched
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetSessionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetSessionStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetChannelFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetBandwidthBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthBatched());
var entity = prefab.Instantiate(scene, "SessionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionCached
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSessionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetSessionShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetChannelPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetBandwidthCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCached());
var entity = prefab.Instantiate(scene, "SessionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionStreamed
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSessionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionShared`

**目标**：用「共享配置」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetSessionDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetChannelBatched` | 批处理 | 76 | 状态记录 |
| `BkNetBandwidthStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthStreamed());
var entity = prefab.Instantiate(scene, "SessionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionShared
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSessionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetSessionIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetChannelCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetBandwidthShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthShared());
var entity = prefab.Instantiate(scene, "SessionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionDeterministic
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSessionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetSessionVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetChannelStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetBandwidthDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthDeterministic());
var entity = prefab.Instantiate(scene, "SessionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionIncremental
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetSessionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SessionVerified`

**目标**：用「强校验」策略搭建 Network 域的 Session 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSessionVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetChannelCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetChannelShared` | 共享配置 | 68 | 状态记录 |
| `BkNetBandwidthIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SessionVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetSessionVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthIncremental());
var entity = prefab.Instantiate(scene, "SessionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSessionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSessionVerified
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSessionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetChannelFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetChannelDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetBandwidthVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthVerified());
var entity = prefab.Instantiate(scene, "ChannelCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelCompact
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetChannelCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetChannelPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetChannelIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetLatencyCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCompact());
var entity = prefab.Instantiate(scene, "ChannelFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelFast
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetChannelFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetChannelBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetChannelVerified` | 强校验 | 120 | 状态记录 |
| `BkNetLatencyFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyFast());
var entity = prefab.Instantiate(scene, "ChannelPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelPooled
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetChannelPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelBatched`

**目标**：用「批处理」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetChannelCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetBandwidthCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetLatencyPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyPooled());
var entity = prefab.Instantiate(scene, "ChannelBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelBatched
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetChannelBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetChannelStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetBandwidthFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetLatencyBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyBatched());
var entity = prefab.Instantiate(scene, "ChannelCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelCached
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetChannelCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetChannelShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetBandwidthPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetLatencyCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCached());
var entity = prefab.Instantiate(scene, "ChannelStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelStreamed
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetChannelStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelShared`

**目标**：用「共享配置」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetChannelDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetBandwidthBatched` | 批处理 | 76 | 状态记录 |
| `BkNetLatencyStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyStreamed());
var entity = prefab.Instantiate(scene, "ChannelShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelShared
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetChannelShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetChannelIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetBandwidthCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetLatencyShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyShared());
var entity = prefab.Instantiate(scene, "ChannelDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelDeterministic
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetChannelDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetChannelVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetBandwidthStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetLatencyDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyDeterministic());
var entity = prefab.Instantiate(scene, "ChannelIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelIncremental
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetChannelIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChannelVerified`

**目标**：用「强校验」策略搭建 Network 域的 Channel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetChannelVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetBandwidthCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetBandwidthShared` | 共享配置 | 68 | 状态记录 |
| `BkNetLatencyIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChannelVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetChannelVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyIncremental());
var entity = prefab.Instantiate(scene, "ChannelVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetChannelVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetChannelVerified
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetChannelVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetBandwidthFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetBandwidthDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetLatencyVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyVerified());
var entity = prefab.Instantiate(scene, "BandwidthCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthCompact
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetBandwidthCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetBandwidthPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetBandwidthIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetRollbackCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCompact());
var entity = prefab.Instantiate(scene, "BandwidthFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthFast
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetBandwidthFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetBandwidthBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetBandwidthVerified` | 强校验 | 120 | 状态记录 |
| `BkNetRollbackFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackFast());
var entity = prefab.Instantiate(scene, "BandwidthPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthPooled
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetBandwidthPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthBatched`

**目标**：用「批处理」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetBandwidthCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetLatencyCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetRollbackPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackPooled());
var entity = prefab.Instantiate(scene, "BandwidthBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthBatched
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetBandwidthBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetBandwidthStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetLatencyFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetRollbackBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackBatched());
var entity = prefab.Instantiate(scene, "BandwidthCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthCached
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetBandwidthCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetBandwidthShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetLatencyPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetRollbackCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCached());
var entity = prefab.Instantiate(scene, "BandwidthStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthStreamed
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetBandwidthStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthShared`

**目标**：用「共享配置」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetBandwidthDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetLatencyBatched` | 批处理 | 76 | 状态记录 |
| `BkNetRollbackStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackStreamed());
var entity = prefab.Instantiate(scene, "BandwidthShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthShared
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetBandwidthShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetBandwidthIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetLatencyCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetRollbackShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackShared());
var entity = prefab.Instantiate(scene, "BandwidthDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthDeterministic
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetBandwidthDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetBandwidthVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetLatencyStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetRollbackDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackDeterministic());
var entity = prefab.Instantiate(scene, "BandwidthIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetBandwidthIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BandwidthVerified`

**目标**：用「强校验」策略搭建 Network 域的 Bandwidth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetBandwidthVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetLatencyCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetLatencyShared` | 共享配置 | 68 | 状态记录 |
| `BkNetRollbackIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BandwidthVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetBandwidthVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackIncremental());
var entity = prefab.Instantiate(scene, "BandwidthVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetBandwidthVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetBandwidthVerified
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetBandwidthVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetLatencyFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetLatencyDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetRollbackVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackVerified());
var entity = prefab.Instantiate(scene, "LatencyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyCompact
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetLatencyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetLatencyPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetLatencyIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetDeltaCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCompact());
var entity = prefab.Instantiate(scene, "LatencyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyFast
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLatencyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetLatencyBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetLatencyVerified` | 强校验 | 120 | 状态记录 |
| `BkNetDeltaFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaFast());
var entity = prefab.Instantiate(scene, "LatencyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyPooled
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLatencyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyBatched`

**目标**：用「批处理」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetLatencyCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetRollbackCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetDeltaPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaPooled());
var entity = prefab.Instantiate(scene, "LatencyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyBatched
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetLatencyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetLatencyStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetRollbackFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetDeltaBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaBatched());
var entity = prefab.Instantiate(scene, "LatencyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetLatencyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetLatencyShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetRollbackPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetDeltaCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCached());
var entity = prefab.Instantiate(scene, "LatencyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyStreamed
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLatencyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyShared`

**目标**：用「共享配置」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetLatencyDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetRollbackBatched` | 批处理 | 76 | 状态记录 |
| `BkNetDeltaStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaStreamed());
var entity = prefab.Instantiate(scene, "LatencyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLatencyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetLatencyIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetRollbackCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetDeltaShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaShared());
var entity = prefab.Instantiate(scene, "LatencyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyDeterministic
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetLatencyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetLatencyVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetRollbackStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetDeltaDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaDeterministic());
var entity = prefab.Instantiate(scene, "LatencyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetLatencyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LatencyVerified`

**目标**：用「强校验」策略搭建 Network 域的 Latency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetLatencyVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetRollbackCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetRollbackShared` | 共享配置 | 68 | 状态记录 |
| `BkNetDeltaIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LatencyVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetLatencyVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaIncremental());
var entity = prefab.Instantiate(scene, "LatencyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetLatencyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetLatencyVerified
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetLatencyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetRollbackFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetRollbackDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetDeltaVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaVerified());
var entity = prefab.Instantiate(scene, "RollbackCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackCompact
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetRollbackCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetRollbackPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetRollbackIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetHeartbeatCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCompact());
var entity = prefab.Instantiate(scene, "RollbackFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackFast
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetRollbackFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetRollbackBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetRollbackVerified` | 强校验 | 120 | 状态记录 |
| `BkNetHeartbeatFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatFast());
var entity = prefab.Instantiate(scene, "RollbackPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackPooled
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetRollbackPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackBatched`

**目标**：用「批处理」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetRollbackCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetDeltaCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetHeartbeatPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatPooled());
var entity = prefab.Instantiate(scene, "RollbackBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackBatched
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetRollbackBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetRollbackStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetDeltaFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetHeartbeatBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatBatched());
var entity = prefab.Instantiate(scene, "RollbackCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackCached
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetRollbackCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetRollbackShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetDeltaPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetHeartbeatCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCached());
var entity = prefab.Instantiate(scene, "RollbackStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetRollbackStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackShared`

**目标**：用「共享配置」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetRollbackDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetDeltaBatched` | 批处理 | 76 | 状态记录 |
| `BkNetHeartbeatStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatStreamed());
var entity = prefab.Instantiate(scene, "RollbackShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetRollbackShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetRollbackIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetDeltaCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetHeartbeatShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatShared());
var entity = prefab.Instantiate(scene, "RollbackDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackDeterministic
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetRollbackDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetRollbackVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetDeltaStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetHeartbeatDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic());
var entity = prefab.Instantiate(scene, "RollbackIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackIncremental
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetRollbackIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RollbackVerified`

**目标**：用「强校验」策略搭建 Network 域的 Rollback 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetRollbackVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetDeltaCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetDeltaShared` | 共享配置 | 68 | 状态记录 |
| `BkNetHeartbeatIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RollbackVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetRollbackVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatIncremental());
var entity = prefab.Instantiate(scene, "RollbackVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetRollbackVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetRollbackVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetRollbackVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetDeltaFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetDeltaDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetHeartbeatVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatVerified());
var entity = prefab.Instantiate(scene, "DeltaCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaCompact
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetDeltaCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetDeltaPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetDeltaIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetHandshakeCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCompact());
var entity = prefab.Instantiate(scene, "DeltaFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaFast
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetDeltaFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetDeltaBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetDeltaVerified` | 强校验 | 120 | 状态记录 |
| `BkNetHandshakeFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeFast());
var entity = prefab.Instantiate(scene, "DeltaPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaPooled
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetDeltaPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaBatched`

**目标**：用「批处理」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetDeltaCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetHeartbeatCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetHandshakePooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakePooled());
var entity = prefab.Instantiate(scene, "DeltaBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaBatched
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetDeltaBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetDeltaStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetHeartbeatFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetHandshakeBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeBatched());
var entity = prefab.Instantiate(scene, "DeltaCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaCached
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetDeltaCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetDeltaShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetHeartbeatPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetHandshakeCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCached());
var entity = prefab.Instantiate(scene, "DeltaStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetDeltaStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaShared`

**目标**：用「共享配置」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetDeltaDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetHeartbeatBatched` | 批处理 | 76 | 状态记录 |
| `BkNetHandshakeStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeStreamed());
var entity = prefab.Instantiate(scene, "DeltaShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaShared
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetDeltaShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetDeltaIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetHeartbeatCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetHandshakeShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeShared());
var entity = prefab.Instantiate(scene, "DeltaDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaDeterministic
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetDeltaDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetDeltaVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetHeartbeatStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetHandshakeDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic());
var entity = prefab.Instantiate(scene, "DeltaIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaIncremental
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetDeltaIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DeltaVerified`

**目标**：用「强校验」策略搭建 Network 域的 Delta 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetDeltaVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetHeartbeatCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetHeartbeatShared` | 共享配置 | 68 | 状态记录 |
| `BkNetHandshakeIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DeltaVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetDeltaVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeIncremental());
var entity = prefab.Instantiate(scene, "DeltaVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetDeltaVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetDeltaVerified
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetDeltaVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetHeartbeatFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetHeartbeatDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetHandshakeVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeVerified());
var entity = prefab.Instantiate(scene, "HeartbeatCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetHeartbeatCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetHeartbeatPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetHeartbeatIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetMatchCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCompact());
var entity = prefab.Instantiate(scene, "HeartbeatFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatFast
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHeartbeatFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetHeartbeatBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetHeartbeatVerified` | 强校验 | 120 | 状态记录 |
| `BkNetMatchFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchFast());
var entity = prefab.Instantiate(scene, "HeartbeatPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatPooled
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHeartbeatPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatBatched`

**目标**：用「批处理」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetHeartbeatCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetHandshakeCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetMatchPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchPooled());
var entity = prefab.Instantiate(scene, "HeartbeatBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatBatched
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetHeartbeatBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetHeartbeatStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetHandshakeFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetMatchBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchBatched());
var entity = prefab.Instantiate(scene, "HeartbeatCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetHeartbeatCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetHeartbeatShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetHandshakePooled` | 池化复用 | 82 | 状态记录 |
| `BkNetMatchCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakePooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCached());
var entity = prefab.Instantiate(scene, "HeartbeatStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatStreamed
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHeartbeatStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatShared`

**目标**：用「共享配置」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetHeartbeatDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetHandshakeBatched` | 批处理 | 76 | 状态记录 |
| `BkNetMatchStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchStreamed());
var entity = prefab.Instantiate(scene, "HeartbeatShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHeartbeatShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetHeartbeatIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetHandshakeCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetMatchShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchShared());
var entity = prefab.Instantiate(scene, "HeartbeatDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatDeterministic
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetHeartbeatDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetHeartbeatVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetHandshakeStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetMatchDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchDeterministic());
var entity = prefab.Instantiate(scene, "HeartbeatIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetHeartbeatIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeartbeatVerified`

**目标**：用「强校验」策略搭建 Network 域的 Heartbeat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHeartbeatVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetHandshakeCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetHandshakeShared` | 共享配置 | 68 | 状态记录 |
| `BkNetMatchIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeartbeatVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetHeartbeatVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchIncremental());
var entity = prefab.Instantiate(scene, "HeartbeatVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHeartbeatVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHeartbeatVerified
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHeartbeatVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetHandshakeFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetHandshakeDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetMatchVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchVerified());
var entity = prefab.Instantiate(scene, "HandshakeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeCompact
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetHandshakeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetHandshakePooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetHandshakeIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetTransportCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakePooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCompact());
var entity = prefab.Instantiate(scene, "HandshakeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeFast
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHandshakeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakePooled`

**目标**：用「池化复用」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakePooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetHandshakeBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetHandshakeVerified` | 强校验 | 120 | 状态记录 |
| `BkNetTransportFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakePooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakePooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportFast());
var entity = prefab.Instantiate(scene, "HandshakePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakePooled
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHandshakePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeBatched`

**目标**：用「批处理」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetHandshakeCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetMatchCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetTransportPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportPooled());
var entity = prefab.Instantiate(scene, "HandshakeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeBatched
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetHandshakeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetHandshakeStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetMatchFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetTransportBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportBatched());
var entity = prefab.Instantiate(scene, "HandshakeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeCached
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetHandshakeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetHandshakeShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetMatchPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetTransportCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCached());
var entity = prefab.Instantiate(scene, "HandshakeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHandshakeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeShared`

**目标**：用「共享配置」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetHandshakeDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetMatchBatched` | 批处理 | 76 | 状态记录 |
| `BkNetTransportStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportStreamed());
var entity = prefab.Instantiate(scene, "HandshakeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeShared
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHandshakeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetHandshakeIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetMatchCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetTransportShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportShared());
var entity = prefab.Instantiate(scene, "HandshakeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeDeterministic
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetHandshakeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetHandshakeVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetMatchStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetTransportDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportDeterministic());
var entity = prefab.Instantiate(scene, "HandshakeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetHandshakeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HandshakeVerified`

**目标**：用「强校验」策略搭建 Network 域的 Handshake 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetHandshakeVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetMatchCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetMatchShared` | 共享配置 | 68 | 状态记录 |
| `BkNetTransportIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HandshakeVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetHandshakeVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportIncremental());
var entity = prefab.Instantiate(scene, "HandshakeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetHandshakeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetHandshakeVerified
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetHandshakeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetMatchFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetMatchDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetTransportVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportVerified());
var entity = prefab.Instantiate(scene, "MatchCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchCompact
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetMatchCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetMatchPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetMatchIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetSerializerCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCompact());
var entity = prefab.Instantiate(scene, "MatchFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchFast
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetMatchFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetMatchBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetMatchVerified` | 强校验 | 120 | 状态记录 |
| `BkNetSerializerFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerFast());
var entity = prefab.Instantiate(scene, "MatchPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchPooled
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetMatchPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchBatched`

**目标**：用「批处理」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetMatchCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetTransportCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetSerializerPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerPooled());
var entity = prefab.Instantiate(scene, "MatchBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchBatched
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetMatchBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetMatchStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetTransportFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetSerializerBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerBatched());
var entity = prefab.Instantiate(scene, "MatchCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchCached
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetMatchCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetMatchShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetTransportPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetSerializerCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCached());
var entity = prefab.Instantiate(scene, "MatchStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchStreamed
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetMatchStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchShared`

**目标**：用「共享配置」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetMatchDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetTransportBatched` | 批处理 | 76 | 状态记录 |
| `BkNetSerializerStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerStreamed());
var entity = prefab.Instantiate(scene, "MatchShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchShared
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetMatchShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetMatchIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetTransportCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetSerializerShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerShared());
var entity = prefab.Instantiate(scene, "MatchDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchDeterministic
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetMatchDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetMatchVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetTransportStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetSerializerDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerDeterministic());
var entity = prefab.Instantiate(scene, "MatchIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchIncremental
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetMatchIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MatchVerified`

**目标**：用「强校验」策略搭建 Network 域的 Match 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetMatchVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetTransportCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetTransportShared` | 共享配置 | 68 | 状态记录 |
| `BkNetSerializerIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MatchVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetMatchVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerIncremental());
var entity = prefab.Instantiate(scene, "MatchVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetMatchVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetMatchVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetMatchVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetTransportFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetTransportDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetSerializerVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerVerified());
var entity = prefab.Instantiate(scene, "TransportCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportCompact
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetTransportCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetTransportPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetTransportIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetPriorityCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCompact());
var entity = prefab.Instantiate(scene, "TransportFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportFast
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetTransportFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetTransportBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetTransportVerified` | 强校验 | 120 | 状态记录 |
| `BkNetPriorityFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityFast());
var entity = prefab.Instantiate(scene, "TransportPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportPooled
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetTransportPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportBatched`

**目标**：用「批处理」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetTransportCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetSerializerCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetPriorityPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityPooled());
var entity = prefab.Instantiate(scene, "TransportBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportBatched
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetTransportBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetTransportStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetSerializerFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetPriorityBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityBatched());
var entity = prefab.Instantiate(scene, "TransportCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportCached
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetTransportCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetTransportShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetSerializerPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetPriorityCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCached());
var entity = prefab.Instantiate(scene, "TransportStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportStreamed
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetTransportStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportShared`

**目标**：用「共享配置」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetTransportDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetSerializerBatched` | 批处理 | 76 | 状态记录 |
| `BkNetPriorityStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityStreamed());
var entity = prefab.Instantiate(scene, "TransportShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportShared
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetTransportShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetTransportIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetSerializerCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetPriorityShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityShared());
var entity = prefab.Instantiate(scene, "TransportDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportDeterministic
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetTransportDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetTransportVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetSerializerStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetPriorityDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityDeterministic());
var entity = prefab.Instantiate(scene, "TransportIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportIncremental
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetTransportIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransportVerified`

**目标**：用「强校验」策略搭建 Network 域的 Transport 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetTransportVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetSerializerCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetSerializerShared` | 共享配置 | 68 | 状态记录 |
| `BkNetPriorityIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransportVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetTransportVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityIncremental());
var entity = prefab.Instantiate(scene, "TransportVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetTransportVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetTransportVerified
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetTransportVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetSerializerFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetSerializerDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetPriorityVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityVerified());
var entity = prefab.Instantiate(scene, "SerializerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerCompact
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSerializerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetSerializerPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetSerializerIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetReliabilityCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCompact());
var entity = prefab.Instantiate(scene, "SerializerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerFast
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSerializerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetSerializerBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetSerializerVerified` | 强校验 | 120 | 状态记录 |
| `BkNetReliabilityFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityFast());
var entity = prefab.Instantiate(scene, "SerializerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerPooled
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSerializerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerBatched`

**目标**：用「批处理」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetSerializerCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetPriorityCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetReliabilityPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityPooled());
var entity = prefab.Instantiate(scene, "SerializerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerBatched
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetSerializerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetSerializerStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetPriorityFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetReliabilityBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityBatched());
var entity = prefab.Instantiate(scene, "SerializerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerCached
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSerializerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetSerializerShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetPriorityPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetReliabilityCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCached());
var entity = prefab.Instantiate(scene, "SerializerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSerializerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerShared`

**目标**：用「共享配置」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetSerializerDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetPriorityBatched` | 批处理 | 76 | 状态记录 |
| `BkNetReliabilityStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityStreamed());
var entity = prefab.Instantiate(scene, "SerializerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSerializerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetSerializerIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetPriorityCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetReliabilityShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityShared());
var entity = prefab.Instantiate(scene, "SerializerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerDeterministic
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetSerializerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetSerializerVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetPriorityStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetReliabilityDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityDeterministic());
var entity = prefab.Instantiate(scene, "SerializerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerIncremental
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetSerializerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SerializerVerified`

**目标**：用「强校验」策略搭建 Network 域的 Serializer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetSerializerVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetPriorityCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetPriorityShared` | 共享配置 | 68 | 状态记录 |
| `BkNetReliabilityIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SerializerVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetSerializerVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityIncremental());
var entity = prefab.Instantiate(scene, "SerializerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetSerializerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetSerializerVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetSerializerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetPriorityFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetPriorityDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetReliabilityVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityVerified());
var entity = prefab.Instantiate(scene, "PriorityCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityCompact
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetPriorityCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetPriorityPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetPriorityIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetClockCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCompact());
var entity = prefab.Instantiate(scene, "PriorityFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityFast
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPriorityFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetPriorityBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetPriorityVerified` | 强校验 | 120 | 状态记录 |
| `BkNetClockFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockFast());
var entity = prefab.Instantiate(scene, "PriorityPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityPooled
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPriorityPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityBatched`

**目标**：用「批处理」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetPriorityCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetReliabilityCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetClockPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockPooled());
var entity = prefab.Instantiate(scene, "PriorityBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityBatched
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetPriorityBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetPriorityStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetReliabilityFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetClockBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockBatched());
var entity = prefab.Instantiate(scene, "PriorityCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityCached
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetPriorityCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetPriorityShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetReliabilityPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetClockCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCached());
var entity = prefab.Instantiate(scene, "PriorityStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityStreamed
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPriorityStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityShared`

**目标**：用「共享配置」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetPriorityDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetReliabilityBatched` | 批处理 | 76 | 状态记录 |
| `BkNetClockStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockStreamed());
var entity = prefab.Instantiate(scene, "PriorityShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityShared
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPriorityShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetPriorityIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetReliabilityCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetClockShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockShared());
var entity = prefab.Instantiate(scene, "PriorityDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityDeterministic
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetPriorityDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetPriorityVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetReliabilityStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetClockDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockDeterministic());
var entity = prefab.Instantiate(scene, "PriorityIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityIncremental
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetPriorityIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PriorityVerified`

**目标**：用「强校验」策略搭建 Network 域的 Priority 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetPriorityVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetReliabilityCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetReliabilityShared` | 共享配置 | 68 | 状态记录 |
| `BkNetClockIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PriorityVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetPriorityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockIncremental());
var entity = prefab.Instantiate(scene, "PriorityVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetPriorityVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetPriorityVerified
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetPriorityVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetReliabilityFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetReliabilityDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetClockVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockVerified());
var entity = prefab.Instantiate(scene, "ReliabilityCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityCompact
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetReliabilityCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetReliabilityPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetReliabilityIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetReplicateCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCompact());
var entity = prefab.Instantiate(scene, "ReliabilityFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityFast
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReliabilityFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetReliabilityBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetReliabilityVerified` | 强校验 | 120 | 状态记录 |
| `BkNetReplicateFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateFast());
var entity = prefab.Instantiate(scene, "ReliabilityPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityPooled
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReliabilityPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityBatched`

**目标**：用「批处理」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetReliabilityCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetClockCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetReplicatePooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicatePooled());
var entity = prefab.Instantiate(scene, "ReliabilityBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityBatched
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetReliabilityBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetReliabilityStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetClockFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetReplicateBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateBatched());
var entity = prefab.Instantiate(scene, "ReliabilityCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityCached
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetReliabilityCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetReliabilityShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetClockPooled` | 池化复用 | 82 | 状态记录 |
| `BkNetReplicateCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCached());
var entity = prefab.Instantiate(scene, "ReliabilityStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityStreamed
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReliabilityStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityShared`

**目标**：用「共享配置」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetReliabilityDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetClockBatched` | 批处理 | 76 | 状态记录 |
| `BkNetReplicateStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateStreamed());
var entity = prefab.Instantiate(scene, "ReliabilityShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityShared
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReliabilityShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetReliabilityIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetClockCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetReplicateShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateShared());
var entity = prefab.Instantiate(scene, "ReliabilityDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityDeterministic
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetReliabilityDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetReliabilityVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetClockStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetReplicateDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateDeterministic());
var entity = prefab.Instantiate(scene, "ReliabilityIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetReliabilityIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReliabilityVerified`

**目标**：用「强校验」策略搭建 Network 域的 Reliability 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetReliabilityVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetClockCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetClockShared` | 共享配置 | 68 | 状态记录 |
| `BkNetReplicateIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReliabilityVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetReliabilityVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateIncremental());
var entity = prefab.Instantiate(scene, "ReliabilityVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetReliabilityVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetReliabilityVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetReliabilityVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockCompact`

**目标**：用「紧凑布局」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkNetClockFast` | 热路径优先 | 72 | 辅助输入 |
| `BkNetClockDeterministic` | 确定性 | 93 | 状态记录 |
| `BkNetReplicateVerified` | 强校验 | 120 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockCompact");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateVerified());
var entity = prefab.Instantiate(scene, "ClockCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 72 + 93 + 120 = **359 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.154%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetClockCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockFast`

**目标**：用「热路径优先」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockFast` | 热路径优先 | 72 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkNetClockPooled` | 池化复用 | 82 | 辅助输入 |
| `BkNetClockIncremental` | 增量更新 | 69 | 状态记录 |
| `BkNetPredictionCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockFast");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCompact());
var entity = prefab.Instantiate(scene, "ClockFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockFast
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
InlineBudget=8
```

**预算合计**

- 主块 72 ticks + 辅助 82 + 69 + 74 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetClockFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockPooled`

**目标**：用「池化复用」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockPooled` | 池化复用 | 82 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkNetClockBatched` | 批处理 | 76 | 辅助输入 |
| `BkNetClockVerified` | 强校验 | 120 | 状态记录 |
| `BkNetPredictionFast` | 热路径优先 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockPooled");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockPooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionFast());
var entity = prefab.Instantiate(scene, "ClockPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockPooled
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
PoolId=0
```

**预算合计**

- 主块 82 ticks + 辅助 76 + 120 + 72 = **350 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.1%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetClockPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockBatched`

**目标**：用「批处理」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockBatched` | 批处理 | 76 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkNetClockCached` | 缓存结果 | 99 | 辅助输入 |
| `BkNetReplicateCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkNetPredictionPooled` | 池化复用 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockBatched");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionPooled());
var entity = prefab.Instantiate(scene, "ClockBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockBatched
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 76 ticks + 辅助 99 + 74 + 82 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkNetClockBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockCached`

**目标**：用「缓存结果」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockCached` | 缓存结果 | 99 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkNetClockStreamed` | 流式加载 | 94 | 辅助输入 |
| `BkNetReplicateFast` | 热路径优先 | 72 | 状态记录 |
| `BkNetPredictionBatched` | 批处理 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockCached");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateFast());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionBatched());
var entity = prefab.Instantiate(scene, "ClockCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

**预算合计**

- 主块 99 ticks + 辅助 94 + 72 + 76 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetClockCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockStreamed`

**目标**：用「流式加载」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockStreamed` | 流式加载 | 94 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkNetClockShared` | 共享配置 | 68 | 辅助输入 |
| `BkNetReplicatePooled` | 池化复用 | 82 | 状态记录 |
| `BkNetPredictionCached` | 缓存结果 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockStreamed");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicatePooled());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionCached());
var entity = prefab.Instantiate(scene, "ClockStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockStreamed
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
ChunkBytes=4096
```

**预算合计**

- 主块 94 ticks + 辅助 68 + 82 + 99 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetClockStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockShared`

**目标**：用「共享配置」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockShared` | 共享配置 | 68 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkNetClockDeterministic` | 确定性 | 93 | 辅助输入 |
| `BkNetReplicateBatched` | 批处理 | 76 | 状态记录 |
| `BkNetPredictionStreamed` | 流式加载 | 94 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockShared");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateBatched());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionStreamed());
var entity = prefab.Instantiate(scene, "ClockShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockShared
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
RefCount=1
```

**预算合计**

- 主块 68 ticks + 辅助 93 + 76 + 94 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetClockShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockDeterministic`

**目标**：用「确定性」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockDeterministic` | 确定性 | 93 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkNetClockIncremental` | 增量更新 | 69 | 辅助输入 |
| `BkNetReplicateCached` | 缓存结果 | 99 | 状态记录 |
| `BkNetPredictionShared` | 共享配置 | 68 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockDeterministic");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockDeterministic());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCached());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionShared());
var entity = prefab.Instantiate(scene, "ClockDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockDeterministic
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
StepIndex=0
```

**预算合计**

- 主块 93 ticks + 辅助 69 + 99 + 68 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkNetClockDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockIncremental`

**目标**：用「增量更新」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockIncremental` | 增量更新 | 69 | 主功能块：只处理变更集，避免全量遍历 |
| `BkNetClockVerified` | 强校验 | 120 | 辅助输入 |
| `BkNetReplicateStreamed` | 流式加载 | 94 | 状态记录 |
| `BkNetPredictionDeterministic` | 确定性 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockIncremental");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockIncremental());
prefab.With(new YamaEngine.Bricks.Network.BkNetClockVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateStreamed());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionDeterministic());
var entity = prefab.Instantiate(scene, "ClockIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockIncremental
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
DirtyMask=0
```

**预算合计**

- 主块 69 ticks + 辅助 120 + 94 + 93 = **376 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.256%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkNetClockIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClockVerified`

**目标**：用「强校验」策略搭建 Network 域的 Clock 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkNetClockVerified` | 强校验 | 120 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkNetReplicateCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkNetReplicateShared` | 共享配置 | 68 | 状态记录 |
| `BkNetPredictionIncremental` | 增量更新 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClockVerified");
prefab.With(new YamaEngine.Bricks.Network.BkNetClockVerified());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateCompact());
prefab.With(new YamaEngine.Bricks.Network.BkNetReplicateShared());
prefab.With(new YamaEngine.Bricks.Network.BkNetPredictionIncremental());
var entity = prefab.Instantiate(scene, "ClockVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Network.BkNetClockVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkNetClockVerified
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Checksum=0
```

**预算合计**

- 主块 120 ticks + 辅助 74 + 68 + 69 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkNetClockVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Network_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

