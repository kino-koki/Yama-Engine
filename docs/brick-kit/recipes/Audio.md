# 搭积木食谱 · Audio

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

### 场景 `SourceCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudSourceFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudSourceDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudListenerVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerVerified());
var entity = prefab.Instantiate(scene, "SourceCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceCompact
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSourceCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudSourcePooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudSourceIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudMixerCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourcePooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCompact());
var entity = prefab.Instantiate(scene, "SourceFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceFast
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSourceFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourcePooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourcePooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudSourceBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudSourceVerified` | 强校验 | 116 | 状态记录 |
| `BkAudMixerFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourcePooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourcePooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerFast());
var entity = prefab.Instantiate(scene, "SourcePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourcePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourcePooled
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSourcePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudSourceCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudListenerCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudMixerPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerPooled());
var entity = prefab.Instantiate(scene, "SourceBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceBatched
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudSourceBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudSourceStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudListenerFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudMixerBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerBatched());
var entity = prefab.Instantiate(scene, "SourceCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceCached
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSourceCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudSourceShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudListenerPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudMixerCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCached());
var entity = prefab.Instantiate(scene, "SourceStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceStreamed
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSourceStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudSourceDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudListenerBatched` | 批处理 | 65 | 状态记录 |
| `BkAudMixerStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerStreamed());
var entity = prefab.Instantiate(scene, "SourceShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSourceShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudSourceIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudListenerCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudMixerShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerShared());
var entity = prefab.Instantiate(scene, "SourceDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceDeterministic
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSourceDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudSourceVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudListenerStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudMixerDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerDeterministic());
var entity = prefab.Instantiate(scene, "SourceIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceIncremental
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudSourceIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SourceVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Source 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSourceVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudListenerCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudListenerShared` | 共享配置 | 67 | 状态记录 |
| `BkAudMixerIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SourceVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerIncremental());
var entity = prefab.Instantiate(scene, "SourceVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSourceVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSourceVerified
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSourceVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudListenerFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudListenerDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudMixerVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerVerified());
var entity = prefab.Instantiate(scene, "ListenerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerCompact
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudListenerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudListenerPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudListenerIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudBusCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCompact());
var entity = prefab.Instantiate(scene, "ListenerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerFast
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudListenerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudListenerBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudListenerVerified` | 强校验 | 116 | 状态记录 |
| `BkAudBusFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusFast());
var entity = prefab.Instantiate(scene, "ListenerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerPooled
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudListenerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudListenerCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudMixerCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudBusPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusPooled());
var entity = prefab.Instantiate(scene, "ListenerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerBatched
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudListenerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudListenerStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudMixerFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudBusBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusBatched());
var entity = prefab.Instantiate(scene, "ListenerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerCached
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudListenerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudListenerShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudMixerPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudBusCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCached());
var entity = prefab.Instantiate(scene, "ListenerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerStreamed
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudListenerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudListenerDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudMixerBatched` | 批处理 | 65 | 状态记录 |
| `BkAudBusStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusStreamed());
var entity = prefab.Instantiate(scene, "ListenerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerShared
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudListenerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudListenerIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudMixerCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudBusShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusShared());
var entity = prefab.Instantiate(scene, "ListenerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerDeterministic
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudListenerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudListenerVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudMixerStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudBusDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusDeterministic());
var entity = prefab.Instantiate(scene, "ListenerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudListenerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ListenerVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Listener 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudListenerVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudMixerCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudMixerShared` | 共享配置 | 67 | 状态记录 |
| `BkAudBusIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ListenerVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusIncremental());
var entity = prefab.Instantiate(scene, "ListenerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudListenerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudListenerVerified
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudListenerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudMixerFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudMixerDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudBusVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusVerified());
var entity = prefab.Instantiate(scene, "MixerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerCompact
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudMixerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudMixerPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudMixerIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudFilterCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCompact());
var entity = prefab.Instantiate(scene, "MixerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerFast
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudMixerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudMixerBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudMixerVerified` | 强校验 | 116 | 状态记录 |
| `BkAudFilterFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterFast());
var entity = prefab.Instantiate(scene, "MixerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerPooled
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudMixerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudMixerCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudBusCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudFilterPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterPooled());
var entity = prefab.Instantiate(scene, "MixerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerBatched
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudMixerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudMixerStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudBusFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudFilterBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterBatched());
var entity = prefab.Instantiate(scene, "MixerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerCached
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudMixerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudMixerShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudBusPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudFilterCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCached());
var entity = prefab.Instantiate(scene, "MixerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudMixerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudMixerDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudBusBatched` | 批处理 | 65 | 状态记录 |
| `BkAudFilterStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterStreamed());
var entity = prefab.Instantiate(scene, "MixerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudMixerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudMixerIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudBusCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudFilterShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterShared());
var entity = prefab.Instantiate(scene, "MixerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerDeterministic
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudMixerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudMixerVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudBusStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudFilterDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterDeterministic());
var entity = prefab.Instantiate(scene, "MixerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerIncremental
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudMixerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MixerVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Mixer 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudMixerVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudBusCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudBusShared` | 共享配置 | 67 | 状态记录 |
| `BkAudFilterIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MixerVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudMixerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterIncremental());
var entity = prefab.Instantiate(scene, "MixerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudMixerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudMixerVerified
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudMixerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudBusFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudBusDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudFilterVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterVerified());
var entity = prefab.Instantiate(scene, "BusCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusCompact
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudBusCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudBusPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudBusIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudReverbCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCompact());
var entity = prefab.Instantiate(scene, "BusFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusFast
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudBusFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudBusBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudBusVerified` | 强校验 | 116 | 状态记录 |
| `BkAudReverbFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbFast());
var entity = prefab.Instantiate(scene, "BusPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusPooled
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudBusPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudBusCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudFilterCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudReverbPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbPooled());
var entity = prefab.Instantiate(scene, "BusBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusBatched
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudBusBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudBusStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudFilterFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudReverbBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbBatched());
var entity = prefab.Instantiate(scene, "BusCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusCached
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudBusCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudBusShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudFilterPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudReverbCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCached());
var entity = prefab.Instantiate(scene, "BusStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusStreamed
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudBusStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudBusDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudFilterBatched` | 批处理 | 65 | 状态记录 |
| `BkAudReverbStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbStreamed());
var entity = prefab.Instantiate(scene, "BusShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusShared
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudBusShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudBusIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudFilterCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudReverbShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbShared());
var entity = prefab.Instantiate(scene, "BusDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudBusDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudBusVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudFilterStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudReverbDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbDeterministic());
var entity = prefab.Instantiate(scene, "BusIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusIncremental
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudBusIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BusVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Bus 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudBusVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudFilterCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudFilterShared` | 共享配置 | 67 | 状态记录 |
| `BkAudReverbIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BusVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudBusVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbIncremental());
var entity = prefab.Instantiate(scene, "BusVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudBusVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudBusVerified
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudBusVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudFilterFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudFilterDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudReverbVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbVerified());
var entity = prefab.Instantiate(scene, "FilterCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterCompact
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudFilterCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudFilterPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudFilterIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudEchoCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCompact());
var entity = prefab.Instantiate(scene, "FilterFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterFast
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudFilterFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudFilterBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudFilterVerified` | 强校验 | 116 | 状态记录 |
| `BkAudEchoFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoFast());
var entity = prefab.Instantiate(scene, "FilterPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudFilterPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudFilterCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudReverbCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudEchoPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoPooled());
var entity = prefab.Instantiate(scene, "FilterBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterBatched
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudFilterBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudFilterStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudReverbFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudEchoBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoBatched());
var entity = prefab.Instantiate(scene, "FilterCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterCached
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudFilterCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudFilterShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudReverbPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudEchoCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCached());
var entity = prefab.Instantiate(scene, "FilterStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudFilterStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudFilterDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudReverbBatched` | 批处理 | 65 | 状态记录 |
| `BkAudEchoStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoStreamed());
var entity = prefab.Instantiate(scene, "FilterShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterShared
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudFilterShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudFilterIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudReverbCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudEchoShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoShared());
var entity = prefab.Instantiate(scene, "FilterDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterDeterministic
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudFilterDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudFilterVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudReverbStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudEchoDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoDeterministic());
var entity = prefab.Instantiate(scene, "FilterIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudFilterIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FilterVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Filter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudFilterVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudReverbCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudReverbShared` | 共享配置 | 67 | 状态记录 |
| `BkAudEchoIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FilterVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudFilterVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoIncremental());
var entity = prefab.Instantiate(scene, "FilterVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudFilterVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudFilterVerified
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudFilterVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudReverbFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudReverbDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudEchoVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoVerified());
var entity = prefab.Instantiate(scene, "ReverbCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbCompact
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudReverbCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudReverbPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudReverbIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudCompressorCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCompact());
var entity = prefab.Instantiate(scene, "ReverbFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbFast
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudReverbFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudReverbBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudReverbVerified` | 强校验 | 116 | 状态记录 |
| `BkAudCompressorFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorFast());
var entity = prefab.Instantiate(scene, "ReverbPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbPooled
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudReverbPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudReverbCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudEchoCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudCompressorPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorPooled());
var entity = prefab.Instantiate(scene, "ReverbBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbBatched
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudReverbBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudReverbStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudEchoFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudCompressorBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorBatched());
var entity = prefab.Instantiate(scene, "ReverbCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudReverbCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudReverbShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudEchoPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudCompressorCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCached());
var entity = prefab.Instantiate(scene, "ReverbStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbStreamed
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudReverbStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudReverbDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudEchoBatched` | 批处理 | 65 | 状态记录 |
| `BkAudCompressorStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorStreamed());
var entity = prefab.Instantiate(scene, "ReverbShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbShared
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudReverbShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudReverbIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudEchoCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudCompressorShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorShared());
var entity = prefab.Instantiate(scene, "ReverbDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudReverbDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudReverbVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudEchoStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudCompressorDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorDeterministic());
var entity = prefab.Instantiate(scene, "ReverbIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudReverbIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReverbVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Reverb 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudReverbVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudEchoCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudEchoShared` | 共享配置 | 67 | 状态记录 |
| `BkAudCompressorIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReverbVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudReverbVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorIncremental());
var entity = prefab.Instantiate(scene, "ReverbVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudReverbVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudReverbVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudReverbVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudEchoFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudEchoDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudCompressorVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorVerified());
var entity = prefab.Instantiate(scene, "EchoCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoCompact
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudEchoCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudEchoPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudEchoIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudLimiterCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCompact());
var entity = prefab.Instantiate(scene, "EchoFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoFast
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudEchoFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudEchoBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudEchoVerified` | 强校验 | 116 | 状态记录 |
| `BkAudLimiterFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterFast());
var entity = prefab.Instantiate(scene, "EchoPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoPooled
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudEchoPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudEchoCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudCompressorCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudLimiterPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterPooled());
var entity = prefab.Instantiate(scene, "EchoBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoBatched
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudEchoBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudEchoStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudCompressorFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudLimiterBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterBatched());
var entity = prefab.Instantiate(scene, "EchoCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudEchoCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudEchoShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudCompressorPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudLimiterCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCached());
var entity = prefab.Instantiate(scene, "EchoStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoStreamed
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudEchoStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudEchoDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudCompressorBatched` | 批处理 | 65 | 状态记录 |
| `BkAudLimiterStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterStreamed());
var entity = prefab.Instantiate(scene, "EchoShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudEchoShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudEchoIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudCompressorCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudLimiterShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterShared());
var entity = prefab.Instantiate(scene, "EchoDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoDeterministic
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudEchoDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudEchoVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudCompressorStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudLimiterDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterDeterministic());
var entity = prefab.Instantiate(scene, "EchoIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudEchoIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `EchoVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Echo 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudEchoVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudCompressorCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudCompressorShared` | 共享配置 | 67 | 状态记录 |
| `BkAudLimiterIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("EchoVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudEchoVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterIncremental());
var entity = prefab.Instantiate(scene, "EchoVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudEchoVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudEchoVerified
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudEchoVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudCompressorFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudCompressorDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudLimiterVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterVerified());
var entity = prefab.Instantiate(scene, "CompressorCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorCompact
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudCompressorCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudCompressorPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudCompressorIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudSpatialCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCompact());
var entity = prefab.Instantiate(scene, "CompressorFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorFast
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudCompressorFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudCompressorBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudCompressorVerified` | 强校验 | 116 | 状态记录 |
| `BkAudSpatialFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialFast());
var entity = prefab.Instantiate(scene, "CompressorPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorPooled
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudCompressorPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudCompressorCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudLimiterCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudSpatialPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialPooled());
var entity = prefab.Instantiate(scene, "CompressorBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorBatched
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudCompressorBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudCompressorStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudLimiterFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudSpatialBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialBatched());
var entity = prefab.Instantiate(scene, "CompressorCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorCached
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudCompressorCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudCompressorShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudLimiterPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudSpatialCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCached());
var entity = prefab.Instantiate(scene, "CompressorStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorStreamed
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudCompressorStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudCompressorDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudLimiterBatched` | 批处理 | 65 | 状态记录 |
| `BkAudSpatialStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialStreamed());
var entity = prefab.Instantiate(scene, "CompressorShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudCompressorShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudCompressorIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudLimiterCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudSpatialShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialShared());
var entity = prefab.Instantiate(scene, "CompressorDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorDeterministic
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudCompressorDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudCompressorVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudLimiterStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudSpatialDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialDeterministic());
var entity = prefab.Instantiate(scene, "CompressorIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudCompressorIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CompressorVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Compressor 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudCompressorVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudLimiterCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudLimiterShared` | 共享配置 | 67 | 状态记录 |
| `BkAudSpatialIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CompressorVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudCompressorVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialIncremental());
var entity = prefab.Instantiate(scene, "CompressorVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudCompressorVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudCompressorVerified
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudCompressorVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudLimiterFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudLimiterDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudSpatialVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialVerified());
var entity = prefab.Instantiate(scene, "LimiterCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterCompact
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudLimiterCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudLimiterPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudLimiterIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudOcclusionCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCompact());
var entity = prefab.Instantiate(scene, "LimiterFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterFast
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudLimiterFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudLimiterBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudLimiterVerified` | 强校验 | 116 | 状态记录 |
| `BkAudOcclusionFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionFast());
var entity = prefab.Instantiate(scene, "LimiterPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterPooled
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudLimiterPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudLimiterCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudSpatialCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudOcclusionPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionPooled());
var entity = prefab.Instantiate(scene, "LimiterBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterBatched
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudLimiterBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudLimiterStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudSpatialFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudOcclusionBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionBatched());
var entity = prefab.Instantiate(scene, "LimiterCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudLimiterCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudLimiterShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudSpatialPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudOcclusionCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCached());
var entity = prefab.Instantiate(scene, "LimiterStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudLimiterStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudLimiterDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudSpatialBatched` | 批处理 | 65 | 状态记录 |
| `BkAudOcclusionStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionStreamed());
var entity = prefab.Instantiate(scene, "LimiterShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterShared
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudLimiterShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudLimiterIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudSpatialCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudOcclusionShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionShared());
var entity = prefab.Instantiate(scene, "LimiterDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterDeterministic
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudLimiterDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudLimiterVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudSpatialStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudOcclusionDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic());
var entity = prefab.Instantiate(scene, "LimiterIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterIncremental
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudLimiterIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LimiterVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Limiter 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudLimiterVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudSpatialCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudSpatialShared` | 共享配置 | 67 | 状态记录 |
| `BkAudOcclusionIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LimiterVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudLimiterVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionIncremental());
var entity = prefab.Instantiate(scene, "LimiterVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudLimiterVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudLimiterVerified
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudLimiterVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudSpatialFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudSpatialDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudOcclusionVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionVerified());
var entity = prefab.Instantiate(scene, "SpatialCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialCompact
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSpatialCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudSpatialPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudSpatialIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudDopplerCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCompact());
var entity = prefab.Instantiate(scene, "SpatialFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialFast
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSpatialFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudSpatialBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudSpatialVerified` | 强校验 | 116 | 状态记录 |
| `BkAudDopplerFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerFast());
var entity = prefab.Instantiate(scene, "SpatialPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialPooled
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSpatialPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudSpatialCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudOcclusionCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudDopplerPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerPooled());
var entity = prefab.Instantiate(scene, "SpatialBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialBatched
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudSpatialBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudSpatialStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudOcclusionFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudDopplerBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerBatched());
var entity = prefab.Instantiate(scene, "SpatialCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialCached
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSpatialCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudSpatialShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudOcclusionPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudDopplerCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCached());
var entity = prefab.Instantiate(scene, "SpatialStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSpatialStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudSpatialDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudOcclusionBatched` | 批处理 | 65 | 状态记录 |
| `BkAudDopplerStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerStreamed());
var entity = prefab.Instantiate(scene, "SpatialShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialShared
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSpatialShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudSpatialIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudOcclusionCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudDopplerShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerShared());
var entity = prefab.Instantiate(scene, "SpatialDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialDeterministic
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSpatialDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudSpatialVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudOcclusionStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudDopplerDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerDeterministic());
var entity = prefab.Instantiate(scene, "SpatialIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialIncremental
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudSpatialIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpatialVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Spatial 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSpatialVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudOcclusionCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudOcclusionShared` | 共享配置 | 67 | 状态记录 |
| `BkAudDopplerIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpatialVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSpatialVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerIncremental());
var entity = prefab.Instantiate(scene, "SpatialVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSpatialVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSpatialVerified
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSpatialVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudOcclusionFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudOcclusionDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudDopplerVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerVerified());
var entity = prefab.Instantiate(scene, "OcclusionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionCompact
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudOcclusionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudOcclusionPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudOcclusionIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudAttenuationCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCompact());
var entity = prefab.Instantiate(scene, "OcclusionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionFast
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudOcclusionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudOcclusionBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudOcclusionVerified` | 强校验 | 116 | 状态记录 |
| `BkAudAttenuationFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationFast());
var entity = prefab.Instantiate(scene, "OcclusionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudOcclusionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudOcclusionCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudDopplerCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudAttenuationPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationPooled());
var entity = prefab.Instantiate(scene, "OcclusionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionBatched
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudOcclusionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudOcclusionStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudDopplerFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudAttenuationBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationBatched());
var entity = prefab.Instantiate(scene, "OcclusionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionCached
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudOcclusionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudOcclusionShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudDopplerPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudAttenuationCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCached());
var entity = prefab.Instantiate(scene, "OcclusionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionStreamed
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudOcclusionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudOcclusionDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudDopplerBatched` | 批处理 | 65 | 状态记录 |
| `BkAudAttenuationStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationStreamed());
var entity = prefab.Instantiate(scene, "OcclusionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionShared
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudOcclusionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudOcclusionIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudDopplerCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudAttenuationShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationShared());
var entity = prefab.Instantiate(scene, "OcclusionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionDeterministic
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudOcclusionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudOcclusionVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudDopplerStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudAttenuationDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic());
var entity = prefab.Instantiate(scene, "OcclusionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionIncremental
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudOcclusionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudOcclusionVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudDopplerCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudDopplerShared` | 共享配置 | 67 | 状态记录 |
| `BkAudAttenuationIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudOcclusionVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationIncremental());
var entity = prefab.Instantiate(scene, "OcclusionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudOcclusionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudOcclusionVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudOcclusionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudDopplerFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudDopplerDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudAttenuationVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationVerified());
var entity = prefab.Instantiate(scene, "DopplerCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerCompact
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudDopplerCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudDopplerPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudDopplerIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudStreamCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCompact());
var entity = prefab.Instantiate(scene, "DopplerFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerFast
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudDopplerFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudDopplerBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudDopplerVerified` | 强校验 | 116 | 状态记录 |
| `BkAudStreamFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamFast());
var entity = prefab.Instantiate(scene, "DopplerPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerPooled
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudDopplerPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudDopplerCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudAttenuationCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudStreamPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamPooled());
var entity = prefab.Instantiate(scene, "DopplerBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerBatched
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudDopplerBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudDopplerStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudAttenuationFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudStreamBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamBatched());
var entity = prefab.Instantiate(scene, "DopplerCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerCached
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudDopplerCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudDopplerShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudAttenuationPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudStreamCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCached());
var entity = prefab.Instantiate(scene, "DopplerStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerStreamed
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudDopplerStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudDopplerDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudAttenuationBatched` | 批处理 | 65 | 状态记录 |
| `BkAudStreamStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamStreamed());
var entity = prefab.Instantiate(scene, "DopplerShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerShared
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudDopplerShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudDopplerIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudAttenuationCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudStreamShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamShared());
var entity = prefab.Instantiate(scene, "DopplerDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerDeterministic
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudDopplerDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudDopplerVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudAttenuationStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudStreamDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamDeterministic());
var entity = prefab.Instantiate(scene, "DopplerIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerIncremental
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudDopplerIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DopplerVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Doppler 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudDopplerVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudAttenuationCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudAttenuationShared` | 共享配置 | 67 | 状态记录 |
| `BkAudStreamIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DopplerVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudDopplerVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamIncremental());
var entity = prefab.Instantiate(scene, "DopplerVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudDopplerVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudDopplerVerified
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudDopplerVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudAttenuationFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudAttenuationDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudStreamVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamVerified());
var entity = prefab.Instantiate(scene, "AttenuationCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationCompact
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudAttenuationCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudAttenuationPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudAttenuationIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudClipCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCompact());
var entity = prefab.Instantiate(scene, "AttenuationFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationFast
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudAttenuationFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudAttenuationBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudAttenuationVerified` | 强校验 | 116 | 状态记录 |
| `BkAudClipFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipFast());
var entity = prefab.Instantiate(scene, "AttenuationPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationPooled
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudAttenuationPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudAttenuationCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudStreamCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudClipPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipPooled());
var entity = prefab.Instantiate(scene, "AttenuationBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationBatched
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudAttenuationBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudAttenuationStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudStreamFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudClipBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipBatched());
var entity = prefab.Instantiate(scene, "AttenuationCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationCached
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudAttenuationCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudAttenuationShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudStreamPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudClipCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCached());
var entity = prefab.Instantiate(scene, "AttenuationStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationStreamed
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudAttenuationStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudAttenuationDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudStreamBatched` | 批处理 | 65 | 状态记录 |
| `BkAudClipStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipStreamed());
var entity = prefab.Instantiate(scene, "AttenuationShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudAttenuationShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudAttenuationIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudStreamCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudClipShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipShared());
var entity = prefab.Instantiate(scene, "AttenuationDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationDeterministic
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudAttenuationDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudAttenuationVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudStreamStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudClipDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipDeterministic());
var entity = prefab.Instantiate(scene, "AttenuationIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudAttenuationIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `AttenuationVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Attenuation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudAttenuationVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudStreamCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudStreamShared` | 共享配置 | 67 | 状态记录 |
| `BkAudClipIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("AttenuationVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudAttenuationVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipIncremental());
var entity = prefab.Instantiate(scene, "AttenuationVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudAttenuationVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudAttenuationVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudAttenuationVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudStreamFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudStreamDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudClipVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipVerified());
var entity = prefab.Instantiate(scene, "StreamCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamCompact
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudStreamCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudStreamPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudStreamIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudVoiceCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCompact());
var entity = prefab.Instantiate(scene, "StreamFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamFast
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudStreamFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudStreamBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudStreamVerified` | 强校验 | 116 | 状态记录 |
| `BkAudVoiceFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceFast());
var entity = prefab.Instantiate(scene, "StreamPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamPooled
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudStreamPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudStreamCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudClipCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudVoicePooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoicePooled());
var entity = prefab.Instantiate(scene, "StreamBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamBatched
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudStreamBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudStreamStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudClipFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudVoiceBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceBatched());
var entity = prefab.Instantiate(scene, "StreamCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamCached
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudStreamCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudStreamShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudClipPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudVoiceCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCached());
var entity = prefab.Instantiate(scene, "StreamStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamStreamed
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudStreamStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudStreamDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudClipBatched` | 批处理 | 65 | 状态记录 |
| `BkAudVoiceStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceStreamed());
var entity = prefab.Instantiate(scene, "StreamShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudStreamShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudStreamIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudClipCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudVoiceShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceShared());
var entity = prefab.Instantiate(scene, "StreamDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamDeterministic
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudStreamDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudStreamVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudClipStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudVoiceDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceDeterministic());
var entity = prefab.Instantiate(scene, "StreamIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamIncremental
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudStreamIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Stream 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudStreamVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudClipCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudClipShared` | 共享配置 | 67 | 状态记录 |
| `BkAudVoiceIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudStreamVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceIncremental());
var entity = prefab.Instantiate(scene, "StreamVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudStreamVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudStreamVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudStreamVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudClipFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudClipDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudVoiceVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceVerified());
var entity = prefab.Instantiate(scene, "ClipCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipCompact
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudClipCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudClipPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudClipIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudGroupCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCompact());
var entity = prefab.Instantiate(scene, "ClipFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipFast
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudClipFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudClipBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudClipVerified` | 强校验 | 116 | 状态记录 |
| `BkAudGroupFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupFast());
var entity = prefab.Instantiate(scene, "ClipPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipPooled
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudClipPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudClipCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudVoiceCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudGroupPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupPooled());
var entity = prefab.Instantiate(scene, "ClipBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipBatched
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudClipBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudClipStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudVoiceFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudGroupBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupBatched());
var entity = prefab.Instantiate(scene, "ClipCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudClipCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudClipShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudVoicePooled` | 池化复用 | 80 | 状态记录 |
| `BkAudGroupCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoicePooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCached());
var entity = prefab.Instantiate(scene, "ClipStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipStreamed
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudClipStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudClipDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudVoiceBatched` | 批处理 | 65 | 状态记录 |
| `BkAudGroupStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupStreamed());
var entity = prefab.Instantiate(scene, "ClipShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipShared
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudClipShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudClipIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudVoiceCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudGroupShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupShared());
var entity = prefab.Instantiate(scene, "ClipDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudClipDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudClipVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudVoiceStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudGroupDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupDeterministic());
var entity = prefab.Instantiate(scene, "ClipIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipIncremental
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudClipIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ClipVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Clip 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudClipVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudVoiceCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudVoiceShared` | 共享配置 | 67 | 状态记录 |
| `BkAudGroupIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ClipVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudClipVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupIncremental());
var entity = prefab.Instantiate(scene, "ClipVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudClipVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudClipVerified
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudClipVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudVoiceFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudVoiceDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudGroupVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupVerified());
var entity = prefab.Instantiate(scene, "VoiceCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceCompact
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudVoiceCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudVoicePooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudVoiceIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudSnapshotCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoicePooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCompact());
var entity = prefab.Instantiate(scene, "VoiceFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceFast
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudVoiceFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoicePooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoicePooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudVoiceBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudVoiceVerified` | 强校验 | 116 | 状态记录 |
| `BkAudSnapshotFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoicePooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoicePooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotFast());
var entity = prefab.Instantiate(scene, "VoicePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoicePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoicePooled
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudVoicePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudVoiceCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudGroupCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudSnapshotPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotPooled());
var entity = prefab.Instantiate(scene, "VoiceBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceBatched
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudVoiceBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudVoiceStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudGroupFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudSnapshotBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotBatched());
var entity = prefab.Instantiate(scene, "VoiceCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceCached
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudVoiceCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudVoiceShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudGroupPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudSnapshotCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCached());
var entity = prefab.Instantiate(scene, "VoiceStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceStreamed
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudVoiceStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudVoiceDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudGroupBatched` | 批处理 | 65 | 状态记录 |
| `BkAudSnapshotStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotStreamed());
var entity = prefab.Instantiate(scene, "VoiceShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudVoiceShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudVoiceIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudGroupCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudSnapshotShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotShared());
var entity = prefab.Instantiate(scene, "VoiceDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudVoiceDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudVoiceVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudGroupStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudSnapshotDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic());
var entity = prefab.Instantiate(scene, "VoiceIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceIncremental
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudVoiceIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `VoiceVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Voice 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudVoiceVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudGroupCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudGroupShared` | 共享配置 | 67 | 状态记录 |
| `BkAudSnapshotIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("VoiceVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudVoiceVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotIncremental());
var entity = prefab.Instantiate(scene, "VoiceVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudVoiceVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudVoiceVerified
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudVoiceVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudGroupFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudGroupDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudSnapshotVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotVerified());
var entity = prefab.Instantiate(scene, "GroupCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupCompact
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudGroupCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudGroupPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudGroupIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudPanningCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCompact());
var entity = prefab.Instantiate(scene, "GroupFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupFast
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGroupFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudGroupBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudGroupVerified` | 强校验 | 116 | 状态记录 |
| `BkAudPanningFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningFast());
var entity = prefab.Instantiate(scene, "GroupPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupPooled
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGroupPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudGroupCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudSnapshotCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudPanningPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningPooled());
var entity = prefab.Instantiate(scene, "GroupBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupBatched
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudGroupBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudGroupStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudSnapshotFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudPanningBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningBatched());
var entity = prefab.Instantiate(scene, "GroupCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupCached
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudGroupCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudGroupShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudSnapshotPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudPanningCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCached());
var entity = prefab.Instantiate(scene, "GroupStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupStreamed
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGroupStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudGroupDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudSnapshotBatched` | 批处理 | 65 | 状态记录 |
| `BkAudPanningStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningStreamed());
var entity = prefab.Instantiate(scene, "GroupShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGroupShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudGroupIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudSnapshotCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudPanningShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningShared());
var entity = prefab.Instantiate(scene, "GroupDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupDeterministic
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudGroupDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudGroupVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudSnapshotStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudPanningDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningDeterministic());
var entity = prefab.Instantiate(scene, "GroupIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupIncremental
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudGroupIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GroupVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Group 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGroupVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudSnapshotCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudSnapshotShared` | 共享配置 | 67 | 状态记录 |
| `BkAudPanningIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GroupVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGroupVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningIncremental());
var entity = prefab.Instantiate(scene, "GroupVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGroupVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGroupVerified
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGroupVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudSnapshotFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudSnapshotDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudPanningVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningVerified());
var entity = prefab.Instantiate(scene, "SnapshotCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotCompact
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSnapshotCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudSnapshotPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudSnapshotIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudGainCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCompact());
var entity = prefab.Instantiate(scene, "SnapshotFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotFast
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSnapshotFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudSnapshotBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudSnapshotVerified` | 强校验 | 116 | 状态记录 |
| `BkAudGainFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainFast());
var entity = prefab.Instantiate(scene, "SnapshotPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSnapshotPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudSnapshotCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudPanningCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudGainPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainPooled());
var entity = prefab.Instantiate(scene, "SnapshotBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotBatched
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudSnapshotBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudSnapshotStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudPanningFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudGainBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainBatched());
var entity = prefab.Instantiate(scene, "SnapshotCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotCached
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSnapshotCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudSnapshotShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudPanningPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudGainCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCached());
var entity = prefab.Instantiate(scene, "SnapshotStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotStreamed
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSnapshotStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudSnapshotDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudPanningBatched` | 批处理 | 65 | 状态记录 |
| `BkAudGainStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainStreamed());
var entity = prefab.Instantiate(scene, "SnapshotShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotShared
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSnapshotShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudSnapshotIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudPanningCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudGainShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainShared());
var entity = prefab.Instantiate(scene, "SnapshotDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotDeterministic
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudSnapshotDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudSnapshotVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudPanningStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudGainDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainDeterministic());
var entity = prefab.Instantiate(scene, "SnapshotIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudSnapshotIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SnapshotVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Snapshot 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudSnapshotVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudPanningCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudPanningShared` | 共享配置 | 67 | 状态记录 |
| `BkAudGainIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SnapshotVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudSnapshotVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainIncremental());
var entity = prefab.Instantiate(scene, "SnapshotVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudSnapshotVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudSnapshotVerified
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudSnapshotVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudPanningFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudPanningDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudGainVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainVerified());
var entity = prefab.Instantiate(scene, "PanningCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningCompact
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudPanningCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudPanningPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudPanningIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudSourceCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCompact());
var entity = prefab.Instantiate(scene, "PanningFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningFast
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudPanningFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudPanningBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudPanningVerified` | 强校验 | 116 | 状态记录 |
| `BkAudSourceFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceFast());
var entity = prefab.Instantiate(scene, "PanningPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudPanningPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudPanningCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudGainCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudSourcePooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourcePooled());
var entity = prefab.Instantiate(scene, "PanningBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningBatched
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudPanningBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudPanningStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudGainFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudSourceBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceBatched());
var entity = prefab.Instantiate(scene, "PanningCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningCached
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudPanningCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudPanningShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudGainPooled` | 池化复用 | 80 | 状态记录 |
| `BkAudSourceCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCached());
var entity = prefab.Instantiate(scene, "PanningStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningStreamed
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudPanningStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudPanningDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudGainBatched` | 批处理 | 65 | 状态记录 |
| `BkAudSourceStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceStreamed());
var entity = prefab.Instantiate(scene, "PanningShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningShared
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudPanningShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudPanningIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudGainCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudSourceShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceShared());
var entity = prefab.Instantiate(scene, "PanningDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningDeterministic
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudPanningDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudPanningVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudGainStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudSourceDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceDeterministic());
var entity = prefab.Instantiate(scene, "PanningIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningIncremental
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudPanningIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PanningVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Panning 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudPanningVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudGainCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudGainShared` | 共享配置 | 67 | 状态记录 |
| `BkAudSourceIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PanningVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudPanningVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceIncremental());
var entity = prefab.Instantiate(scene, "PanningVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudPanningVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudPanningVerified
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudPanningVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainCompact`

**目标**：用「紧凑布局」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainCompact` | 紧凑布局 | 80 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkAudGainFast` | 热路径优先 | 63 | 辅助输入 |
| `BkAudGainDeterministic` | 确定性 | 90 | 状态记录 |
| `BkAudSourceVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainCompact");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceVerified());
var entity = prefab.Instantiate(scene, "GainCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainCompact
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PackFlags=0
```

**预算合计**

- 主块 80 ticks + 辅助 63 + 90 + 116 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudGainCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainFast`

**目标**：用「热路径优先」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainFast` | 热路径优先 | 63 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkAudGainPooled` | 池化复用 | 80 | 辅助输入 |
| `BkAudGainIncremental` | 增量更新 | 79 | 状态记录 |
| `BkAudListenerCompact` | 紧凑布局 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainFast");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCompact());
var entity = prefab.Instantiate(scene, "GainFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainFast
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
InlineBudget=8
```

**预算合计**

- 主块 63 ticks + 辅助 80 + 79 + 80 = **302 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.812%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGainFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainPooled`

**目标**：用「池化复用」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainPooled` | 池化复用 | 80 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkAudGainBatched` | 批处理 | 65 | 辅助输入 |
| `BkAudGainVerified` | 强校验 | 116 | 状态记录 |
| `BkAudListenerFast` | 热路径优先 | 63 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainPooled");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainPooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerFast());
var entity = prefab.Instantiate(scene, "GainPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainPooled
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PoolId=0
```

**预算合计**

- 主块 80 ticks + 辅助 65 + 116 + 63 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGainPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainBatched`

**目标**：用「批处理」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainBatched` | 批处理 | 65 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkAudGainCached` | 缓存结果 | 88 | 辅助输入 |
| `BkAudSourceCompact` | 紧凑布局 | 80 | 状态记录 |
| `BkAudListenerPooled` | 池化复用 | 80 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainBatched");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerPooled());
var entity = prefab.Instantiate(scene, "GainBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainBatched
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
BatchSize=64
```

**预算合计**

- 主块 65 ticks + 辅助 88 + 80 + 80 = **313 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.878%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkAudGainBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainCached`

**目标**：用「缓存结果」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainCached` | 缓存结果 | 88 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkAudGainStreamed` | 流式加载 | 106 | 辅助输入 |
| `BkAudSourceFast` | 热路径优先 | 63 | 状态记录 |
| `BkAudListenerBatched` | 批处理 | 65 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainCached");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceFast());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerBatched());
var entity = prefab.Instantiate(scene, "GainCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainCached
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
CacheVersion=0
```

**预算合计**

- 主块 88 ticks + 辅助 106 + 63 + 65 = **322 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.932%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudGainCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainStreamed`

**目标**：用「流式加载」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainStreamed` | 流式加载 | 106 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkAudGainShared` | 共享配置 | 67 | 辅助输入 |
| `BkAudSourcePooled` | 池化复用 | 80 | 状态记录 |
| `BkAudListenerCached` | 缓存结果 | 88 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainStreamed");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourcePooled());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerCached());
var entity = prefab.Instantiate(scene, "GainStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainStreamed
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
ChunkBytes=4096
```

**预算合计**

- 主块 106 ticks + 辅助 67 + 80 + 88 = **341 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.046%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGainStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainShared`

**目标**：用「共享配置」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainShared` | 共享配置 | 67 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkAudGainDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkAudSourceBatched` | 批处理 | 65 | 状态记录 |
| `BkAudListenerStreamed` | 流式加载 | 106 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainShared");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceBatched());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerStreamed());
var entity = prefab.Instantiate(scene, "GainShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainShared
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
RefCount=1
```

**预算合计**

- 主块 67 ticks + 辅助 90 + 65 + 106 = **328 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.968%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGainShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainDeterministic`

**目标**：用「确定性」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkAudGainIncremental` | 增量更新 | 79 | 辅助输入 |
| `BkAudSourceCached` | 缓存结果 | 88 | 状态记录 |
| `BkAudListenerShared` | 共享配置 | 67 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainDeterministic");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainDeterministic());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCached());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerShared());
var entity = prefab.Instantiate(scene, "GainDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainDeterministic
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 79 + 88 + 67 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkAudGainDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainIncremental`

**目标**：用「增量更新」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainIncremental` | 增量更新 | 79 | 主功能块：只处理变更集，避免全量遍历 |
| `BkAudGainVerified` | 强校验 | 116 | 辅助输入 |
| `BkAudSourceStreamed` | 流式加载 | 106 | 状态记录 |
| `BkAudListenerDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainIncremental");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainIncremental());
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceStreamed());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerDeterministic());
var entity = prefab.Instantiate(scene, "GainIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

**预算合计**

- 主块 79 ticks + 辅助 116 + 106 + 90 = **391 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.346%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkAudGainIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `GainVerified`

**目标**：用「强校验」策略搭建 Audio 域的 Gain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkAudGainVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkAudSourceCompact` | 紧凑布局 | 80 | 辅助输入 |
| `BkAudSourceShared` | 共享配置 | 67 | 状态记录 |
| `BkAudListenerIncremental` | 增量更新 | 79 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("GainVerified");
prefab.With(new YamaEngine.Bricks.Audio.BkAudGainVerified());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceCompact());
prefab.With(new YamaEngine.Bricks.Audio.BkAudSourceShared());
prefab.With(new YamaEngine.Bricks.Audio.BkAudListenerIncremental());
var entity = prefab.Instantiate(scene, "GainVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Audio.BkAudGainVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkAudGainVerified
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 80 + 67 + 79 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkAudGainVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Audio_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

