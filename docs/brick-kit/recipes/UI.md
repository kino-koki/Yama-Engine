# 搭积木食谱 · UI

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

### 场景 `PanelCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxPanelFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxPanelDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxLabelVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelVerified());
var entity = prefab.Instantiate(scene, "PanelCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelCompact
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxPanelCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxPanelPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxPanelIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxButtonCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCompact());
var entity = prefab.Instantiate(scene, "PanelFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelFast
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPanelFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxPanelBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxPanelVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxButtonFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonFast());
var entity = prefab.Instantiate(scene, "PanelPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelPooled
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPanelPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelBatched`

**目标**：用「批处理」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxPanelCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxLabelCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxButtonPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonPooled());
var entity = prefab.Instantiate(scene, "PanelBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelBatched
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxPanelBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxPanelStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxLabelFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxButtonBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonBatched());
var entity = prefab.Instantiate(scene, "PanelCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxPanelCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxPanelShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxLabelPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxButtonCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCached());
var entity = prefab.Instantiate(scene, "PanelStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelStreamed
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPanelStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelShared`

**目标**：用「共享配置」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxPanelDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxLabelBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxButtonStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonStreamed());
var entity = prefab.Instantiate(scene, "PanelShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelShared
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPanelShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxPanelIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxLabelCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxButtonShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonShared());
var entity = prefab.Instantiate(scene, "PanelDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxPanelDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxPanelVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxLabelStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxButtonDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonDeterministic());
var entity = prefab.Instantiate(scene, "PanelIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxPanelIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanelVerified`

**目标**：用「强校验」策略搭建 UI 域的 Panel 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPanelVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxLabelCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxLabelShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxButtonIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanelVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonIncremental());
var entity = prefab.Instantiate(scene, "PanelVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPanelVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPanelVerified
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPanelVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxLabelFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxLabelDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxButtonVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonVerified());
var entity = prefab.Instantiate(scene, "LabelCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelCompact
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxLabelCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxLabelPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxLabelIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxSliderCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCompact());
var entity = prefab.Instantiate(scene, "LabelFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelFast
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLabelFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxLabelBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxLabelVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxSliderFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderFast());
var entity = prefab.Instantiate(scene, "LabelPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelPooled
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLabelPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelBatched`

**目标**：用「批处理」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxLabelCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxButtonCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxSliderPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderPooled());
var entity = prefab.Instantiate(scene, "LabelBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelBatched
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxLabelBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxLabelStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxButtonFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxSliderBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderBatched());
var entity = prefab.Instantiate(scene, "LabelCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelCached
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxLabelCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxLabelShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxButtonPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxSliderCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCached());
var entity = prefab.Instantiate(scene, "LabelStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLabelStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelShared`

**目标**：用「共享配置」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxLabelDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxButtonBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxSliderStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderStreamed());
var entity = prefab.Instantiate(scene, "LabelShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelShared
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLabelShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxLabelIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxButtonCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxSliderShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderShared());
var entity = prefab.Instantiate(scene, "LabelDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelDeterministic
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxLabelDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxLabelVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxButtonStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxSliderDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderDeterministic());
var entity = prefab.Instantiate(scene, "LabelIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxLabelIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LabelVerified`

**目标**：用「强校验」策略搭建 UI 域的 Label 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLabelVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxButtonCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxButtonShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxSliderIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LabelVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderIncremental());
var entity = prefab.Instantiate(scene, "LabelVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLabelVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLabelVerified
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLabelVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxButtonFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxButtonDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxSliderVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderVerified());
var entity = prefab.Instantiate(scene, "ButtonCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonCompact
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxButtonCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxButtonPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxButtonIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxCanvasCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCompact());
var entity = prefab.Instantiate(scene, "ButtonFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonFast
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxButtonFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxButtonBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxButtonVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxCanvasFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasFast());
var entity = prefab.Instantiate(scene, "ButtonPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonPooled
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxButtonPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonBatched`

**目标**：用「批处理」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxButtonCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxSliderCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxCanvasPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasPooled());
var entity = prefab.Instantiate(scene, "ButtonBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonBatched
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxButtonBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxButtonStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxSliderFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxCanvasBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasBatched());
var entity = prefab.Instantiate(scene, "ButtonCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonCached
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxButtonCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxButtonShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxSliderPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxCanvasCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCached());
var entity = prefab.Instantiate(scene, "ButtonStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonStreamed
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxButtonStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonShared`

**目标**：用「共享配置」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxButtonDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxSliderBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxCanvasStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasStreamed());
var entity = prefab.Instantiate(scene, "ButtonShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonShared
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxButtonShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxButtonIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxSliderCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxCanvasShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasShared());
var entity = prefab.Instantiate(scene, "ButtonDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonDeterministic
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxButtonDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxButtonVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxSliderStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxCanvasDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasDeterministic());
var entity = prefab.Instantiate(scene, "ButtonIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonIncremental
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxButtonIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ButtonVerified`

**目标**：用「强校验」策略搭建 UI 域的 Button 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxButtonVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxSliderCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxSliderShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxCanvasIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ButtonVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxButtonVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasIncremental());
var entity = prefab.Instantiate(scene, "ButtonVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxButtonVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxButtonVerified
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxButtonVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxSliderFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxSliderDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxCanvasVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasVerified());
var entity = prefab.Instantiate(scene, "SliderCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderCompact
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxSliderCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxSliderPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxSliderIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxLayoutCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCompact());
var entity = prefab.Instantiate(scene, "SliderFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderFast
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxSliderFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxSliderBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxSliderVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxLayoutFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutFast());
var entity = prefab.Instantiate(scene, "SliderPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderPooled
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxSliderPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderBatched`

**目标**：用「批处理」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxSliderCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxCanvasCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxLayoutPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutPooled());
var entity = prefab.Instantiate(scene, "SliderBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderBatched
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxSliderBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxSliderStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxCanvasFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxLayoutBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutBatched());
var entity = prefab.Instantiate(scene, "SliderCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderCached
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxSliderCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxSliderShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxCanvasPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxLayoutCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCached());
var entity = prefab.Instantiate(scene, "SliderStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderStreamed
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxSliderStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderShared`

**目标**：用「共享配置」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxSliderDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxCanvasBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxLayoutStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutStreamed());
var entity = prefab.Instantiate(scene, "SliderShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderShared
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxSliderShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxSliderIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxCanvasCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxLayoutShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutShared());
var entity = prefab.Instantiate(scene, "SliderDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderDeterministic
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxSliderDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxSliderVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxCanvasStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxLayoutDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutDeterministic());
var entity = prefab.Instantiate(scene, "SliderIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderIncremental
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxSliderIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SliderVerified`

**目标**：用「强校验」策略搭建 UI 域的 Slider 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxSliderVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxCanvasCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxCanvasShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxLayoutIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SliderVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxSliderVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutIncremental());
var entity = prefab.Instantiate(scene, "SliderVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxSliderVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxSliderVerified
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxSliderVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxCanvasFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxCanvasDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxLayoutVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutVerified());
var entity = prefab.Instantiate(scene, "CanvasCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxCanvasCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxCanvasPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxCanvasIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxAnchorCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCompact());
var entity = prefab.Instantiate(scene, "CanvasFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasFast
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCanvasFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxCanvasBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxCanvasVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxAnchorFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorFast());
var entity = prefab.Instantiate(scene, "CanvasPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasPooled
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCanvasPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasBatched`

**目标**：用「批处理」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxCanvasCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxLayoutCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxAnchorPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorPooled());
var entity = prefab.Instantiate(scene, "CanvasBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasBatched
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxCanvasBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxCanvasStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxLayoutFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxAnchorBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorBatched());
var entity = prefab.Instantiate(scene, "CanvasCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxCanvasCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxCanvasShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxLayoutPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxAnchorCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCached());
var entity = prefab.Instantiate(scene, "CanvasStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasStreamed
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCanvasStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasShared`

**目标**：用「共享配置」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxCanvasDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxLayoutBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxAnchorStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorStreamed());
var entity = prefab.Instantiate(scene, "CanvasShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCanvasShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxCanvasIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxLayoutCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxAnchorShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorShared());
var entity = prefab.Instantiate(scene, "CanvasDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasDeterministic
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxCanvasDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxCanvasVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxLayoutStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxAnchorDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorDeterministic());
var entity = prefab.Instantiate(scene, "CanvasIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasIncremental
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxCanvasIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CanvasVerified`

**目标**：用「强校验」策略搭建 UI 域的 Canvas 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCanvasVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxLayoutCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxLayoutShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxAnchorIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CanvasVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCanvasVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorIncremental());
var entity = prefab.Instantiate(scene, "CanvasVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCanvasVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCanvasVerified
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCanvasVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxLayoutFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxLayoutDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxAnchorVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorVerified());
var entity = prefab.Instantiate(scene, "LayoutCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutCompact
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxLayoutCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxLayoutPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxLayoutIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxPaddingCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCompact());
var entity = prefab.Instantiate(scene, "LayoutFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutFast
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLayoutFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxLayoutBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxLayoutVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxPaddingFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingFast());
var entity = prefab.Instantiate(scene, "LayoutPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutPooled
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLayoutPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutBatched`

**目标**：用「批处理」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxLayoutCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxAnchorCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxPaddingPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingPooled());
var entity = prefab.Instantiate(scene, "LayoutBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutBatched
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxLayoutBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxLayoutStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxAnchorFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxPaddingBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingBatched());
var entity = prefab.Instantiate(scene, "LayoutCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutCached
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxLayoutCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxLayoutShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxAnchorPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxPaddingCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCached());
var entity = prefab.Instantiate(scene, "LayoutStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutStreamed
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLayoutStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutShared`

**目标**：用「共享配置」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxLayoutDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxAnchorBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxPaddingStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingStreamed());
var entity = prefab.Instantiate(scene, "LayoutShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutShared
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLayoutShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxLayoutIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxAnchorCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxPaddingShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingShared());
var entity = prefab.Instantiate(scene, "LayoutDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutDeterministic
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxLayoutDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxLayoutVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxAnchorStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxPaddingDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingDeterministic());
var entity = prefab.Instantiate(scene, "LayoutIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutIncremental
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxLayoutIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayoutVerified`

**目标**：用「强校验」策略搭建 UI 域的 Layout 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxLayoutVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxAnchorCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxAnchorShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxPaddingIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayoutVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxLayoutVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingIncremental());
var entity = prefab.Instantiate(scene, "LayoutVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxLayoutVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxLayoutVerified
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxLayoutVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxAnchorFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxAnchorDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxPaddingVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingVerified());
var entity = prefab.Instantiate(scene, "AnchorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorCompact
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxAnchorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxAnchorPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxAnchorIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxScrollCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCompact());
var entity = prefab.Instantiate(scene, "AnchorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorFast
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxAnchorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxAnchorBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxAnchorVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxScrollFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollFast());
var entity = prefab.Instantiate(scene, "AnchorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorPooled
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxAnchorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorBatched`

**目标**：用「批处理」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxAnchorCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxPaddingCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxScrollPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollPooled());
var entity = prefab.Instantiate(scene, "AnchorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorBatched
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxAnchorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxAnchorStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxPaddingFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxScrollBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollBatched());
var entity = prefab.Instantiate(scene, "AnchorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxAnchorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxAnchorShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxPaddingPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxScrollCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCached());
var entity = prefab.Instantiate(scene, "AnchorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxAnchorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorShared`

**目标**：用「共享配置」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxAnchorDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxPaddingBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxScrollStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollStreamed());
var entity = prefab.Instantiate(scene, "AnchorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorShared
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxAnchorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxAnchorIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxPaddingCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxScrollShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollShared());
var entity = prefab.Instantiate(scene, "AnchorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorDeterministic
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxAnchorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxAnchorVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxPaddingStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxScrollDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollDeterministic());
var entity = prefab.Instantiate(scene, "AnchorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorIncremental
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxAnchorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorVerified`

**目标**：用「强校验」策略搭建 UI 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxAnchorVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxPaddingCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxPaddingShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxScrollIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxAnchorVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollIncremental());
var entity = prefab.Instantiate(scene, "AnchorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxAnchorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxAnchorVerified
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxAnchorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxPaddingFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxPaddingDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxScrollVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollVerified());
var entity = prefab.Instantiate(scene, "PaddingCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingCompact
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxPaddingCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxPaddingPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxPaddingIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxTooltipCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCompact());
var entity = prefab.Instantiate(scene, "PaddingFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingFast
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPaddingFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxPaddingBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxPaddingVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxTooltipFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipFast());
var entity = prefab.Instantiate(scene, "PaddingPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingPooled
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPaddingPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingBatched`

**目标**：用「批处理」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxPaddingCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxScrollCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxTooltipPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipPooled());
var entity = prefab.Instantiate(scene, "PaddingBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingBatched
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxPaddingBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxPaddingStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxScrollFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxTooltipBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipBatched());
var entity = prefab.Instantiate(scene, "PaddingCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingCached
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxPaddingCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxPaddingShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxScrollPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxTooltipCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCached());
var entity = prefab.Instantiate(scene, "PaddingStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingStreamed
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPaddingStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingShared`

**目标**：用「共享配置」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxPaddingDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxScrollBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxTooltipStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipStreamed());
var entity = prefab.Instantiate(scene, "PaddingShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingShared
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPaddingShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxPaddingIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxScrollCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxTooltipShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipShared());
var entity = prefab.Instantiate(scene, "PaddingDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingDeterministic
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxPaddingDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxPaddingVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxScrollStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxTooltipDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipDeterministic());
var entity = prefab.Instantiate(scene, "PaddingIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxPaddingIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PaddingVerified`

**目标**：用「强校验」策略搭建 UI 域的 Padding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxPaddingVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxScrollCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxScrollShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxTooltipIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PaddingVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxPaddingVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipIncremental());
var entity = prefab.Instantiate(scene, "PaddingVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxPaddingVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxPaddingVerified
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxPaddingVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxScrollFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxScrollDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxTooltipVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipVerified());
var entity = prefab.Instantiate(scene, "ScrollCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollCompact
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxScrollCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxScrollPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxScrollIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxInputFieldCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCompact());
var entity = prefab.Instantiate(scene, "ScrollFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollFast
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxScrollFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxScrollBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxScrollVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxInputFieldFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldFast());
var entity = prefab.Instantiate(scene, "ScrollPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollPooled
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxScrollPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollBatched`

**目标**：用「批处理」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxScrollCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxTooltipCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxInputFieldPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldPooled());
var entity = prefab.Instantiate(scene, "ScrollBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollBatched
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxScrollBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxScrollStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxTooltipFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxInputFieldBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldBatched());
var entity = prefab.Instantiate(scene, "ScrollCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollCached
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxScrollCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxScrollShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxTooltipPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxInputFieldCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCached());
var entity = prefab.Instantiate(scene, "ScrollStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxScrollStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollShared`

**目标**：用「共享配置」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxScrollDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxTooltipBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxInputFieldStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldStreamed());
var entity = prefab.Instantiate(scene, "ScrollShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollShared
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxScrollShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxScrollIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxTooltipCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxInputFieldShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldShared());
var entity = prefab.Instantiate(scene, "ScrollDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollDeterministic
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxScrollDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxScrollVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxTooltipStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxInputFieldDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic());
var entity = prefab.Instantiate(scene, "ScrollIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollIncremental
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxScrollIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScrollVerified`

**目标**：用「强校验」策略搭建 UI 域的 Scroll 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxScrollVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxTooltipCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxTooltipShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxInputFieldIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScrollVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxScrollVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldIncremental());
var entity = prefab.Instantiate(scene, "ScrollVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxScrollVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxScrollVerified
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxScrollVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxTooltipFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxTooltipDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxInputFieldVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldVerified());
var entity = prefab.Instantiate(scene, "TooltipCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipCompact
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxTooltipCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxTooltipPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxTooltipIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxImageCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCompact());
var entity = prefab.Instantiate(scene, "TooltipFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipFast
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTooltipFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxTooltipBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxTooltipVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxImageFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageFast());
var entity = prefab.Instantiate(scene, "TooltipPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipPooled
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTooltipPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipBatched`

**目标**：用「批处理」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxTooltipCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxInputFieldCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxImagePooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImagePooled());
var entity = prefab.Instantiate(scene, "TooltipBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipBatched
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxTooltipBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxTooltipStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxInputFieldFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxImageBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageBatched());
var entity = prefab.Instantiate(scene, "TooltipCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxTooltipCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxTooltipShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxInputFieldPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxImageCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCached());
var entity = prefab.Instantiate(scene, "TooltipStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipStreamed
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTooltipStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipShared`

**目标**：用「共享配置」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxTooltipDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxInputFieldBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxImageStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageStreamed());
var entity = prefab.Instantiate(scene, "TooltipShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipShared
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTooltipShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxTooltipIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxInputFieldCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxImageShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageShared());
var entity = prefab.Instantiate(scene, "TooltipDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxTooltipDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxTooltipVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxInputFieldStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxImageDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageDeterministic());
var entity = prefab.Instantiate(scene, "TooltipIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipIncremental
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxTooltipIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TooltipVerified`

**目标**：用「强校验」策略搭建 UI 域的 Tooltip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTooltipVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxInputFieldCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxInputFieldShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxImageIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TooltipVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTooltipVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageIncremental());
var entity = prefab.Instantiate(scene, "TooltipVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTooltipVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTooltipVerified
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTooltipVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxInputFieldFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxInputFieldDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxImageVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageVerified());
var entity = prefab.Instantiate(scene, "InputFieldCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldCompact
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxInputFieldCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldFast`

**目标**：用「热路径优先」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxInputFieldPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxInputFieldIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxToggleCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCompact());
var entity = prefab.Instantiate(scene, "InputFieldFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldFast
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxInputFieldFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldPooled`

**目标**：用「池化复用」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxInputFieldBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxInputFieldVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxToggleFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleFast());
var entity = prefab.Instantiate(scene, "InputFieldPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldPooled
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxInputFieldPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldBatched`

**目标**：用「批处理」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxInputFieldCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxImageCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxTogglePooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTogglePooled());
var entity = prefab.Instantiate(scene, "InputFieldBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldBatched
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxInputFieldBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldCached`

**目标**：用「缓存结果」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxInputFieldStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxImageFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxToggleBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleBatched());
var entity = prefab.Instantiate(scene, "InputFieldCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxInputFieldCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxInputFieldShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxImagePooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxToggleCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImagePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCached());
var entity = prefab.Instantiate(scene, "InputFieldStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldStreamed
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxInputFieldStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldShared`

**目标**：用「共享配置」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxInputFieldDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxImageBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxToggleStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleStreamed());
var entity = prefab.Instantiate(scene, "InputFieldShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxInputFieldShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxInputFieldIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxImageCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxToggleShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleShared());
var entity = prefab.Instantiate(scene, "InputFieldDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxInputFieldDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxInputFieldVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxImageStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxToggleDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleDeterministic());
var entity = prefab.Instantiate(scene, "InputFieldIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldIncremental
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxInputFieldIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `InputFieldVerified`

**目标**：用「强校验」策略搭建 UI 域的 InputField 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxInputFieldVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxImageCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxImageShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxToggleIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("InputFieldVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxInputFieldVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleIncremental());
var entity = prefab.Instantiate(scene, "InputFieldVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxInputFieldVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxInputFieldVerified
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxInputFieldVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxImageFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxImageDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxToggleVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleVerified());
var entity = prefab.Instantiate(scene, "ImageCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageCompact
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxImageCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxImagePooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxImageIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxDropdownCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImagePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCompact());
var entity = prefab.Instantiate(scene, "ImageFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageFast
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxImageFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImagePooled`

**目标**：用「池化复用」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImagePooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxImageBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxImageVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxDropdownFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImagePooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImagePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownFast());
var entity = prefab.Instantiate(scene, "ImagePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImagePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImagePooled
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxImagePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageBatched`

**目标**：用「批处理」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxImageCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxToggleCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxDropdownPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownPooled());
var entity = prefab.Instantiate(scene, "ImageBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageBatched
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxImageBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxImageStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxToggleFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxDropdownBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownBatched());
var entity = prefab.Instantiate(scene, "ImageCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageCached
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxImageCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxImageShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxTogglePooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxDropdownCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTogglePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCached());
var entity = prefab.Instantiate(scene, "ImageStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageStreamed
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxImageStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageShared`

**目标**：用「共享配置」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxImageDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxToggleBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxDropdownStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownStreamed());
var entity = prefab.Instantiate(scene, "ImageShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageShared
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxImageShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxImageIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxToggleCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxDropdownShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownShared());
var entity = prefab.Instantiate(scene, "ImageDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageDeterministic
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxImageDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxImageVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxToggleStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxDropdownDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic());
var entity = prefab.Instantiate(scene, "ImageIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxImageIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ImageVerified`

**目标**：用「强校验」策略搭建 UI 域的 Image 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxImageVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxToggleCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxToggleShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxDropdownIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ImageVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxImageVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownIncremental());
var entity = prefab.Instantiate(scene, "ImageVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxImageVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxImageVerified
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxImageVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxToggleFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxToggleDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxDropdownVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownVerified());
var entity = prefab.Instantiate(scene, "ToggleCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxToggleCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxTogglePooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxToggleIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxCursorCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTogglePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCompact());
var entity = prefab.Instantiate(scene, "ToggleFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleFast
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxToggleFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TogglePooled`

**目标**：用「池化复用」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTogglePooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxToggleBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxToggleVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxCursorFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TogglePooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTogglePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorFast());
var entity = prefab.Instantiate(scene, "TogglePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTogglePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTogglePooled
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTogglePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleBatched`

**目标**：用「批处理」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxToggleCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxDropdownCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxCursorPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorPooled());
var entity = prefab.Instantiate(scene, "ToggleBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleBatched
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxToggleBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxToggleStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxDropdownFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxCursorBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorBatched());
var entity = prefab.Instantiate(scene, "ToggleCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleCached
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxToggleCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxToggleShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxDropdownPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxCursorCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCached());
var entity = prefab.Instantiate(scene, "ToggleStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleStreamed
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxToggleStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleShared`

**目标**：用「共享配置」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxToggleDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxDropdownBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxCursorStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorStreamed());
var entity = prefab.Instantiate(scene, "ToggleShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleShared
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxToggleShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxToggleIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxDropdownCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxCursorShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorShared());
var entity = prefab.Instantiate(scene, "ToggleDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleDeterministic
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxToggleDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxToggleVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxDropdownStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxCursorDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorDeterministic());
var entity = prefab.Instantiate(scene, "ToggleIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleIncremental
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxToggleIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ToggleVerified`

**目标**：用「强校验」策略搭建 UI 域的 Toggle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxToggleVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxDropdownCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxDropdownShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxCursorIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ToggleVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxToggleVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorIncremental());
var entity = prefab.Instantiate(scene, "ToggleVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxToggleVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxToggleVerified
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxToggleVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxDropdownFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxDropdownDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxCursorVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorVerified());
var entity = prefab.Instantiate(scene, "DropdownCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownCompact
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxDropdownCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxDropdownPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxDropdownIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxThemeCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCompact());
var entity = prefab.Instantiate(scene, "DropdownFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownFast
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxDropdownFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxDropdownBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxDropdownVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxThemeFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeFast());
var entity = prefab.Instantiate(scene, "DropdownPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownPooled
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxDropdownPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownBatched`

**目标**：用「批处理」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxDropdownCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxCursorCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxThemePooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemePooled());
var entity = prefab.Instantiate(scene, "DropdownBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownBatched
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxDropdownBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxDropdownStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxCursorFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxThemeBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeBatched());
var entity = prefab.Instantiate(scene, "DropdownCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownCached
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxDropdownCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxDropdownShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxCursorPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxThemeCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCached());
var entity = prefab.Instantiate(scene, "DropdownStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownStreamed
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxDropdownStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownShared`

**目标**：用「共享配置」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxDropdownDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxCursorBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxThemeStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeStreamed());
var entity = prefab.Instantiate(scene, "DropdownShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownShared
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxDropdownShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxDropdownIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxCursorCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxThemeShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeShared());
var entity = prefab.Instantiate(scene, "DropdownDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownDeterministic
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxDropdownDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxDropdownVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxCursorStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxThemeDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeDeterministic());
var entity = prefab.Instantiate(scene, "DropdownIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownIncremental
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxDropdownIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DropdownVerified`

**目标**：用「强校验」策略搭建 UI 域的 Dropdown 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxDropdownVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxCursorCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxCursorShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxThemeIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DropdownVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxDropdownVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeIncremental());
var entity = prefab.Instantiate(scene, "DropdownVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxDropdownVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxDropdownVerified
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxDropdownVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxCursorFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxCursorDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxThemeVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeVerified());
var entity = prefab.Instantiate(scene, "CursorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorCompact
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxCursorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxCursorPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxCursorIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxTransitionCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCompact());
var entity = prefab.Instantiate(scene, "CursorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorFast
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCursorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxCursorBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxCursorVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxTransitionFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionFast());
var entity = prefab.Instantiate(scene, "CursorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorPooled
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCursorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorBatched`

**目标**：用「批处理」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxCursorCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxThemeCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxTransitionPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionPooled());
var entity = prefab.Instantiate(scene, "CursorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorBatched
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxCursorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxCursorStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxThemeFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxTransitionBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionBatched());
var entity = prefab.Instantiate(scene, "CursorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorCached
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxCursorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxCursorShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxThemePooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxTransitionCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCached());
var entity = prefab.Instantiate(scene, "CursorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorStreamed
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCursorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorShared`

**目标**：用「共享配置」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxCursorDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxThemeBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxTransitionStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionStreamed());
var entity = prefab.Instantiate(scene, "CursorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorShared
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCursorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxCursorIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxThemeCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxTransitionShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionShared());
var entity = prefab.Instantiate(scene, "CursorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorDeterministic
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxCursorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxCursorVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxThemeStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxTransitionDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionDeterministic());
var entity = prefab.Instantiate(scene, "CursorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxCursorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CursorVerified`

**目标**：用「强校验」策略搭建 UI 域的 Cursor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxCursorVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxThemeCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxThemeShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxTransitionIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CursorVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxCursorVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionIncremental());
var entity = prefab.Instantiate(scene, "CursorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxCursorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxCursorVerified
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxCursorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxThemeFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxThemeDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxTransitionVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionVerified());
var entity = prefab.Instantiate(scene, "ThemeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeCompact
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxThemeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxThemePooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxThemeIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxModalCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCompact());
var entity = prefab.Instantiate(scene, "ThemeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeFast
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxThemeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemePooled`

**目标**：用「池化复用」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemePooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxThemeBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxThemeVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxModalFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemePooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemePooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalFast());
var entity = prefab.Instantiate(scene, "ThemePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemePooled
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxThemePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeBatched`

**目标**：用「批处理」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxThemeCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxTransitionCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxModalPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalPooled());
var entity = prefab.Instantiate(scene, "ThemeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeBatched
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxThemeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxThemeStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxTransitionFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxModalBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalBatched());
var entity = prefab.Instantiate(scene, "ThemeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeCached
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxThemeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxThemeShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxTransitionPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxModalCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCached());
var entity = prefab.Instantiate(scene, "ThemeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeStreamed
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxThemeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeShared`

**目标**：用「共享配置」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxThemeDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxTransitionBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxModalStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalStreamed());
var entity = prefab.Instantiate(scene, "ThemeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeShared
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxThemeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxThemeIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxTransitionCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxModalShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalShared());
var entity = prefab.Instantiate(scene, "ThemeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeDeterministic
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxThemeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxThemeVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxTransitionStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxModalDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalDeterministic());
var entity = prefab.Instantiate(scene, "ThemeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeIncremental
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxThemeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ThemeVerified`

**目标**：用「强校验」策略搭建 UI 域的 Theme 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxThemeVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxTransitionCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxTransitionShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxModalIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ThemeVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxThemeVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalIncremental());
var entity = prefab.Instantiate(scene, "ThemeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxThemeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxThemeVerified
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxThemeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxTransitionFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxTransitionDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxModalVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalVerified());
var entity = prefab.Instantiate(scene, "TransitionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxTransitionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxTransitionPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxTransitionIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxBindingCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCompact());
var entity = prefab.Instantiate(scene, "TransitionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionFast
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTransitionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxTransitionBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxTransitionVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxBindingFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingFast());
var entity = prefab.Instantiate(scene, "TransitionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionPooled
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTransitionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionBatched`

**目标**：用「批处理」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxTransitionCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxModalCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxBindingPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingPooled());
var entity = prefab.Instantiate(scene, "TransitionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionBatched
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxTransitionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxTransitionStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxModalFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxBindingBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingBatched());
var entity = prefab.Instantiate(scene, "TransitionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionCached
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxTransitionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxTransitionShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxModalPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxBindingCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCached());
var entity = prefab.Instantiate(scene, "TransitionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionStreamed
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTransitionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionShared`

**目标**：用「共享配置」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxTransitionDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxModalBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxBindingStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingStreamed());
var entity = prefab.Instantiate(scene, "TransitionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTransitionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxTransitionIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxModalCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxBindingShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingShared());
var entity = prefab.Instantiate(scene, "TransitionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionDeterministic
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxTransitionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxTransitionVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxModalStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxBindingDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingDeterministic());
var entity = prefab.Instantiate(scene, "TransitionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxTransitionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransitionVerified`

**目标**：用「强校验」策略搭建 UI 域的 Transition 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxTransitionVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxModalCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxModalShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxBindingIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransitionVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxTransitionVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingIncremental());
var entity = prefab.Instantiate(scene, "TransitionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxTransitionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxTransitionVerified
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxTransitionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxModalFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxModalDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxBindingVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingVerified());
var entity = prefab.Instantiate(scene, "ModalCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalCompact
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxModalCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxModalPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxModalIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxFocusCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCompact());
var entity = prefab.Instantiate(scene, "ModalFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalFast
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxModalFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxModalBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxModalVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxFocusFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusFast());
var entity = prefab.Instantiate(scene, "ModalPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalPooled
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxModalPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalBatched`

**目标**：用「批处理」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxModalCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxBindingCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxFocusPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusPooled());
var entity = prefab.Instantiate(scene, "ModalBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalBatched
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxModalBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxModalStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxBindingFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxFocusBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusBatched());
var entity = prefab.Instantiate(scene, "ModalCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxModalCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxModalShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxBindingPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxFocusCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCached());
var entity = prefab.Instantiate(scene, "ModalStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalStreamed
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxModalStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalShared`

**目标**：用「共享配置」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxModalDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxBindingBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxFocusStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusStreamed());
var entity = prefab.Instantiate(scene, "ModalShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalShared
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxModalShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxModalIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxBindingCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxFocusShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusShared());
var entity = prefab.Instantiate(scene, "ModalDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalDeterministic
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxModalDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxModalVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxBindingStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxFocusDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusDeterministic());
var entity = prefab.Instantiate(scene, "ModalIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxModalIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ModalVerified`

**目标**：用「强校验」策略搭建 UI 域的 Modal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxModalVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxBindingCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxBindingShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxFocusIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ModalVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxModalVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusIncremental());
var entity = prefab.Instantiate(scene, "ModalVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxModalVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxModalVerified
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxModalVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxBindingFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxBindingDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxFocusVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusVerified());
var entity = prefab.Instantiate(scene, "BindingCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingCompact
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxBindingCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxBindingPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxBindingIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxPanelCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCompact());
var entity = prefab.Instantiate(scene, "BindingFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingFast
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxBindingFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxBindingBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxBindingVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxPanelFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelFast());
var entity = prefab.Instantiate(scene, "BindingPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingPooled
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxBindingPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingBatched`

**目标**：用「批处理」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxBindingCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxFocusCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxPanelPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelPooled());
var entity = prefab.Instantiate(scene, "BindingBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingBatched
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxBindingBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxBindingStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxFocusFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxPanelBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelBatched());
var entity = prefab.Instantiate(scene, "BindingCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxBindingCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxBindingShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxFocusPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxPanelCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCached());
var entity = prefab.Instantiate(scene, "BindingStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxBindingStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingShared`

**目标**：用「共享配置」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxBindingDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxFocusBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxPanelStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelStreamed());
var entity = prefab.Instantiate(scene, "BindingShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingShared
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxBindingShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxBindingIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxFocusCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxPanelShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelShared());
var entity = prefab.Instantiate(scene, "BindingDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxBindingDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxBindingVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxFocusStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxPanelDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelDeterministic());
var entity = prefab.Instantiate(scene, "BindingIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxBindingIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BindingVerified`

**目标**：用「强校验」策略搭建 UI 域的 Binding 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxBindingVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxFocusCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxFocusShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxPanelIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BindingVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxBindingVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelIncremental());
var entity = prefab.Instantiate(scene, "BindingVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxBindingVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxBindingVerified
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxBindingVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusCompact`

**目标**：用「紧凑布局」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusCompact` | 紧凑布局 | 74 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkUIxFocusFast` | 热路径优先 | 75 | 辅助输入 |
| `BkUIxFocusDeterministic` | 确定性 | 77 | 状态记录 |
| `BkUIxPanelVerified` | 强校验 | 117 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusCompact");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelVerified());
var entity = prefab.Instantiate(scene, "FocusCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

**预算合计**

- 主块 74 ticks + 辅助 75 + 77 + 117 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxFocusCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusFast`

**目标**：用「热路径优先」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkUIxFocusPooled` | 池化复用 | 78 | 辅助输入 |
| `BkUIxFocusIncremental` | 增量更新 | 80 | 状态记录 |
| `BkUIxLabelCompact` | 紧凑布局 | 74 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusFast");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCompact());
var entity = prefab.Instantiate(scene, "FocusFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusFast
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 78 + 80 + 74 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxFocusFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusPooled`

**目标**：用「池化复用」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusPooled` | 池化复用 | 78 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkUIxFocusBatched` | 批处理 | 73 | 辅助输入 |
| `BkUIxFocusVerified` | 强校验 | 117 | 状态记录 |
| `BkUIxLabelFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusPooled");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelFast());
var entity = prefab.Instantiate(scene, "FocusPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusPooled
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PoolId=0
```

**预算合计**

- 主块 78 ticks + 辅助 73 + 117 + 75 = **343 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.058%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxFocusPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusBatched`

**目标**：用「批处理」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusBatched` | 批处理 | 73 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkUIxFocusCached` | 缓存结果 | 93 | 辅助输入 |
| `BkUIxPanelCompact` | 紧凑布局 | 74 | 状态记录 |
| `BkUIxLabelPooled` | 池化复用 | 78 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusBatched");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelPooled());
var entity = prefab.Instantiate(scene, "FocusBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusBatched
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
BatchSize=64
```

**预算合计**

- 主块 73 ticks + 辅助 93 + 74 + 78 = **318 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.908%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkUIxFocusBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusCached`

**目标**：用「缓存结果」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusCached` | 缓存结果 | 93 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkUIxFocusStreamed` | 流式加载 | 105 | 辅助输入 |
| `BkUIxPanelFast` | 热路径优先 | 75 | 状态记录 |
| `BkUIxLabelBatched` | 批处理 | 73 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusCached");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelFast());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelBatched());
var entity = prefab.Instantiate(scene, "FocusCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

**预算合计**

- 主块 93 ticks + 辅助 105 + 75 + 73 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxFocusCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusStreamed`

**目标**：用「流式加载」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusStreamed` | 流式加载 | 105 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkUIxFocusShared` | 共享配置 | 69 | 辅助输入 |
| `BkUIxPanelPooled` | 池化复用 | 78 | 状态记录 |
| `BkUIxLabelCached` | 缓存结果 | 93 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusStreamed");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelPooled());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelCached());
var entity = prefab.Instantiate(scene, "FocusStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusStreamed
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
ChunkBytes=4096
```

**预算合计**

- 主块 105 ticks + 辅助 69 + 78 + 93 = **345 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.07%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxFocusStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusShared`

**目标**：用「共享配置」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkUIxFocusDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkUIxPanelBatched` | 批处理 | 73 | 状态记录 |
| `BkUIxLabelStreamed` | 流式加载 | 105 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusShared");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelBatched());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelStreamed());
var entity = prefab.Instantiate(scene, "FocusShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 73 + 105 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxFocusShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusDeterministic`

**目标**：用「确定性」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkUIxFocusIncremental` | 增量更新 | 80 | 辅助输入 |
| `BkUIxPanelCached` | 缓存结果 | 93 | 状态记录 |
| `BkUIxLabelShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusDeterministic");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusDeterministic());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCached());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelShared());
var entity = prefab.Instantiate(scene, "FocusDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 80 + 93 + 69 = **319 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.914%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkUIxFocusDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusIncremental`

**目标**：用「增量更新」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusIncremental` | 增量更新 | 80 | 主功能块：只处理变更集，避免全量遍历 |
| `BkUIxFocusVerified` | 强校验 | 117 | 辅助输入 |
| `BkUIxPanelStreamed` | 流式加载 | 105 | 状态记录 |
| `BkUIxLabelDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusIncremental");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusIncremental());
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelStreamed());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelDeterministic());
var entity = prefab.Instantiate(scene, "FocusIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusIncremental
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
DirtyMask=0
```

**预算合计**

- 主块 80 ticks + 辅助 117 + 105 + 77 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkUIxFocusIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FocusVerified`

**目标**：用「强校验」策略搭建 UI 域的 Focus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkUIxFocusVerified` | 强校验 | 117 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkUIxPanelCompact` | 紧凑布局 | 74 | 辅助输入 |
| `BkUIxPanelShared` | 共享配置 | 69 | 状态记录 |
| `BkUIxLabelIncremental` | 增量更新 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FocusVerified");
prefab.With(new YamaEngine.Bricks.UI.BkUIxFocusVerified());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelCompact());
prefab.With(new YamaEngine.Bricks.UI.BkUIxPanelShared());
prefab.With(new YamaEngine.Bricks.UI.BkUIxLabelIncremental());
var entity = prefab.Instantiate(scene, "FocusVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.UI.BkUIxFocusVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkUIxFocusVerified
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Checksum=0
```

**预算合计**

- 主块 117 ticks + 辅助 74 + 69 + 80 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkUIxFocusVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_UI_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

