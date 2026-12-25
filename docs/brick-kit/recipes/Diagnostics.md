# 搭积木食谱 · Diagnostics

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

### 场景 `CounterCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaCounterFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaCounterDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaTimerVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified());
var entity = prefab.Instantiate(scene, "CounterCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterCompact
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaCounterCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaCounterPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaCounterIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaMarkerCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact());
var entity = prefab.Instantiate(scene, "CounterFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterFast
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaCounterFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaCounterBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaCounterVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaMarkerFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast());
var entity = prefab.Instantiate(scene, "CounterPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterPooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaCounterPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaCounterCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaTimerCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaMarkerPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled());
var entity = prefab.Instantiate(scene, "CounterBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterBatched
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaCounterBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaCounterStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaTimerFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaMarkerBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched());
var entity = prefab.Instantiate(scene, "CounterCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterCached
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaCounterCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaCounterShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaTimerPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaMarkerCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached());
var entity = prefab.Instantiate(scene, "CounterStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterStreamed
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaCounterStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaCounterDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaTimerBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaMarkerStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed());
var entity = prefab.Instantiate(scene, "CounterShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterShared
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaCounterShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaCounterIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaTimerCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaMarkerShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared());
var entity = prefab.Instantiate(scene, "CounterDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterDeterministic
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaCounterDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaCounterVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaTimerStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaMarkerDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic());
var entity = prefab.Instantiate(scene, "CounterIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaCounterIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CounterVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Counter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaCounterVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaTimerCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaTimerShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaMarkerIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CounterVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental());
var entity = prefab.Instantiate(scene, "CounterVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaCounterVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaCounterVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaTimerFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaTimerDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaMarkerVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified());
var entity = prefab.Instantiate(scene, "TimerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerCompact
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaTimerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaTimerPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaTimerIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaBudgetCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact());
var entity = prefab.Instantiate(scene, "TimerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerFast
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTimerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaTimerBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaTimerVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaBudgetFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast());
var entity = prefab.Instantiate(scene, "TimerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerPooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTimerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaTimerCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaMarkerCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaBudgetPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled());
var entity = prefab.Instantiate(scene, "TimerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerBatched
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaTimerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaTimerStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaMarkerFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaBudgetBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched());
var entity = prefab.Instantiate(scene, "TimerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerCached
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaTimerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaTimerShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaMarkerPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaBudgetCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached());
var entity = prefab.Instantiate(scene, "TimerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerStreamed
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTimerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaTimerDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaMarkerBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaBudgetStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed());
var entity = prefab.Instantiate(scene, "TimerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerShared
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTimerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaTimerIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaMarkerCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaBudgetShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared());
var entity = prefab.Instantiate(scene, "TimerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerDeterministic
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaTimerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaTimerVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaMarkerStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaBudgetDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic());
var entity = prefab.Instantiate(scene, "TimerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerIncremental
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaTimerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimerVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Timer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTimerVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaMarkerCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaMarkerShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaBudgetIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimerVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental());
var entity = prefab.Instantiate(scene, "TimerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTimerVerified
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTimerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaMarkerFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaMarkerDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaBudgetVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified());
var entity = prefab.Instantiate(scene, "MarkerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerCompact
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaMarkerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaMarkerPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaMarkerIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaTraceCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact());
var entity = prefab.Instantiate(scene, "MarkerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerFast
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaMarkerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaMarkerBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaMarkerVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaTraceFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceFast());
var entity = prefab.Instantiate(scene, "MarkerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerPooled
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaMarkerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaMarkerCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaBudgetCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaTracePooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTracePooled());
var entity = prefab.Instantiate(scene, "MarkerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerBatched
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaMarkerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaMarkerStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaBudgetFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaTraceBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched());
var entity = prefab.Instantiate(scene, "MarkerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerCached
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaMarkerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaMarkerShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaBudgetPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaTraceCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCached());
var entity = prefab.Instantiate(scene, "MarkerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerStreamed
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaMarkerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaMarkerDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaBudgetBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaTraceStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed());
var entity = prefab.Instantiate(scene, "MarkerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaMarkerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaMarkerIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaBudgetCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaTraceShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceShared());
var entity = prefab.Instantiate(scene, "MarkerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerDeterministic
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaMarkerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaMarkerVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaBudgetStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaTraceDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic());
var entity = prefab.Instantiate(scene, "MarkerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerIncremental
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaMarkerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MarkerVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Marker 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaMarkerVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaBudgetCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaBudgetShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaTraceIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MarkerVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental());
var entity = prefab.Instantiate(scene, "MarkerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaMarkerVerified
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaMarkerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaBudgetFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaBudgetDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaTraceVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified());
var entity = prefab.Instantiate(scene, "BudgetCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaBudgetCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaBudgetPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaBudgetIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaProfileCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact());
var entity = prefab.Instantiate(scene, "BudgetFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetFast
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaBudgetFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaBudgetBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaBudgetVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaProfileFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileFast());
var entity = prefab.Instantiate(scene, "BudgetPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetPooled
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaBudgetPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaBudgetCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaTraceCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaProfilePooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled());
var entity = prefab.Instantiate(scene, "BudgetBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetBatched
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaBudgetBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaBudgetStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaTraceFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaProfileBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched());
var entity = prefab.Instantiate(scene, "BudgetCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetCached
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaBudgetCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaBudgetShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaTracePooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaProfileCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTracePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCached());
var entity = prefab.Instantiate(scene, "BudgetStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetStreamed
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaBudgetStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaBudgetDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaTraceBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaProfileStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed());
var entity = prefab.Instantiate(scene, "BudgetShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetShared
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaBudgetShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaBudgetIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaTraceCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaProfileShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileShared());
var entity = prefab.Instantiate(scene, "BudgetDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetDeterministic
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaBudgetDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaBudgetVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaTraceStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaProfileDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic());
var entity = prefab.Instantiate(scene, "BudgetIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaBudgetIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BudgetVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Budget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaBudgetVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaTraceCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaTraceShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaProfileIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BudgetVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental());
var entity = prefab.Instantiate(scene, "BudgetVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaBudgetVerified
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaBudgetVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaTraceFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaTraceDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaProfileVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified());
var entity = prefab.Instantiate(scene, "TraceCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceCompact
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaTraceCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaTracePooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaTraceIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaAssertCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTracePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact());
var entity = prefab.Instantiate(scene, "TraceFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceFast
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTraceFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TracePooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTracePooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaTraceBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaTraceVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaAssertFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TracePooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTracePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertFast());
var entity = prefab.Instantiate(scene, "TracePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTracePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTracePooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTracePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaTraceCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaProfileCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaAssertPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled());
var entity = prefab.Instantiate(scene, "TraceBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaTraceBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaTraceStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaProfileFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaAssertBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched());
var entity = prefab.Instantiate(scene, "TraceCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceCached
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaTraceCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaTraceShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaProfilePooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaAssertCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCached());
var entity = prefab.Instantiate(scene, "TraceStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceStreamed
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTraceStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaTraceDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaProfileBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaAssertStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed());
var entity = prefab.Instantiate(scene, "TraceShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceShared
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTraceShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaTraceIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaProfileCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaAssertShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertShared());
var entity = prefab.Instantiate(scene, "TraceDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceDeterministic
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaTraceDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaTraceVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaProfileStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaAssertDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic());
var entity = prefab.Instantiate(scene, "TraceIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceIncremental
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaTraceIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TraceVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Trace 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaTraceVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaProfileCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaProfileShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaAssertIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TraceVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental());
var entity = prefab.Instantiate(scene, "TraceVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaTraceVerified
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaTraceVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaProfileFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaProfileDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaAssertVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified());
var entity = prefab.Instantiate(scene, "ProfileCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileCompact
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaProfileCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaProfilePooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaProfileIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaLogCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCompact());
var entity = prefab.Instantiate(scene, "ProfileFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileFast
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaProfileFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfilePooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfilePooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaProfileBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaProfileVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaLogFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfilePooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogFast());
var entity = prefab.Instantiate(scene, "ProfilePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfilePooled
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaProfilePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaProfileCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaAssertCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaLogPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogPooled());
var entity = prefab.Instantiate(scene, "ProfileBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileBatched
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaProfileBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaProfileStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaAssertFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaLogBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogBatched());
var entity = prefab.Instantiate(scene, "ProfileCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileCached
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaProfileCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaProfileShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaAssertPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaLogCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCached());
var entity = prefab.Instantiate(scene, "ProfileStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileStreamed
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaProfileStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaProfileDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaAssertBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaLogStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed());
var entity = prefab.Instantiate(scene, "ProfileShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileShared
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaProfileShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaProfileIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaAssertCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaLogShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogShared());
var entity = prefab.Instantiate(scene, "ProfileDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileDeterministic
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaProfileDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaProfileVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaAssertStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaLogDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic());
var entity = prefab.Instantiate(scene, "ProfileIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileIncremental
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaProfileIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ProfileVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Profile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaProfileVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaAssertCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaAssertShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaLogIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ProfileVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental());
var entity = prefab.Instantiate(scene, "ProfileVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaProfileVerified
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaProfileVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaAssertFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaAssertDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaLogVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogVerified());
var entity = prefab.Instantiate(scene, "AssertCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertCompact
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaAssertCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaAssertPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaAssertIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaHeatmapCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact());
var entity = prefab.Instantiate(scene, "AssertFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertFast
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAssertFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaAssertBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaAssertVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaHeatmapFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast());
var entity = prefab.Instantiate(scene, "AssertPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertPooled
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAssertPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaAssertCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaLogCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaHeatmapPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled());
var entity = prefab.Instantiate(scene, "AssertBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaAssertBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaAssertStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaLogFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaHeatmapBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched());
var entity = prefab.Instantiate(scene, "AssertCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertCached
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaAssertCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaAssertShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaLogPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaHeatmapCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached());
var entity = prefab.Instantiate(scene, "AssertStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertStreamed
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAssertStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaAssertDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaLogBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaHeatmapStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed());
var entity = prefab.Instantiate(scene, "AssertShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertShared
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAssertShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaAssertIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaLogCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaHeatmapShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared());
var entity = prefab.Instantiate(scene, "AssertDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertDeterministic
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaAssertDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaAssertVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaLogStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaHeatmapDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic());
var entity = prefab.Instantiate(scene, "AssertIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertIncremental
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaAssertIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AssertVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Assert 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAssertVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaLogCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaLogShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaHeatmapIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AssertVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental());
var entity = prefab.Instantiate(scene, "AssertVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAssertVerified
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAssertVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaLogFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaLogDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaHeatmapVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified());
var entity = prefab.Instantiate(scene, "LogCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogCompact
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaLogCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaLogPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaLogIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaGaugeCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact());
var entity = prefab.Instantiate(scene, "LogFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogFast
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLogFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaLogBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaLogVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaGaugeFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast());
var entity = prefab.Instantiate(scene, "LogPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLogPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaLogCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaHeatmapCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaGaugePooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled());
var entity = prefab.Instantiate(scene, "LogBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaLogBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaLogStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaHeatmapFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaGaugeBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched());
var entity = prefab.Instantiate(scene, "LogCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogCached
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaLogCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaLogShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaHeatmapPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaGaugeCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached());
var entity = prefab.Instantiate(scene, "LogStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogStreamed
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLogStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaLogDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaHeatmapBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaGaugeStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed());
var entity = prefab.Instantiate(scene, "LogShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogShared
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLogShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaLogIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaHeatmapCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaGaugeShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared());
var entity = prefab.Instantiate(scene, "LogDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogDeterministic
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaLogDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaLogVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaHeatmapStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaGaugeDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic());
var entity = prefab.Instantiate(scene, "LogIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogIncremental
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaLogIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LogVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Log 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLogVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaHeatmapCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaHeatmapShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaGaugeIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LogVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLogVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental());
var entity = prefab.Instantiate(scene, "LogVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLogVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLogVerified
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLogVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaHeatmapFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaHeatmapDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaGaugeVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified());
var entity = prefab.Instantiate(scene, "HeatmapCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapCompact
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaHeatmapCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaHeatmapPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaHeatmapIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaHistogramCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact());
var entity = prefab.Instantiate(scene, "HeatmapFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapFast
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHeatmapFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaHeatmapBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaHeatmapVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaHistogramFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast());
var entity = prefab.Instantiate(scene, "HeatmapPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapPooled
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHeatmapPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaHeatmapCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaGaugeCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaHistogramPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled());
var entity = prefab.Instantiate(scene, "HeatmapBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapBatched
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaHeatmapBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaHeatmapStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaGaugeFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaHistogramBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched());
var entity = prefab.Instantiate(scene, "HeatmapCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapCached
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaHeatmapCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaHeatmapShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaGaugePooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaHistogramCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached());
var entity = prefab.Instantiate(scene, "HeatmapStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHeatmapStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaHeatmapDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaGaugeBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaHistogramStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed());
var entity = prefab.Instantiate(scene, "HeatmapShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHeatmapShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaHeatmapIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaGaugeCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaHistogramShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared());
var entity = prefab.Instantiate(scene, "HeatmapDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapDeterministic
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaHeatmapDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaHeatmapVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaGaugeStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaHistogramDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic());
var entity = prefab.Instantiate(scene, "HeatmapIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapIncremental
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaHeatmapIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HeatmapVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Heatmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHeatmapVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaGaugeCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaGaugeShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaHistogramIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HeatmapVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental());
var entity = prefab.Instantiate(scene, "HeatmapVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHeatmapVerified
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHeatmapVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaGaugeFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaGaugeDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaHistogramVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified());
var entity = prefab.Instantiate(scene, "GaugeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeCompact
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaGaugeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaGaugePooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaGaugeIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaSnapshotCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact());
var entity = prefab.Instantiate(scene, "GaugeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeFast
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaGaugeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugePooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugePooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaGaugeBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaGaugeVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaSnapshotFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugePooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast());
var entity = prefab.Instantiate(scene, "GaugePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugePooled
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaGaugePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaGaugeCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaHistogramCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaSnapshotPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled());
var entity = prefab.Instantiate(scene, "GaugeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaGaugeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaGaugeStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaHistogramFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaSnapshotBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched());
var entity = prefab.Instantiate(scene, "GaugeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeCached
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaGaugeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaGaugeShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaHistogramPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaSnapshotCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached());
var entity = prefab.Instantiate(scene, "GaugeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeStreamed
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaGaugeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaGaugeDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaHistogramBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaSnapshotStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed());
var entity = prefab.Instantiate(scene, "GaugeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaGaugeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaGaugeIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaHistogramCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaSnapshotShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared());
var entity = prefab.Instantiate(scene, "GaugeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeDeterministic
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaGaugeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaGaugeVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaHistogramStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaSnapshotDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic());
var entity = prefab.Instantiate(scene, "GaugeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeIncremental
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaGaugeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GaugeVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Gauge 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaGaugeVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaHistogramCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaHistogramShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaSnapshotIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GaugeVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental());
var entity = prefab.Instantiate(scene, "GaugeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaGaugeVerified
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaGaugeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaHistogramFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaHistogramDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaSnapshotVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified());
var entity = prefab.Instantiate(scene, "HistogramCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaHistogramCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaHistogramPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaHistogramIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaWatchdogCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact());
var entity = prefab.Instantiate(scene, "HistogramFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramFast
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHistogramFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaHistogramBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaHistogramVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaWatchdogFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast());
var entity = prefab.Instantiate(scene, "HistogramPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramPooled
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHistogramPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaHistogramCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaSnapshotCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaWatchdogPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled());
var entity = prefab.Instantiate(scene, "HistogramBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaHistogramBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaHistogramStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaSnapshotFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaWatchdogBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched());
var entity = prefab.Instantiate(scene, "HistogramCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramCached
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaHistogramCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaHistogramShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaSnapshotPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaWatchdogCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached());
var entity = prefab.Instantiate(scene, "HistogramStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramStreamed
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHistogramStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaHistogramDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaSnapshotBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaWatchdogStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed());
var entity = prefab.Instantiate(scene, "HistogramShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramShared
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHistogramShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaHistogramIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaSnapshotCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaWatchdogShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared());
var entity = prefab.Instantiate(scene, "HistogramDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramDeterministic
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaHistogramDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaHistogramVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaSnapshotStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaWatchdogDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic());
var entity = prefab.Instantiate(scene, "HistogramIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaHistogramIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `HistogramVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Histogram 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaHistogramVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaSnapshotCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaSnapshotShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaWatchdogIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("HistogramVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental());
var entity = prefab.Instantiate(scene, "HistogramVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaHistogramVerified
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaHistogramVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaSnapshotFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaSnapshotDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaWatchdogVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified());
var entity = prefab.Instantiate(scene, "SnapshotCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotCompact
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaSnapshotCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaSnapshotPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaSnapshotIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaLeakCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact());
var entity = prefab.Instantiate(scene, "SnapshotFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotFast
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSnapshotFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaSnapshotBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaSnapshotVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaLeakFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakFast());
var entity = prefab.Instantiate(scene, "SnapshotPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSnapshotPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaSnapshotCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaWatchdogCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaLeakPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled());
var entity = prefab.Instantiate(scene, "SnapshotBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaSnapshotBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaSnapshotStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaWatchdogFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaLeakBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched());
var entity = prefab.Instantiate(scene, "SnapshotCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotCached
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaSnapshotCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaSnapshotShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaWatchdogPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaLeakCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCached());
var entity = prefab.Instantiate(scene, "SnapshotStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotStreamed
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSnapshotStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaSnapshotDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaWatchdogBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaLeakStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed());
var entity = prefab.Instantiate(scene, "SnapshotShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotShared
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSnapshotShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaSnapshotIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaWatchdogCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaLeakShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakShared());
var entity = prefab.Instantiate(scene, "SnapshotDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotDeterministic
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaSnapshotDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaSnapshotVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaWatchdogStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaLeakDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic());
var entity = prefab.Instantiate(scene, "SnapshotIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotIncremental
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaSnapshotIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSnapshotVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaWatchdogCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaWatchdogShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaLeakIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental());
var entity = prefab.Instantiate(scene, "SnapshotVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSnapshotVerified
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSnapshotVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaWatchdogFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaWatchdogDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaLeakVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified());
var entity = prefab.Instantiate(scene, "WatchdogCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogCompact
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaWatchdogCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaWatchdogPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaWatchdogIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaAllocationCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact());
var entity = prefab.Instantiate(scene, "WatchdogFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogFast
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaWatchdogFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaWatchdogBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaWatchdogVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaAllocationFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast());
var entity = prefab.Instantiate(scene, "WatchdogPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaWatchdogPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaWatchdogCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaLeakCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaAllocationPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled());
var entity = prefab.Instantiate(scene, "WatchdogBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaWatchdogBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaWatchdogStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaLeakFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaAllocationBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched());
var entity = prefab.Instantiate(scene, "WatchdogCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogCached
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaWatchdogCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaWatchdogShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaLeakPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaAllocationCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached());
var entity = prefab.Instantiate(scene, "WatchdogStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaWatchdogStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaWatchdogDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaLeakBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaAllocationStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed());
var entity = prefab.Instantiate(scene, "WatchdogShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogShared
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaWatchdogShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaWatchdogIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaLeakCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaAllocationShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared());
var entity = prefab.Instantiate(scene, "WatchdogDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogDeterministic
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaWatchdogDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaWatchdogVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaLeakStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaAllocationDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic());
var entity = prefab.Instantiate(scene, "WatchdogIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogIncremental
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaWatchdogIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WatchdogVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Watchdog 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaWatchdogVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaLeakCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaLeakShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaAllocationIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WatchdogVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental());
var entity = prefab.Instantiate(scene, "WatchdogVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaWatchdogVerified
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaWatchdogVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaLeakFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaLeakDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaAllocationVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified());
var entity = prefab.Instantiate(scene, "LeakCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaLeakCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaLeakPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaLeakIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaFrameCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact());
var entity = prefab.Instantiate(scene, "LeakFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakFast
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLeakFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaLeakBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaLeakVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaFrameFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameFast());
var entity = prefab.Instantiate(scene, "LeakPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakPooled
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLeakPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaLeakCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaAllocationCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaFramePooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFramePooled());
var entity = prefab.Instantiate(scene, "LeakBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakBatched
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaLeakBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaLeakStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaAllocationFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaFrameBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched());
var entity = prefab.Instantiate(scene, "LeakCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakCached
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaLeakCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaLeakShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaAllocationPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaFrameCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCached());
var entity = prefab.Instantiate(scene, "LeakStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakStreamed
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLeakStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaLeakDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaAllocationBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaFrameStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed());
var entity = prefab.Instantiate(scene, "LeakShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakShared
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLeakShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaLeakIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaAllocationCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaFrameShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameShared());
var entity = prefab.Instantiate(scene, "LeakDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakDeterministic
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaLeakDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaLeakVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaAllocationStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaFrameDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic());
var entity = prefab.Instantiate(scene, "LeakIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaLeakIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LeakVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Leak 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaLeakVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaAllocationCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaAllocationShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaFrameIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LeakVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental());
var entity = prefab.Instantiate(scene, "LeakVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaLeakVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaLeakVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaAllocationFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaAllocationDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaFrameVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified());
var entity = prefab.Instantiate(scene, "AllocationCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaAllocationCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaAllocationPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaAllocationIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaStackCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCompact());
var entity = prefab.Instantiate(scene, "AllocationFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationFast
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAllocationFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaAllocationBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaAllocationVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaStackFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackFast());
var entity = prefab.Instantiate(scene, "AllocationPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationPooled
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAllocationPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaAllocationCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaFrameCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaStackPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackPooled());
var entity = prefab.Instantiate(scene, "AllocationBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationBatched
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaAllocationBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaAllocationStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaFrameFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaStackBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackBatched());
var entity = prefab.Instantiate(scene, "AllocationCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationCached
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaAllocationCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaAllocationShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaFramePooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaStackCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFramePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCached());
var entity = prefab.Instantiate(scene, "AllocationStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationStreamed
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAllocationStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaAllocationDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaFrameBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaStackStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed());
var entity = prefab.Instantiate(scene, "AllocationShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationShared
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAllocationShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaAllocationIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaFrameCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaStackShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackShared());
var entity = prefab.Instantiate(scene, "AllocationDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationDeterministic
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaAllocationDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaAllocationVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaFrameStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaStackDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic());
var entity = prefab.Instantiate(scene, "AllocationIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationIncremental
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaAllocationIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AllocationVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Allocation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaAllocationVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaFrameCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaFrameShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaStackIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AllocationVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental());
var entity = prefab.Instantiate(scene, "AllocationVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaAllocationVerified
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaAllocationVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaFrameFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaFrameDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaStackVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackVerified());
var entity = prefab.Instantiate(scene, "FrameCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameCompact
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaFrameCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaFramePooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaFrameIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaSampleCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFramePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact());
var entity = prefab.Instantiate(scene, "FrameFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameFast
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaFrameFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FramePooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFramePooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaFrameBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaFrameVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaSampleFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FramePooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFramePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleFast());
var entity = prefab.Instantiate(scene, "FramePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFramePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFramePooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaFramePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaFrameCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaStackCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaSamplePooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled());
var entity = prefab.Instantiate(scene, "FrameBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaFrameBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaFrameStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaStackFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaSampleBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched());
var entity = prefab.Instantiate(scene, "FrameCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameCached
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaFrameCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaFrameShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaStackPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaSampleCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCached());
var entity = prefab.Instantiate(scene, "FrameStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaFrameStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaFrameDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaStackBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaSampleStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed());
var entity = prefab.Instantiate(scene, "FrameShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameShared
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaFrameShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaFrameIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaStackCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaSampleShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleShared());
var entity = prefab.Instantiate(scene, "FrameDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameDeterministic
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaFrameDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaFrameVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaStackStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaSampleDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic());
var entity = prefab.Instantiate(scene, "FrameIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameIncremental
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaFrameIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FrameVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Frame 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaFrameVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaStackCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaStackShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaSampleIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FrameVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental());
var entity = prefab.Instantiate(scene, "FrameVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaFrameVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaFrameVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaStackFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaStackDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaSampleVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified());
var entity = prefab.Instantiate(scene, "StackCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackCompact
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaStackCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaStackPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaStackIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaReportCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCompact());
var entity = prefab.Instantiate(scene, "StackFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackFast
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaStackFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaStackBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaStackVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaReportFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportFast());
var entity = prefab.Instantiate(scene, "StackPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaStackPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaStackCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaSampleCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaReportPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportPooled());
var entity = prefab.Instantiate(scene, "StackBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackBatched
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaStackBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaStackStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaSampleFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaReportBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportBatched());
var entity = prefab.Instantiate(scene, "StackCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackCached
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaStackCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaStackShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaSamplePooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaReportCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCached());
var entity = prefab.Instantiate(scene, "StackStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackStreamed
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaStackStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaStackDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaSampleBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaReportStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed());
var entity = prefab.Instantiate(scene, "StackShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackShared
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaStackShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaStackIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaSampleCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaReportShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportShared());
var entity = prefab.Instantiate(scene, "StackDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackDeterministic
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaStackDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaStackVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaSampleStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaReportDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic());
var entity = prefab.Instantiate(scene, "StackIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackIncremental
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaStackIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StackVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Stack 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaStackVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaSampleCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaSampleShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaReportIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StackVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaStackVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental());
var entity = prefab.Instantiate(scene, "StackVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaStackVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaStackVerified
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaStackVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaSampleFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaSampleDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaReportVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportVerified());
var entity = prefab.Instantiate(scene, "SampleCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaSampleCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaSamplePooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaSampleIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaThresholdCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact());
var entity = prefab.Instantiate(scene, "SampleFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleFast
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSampleFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SamplePooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSamplePooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaSampleBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaSampleVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaThresholdFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SamplePooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast());
var entity = prefab.Instantiate(scene, "SamplePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSamplePooled
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSamplePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaSampleCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaReportCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaThresholdPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled());
var entity = prefab.Instantiate(scene, "SampleBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleBatched
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaSampleBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaSampleStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaReportFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaThresholdBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched());
var entity = prefab.Instantiate(scene, "SampleCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleCached
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaSampleCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaSampleShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaReportPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaThresholdCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached());
var entity = prefab.Instantiate(scene, "SampleStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleStreamed
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSampleStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaSampleDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaReportBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaThresholdStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed());
var entity = prefab.Instantiate(scene, "SampleShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSampleShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaSampleIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaReportCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaThresholdShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared());
var entity = prefab.Instantiate(scene, "SampleDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleDeterministic
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaSampleDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaSampleVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaReportStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaThresholdDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic());
var entity = prefab.Instantiate(scene, "SampleIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleIncremental
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaSampleIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SampleVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Sample 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaSampleVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaReportCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaReportShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaThresholdIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SampleVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental());
var entity = prefab.Instantiate(scene, "SampleVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaSampleVerified
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaSampleVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaReportFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaReportDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaThresholdVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified());
var entity = prefab.Instantiate(scene, "ReportCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportCompact
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaReportCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaReportPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaReportIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaCounterCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact());
var entity = prefab.Instantiate(scene, "ReportFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportFast
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaReportFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaReportBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaReportVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaCounterFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterFast());
var entity = prefab.Instantiate(scene, "ReportPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportPooled
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaReportPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaReportCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaThresholdCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaCounterPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled());
var entity = prefab.Instantiate(scene, "ReportBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportBatched
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaReportBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaReportStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaThresholdFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaCounterBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched());
var entity = prefab.Instantiate(scene, "ReportCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportCached
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaReportCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaReportShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaThresholdPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaCounterCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCached());
var entity = prefab.Instantiate(scene, "ReportStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportStreamed
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaReportStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaReportDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaThresholdBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaCounterStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed());
var entity = prefab.Instantiate(scene, "ReportShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportShared
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaReportShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaReportIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaThresholdCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaCounterShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterShared());
var entity = prefab.Instantiate(scene, "ReportDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportDeterministic
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaReportDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaReportVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaThresholdStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaCounterDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic());
var entity = prefab.Instantiate(scene, "ReportIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaReportIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReportVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Report 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaReportVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaThresholdCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaThresholdShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaCounterIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReportVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaReportVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental());
var entity = prefab.Instantiate(scene, "ReportVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaReportVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaReportVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaReportVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdCompact`

**目标**：用「紧凑布局」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdCompact` | 紧凑布局 | 83 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkDiaThresholdFast` | 热路径优先 | 62 | 辅助输入 |
| `BkDiaThresholdDeterministic` | 确定性 | 88 | 状态记录 |
| `BkDiaCounterVerified` | 强校验 | 110 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdCompact");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified());
var entity = prefab.Instantiate(scene, "ThresholdCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdCompact
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PackFlags=0
```

**预算合计**

- 主块 83 ticks + 辅助 62 + 88 + 110 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaThresholdCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdFast`

**目标**：用「热路径优先」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdFast` | 热路径优先 | 62 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkDiaThresholdPooled` | 池化复用 | 89 | 辅助输入 |
| `BkDiaThresholdIncremental` | 增量更新 | 72 | 状态记录 |
| `BkDiaTimerCompact` | 紧凑布局 | 83 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdFast");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact());
var entity = prefab.Instantiate(scene, "ThresholdFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdFast
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
InlineBudget=8
```

**预算合计**

- 主块 62 ticks + 辅助 89 + 72 + 83 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaThresholdFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdPooled`

**目标**：用「池化复用」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdPooled` | 池化复用 | 89 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkDiaThresholdBatched` | 批处理 | 64 | 辅助输入 |
| `BkDiaThresholdVerified` | 强校验 | 110 | 状态记录 |
| `BkDiaTimerFast` | 热路径优先 | 62 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdPooled");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerFast());
var entity = prefab.Instantiate(scene, "ThresholdPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdPooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

**预算合计**

- 主块 89 ticks + 辅助 64 + 110 + 62 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaThresholdPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdBatched`

**目标**：用「批处理」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkDiaThresholdCached` | 缓存结果 | 87 | 辅助输入 |
| `BkDiaCounterCompact` | 紧凑布局 | 83 | 状态记录 |
| `BkDiaTimerPooled` | 池化复用 | 89 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdBatched");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled());
var entity = prefab.Instantiate(scene, "ThresholdBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdBatched
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 83 + 89 = **323 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.938%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkDiaThresholdBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdCached`

**目标**：用「缓存结果」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkDiaThresholdStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkDiaCounterFast` | 热路径优先 | 62 | 状态记录 |
| `BkDiaTimerBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdCached");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterFast());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched());
var entity = prefab.Instantiate(scene, "ThresholdCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdCached
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 105 + 62 + 64 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaThresholdCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdStreamed`

**目标**：用「流式加载」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkDiaThresholdShared` | 共享配置 | 63 | 辅助输入 |
| `BkDiaCounterPooled` | 池化复用 | 89 | 状态记录 |
| `BkDiaTimerCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdStreamed");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerCached());
var entity = prefab.Instantiate(scene, "ThresholdStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 63 + 89 + 87 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaThresholdStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdShared`

**目标**：用「共享配置」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdShared` | 共享配置 | 63 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkDiaThresholdDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkDiaCounterBatched` | 批处理 | 64 | 状态记录 |
| `BkDiaTimerStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdShared");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed());
var entity = prefab.Instantiate(scene, "ThresholdShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdShared
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
RefCount=1
```

**预算合计**

- 主块 63 ticks + 辅助 88 + 64 + 105 = **320 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.92%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaThresholdShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdDeterministic`

**目标**：用「确定性」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkDiaThresholdIncremental` | 增量更新 | 72 | 辅助输入 |
| `BkDiaCounterCached` | 缓存结果 | 87 | 状态记录 |
| `BkDiaTimerShared` | 共享配置 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdDeterministic");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCached());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerShared());
var entity = prefab.Instantiate(scene, "ThresholdDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdDeterministic
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 72 + 87 + 63 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkDiaThresholdDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdIncremental`

**目标**：用「增量更新」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdIncremental` | 增量更新 | 72 | 主功能块：只处理变更集，避免全量遍历 |
| `BkDiaThresholdVerified` | 强校验 | 110 | 辅助输入 |
| `BkDiaCounterStreamed` | 流式加载 | 105 | 状态记录 |
| `BkDiaTimerDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdIncremental");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic());
var entity = prefab.Instantiate(scene, "ThresholdIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdIncremental
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
DirtyMask=0
```

**预算合计**

- 主块 72 ticks + 辅助 110 + 105 + 88 = **375 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.25%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkDiaThresholdIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThresholdVerified`

**目标**：用「强校验」策略搭建 Diagnostics 域的 Threshold 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkDiaThresholdVerified` | 强校验 | 110 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkDiaCounterCompact` | 紧凑布局 | 83 | 辅助输入 |
| `BkDiaCounterShared` | 共享配置 | 63 | 状态记录 |
| `BkDiaTimerIncremental` | 增量更新 | 72 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThresholdVerified");
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaCounterShared());
prefab.With(new YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental());
var entity = prefab.Instantiate(scene, "ThresholdVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkDiaThresholdVerified
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Checksum=0
```

**预算合计**

- 主块 110 ticks + 辅助 83 + 63 + 72 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkDiaThresholdVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Diagnostics_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

