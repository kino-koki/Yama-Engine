# 搭积木食谱 · World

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

### 场景 `ChunkCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorChunkFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorChunkDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorTileVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkFast());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTileVerified());
var entity = prefab.Instantiate(scene, "ChunkCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkCompact
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorChunkCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkFast`

**目标**：用「热路径优先」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorChunkPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorChunkIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorBiomeCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkFast");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkFast());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCompact());
var entity = prefab.Instantiate(scene, "ChunkFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkFast
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorChunkFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkPooled`

**目标**：用「池化复用」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorChunkBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorChunkVerified` | 强校验 | 116 | 状态记录 |
| `BkWorBiomeFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeFast());
var entity = prefab.Instantiate(scene, "ChunkPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkPooled
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorChunkPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkBatched`

**目标**：用「批处理」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorChunkCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorTileCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorBiomePooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTileCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomePooled());
var entity = prefab.Instantiate(scene, "ChunkBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkBatched
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorChunkBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkCached`

**目标**：用「缓存结果」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorChunkStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorTileFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorBiomeBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkCached");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCached());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTileFast());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeBatched());
var entity = prefab.Instantiate(scene, "ChunkCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkCached
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorChunkCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorChunkShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorTilePooled` | 池化复用 | 84 | 状态记录 |
| `BkWorBiomeCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTilePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCached());
var entity = prefab.Instantiate(scene, "ChunkStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkStreamed
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorChunkStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkShared`

**目标**：用「共享配置」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorChunkDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorTileBatched` | 批处理 | 64 | 状态记录 |
| `BkWorBiomeStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkShared");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkShared());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTileBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeStreamed());
var entity = prefab.Instantiate(scene, "ChunkShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkShared
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorChunkShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorChunkIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorTileCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorBiomeShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTileCached());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeShared());
var entity = prefab.Instantiate(scene, "ChunkDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkDeterministic
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorChunkDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorChunkVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorTileStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorBiomeDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTileStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeDeterministic());
var entity = prefab.Instantiate(scene, "ChunkIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkIncremental
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorChunkIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ChunkVerified`

**目标**：用「强校验」策略搭建 World 域的 Chunk 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorChunkVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorTileCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorTileShared` | 共享配置 | 69 | 状态记录 |
| `BkWorBiomeIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ChunkVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorChunkVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTileCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTileShared());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeIncremental());
var entity = prefab.Instantiate(scene, "ChunkVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorChunkVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorChunkVerified
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorChunkVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorTileFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorTileDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorBiomeVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorTileCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTileFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTileDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeVerified());
var entity = prefab.Instantiate(scene, "TileCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileCompact
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTileCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileFast`

**目标**：用「热路径优先」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorTilePooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorTileIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorWeatherCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileFast");
prefab.With(new YamaEngine.Bricks.World.BkWorTileFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTilePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTileIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCompact());
var entity = prefab.Instantiate(scene, "TileFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileFast
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTileFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TilePooled`

**目标**：用「池化复用」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTilePooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorTileBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorTileVerified` | 强校验 | 116 | 状态记录 |
| `BkWorWeatherFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TilePooled");
prefab.With(new YamaEngine.Bricks.World.BkWorTilePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTileBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTileVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherFast());
var entity = prefab.Instantiate(scene, "TilePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTilePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTilePooled
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTilePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileBatched`

**目标**：用「批处理」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorTileCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorBiomeCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorWeatherPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorTileBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTileCached());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherPooled());
var entity = prefab.Instantiate(scene, "TileBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorTileBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileCached`

**目标**：用「缓存结果」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorTileStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorBiomeFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorWeatherBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileCached");
prefab.With(new YamaEngine.Bricks.World.BkWorTileCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTileStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeFast());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherBatched());
var entity = prefab.Instantiate(scene, "TileCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileCached
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTileCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorTileShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorBiomePooled` | 池化复用 | 84 | 状态记录 |
| `BkWorWeatherCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorTileStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTileShared());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCached());
var entity = prefab.Instantiate(scene, "TileStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTileStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileShared`

**目标**：用「共享配置」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorTileDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorBiomeBatched` | 批处理 | 64 | 状态记录 |
| `BkWorWeatherStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileShared");
prefab.With(new YamaEngine.Bricks.World.BkWorTileShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTileDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherStreamed());
var entity = prefab.Instantiate(scene, "TileShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileShared
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTileShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorTileIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorBiomeCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorWeatherShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorTileDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTileIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCached());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherShared());
var entity = prefab.Instantiate(scene, "TileDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileDeterministic
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTileDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorTileVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorBiomeStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorWeatherDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorTileIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTileVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherDeterministic());
var entity = prefab.Instantiate(scene, "TileIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorTileIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TileVerified`

**目标**：用「强校验」策略搭建 World 域的 Tile 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTileVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorBiomeCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorBiomeShared` | 共享配置 | 69 | 状态记录 |
| `BkWorWeatherIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TileVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorTileVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeShared());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherIncremental());
var entity = prefab.Instantiate(scene, "TileVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTileVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTileVerified
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTileVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorBiomeFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorBiomeDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorWeatherVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeFast());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherVerified());
var entity = prefab.Instantiate(scene, "BiomeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeCompact
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorBiomeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeFast`

**目标**：用「热路径优先」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorBiomePooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorBiomeIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorTimeOfDayCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeFast");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeFast());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCompact());
var entity = prefab.Instantiate(scene, "BiomeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeFast
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBiomeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomePooled`

**目标**：用「池化复用」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomePooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorBiomeBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorBiomeVerified` | 强校验 | 116 | 状态记录 |
| `BkWorTimeOfDayFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomePooled");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayFast());
var entity = prefab.Instantiate(scene, "BiomePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomePooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBiomePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeBatched`

**目标**：用「批处理」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorBiomeCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorWeatherCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorTimeOfDayPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCached());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayPooled());
var entity = prefab.Instantiate(scene, "BiomeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeBatched
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorBiomeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeCached`

**目标**：用「缓存结果」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorBiomeStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorWeatherFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorTimeOfDayBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeCached");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeCached());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayBatched());
var entity = prefab.Instantiate(scene, "BiomeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeCached
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorBiomeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorBiomeShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorWeatherPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorTimeOfDayCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeShared());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCached());
var entity = prefab.Instantiate(scene, "BiomeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBiomeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeShared`

**目标**：用「共享配置」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorBiomeDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorWeatherBatched` | 批处理 | 64 | 状态记录 |
| `BkWorTimeOfDayStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeShared");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeShared());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayStreamed());
var entity = prefab.Instantiate(scene, "BiomeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeShared
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBiomeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorBiomeIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorWeatherCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorTimeOfDayShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayShared());
var entity = prefab.Instantiate(scene, "BiomeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeDeterministic
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorBiomeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorBiomeVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorWeatherStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorTimeOfDayDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic());
var entity = prefab.Instantiate(scene, "BiomeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeIncremental
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorBiomeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BiomeVerified`

**目标**：用「强校验」策略搭建 World 域的 Biome 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBiomeVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorWeatherCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorWeatherShared` | 共享配置 | 69 | 状态记录 |
| `BkWorTimeOfDayIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BiomeVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorBiomeVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayIncremental());
var entity = prefab.Instantiate(scene, "BiomeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBiomeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBiomeVerified
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBiomeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorWeatherFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorWeatherDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorTimeOfDayVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherFast());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayVerified());
var entity = prefab.Instantiate(scene, "WeatherCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorWeatherCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherFast`

**目标**：用「热路径优先」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorWeatherPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorWeatherIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorTerrainCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherFast");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherFast());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCompact());
var entity = prefab.Instantiate(scene, "WeatherFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWeatherFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherPooled`

**目标**：用「池化复用」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorWeatherBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorWeatherVerified` | 强校验 | 116 | 状态记录 |
| `BkWorTerrainFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainFast());
var entity = prefab.Instantiate(scene, "WeatherPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherPooled
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWeatherPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherBatched`

**目标**：用「批处理」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorWeatherCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorTimeOfDayCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorTerrainPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainPooled());
var entity = prefab.Instantiate(scene, "WeatherBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherBatched
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorWeatherBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherCached`

**目标**：用「缓存结果」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorWeatherStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorTimeOfDayFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorTerrainBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherCached");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherCached());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainBatched());
var entity = prefab.Instantiate(scene, "WeatherCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherCached
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorWeatherCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorWeatherShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorTimeOfDayPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorTerrainCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCached());
var entity = prefab.Instantiate(scene, "WeatherStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherStreamed
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWeatherStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherShared`

**目标**：用「共享配置」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorWeatherDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorTimeOfDayBatched` | 批处理 | 64 | 状态记录 |
| `BkWorTerrainStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherShared");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherShared());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainStreamed());
var entity = prefab.Instantiate(scene, "WeatherShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherShared
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWeatherShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorWeatherIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorTimeOfDayCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorTerrainShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainShared());
var entity = prefab.Instantiate(scene, "WeatherDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherDeterministic
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorWeatherDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorWeatherVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorTimeOfDayStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorTerrainDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainDeterministic());
var entity = prefab.Instantiate(scene, "WeatherIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherIncremental
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorWeatherIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WeatherVerified`

**目标**：用「强校验」策略搭建 World 域的 Weather 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWeatherVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorTimeOfDayCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorTimeOfDayShared` | 共享配置 | 69 | 状态记录 |
| `BkWorTerrainIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WeatherVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorWeatherVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainIncremental());
var entity = prefab.Instantiate(scene, "WeatherVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWeatherVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWeatherVerified
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWeatherVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorTimeOfDayFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorTimeOfDayDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorTerrainVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainVerified());
var entity = prefab.Instantiate(scene, "TimeOfDayCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayCompact
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTimeOfDayCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayFast`

**目标**：用「热路径优先」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorTimeOfDayPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorTimeOfDayIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorFoliageCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayFast");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCompact());
var entity = prefab.Instantiate(scene, "TimeOfDayFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayFast
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTimeOfDayFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayPooled`

**目标**：用「池化复用」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorTimeOfDayBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorTimeOfDayVerified` | 强校验 | 116 | 状态记录 |
| `BkWorFoliageFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageFast());
var entity = prefab.Instantiate(scene, "TimeOfDayPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayPooled
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTimeOfDayPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayBatched`

**目标**：用「批处理」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorTimeOfDayCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorTerrainCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorFoliagePooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliagePooled());
var entity = prefab.Instantiate(scene, "TimeOfDayBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayBatched
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorTimeOfDayBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayCached`

**目标**：用「缓存结果」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorTimeOfDayStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorTerrainFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorFoliageBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayCached");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainFast());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageBatched());
var entity = prefab.Instantiate(scene, "TimeOfDayCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTimeOfDayCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayStreamed`

**目标**：用「流式加载」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorTimeOfDayShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorTerrainPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorFoliageCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCached());
var entity = prefab.Instantiate(scene, "TimeOfDayStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayStreamed
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTimeOfDayStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayShared`

**目标**：用「共享配置」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorTimeOfDayDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorTerrainBatched` | 批处理 | 64 | 状态记录 |
| `BkWorFoliageStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayShared");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageStreamed());
var entity = prefab.Instantiate(scene, "TimeOfDayShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayShared
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTimeOfDayShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayDeterministic`

**目标**：用「确定性」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorTimeOfDayIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorTerrainCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorFoliageShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCached());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageShared());
var entity = prefab.Instantiate(scene, "TimeOfDayDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayDeterministic
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTimeOfDayDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayIncremental`

**目标**：用「增量更新」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorTimeOfDayVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorTerrainStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorFoliageDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageDeterministic());
var entity = prefab.Instantiate(scene, "TimeOfDayIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayIncremental
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorTimeOfDayIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TimeOfDayVerified`

**目标**：用「强校验」策略搭建 World 域的 TimeOfDay 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTimeOfDayVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorTerrainCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorTerrainShared` | 共享配置 | 69 | 状态记录 |
| `BkWorFoliageIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TimeOfDayVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorTimeOfDayVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainShared());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageIncremental());
var entity = prefab.Instantiate(scene, "TimeOfDayVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTimeOfDayVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTimeOfDayVerified
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTimeOfDayVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorTerrainFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorTerrainDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorFoliageVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageVerified());
var entity = prefab.Instantiate(scene, "TerrainCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainCompact
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTerrainCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainFast`

**目标**：用「热路径优先」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorTerrainPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorTerrainIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorWaterCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainFast");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCompact());
var entity = prefab.Instantiate(scene, "TerrainFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTerrainFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainPooled`

**目标**：用「池化复用」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorTerrainBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorTerrainVerified` | 强校验 | 116 | 状态记录 |
| `BkWorWaterFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterFast());
var entity = prefab.Instantiate(scene, "TerrainPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainPooled
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTerrainPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainBatched`

**目标**：用「批处理」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorTerrainCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorFoliageCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorWaterPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCached());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterPooled());
var entity = prefab.Instantiate(scene, "TerrainBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainBatched
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorTerrainBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainCached`

**目标**：用「缓存结果」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorTerrainStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorFoliageFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorWaterBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainCached");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageFast());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterBatched());
var entity = prefab.Instantiate(scene, "TerrainCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainCached
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTerrainCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorTerrainShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorFoliagePooled` | 池化复用 | 84 | 状态记录 |
| `BkWorWaterCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainShared());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliagePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCached());
var entity = prefab.Instantiate(scene, "TerrainStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainStreamed
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTerrainStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainShared`

**目标**：用「共享配置」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorTerrainDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorFoliageBatched` | 批处理 | 64 | 状态记录 |
| `BkWorWaterStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainShared");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterStreamed());
var entity = prefab.Instantiate(scene, "TerrainShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainShared
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTerrainShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorTerrainIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorFoliageCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorWaterShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCached());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterShared());
var entity = prefab.Instantiate(scene, "TerrainDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainDeterministic
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorTerrainDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorTerrainVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorFoliageStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorWaterDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterDeterministic());
var entity = prefab.Instantiate(scene, "TerrainIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainIncremental
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorTerrainIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TerrainVerified`

**目标**：用「强校验」策略搭建 World 域的 Terrain 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorTerrainVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorFoliageCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorFoliageShared` | 共享配置 | 69 | 状态记录 |
| `BkWorWaterIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TerrainVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorTerrainVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageShared());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterIncremental());
var entity = prefab.Instantiate(scene, "TerrainVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorTerrainVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorTerrainVerified
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorTerrainVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorFoliageFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorFoliageDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorWaterVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageFast());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterVerified());
var entity = prefab.Instantiate(scene, "FoliageCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageCompact
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorFoliageCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageFast`

**目标**：用「热路径优先」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorFoliagePooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorFoliageIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorSkyCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageFast");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageFast());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliagePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCompact());
var entity = prefab.Instantiate(scene, "FoliageFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageFast
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorFoliageFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliagePooled`

**目标**：用「池化复用」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliagePooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorFoliageBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorFoliageVerified` | 强校验 | 116 | 状态记录 |
| `BkWorSkyFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliagePooled");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliagePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyFast());
var entity = prefab.Instantiate(scene, "FoliagePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliagePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliagePooled
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorFoliagePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageBatched`

**目标**：用「批处理」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorFoliageCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorWaterCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorSkyPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCached());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyPooled());
var entity = prefab.Instantiate(scene, "FoliageBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageBatched
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorFoliageBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageCached`

**目标**：用「缓存结果」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorFoliageStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorWaterFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorSkyBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageCached");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageCached());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyBatched());
var entity = prefab.Instantiate(scene, "FoliageCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageCached
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorFoliageCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorFoliageShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorWaterPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorSkyCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageShared());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCached());
var entity = prefab.Instantiate(scene, "FoliageStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorFoliageStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageShared`

**目标**：用「共享配置」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorFoliageDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorWaterBatched` | 批处理 | 64 | 状态记录 |
| `BkWorSkyStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageShared");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageShared());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyStreamed());
var entity = prefab.Instantiate(scene, "FoliageShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageShared
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorFoliageShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorFoliageIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorWaterCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorSkyShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyShared());
var entity = prefab.Instantiate(scene, "FoliageDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageDeterministic
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorFoliageDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorFoliageVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorWaterStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorSkyDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyDeterministic());
var entity = prefab.Instantiate(scene, "FoliageIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageIncremental
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorFoliageIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FoliageVerified`

**目标**：用「强校验」策略搭建 World 域的 Foliage 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorFoliageVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorWaterCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorWaterShared` | 共享配置 | 69 | 状态记录 |
| `BkWorSkyIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FoliageVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorFoliageVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyIncremental());
var entity = prefab.Instantiate(scene, "FoliageVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorFoliageVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorFoliageVerified
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorFoliageVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorWaterFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorWaterDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorSkyVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterFast());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyVerified());
var entity = prefab.Instantiate(scene, "WaterCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterCompact
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorWaterCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterFast`

**目标**：用「热路径优先」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorWaterPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorWaterIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorNavRegionCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterFast");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterFast());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCompact());
var entity = prefab.Instantiate(scene, "WaterFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWaterFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterPooled`

**目标**：用「池化复用」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorWaterBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorWaterVerified` | 强校验 | 116 | 状态记录 |
| `BkWorNavRegionFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionFast());
var entity = prefab.Instantiate(scene, "WaterPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterPooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWaterPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterBatched`

**目标**：用「批处理」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorWaterCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorSkyCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorNavRegionPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionPooled());
var entity = prefab.Instantiate(scene, "WaterBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterBatched
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorWaterBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterCached`

**目标**：用「缓存结果」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorWaterStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorSkyFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorNavRegionBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterCached");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterCached());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyFast());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionBatched());
var entity = prefab.Instantiate(scene, "WaterCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterCached
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorWaterCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorWaterShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorSkyPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorNavRegionCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCached());
var entity = prefab.Instantiate(scene, "WaterStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWaterStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterShared`

**目标**：用「共享配置」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorWaterDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorSkyBatched` | 批处理 | 64 | 状态记录 |
| `BkWorNavRegionStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterShared");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterShared());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionStreamed());
var entity = prefab.Instantiate(scene, "WaterShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterShared
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWaterShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorWaterIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorSkyCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorNavRegionShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCached());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionShared());
var entity = prefab.Instantiate(scene, "WaterDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterDeterministic
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorWaterDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorWaterVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorSkyStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorNavRegionDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorWaterVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionDeterministic());
var entity = prefab.Instantiate(scene, "WaterIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterIncremental
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorWaterIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `WaterVerified`

**目标**：用「强校验」策略搭建 World 域的 Water 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorWaterVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorSkyCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorSkyShared` | 共享配置 | 69 | 状态记录 |
| `BkWorNavRegionIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("WaterVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorWaterVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyShared());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionIncremental());
var entity = prefab.Instantiate(scene, "WaterVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorWaterVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorWaterVerified
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorWaterVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorSkyFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorSkyDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorNavRegionVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionVerified());
var entity = prefab.Instantiate(scene, "SkyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyCompact
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSkyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyFast`

**目标**：用「热路径优先」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorSkyPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorSkyIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorPortalCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyFast");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCompact());
var entity = prefab.Instantiate(scene, "SkyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSkyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyPooled`

**目标**：用「池化复用」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorSkyBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorSkyVerified` | 强校验 | 116 | 状态记录 |
| `BkWorPortalFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalFast());
var entity = prefab.Instantiate(scene, "SkyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyPooled
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSkyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyBatched`

**目标**：用「批处理」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorSkyCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorNavRegionCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorPortalPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCached());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalPooled());
var entity = prefab.Instantiate(scene, "SkyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyBatched
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorSkyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyCached`

**目标**：用「缓存结果」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorSkyStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorNavRegionFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorPortalBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyCached");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionFast());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalBatched());
var entity = prefab.Instantiate(scene, "SkyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyCached
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSkyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorSkyShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorNavRegionPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorPortalCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyShared());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCached());
var entity = prefab.Instantiate(scene, "SkyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyStreamed
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSkyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyShared`

**目标**：用「共享配置」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorSkyDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorNavRegionBatched` | 批处理 | 64 | 状态记录 |
| `BkWorPortalStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyShared");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalStreamed());
var entity = prefab.Instantiate(scene, "SkyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyShared
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSkyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorSkyIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorNavRegionCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorPortalShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCached());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalShared());
var entity = prefab.Instantiate(scene, "SkyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyDeterministic
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSkyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorSkyVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorNavRegionStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorPortalDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSkyVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalDeterministic());
var entity = prefab.Instantiate(scene, "SkyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyIncremental
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorSkyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SkyVerified`

**目标**：用「强校验」策略搭建 World 域的 Sky 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSkyVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorNavRegionCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorNavRegionShared` | 共享配置 | 69 | 状态记录 |
| `BkWorPortalIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SkyVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorSkyVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionShared());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalIncremental());
var entity = prefab.Instantiate(scene, "SkyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSkyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSkyVerified
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSkyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorNavRegionFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorNavRegionDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorPortalVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionFast());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalVerified());
var entity = prefab.Instantiate(scene, "NavRegionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorNavRegionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionFast`

**目标**：用「热路径优先」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorNavRegionPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorNavRegionIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorStreamingCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionFast");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionFast());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCompact());
var entity = prefab.Instantiate(scene, "NavRegionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionFast
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorNavRegionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionPooled`

**目标**：用「池化复用」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorNavRegionBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorNavRegionVerified` | 强校验 | 116 | 状态记录 |
| `BkWorStreamingFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingFast());
var entity = prefab.Instantiate(scene, "NavRegionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionPooled
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorNavRegionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionBatched`

**目标**：用「批处理」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorNavRegionCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorPortalCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorStreamingPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCached());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingPooled());
var entity = prefab.Instantiate(scene, "NavRegionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionBatched
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorNavRegionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionCached`

**目标**：用「缓存结果」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorNavRegionStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorPortalFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorStreamingBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionCached");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionCached());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalFast());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingBatched());
var entity = prefab.Instantiate(scene, "NavRegionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorNavRegionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionStreamed`

**目标**：用「流式加载」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorNavRegionShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorPortalPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorStreamingCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionShared());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCached());
var entity = prefab.Instantiate(scene, "NavRegionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionStreamed
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorNavRegionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionShared`

**目标**：用「共享配置」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorNavRegionDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorPortalBatched` | 批处理 | 64 | 状态记录 |
| `BkWorStreamingStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionShared");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionShared());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingStreamed());
var entity = prefab.Instantiate(scene, "NavRegionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionShared
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorNavRegionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionDeterministic`

**目标**：用「确定性」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorNavRegionIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorPortalCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorStreamingShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCached());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingShared());
var entity = prefab.Instantiate(scene, "NavRegionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionDeterministic
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorNavRegionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionIncremental`

**目标**：用「增量更新」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorNavRegionVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorPortalStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorStreamingDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingDeterministic());
var entity = prefab.Instantiate(scene, "NavRegionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionIncremental
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorNavRegionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `NavRegionVerified`

**目标**：用「强校验」策略搭建 World 域的 NavRegion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorNavRegionVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorPortalCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorPortalShared` | 共享配置 | 69 | 状态记录 |
| `BkWorStreamingIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("NavRegionVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorNavRegionVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalShared());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingIncremental());
var entity = prefab.Instantiate(scene, "NavRegionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorNavRegionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorNavRegionVerified
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorNavRegionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorPortalFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorPortalDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorStreamingVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalFast());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingVerified());
var entity = prefab.Instantiate(scene, "PortalCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalCompact
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorPortalCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalFast`

**目标**：用「热路径优先」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorPortalPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorPortalIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorLightProbeCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalFast");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalFast());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCompact());
var entity = prefab.Instantiate(scene, "PortalFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalFast
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPortalFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalPooled`

**目标**：用「池化复用」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorPortalBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorPortalVerified` | 强校验 | 116 | 状态记录 |
| `BkWorLightProbeFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeFast());
var entity = prefab.Instantiate(scene, "PortalPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalPooled
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPortalPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalBatched`

**目标**：用「批处理」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorPortalCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorStreamingCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorLightProbePooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCached());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbePooled());
var entity = prefab.Instantiate(scene, "PortalBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalBatched
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorPortalBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalCached`

**目标**：用「缓存结果」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorPortalStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorStreamingFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorLightProbeBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalCached");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalCached());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingFast());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeBatched());
var entity = prefab.Instantiate(scene, "PortalCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalCached
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorPortalCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorPortalShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorStreamingPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorLightProbeCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalShared());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCached());
var entity = prefab.Instantiate(scene, "PortalStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPortalStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalShared`

**目标**：用「共享配置」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorPortalDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorStreamingBatched` | 批处理 | 64 | 状态记录 |
| `BkWorLightProbeStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalShared");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalShared());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeStreamed());
var entity = prefab.Instantiate(scene, "PortalShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalShared
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPortalShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorPortalIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorStreamingCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorLightProbeShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCached());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeShared());
var entity = prefab.Instantiate(scene, "PortalDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalDeterministic
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorPortalDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorPortalVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorStreamingStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorLightProbeDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorPortalVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeDeterministic());
var entity = prefab.Instantiate(scene, "PortalIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalIncremental
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorPortalIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PortalVerified`

**目标**：用「强校验」策略搭建 World 域的 Portal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPortalVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorStreamingCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorStreamingShared` | 共享配置 | 69 | 状态记录 |
| `BkWorLightProbeIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PortalVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorPortalVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingShared());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeIncremental());
var entity = prefab.Instantiate(scene, "PortalVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPortalVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPortalVerified
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPortalVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorStreamingFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorStreamingDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorLightProbeVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingFast());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeVerified());
var entity = prefab.Instantiate(scene, "StreamingCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingCompact
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorStreamingCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingFast`

**目标**：用「热路径优先」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorStreamingPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorStreamingIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorZoneCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingFast");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingFast());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCompact());
var entity = prefab.Instantiate(scene, "StreamingFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingFast
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorStreamingFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingPooled`

**目标**：用「池化复用」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorStreamingBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorStreamingVerified` | 强校验 | 116 | 状态记录 |
| `BkWorZoneFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneFast());
var entity = prefab.Instantiate(scene, "StreamingPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingPooled
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorStreamingPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingBatched`

**目标**：用「批处理」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorStreamingCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorLightProbeCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorZonePooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCached());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorZonePooled());
var entity = prefab.Instantiate(scene, "StreamingBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingBatched
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorStreamingBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingCached`

**目标**：用「缓存结果」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorStreamingStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorLightProbeFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorZoneBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingCached");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingCached());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeFast());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneBatched());
var entity = prefab.Instantiate(scene, "StreamingCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorStreamingCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorStreamingShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorLightProbePooled` | 池化复用 | 84 | 状态记录 |
| `BkWorZoneCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingShared());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCached());
var entity = prefab.Instantiate(scene, "StreamingStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingStreamed
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorStreamingStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingShared`

**目标**：用「共享配置」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorStreamingDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorLightProbeBatched` | 批处理 | 64 | 状态记录 |
| `BkWorZoneStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingShared");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingShared());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneStreamed());
var entity = prefab.Instantiate(scene, "StreamingShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingShared
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorStreamingShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorStreamingIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorLightProbeCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorZoneShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCached());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneShared());
var entity = prefab.Instantiate(scene, "StreamingDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingDeterministic
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorStreamingDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorStreamingVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorLightProbeStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorZoneDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneDeterministic());
var entity = prefab.Instantiate(scene, "StreamingIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorStreamingIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `StreamingVerified`

**目标**：用「强校验」策略搭建 World 域的 Streaming 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorStreamingVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorLightProbeCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorLightProbeShared` | 共享配置 | 69 | 状态记录 |
| `BkWorZoneIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("StreamingVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorStreamingVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeShared());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneIncremental());
var entity = prefab.Instantiate(scene, "StreamingVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorStreamingVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorStreamingVerified
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorStreamingVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorLightProbeFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorLightProbeDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorZoneVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeFast());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneVerified());
var entity = prefab.Instantiate(scene, "LightProbeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorLightProbeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeFast`

**目标**：用「热路径优先」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorLightProbePooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorLightProbeIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorLandmarkCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeFast");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeFast());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCompact());
var entity = prefab.Instantiate(scene, "LightProbeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeFast
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLightProbeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbePooled`

**目标**：用「池化复用」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbePooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorLightProbeBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorLightProbeVerified` | 强校验 | 116 | 状态记录 |
| `BkWorLandmarkFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbePooled");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkFast());
var entity = prefab.Instantiate(scene, "LightProbePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbePooled
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLightProbePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeBatched`

**目标**：用「批处理」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorLightProbeCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorZoneCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorLandmarkPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCached());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkPooled());
var entity = prefab.Instantiate(scene, "LightProbeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeBatched
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorLightProbeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeCached`

**目标**：用「缓存结果」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorLightProbeStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorZoneFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorLandmarkBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeCached");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeCached());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneFast());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkBatched());
var entity = prefab.Instantiate(scene, "LightProbeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeCached
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorLightProbeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeStreamed`

**目标**：用「流式加载」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorLightProbeShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorZonePooled` | 池化复用 | 84 | 状态记录 |
| `BkWorLandmarkCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeShared());
prefab.With(new YamaEngine.Bricks.World.BkWorZonePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCached());
var entity = prefab.Instantiate(scene, "LightProbeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLightProbeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeShared`

**目标**：用「共享配置」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorLightProbeDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorZoneBatched` | 批处理 | 64 | 状态记录 |
| `BkWorLandmarkStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeShared");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeShared());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkStreamed());
var entity = prefab.Instantiate(scene, "LightProbeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeShared
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLightProbeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeDeterministic`

**目标**：用「确定性」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorLightProbeIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorZoneCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorLandmarkShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCached());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkShared());
var entity = prefab.Instantiate(scene, "LightProbeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeDeterministic
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorLightProbeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeIncremental`

**目标**：用「增量更新」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorLightProbeVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorZoneStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorLandmarkDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkDeterministic());
var entity = prefab.Instantiate(scene, "LightProbeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorLightProbeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightProbeVerified`

**目标**：用「强校验」策略搭建 World 域的 LightProbe 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLightProbeVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorZoneCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorZoneShared` | 共享配置 | 69 | 状态记录 |
| `BkWorLandmarkIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightProbeVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorLightProbeVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneShared());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkIncremental());
var entity = prefab.Instantiate(scene, "LightProbeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLightProbeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLightProbeVerified
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLightProbeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorZoneFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorZoneDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorLandmarkVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneFast());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkVerified());
var entity = prefab.Instantiate(scene, "ZoneCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneCompact
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorZoneCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneFast`

**目标**：用「热路径优先」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorZonePooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorZoneIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorResourceCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneFast");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneFast());
prefab.With(new YamaEngine.Bricks.World.BkWorZonePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCompact());
var entity = prefab.Instantiate(scene, "ZoneFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneFast
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorZoneFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZonePooled`

**目标**：用「池化复用」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZonePooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorZoneBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorZoneVerified` | 强校验 | 116 | 状态记录 |
| `BkWorResourceFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZonePooled");
prefab.With(new YamaEngine.Bricks.World.BkWorZonePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceFast());
var entity = prefab.Instantiate(scene, "ZonePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZonePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZonePooled
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorZonePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneBatched`

**目标**：用「批处理」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorZoneCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorLandmarkCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorResourcePooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCached());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorResourcePooled());
var entity = prefab.Instantiate(scene, "ZoneBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorZoneBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneCached`

**目标**：用「缓存结果」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorZoneStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorLandmarkFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorResourceBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneCached");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneCached());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkFast());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceBatched());
var entity = prefab.Instantiate(scene, "ZoneCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneCached
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorZoneCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorZoneShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorLandmarkPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorResourceCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneShared());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCached());
var entity = prefab.Instantiate(scene, "ZoneStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneStreamed
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorZoneStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneShared`

**目标**：用「共享配置」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorZoneDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorLandmarkBatched` | 批处理 | 64 | 状态记录 |
| `BkWorResourceStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneShared");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneShared());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceStreamed());
var entity = prefab.Instantiate(scene, "ZoneShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneShared
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorZoneShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorZoneIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorLandmarkCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorResourceShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCached());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceShared());
var entity = prefab.Instantiate(scene, "ZoneDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneDeterministic
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorZoneDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorZoneVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorLandmarkStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorResourceDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorZoneVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceDeterministic());
var entity = prefab.Instantiate(scene, "ZoneIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneIncremental
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorZoneIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ZoneVerified`

**目标**：用「强校验」策略搭建 World 域的 Zone 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorZoneVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorLandmarkCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorLandmarkShared` | 共享配置 | 69 | 状态记录 |
| `BkWorResourceIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ZoneVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorZoneVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkShared());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceIncremental());
var entity = prefab.Instantiate(scene, "ZoneVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorZoneVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorZoneVerified
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorZoneVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorLandmarkFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorLandmarkDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorResourceVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkFast());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceVerified());
var entity = prefab.Instantiate(scene, "LandmarkCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorLandmarkCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkFast`

**目标**：用「热路径优先」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorLandmarkPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorLandmarkIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorSettlementCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkFast");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkFast());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCompact());
var entity = prefab.Instantiate(scene, "LandmarkFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkFast
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLandmarkFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkPooled`

**目标**：用「池化复用」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorLandmarkBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorLandmarkVerified` | 强校验 | 116 | 状态记录 |
| `BkWorSettlementFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementFast());
var entity = prefab.Instantiate(scene, "LandmarkPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkPooled
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLandmarkPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkBatched`

**目标**：用「批处理」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorLandmarkCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorResourceCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorSettlementPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCached());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementPooled());
var entity = prefab.Instantiate(scene, "LandmarkBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkBatched
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorLandmarkBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkCached`

**目标**：用「缓存结果」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorLandmarkStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorResourceFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorSettlementBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkCached");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkCached());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementBatched());
var entity = prefab.Instantiate(scene, "LandmarkCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkCached
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorLandmarkCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorLandmarkShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorResourcePooled` | 池化复用 | 84 | 状态记录 |
| `BkWorSettlementCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkShared());
prefab.With(new YamaEngine.Bricks.World.BkWorResourcePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCached());
var entity = prefab.Instantiate(scene, "LandmarkStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkStreamed
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLandmarkStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkShared`

**目标**：用「共享配置」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorLandmarkDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorResourceBatched` | 批处理 | 64 | 状态记录 |
| `BkWorSettlementStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkShared");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkShared());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementStreamed());
var entity = prefab.Instantiate(scene, "LandmarkShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkShared
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLandmarkShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorLandmarkIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorResourceCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorSettlementShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementShared());
var entity = prefab.Instantiate(scene, "LandmarkDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkDeterministic
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorLandmarkDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorLandmarkVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorResourceStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorSettlementDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementDeterministic());
var entity = prefab.Instantiate(scene, "LandmarkIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkIncremental
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorLandmarkIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LandmarkVerified`

**目标**：用「强校验」策略搭建 World 域的 Landmark 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorLandmarkVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorResourceCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorResourceShared` | 共享配置 | 69 | 状态记录 |
| `BkWorSettlementIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LandmarkVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorLandmarkVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementIncremental());
var entity = prefab.Instantiate(scene, "LandmarkVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorLandmarkVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorLandmarkVerified
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorLandmarkVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorResourceFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorResourceDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorSettlementVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceFast());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementVerified());
var entity = prefab.Instantiate(scene, "ResourceCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceCompact
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorResourceCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceFast`

**目标**：用「热路径优先」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorResourcePooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorResourceIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorPathCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceFast");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceFast());
prefab.With(new YamaEngine.Bricks.World.BkWorResourcePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorPathCompact());
var entity = prefab.Instantiate(scene, "ResourceFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorResourceFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourcePooled`

**目标**：用「池化复用」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourcePooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorResourceBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorResourceVerified` | 强校验 | 116 | 状态记录 |
| `BkWorPathFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourcePooled");
prefab.With(new YamaEngine.Bricks.World.BkWorResourcePooled());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorPathFast());
var entity = prefab.Instantiate(scene, "ResourcePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourcePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourcePooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorResourcePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceBatched`

**目标**：用「批处理」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorResourceCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorSettlementCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorPathPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorPathPooled());
var entity = prefab.Instantiate(scene, "ResourceBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceBatched
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorResourceBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceCached`

**目标**：用「缓存结果」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorResourceStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorSettlementFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorPathBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceCached");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceCached());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementFast());
prefab.With(new YamaEngine.Bricks.World.BkWorPathBatched());
var entity = prefab.Instantiate(scene, "ResourceCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceCached
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorResourceCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorResourceShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorSettlementPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorPathCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorPathCached());
var entity = prefab.Instantiate(scene, "ResourceStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceStreamed
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorResourceStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceShared`

**目标**：用「共享配置」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorResourceDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorSettlementBatched` | 批处理 | 64 | 状态记录 |
| `BkWorPathStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceShared");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceShared());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorPathStreamed());
var entity = prefab.Instantiate(scene, "ResourceShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceShared
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorResourceShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorResourceIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorSettlementCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorPathShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCached());
prefab.With(new YamaEngine.Bricks.World.BkWorPathShared());
var entity = prefab.Instantiate(scene, "ResourceDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceDeterministic
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorResourceDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorResourceVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorSettlementStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorPathDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorResourceVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorPathDeterministic());
var entity = prefab.Instantiate(scene, "ResourceIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceIncremental
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorResourceIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ResourceVerified`

**目标**：用「强校验」策略搭建 World 域的 Resource 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorResourceVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorSettlementCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorSettlementShared` | 共享配置 | 69 | 状态记录 |
| `BkWorPathIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ResourceVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorResourceVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementShared());
prefab.With(new YamaEngine.Bricks.World.BkWorPathIncremental());
var entity = prefab.Instantiate(scene, "ResourceVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorResourceVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorResourceVerified
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorResourceVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorSettlementFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorSettlementDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorPathVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorPathVerified());
var entity = prefab.Instantiate(scene, "SettlementCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementCompact
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSettlementCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementFast`

**目标**：用「热路径优先」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorSettlementPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorSettlementIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorBoundaryCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementFast");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCompact());
var entity = prefab.Instantiate(scene, "SettlementFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSettlementFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementPooled`

**目标**：用「池化复用」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorSettlementBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorSettlementVerified` | 强校验 | 116 | 状态记录 |
| `BkWorBoundaryFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryFast());
var entity = prefab.Instantiate(scene, "SettlementPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementPooled
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSettlementPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementBatched`

**目标**：用「批处理」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorSettlementCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorPathCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorBoundaryPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCached());
prefab.With(new YamaEngine.Bricks.World.BkWorPathCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryPooled());
var entity = prefab.Instantiate(scene, "SettlementBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementBatched
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorSettlementBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementCached`

**目标**：用「缓存结果」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorSettlementStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorPathFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorBoundaryBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementCached");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorPathFast());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryBatched());
var entity = prefab.Instantiate(scene, "SettlementCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementCached
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSettlementCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorSettlementShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorPathPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorBoundaryCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementShared());
prefab.With(new YamaEngine.Bricks.World.BkWorPathPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCached());
var entity = prefab.Instantiate(scene, "SettlementStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementStreamed
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSettlementStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementShared`

**目标**：用「共享配置」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorSettlementDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorPathBatched` | 批处理 | 64 | 状态记录 |
| `BkWorBoundaryStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementShared");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorPathBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryStreamed());
var entity = prefab.Instantiate(scene, "SettlementShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementShared
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSettlementShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorSettlementIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorPathCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorBoundaryShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorPathCached());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryShared());
var entity = prefab.Instantiate(scene, "SettlementDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementDeterministic
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSettlementDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorSettlementVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorPathStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorBoundaryDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorPathStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryDeterministic());
var entity = prefab.Instantiate(scene, "SettlementIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementIncremental
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorSettlementIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SettlementVerified`

**目标**：用「强校验」策略搭建 World 域的 Settlement 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSettlementVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorPathCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorPathShared` | 共享配置 | 69 | 状态记录 |
| `BkWorBoundaryIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SettlementVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorSettlementVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorPathCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorPathShared());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryIncremental());
var entity = prefab.Instantiate(scene, "SettlementVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSettlementVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSettlementVerified
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSettlementVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorPathFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorPathDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorBoundaryVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorPathCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorPathFast());
prefab.With(new YamaEngine.Bricks.World.BkWorPathDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryVerified());
var entity = prefab.Instantiate(scene, "PathCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathCompact
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorPathCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathFast`

**目标**：用「热路径优先」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorPathPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorPathIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorSeedCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathFast");
prefab.With(new YamaEngine.Bricks.World.BkWorPathFast());
prefab.With(new YamaEngine.Bricks.World.BkWorPathPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorPathIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCompact());
var entity = prefab.Instantiate(scene, "PathFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathFast
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPathFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathPooled`

**目标**：用「池化复用」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorPathBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorPathVerified` | 强校验 | 116 | 状态记录 |
| `BkWorSeedFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorPathPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorPathBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorPathVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedFast());
var entity = prefab.Instantiate(scene, "PathPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathPooled
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPathPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathBatched`

**目标**：用「批处理」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorPathCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorBoundaryCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorSeedPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorPathBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorPathCached());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedPooled());
var entity = prefab.Instantiate(scene, "PathBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathBatched
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorPathBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathCached`

**目标**：用「缓存结果」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorPathStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorBoundaryFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorSeedBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathCached");
prefab.With(new YamaEngine.Bricks.World.BkWorPathCached());
prefab.With(new YamaEngine.Bricks.World.BkWorPathStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedBatched());
var entity = prefab.Instantiate(scene, "PathCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathCached
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorPathCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorPathShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorBoundaryPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorSeedCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorPathStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorPathShared());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCached());
var entity = prefab.Instantiate(scene, "PathStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathStreamed
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPathStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathShared`

**目标**：用「共享配置」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorPathDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorBoundaryBatched` | 批处理 | 64 | 状态记录 |
| `BkWorSeedStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathShared");
prefab.With(new YamaEngine.Bricks.World.BkWorPathShared());
prefab.With(new YamaEngine.Bricks.World.BkWorPathDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedStreamed());
var entity = prefab.Instantiate(scene, "PathShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathShared
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPathShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorPathIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorBoundaryCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorSeedShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorPathDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorPathIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedShared());
var entity = prefab.Instantiate(scene, "PathDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathDeterministic
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorPathDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorPathVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorBoundaryStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorSeedDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorPathIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorPathVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedDeterministic());
var entity = prefab.Instantiate(scene, "PathIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathIncremental
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorPathIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `PathVerified`

**目标**：用「强校验」策略搭建 World 域的 Path 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorPathVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorBoundaryCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorBoundaryShared` | 共享配置 | 69 | 状态记录 |
| `BkWorSeedIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("PathVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorPathVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedIncremental());
var entity = prefab.Instantiate(scene, "PathVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorPathVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorPathVerified
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorPathVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorBoundaryFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorBoundaryDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorSeedVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryFast());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedVerified());
var entity = prefab.Instantiate(scene, "BoundaryCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryCompact
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorBoundaryCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryFast`

**目标**：用「热路径优先」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorBoundaryPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorBoundaryIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorChunkCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryFast");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryFast());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCompact());
var entity = prefab.Instantiate(scene, "BoundaryFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryFast
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBoundaryFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryPooled`

**目标**：用「池化复用」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorBoundaryBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorBoundaryVerified` | 强校验 | 116 | 状态记录 |
| `BkWorChunkFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkFast());
var entity = prefab.Instantiate(scene, "BoundaryPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryPooled
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBoundaryPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryBatched`

**目标**：用「批处理」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorBoundaryCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorSeedCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorChunkPooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkPooled());
var entity = prefab.Instantiate(scene, "BoundaryBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorBoundaryBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryCached`

**目标**：用「缓存结果」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorBoundaryStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorSeedFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorChunkBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryCached");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryCached());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedFast());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkBatched());
var entity = prefab.Instantiate(scene, "BoundaryCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryCached
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Version=1
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorBoundaryCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorBoundaryShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorSeedPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorChunkCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCached());
var entity = prefab.Instantiate(scene, "BoundaryStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryStreamed
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBoundaryStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryShared`

**目标**：用「共享配置」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorBoundaryDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorSeedBatched` | 批处理 | 64 | 状态记录 |
| `BkWorChunkStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryShared");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryShared());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkStreamed());
var entity = prefab.Instantiate(scene, "BoundaryShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryShared
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBoundaryShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorBoundaryIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorSeedCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorChunkShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCached());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkShared());
var entity = prefab.Instantiate(scene, "BoundaryDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryDeterministic
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorBoundaryDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorBoundaryVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorSeedStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorChunkDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkDeterministic());
var entity = prefab.Instantiate(scene, "BoundaryIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryIncremental
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorBoundaryIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BoundaryVerified`

**目标**：用「强校验」策略搭建 World 域的 Boundary 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorBoundaryVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorSeedCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorSeedShared` | 共享配置 | 69 | 状态记录 |
| `BkWorChunkIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BoundaryVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorBoundaryVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedShared());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkIncremental());
var entity = prefab.Instantiate(scene, "BoundaryVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorBoundaryVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorBoundaryVerified
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
Priority=0
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorBoundaryVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedCompact`

**目标**：用「紧凑布局」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedCompact` | 紧凑布局 | 81 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkWorSeedFast` | 热路径优先 | 75 | 辅助输入 |
| `BkWorSeedDeterministic` | 确定性 | 90 | 状态记录 |
| `BkWorChunkVerified` | 强校验 | 116 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedCompact");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkVerified());
var entity = prefab.Instantiate(scene, "SeedCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedCompact
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
PackFlags=0
```

**预算合计**

- 主块 81 ticks + 辅助 75 + 90 + 116 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSeedCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedFast`

**目标**：用「热路径优先」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedFast` | 热路径优先 | 75 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkWorSeedPooled` | 池化复用 | 84 | 辅助输入 |
| `BkWorSeedIncremental` | 增量更新 | 71 | 状态记录 |
| `BkWorTileCompact` | 紧凑布局 | 81 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedFast");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedFast());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorTileCompact());
var entity = prefab.Instantiate(scene, "SeedFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedFast
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Level=0
InlineBudget=8
```

**预算合计**

- 主块 75 ticks + 辅助 84 + 71 + 81 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSeedFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedPooled`

**目标**：用「池化复用」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedPooled` | 池化复用 | 84 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkWorSeedBatched` | 批处理 | 64 | 辅助输入 |
| `BkWorSeedVerified` | 强校验 | 116 | 状态记录 |
| `BkWorTileFast` | 热路径优先 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedPooled");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorTileFast());
var entity = prefab.Instantiate(scene, "SeedPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedPooled
Seed=0
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
PoolId=0
```

**预算合计**

- 主块 84 ticks + 辅助 64 + 116 + 75 = **339 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.034%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSeedPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedBatched`

**目标**：用「批处理」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedBatched` | 批处理 | 64 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkWorSeedCached` | 缓存结果 | 100 | 辅助输入 |
| `BkWorChunkCompact` | 紧凑布局 | 81 | 状态记录 |
| `BkWorTilePooled` | 池化复用 | 84 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedBatched");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCached());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorTilePooled());
var entity = prefab.Instantiate(scene, "SeedBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedBatched
Version=1
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
BatchSize=64
```

**预算合计**

- 主块 64 ticks + 辅助 100 + 81 + 84 = **329 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.974%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkWorSeedBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedCached`

**目标**：用「缓存结果」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedCached` | 缓存结果 | 100 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkWorSeedStreamed` | 流式加载 | 101 | 辅助输入 |
| `BkWorChunkFast` | 热路径优先 | 75 | 状态记录 |
| `BkWorTileBatched` | 批处理 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedCached");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedCached());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkFast());
prefab.With(new YamaEngine.Bricks.World.BkWorTileBatched());
var entity = prefab.Instantiate(scene, "SeedCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedCached
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
Size=64f
CacheVersion=0
```

**预算合计**

- 主块 100 ticks + 辅助 101 + 75 + 64 = **340 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.04%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSeedCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedStreamed`

**目标**：用「流式加载」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedStreamed` | 流式加载 | 101 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkWorSeedShared` | 共享配置 | 69 | 辅助输入 |
| `BkWorChunkPooled` | 池化复用 | 84 | 状态记录 |
| `BkWorTileCached` | 缓存结果 | 100 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedStreamed");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedShared());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkPooled());
prefab.With(new YamaEngine.Bricks.World.BkWorTileCached());
var entity = prefab.Instantiate(scene, "SeedStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedStreamed
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
ChunkBytes=4096
```

**预算合计**

- 主块 101 ticks + 辅助 69 + 84 + 100 = **354 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.124%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSeedStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedShared`

**目标**：用「共享配置」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedShared` | 共享配置 | 69 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkWorSeedDeterministic` | 确定性 | 90 | 辅助输入 |
| `BkWorChunkBatched` | 批处理 | 64 | 状态记录 |
| `BkWorTileStreamed` | 流式加载 | 101 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedShared");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedShared());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkBatched());
prefab.With(new YamaEngine.Bricks.World.BkWorTileStreamed());
var entity = prefab.Instantiate(scene, "SeedShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedShared
Size=64f
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
RefCount=1
```

**预算合计**

- 主块 69 ticks + 辅助 90 + 64 + 101 = **324 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.944%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSeedShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedDeterministic`

**目标**：用「确定性」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedDeterministic` | 确定性 | 90 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkWorSeedIncremental` | 增量更新 | 71 | 辅助输入 |
| `BkWorChunkCached` | 缓存结果 | 100 | 状态记录 |
| `BkWorTileShared` | 共享配置 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedDeterministic");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedDeterministic());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCached());
prefab.With(new YamaEngine.Bricks.World.BkWorTileShared());
var entity = prefab.Instantiate(scene, "SeedDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedDeterministic
Density=0.5f
Quality=2
Size=64f
Radius=128f
Tag=""
Height=0f
StepIndex=0
```

**预算合计**

- 主块 90 ticks + 辅助 71 + 100 + 69 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkWorSeedDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedIncremental`

**目标**：用「增量更新」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedIncremental` | 增量更新 | 71 | 主功能块：只处理变更集，避免全量遍历 |
| `BkWorSeedVerified` | 强校验 | 116 | 辅助输入 |
| `BkWorChunkStreamed` | 流式加载 | 101 | 状态记录 |
| `BkWorTileDeterministic` | 确定性 | 90 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedIncremental");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedIncremental());
prefab.With(new YamaEngine.Bricks.World.BkWorSeedVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkStreamed());
prefab.With(new YamaEngine.Bricks.World.BkWorTileDeterministic());
var entity = prefab.Instantiate(scene, "SeedIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedIncremental
Budget=16
Level=0
Priority=0
Version=1
Density=0.5f
Quality=2
DirtyMask=0
```

**预算合计**

- 主块 71 ticks + 辅助 116 + 101 + 90 = **378 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.268%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkWorSeedIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SeedVerified`

**目标**：用「强校验」策略搭建 World 域的 Seed 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkWorSeedVerified` | 强校验 | 116 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkWorChunkCompact` | 紧凑布局 | 81 | 辅助输入 |
| `BkWorChunkShared` | 共享配置 | 69 | 状态记录 |
| `BkWorTileIncremental` | 增量更新 | 71 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SeedVerified");
prefab.With(new YamaEngine.Bricks.World.BkWorSeedVerified());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkCompact());
prefab.With(new YamaEngine.Bricks.World.BkWorChunkShared());
prefab.With(new YamaEngine.Bricks.World.BkWorTileIncremental());
var entity = prefab.Instantiate(scene, "SeedVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.World.BkWorSeedVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkWorSeedVerified
Radius=128f
Tag=""
Height=0f
Enabled=true
Seed=0
Budget=16
Checksum=0
```

**预算合计**

- 主块 116 ticks + 辅助 81 + 69 + 71 = **337 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.022%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkWorSeedVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_World_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

