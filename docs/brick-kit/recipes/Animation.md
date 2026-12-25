# 搭积木食谱 · Animation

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

### 场景 `ClipCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniClipFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniClipDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniStateVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateVerified());
var entity = prefab.Instantiate(scene, "ClipCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipCompact
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniClipCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniClipPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniClipIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniTransitionCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCompact());
var entity = prefab.Instantiate(scene, "ClipFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipFast
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniClipFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniClipBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniClipVerified` | 强校验 | 124 | 状态记录 |
| `BkAniTransitionFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionFast());
var entity = prefab.Instantiate(scene, "ClipPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipPooled
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniClipPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniClipCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniStateCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniTransitionPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionPooled());
var entity = prefab.Instantiate(scene, "ClipBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipBatched
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniClipBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniClipStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniStateFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniTransitionBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionBatched());
var entity = prefab.Instantiate(scene, "ClipCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniClipCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniClipShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniStatePooled` | 池化复用 | 88 | 状态记录 |
| `BkAniTransitionCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStatePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCached());
var entity = prefab.Instantiate(scene, "ClipStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniClipStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniClipDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniStateBatched` | 批处理 | 71 | 状态记录 |
| `BkAniTransitionStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionStreamed());
var entity = prefab.Instantiate(scene, "ClipShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniClipShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniClipIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniStateCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniTransitionShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionShared());
var entity = prefab.Instantiate(scene, "ClipDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipDeterministic
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniClipDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniClipVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniStateStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniTransitionDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionDeterministic());
var entity = prefab.Instantiate(scene, "ClipIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniClipIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniClipVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniStateCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniStateShared` | 共享配置 | 55 | 状态记录 |
| `BkAniTransitionIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionIncremental());
var entity = prefab.Instantiate(scene, "ClipVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniClipVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniClipVerified
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniClipVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniStateFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniStateDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniTransitionVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionVerified());
var entity = prefab.Instantiate(scene, "StateCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateCompact
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniStateCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniStatePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniStateIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniBlendCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStatePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCompact());
var entity = prefab.Instantiate(scene, "StateFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateFast
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniStateFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StatePooled`

**目标**：用「池化复用」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStatePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniStateBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniStateVerified` | 强校验 | 124 | 状态记录 |
| `BkAniBlendFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StatePooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStatePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendFast());
var entity = prefab.Instantiate(scene, "StatePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStatePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStatePooled
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniStatePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateBatched`

**目标**：用「批处理」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniStateCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniTransitionCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniBlendPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendPooled());
var entity = prefab.Instantiate(scene, "StateBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateBatched
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniStateBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniStateStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniTransitionFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniBlendBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendBatched());
var entity = prefab.Instantiate(scene, "StateCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateCached
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniStateCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniStateShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniTransitionPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniBlendCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCached());
var entity = prefab.Instantiate(scene, "StateStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateStreamed
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniStateStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateShared`

**目标**：用「共享配置」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniStateDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniTransitionBatched` | 批处理 | 71 | 状态记录 |
| `BkAniBlendStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendStreamed());
var entity = prefab.Instantiate(scene, "StateShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateShared
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniStateShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniStateIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniTransitionCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniBlendShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendShared());
var entity = prefab.Instantiate(scene, "StateDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateDeterministic
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniStateDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniStateVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniTransitionStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniBlendDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendDeterministic());
var entity = prefab.Instantiate(scene, "StateIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateIncremental
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniStateIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StateVerified`

**目标**：用「强校验」策略搭建 Animation 域的 State 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniStateVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniTransitionCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniTransitionShared` | 共享配置 | 55 | 状态记录 |
| `BkAniBlendIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StateVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendIncremental());
var entity = prefab.Instantiate(scene, "StateVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniStateVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniStateVerified
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniStateVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniTransitionFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniTransitionDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniBlendVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendVerified());
var entity = prefab.Instantiate(scene, "TransitionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionCompact
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniTransitionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniTransitionPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniTransitionIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniLayerCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCompact());
var entity = prefab.Instantiate(scene, "TransitionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionFast
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTransitionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniTransitionBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniTransitionVerified` | 强校验 | 124 | 状态记录 |
| `BkAniLayerFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerFast());
var entity = prefab.Instantiate(scene, "TransitionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionPooled
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTransitionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniTransitionCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniBlendCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniLayerPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerPooled());
var entity = prefab.Instantiate(scene, "TransitionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionBatched
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniTransitionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniTransitionStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniBlendFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniLayerBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerBatched());
var entity = prefab.Instantiate(scene, "TransitionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionCached
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniTransitionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniTransitionShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniBlendPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniLayerCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCached());
var entity = prefab.Instantiate(scene, "TransitionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionStreamed
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTransitionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniTransitionDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniBlendBatched` | 批处理 | 71 | 状态记录 |
| `BkAniLayerStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerStreamed());
var entity = prefab.Instantiate(scene, "TransitionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionShared
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTransitionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniTransitionIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniBlendCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniLayerShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerShared());
var entity = prefab.Instantiate(scene, "TransitionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionDeterministic
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniTransitionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniTransitionVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniBlendStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniLayerDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerDeterministic());
var entity = prefab.Instantiate(scene, "TransitionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionIncremental
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniTransitionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTransitionVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniBlendCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniBlendShared` | 共享配置 | 55 | 状态记录 |
| `BkAniLayerIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTransitionVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerIncremental());
var entity = prefab.Instantiate(scene, "TransitionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTransitionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTransitionVerified
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTransitionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniBlendFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniBlendDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniLayerVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerVerified());
var entity = prefab.Instantiate(scene, "BlendCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendCompact
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniBlendCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniBlendPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniBlendIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniMaskCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCompact());
var entity = prefab.Instantiate(scene, "BlendFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendFast
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBlendFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniBlendBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniBlendVerified` | 强校验 | 124 | 状态记录 |
| `BkAniMaskFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskFast());
var entity = prefab.Instantiate(scene, "BlendPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendPooled
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBlendPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniBlendCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniLayerCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniMaskPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskPooled());
var entity = prefab.Instantiate(scene, "BlendBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendBatched
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniBlendBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniBlendStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniLayerFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniMaskBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskBatched());
var entity = prefab.Instantiate(scene, "BlendCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendCached
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniBlendCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniBlendShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniLayerPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniMaskCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCached());
var entity = prefab.Instantiate(scene, "BlendStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendStreamed
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBlendStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniBlendDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniLayerBatched` | 批处理 | 71 | 状态记录 |
| `BkAniMaskStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskStreamed());
var entity = prefab.Instantiate(scene, "BlendShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendShared
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBlendShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniBlendIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniLayerCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniMaskShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskShared());
var entity = prefab.Instantiate(scene, "BlendDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendDeterministic
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniBlendDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniBlendVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniLayerStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniMaskDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskDeterministic());
var entity = prefab.Instantiate(scene, "BlendIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniBlendIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BlendVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Blend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBlendVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniLayerCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniLayerShared` | 共享配置 | 55 | 状态记录 |
| `BkAniMaskIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BlendVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBlendVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskIncremental());
var entity = prefab.Instantiate(scene, "BlendVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBlendVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBlendVerified
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBlendVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniLayerFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniLayerDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniMaskVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskVerified());
var entity = prefab.Instantiate(scene, "LayerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerCompact
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniLayerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniLayerPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniLayerIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniIkCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCompact());
var entity = prefab.Instantiate(scene, "LayerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerFast
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniLayerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniLayerBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniLayerVerified` | 强校验 | 124 | 状态记录 |
| `BkAniIkFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkFast());
var entity = prefab.Instantiate(scene, "LayerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerPooled
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniLayerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniLayerCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniMaskCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniIkPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkPooled());
var entity = prefab.Instantiate(scene, "LayerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerBatched
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniLayerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniLayerStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniMaskFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniIkBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkBatched());
var entity = prefab.Instantiate(scene, "LayerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniLayerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniLayerShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniMaskPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniIkCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCached());
var entity = prefab.Instantiate(scene, "LayerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerStreamed
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniLayerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniLayerDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniMaskBatched` | 批处理 | 71 | 状态记录 |
| `BkAniIkStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkStreamed());
var entity = prefab.Instantiate(scene, "LayerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerShared
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniLayerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniLayerIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniMaskCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniIkShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkShared());
var entity = prefab.Instantiate(scene, "LayerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerDeterministic
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniLayerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniLayerVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniMaskStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniIkDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkDeterministic());
var entity = prefab.Instantiate(scene, "LayerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerIncremental
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniLayerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniLayerVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniMaskCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniMaskShared` | 共享配置 | 55 | 状态记录 |
| `BkAniIkIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniLayerVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkIncremental());
var entity = prefab.Instantiate(scene, "LayerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniLayerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniLayerVerified
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniLayerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniMaskFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniMaskDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniIkVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkVerified());
var entity = prefab.Instantiate(scene, "MaskCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskCompact
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniMaskCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniMaskPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniMaskIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniBoneCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCompact());
var entity = prefab.Instantiate(scene, "MaskFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskFast
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMaskFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniMaskBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniMaskVerified` | 强校验 | 124 | 状态记录 |
| `BkAniBoneFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneFast());
var entity = prefab.Instantiate(scene, "MaskPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskPooled
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMaskPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniMaskCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniIkCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniBonePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBonePooled());
var entity = prefab.Instantiate(scene, "MaskBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskBatched
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniMaskBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniMaskStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniIkFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniBoneBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneBatched());
var entity = prefab.Instantiate(scene, "MaskCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskCached
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniMaskCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniMaskShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniIkPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniBoneCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCached());
var entity = prefab.Instantiate(scene, "MaskStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskStreamed
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMaskStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniMaskDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniIkBatched` | 批处理 | 71 | 状态记录 |
| `BkAniBoneStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneStreamed());
var entity = prefab.Instantiate(scene, "MaskShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskShared
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMaskShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniMaskIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniIkCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniBoneShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneShared());
var entity = prefab.Instantiate(scene, "MaskDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskDeterministic
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniMaskDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniMaskVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniIkStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniBoneDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneDeterministic());
var entity = prefab.Instantiate(scene, "MaskIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskIncremental
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniMaskIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaskVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Mask 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMaskVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniIkCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniIkShared` | 共享配置 | 55 | 状态记录 |
| `BkAniBoneIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaskVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMaskVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneIncremental());
var entity = prefab.Instantiate(scene, "MaskVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMaskVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMaskVerified
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMaskVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniIkFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniIkDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniBoneVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneVerified());
var entity = prefab.Instantiate(scene, "IkCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkCompact
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniIkCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniIkPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniIkIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniCurveCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCompact());
var entity = prefab.Instantiate(scene, "IkFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkFast
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniIkFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniIkBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniIkVerified` | 强校验 | 124 | 状态记录 |
| `BkAniCurveFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveFast());
var entity = prefab.Instantiate(scene, "IkPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkPooled
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniIkPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniIkCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniBoneCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniCurvePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurvePooled());
var entity = prefab.Instantiate(scene, "IkBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkBatched
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniIkBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniIkStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniBoneFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniCurveBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveBatched());
var entity = prefab.Instantiate(scene, "IkCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkCached
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniIkCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniIkShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniBonePooled` | 池化复用 | 88 | 状态记录 |
| `BkAniCurveCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBonePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCached());
var entity = prefab.Instantiate(scene, "IkStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkStreamed
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniIkStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniIkDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniBoneBatched` | 批处理 | 71 | 状态记录 |
| `BkAniCurveStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveStreamed());
var entity = prefab.Instantiate(scene, "IkShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkShared
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniIkShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniIkIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniBoneCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniCurveShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveShared());
var entity = prefab.Instantiate(scene, "IkDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkDeterministic
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniIkDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniIkVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniBoneStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniCurveDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveDeterministic());
var entity = prefab.Instantiate(scene, "IkIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkIncremental
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniIkIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `IkVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Ik 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniIkVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniBoneCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniBoneShared` | 共享配置 | 55 | 状态记录 |
| `BkAniCurveIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("IkVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniIkVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveIncremental());
var entity = prefab.Instantiate(scene, "IkVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniIkVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniIkVerified
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniIkVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniBoneFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniBoneDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniCurveVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveVerified());
var entity = prefab.Instantiate(scene, "BoneCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneCompact
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniBoneCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniBonePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniBoneIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniEventCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBonePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCompact());
var entity = prefab.Instantiate(scene, "BoneFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneFast
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBoneFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BonePooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBonePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniBoneBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniBoneVerified` | 强校验 | 124 | 状态记录 |
| `BkAniEventFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BonePooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBonePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventFast());
var entity = prefab.Instantiate(scene, "BonePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBonePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBonePooled
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBonePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniBoneCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniCurveCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniEventPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventPooled());
var entity = prefab.Instantiate(scene, "BoneBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneBatched
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniBoneBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniBoneStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniCurveFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniEventBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventBatched());
var entity = prefab.Instantiate(scene, "BoneCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneCached
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniBoneCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniBoneShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniCurvePooled` | 池化复用 | 88 | 状态记录 |
| `BkAniEventCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurvePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCached());
var entity = prefab.Instantiate(scene, "BoneStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneStreamed
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBoneStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniBoneDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniCurveBatched` | 批处理 | 71 | 状态记录 |
| `BkAniEventStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventStreamed());
var entity = prefab.Instantiate(scene, "BoneShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneShared
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBoneShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniBoneIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniCurveCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniEventShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventShared());
var entity = prefab.Instantiate(scene, "BoneDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneDeterministic
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniBoneDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniBoneVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniCurveStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniEventDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventDeterministic());
var entity = prefab.Instantiate(scene, "BoneIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneIncremental
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniBoneIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoneVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Bone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniBoneVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniCurveCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniCurveShared` | 共享配置 | 55 | 状态记录 |
| `BkAniEventIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoneVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniBoneVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventIncremental());
var entity = prefab.Instantiate(scene, "BoneVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniBoneVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniBoneVerified
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniBoneVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniCurveFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniCurveDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniEventVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventVerified());
var entity = prefab.Instantiate(scene, "CurveCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveCompact
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniCurveCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniCurvePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniCurveIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniRetargetCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurvePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCompact());
var entity = prefab.Instantiate(scene, "CurveFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveFast
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniCurveFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurvePooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurvePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniCurveBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniCurveVerified` | 强校验 | 124 | 状态记录 |
| `BkAniRetargetFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurvePooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurvePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetFast());
var entity = prefab.Instantiate(scene, "CurvePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurvePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurvePooled
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniCurvePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniCurveCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniEventCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniRetargetPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetPooled());
var entity = prefab.Instantiate(scene, "CurveBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveBatched
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniCurveBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniCurveStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniEventFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniRetargetBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetBatched());
var entity = prefab.Instantiate(scene, "CurveCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveCached
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniCurveCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniCurveShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniEventPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniRetargetCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCached());
var entity = prefab.Instantiate(scene, "CurveStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniCurveStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniCurveDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniEventBatched` | 批处理 | 71 | 状态记录 |
| `BkAniRetargetStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetStreamed());
var entity = prefab.Instantiate(scene, "CurveShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveShared
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniCurveShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniCurveIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniEventCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniRetargetShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetShared());
var entity = prefab.Instantiate(scene, "CurveDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveDeterministic
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniCurveDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniCurveVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniEventStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniRetargetDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetDeterministic());
var entity = prefab.Instantiate(scene, "CurveIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveIncremental
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniCurveIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CurveVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Curve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniCurveVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniEventCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniEventShared` | 共享配置 | 55 | 状态记录 |
| `BkAniRetargetIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CurveVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniCurveVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetIncremental());
var entity = prefab.Instantiate(scene, "CurveVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniCurveVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniCurveVerified
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniCurveVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniEventFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniEventDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniRetargetVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetVerified());
var entity = prefab.Instantiate(scene, "EventCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventCompact
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniEventCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniEventPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniEventIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniPoseCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCompact());
var entity = prefab.Instantiate(scene, "EventFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventFast
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniEventFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniEventBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniEventVerified` | 强校验 | 124 | 状态记录 |
| `BkAniPoseFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseFast());
var entity = prefab.Instantiate(scene, "EventPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventPooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniEventPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniEventCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniRetargetCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniPosePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPosePooled());
var entity = prefab.Instantiate(scene, "EventBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventBatched
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniEventBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniEventStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniRetargetFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniPoseBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseBatched());
var entity = prefab.Instantiate(scene, "EventCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniEventCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniEventShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniRetargetPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniPoseCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCached());
var entity = prefab.Instantiate(scene, "EventStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventStreamed
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniEventStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniEventDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniRetargetBatched` | 批处理 | 71 | 状态记录 |
| `BkAniPoseStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseStreamed());
var entity = prefab.Instantiate(scene, "EventShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventShared
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniEventShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniEventIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniRetargetCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniPoseShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseShared());
var entity = prefab.Instantiate(scene, "EventDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventDeterministic
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniEventDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniEventVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniRetargetStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniPoseDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseDeterministic());
var entity = prefab.Instantiate(scene, "EventIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventIncremental
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniEventIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EventVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Event 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniEventVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniRetargetCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniRetargetShared` | 共享配置 | 55 | 状态记录 |
| `BkAniPoseIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EventVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniEventVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseIncremental());
var entity = prefab.Instantiate(scene, "EventVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniEventVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniEventVerified
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniEventVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniRetargetFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniRetargetDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniPoseVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseVerified());
var entity = prefab.Instantiate(scene, "RetargetCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetCompact
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRetargetCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniRetargetPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniRetargetIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniRootMotionCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCompact());
var entity = prefab.Instantiate(scene, "RetargetFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetFast
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRetargetFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniRetargetBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniRetargetVerified` | 强校验 | 124 | 状态记录 |
| `BkAniRootMotionFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionFast());
var entity = prefab.Instantiate(scene, "RetargetPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetPooled
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRetargetPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniRetargetCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniPoseCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniRootMotionPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionPooled());
var entity = prefab.Instantiate(scene, "RetargetBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetBatched
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniRetargetBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniRetargetStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniPoseFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniRootMotionBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionBatched());
var entity = prefab.Instantiate(scene, "RetargetCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRetargetCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniRetargetShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniPosePooled` | 池化复用 | 88 | 状态记录 |
| `BkAniRootMotionCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPosePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCached());
var entity = prefab.Instantiate(scene, "RetargetStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetStreamed
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRetargetStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniRetargetDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniPoseBatched` | 批处理 | 71 | 状态记录 |
| `BkAniRootMotionStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionStreamed());
var entity = prefab.Instantiate(scene, "RetargetShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetShared
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRetargetShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniRetargetIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniPoseCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniRootMotionShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionShared());
var entity = prefab.Instantiate(scene, "RetargetDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetDeterministic
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRetargetDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniRetargetVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniPoseStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniRootMotionDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic());
var entity = prefab.Instantiate(scene, "RetargetIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetIncremental
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniRetargetIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RetargetVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Retarget 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRetargetVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniPoseCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniPoseShared` | 共享配置 | 55 | 状态记录 |
| `BkAniRootMotionIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RetargetVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRetargetVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionIncremental());
var entity = prefab.Instantiate(scene, "RetargetVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRetargetVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRetargetVerified
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRetargetVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniPoseFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniPoseDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniRootMotionVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionVerified());
var entity = prefab.Instantiate(scene, "PoseCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseCompact
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniPoseCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniPosePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniPoseIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniSyncCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPosePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCompact());
var entity = prefab.Instantiate(scene, "PoseFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseFast
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniPoseFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PosePooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPosePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniPoseBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniPoseVerified` | 强校验 | 124 | 状态记录 |
| `BkAniSyncFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PosePooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPosePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncFast());
var entity = prefab.Instantiate(scene, "PosePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPosePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPosePooled
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniPosePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniPoseCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniRootMotionCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniSyncPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncPooled());
var entity = prefab.Instantiate(scene, "PoseBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseBatched
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniPoseBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniPoseStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniRootMotionFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniSyncBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncBatched());
var entity = prefab.Instantiate(scene, "PoseCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseCached
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniPoseCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniPoseShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniRootMotionPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniSyncCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCached());
var entity = prefab.Instantiate(scene, "PoseStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniPoseStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniPoseDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniRootMotionBatched` | 批处理 | 71 | 状态记录 |
| `BkAniSyncStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncStreamed());
var entity = prefab.Instantiate(scene, "PoseShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniPoseShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniPoseIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniRootMotionCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniSyncShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncShared());
var entity = prefab.Instantiate(scene, "PoseDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseDeterministic
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniPoseDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniPoseVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniRootMotionStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniSyncDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncDeterministic());
var entity = prefab.Instantiate(scene, "PoseIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseIncremental
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniPoseIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PoseVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Pose 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniPoseVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniRootMotionCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniRootMotionShared` | 共享配置 | 55 | 状态记录 |
| `BkAniSyncIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PoseVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniPoseVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncIncremental());
var entity = prefab.Instantiate(scene, "PoseVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniPoseVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniPoseVerified
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniPoseVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniRootMotionFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniRootMotionDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniSyncVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncVerified());
var entity = prefab.Instantiate(scene, "RootMotionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionCompact
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRootMotionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniRootMotionPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniRootMotionIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniTimelineCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCompact());
var entity = prefab.Instantiate(scene, "RootMotionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionFast
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRootMotionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniRootMotionBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniRootMotionVerified` | 强校验 | 124 | 状态记录 |
| `BkAniTimelineFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineFast());
var entity = prefab.Instantiate(scene, "RootMotionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionPooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRootMotionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionBatched`

**目标**：用「批处理」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniRootMotionCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniSyncCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniTimelinePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelinePooled());
var entity = prefab.Instantiate(scene, "RootMotionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionBatched
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniRootMotionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniRootMotionStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniSyncFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniTimelineBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineBatched());
var entity = prefab.Instantiate(scene, "RootMotionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionCached
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRootMotionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniRootMotionShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniSyncPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniTimelineCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCached());
var entity = prefab.Instantiate(scene, "RootMotionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionStreamed
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRootMotionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionShared`

**目标**：用「共享配置」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniRootMotionDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniSyncBatched` | 批处理 | 71 | 状态记录 |
| `BkAniTimelineStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineStreamed());
var entity = prefab.Instantiate(scene, "RootMotionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionShared
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRootMotionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniRootMotionIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniSyncCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniTimelineShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineShared());
var entity = prefab.Instantiate(scene, "RootMotionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionDeterministic
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRootMotionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniRootMotionVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniSyncStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniTimelineDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineDeterministic());
var entity = prefab.Instantiate(scene, "RootMotionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionIncremental
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniRootMotionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RootMotionVerified`

**目标**：用「强校验」策略搭建 Animation 域的 RootMotion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRootMotionVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniSyncCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniSyncShared` | 共享配置 | 55 | 状态记录 |
| `BkAniTimelineIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RootMotionVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRootMotionVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineIncremental());
var entity = prefab.Instantiate(scene, "RootMotionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRootMotionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRootMotionVerified
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRootMotionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniSyncFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniSyncDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniTimelineVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineVerified());
var entity = prefab.Instantiate(scene, "SyncCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncCompact
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniSyncCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniSyncPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniSyncIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniParameterCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCompact());
var entity = prefab.Instantiate(scene, "SyncFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncFast
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniSyncFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniSyncBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniSyncVerified` | 强校验 | 124 | 状态记录 |
| `BkAniParameterFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterFast());
var entity = prefab.Instantiate(scene, "SyncPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncPooled
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniSyncPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniSyncCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniTimelineCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniParameterPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterPooled());
var entity = prefab.Instantiate(scene, "SyncBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncBatched
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniSyncBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniSyncStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniTimelineFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniParameterBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterBatched());
var entity = prefab.Instantiate(scene, "SyncCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncCached
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniSyncCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniSyncShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniTimelinePooled` | 池化复用 | 88 | 状态记录 |
| `BkAniParameterCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelinePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCached());
var entity = prefab.Instantiate(scene, "SyncStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniSyncStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniSyncDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniTimelineBatched` | 批处理 | 71 | 状态记录 |
| `BkAniParameterStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterStreamed());
var entity = prefab.Instantiate(scene, "SyncShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncShared
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniSyncShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniSyncIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniTimelineCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniParameterShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterShared());
var entity = prefab.Instantiate(scene, "SyncDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncDeterministic
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniSyncDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniSyncVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniTimelineStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniParameterDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterDeterministic());
var entity = prefab.Instantiate(scene, "SyncIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniSyncIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SyncVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Sync 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniSyncVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniTimelineCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniTimelineShared` | 共享配置 | 55 | 状态记录 |
| `BkAniParameterIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SyncVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniSyncVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterIncremental());
var entity = prefab.Instantiate(scene, "SyncVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniSyncVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniSyncVerified
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniSyncVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniTimelineFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniTimelineDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniParameterVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterVerified());
var entity = prefab.Instantiate(scene, "TimelineCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineCompact
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniTimelineCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniTimelinePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniTimelineIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniWeightCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelinePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCompact());
var entity = prefab.Instantiate(scene, "TimelineFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineFast
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTimelineFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelinePooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelinePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniTimelineBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniTimelineVerified` | 强校验 | 124 | 状态记录 |
| `BkAniWeightFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelinePooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelinePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightFast());
var entity = prefab.Instantiate(scene, "TimelinePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelinePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelinePooled
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTimelinePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniTimelineCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniParameterCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniWeightPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightPooled());
var entity = prefab.Instantiate(scene, "TimelineBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineBatched
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniTimelineBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniTimelineStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniParameterFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniWeightBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightBatched());
var entity = prefab.Instantiate(scene, "TimelineCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineCached
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniTimelineCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniTimelineShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniParameterPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniWeightCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCached());
var entity = prefab.Instantiate(scene, "TimelineStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineStreamed
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTimelineStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniTimelineDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniParameterBatched` | 批处理 | 71 | 状态记录 |
| `BkAniWeightStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightStreamed());
var entity = prefab.Instantiate(scene, "TimelineShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineShared
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTimelineShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniTimelineIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniParameterCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniWeightShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightShared());
var entity = prefab.Instantiate(scene, "TimelineDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineDeterministic
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniTimelineDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniTimelineVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniParameterStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniWeightDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightDeterministic());
var entity = prefab.Instantiate(scene, "TimelineIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineIncremental
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniTimelineIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimelineVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Timeline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniTimelineVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniParameterCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniParameterShared` | 共享配置 | 55 | 状态记录 |
| `BkAniWeightIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimelineVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniTimelineVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightIncremental());
var entity = prefab.Instantiate(scene, "TimelineVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniTimelineVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniTimelineVerified
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniTimelineVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniParameterFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniParameterDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniWeightVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightVerified());
var entity = prefab.Instantiate(scene, "ParameterCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterCompact
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniParameterCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniParameterPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniParameterIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniFadeCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCompact());
var entity = prefab.Instantiate(scene, "ParameterFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterFast
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniParameterFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniParameterBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniParameterVerified` | 强校验 | 124 | 状态记录 |
| `BkAniFadeFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeFast());
var entity = prefab.Instantiate(scene, "ParameterPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterPooled
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniParameterPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniParameterCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniWeightCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniFadePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadePooled());
var entity = prefab.Instantiate(scene, "ParameterBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterBatched
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniParameterBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniParameterStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniWeightFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniFadeBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeBatched());
var entity = prefab.Instantiate(scene, "ParameterCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterCached
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniParameterCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniParameterShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniWeightPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniFadeCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCached());
var entity = prefab.Instantiate(scene, "ParameterStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterStreamed
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniParameterStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniParameterDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniWeightBatched` | 批处理 | 71 | 状态记录 |
| `BkAniFadeStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeStreamed());
var entity = prefab.Instantiate(scene, "ParameterShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniParameterShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniParameterIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniWeightCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniFadeShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeShared());
var entity = prefab.Instantiate(scene, "ParameterDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterDeterministic
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniParameterDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniParameterVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniWeightStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniFadeDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeDeterministic());
var entity = prefab.Instantiate(scene, "ParameterIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniParameterIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParameterVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Parameter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniParameterVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniWeightCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniWeightShared` | 共享配置 | 55 | 状态记录 |
| `BkAniFadeIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParameterVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniParameterVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeIncremental());
var entity = prefab.Instantiate(scene, "ParameterVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniParameterVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniParameterVerified
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniParameterVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniWeightFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniWeightDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniFadeVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeVerified());
var entity = prefab.Instantiate(scene, "WeightCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightCompact
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniWeightCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniWeightPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniWeightIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniMirrorCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCompact());
var entity = prefab.Instantiate(scene, "WeightFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightFast
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniWeightFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniWeightBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniWeightVerified` | 强校验 | 124 | 状态记录 |
| `BkAniMirrorFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorFast());
var entity = prefab.Instantiate(scene, "WeightPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightPooled
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniWeightPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniWeightCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniFadeCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniMirrorPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorPooled());
var entity = prefab.Instantiate(scene, "WeightBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightBatched
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniWeightBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniWeightStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniFadeFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniMirrorBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorBatched());
var entity = prefab.Instantiate(scene, "WeightCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightCached
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniWeightCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniWeightShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniFadePooled` | 池化复用 | 88 | 状态记录 |
| `BkAniMirrorCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCached());
var entity = prefab.Instantiate(scene, "WeightStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightStreamed
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniWeightStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniWeightDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniFadeBatched` | 批处理 | 71 | 状态记录 |
| `BkAniMirrorStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorStreamed());
var entity = prefab.Instantiate(scene, "WeightShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightShared
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniWeightShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniWeightIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniFadeCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniMirrorShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorShared());
var entity = prefab.Instantiate(scene, "WeightDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightDeterministic
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniWeightDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniWeightVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniFadeStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniMirrorDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorDeterministic());
var entity = prefab.Instantiate(scene, "WeightIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightIncremental
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniWeightIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeightVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Weight 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniWeightVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniFadeCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniFadeShared` | 共享配置 | 55 | 状态记录 |
| `BkAniMirrorIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeightVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniWeightVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorIncremental());
var entity = prefab.Instantiate(scene, "WeightVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniWeightVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniWeightVerified
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniWeightVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniFadeFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniFadeDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniMirrorVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorVerified());
var entity = prefab.Instantiate(scene, "FadeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeCompact
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniFadeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniFadePooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniFadeIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniRigCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCompact());
var entity = prefab.Instantiate(scene, "FadeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeFast
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniFadeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadePooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadePooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniFadeBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniFadeVerified` | 强校验 | 124 | 状态记录 |
| `BkAniRigFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadePooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadePooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigFast());
var entity = prefab.Instantiate(scene, "FadePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadePooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniFadePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniFadeCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniMirrorCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniRigPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigPooled());
var entity = prefab.Instantiate(scene, "FadeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeBatched
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniFadeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniFadeStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniMirrorFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniRigBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigBatched());
var entity = prefab.Instantiate(scene, "FadeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeCached
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniFadeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniFadeShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniMirrorPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniRigCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCached());
var entity = prefab.Instantiate(scene, "FadeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeStreamed
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniFadeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniFadeDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniMirrorBatched` | 批处理 | 71 | 状态记录 |
| `BkAniRigStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigStreamed());
var entity = prefab.Instantiate(scene, "FadeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeShared
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniFadeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniFadeIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniMirrorCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniRigShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigShared());
var entity = prefab.Instantiate(scene, "FadeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeDeterministic
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniFadeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniFadeVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniMirrorStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniRigDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigDeterministic());
var entity = prefab.Instantiate(scene, "FadeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeIncremental
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniFadeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FadeVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Fade 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniFadeVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniMirrorCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniMirrorShared` | 共享配置 | 55 | 状态记录 |
| `BkAniRigIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FadeVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniFadeVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigIncremental());
var entity = prefab.Instantiate(scene, "FadeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniFadeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniFadeVerified
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniFadeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniMirrorFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniMirrorDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniRigVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigVerified());
var entity = prefab.Instantiate(scene, "MirrorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorCompact
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniMirrorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniMirrorPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniMirrorIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniClipCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCompact());
var entity = prefab.Instantiate(scene, "MirrorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorFast
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMirrorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniMirrorBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniMirrorVerified` | 强校验 | 124 | 状态记录 |
| `BkAniClipFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipFast());
var entity = prefab.Instantiate(scene, "MirrorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorPooled
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMirrorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniMirrorCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniRigCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniClipPooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipPooled());
var entity = prefab.Instantiate(scene, "MirrorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorBatched
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniMirrorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniMirrorStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniRigFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniClipBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipBatched());
var entity = prefab.Instantiate(scene, "MirrorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorCached
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniMirrorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniMirrorShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniRigPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniClipCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCached());
var entity = prefab.Instantiate(scene, "MirrorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorStreamed
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMirrorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniMirrorDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniRigBatched` | 批处理 | 71 | 状态记录 |
| `BkAniClipStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipStreamed());
var entity = prefab.Instantiate(scene, "MirrorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorShared
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMirrorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniMirrorIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniRigCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniClipShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipShared());
var entity = prefab.Instantiate(scene, "MirrorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorDeterministic
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniMirrorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniMirrorVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniRigStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniClipDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipDeterministic());
var entity = prefab.Instantiate(scene, "MirrorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorIncremental
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniMirrorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MirrorVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Mirror 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniMirrorVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniRigCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniRigShared` | 共享配置 | 55 | 状态记录 |
| `BkAniClipIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MirrorVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniMirrorVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipIncremental());
var entity = prefab.Instantiate(scene, "MirrorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniMirrorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniMirrorVerified
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniMirrorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigCompact`

**目标**：用「紧凑布局」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigCompact` | 紧凑布局 | 82 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAniRigFast` | 热路径优先 | 71 | 辅助输入 |
| `BkAniRigDeterministic` | 确定性 | 79 | 状态记录 |
| `BkAniClipVerified` | 强校验 | 124 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigCompact");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipVerified());
var entity = prefab.Instantiate(scene, "RigCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigCompact
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
PackFlags=0
```

**预算合计**

- 主块 82 ticks + 辅助 71 + 79 + 124 = **356 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.136%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRigCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigFast`

**目标**：用「热路径优先」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigFast` | 热路径优先 | 71 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAniRigPooled` | 池化复用 | 88 | 辅助输入 |
| `BkAniRigIncremental` | 增量更新 | 70 | 状态记录 |
| `BkAniStateCompact` | 紧凑布局 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigFast");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCompact());
var entity = prefab.Instantiate(scene, "RigFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigFast
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
InlineBudget=8
```

**预算合计**

- 主块 71 ticks + 辅助 88 + 70 + 82 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRigFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigPooled`

**目标**：用「池化复用」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigPooled` | 池化复用 | 88 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAniRigBatched` | 批处理 | 71 | 辅助输入 |
| `BkAniRigVerified` | 强校验 | 124 | 状态记录 |
| `BkAniStateFast` | 热路径优先 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigPooled");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateFast());
var entity = prefab.Instantiate(scene, "RigPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigPooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

**预算合计**

- 主块 88 ticks + 辅助 71 + 124 + 71 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRigPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigBatched`

**目标**：用「批处理」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigBatched` | 批处理 | 71 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAniRigCached` | 缓存结果 | 85 | 辅助输入 |
| `BkAniClipCompact` | 紧凑布局 | 82 | 状态记录 |
| `BkAniStatePooled` | 池化复用 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigBatched");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStatePooled());
var entity = prefab.Instantiate(scene, "RigBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigBatched
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
BatchSize=64
```

**预算合计**

- 主块 71 ticks + 辅助 85 + 82 + 88 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAniRigBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigCached`

**目标**：用「缓存结果」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAniRigStreamed` | 流式加载 | 109 | 辅助输入 |
| `BkAniClipFast` | 热路径优先 | 71 | 状态记录 |
| `BkAniStateBatched` | 批处理 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigCached");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipFast());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateBatched());
var entity = prefab.Instantiate(scene, "RigCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigCached
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 109 + 71 + 71 = **336 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.016%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRigCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigStreamed`

**目标**：用「流式加载」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigStreamed` | 流式加载 | 109 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAniRigShared` | 共享配置 | 55 | 辅助输入 |
| `BkAniClipPooled` | 池化复用 | 88 | 状态记录 |
| `BkAniStateCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigStreamed");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipPooled());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateCached());
var entity = prefab.Instantiate(scene, "RigStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigStreamed
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
ChunkBytes=4096
```

**预算合计**

- 主块 109 ticks + 辅助 55 + 88 + 85 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRigStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigShared`

**目标**：用「共享配置」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigShared` | 共享配置 | 55 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAniRigDeterministic` | 确定性 | 79 | 辅助输入 |
| `BkAniClipBatched` | 批处理 | 71 | 状态记录 |
| `BkAniStateStreamed` | 流式加载 | 109 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigShared");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipBatched());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateStreamed());
var entity = prefab.Instantiate(scene, "RigShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

**预算合计**

- 主块 55 ticks + 辅助 79 + 71 + 109 = **314 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.884%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRigShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigDeterministic`

**目标**：用「确定性」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigDeterministic` | 确定性 | 79 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAniRigIncremental` | 增量更新 | 70 | 辅助输入 |
| `BkAniClipCached` | 缓存结果 | 85 | 状态记录 |
| `BkAniStateShared` | 共享配置 | 55 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigDeterministic");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigDeterministic());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCached());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateShared());
var entity = prefab.Instantiate(scene, "RigDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigDeterministic
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 79 ticks + 辅助 70 + 85 + 55 = **289 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.734%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAniRigDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigIncremental`

**目标**：用「增量更新」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigIncremental` | 增量更新 | 70 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAniRigVerified` | 强校验 | 124 | 辅助输入 |
| `BkAniClipStreamed` | 流式加载 | 109 | 状态记录 |
| `BkAniStateDeterministic` | 确定性 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigIncremental");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigIncremental());
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipStreamed());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateDeterministic());
var entity = prefab.Instantiate(scene, "RigIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigIncremental
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 70 ticks + 辅助 124 + 109 + 79 = **382 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.292%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAniRigIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RigVerified`

**目标**：用「强校验」策略搭建 Animation 域的 Rig 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAniRigVerified` | 强校验 | 124 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAniClipCompact` | 紧凑布局 | 82 | 辅助输入 |
| `BkAniClipShared` | 共享配置 | 55 | 状态记录 |
| `BkAniStateIncremental` | 增量更新 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RigVerified");
prefab.With(new YamaEngine.Bricks.Animation.BkAniRigVerified());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipCompact());
prefab.With(new YamaEngine.Bricks.Animation.BkAniClipShared());
prefab.With(new YamaEngine.Bricks.Animation.BkAniStateIncremental());
var entity = prefab.Instantiate(scene, "RigVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Animation.BkAniRigVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAniRigVerified
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Checksum=0
```

**预算合计**

- 主块 124 ticks + 辅助 82 + 55 + 70 = **331 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.986%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAniRigVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Animation_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

