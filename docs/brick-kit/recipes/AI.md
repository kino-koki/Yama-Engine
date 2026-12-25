# 搭积木食谱 · AI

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

### 场景 `BehaviorCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxBehaviorFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxBehaviorDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxNavigatorVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorVerified());
var entity = prefab.Instantiate(scene, "BehaviorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorCompact
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxBehaviorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxBehaviorPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxBehaviorIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxPerceptionCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCompact());
var entity = prefab.Instantiate(scene, "BehaviorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorFast
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBehaviorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxBehaviorBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxBehaviorVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxPerceptionFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionFast());
var entity = prefab.Instantiate(scene, "BehaviorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorPooled
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBehaviorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorBatched`

**目标**：用「批处理」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxBehaviorCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxNavigatorCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxPerceptionPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionPooled());
var entity = prefab.Instantiate(scene, "BehaviorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorBatched
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxBehaviorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxBehaviorStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxNavigatorFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxPerceptionBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionBatched());
var entity = prefab.Instantiate(scene, "BehaviorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorCached
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxBehaviorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxBehaviorShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxNavigatorPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxPerceptionCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCached());
var entity = prefab.Instantiate(scene, "BehaviorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorStreamed
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBehaviorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorShared`

**目标**：用「共享配置」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxBehaviorDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxNavigatorBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxPerceptionStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionStreamed());
var entity = prefab.Instantiate(scene, "BehaviorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorShared
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBehaviorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxBehaviorIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxNavigatorCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxPerceptionShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionShared());
var entity = prefab.Instantiate(scene, "BehaviorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorDeterministic
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxBehaviorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxBehaviorVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxNavigatorStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxPerceptionDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic());
var entity = prefab.Instantiate(scene, "BehaviorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorIncremental
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxBehaviorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BehaviorVerified`

**目标**：用「强校验」策略搭建 AI 域的 Behavior 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBehaviorVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxNavigatorCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxNavigatorShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxPerceptionIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BehaviorVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionIncremental());
var entity = prefab.Instantiate(scene, "BehaviorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBehaviorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBehaviorVerified
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBehaviorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxNavigatorFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxNavigatorDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxPerceptionVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionVerified());
var entity = prefab.Instantiate(scene, "NavigatorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorCompact
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxNavigatorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxNavigatorPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxNavigatorIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxMemoryCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCompact());
var entity = prefab.Instantiate(scene, "NavigatorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorFast
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxNavigatorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxNavigatorBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxNavigatorVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxMemoryFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryFast());
var entity = prefab.Instantiate(scene, "NavigatorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorPooled
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxNavigatorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorBatched`

**目标**：用「批处理」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxNavigatorCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxPerceptionCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxMemoryPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryPooled());
var entity = prefab.Instantiate(scene, "NavigatorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorBatched
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxNavigatorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxNavigatorStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxPerceptionFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxMemoryBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryBatched());
var entity = prefab.Instantiate(scene, "NavigatorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxNavigatorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxNavigatorShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxPerceptionPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxMemoryCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCached());
var entity = prefab.Instantiate(scene, "NavigatorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorStreamed
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxNavigatorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorShared`

**目标**：用「共享配置」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxNavigatorDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxPerceptionBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxMemoryStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryStreamed());
var entity = prefab.Instantiate(scene, "NavigatorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorShared
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxNavigatorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxNavigatorIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxPerceptionCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxMemoryShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryShared());
var entity = prefab.Instantiate(scene, "NavigatorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorDeterministic
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxNavigatorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxNavigatorVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxPerceptionStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxMemoryDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryDeterministic());
var entity = prefab.Instantiate(scene, "NavigatorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorIncremental
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxNavigatorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavigatorVerified`

**目标**：用「强校验」策略搭建 AI 域的 Navigator 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxNavigatorVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxPerceptionCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxPerceptionShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxMemoryIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavigatorVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryIncremental());
var entity = prefab.Instantiate(scene, "NavigatorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxNavigatorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxNavigatorVerified
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxNavigatorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxPerceptionFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxPerceptionDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxMemoryVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryVerified());
var entity = prefab.Instantiate(scene, "PerceptionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionCompact
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPerceptionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxPerceptionPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxPerceptionIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxGoalCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCompact());
var entity = prefab.Instantiate(scene, "PerceptionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPerceptionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxPerceptionBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxPerceptionVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxGoalFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalFast());
var entity = prefab.Instantiate(scene, "PerceptionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionPooled
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPerceptionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionBatched`

**目标**：用「批处理」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxPerceptionCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxMemoryCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxGoalPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalPooled());
var entity = prefab.Instantiate(scene, "PerceptionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionBatched
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxPerceptionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxPerceptionStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxMemoryFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxGoalBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalBatched());
var entity = prefab.Instantiate(scene, "PerceptionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionCached
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPerceptionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxPerceptionShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxMemoryPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxGoalCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCached());
var entity = prefab.Instantiate(scene, "PerceptionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionStreamed
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPerceptionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionShared`

**目标**：用「共享配置」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxPerceptionDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxMemoryBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxGoalStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalStreamed());
var entity = prefab.Instantiate(scene, "PerceptionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionShared
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPerceptionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxPerceptionIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxMemoryCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxGoalShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalShared());
var entity = prefab.Instantiate(scene, "PerceptionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionDeterministic
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPerceptionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxPerceptionVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxMemoryStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxGoalDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalDeterministic());
var entity = prefab.Instantiate(scene, "PerceptionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionIncremental
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxPerceptionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PerceptionVerified`

**目标**：用「强校验」策略搭建 AI 域的 Perception 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPerceptionVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxMemoryCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxMemoryShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxGoalIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PerceptionVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPerceptionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalIncremental());
var entity = prefab.Instantiate(scene, "PerceptionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPerceptionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPerceptionVerified
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPerceptionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxMemoryFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxMemoryDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxGoalVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalVerified());
var entity = prefab.Instantiate(scene, "MemoryCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryCompact
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxMemoryCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxMemoryPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxMemoryIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxPlannerCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCompact());
var entity = prefab.Instantiate(scene, "MemoryFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryFast
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxMemoryFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxMemoryBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxMemoryVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxPlannerFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerFast());
var entity = prefab.Instantiate(scene, "MemoryPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryPooled
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxMemoryPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryBatched`

**目标**：用「批处理」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxMemoryCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxGoalCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxPlannerPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerPooled());
var entity = prefab.Instantiate(scene, "MemoryBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryBatched
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxMemoryBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxMemoryStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxGoalFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxPlannerBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerBatched());
var entity = prefab.Instantiate(scene, "MemoryCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryCached
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxMemoryCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxMemoryShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxGoalPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxPlannerCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCached());
var entity = prefab.Instantiate(scene, "MemoryStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryStreamed
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxMemoryStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryShared`

**目标**：用「共享配置」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxMemoryDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxGoalBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxPlannerStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerStreamed());
var entity = prefab.Instantiate(scene, "MemoryShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryShared
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxMemoryShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxMemoryIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxGoalCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxPlannerShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerShared());
var entity = prefab.Instantiate(scene, "MemoryDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryDeterministic
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxMemoryDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxMemoryVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxGoalStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxPlannerDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerDeterministic());
var entity = prefab.Instantiate(scene, "MemoryIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryIncremental
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxMemoryIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MemoryVerified`

**目标**：用「强校验」策略搭建 AI 域的 Memory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxMemoryVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxGoalCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxGoalShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxPlannerIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MemoryVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxMemoryVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerIncremental());
var entity = prefab.Instantiate(scene, "MemoryVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxMemoryVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxMemoryVerified
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxMemoryVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxGoalFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxGoalDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxPlannerVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerVerified());
var entity = prefab.Instantiate(scene, "GoalCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalCompact
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxGoalCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxGoalPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxGoalIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxBlackboardCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCompact());
var entity = prefab.Instantiate(scene, "GoalFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxGoalFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxGoalBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxGoalVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxBlackboardFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardFast());
var entity = prefab.Instantiate(scene, "GoalPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalPooled
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxGoalPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalBatched`

**目标**：用「批处理」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxGoalCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxPlannerCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxBlackboardPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardPooled());
var entity = prefab.Instantiate(scene, "GoalBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalBatched
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxGoalBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxGoalStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxPlannerFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxBlackboardBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardBatched());
var entity = prefab.Instantiate(scene, "GoalCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalCached
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxGoalCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxGoalShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxPlannerPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxBlackboardCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCached());
var entity = prefab.Instantiate(scene, "GoalStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalStreamed
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxGoalStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalShared`

**目标**：用「共享配置」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxGoalDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxPlannerBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxBlackboardStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardStreamed());
var entity = prefab.Instantiate(scene, "GoalShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxGoalShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxGoalIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxPlannerCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxBlackboardShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardShared());
var entity = prefab.Instantiate(scene, "GoalDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxGoalDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxGoalVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxPlannerStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxBlackboardDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic());
var entity = prefab.Instantiate(scene, "GoalIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalIncremental
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxGoalIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GoalVerified`

**目标**：用「强校验」策略搭建 AI 域的 Goal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxGoalVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxPlannerCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxPlannerShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxBlackboardIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GoalVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxGoalVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardIncremental());
var entity = prefab.Instantiate(scene, "GoalVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxGoalVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxGoalVerified
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxGoalVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxPlannerFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxPlannerDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxBlackboardVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardVerified());
var entity = prefab.Instantiate(scene, "PlannerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerCompact
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPlannerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxPlannerPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxPlannerIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxSelectorCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCompact());
var entity = prefab.Instantiate(scene, "PlannerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPlannerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxPlannerBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxPlannerVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxSelectorFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorFast());
var entity = prefab.Instantiate(scene, "PlannerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerPooled
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPlannerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerBatched`

**目标**：用「批处理」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxPlannerCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxBlackboardCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxSelectorPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorPooled());
var entity = prefab.Instantiate(scene, "PlannerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerBatched
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxPlannerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxPlannerStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxBlackboardFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxSelectorBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorBatched());
var entity = prefab.Instantiate(scene, "PlannerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPlannerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxPlannerShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxBlackboardPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxSelectorCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCached());
var entity = prefab.Instantiate(scene, "PlannerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerStreamed
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPlannerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerShared`

**目标**：用「共享配置」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxPlannerDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxBlackboardBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxSelectorStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorStreamed());
var entity = prefab.Instantiate(scene, "PlannerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerShared
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPlannerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxPlannerIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxBlackboardCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxSelectorShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorShared());
var entity = prefab.Instantiate(scene, "PlannerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPlannerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxPlannerVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxBlackboardStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxSelectorDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorDeterministic());
var entity = prefab.Instantiate(scene, "PlannerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerIncremental
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxPlannerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PlannerVerified`

**目标**：用「强校验」策略搭建 AI 域的 Planner 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPlannerVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxBlackboardCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxBlackboardShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxSelectorIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PlannerVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPlannerVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorIncremental());
var entity = prefab.Instantiate(scene, "PlannerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPlannerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPlannerVerified
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPlannerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxBlackboardFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxBlackboardDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxSelectorVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorVerified());
var entity = prefab.Instantiate(scene, "BlackboardCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardCompact
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxBlackboardCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxBlackboardPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxBlackboardIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxSequenceCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCompact());
var entity = prefab.Instantiate(scene, "BlackboardFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardFast
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBlackboardFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxBlackboardBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxBlackboardVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxSequenceFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceFast());
var entity = prefab.Instantiate(scene, "BlackboardPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardPooled
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBlackboardPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardBatched`

**目标**：用「批处理」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxBlackboardCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxSelectorCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxSequencePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequencePooled());
var entity = prefab.Instantiate(scene, "BlackboardBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardBatched
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxBlackboardBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxBlackboardStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxSelectorFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxSequenceBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceBatched());
var entity = prefab.Instantiate(scene, "BlackboardCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardCached
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxBlackboardCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxBlackboardShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxSelectorPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxSequenceCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCached());
var entity = prefab.Instantiate(scene, "BlackboardStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardStreamed
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBlackboardStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardShared`

**目标**：用「共享配置」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxBlackboardDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxSelectorBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxSequenceStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceStreamed());
var entity = prefab.Instantiate(scene, "BlackboardShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardShared
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBlackboardShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxBlackboardIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxSelectorCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxSequenceShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceShared());
var entity = prefab.Instantiate(scene, "BlackboardDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardDeterministic
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxBlackboardDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxBlackboardVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxSelectorStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxSequenceDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceDeterministic());
var entity = prefab.Instantiate(scene, "BlackboardIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardIncremental
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxBlackboardIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlackboardVerified`

**目标**：用「强校验」策略搭建 AI 域的 Blackboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxBlackboardVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxSelectorCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxSelectorShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxSequenceIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlackboardVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxBlackboardVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceIncremental());
var entity = prefab.Instantiate(scene, "BlackboardVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxBlackboardVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxBlackboardVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxBlackboardVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxSelectorFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxSelectorDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxSequenceVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceVerified());
var entity = prefab.Instantiate(scene, "SelectorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorCompact
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSelectorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxSelectorPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxSelectorIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxDecisionCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCompact());
var entity = prefab.Instantiate(scene, "SelectorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorFast
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSelectorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxSelectorBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxSelectorVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxDecisionFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionFast());
var entity = prefab.Instantiate(scene, "SelectorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorPooled
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSelectorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorBatched`

**目标**：用「批处理」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxSelectorCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxSequenceCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxDecisionPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionPooled());
var entity = prefab.Instantiate(scene, "SelectorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxSelectorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxSelectorStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxSequenceFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxDecisionBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionBatched());
var entity = prefab.Instantiate(scene, "SelectorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorCached
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSelectorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxSelectorShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxSequencePooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxDecisionCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequencePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCached());
var entity = prefab.Instantiate(scene, "SelectorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorStreamed
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSelectorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorShared`

**目标**：用「共享配置」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxSelectorDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxSequenceBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxDecisionStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionStreamed());
var entity = prefab.Instantiate(scene, "SelectorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSelectorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxSelectorIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxSequenceCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxDecisionShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionShared());
var entity = prefab.Instantiate(scene, "SelectorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorDeterministic
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSelectorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxSelectorVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxSequenceStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxDecisionDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionDeterministic());
var entity = prefab.Instantiate(scene, "SelectorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorIncremental
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxSelectorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SelectorVerified`

**目标**：用「强校验」策略搭建 AI 域的 Selector 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSelectorVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxSequenceCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxSequenceShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxDecisionIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SelectorVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSelectorVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionIncremental());
var entity = prefab.Instantiate(scene, "SelectorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSelectorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSelectorVerified
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSelectorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxSequenceFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxSequenceDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxDecisionVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionVerified());
var entity = prefab.Instantiate(scene, "SequenceCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceCompact
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSequenceCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxSequencePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxSequenceIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxPatrolCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequencePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCompact());
var entity = prefab.Instantiate(scene, "SequenceFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceFast
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSequenceFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequencePooled`

**目标**：用「池化复用」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequencePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxSequenceBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxSequenceVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxPatrolFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequencePooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequencePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolFast());
var entity = prefab.Instantiate(scene, "SequencePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequencePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequencePooled
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSequencePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceBatched`

**目标**：用「批处理」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxSequenceCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxDecisionCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxPatrolPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolPooled());
var entity = prefab.Instantiate(scene, "SequenceBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceBatched
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxSequenceBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxSequenceStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxDecisionFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxPatrolBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolBatched());
var entity = prefab.Instantiate(scene, "SequenceCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceCached
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSequenceCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxSequenceShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxDecisionPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxPatrolCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCached());
var entity = prefab.Instantiate(scene, "SequenceStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceStreamed
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSequenceStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceShared`

**目标**：用「共享配置」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxSequenceDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxDecisionBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxPatrolStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolStreamed());
var entity = prefab.Instantiate(scene, "SequenceShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSequenceShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxSequenceIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxDecisionCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxPatrolShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolShared());
var entity = prefab.Instantiate(scene, "SequenceDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSequenceDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxSequenceVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxDecisionStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxPatrolDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolDeterministic());
var entity = prefab.Instantiate(scene, "SequenceIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceIncremental
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxSequenceIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SequenceVerified`

**目标**：用「强校验」策略搭建 AI 域的 Sequence 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSequenceVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxDecisionCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxDecisionShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxPatrolIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SequenceVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSequenceVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolIncremental());
var entity = prefab.Instantiate(scene, "SequenceVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSequenceVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSequenceVerified
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSequenceVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxDecisionFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxDecisionDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxPatrolVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolVerified());
var entity = prefab.Instantiate(scene, "DecisionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionCompact
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxDecisionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxDecisionPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxDecisionIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxSquadCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCompact());
var entity = prefab.Instantiate(scene, "DecisionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionFast
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDecisionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxDecisionBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxDecisionVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxSquadFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadFast());
var entity = prefab.Instantiate(scene, "DecisionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionPooled
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDecisionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionBatched`

**目标**：用「批处理」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxDecisionCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxPatrolCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxSquadPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadPooled());
var entity = prefab.Instantiate(scene, "DecisionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionBatched
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxDecisionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxDecisionStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxPatrolFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxSquadBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadBatched());
var entity = prefab.Instantiate(scene, "DecisionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionCached
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxDecisionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxDecisionShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxPatrolPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxSquadCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCached());
var entity = prefab.Instantiate(scene, "DecisionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionStreamed
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDecisionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionShared`

**目标**：用「共享配置」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxDecisionDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxPatrolBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxSquadStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadStreamed());
var entity = prefab.Instantiate(scene, "DecisionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionShared
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDecisionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxDecisionIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxPatrolCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxSquadShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadShared());
var entity = prefab.Instantiate(scene, "DecisionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionDeterministic
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxDecisionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxDecisionVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxPatrolStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxSquadDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadDeterministic());
var entity = prefab.Instantiate(scene, "DecisionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionIncremental
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxDecisionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecisionVerified`

**目标**：用「强校验」策略搭建 AI 域的 Decision 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDecisionVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxPatrolCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxPatrolShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxSquadIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecisionVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDecisionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadIncremental());
var entity = prefab.Instantiate(scene, "DecisionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDecisionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDecisionVerified
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDecisionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxPatrolFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxPatrolDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxSquadVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadVerified());
var entity = prefab.Instantiate(scene, "PatrolCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolCompact
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPatrolCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxPatrolPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxPatrolIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxThreatCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCompact());
var entity = prefab.Instantiate(scene, "PatrolFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolFast
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPatrolFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxPatrolBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxPatrolVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxThreatFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatFast());
var entity = prefab.Instantiate(scene, "PatrolPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolPooled
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPatrolPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolBatched`

**目标**：用「批处理」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxPatrolCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxSquadCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxThreatPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatPooled());
var entity = prefab.Instantiate(scene, "PatrolBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxPatrolBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxPatrolStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxSquadFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxThreatBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatBatched());
var entity = prefab.Instantiate(scene, "PatrolCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPatrolCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxPatrolShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxSquadPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxThreatCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCached());
var entity = prefab.Instantiate(scene, "PatrolStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolStreamed
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPatrolStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolShared`

**目标**：用「共享配置」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxPatrolDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxSquadBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxThreatStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatStreamed());
var entity = prefab.Instantiate(scene, "PatrolShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolShared
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPatrolShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxPatrolIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxSquadCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxThreatShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatShared());
var entity = prefab.Instantiate(scene, "PatrolDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolDeterministic
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxPatrolDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxPatrolVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxSquadStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxThreatDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatDeterministic());
var entity = prefab.Instantiate(scene, "PatrolIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolIncremental
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxPatrolIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PatrolVerified`

**目标**：用「强校验」策略搭建 AI 域的 Patrol 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxPatrolVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxSquadCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxSquadShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxThreatIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PatrolVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxPatrolVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatIncremental());
var entity = prefab.Instantiate(scene, "PatrolVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxPatrolVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxPatrolVerified
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxPatrolVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxSquadFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxSquadDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxThreatVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatVerified());
var entity = prefab.Instantiate(scene, "SquadCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadCompact
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSquadCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxSquadPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxSquadIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxUtilityCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCompact());
var entity = prefab.Instantiate(scene, "SquadFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadFast
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSquadFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxSquadBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxSquadVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxUtilityFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityFast());
var entity = prefab.Instantiate(scene, "SquadPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadPooled
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSquadPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadBatched`

**目标**：用「批处理」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxSquadCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxThreatCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxUtilityPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityPooled());
var entity = prefab.Instantiate(scene, "SquadBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadBatched
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxSquadBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxSquadStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxThreatFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxUtilityBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityBatched());
var entity = prefab.Instantiate(scene, "SquadCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadCached
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSquadCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxSquadShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxThreatPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxUtilityCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCached());
var entity = prefab.Instantiate(scene, "SquadStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadStreamed
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSquadStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadShared`

**目标**：用「共享配置」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxSquadDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxThreatBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxUtilityStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityStreamed());
var entity = prefab.Instantiate(scene, "SquadShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSquadShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxSquadIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxThreatCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxUtilityShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityShared());
var entity = prefab.Instantiate(scene, "SquadDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxSquadDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxSquadVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxThreatStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxUtilityDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic());
var entity = prefab.Instantiate(scene, "SquadIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadIncremental
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxSquadIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SquadVerified`

**目标**：用「强校验」策略搭建 AI 域的 Squad 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSquadVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxThreatCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxThreatShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxUtilityIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SquadVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSquadVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityIncremental());
var entity = prefab.Instantiate(scene, "SquadVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSquadVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSquadVerified
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSquadVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxThreatFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxThreatDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxUtilityVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityVerified());
var entity = prefab.Instantiate(scene, "ThreatCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatCompact
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxThreatCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxThreatPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxThreatIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxLearningCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCompact());
var entity = prefab.Instantiate(scene, "ThreatFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatFast
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxThreatFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxThreatBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxThreatVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxLearningFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningFast());
var entity = prefab.Instantiate(scene, "ThreatPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatPooled
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxThreatPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatBatched`

**目标**：用「批处理」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxThreatCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxUtilityCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxLearningPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningPooled());
var entity = prefab.Instantiate(scene, "ThreatBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatBatched
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxThreatBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxThreatStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxUtilityFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxLearningBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningBatched());
var entity = prefab.Instantiate(scene, "ThreatCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatCached
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxThreatCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxThreatShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxUtilityPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxLearningCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCached());
var entity = prefab.Instantiate(scene, "ThreatStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatStreamed
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxThreatStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatShared`

**目标**：用「共享配置」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxThreatDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxUtilityBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxLearningStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningStreamed());
var entity = prefab.Instantiate(scene, "ThreatShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatShared
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxThreatShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxThreatIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxUtilityCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxLearningShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningShared());
var entity = prefab.Instantiate(scene, "ThreatDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxThreatDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxThreatVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxUtilityStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxLearningDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningDeterministic());
var entity = prefab.Instantiate(scene, "ThreatIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatIncremental
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxThreatIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThreatVerified`

**目标**：用「强校验」策略搭建 AI 域的 Threat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxThreatVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxUtilityCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxUtilityShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxLearningIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThreatVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxThreatVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningIncremental());
var entity = prefab.Instantiate(scene, "ThreatVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxThreatVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxThreatVerified
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxThreatVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxUtilityFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxUtilityDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxLearningVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningVerified());
var entity = prefab.Instantiate(scene, "UtilityCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityCompact
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxUtilityCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxUtilityPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxUtilityIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxDialogueCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCompact());
var entity = prefab.Instantiate(scene, "UtilityFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxUtilityFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxUtilityBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxUtilityVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxDialogueFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueFast());
var entity = prefab.Instantiate(scene, "UtilityPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityPooled
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxUtilityPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityBatched`

**目标**：用「批处理」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxUtilityCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxLearningCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxDialoguePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialoguePooled());
var entity = prefab.Instantiate(scene, "UtilityBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityBatched
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxUtilityBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxUtilityStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxLearningFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxDialogueBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueBatched());
var entity = prefab.Instantiate(scene, "UtilityCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityCached
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxUtilityCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxUtilityShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxLearningPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxDialogueCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCached());
var entity = prefab.Instantiate(scene, "UtilityStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityStreamed
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxUtilityStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityShared`

**目标**：用「共享配置」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxUtilityDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxLearningBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxDialogueStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueStreamed());
var entity = prefab.Instantiate(scene, "UtilityShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityShared
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxUtilityShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxUtilityIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxLearningCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxDialogueShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueShared());
var entity = prefab.Instantiate(scene, "UtilityDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityDeterministic
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxUtilityDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxUtilityVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxLearningStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxDialogueDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueDeterministic());
var entity = prefab.Instantiate(scene, "UtilityIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityIncremental
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxUtilityIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `UtilityVerified`

**目标**：用「强校验」策略搭建 AI 域的 Utility 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxUtilityVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxLearningCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxLearningShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxDialogueIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("UtilityVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxUtilityVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueIncremental());
var entity = prefab.Instantiate(scene, "UtilityVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxUtilityVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxUtilityVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxUtilityVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxLearningFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxLearningDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxDialogueVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueVerified());
var entity = prefab.Instantiate(scene, "LearningCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningCompact
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxLearningCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxLearningPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxLearningIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxScheduleCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCompact());
var entity = prefab.Instantiate(scene, "LearningFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningFast
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxLearningFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxLearningBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxLearningVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxScheduleFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleFast());
var entity = prefab.Instantiate(scene, "LearningPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningPooled
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxLearningPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningBatched`

**目标**：用「批处理」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxLearningCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxDialogueCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxSchedulePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSchedulePooled());
var entity = prefab.Instantiate(scene, "LearningBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxLearningBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxLearningStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxDialogueFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxScheduleBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleBatched());
var entity = prefab.Instantiate(scene, "LearningCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxLearningCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxLearningShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxDialoguePooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxScheduleCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialoguePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCached());
var entity = prefab.Instantiate(scene, "LearningStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningStreamed
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxLearningStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningShared`

**目标**：用「共享配置」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxLearningDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxDialogueBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxScheduleStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleStreamed());
var entity = prefab.Instantiate(scene, "LearningShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningShared
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxLearningShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxLearningIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxDialogueCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxScheduleShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleShared());
var entity = prefab.Instantiate(scene, "LearningDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningDeterministic
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxLearningDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxLearningVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxDialogueStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxScheduleDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleDeterministic());
var entity = prefab.Instantiate(scene, "LearningIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningIncremental
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxLearningIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LearningVerified`

**目标**：用「强校验」策略搭建 AI 域的 Learning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxLearningVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxDialogueCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxDialogueShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxScheduleIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LearningVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxLearningVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleIncremental());
var entity = prefab.Instantiate(scene, "LearningVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxLearningVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxLearningVerified
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxLearningVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxDialogueFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxDialogueDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxScheduleVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleVerified());
var entity = prefab.Instantiate(scene, "DialogueCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueCompact
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxDialogueCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxDialoguePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxDialogueIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxTerritoryCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialoguePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCompact());
var entity = prefab.Instantiate(scene, "DialogueFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueFast
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDialogueFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialoguePooled`

**目标**：用「池化复用」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialoguePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxDialogueBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxDialogueVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxTerritoryFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialoguePooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialoguePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryFast());
var entity = prefab.Instantiate(scene, "DialoguePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialoguePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialoguePooled
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDialoguePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueBatched`

**目标**：用「批处理」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxDialogueCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxScheduleCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxTerritoryPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryPooled());
var entity = prefab.Instantiate(scene, "DialogueBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueBatched
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxDialogueBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxDialogueStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxScheduleFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxTerritoryBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryBatched());
var entity = prefab.Instantiate(scene, "DialogueCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueCached
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxDialogueCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxDialogueShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxSchedulePooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxTerritoryCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSchedulePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCached());
var entity = prefab.Instantiate(scene, "DialogueStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueStreamed
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDialogueStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueShared`

**目标**：用「共享配置」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxDialogueDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxScheduleBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxTerritoryStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryStreamed());
var entity = prefab.Instantiate(scene, "DialogueShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueShared
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDialogueShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxDialogueIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxScheduleCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxTerritoryShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryShared());
var entity = prefab.Instantiate(scene, "DialogueDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueDeterministic
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxDialogueDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxDialogueVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxScheduleStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxTerritoryDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic());
var entity = prefab.Instantiate(scene, "DialogueIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueIncremental
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxDialogueIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DialogueVerified`

**目标**：用「强校验」策略搭建 AI 域的 Dialogue 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxDialogueVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxScheduleCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxScheduleShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxTerritoryIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DialogueVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxDialogueVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryIncremental());
var entity = prefab.Instantiate(scene, "DialogueVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxDialogueVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxDialogueVerified
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxDialogueVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxScheduleFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxScheduleDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxTerritoryVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryVerified());
var entity = prefab.Instantiate(scene, "ScheduleCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleCompact
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxScheduleCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxSchedulePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxScheduleIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxAttentionCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxSchedulePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCompact());
var entity = prefab.Instantiate(scene, "ScheduleFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleFast
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxScheduleFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SchedulePooled`

**目标**：用「池化复用」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxSchedulePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxScheduleBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxScheduleVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxAttentionFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SchedulePooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxSchedulePooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionFast());
var entity = prefab.Instantiate(scene, "SchedulePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxSchedulePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxSchedulePooled
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxSchedulePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleBatched`

**目标**：用「批处理」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxScheduleCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxTerritoryCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxAttentionPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionPooled());
var entity = prefab.Instantiate(scene, "ScheduleBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleBatched
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxScheduleBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxScheduleStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxTerritoryFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxAttentionBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionBatched());
var entity = prefab.Instantiate(scene, "ScheduleCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleCached
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxScheduleCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxScheduleShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxTerritoryPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxAttentionCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCached());
var entity = prefab.Instantiate(scene, "ScheduleStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleStreamed
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxScheduleStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleShared`

**目标**：用「共享配置」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxScheduleDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxTerritoryBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxAttentionStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionStreamed());
var entity = prefab.Instantiate(scene, "ScheduleShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleShared
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxScheduleShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxScheduleIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxTerritoryCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxAttentionShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionShared());
var entity = prefab.Instantiate(scene, "ScheduleDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleDeterministic
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxScheduleDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxScheduleVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxTerritoryStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxAttentionDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionDeterministic());
var entity = prefab.Instantiate(scene, "ScheduleIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleIncremental
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxScheduleIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScheduleVerified`

**目标**：用「强校验」策略搭建 AI 域的 Schedule 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxScheduleVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxTerritoryCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxTerritoryShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxAttentionIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScheduleVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxScheduleVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionIncremental());
var entity = prefab.Instantiate(scene, "ScheduleVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxScheduleVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxScheduleVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxScheduleVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxTerritoryFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxTerritoryDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxAttentionVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionVerified());
var entity = prefab.Instantiate(scene, "TerritoryCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryCompact
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxTerritoryCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxTerritoryPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxTerritoryIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxIntentCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCompact());
var entity = prefab.Instantiate(scene, "TerritoryFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxTerritoryFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxTerritoryBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxTerritoryVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxIntentFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentFast());
var entity = prefab.Instantiate(scene, "TerritoryPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryPooled
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxTerritoryPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryBatched`

**目标**：用「批处理」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxTerritoryCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxAttentionCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxIntentPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentPooled());
var entity = prefab.Instantiate(scene, "TerritoryBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryBatched
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxTerritoryBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxTerritoryStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxAttentionFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxIntentBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentBatched());
var entity = prefab.Instantiate(scene, "TerritoryCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryCached
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxTerritoryCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxTerritoryShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxAttentionPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxIntentCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCached());
var entity = prefab.Instantiate(scene, "TerritoryStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryStreamed
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxTerritoryStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryShared`

**目标**：用「共享配置」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxTerritoryDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxAttentionBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxIntentStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentStreamed());
var entity = prefab.Instantiate(scene, "TerritoryShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryShared
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxTerritoryShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxTerritoryIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxAttentionCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxIntentShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentShared());
var entity = prefab.Instantiate(scene, "TerritoryDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxTerritoryDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxTerritoryVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxAttentionStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxIntentDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentDeterministic());
var entity = prefab.Instantiate(scene, "TerritoryIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryIncremental
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxTerritoryIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerritoryVerified`

**目标**：用「强校验」策略搭建 AI 域的 Territory 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxTerritoryVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxAttentionCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxAttentionShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxIntentIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerritoryVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxTerritoryVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentIncremental());
var entity = prefab.Instantiate(scene, "TerritoryVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxTerritoryVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxTerritoryVerified
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxTerritoryVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxAttentionFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxAttentionDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxIntentVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentVerified());
var entity = prefab.Instantiate(scene, "AttentionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionCompact
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxAttentionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxAttentionPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxAttentionIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxBehaviorCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCompact());
var entity = prefab.Instantiate(scene, "AttentionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionFast
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxAttentionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxAttentionBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxAttentionVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxBehaviorFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorFast());
var entity = prefab.Instantiate(scene, "AttentionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionPooled
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxAttentionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionBatched`

**目标**：用「批处理」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxAttentionCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxIntentCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxBehaviorPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorPooled());
var entity = prefab.Instantiate(scene, "AttentionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionBatched
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxAttentionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxAttentionStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxIntentFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxBehaviorBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorBatched());
var entity = prefab.Instantiate(scene, "AttentionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionCached
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxAttentionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxAttentionShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxIntentPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxBehaviorCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCached());
var entity = prefab.Instantiate(scene, "AttentionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionStreamed
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxAttentionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionShared`

**目标**：用「共享配置」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxAttentionDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxIntentBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxBehaviorStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorStreamed());
var entity = prefab.Instantiate(scene, "AttentionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionShared
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxAttentionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxAttentionIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxIntentCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxBehaviorShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorShared());
var entity = prefab.Instantiate(scene, "AttentionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionDeterministic
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxAttentionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxAttentionVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxIntentStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxBehaviorDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic());
var entity = prefab.Instantiate(scene, "AttentionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionIncremental
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxAttentionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttentionVerified`

**目标**：用「强校验」策略搭建 AI 域的 Attention 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxAttentionVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxIntentCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxIntentShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxBehaviorIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttentionVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxAttentionVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorIncremental());
var entity = prefab.Instantiate(scene, "AttentionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxAttentionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxAttentionVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxAttentionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentCompact`

**目标**：用「紧凑布局」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAIxIntentFast` | 热路径优先 | 69 | 辅助输入 |
| `BkAIxIntentDeterministic` | 确定性 | 86 | 状态记录 |
| `BkAIxBehaviorVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentCompact");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorVerified());
var entity = prefab.Instantiate(scene, "IntentCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentCompact
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 69 + 86 + 116 = **353 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.118%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxIntentCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentFast`

**目标**：用「热路径优先」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentFast` | 热路径优先 | 69 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAIxIntentPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAIxIntentIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAIxNavigatorCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentFast");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCompact());
var entity = prefab.Instantiate(scene, "IntentFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentFast
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
InlineBudget=8
```

**预算合计**

- 主块 69 ticks + 辅助 88 + 70 + 82 = **309 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.854%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxIntentFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentPooled`

**目标**：用「池化复用」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAIxIntentBatched` | 批处理 | 67 | 辅助输入 |
| `BkAIxIntentVerified` | 强校验 | 116 | 状态记录 |
| `BkAIxNavigatorFast` | 热路径优先 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentPooled");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorFast());
var entity = prefab.Instantiate(scene, "IntentPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentPooled
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 67 + 116 + 69 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxIntentPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentBatched`

**目标**：用「批处理」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentBatched` | 批处理 | 67 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAIxIntentCached` | 缓存结果 | 87 | 辅助输入 |
| `BkAIxBehaviorCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAIxNavigatorPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentBatched");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorPooled());
var entity = prefab.Instantiate(scene, "IntentBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 67 ticks + 辅助 87 + 82 + 88 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAIxIntentBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentCached`

**目标**：用「缓存结果」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentCached` | 缓存结果 | 87 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAIxIntentStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkAIxBehaviorFast` | 热路径优先 | 69 | 状态记录 |
| `BkAIxNavigatorBatched` | 批处理 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentCached");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorFast());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorBatched());
var entity = prefab.Instantiate(scene, "IntentCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentCached
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
CacheVersion=0
```

**预算合计**

- 主块 87 ticks + 辅助 99 + 69 + 67 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxIntentCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentStreamed`

**目标**：用「流式加载」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAIxIntentShared` | 共享配置 | 53 | 辅助输入 |
| `BkAIxBehaviorPooled` | 池化复用 | 88 | 状态记录 |
| `BkAIxNavigatorCached` | 缓存结果 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentStreamed");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorPooled());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorCached());
var entity = prefab.Instantiate(scene, "IntentStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentStreamed
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 53 + 88 + 87 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxIntentStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentShared`

**目标**：用「共享配置」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentShared` | 共享配置 | 53 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAIxIntentDeterministic` | 确定性 | 86 | 辅助输入 |
| `BkAIxBehaviorBatched` | 批处理 | 67 | 状态记录 |
| `BkAIxNavigatorStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentShared");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorBatched());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorStreamed());
var entity = prefab.Instantiate(scene, "IntentShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

**预算合计**

- 主块 53 ticks + 辅助 86 + 67 + 99 = **305 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.83%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxIntentShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentDeterministic`

**目标**：用「确定性」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentDeterministic` | 确定性 | 86 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAIxIntentIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAIxBehaviorCached` | 缓存结果 | 87 | 状态记录 |
| `BkAIxNavigatorShared` | 共享配置 | 53 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentDeterministic");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentDeterministic());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCached());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorShared());
var entity = prefab.Instantiate(scene, "IntentDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentDeterministic
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 86 ticks + 辅助 70 + 87 + 53 = **296 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.776%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAIxIntentDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentIncremental`

**目标**：用「增量更新」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAIxIntentVerified` | 强校验 | 116 | 辅助输入 |
| `BkAIxBehaviorStreamed` | 流式加载 | 99 | 状态记录 |
| `BkAIxNavigatorDeterministic` | 确定性 | 86 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentIncremental");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentIncremental());
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorStreamed());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic());
var entity = prefab.Instantiate(scene, "IntentIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentIncremental
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 116 + 99 + 86 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAIxIntentIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IntentVerified`

**目标**：用「强校验」策略搭建 AI 域的 Intent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAIxIntentVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAIxBehaviorCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAIxBehaviorShared` | 共享配置 | 53 | 状态记录 |
| `BkAIxNavigatorIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IntentVerified");
prefab.With(new YamaEngine.Bricks.AI.BkAIxIntentVerified());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorCompact());
prefab.With(new YamaEngine.Bricks.AI.BkAIxBehaviorShared());
prefab.With(new YamaEngine.Bricks.AI.BkAIxNavigatorIncremental());
var entity = prefab.Instantiate(scene, "IntentVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.AI.BkAIxIntentVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAIxIntentVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 82 + 53 + 70 = **321 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.926%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAIxIntentVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_AI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

