# 搭积木食谱 · Vfx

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

### 场景 `EmitterCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxEmitterFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxEmitterDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxParticleVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleVerified());
var entity = prefab.Instantiate(scene, "EmitterCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterCompact
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxEmitterCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxEmitterPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxEmitterIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxBurstCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCompact());
var entity = prefab.Instantiate(scene, "EmitterFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterFast
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxEmitterFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxEmitterBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxEmitterVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxBurstFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstFast());
var entity = prefab.Instantiate(scene, "EmitterPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterPooled
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxEmitterPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxEmitterCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxParticleCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxBurstPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstPooled());
var entity = prefab.Instantiate(scene, "EmitterBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterBatched
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxEmitterBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxEmitterStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxParticleFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxBurstBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstBatched());
var entity = prefab.Instantiate(scene, "EmitterCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterCached
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxEmitterCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxEmitterShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxParticlePooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxBurstCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticlePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCached());
var entity = prefab.Instantiate(scene, "EmitterStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterStreamed
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxEmitterStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxEmitterDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxParticleBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxBurstStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstStreamed());
var entity = prefab.Instantiate(scene, "EmitterShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxEmitterShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxEmitterIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxParticleCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxBurstShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstShared());
var entity = prefab.Instantiate(scene, "EmitterDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterDeterministic
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxEmitterDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxEmitterVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxParticleStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxBurstDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic());
var entity = prefab.Instantiate(scene, "EmitterIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterIncremental
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxEmitterIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EmitterVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Emitter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxEmitterVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxParticleCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxParticleShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxBurstIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EmitterVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstIncremental());
var entity = prefab.Instantiate(scene, "EmitterVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxEmitterVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxEmitterVerified
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxEmitterVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxParticleFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxParticleDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxBurstVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstVerified());
var entity = prefab.Instantiate(scene, "ParticleCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleCompact
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxParticleCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxParticlePooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxParticleIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxAttractorCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticlePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCompact());
var entity = prefab.Instantiate(scene, "ParticleFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleFast
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxParticleFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticlePooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticlePooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxParticleBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxParticleVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxAttractorFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticlePooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticlePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorFast());
var entity = prefab.Instantiate(scene, "ParticlePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticlePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticlePooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxParticlePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxParticleCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxBurstCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxAttractorPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorPooled());
var entity = prefab.Instantiate(scene, "ParticleBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleBatched
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxParticleBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxParticleStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxBurstFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxAttractorBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorBatched());
var entity = prefab.Instantiate(scene, "ParticleCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleCached
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxParticleCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxParticleShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxBurstPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxAttractorCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCached());
var entity = prefab.Instantiate(scene, "ParticleStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleStreamed
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxParticleStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxParticleDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxBurstBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxAttractorStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed());
var entity = prefab.Instantiate(scene, "ParticleShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleShared
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxParticleShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxParticleIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxBurstCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxAttractorShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorShared());
var entity = prefab.Instantiate(scene, "ParticleDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleDeterministic
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxParticleDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxParticleVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxBurstStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxAttractorDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic());
var entity = prefab.Instantiate(scene, "ParticleIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleIncremental
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxParticleIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ParticleVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Particle 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxParticleVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxBurstCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxBurstShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxAttractorIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ParticleVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental());
var entity = prefab.Instantiate(scene, "ParticleVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxParticleVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxParticleVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxParticleVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxBurstFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxBurstDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxAttractorVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorVerified());
var entity = prefab.Instantiate(scene, "BurstCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstCompact
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxBurstCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxBurstPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxBurstIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxNoiseCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCompact());
var entity = prefab.Instantiate(scene, "BurstFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstFast
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxBurstFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxBurstBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxBurstVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxNoiseFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseFast());
var entity = prefab.Instantiate(scene, "BurstPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstPooled
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxBurstPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxBurstCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxAttractorCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxNoisePooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoisePooled());
var entity = prefab.Instantiate(scene, "BurstBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxBurstBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxBurstStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxAttractorFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxNoiseBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseBatched());
var entity = prefab.Instantiate(scene, "BurstCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstCached
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxBurstCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxBurstShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxAttractorPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxNoiseCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCached());
var entity = prefab.Instantiate(scene, "BurstStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstStreamed
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxBurstStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxBurstDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxAttractorBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxNoiseStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed());
var entity = prefab.Instantiate(scene, "BurstShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstShared
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxBurstShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxBurstIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxAttractorCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxNoiseShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseShared());
var entity = prefab.Instantiate(scene, "BurstDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstDeterministic
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxBurstDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxBurstVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxAttractorStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxNoiseDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic());
var entity = prefab.Instantiate(scene, "BurstIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstIncremental
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxBurstIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BurstVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Burst 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxBurstVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxAttractorCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxAttractorShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxNoiseIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BurstVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxBurstVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental());
var entity = prefab.Instantiate(scene, "BurstVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxBurstVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxBurstVerified
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxBurstVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxAttractorFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxAttractorDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxNoiseVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseVerified());
var entity = prefab.Instantiate(scene, "AttractorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorCompact
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxAttractorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxAttractorPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxAttractorIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxForceCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCompact());
var entity = prefab.Instantiate(scene, "AttractorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorFast
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxAttractorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxAttractorBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxAttractorVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxForceFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceFast());
var entity = prefab.Instantiate(scene, "AttractorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorPooled
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxAttractorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxAttractorCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxNoiseCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxForcePooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForcePooled());
var entity = prefab.Instantiate(scene, "AttractorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorBatched
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxAttractorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxAttractorStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxNoiseFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxForceBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceBatched());
var entity = prefab.Instantiate(scene, "AttractorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorCached
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxAttractorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxAttractorShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxNoisePooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxForceCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoisePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCached());
var entity = prefab.Instantiate(scene, "AttractorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorStreamed
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxAttractorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxAttractorDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxNoiseBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxForceStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceStreamed());
var entity = prefab.Instantiate(scene, "AttractorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorShared
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxAttractorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxAttractorIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxNoiseCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxForceShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceShared());
var entity = prefab.Instantiate(scene, "AttractorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorDeterministic
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxAttractorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxAttractorVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxNoiseStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxForceDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceDeterministic());
var entity = prefab.Instantiate(scene, "AttractorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorIncremental
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxAttractorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttractorVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Attractor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxAttractorVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxNoiseCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxNoiseShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxForceIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttractorVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxAttractorVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceIncremental());
var entity = prefab.Instantiate(scene, "AttractorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxAttractorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxAttractorVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxAttractorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxNoiseFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxNoiseDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxForceVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceVerified());
var entity = prefab.Instantiate(scene, "NoiseCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseCompact
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxNoiseCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxNoisePooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxNoiseIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxribbonCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoisePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCompact());
var entity = prefab.Instantiate(scene, "NoiseFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseFast
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxNoiseFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoisePooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoisePooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxNoiseBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxNoiseVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxribbonFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoisePooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoisePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonFast());
var entity = prefab.Instantiate(scene, "NoisePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoisePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoisePooled
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxNoisePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxNoiseCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxForceCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxribbonPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonPooled());
var entity = prefab.Instantiate(scene, "NoiseBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseBatched
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxNoiseBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxNoiseStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxForceFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxribbonBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonBatched());
var entity = prefab.Instantiate(scene, "NoiseCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseCached
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxNoiseCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxNoiseShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxForcePooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxribbonCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForcePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCached());
var entity = prefab.Instantiate(scene, "NoiseStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseStreamed
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxNoiseStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxNoiseDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxForceBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxribbonStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonStreamed());
var entity = prefab.Instantiate(scene, "NoiseShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseShared
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxNoiseShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxNoiseIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxForceCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxribbonShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonShared());
var entity = prefab.Instantiate(scene, "NoiseDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxNoiseDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxNoiseVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxForceStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxribbonDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic());
var entity = prefab.Instantiate(scene, "NoiseIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseIncremental
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxNoiseIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NoiseVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Noise 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxNoiseVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxForceCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxForceShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxribbonIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NoiseVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxNoiseVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonIncremental());
var entity = prefab.Instantiate(scene, "NoiseVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxNoiseVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxNoiseVerified
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxNoiseVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxForceFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxForceDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxribbonVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonVerified());
var entity = prefab.Instantiate(scene, "ForceCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceCompact
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxForceCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxForcePooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxForceIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxRibbonCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForcePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCompact());
var entity = prefab.Instantiate(scene, "ForceFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxForceFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForcePooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForcePooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxForceBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxForceVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxRibbonFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForcePooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForcePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonFast());
var entity = prefab.Instantiate(scene, "ForcePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForcePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForcePooled
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxForcePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxForceCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxribbonCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxRibbonPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonPooled());
var entity = prefab.Instantiate(scene, "ForceBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxForceBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxForceStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxribbonFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxRibbonBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonBatched());
var entity = prefab.Instantiate(scene, "ForceCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceCached
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxForceCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxForceShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxribbonPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxRibbonCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCached());
var entity = prefab.Instantiate(scene, "ForceStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceStreamed
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxForceStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxForceDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxribbonBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxRibbonStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed());
var entity = prefab.Instantiate(scene, "ForceShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxForceShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxForceIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxribbonCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxRibbonShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonShared());
var entity = prefab.Instantiate(scene, "ForceDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxForceDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxForceVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxribbonStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxRibbonDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic());
var entity = prefab.Instantiate(scene, "ForceIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceIncremental
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxForceIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ForceVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Force 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxForceVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxribbonCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxribbonShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxRibbonIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ForceVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxForceVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental());
var entity = prefab.Instantiate(scene, "ForceVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxForceVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxForceVerified
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxForceVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxribbonFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxribbonDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxRibbonVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonVerified());
var entity = prefab.Instantiate(scene, "ribbonCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxribbonCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxribbonPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxribbonIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxTrailCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCompact());
var entity = prefab.Instantiate(scene, "ribbonFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonFast
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxribbonFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxribbonBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxribbonVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxTrailFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailFast());
var entity = prefab.Instantiate(scene, "ribbonPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonPooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxribbonPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxribbonCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxRibbonCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxTrailPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailPooled());
var entity = prefab.Instantiate(scene, "ribbonBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonBatched
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxribbonBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxribbonStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxRibbonFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxTrailBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailBatched());
var entity = prefab.Instantiate(scene, "ribbonCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonCached
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxribbonCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxribbonShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxRibbonPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxTrailCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCached());
var entity = prefab.Instantiate(scene, "ribbonStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonStreamed
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxribbonStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxribbonDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxRibbonBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxTrailStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailStreamed());
var entity = prefab.Instantiate(scene, "ribbonShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonShared
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxribbonShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxribbonIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxRibbonCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxTrailShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailShared());
var entity = prefab.Instantiate(scene, "ribbonDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxribbonDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxribbonVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxRibbonStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxTrailDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic());
var entity = prefab.Instantiate(scene, "ribbonIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonIncremental
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxribbonIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ribbonVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxribbonVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxRibbonCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxRibbonShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxTrailIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ribbonVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxribbonVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailIncremental());
var entity = prefab.Instantiate(scene, "ribbonVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxribbonVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxribbonVerified
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxribbonVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxRibbonFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxRibbonDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxTrailVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailVerified());
var entity = prefab.Instantiate(scene, "RibbonCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonCompact
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxRibbonCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxRibbonPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxRibbonIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxGlowCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCompact());
var entity = prefab.Instantiate(scene, "RibbonFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxRibbonFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxRibbonBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxRibbonVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxGlowFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowFast());
var entity = prefab.Instantiate(scene, "RibbonPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonPooled
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxRibbonPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxRibbonCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxTrailCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxGlowPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowPooled());
var entity = prefab.Instantiate(scene, "RibbonBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonBatched
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxRibbonBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxRibbonStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxTrailFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxGlowBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowBatched());
var entity = prefab.Instantiate(scene, "RibbonCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonCached
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxRibbonCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxRibbonShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxTrailPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxGlowCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCached());
var entity = prefab.Instantiate(scene, "RibbonStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonStreamed
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxRibbonStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxRibbonDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxTrailBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxGlowStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowStreamed());
var entity = prefab.Instantiate(scene, "RibbonShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonShared
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxRibbonShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxRibbonIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxTrailCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxGlowShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowShared());
var entity = prefab.Instantiate(scene, "RibbonDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonDeterministic
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxRibbonDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxRibbonVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxTrailStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxGlowDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic());
var entity = prefab.Instantiate(scene, "RibbonIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonIncremental
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxRibbonIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `RibbonVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Ribbon 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxRibbonVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxTrailCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxTrailShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxGlowIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("RibbonVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxRibbonVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowIncremental());
var entity = prefab.Instantiate(scene, "RibbonVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxRibbonVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxRibbonVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxRibbonVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxTrailFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxTrailDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxGlowVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowVerified());
var entity = prefab.Instantiate(scene, "TrailCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailCompact
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxTrailCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxTrailPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxTrailIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxShockwaveCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact());
var entity = prefab.Instantiate(scene, "TrailFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxTrailFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxTrailBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxTrailVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxShockwaveFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveFast());
var entity = prefab.Instantiate(scene, "TrailPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailPooled
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxTrailPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxTrailCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxGlowCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxShockwavePooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwavePooled());
var entity = prefab.Instantiate(scene, "TrailBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailBatched
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxTrailBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxTrailStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxGlowFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxShockwaveBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched());
var entity = prefab.Instantiate(scene, "TrailCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailCached
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxTrailCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxTrailShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxGlowPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxShockwaveCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCached());
var entity = prefab.Instantiate(scene, "TrailStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailStreamed
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxTrailStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxTrailDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxGlowBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxShockwaveStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed());
var entity = prefab.Instantiate(scene, "TrailShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailShared
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxTrailShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxTrailIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxGlowCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxShockwaveShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveShared());
var entity = prefab.Instantiate(scene, "TrailDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailDeterministic
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxTrailDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxTrailVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxGlowStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxShockwaveDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic());
var entity = prefab.Instantiate(scene, "TrailIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailIncremental
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxTrailIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxTrailVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxGlowCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxGlowShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxShockwaveIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxTrailVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental());
var entity = prefab.Instantiate(scene, "TrailVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxTrailVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxTrailVerified
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxTrailVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxGlowFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxGlowDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxShockwaveVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified());
var entity = prefab.Instantiate(scene, "GlowCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowCompact
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxGlowCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxGlowPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxGlowIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxDebrisCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCompact());
var entity = prefab.Instantiate(scene, "GlowFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowFast
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxGlowFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxGlowBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxGlowVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxDebrisFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisFast());
var entity = prefab.Instantiate(scene, "GlowPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowPooled
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxGlowPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxGlowCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxShockwaveCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxDebrisPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisPooled());
var entity = prefab.Instantiate(scene, "GlowBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxGlowBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxGlowStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxShockwaveFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxDebrisBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisBatched());
var entity = prefab.Instantiate(scene, "GlowCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowCached
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxGlowCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxGlowShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxShockwavePooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxDebrisCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwavePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCached());
var entity = prefab.Instantiate(scene, "GlowStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowStreamed
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxGlowStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxGlowDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxShockwaveBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxDebrisStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed());
var entity = prefab.Instantiate(scene, "GlowShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxGlowShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxGlowIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxShockwaveCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxDebrisShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisShared());
var entity = prefab.Instantiate(scene, "GlowDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowDeterministic
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxGlowDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxGlowVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxShockwaveStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxDebrisDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic());
var entity = prefab.Instantiate(scene, "GlowIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxGlowIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GlowVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Glow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxGlowVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxShockwaveCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxShockwaveShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxDebrisIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GlowVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxGlowVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental());
var entity = prefab.Instantiate(scene, "GlowVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxGlowVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxGlowVerified
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxGlowVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxShockwaveFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxShockwaveDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxDebrisVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisVerified());
var entity = prefab.Instantiate(scene, "ShockwaveCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveCompact
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxShockwaveCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxShockwavePooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxShockwaveIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxSplashCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwavePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCompact());
var entity = prefab.Instantiate(scene, "ShockwaveFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveFast
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxShockwaveFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwavePooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwavePooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxShockwaveBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxShockwaveVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxSplashFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwavePooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwavePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashFast());
var entity = prefab.Instantiate(scene, "ShockwavePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwavePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwavePooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxShockwavePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxShockwaveCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxDebrisCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxSplashPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashPooled());
var entity = prefab.Instantiate(scene, "ShockwaveBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxShockwaveBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxShockwaveStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxDebrisFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxSplashBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashBatched());
var entity = prefab.Instantiate(scene, "ShockwaveCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveCached
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxShockwaveCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxShockwaveShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxDebrisPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxSplashCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCached());
var entity = prefab.Instantiate(scene, "ShockwaveStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveStreamed
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxShockwaveStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxShockwaveDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxDebrisBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxSplashStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashStreamed());
var entity = prefab.Instantiate(scene, "ShockwaveShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxShockwaveShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxShockwaveIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxDebrisCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxSplashShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashShared());
var entity = prefab.Instantiate(scene, "ShockwaveDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxShockwaveDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxShockwaveVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxDebrisStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxSplashDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic());
var entity = prefab.Instantiate(scene, "ShockwaveIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveIncremental
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxShockwaveIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShockwaveVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Shockwave 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxShockwaveVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxDebrisCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxDebrisShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxSplashIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShockwaveVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashIncremental());
var entity = prefab.Instantiate(scene, "ShockwaveVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxShockwaveVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxShockwaveVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxDebrisFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxDebrisDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxSplashVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashVerified());
var entity = prefab.Instantiate(scene, "DebrisCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisCompact
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDebrisCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxDebrisPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxDebrisIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxSmokeCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCompact());
var entity = prefab.Instantiate(scene, "DebrisFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisFast
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDebrisFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxDebrisBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxDebrisVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxSmokeFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeFast());
var entity = prefab.Instantiate(scene, "DebrisPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisPooled
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDebrisPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxDebrisCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxSplashCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxSmokePooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokePooled());
var entity = prefab.Instantiate(scene, "DebrisBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisBatched
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxDebrisBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxDebrisStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxSplashFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxSmokeBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeBatched());
var entity = prefab.Instantiate(scene, "DebrisCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisCached
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDebrisCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxDebrisShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxSplashPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxSmokeCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCached());
var entity = prefab.Instantiate(scene, "DebrisStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisStreamed
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDebrisStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxDebrisDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxSplashBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxSmokeStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed());
var entity = prefab.Instantiate(scene, "DebrisShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisShared
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDebrisShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxDebrisIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxSplashCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxSmokeShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeShared());
var entity = prefab.Instantiate(scene, "DebrisDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDebrisDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxDebrisVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxSplashStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxSmokeDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic());
var entity = prefab.Instantiate(scene, "DebrisIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisIncremental
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxDebrisIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DebrisVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Debris 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDebrisVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxSplashCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxSplashShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxSmokeIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DebrisVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDebrisVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental());
var entity = prefab.Instantiate(scene, "DebrisVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDebrisVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDebrisVerified
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDebrisVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxSplashFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxSplashDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxSmokeVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeVerified());
var entity = prefab.Instantiate(scene, "SplashCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashCompact
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSplashCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxSplashPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxSplashIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxSparkCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCompact());
var entity = prefab.Instantiate(scene, "SplashFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashFast
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSplashFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxSplashBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxSplashVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxSparkFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkFast());
var entity = prefab.Instantiate(scene, "SplashPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashPooled
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSplashPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxSplashCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxSmokeCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxSparkPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkPooled());
var entity = prefab.Instantiate(scene, "SplashBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashBatched
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxSplashBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxSplashStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxSmokeFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxSparkBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkBatched());
var entity = prefab.Instantiate(scene, "SplashCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashCached
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSplashCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxSplashShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxSmokePooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxSparkCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCached());
var entity = prefab.Instantiate(scene, "SplashStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashStreamed
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSplashStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxSplashDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxSmokeBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxSparkStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkStreamed());
var entity = prefab.Instantiate(scene, "SplashShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSplashShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxSplashIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxSmokeCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxSparkShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkShared());
var entity = prefab.Instantiate(scene, "SplashDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashDeterministic
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSplashDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxSplashVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxSmokeStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxSparkDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic());
var entity = prefab.Instantiate(scene, "SplashIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashIncremental
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxSplashIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplashVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Splash 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSplashVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxSmokeCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxSmokeShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxSparkIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplashVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSplashVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkIncremental());
var entity = prefab.Instantiate(scene, "SplashVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSplashVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSplashVerified
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSplashVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxSmokeFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxSmokeDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxSparkVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkVerified());
var entity = prefab.Instantiate(scene, "SmokeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeCompact
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSmokeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxSmokePooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxSmokeIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxDissolveCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCompact());
var entity = prefab.Instantiate(scene, "SmokeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeFast
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSmokeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokePooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokePooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxSmokeBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxSmokeVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxDissolveFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokePooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveFast());
var entity = prefab.Instantiate(scene, "SmokePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokePooled
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSmokePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxSmokeCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxSparkCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxDissolvePooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolvePooled());
var entity = prefab.Instantiate(scene, "SmokeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxSmokeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxSmokeStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxSparkFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxDissolveBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveBatched());
var entity = prefab.Instantiate(scene, "SmokeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeCached
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSmokeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxSmokeShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxSparkPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxDissolveCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCached());
var entity = prefab.Instantiate(scene, "SmokeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeStreamed
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSmokeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxSmokeDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxSparkBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxDissolveStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed());
var entity = prefab.Instantiate(scene, "SmokeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeShared
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSmokeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxSmokeIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxSparkCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxDissolveShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveShared());
var entity = prefab.Instantiate(scene, "SmokeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSmokeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxSmokeVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxSparkStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxDissolveDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic());
var entity = prefab.Instantiate(scene, "SmokeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeIncremental
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxSmokeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SmokeVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Smoke 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSmokeVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxSparkCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxSparkShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxDissolveIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SmokeVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSmokeVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental());
var entity = prefab.Instantiate(scene, "SmokeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSmokeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSmokeVerified
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSmokeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxSparkFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxSparkDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxDissolveVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveVerified());
var entity = prefab.Instantiate(scene, "SparkCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkCompact
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSparkCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxSparkPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxSparkIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxDistortionCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCompact());
var entity = prefab.Instantiate(scene, "SparkFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkFast
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSparkFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxSparkBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxSparkVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxDistortionFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionFast());
var entity = prefab.Instantiate(scene, "SparkPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkPooled
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSparkPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxSparkCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxDissolveCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxDistortionPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionPooled());
var entity = prefab.Instantiate(scene, "SparkBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkBatched
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxSparkBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxSparkStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxDissolveFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxDistortionBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionBatched());
var entity = prefab.Instantiate(scene, "SparkCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkCached
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSparkCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxSparkShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxDissolvePooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxDistortionCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolvePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCached());
var entity = prefab.Instantiate(scene, "SparkStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkStreamed
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSparkStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxSparkDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxDissolveBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxDistortionStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed());
var entity = prefab.Instantiate(scene, "SparkShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSparkShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxSparkIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxDissolveCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxDistortionShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionShared());
var entity = prefab.Instantiate(scene, "SparkDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkDeterministic
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxSparkDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxSparkVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxDissolveStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxDistortionDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic());
var entity = prefab.Instantiate(scene, "SparkIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxSparkIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SparkVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Spark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxSparkVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxDissolveCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxDissolveShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxDistortionIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SparkVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxSparkVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental());
var entity = prefab.Instantiate(scene, "SparkVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxSparkVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxSparkVerified
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxSparkVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxDissolveFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxDissolveDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxDistortionVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionVerified());
var entity = prefab.Instantiate(scene, "DissolveCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDissolveCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxDissolvePooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxDissolveIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxLightCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolvePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCompact());
var entity = prefab.Instantiate(scene, "DissolveFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDissolveFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolvePooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolvePooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxDissolveBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxDissolveVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxLightFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolvePooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolvePooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightFast());
var entity = prefab.Instantiate(scene, "DissolvePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolvePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolvePooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDissolvePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxDissolveCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxDistortionCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxLightPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightPooled());
var entity = prefab.Instantiate(scene, "DissolveBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxDissolveBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxDissolveStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxDistortionFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxLightBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightBatched());
var entity = prefab.Instantiate(scene, "DissolveCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveCached
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDissolveCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxDissolveShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxDistortionPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxLightCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCached());
var entity = prefab.Instantiate(scene, "DissolveStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveStreamed
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDissolveStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxDissolveDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxDistortionBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxLightStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightStreamed());
var entity = prefab.Instantiate(scene, "DissolveShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveShared
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDissolveShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxDissolveIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxDistortionCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxLightShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightShared());
var entity = prefab.Instantiate(scene, "DissolveDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDissolveDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxDissolveVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxDistortionStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxLightDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightDeterministic());
var entity = prefab.Instantiate(scene, "DissolveIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveIncremental
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxDissolveIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DissolveVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Dissolve 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDissolveVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxDistortionCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxDistortionShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxLightIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DissolveVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDissolveVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightIncremental());
var entity = prefab.Instantiate(scene, "DissolveVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDissolveVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDissolveVerified
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDissolveVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxDistortionFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxDistortionDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxLightVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightVerified());
var entity = prefab.Instantiate(scene, "DistortionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionCompact
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDistortionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxDistortionPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxDistortionIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxDecalCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCompact());
var entity = prefab.Instantiate(scene, "DistortionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionFast
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDistortionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxDistortionBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxDistortionVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxDecalFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalFast());
var entity = prefab.Instantiate(scene, "DistortionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionPooled
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDistortionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxDistortionCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxLightCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxDecalPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalPooled());
var entity = prefab.Instantiate(scene, "DistortionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxDistortionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxDistortionStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxLightFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxDecalBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalBatched());
var entity = prefab.Instantiate(scene, "DistortionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionCached
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDistortionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxDistortionShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxLightPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxDecalCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCached());
var entity = prefab.Instantiate(scene, "DistortionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionStreamed
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDistortionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxDistortionDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxLightBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxDecalStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalStreamed());
var entity = prefab.Instantiate(scene, "DistortionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDistortionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxDistortionIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxLightCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxDecalShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalShared());
var entity = prefab.Instantiate(scene, "DistortionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionDeterministic
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDistortionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxDistortionVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxLightStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxDecalDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic());
var entity = prefab.Instantiate(scene, "DistortionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionIncremental
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxDistortionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DistortionVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Distortion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDistortionVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxLightCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxLightShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxDecalIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DistortionVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDistortionVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalIncremental());
var entity = prefab.Instantiate(scene, "DistortionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDistortionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDistortionVerified
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDistortionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxLightFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxLightDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxDecalVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalVerified());
var entity = prefab.Instantiate(scene, "LightCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxLightCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxLightPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxLightIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxFieldCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCompact());
var entity = prefab.Instantiate(scene, "LightFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightFast
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxLightFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxLightBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxLightVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxFieldFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldFast());
var entity = prefab.Instantiate(scene, "LightPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightPooled
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxLightPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxLightCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxDecalCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxFieldPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldPooled());
var entity = prefab.Instantiate(scene, "LightBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightBatched
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxLightBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxLightStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxDecalFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxFieldBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldBatched());
var entity = prefab.Instantiate(scene, "LightCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightCached
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxLightCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxLightShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxDecalPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxFieldCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCached());
var entity = prefab.Instantiate(scene, "LightStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightStreamed
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxLightStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxLightDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxDecalBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxFieldStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldStreamed());
var entity = prefab.Instantiate(scene, "LightShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightShared
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxLightShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxLightIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxDecalCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxFieldShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldShared());
var entity = prefab.Instantiate(scene, "LightDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxLightDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxLightVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxDecalStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxFieldDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic());
var entity = prefab.Instantiate(scene, "LightIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxLightIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Light 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxLightVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxDecalCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxDecalShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxFieldIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxLightVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldIncremental());
var entity = prefab.Instantiate(scene, "LightVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxLightVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxLightVerified
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxLightVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxDecalFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxDecalDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxFieldVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldVerified());
var entity = prefab.Instantiate(scene, "DecalCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalCompact
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDecalCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxDecalPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxDecalIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxEmitterCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact());
var entity = prefab.Instantiate(scene, "DecalFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalFast
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDecalFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxDecalBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxDecalVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxEmitterFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterFast());
var entity = prefab.Instantiate(scene, "DecalPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalPooled
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDecalPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxDecalCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxFieldCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxEmitterPooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterPooled());
var entity = prefab.Instantiate(scene, "DecalBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalBatched
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxDecalBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxDecalStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxFieldFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxEmitterBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterBatched());
var entity = prefab.Instantiate(scene, "DecalCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalCached
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDecalCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxDecalShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxFieldPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxEmitterCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCached());
var entity = prefab.Instantiate(scene, "DecalStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalStreamed
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDecalStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxDecalDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxFieldBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxEmitterStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed());
var entity = prefab.Instantiate(scene, "DecalShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalShared
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDecalShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxDecalIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxFieldCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxEmitterShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterShared());
var entity = prefab.Instantiate(scene, "DecalDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalDeterministic
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxDecalDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxDecalVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxFieldStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxEmitterDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic());
var entity = prefab.Instantiate(scene, "DecalIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxDecalIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxDecalVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxFieldCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxFieldShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxEmitterIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxDecalVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental());
var entity = prefab.Instantiate(scene, "DecalVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxDecalVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxDecalVerified
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxDecalVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldCompact`

**目标**：用「紧凑布局」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldCompact` | 紧凑布局 | 70 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkVfxFieldFast` | 热路径优先 | 64 | 辅助输入 |
| `BkVfxFieldDeterministic` | 确定性 | 88 | 状态记录 |
| `BkVfxEmitterVerified` | 强校验 | 111 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldCompact");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterVerified());
var entity = prefab.Instantiate(scene, "FieldCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 70 ticks + 辅助 64 + 88 + 111 = **333 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.998%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxFieldCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldFast`

**目标**：用「热路径优先」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldFast` | 热路径优先 | 64 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkVfxFieldPooled` | 池化复用 | 87 | 辅助输入 |
| `BkVfxFieldIncremental` | 增量更新 | 85 | 状态记录 |
| `BkVfxParticleCompact` | 紧凑布局 | 70 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldFast");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCompact());
var entity = prefab.Instantiate(scene, "FieldFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldFast
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 64 ticks + 辅助 87 + 85 + 70 = **306 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.836%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxFieldFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldPooled`

**目标**：用「池化复用」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldPooled` | 池化复用 | 87 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkVfxFieldBatched` | 批处理 | 77 | 辅助输入 |
| `BkVfxFieldVerified` | 强校验 | 111 | 状态记录 |
| `BkVfxParticleFast` | 热路径优先 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldPooled");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleFast());
var entity = prefab.Instantiate(scene, "FieldPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldPooled
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
PoolId=0
```

**预算合计**

- 主块 87 ticks + 辅助 77 + 111 + 64 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxFieldPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldBatched`

**目标**：用「批处理」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldBatched` | 批处理 | 77 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkVfxFieldCached` | 缓存结果 | 96 | 辅助输入 |
| `BkVfxEmitterCompact` | 紧凑布局 | 70 | 状态记录 |
| `BkVfxParticlePooled` | 池化复用 | 87 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldBatched");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticlePooled());
var entity = prefab.Instantiate(scene, "FieldBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 77 ticks + 辅助 96 + 70 + 87 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkVfxFieldBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldCached`

**目标**：用「缓存结果」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldCached` | 缓存结果 | 96 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkVfxFieldStreamed` | 流式加载 | 95 | 辅助输入 |
| `BkVfxEmitterFast` | 热路径优先 | 64 | 状态记录 |
| `BkVfxParticleBatched` | 批处理 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldCached");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterFast());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleBatched());
var entity = prefab.Instantiate(scene, "FieldCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldCached
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 96 ticks + 辅助 95 + 64 + 77 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxFieldCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldStreamed`

**目标**：用「流式加载」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldStreamed` | 流式加载 | 95 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkVfxFieldShared` | 共享配置 | 66 | 辅助输入 |
| `BkVfxEmitterPooled` | 池化复用 | 87 | 状态记录 |
| `BkVfxParticleCached` | 缓存结果 | 96 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldStreamed");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterPooled());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleCached());
var entity = prefab.Instantiate(scene, "FieldStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldStreamed
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
ChunkBytes=4096
```

**预算合计**

- 主块 95 ticks + 辅助 66 + 87 + 96 = **344 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.064%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxFieldStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldShared`

**目标**：用「共享配置」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldShared` | 共享配置 | 66 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkVfxFieldDeterministic` | 确定性 | 88 | 辅助输入 |
| `BkVfxEmitterBatched` | 批处理 | 77 | 状态记录 |
| `BkVfxParticleStreamed` | 流式加载 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldShared");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterBatched());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleStreamed());
var entity = prefab.Instantiate(scene, "FieldShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

**预算合计**

- 主块 66 ticks + 辅助 88 + 77 + 95 = **326 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.956%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxFieldShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldDeterministic`

**目标**：用「确定性」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldDeterministic` | 确定性 | 88 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkVfxFieldIncremental` | 增量更新 | 85 | 辅助输入 |
| `BkVfxEmitterCached` | 缓存结果 | 96 | 状态记录 |
| `BkVfxParticleShared` | 共享配置 | 66 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldDeterministic");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCached());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleShared());
var entity = prefab.Instantiate(scene, "FieldDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldDeterministic
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
StepIndex=0
```

**预算合计**

- 主块 88 ticks + 辅助 85 + 96 + 66 = **335 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.01%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkVfxFieldDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldIncremental`

**目标**：用「增量更新」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldIncremental` | 增量更新 | 85 | 主功能块：只处理变更集，避免全量遍历 |
| `BkVfxFieldVerified` | 强校验 | 111 | 辅助输入 |
| `BkVfxEmitterStreamed` | 流式加载 | 95 | 状态记录 |
| `BkVfxParticleDeterministic` | 确定性 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldIncremental");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldIncremental());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic());
var entity = prefab.Instantiate(scene, "FieldIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldIncremental
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
DirtyMask=0
```

**预算合计**

- 主块 85 ticks + 辅助 111 + 95 + 88 = **379 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.274%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkVfxFieldIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FieldVerified`

**目标**：用「强校验」策略搭建 Vfx 域的 Field 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkVfxFieldVerified` | 强校验 | 111 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkVfxEmitterCompact` | 紧凑布局 | 70 | 辅助输入 |
| `BkVfxEmitterShared` | 共享配置 | 66 | 状态记录 |
| `BkVfxParticleIncremental` | 增量更新 | 85 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FieldVerified");
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxFieldVerified());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxEmitterShared());
prefab.With(new YamaEngine.Bricks.Vfx.BkVfxParticleIncremental());
var entity = prefab.Instantiate(scene, "FieldVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Vfx.BkVfxFieldVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkVfxFieldVerified
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Checksum=0
```

**预算合计**

- 主块 111 ticks + 辅助 70 + 66 + 85 = **332 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.992%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkVfxFieldVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Vfx_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

