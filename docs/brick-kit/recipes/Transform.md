# 搭积木食谱 · Transform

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

### 场景 `PositionCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraPositionFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraPositionDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraRotationVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationVerified());
var entity = prefab.Instantiate(scene, "PositionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionCompact
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraPositionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraPositionPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraPositionIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraScaleCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCompact());
var entity = prefab.Instantiate(scene, "PositionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPositionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraPositionBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraPositionVerified` | 强校验 | 115 | 状态记录 |
| `BkTraScaleFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleFast());
var entity = prefab.Instantiate(scene, "PositionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPositionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraPositionCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraRotationCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraScalePooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScalePooled());
var entity = prefab.Instantiate(scene, "PositionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionBatched
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraPositionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraPositionStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraRotationFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraScaleBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleBatched());
var entity = prefab.Instantiate(scene, "PositionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionCached
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraPositionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraPositionShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraRotationPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraScaleCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCached());
var entity = prefab.Instantiate(scene, "PositionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionStreamed
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPositionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraPositionDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraRotationBatched` | 批处理 | 65 | 状态记录 |
| `BkTraScaleStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleStreamed());
var entity = prefab.Instantiate(scene, "PositionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionShared
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPositionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraPositionIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraRotationCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraScaleShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleShared());
var entity = prefab.Instantiate(scene, "PositionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraPositionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraPositionVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraRotationStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraScaleDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleDeterministic());
var entity = prefab.Instantiate(scene, "PositionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionIncremental
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraPositionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PositionVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Position 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPositionVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraRotationCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraRotationShared` | 共享配置 | 64 | 状态记录 |
| `BkTraScaleIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PositionVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleIncremental());
var entity = prefab.Instantiate(scene, "PositionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPositionVerified
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPositionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraRotationFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraRotationDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraScaleVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleVerified());
var entity = prefab.Instantiate(scene, "RotationCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationCompact
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraRotationCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraRotationPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraRotationIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraPivotCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCompact());
var entity = prefab.Instantiate(scene, "RotationFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraRotationFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraRotationBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraRotationVerified` | 强校验 | 115 | 状态记录 |
| `BkTraPivotFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotFast());
var entity = prefab.Instantiate(scene, "RotationPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationPooled
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraRotationPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraRotationCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraScaleCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraPivotPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotPooled());
var entity = prefab.Instantiate(scene, "RotationBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationBatched
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraRotationBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraRotationStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraScaleFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraPivotBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotBatched());
var entity = prefab.Instantiate(scene, "RotationCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationCached
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraRotationCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraRotationShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraScalePooled` | 池化复用 | 81 | 状态记录 |
| `BkTraPivotCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScalePooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCached());
var entity = prefab.Instantiate(scene, "RotationStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationStreamed
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraRotationStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraRotationDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraScaleBatched` | 批处理 | 65 | 状态记录 |
| `BkTraPivotStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotStreamed());
var entity = prefab.Instantiate(scene, "RotationShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationShared
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraRotationShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraRotationIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraScaleCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraPivotShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotShared());
var entity = prefab.Instantiate(scene, "RotationDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationDeterministic
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraRotationDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraRotationVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraScaleStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraPivotDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotDeterministic());
var entity = prefab.Instantiate(scene, "RotationIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationIncremental
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraRotationIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RotationVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Rotation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraRotationVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraScaleCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraScaleShared` | 共享配置 | 64 | 状态记录 |
| `BkTraPivotIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RotationVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotIncremental());
var entity = prefab.Instantiate(scene, "RotationVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraRotationVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraRotationVerified
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraRotationVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraScaleFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraScaleDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraPivotVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotVerified());
var entity = prefab.Instantiate(scene, "ScaleCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleCompact
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraScaleCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraScalePooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraScaleIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraAnchorCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScalePooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCompact());
var entity = prefab.Instantiate(scene, "ScaleFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleFast
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraScaleFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScalePooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScalePooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraScaleBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraScaleVerified` | 强校验 | 115 | 状态记录 |
| `BkTraAnchorFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScalePooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScalePooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorFast());
var entity = prefab.Instantiate(scene, "ScalePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScalePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScalePooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraScalePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraScaleCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraPivotCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraAnchorPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorPooled());
var entity = prefab.Instantiate(scene, "ScaleBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleBatched
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraScaleBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraScaleStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraPivotFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraAnchorBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorBatched());
var entity = prefab.Instantiate(scene, "ScaleCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleCached
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraScaleCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraScaleShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraPivotPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraAnchorCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCached());
var entity = prefab.Instantiate(scene, "ScaleStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleStreamed
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraScaleStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraScaleDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraPivotBatched` | 批处理 | 65 | 状态记录 |
| `BkTraAnchorStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorStreamed());
var entity = prefab.Instantiate(scene, "ScaleShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleShared
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraScaleShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraScaleIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraPivotCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraAnchorShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorShared());
var entity = prefab.Instantiate(scene, "ScaleDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleDeterministic
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraScaleDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraScaleVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraPivotStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraAnchorDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorDeterministic());
var entity = prefab.Instantiate(scene, "ScaleIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleIncremental
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraScaleIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ScaleVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Scale 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraScaleVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraPivotCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraPivotShared` | 共享配置 | 64 | 状态记录 |
| `BkTraAnchorIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ScaleVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraScaleVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorIncremental());
var entity = prefab.Instantiate(scene, "ScaleVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraScaleVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraScaleVerified
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraScaleVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraPivotFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraPivotDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraAnchorVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorVerified());
var entity = prefab.Instantiate(scene, "PivotCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotCompact
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraPivotCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraPivotPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraPivotIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraOffsetCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCompact());
var entity = prefab.Instantiate(scene, "PivotFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotFast
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPivotFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraPivotBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraPivotVerified` | 强校验 | 115 | 状态记录 |
| `BkTraOffsetFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetFast());
var entity = prefab.Instantiate(scene, "PivotPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotPooled
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPivotPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraPivotCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraAnchorCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraOffsetPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetPooled());
var entity = prefab.Instantiate(scene, "PivotBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotBatched
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraPivotBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraPivotStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraAnchorFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraOffsetBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetBatched());
var entity = prefab.Instantiate(scene, "PivotCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotCached
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraPivotCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraPivotShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraAnchorPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraOffsetCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCached());
var entity = prefab.Instantiate(scene, "PivotStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotStreamed
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPivotStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraPivotDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraAnchorBatched` | 批处理 | 65 | 状态记录 |
| `BkTraOffsetStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetStreamed());
var entity = prefab.Instantiate(scene, "PivotShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotShared
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPivotShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraPivotIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraAnchorCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraOffsetShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetShared());
var entity = prefab.Instantiate(scene, "PivotDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraPivotDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraPivotVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraAnchorStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraOffsetDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetDeterministic());
var entity = prefab.Instantiate(scene, "PivotIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotIncremental
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraPivotIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PivotVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Pivot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraPivotVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraAnchorCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraAnchorShared` | 共享配置 | 64 | 状态记录 |
| `BkTraOffsetIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PivotVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraPivotVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetIncremental());
var entity = prefab.Instantiate(scene, "PivotVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPivotVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraPivotVerified
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraPivotVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraAnchorFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraAnchorDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraOffsetVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetVerified());
var entity = prefab.Instantiate(scene, "AnchorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorCompact
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraAnchorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraAnchorPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraAnchorIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraSkewCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCompact());
var entity = prefab.Instantiate(scene, "AnchorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorFast
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraAnchorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraAnchorBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraAnchorVerified` | 强校验 | 115 | 状态记录 |
| `BkTraSkewFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewFast());
var entity = prefab.Instantiate(scene, "AnchorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraAnchorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraAnchorCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraOffsetCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraSkewPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewPooled());
var entity = prefab.Instantiate(scene, "AnchorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorBatched
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraAnchorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraAnchorStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraOffsetFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraSkewBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewBatched());
var entity = prefab.Instantiate(scene, "AnchorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorCached
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraAnchorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraAnchorShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraOffsetPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraSkewCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCached());
var entity = prefab.Instantiate(scene, "AnchorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorStreamed
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraAnchorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraAnchorDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraOffsetBatched` | 批处理 | 65 | 状态记录 |
| `BkTraSkewStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewStreamed());
var entity = prefab.Instantiate(scene, "AnchorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorShared
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraAnchorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraAnchorIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraOffsetCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraSkewShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewShared());
var entity = prefab.Instantiate(scene, "AnchorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraAnchorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraAnchorVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraOffsetStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraSkewDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewDeterministic());
var entity = prefab.Instantiate(scene, "AnchorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorIncremental
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraAnchorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AnchorVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Anchor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraAnchorVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraOffsetCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraOffsetShared` | 共享配置 | 64 | 状态记录 |
| `BkTraSkewIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AnchorVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraAnchorVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewIncremental());
var entity = prefab.Instantiate(scene, "AnchorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraAnchorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraAnchorVerified
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraAnchorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraOffsetFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraOffsetDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraSkewVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewVerified());
var entity = prefab.Instantiate(scene, "OffsetCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetCompact
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraOffsetCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraOffsetPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraOffsetIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraShearCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCompact());
var entity = prefab.Instantiate(scene, "OffsetFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOffsetFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraOffsetBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraOffsetVerified` | 强校验 | 115 | 状态记录 |
| `BkTraShearFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearFast());
var entity = prefab.Instantiate(scene, "OffsetPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetPooled
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOffsetPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraOffsetCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraSkewCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraShearPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearPooled());
var entity = prefab.Instantiate(scene, "OffsetBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetBatched
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraOffsetBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraOffsetStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraSkewFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraShearBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearBatched());
var entity = prefab.Instantiate(scene, "OffsetCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetCached
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraOffsetCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraOffsetShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraSkewPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraShearCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCached());
var entity = prefab.Instantiate(scene, "OffsetStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetStreamed
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOffsetStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraOffsetDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraSkewBatched` | 批处理 | 65 | 状态记录 |
| `BkTraShearStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearStreamed());
var entity = prefab.Instantiate(scene, "OffsetShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetShared
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOffsetShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraOffsetIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraSkewCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraShearShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearShared());
var entity = prefab.Instantiate(scene, "OffsetDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraOffsetDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraOffsetVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraSkewStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraShearDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearDeterministic());
var entity = prefab.Instantiate(scene, "OffsetIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetIncremental
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraOffsetIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OffsetVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Offset 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOffsetVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraSkewCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraSkewShared` | 共享配置 | 64 | 状态记录 |
| `BkTraShearIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OffsetVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOffsetVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearIncremental());
var entity = prefab.Instantiate(scene, "OffsetVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOffsetVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOffsetVerified
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOffsetVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraSkewFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraSkewDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraShearVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearVerified());
var entity = prefab.Instantiate(scene, "SkewCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraSkewCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraSkewPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraSkewIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraDepthCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCompact());
var entity = prefab.Instantiate(scene, "SkewFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewFast
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSkewFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraSkewBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraSkewVerified` | 强校验 | 115 | 状态记录 |
| `BkTraDepthFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthFast());
var entity = prefab.Instantiate(scene, "SkewPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewPooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSkewPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraSkewCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraShearCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraDepthPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthPooled());
var entity = prefab.Instantiate(scene, "SkewBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewBatched
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraSkewBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraSkewStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraShearFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraDepthBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthBatched());
var entity = prefab.Instantiate(scene, "SkewCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewCached
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraSkewCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraSkewShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraShearPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraDepthCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCached());
var entity = prefab.Instantiate(scene, "SkewStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSkewStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraSkewDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraShearBatched` | 批处理 | 65 | 状态记录 |
| `BkTraDepthStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthStreamed());
var entity = prefab.Instantiate(scene, "SkewShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewShared
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSkewShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraSkewIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraShearCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraDepthShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthShared());
var entity = prefab.Instantiate(scene, "SkewDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewDeterministic
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraSkewDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraSkewVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraShearStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraDepthDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthDeterministic());
var entity = prefab.Instantiate(scene, "SkewIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewIncremental
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraSkewIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkewVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Skew 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSkewVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraShearCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraShearShared` | 共享配置 | 64 | 状态记录 |
| `BkTraDepthIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkewVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSkewVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthIncremental());
var entity = prefab.Instantiate(scene, "SkewVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSkewVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSkewVerified
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSkewVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraShearFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraShearDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraDepthVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthVerified());
var entity = prefab.Instantiate(scene, "ShearCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearCompact
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraShearCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraShearPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraShearIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraLayerCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCompact());
var entity = prefab.Instantiate(scene, "ShearFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraShearFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraShearBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraShearVerified` | 强校验 | 115 | 状态记录 |
| `BkTraLayerFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerFast());
var entity = prefab.Instantiate(scene, "ShearPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearPooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraShearPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraShearCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraDepthCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraLayerPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerPooled());
var entity = prefab.Instantiate(scene, "ShearBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearBatched
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraShearBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraShearStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraDepthFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraLayerBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerBatched());
var entity = prefab.Instantiate(scene, "ShearCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearCached
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraShearCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraShearShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraDepthPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraLayerCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCached());
var entity = prefab.Instantiate(scene, "ShearStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearStreamed
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraShearStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraShearDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraDepthBatched` | 批处理 | 65 | 状态记录 |
| `BkTraLayerStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerStreamed());
var entity = prefab.Instantiate(scene, "ShearShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearShared
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraShearShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraShearIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraDepthCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraLayerShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerShared());
var entity = prefab.Instantiate(scene, "ShearDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearDeterministic
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraShearDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraShearVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraDepthStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraLayerDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerDeterministic());
var entity = prefab.Instantiate(scene, "ShearIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearIncremental
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraShearIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShearVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Shear 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraShearVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraDepthCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraDepthShared` | 共享配置 | 64 | 状态记录 |
| `BkTraLayerIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShearVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraShearVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerIncremental());
var entity = prefab.Instantiate(scene, "ShearVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraShearVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraShearVerified
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraShearVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraDepthFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraDepthDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraLayerVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerVerified());
var entity = prefab.Instantiate(scene, "DepthCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthCompact
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraDepthCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraDepthPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraDepthIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraSnapCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCompact());
var entity = prefab.Instantiate(scene, "DepthFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraDepthFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraDepthBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraDepthVerified` | 强校验 | 115 | 状态记录 |
| `BkTraSnapFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapFast());
var entity = prefab.Instantiate(scene, "DepthPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthPooled
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraDepthPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraDepthCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraLayerCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraSnapPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapPooled());
var entity = prefab.Instantiate(scene, "DepthBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthBatched
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraDepthBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraDepthStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraLayerFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraSnapBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapBatched());
var entity = prefab.Instantiate(scene, "DepthCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthCached
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraDepthCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraDepthShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraLayerPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraSnapCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCached());
var entity = prefab.Instantiate(scene, "DepthStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthStreamed
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraDepthStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraDepthDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraLayerBatched` | 批处理 | 65 | 状态记录 |
| `BkTraSnapStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapStreamed());
var entity = prefab.Instantiate(scene, "DepthShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthShared
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraDepthShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraDepthIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraLayerCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraSnapShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapShared());
var entity = prefab.Instantiate(scene, "DepthDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthDeterministic
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraDepthDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraDepthVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraLayerStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraSnapDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapDeterministic());
var entity = prefab.Instantiate(scene, "DepthIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthIncremental
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraDepthIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DepthVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Depth 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraDepthVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraLayerCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraLayerShared` | 共享配置 | 64 | 状态记录 |
| `BkTraSnapIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DepthVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraDepthVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapIncremental());
var entity = prefab.Instantiate(scene, "DepthVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraDepthVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraDepthVerified
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraDepthVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraLayerFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraLayerDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraSnapVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapVerified());
var entity = prefab.Instantiate(scene, "LayerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerCompact
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraLayerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraLayerPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraLayerIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraGridCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCompact());
var entity = prefab.Instantiate(scene, "LayerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerFast
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraLayerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraLayerBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraLayerVerified` | 强校验 | 115 | 状态记录 |
| `BkTraGridFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridFast());
var entity = prefab.Instantiate(scene, "LayerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerPooled
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraLayerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraLayerCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraSnapCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraGridPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridPooled());
var entity = prefab.Instantiate(scene, "LayerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerBatched
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraLayerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraLayerStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraSnapFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraGridBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridBatched());
var entity = prefab.Instantiate(scene, "LayerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerCached
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraLayerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraLayerShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraSnapPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraGridCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCached());
var entity = prefab.Instantiate(scene, "LayerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerStreamed
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraLayerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraLayerDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraSnapBatched` | 批处理 | 65 | 状态记录 |
| `BkTraGridStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridStreamed());
var entity = prefab.Instantiate(scene, "LayerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerShared
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraLayerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraLayerIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraSnapCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraGridShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridShared());
var entity = prefab.Instantiate(scene, "LayerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerDeterministic
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraLayerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraLayerVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraSnapStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraGridDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridDeterministic());
var entity = prefab.Instantiate(scene, "LayerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerIncremental
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraLayerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LayerVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Layer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraLayerVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraSnapCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraSnapShared` | 共享配置 | 64 | 状态记录 |
| `BkTraGridIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LayerVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraLayerVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridIncremental());
var entity = prefab.Instantiate(scene, "LayerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraLayerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraLayerVerified
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraLayerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraSnapFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraSnapDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraGridVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridVerified());
var entity = prefab.Instantiate(scene, "SnapCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapCompact
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraSnapCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraSnapPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraSnapIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraBoundsCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCompact());
var entity = prefab.Instantiate(scene, "SnapFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapFast
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSnapFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraSnapBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraSnapVerified` | 强校验 | 115 | 状态记录 |
| `BkTraBoundsFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsFast());
var entity = prefab.Instantiate(scene, "SnapPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapPooled
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSnapPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraSnapCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraGridCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraBoundsPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsPooled());
var entity = prefab.Instantiate(scene, "SnapBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapBatched
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraSnapBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraSnapStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraGridFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraBoundsBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsBatched());
var entity = prefab.Instantiate(scene, "SnapCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapCached
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraSnapCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraSnapShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraGridPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraBoundsCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCached());
var entity = prefab.Instantiate(scene, "SnapStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapStreamed
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSnapStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraSnapDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraGridBatched` | 批处理 | 65 | 状态记录 |
| `BkTraBoundsStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsStreamed());
var entity = prefab.Instantiate(scene, "SnapShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapShared
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSnapShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraSnapIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraGridCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraBoundsShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsShared());
var entity = prefab.Instantiate(scene, "SnapDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapDeterministic
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraSnapDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraSnapVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraGridStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraBoundsDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsDeterministic());
var entity = prefab.Instantiate(scene, "SnapIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapIncremental
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraSnapIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Snap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraSnapVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraGridCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraGridShared` | 共享配置 | 64 | 状态记录 |
| `BkTraBoundsIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraSnapVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsIncremental());
var entity = prefab.Instantiate(scene, "SnapVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraSnapVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraSnapVerified
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraSnapVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraGridFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraGridDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraBoundsVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsVerified());
var entity = prefab.Instantiate(scene, "GridCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraGridCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraGridPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraGridIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraExtentCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCompact());
var entity = prefab.Instantiate(scene, "GridFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraGridFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraGridBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraGridVerified` | 强校验 | 115 | 状态记录 |
| `BkTraExtentFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentFast());
var entity = prefab.Instantiate(scene, "GridPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraGridPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraGridCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraBoundsCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraExtentPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentPooled());
var entity = prefab.Instantiate(scene, "GridBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridBatched
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraGridBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraGridStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraBoundsFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraExtentBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentBatched());
var entity = prefab.Instantiate(scene, "GridCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridCached
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraGridCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraGridShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraBoundsPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraExtentCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCached());
var entity = prefab.Instantiate(scene, "GridStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraGridStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraGridDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraBoundsBatched` | 批处理 | 65 | 状态记录 |
| `BkTraExtentStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentStreamed());
var entity = prefab.Instantiate(scene, "GridShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridShared
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraGridShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraGridIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraBoundsCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraExtentShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentShared());
var entity = prefab.Instantiate(scene, "GridDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraGridDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraGridVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraBoundsStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraExtentDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentDeterministic());
var entity = prefab.Instantiate(scene, "GridIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridIncremental
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraGridIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GridVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Grid 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraGridVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraBoundsCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraBoundsShared` | 共享配置 | 64 | 状态记录 |
| `BkTraExtentIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GridVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraGridVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentIncremental());
var entity = prefab.Instantiate(scene, "GridVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraGridVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraGridVerified
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraGridVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraBoundsFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraBoundsDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraExtentVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentVerified());
var entity = prefab.Instantiate(scene, "BoundsCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsCompact
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraBoundsCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraBoundsPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraBoundsIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraOriginCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCompact());
var entity = prefab.Instantiate(scene, "BoundsFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsFast
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBoundsFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraBoundsBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraBoundsVerified` | 强校验 | 115 | 状态记录 |
| `BkTraOriginFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginFast());
var entity = prefab.Instantiate(scene, "BoundsPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsPooled
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBoundsPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraBoundsCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraExtentCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraOriginPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginPooled());
var entity = prefab.Instantiate(scene, "BoundsBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsBatched
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraBoundsBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraBoundsStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraExtentFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraOriginBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginBatched());
var entity = prefab.Instantiate(scene, "BoundsCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsCached
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraBoundsCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraBoundsShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraExtentPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraOriginCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCached());
var entity = prefab.Instantiate(scene, "BoundsStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBoundsStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraBoundsDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraExtentBatched` | 批处理 | 65 | 状态记录 |
| `BkTraOriginStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginStreamed());
var entity = prefab.Instantiate(scene, "BoundsShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsShared
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBoundsShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraBoundsIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraExtentCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraOriginShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginShared());
var entity = prefab.Instantiate(scene, "BoundsDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsDeterministic
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraBoundsDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraBoundsVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraExtentStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraOriginDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginDeterministic());
var entity = prefab.Instantiate(scene, "BoundsIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsIncremental
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraBoundsIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundsVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Bounds 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBoundsVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraExtentCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraExtentShared` | 共享配置 | 64 | 状态记录 |
| `BkTraOriginIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundsVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBoundsVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginIncremental());
var entity = prefab.Instantiate(scene, "BoundsVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBoundsVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBoundsVerified
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBoundsVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraExtentFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraExtentDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraOriginVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginVerified());
var entity = prefab.Instantiate(scene, "ExtentCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraExtentCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraExtentPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraExtentIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraTiltCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCompact());
var entity = prefab.Instantiate(scene, "ExtentFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraExtentFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraExtentBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraExtentVerified` | 强校验 | 115 | 状态记录 |
| `BkTraTiltFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltFast());
var entity = prefab.Instantiate(scene, "ExtentPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentPooled
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraExtentPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraExtentCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraOriginCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraTiltPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltPooled());
var entity = prefab.Instantiate(scene, "ExtentBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentBatched
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraExtentBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraExtentStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraOriginFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraTiltBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltBatched());
var entity = prefab.Instantiate(scene, "ExtentCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentCached
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraExtentCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraExtentShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraOriginPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraTiltCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCached());
var entity = prefab.Instantiate(scene, "ExtentStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraExtentStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraExtentDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraOriginBatched` | 批处理 | 65 | 状态记录 |
| `BkTraTiltStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltStreamed());
var entity = prefab.Instantiate(scene, "ExtentShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentShared
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraExtentShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraExtentIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraOriginCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraTiltShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltShared());
var entity = prefab.Instantiate(scene, "ExtentDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentDeterministic
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraExtentDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraExtentVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraOriginStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraTiltDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltDeterministic());
var entity = prefab.Instantiate(scene, "ExtentIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentIncremental
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraExtentIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ExtentVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Extent 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraExtentVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraOriginCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraOriginShared` | 共享配置 | 64 | 状态记录 |
| `BkTraTiltIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ExtentVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraExtentVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltIncremental());
var entity = prefab.Instantiate(scene, "ExtentVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraExtentVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraExtentVerified
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraExtentVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraOriginFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraOriginDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraTiltVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltVerified());
var entity = prefab.Instantiate(scene, "OriginCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraOriginCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraOriginPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraOriginIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraTwistCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCompact());
var entity = prefab.Instantiate(scene, "OriginFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginFast
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOriginFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraOriginBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraOriginVerified` | 强校验 | 115 | 状态记录 |
| `BkTraTwistFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistFast());
var entity = prefab.Instantiate(scene, "OriginPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginPooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOriginPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraOriginCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraTiltCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraTwistPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistPooled());
var entity = prefab.Instantiate(scene, "OriginBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginBatched
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraOriginBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraOriginStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraTiltFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraTwistBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistBatched());
var entity = prefab.Instantiate(scene, "OriginCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginCached
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraOriginCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraOriginShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraTiltPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraTwistCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCached());
var entity = prefab.Instantiate(scene, "OriginStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginStreamed
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOriginStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraOriginDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraTiltBatched` | 批处理 | 65 | 状态记录 |
| `BkTraTwistStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistStreamed());
var entity = prefab.Instantiate(scene, "OriginShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginShared
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOriginShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraOriginIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraTiltCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraTwistShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistShared());
var entity = prefab.Instantiate(scene, "OriginDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginDeterministic
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraOriginDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraOriginVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraTiltStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraTwistDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistDeterministic());
var entity = prefab.Instantiate(scene, "OriginIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginIncremental
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraOriginIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OriginVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Origin 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraOriginVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraTiltCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraTiltShared` | 共享配置 | 64 | 状态记录 |
| `BkTraTwistIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OriginVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraOriginVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistIncremental());
var entity = prefab.Instantiate(scene, "OriginVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraOriginVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraOriginVerified
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraOriginVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraTiltFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraTiltDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraTwistVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistVerified());
var entity = prefab.Instantiate(scene, "TiltCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltCompact
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraTiltCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraTiltPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraTiltIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraBendCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCompact());
var entity = prefab.Instantiate(scene, "TiltFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltFast
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTiltFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraTiltBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraTiltVerified` | 强校验 | 115 | 状态记录 |
| `BkTraBendFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendFast());
var entity = prefab.Instantiate(scene, "TiltPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltPooled
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTiltPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraTiltCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraTwistCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraBendPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendPooled());
var entity = prefab.Instantiate(scene, "TiltBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltBatched
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraTiltBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraTiltStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraTwistFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraBendBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendBatched());
var entity = prefab.Instantiate(scene, "TiltCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltCached
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraTiltCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraTiltShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraTwistPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraBendCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCached());
var entity = prefab.Instantiate(scene, "TiltStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltStreamed
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTiltStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraTiltDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraTwistBatched` | 批处理 | 65 | 状态记录 |
| `BkTraBendStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendStreamed());
var entity = prefab.Instantiate(scene, "TiltShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltShared
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTiltShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraTiltIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraTwistCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraBendShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendShared());
var entity = prefab.Instantiate(scene, "TiltDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltDeterministic
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraTiltDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraTiltVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraTwistStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraBendDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendDeterministic());
var entity = prefab.Instantiate(scene, "TiltIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltIncremental
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraTiltIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TiltVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Tilt 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTiltVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraTwistCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraTwistShared` | 共享配置 | 64 | 状态记录 |
| `BkTraBendIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TiltVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTiltVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendIncremental());
var entity = prefab.Instantiate(scene, "TiltVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTiltVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTiltVerified
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTiltVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraTwistFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraTwistDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraBendVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendVerified());
var entity = prefab.Instantiate(scene, "TwistCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistCompact
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraTwistCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraTwistPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraTwistIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraWarpCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCompact());
var entity = prefab.Instantiate(scene, "TwistFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistFast
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTwistFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraTwistBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraTwistVerified` | 强校验 | 115 | 状态记录 |
| `BkTraWarpFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpFast());
var entity = prefab.Instantiate(scene, "TwistPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistPooled
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTwistPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraTwistCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraBendCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraWarpPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpPooled());
var entity = prefab.Instantiate(scene, "TwistBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistBatched
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraTwistBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraTwistStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraBendFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraWarpBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpBatched());
var entity = prefab.Instantiate(scene, "TwistCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistCached
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraTwistCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraTwistShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraBendPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraWarpCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCached());
var entity = prefab.Instantiate(scene, "TwistStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistStreamed
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTwistStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraTwistDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraBendBatched` | 批处理 | 65 | 状态记录 |
| `BkTraWarpStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpStreamed());
var entity = prefab.Instantiate(scene, "TwistShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistShared
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTwistShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraTwistIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraBendCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraWarpShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpShared());
var entity = prefab.Instantiate(scene, "TwistDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistDeterministic
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraTwistDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraTwistVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraBendStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraWarpDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpDeterministic());
var entity = prefab.Instantiate(scene, "TwistIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistIncremental
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraTwistIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TwistVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Twist 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraTwistVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraBendCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraBendShared` | 共享配置 | 64 | 状态记录 |
| `BkTraWarpIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TwistVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraTwistVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpIncremental());
var entity = prefab.Instantiate(scene, "TwistVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraTwistVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraTwistVerified
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraTwistVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraBendFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraBendDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraWarpVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpVerified());
var entity = prefab.Instantiate(scene, "BendCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendCompact
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraBendCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraBendPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraBendIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraFollowCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCompact());
var entity = prefab.Instantiate(scene, "BendFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBendFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraBendBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraBendVerified` | 强校验 | 115 | 状态记录 |
| `BkTraFollowFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowFast());
var entity = prefab.Instantiate(scene, "BendPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBendPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraBendCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraWarpCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraFollowPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowPooled());
var entity = prefab.Instantiate(scene, "BendBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendBatched
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraBendBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraBendStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraWarpFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraFollowBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowBatched());
var entity = prefab.Instantiate(scene, "BendCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendCached
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraBendCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraBendShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraWarpPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraFollowCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCached());
var entity = prefab.Instantiate(scene, "BendStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendStreamed
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBendStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraBendDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraWarpBatched` | 批处理 | 65 | 状态记录 |
| `BkTraFollowStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowStreamed());
var entity = prefab.Instantiate(scene, "BendShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendShared
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBendShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraBendIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraWarpCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraFollowShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowShared());
var entity = prefab.Instantiate(scene, "BendDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraBendDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraBendVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraWarpStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraFollowDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowDeterministic());
var entity = prefab.Instantiate(scene, "BendIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendIncremental
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraBendIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BendVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Bend 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraBendVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraWarpCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraWarpShared` | 共享配置 | 64 | 状态记录 |
| `BkTraFollowIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BendVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraBendVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowIncremental());
var entity = prefab.Instantiate(scene, "BendVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraBendVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraBendVerified
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraBendVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraWarpFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraWarpDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraFollowVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowVerified());
var entity = prefab.Instantiate(scene, "WarpCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpCompact
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraWarpCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraWarpPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraWarpIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraPositionCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
var entity = prefab.Instantiate(scene, "WarpFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpFast
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraWarpFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraWarpBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraWarpVerified` | 强校验 | 115 | 状态记录 |
| `BkTraPositionFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionFast());
var entity = prefab.Instantiate(scene, "WarpPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpPooled
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraWarpPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraWarpCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraFollowCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraPositionPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionPooled());
var entity = prefab.Instantiate(scene, "WarpBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpBatched
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraWarpBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraWarpStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraFollowFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraPositionBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionBatched());
var entity = prefab.Instantiate(scene, "WarpCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpCached
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraWarpCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraWarpShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraFollowPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraPositionCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCached());
var entity = prefab.Instantiate(scene, "WarpStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpStreamed
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraWarpStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraWarpDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraFollowBatched` | 批处理 | 65 | 状态记录 |
| `BkTraPositionStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionStreamed());
var entity = prefab.Instantiate(scene, "WarpShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpShared
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraWarpShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraWarpIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraFollowCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraPositionShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionShared());
var entity = prefab.Instantiate(scene, "WarpDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpDeterministic
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraWarpDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraWarpVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraFollowStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraPositionDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionDeterministic());
var entity = prefab.Instantiate(scene, "WarpIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpIncremental
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraWarpIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WarpVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Warp 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraWarpVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraFollowCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraFollowShared` | 共享配置 | 64 | 状态记录 |
| `BkTraPositionIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WarpVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraWarpVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionIncremental());
var entity = prefab.Instantiate(scene, "WarpVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraWarpVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraWarpVerified
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraWarpVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowCompact`

**目标**：用「紧凑布局」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowCompact` | 紧凑布局 | 76 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkTraFollowFast` | 热路径优先 | 61 | 辅助输入 |
| `BkTraFollowDeterministic` | 确定性 | 82 | 状态记录 |
| `BkTraPositionVerified` | 强校验 | 115 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowCompact");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionVerified());
var entity = prefab.Instantiate(scene, "FollowCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowCompact
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
PackFlags=0
```

**预算合计**

- 主块 76 ticks + 辅助 61 + 82 + 115 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraFollowCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowFast`

**目标**：用「热路径优先」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowFast` | 热路径优先 | 61 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkTraFollowPooled` | 池化复用 | 81 | 辅助输入 |
| `BkTraFollowIncremental` | 增量更新 | 79 | 状态记录 |
| `BkTraRotationCompact` | 紧凑布局 | 76 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowFast");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCompact());
var entity = prefab.Instantiate(scene, "FollowFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowFast
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
InlineBudget=8
```

**预算合计**

- 主块 61 ticks + 辅助 81 + 79 + 76 = **297 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.782%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraFollowFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowPooled`

**目标**：用「池化复用」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowPooled` | 池化复用 | 81 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkTraFollowBatched` | 批处理 | 65 | 辅助输入 |
| `BkTraFollowVerified` | 强校验 | 115 | 状态记录 |
| `BkTraRotationFast` | 热路径优先 | 61 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowPooled");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationFast());
var entity = prefab.Instantiate(scene, "FollowPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowPooled
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PoolId=0
```

**预算合计**

- 主块 81 ticks + 辅助 65 + 115 + 61 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraFollowPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowBatched`

**目标**：用「批处理」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkTraFollowCached` | 缓存结果 | 85 | 辅助输入 |
| `BkTraPositionCompact` | 紧凑布局 | 76 | 状态记录 |
| `BkTraRotationPooled` | 池化复用 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowBatched");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationPooled());
var entity = prefab.Instantiate(scene, "FollowBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowBatched
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 85 + 76 + 81 = **307 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.842%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkTraFollowBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowCached`

**目标**：用「缓存结果」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowCached` | 缓存结果 | 85 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkTraFollowStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkTraPositionFast` | 热路径优先 | 61 | 状态记录 |
| `BkTraRotationBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowCached");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionFast());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationBatched());
var entity = prefab.Instantiate(scene, "FollowCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowCached
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 85 ticks + 辅助 95 + 61 + 65 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraFollowCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowStreamed`

**目标**：用「流式加载」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkTraFollowShared` | 共享配置 | 64 | 辅助输入 |
| `BkTraPositionPooled` | 池化复用 | 81 | 状态记录 |
| `BkTraRotationCached` | 缓存结果 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowStreamed");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionPooled());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationCached());
var entity = prefab.Instantiate(scene, "FollowStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowStreamed
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 64 + 81 + 85 = **325 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.95%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraFollowStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowShared`

**目标**：用「共享配置」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkTraFollowDeterministic` | 确定性 | 82 | 辅助输入 |
| `BkTraPositionBatched` | 批处理 | 65 | 状态记录 |
| `BkTraRotationStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowShared");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionBatched());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationStreamed());
var entity = prefab.Instantiate(scene, "FollowShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowShared
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 82 + 65 + 95 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraFollowShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowDeterministic`

**目标**：用「确定性」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowDeterministic` | 确定性 | 82 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkTraFollowIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkTraPositionCached` | 缓存结果 | 85 | 状态记录 |
| `BkTraRotationShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowDeterministic");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowDeterministic());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCached());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationShared());
var entity = prefab.Instantiate(scene, "FollowDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowDeterministic
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 82 ticks + 辅助 79 + 85 + 64 = **310 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.86%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkTraFollowDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowIncremental`

**目标**：用「增量更新」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkTraFollowVerified` | 强校验 | 115 | 辅助输入 |
| `BkTraPositionStreamed` | 流式加载 | 95 | 状态记录 |
| `BkTraRotationDeterministic` | 确定性 | 82 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowIncremental");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowIncremental());
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionStreamed());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationDeterministic());
var entity = prefab.Instantiate(scene, "FollowIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowIncremental
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 115 + 95 + 82 = **371 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.226%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkTraFollowIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FollowVerified`

**目标**：用「强校验」策略搭建 Transform 域的 Follow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkTraFollowVerified` | 强校验 | 115 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkTraPositionCompact` | 紧凑布局 | 76 | 辅助输入 |
| `BkTraPositionShared` | 共享配置 | 64 | 状态记录 |
| `BkTraRotationIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FollowVerified");
prefab.With(new YamaEngine.Bricks.Transform.BkTraFollowVerified());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
prefab.With(new YamaEngine.Bricks.Transform.BkTraPositionShared());
prefab.With(new YamaEngine.Bricks.Transform.BkTraRotationIncremental());
var entity = prefab.Instantiate(scene, "FollowVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraFollowVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkTraFollowVerified
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Checksum=0
```

**预算合计**

- 主块 115 ticks + 辅助 76 + 64 + 79 = **334 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.004%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkTraFollowVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Transform_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

