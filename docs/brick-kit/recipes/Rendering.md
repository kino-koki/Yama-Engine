# 搭积木食谱 · Rendering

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

### 场景 `MeshCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenMeshFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenMeshDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenMaterialVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialVerified());
var entity = prefab.Instantiate(scene, "MeshCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshCompact
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenMeshCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenMeshPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenMeshIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenShaderCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCompact());
var entity = prefab.Instantiate(scene, "MeshFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMeshFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenMeshBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenMeshVerified` | 强校验 | 119 | 状态记录 |
| `BkRenShaderFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderFast());
var entity = prefab.Instantiate(scene, "MeshPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMeshPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenMeshCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenMaterialCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenShaderPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderPooled());
var entity = prefab.Instantiate(scene, "MeshBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshBatched
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenMeshBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenMeshStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenMaterialFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenShaderBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderBatched());
var entity = prefab.Instantiate(scene, "MeshCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshCached
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenMeshCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenMeshShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenMaterialPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenShaderCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCached());
var entity = prefab.Instantiate(scene, "MeshStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMeshStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenMeshDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenMaterialBatched` | 批处理 | 75 | 状态记录 |
| `BkRenShaderStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderStreamed());
var entity = prefab.Instantiate(scene, "MeshShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMeshShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenMeshIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenMaterialCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenShaderShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderShared());
var entity = prefab.Instantiate(scene, "MeshDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshDeterministic
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenMeshDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenMeshVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenMaterialStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenShaderDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderDeterministic());
var entity = prefab.Instantiate(scene, "MeshIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshIncremental
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenMeshIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MeshVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Mesh 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMeshVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenMaterialCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenMaterialShared` | 共享配置 | 64 | 状态记录 |
| `BkRenShaderIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MeshVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderIncremental());
var entity = prefab.Instantiate(scene, "MeshVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMeshVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMeshVerified
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMeshVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenMaterialFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenMaterialDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenShaderVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderVerified());
var entity = prefab.Instantiate(scene, "MaterialCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialCompact
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenMaterialCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenMaterialPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenMaterialIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenTextureCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCompact());
var entity = prefab.Instantiate(scene, "MaterialFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialFast
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMaterialFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenMaterialBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenMaterialVerified` | 强校验 | 119 | 状态记录 |
| `BkRenTextureFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureFast());
var entity = prefab.Instantiate(scene, "MaterialPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialPooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMaterialPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenMaterialCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenShaderCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenTexturePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTexturePooled());
var entity = prefab.Instantiate(scene, "MaterialBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialBatched
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenMaterialBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenMaterialStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenShaderFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenTextureBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureBatched());
var entity = prefab.Instantiate(scene, "MaterialCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenMaterialCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenMaterialShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenShaderPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenTextureCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCached());
var entity = prefab.Instantiate(scene, "MaterialStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialStreamed
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMaterialStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenMaterialDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenShaderBatched` | 批处理 | 75 | 状态记录 |
| `BkRenTextureStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureStreamed());
var entity = prefab.Instantiate(scene, "MaterialShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialShared
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMaterialShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenMaterialIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenShaderCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenTextureShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureShared());
var entity = prefab.Instantiate(scene, "MaterialDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialDeterministic
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenMaterialDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenMaterialVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenShaderStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenTextureDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureDeterministic());
var entity = prefab.Instantiate(scene, "MaterialIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialIncremental
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenMaterialIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `MaterialVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Material 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenMaterialVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenShaderCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenShaderShared` | 共享配置 | 64 | 状态记录 |
| `BkRenTextureIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("MaterialVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureIncremental());
var entity = prefab.Instantiate(scene, "MaterialVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenMaterialVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenMaterialVerified
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenMaterialVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenShaderFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenShaderDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenTextureVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureVerified());
var entity = prefab.Instantiate(scene, "ShaderCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderCompact
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenShaderCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenShaderPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenShaderIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenCullingCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCompact());
var entity = prefab.Instantiate(scene, "ShaderFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShaderFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenShaderBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenShaderVerified` | 强校验 | 119 | 状态记录 |
| `BkRenCullingFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingFast());
var entity = prefab.Instantiate(scene, "ShaderPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderPooled
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShaderPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenShaderCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenTextureCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenCullingPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingPooled());
var entity = prefab.Instantiate(scene, "ShaderBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderBatched
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenShaderBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenShaderStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenTextureFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenCullingBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingBatched());
var entity = prefab.Instantiate(scene, "ShaderCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderCached
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenShaderCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenShaderShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenTexturePooled` | 池化复用 | 91 | 状态记录 |
| `BkRenCullingCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTexturePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCached());
var entity = prefab.Instantiate(scene, "ShaderStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderStreamed
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShaderStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenShaderDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenTextureBatched` | 批处理 | 75 | 状态记录 |
| `BkRenCullingStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingStreamed());
var entity = prefab.Instantiate(scene, "ShaderShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShaderShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenShaderIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenTextureCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenCullingShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingShared());
var entity = prefab.Instantiate(scene, "ShaderDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderDeterministic
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenShaderDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenShaderVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenTextureStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenCullingDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingDeterministic());
var entity = prefab.Instantiate(scene, "ShaderIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderIncremental
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenShaderIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShaderVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Shader 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShaderVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenTextureCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenTextureShared` | 共享配置 | 64 | 状态记录 |
| `BkRenCullingIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShaderVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShaderVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingIncremental());
var entity = prefab.Instantiate(scene, "ShaderVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShaderVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShaderVerified
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShaderVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenTextureFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenTextureDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenCullingVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingVerified());
var entity = prefab.Instantiate(scene, "TextureCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTextureCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenTexturePooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenTextureIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenLightmapCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTexturePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCompact());
var entity = prefab.Instantiate(scene, "TextureFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureFast
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTextureFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TexturePooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTexturePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenTextureBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenTextureVerified` | 强校验 | 119 | 状态记录 |
| `BkRenLightmapFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TexturePooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTexturePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapFast());
var entity = prefab.Instantiate(scene, "TexturePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTexturePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTexturePooled
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTexturePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenTextureCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenCullingCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenLightmapPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapPooled());
var entity = prefab.Instantiate(scene, "TextureBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureBatched
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenTextureBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenTextureStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenCullingFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenLightmapBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapBatched());
var entity = prefab.Instantiate(scene, "TextureCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureCached
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTextureCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenTextureShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenCullingPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenLightmapCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCached());
var entity = prefab.Instantiate(scene, "TextureStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureStreamed
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTextureStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenTextureDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenCullingBatched` | 批处理 | 75 | 状态记录 |
| `BkRenLightmapStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapStreamed());
var entity = prefab.Instantiate(scene, "TextureShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureShared
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTextureShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenTextureIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenCullingCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenLightmapShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapShared());
var entity = prefab.Instantiate(scene, "TextureDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureDeterministic
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTextureDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenTextureVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenCullingStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenLightmapDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic());
var entity = prefab.Instantiate(scene, "TextureIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenTextureIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TextureVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Texture 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTextureVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenCullingCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenCullingShared` | 共享配置 | 64 | 状态记录 |
| `BkRenLightmapIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TextureVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTextureVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapIncremental());
var entity = prefab.Instantiate(scene, "TextureVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTextureVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTextureVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTextureVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenCullingFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenCullingDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenLightmapVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapVerified());
var entity = prefab.Instantiate(scene, "CullingCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenCullingCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenCullingPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenCullingIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenShadowCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCompact());
var entity = prefab.Instantiate(scene, "CullingFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingFast
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenCullingFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenCullingBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenCullingVerified` | 强校验 | 119 | 状态记录 |
| `BkRenShadowFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowFast());
var entity = prefab.Instantiate(scene, "CullingPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingPooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenCullingPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenCullingCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenLightmapCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenShadowPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowPooled());
var entity = prefab.Instantiate(scene, "CullingBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingBatched
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenCullingBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenCullingStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenLightmapFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenShadowBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowBatched());
var entity = prefab.Instantiate(scene, "CullingCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenCullingCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenCullingShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenLightmapPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenShadowCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCached());
var entity = prefab.Instantiate(scene, "CullingStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingStreamed
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenCullingStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenCullingDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenLightmapBatched` | 批处理 | 75 | 状态记录 |
| `BkRenShadowStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowStreamed());
var entity = prefab.Instantiate(scene, "CullingShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenCullingShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenCullingIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenLightmapCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenShadowShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowShared());
var entity = prefab.Instantiate(scene, "CullingDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingDeterministic
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenCullingDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenCullingVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenLightmapStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenShadowDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowDeterministic());
var entity = prefab.Instantiate(scene, "CullingIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingIncremental
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenCullingIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `CullingVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Culling 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenCullingVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenLightmapCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenLightmapShared` | 共享配置 | 64 | 状态记录 |
| `BkRenShadowIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("CullingVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenCullingVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowIncremental());
var entity = prefab.Instantiate(scene, "CullingVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenCullingVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenCullingVerified
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenCullingVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenLightmapFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenLightmapDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenShadowVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowVerified());
var entity = prefab.Instantiate(scene, "LightmapCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenLightmapCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenLightmapPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenLightmapIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenReflectionCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCompact());
var entity = prefab.Instantiate(scene, "LightmapFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLightmapFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenLightmapBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenLightmapVerified` | 强校验 | 119 | 状态记录 |
| `BkRenReflectionFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionFast());
var entity = prefab.Instantiate(scene, "LightmapPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapPooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLightmapPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenLightmapCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenShadowCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenReflectionPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionPooled());
var entity = prefab.Instantiate(scene, "LightmapBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenLightmapBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenLightmapStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenShadowFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenReflectionBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionBatched());
var entity = prefab.Instantiate(scene, "LightmapCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapCached
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenLightmapCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenLightmapShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenShadowPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenReflectionCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCached());
var entity = prefab.Instantiate(scene, "LightmapStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapStreamed
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLightmapStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenLightmapDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenShadowBatched` | 批处理 | 75 | 状态记录 |
| `BkRenReflectionStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionStreamed());
var entity = prefab.Instantiate(scene, "LightmapShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapShared
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLightmapShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenLightmapIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenShadowCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenReflectionShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionShared());
var entity = prefab.Instantiate(scene, "LightmapDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapDeterministic
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenLightmapDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenLightmapVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenShadowStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenReflectionDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic());
var entity = prefab.Instantiate(scene, "LightmapIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapIncremental
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenLightmapIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LightmapVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Lightmap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLightmapVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenShadowCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenShadowShared` | 共享配置 | 64 | 状态记录 |
| `BkRenReflectionIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LightmapVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLightmapVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionIncremental());
var entity = prefab.Instantiate(scene, "LightmapVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLightmapVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLightmapVerified
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLightmapVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenShadowFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenShadowDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenReflectionVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionVerified());
var entity = prefab.Instantiate(scene, "ShadowCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenShadowCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenShadowPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenShadowIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenFogVolumeCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact());
var entity = prefab.Instantiate(scene, "ShadowFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShadowFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenShadowBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenShadowVerified` | 强校验 | 119 | 状态记录 |
| `BkRenFogVolumeFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeFast());
var entity = prefab.Instantiate(scene, "ShadowPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowPooled
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShadowPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenShadowCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenReflectionCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenFogVolumePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumePooled());
var entity = prefab.Instantiate(scene, "ShadowBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowBatched
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenShadowBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenShadowStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenReflectionFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenFogVolumeBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched());
var entity = prefab.Instantiate(scene, "ShadowCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenShadowCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenShadowShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenReflectionPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenFogVolumeCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCached());
var entity = prefab.Instantiate(scene, "ShadowStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShadowStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenShadowDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenReflectionBatched` | 批处理 | 75 | 状态记录 |
| `BkRenFogVolumeStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed());
var entity = prefab.Instantiate(scene, "ShadowShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShadowShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenShadowIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenReflectionCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenFogVolumeShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeShared());
var entity = prefab.Instantiate(scene, "ShadowDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowDeterministic
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenShadowDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenShadowVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenReflectionStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenFogVolumeDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic());
var entity = prefab.Instantiate(scene, "ShadowIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowIncremental
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenShadowIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ShadowVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Shadow 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenShadowVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenReflectionCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenReflectionShared` | 共享配置 | 64 | 状态记录 |
| `BkRenFogVolumeIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ShadowVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenShadowVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental());
var entity = prefab.Instantiate(scene, "ShadowVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenShadowVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenShadowVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenShadowVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenReflectionFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenReflectionDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenFogVolumeVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified());
var entity = prefab.Instantiate(scene, "ReflectionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenReflectionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenReflectionPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenReflectionIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenDecalCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCompact());
var entity = prefab.Instantiate(scene, "ReflectionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionFast
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenReflectionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenReflectionBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenReflectionVerified` | 强校验 | 119 | 状态记录 |
| `BkRenDecalFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalFast());
var entity = prefab.Instantiate(scene, "ReflectionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionPooled
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenReflectionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenReflectionCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenFogVolumeCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenDecalPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalPooled());
var entity = prefab.Instantiate(scene, "ReflectionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenReflectionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenReflectionStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenFogVolumeFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenDecalBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalBatched());
var entity = prefab.Instantiate(scene, "ReflectionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionCached
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenReflectionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenReflectionShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenFogVolumePooled` | 池化复用 | 91 | 状态记录 |
| `BkRenDecalCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCached());
var entity = prefab.Instantiate(scene, "ReflectionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionStreamed
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenReflectionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenReflectionDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenFogVolumeBatched` | 批处理 | 75 | 状态记录 |
| `BkRenDecalStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalStreamed());
var entity = prefab.Instantiate(scene, "ReflectionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionShared
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenReflectionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenReflectionIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenFogVolumeCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenDecalShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalShared());
var entity = prefab.Instantiate(scene, "ReflectionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionDeterministic
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenReflectionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenReflectionVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenFogVolumeStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenDecalDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalDeterministic());
var entity = prefab.Instantiate(scene, "ReflectionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionIncremental
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenReflectionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `ReflectionVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Reflection 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenReflectionVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenFogVolumeCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenFogVolumeShared` | 共享配置 | 64 | 状态记录 |
| `BkRenDecalIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("ReflectionVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenReflectionVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalIncremental());
var entity = prefab.Instantiate(scene, "ReflectionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenReflectionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenReflectionVerified
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenReflectionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenFogVolumeFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenFogVolumeDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenDecalVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalVerified());
var entity = prefab.Instantiate(scene, "FogVolumeCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenFogVolumeCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenFogVolumePooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenFogVolumeIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenSpriteCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCompact());
var entity = prefab.Instantiate(scene, "FogVolumeFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeFast
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenFogVolumeFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumePooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenFogVolumeBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenFogVolumeVerified` | 强校验 | 119 | 状态记录 |
| `BkRenSpriteFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumePooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteFast());
var entity = prefab.Instantiate(scene, "FogVolumePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumePooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenFogVolumePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenFogVolumeCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenDecalCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenSpritePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpritePooled());
var entity = prefab.Instantiate(scene, "FogVolumeBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeBatched
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenFogVolumeBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenFogVolumeStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenDecalFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenSpriteBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteBatched());
var entity = prefab.Instantiate(scene, "FogVolumeCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeCached
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenFogVolumeCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenFogVolumeShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenDecalPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenSpriteCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCached());
var entity = prefab.Instantiate(scene, "FogVolumeStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeStreamed
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenFogVolumeStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenFogVolumeDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenDecalBatched` | 批处理 | 75 | 状态记录 |
| `BkRenSpriteStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteStreamed());
var entity = prefab.Instantiate(scene, "FogVolumeShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeShared
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenFogVolumeShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenFogVolumeIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenDecalCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenSpriteShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteShared());
var entity = prefab.Instantiate(scene, "FogVolumeDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeDeterministic
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenFogVolumeDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenFogVolumeVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenDecalStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenSpriteDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic());
var entity = prefab.Instantiate(scene, "FogVolumeIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeIncremental
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenFogVolumeIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `FogVolumeVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 FogVolume 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenFogVolumeVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenDecalCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenDecalShared` | 共享配置 | 64 | 状态记录 |
| `BkRenSpriteIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("FogVolumeVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteIncremental());
var entity = prefab.Instantiate(scene, "FogVolumeVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenFogVolumeVerified
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenFogVolumeVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenDecalFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenDecalDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenSpriteVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteVerified());
var entity = prefab.Instantiate(scene, "DecalCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalCompact
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenDecalCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenDecalPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenDecalIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenSplatCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCompact());
var entity = prefab.Instantiate(scene, "DecalFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalFast
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenDecalFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenDecalBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenDecalVerified` | 强校验 | 119 | 状态记录 |
| `BkRenSplatFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatFast());
var entity = prefab.Instantiate(scene, "DecalPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenDecalPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenDecalCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenSpriteCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenSplatPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatPooled());
var entity = prefab.Instantiate(scene, "DecalBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalBatched
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenDecalBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenDecalStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenSpriteFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenSplatBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatBatched());
var entity = prefab.Instantiate(scene, "DecalCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalCached
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenDecalCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenDecalShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenSpritePooled` | 池化复用 | 91 | 状态记录 |
| `BkRenSplatCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpritePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCached());
var entity = prefab.Instantiate(scene, "DecalStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalStreamed
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenDecalStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenDecalDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenSpriteBatched` | 批处理 | 75 | 状态记录 |
| `BkRenSplatStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatStreamed());
var entity = prefab.Instantiate(scene, "DecalShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalShared
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenDecalShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenDecalIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenSpriteCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenSplatShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatShared());
var entity = prefab.Instantiate(scene, "DecalDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalDeterministic
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenDecalDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenDecalVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenSpriteStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenSplatDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatDeterministic());
var entity = prefab.Instantiate(scene, "DecalIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalIncremental
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenDecalIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `DecalVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Decal 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenDecalVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenSpriteCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenSpriteShared` | 共享配置 | 64 | 状态记录 |
| `BkRenSplatIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("DecalVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenDecalVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatIncremental());
var entity = prefab.Instantiate(scene, "DecalVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenDecalVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenDecalVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenDecalVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenSpriteFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenSpriteDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenSplatVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatVerified());
var entity = prefab.Instantiate(scene, "SpriteCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteCompact
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenSpriteCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenSpritePooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenSpriteIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenLodCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpritePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCompact());
var entity = prefab.Instantiate(scene, "SpriteFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteFast
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSpriteFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpritePooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpritePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenSpriteBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenSpriteVerified` | 强校验 | 119 | 状态记录 |
| `BkRenLodFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpritePooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpritePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodFast());
var entity = prefab.Instantiate(scene, "SpritePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpritePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpritePooled
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSpritePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenSpriteCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenSplatCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenLodPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodPooled());
var entity = prefab.Instantiate(scene, "SpriteBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteBatched
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenSpriteBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenSpriteStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenSplatFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenLodBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodBatched());
var entity = prefab.Instantiate(scene, "SpriteCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteCached
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenSpriteCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenSpriteShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenSplatPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenLodCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCached());
var entity = prefab.Instantiate(scene, "SpriteStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteStreamed
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSpriteStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenSpriteDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenSplatBatched` | 批处理 | 75 | 状态记录 |
| `BkRenLodStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodStreamed());
var entity = prefab.Instantiate(scene, "SpriteShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteShared
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSpriteShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenSpriteIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenSplatCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenLodShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodShared());
var entity = prefab.Instantiate(scene, "SpriteDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteDeterministic
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenSpriteDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenSpriteVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenSplatStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenLodDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodDeterministic());
var entity = prefab.Instantiate(scene, "SpriteIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenSpriteIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SpriteVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Sprite 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSpriteVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenSplatCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenSplatShared` | 共享配置 | 64 | 状态记录 |
| `BkRenLodIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SpriteVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSpriteVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodIncremental());
var entity = prefab.Instantiate(scene, "SpriteVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSpriteVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSpriteVerified
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSpriteVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenSplatFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenSplatDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenLodVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodVerified());
var entity = prefab.Instantiate(scene, "SplatCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatCompact
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenSplatCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenSplatPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenSplatIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenOcclusionCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCompact());
var entity = prefab.Instantiate(scene, "SplatFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatFast
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSplatFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenSplatBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenSplatVerified` | 强校验 | 119 | 状态记录 |
| `BkRenOcclusionFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionFast());
var entity = prefab.Instantiate(scene, "SplatPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatPooled
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSplatPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenSplatCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenLodCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenOcclusionPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionPooled());
var entity = prefab.Instantiate(scene, "SplatBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatBatched
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenSplatBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenSplatStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenLodFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenOcclusionBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionBatched());
var entity = prefab.Instantiate(scene, "SplatCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatCached
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenSplatCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenSplatShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenLodPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenOcclusionCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCached());
var entity = prefab.Instantiate(scene, "SplatStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatStreamed
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSplatStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenSplatDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenLodBatched` | 批处理 | 75 | 状态记录 |
| `BkRenOcclusionStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed());
var entity = prefab.Instantiate(scene, "SplatShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatShared
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSplatShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenSplatIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenLodCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenOcclusionShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionShared());
var entity = prefab.Instantiate(scene, "SplatDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatDeterministic
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenSplatDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenSplatVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenLodStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenOcclusionDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic());
var entity = prefab.Instantiate(scene, "SplatIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenSplatIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `SplatVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Splat 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenSplatVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenLodCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenLodShared` | 共享配置 | 64 | 状态记录 |
| `BkRenOcclusionIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("SplatVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenSplatVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental());
var entity = prefab.Instantiate(scene, "SplatVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenSplatVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenSplatVerified
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenSplatVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenLodFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenLodDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenOcclusionVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionVerified());
var entity = prefab.Instantiate(scene, "LodCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenLodCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenLodPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenLodIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenTessellationCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCompact());
var entity = prefab.Instantiate(scene, "LodFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodFast
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLodFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenLodBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenLodVerified` | 强校验 | 119 | 状态记录 |
| `BkRenTessellationFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationFast());
var entity = prefab.Instantiate(scene, "LodPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLodPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenLodCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenOcclusionCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenTessellationPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationPooled());
var entity = prefab.Instantiate(scene, "LodBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenLodBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenLodStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenOcclusionFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenTessellationBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationBatched());
var entity = prefab.Instantiate(scene, "LodCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenLodCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenLodShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenOcclusionPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenTessellationCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCached());
var entity = prefab.Instantiate(scene, "LodStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLodStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenLodDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenOcclusionBatched` | 批处理 | 75 | 状态记录 |
| `BkRenTessellationStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationStreamed());
var entity = prefab.Instantiate(scene, "LodShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodShared
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLodShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenLodIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenOcclusionCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenTessellationShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationShared());
var entity = prefab.Instantiate(scene, "LodDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodDeterministic
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenLodDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenLodVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenOcclusionStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenTessellationDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic());
var entity = prefab.Instantiate(scene, "LodIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodIncremental
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenLodIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `LodVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Lod 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenLodVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenOcclusionCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenOcclusionShared` | 共享配置 | 64 | 状态记录 |
| `BkRenTessellationIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("LodVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenLodVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationIncremental());
var entity = prefab.Instantiate(scene, "LodVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenLodVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenLodVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenLodVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenOcclusionFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenOcclusionDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenTessellationVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationVerified());
var entity = prefab.Instantiate(scene, "OcclusionCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionCompact
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenOcclusionCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenOcclusionPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenOcclusionIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenBillboardCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCompact());
var entity = prefab.Instantiate(scene, "OcclusionFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionFast
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOcclusionFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenOcclusionBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenOcclusionVerified` | 强校验 | 119 | 状态记录 |
| `BkRenBillboardFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardFast());
var entity = prefab.Instantiate(scene, "OcclusionPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOcclusionPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenOcclusionCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenTessellationCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenBillboardPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardPooled());
var entity = prefab.Instantiate(scene, "OcclusionBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenOcclusionBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenOcclusionStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenTessellationFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenBillboardBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardBatched());
var entity = prefab.Instantiate(scene, "OcclusionCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenOcclusionCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenOcclusionShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenTessellationPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenBillboardCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCached());
var entity = prefab.Instantiate(scene, "OcclusionStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionStreamed
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOcclusionStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenOcclusionDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenTessellationBatched` | 批处理 | 75 | 状态记录 |
| `BkRenBillboardStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardStreamed());
var entity = prefab.Instantiate(scene, "OcclusionShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionShared
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOcclusionShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenOcclusionIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenTessellationCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenBillboardShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardShared());
var entity = prefab.Instantiate(scene, "OcclusionDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionDeterministic
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenOcclusionDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenOcclusionVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenTessellationStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenBillboardDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic());
var entity = prefab.Instantiate(scene, "OcclusionIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionIncremental
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenOcclusionIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OcclusionVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Occlusion 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOcclusionVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenTessellationCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenTessellationShared` | 共享配置 | 64 | 状态记录 |
| `BkRenBillboardIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OcclusionVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOcclusionVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardIncremental());
var entity = prefab.Instantiate(scene, "OcclusionVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOcclusionVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOcclusionVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOcclusionVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenTessellationFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenTessellationDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenBillboardVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardVerified());
var entity = prefab.Instantiate(scene, "TessellationCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTessellationCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenTessellationPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenTessellationIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenTrailCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCompact());
var entity = prefab.Instantiate(scene, "TessellationFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationFast
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTessellationFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenTessellationBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenTessellationVerified` | 强校验 | 119 | 状态记录 |
| `BkRenTrailFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailFast());
var entity = prefab.Instantiate(scene, "TessellationPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationPooled
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTessellationPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenTessellationCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenBillboardCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenTrailPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailPooled());
var entity = prefab.Instantiate(scene, "TessellationBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationBatched
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenTessellationBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenTessellationStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenBillboardFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenTrailBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailBatched());
var entity = prefab.Instantiate(scene, "TessellationCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTessellationCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenTessellationShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenBillboardPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenTrailCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCached());
var entity = prefab.Instantiate(scene, "TessellationStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTessellationStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenTessellationDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenBillboardBatched` | 批处理 | 75 | 状态记录 |
| `BkRenTrailStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailStreamed());
var entity = prefab.Instantiate(scene, "TessellationShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationShared
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTessellationShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenTessellationIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenBillboardCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenTrailShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailShared());
var entity = prefab.Instantiate(scene, "TessellationDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationDeterministic
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTessellationDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenTessellationVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenBillboardStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenTrailDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailDeterministic());
var entity = prefab.Instantiate(scene, "TessellationIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenTessellationIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TessellationVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Tessellation 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTessellationVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenBillboardCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenBillboardShared` | 共享配置 | 64 | 状态记录 |
| `BkRenTrailIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TessellationVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTessellationVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailIncremental());
var entity = prefab.Instantiate(scene, "TessellationVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTessellationVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTessellationVerified
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTessellationVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenBillboardFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenBillboardDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenTrailVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailVerified());
var entity = prefab.Instantiate(scene, "BillboardCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenBillboardCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenBillboardPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenBillboardIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenOutlineCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCompact());
var entity = prefab.Instantiate(scene, "BillboardFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenBillboardFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenBillboardBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenBillboardVerified` | 强校验 | 119 | 状态记录 |
| `BkRenOutlineFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineFast());
var entity = prefab.Instantiate(scene, "BillboardPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardPooled
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenBillboardPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenBillboardCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenTrailCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenOutlinePooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlinePooled());
var entity = prefab.Instantiate(scene, "BillboardBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardBatched
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenBillboardBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenBillboardStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenTrailFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenOutlineBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineBatched());
var entity = prefab.Instantiate(scene, "BillboardCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardCached
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenBillboardCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenBillboardShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenTrailPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenOutlineCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCached());
var entity = prefab.Instantiate(scene, "BillboardStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardStreamed
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenBillboardStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenBillboardDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenTrailBatched` | 批处理 | 75 | 状态记录 |
| `BkRenOutlineStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineStreamed());
var entity = prefab.Instantiate(scene, "BillboardShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardShared
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenBillboardShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenBillboardIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenTrailCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenOutlineShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineShared());
var entity = prefab.Instantiate(scene, "BillboardDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardDeterministic
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenBillboardDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenBillboardVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenTrailStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenOutlineDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic());
var entity = prefab.Instantiate(scene, "BillboardIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenBillboardIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `BillboardVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Billboard 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenBillboardVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenTrailCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenTrailShared` | 共享配置 | 64 | 状态记录 |
| `BkRenOutlineIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("BillboardVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenBillboardVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineIncremental());
var entity = prefab.Instantiate(scene, "BillboardVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenBillboardVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenBillboardVerified
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenBillboardVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenTrailFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenTrailDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenOutlineVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineVerified());
var entity = prefab.Instantiate(scene, "TrailCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailCompact
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTrailCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenTrailPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenTrailIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenTransparencyCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCompact());
var entity = prefab.Instantiate(scene, "TrailFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailFast
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTrailFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenTrailBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenTrailVerified` | 强校验 | 119 | 状态记录 |
| `BkRenTransparencyFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyFast());
var entity = prefab.Instantiate(scene, "TrailPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailPooled
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTrailPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenTrailCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenOutlineCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenTransparencyPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyPooled());
var entity = prefab.Instantiate(scene, "TrailBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailBatched
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenTrailBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenTrailStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenOutlineFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenTransparencyBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyBatched());
var entity = prefab.Instantiate(scene, "TrailCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTrailCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenTrailShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenOutlinePooled` | 池化复用 | 91 | 状态记录 |
| `BkRenTransparencyCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlinePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCached());
var entity = prefab.Instantiate(scene, "TrailStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailStreamed
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTrailStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenTrailDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenOutlineBatched` | 批处理 | 75 | 状态记录 |
| `BkRenTransparencyStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed());
var entity = prefab.Instantiate(scene, "TrailShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailShared
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTrailShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenTrailIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenOutlineCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenTransparencyShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyShared());
var entity = prefab.Instantiate(scene, "TrailDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailDeterministic
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTrailDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenTrailVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenOutlineStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenTransparencyDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic());
var entity = prefab.Instantiate(scene, "TrailIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailIncremental
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenTrailIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TrailVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Trail 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTrailVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenOutlineCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenOutlineShared` | 共享配置 | 64 | 状态记录 |
| `BkRenTransparencyIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TrailVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTrailVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental());
var entity = prefab.Instantiate(scene, "TrailVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTrailVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTrailVerified
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTrailVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenOutlineFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenOutlineDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenTransparencyVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyVerified());
var entity = prefab.Instantiate(scene, "OutlineCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineCompact
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenOutlineCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenOutlinePooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenOutlineIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenTonemapCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlinePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCompact());
var entity = prefab.Instantiate(scene, "OutlineFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineFast
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOutlineFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlinePooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlinePooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenOutlineBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenOutlineVerified` | 强校验 | 119 | 状态记录 |
| `BkRenTonemapFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlinePooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlinePooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapFast());
var entity = prefab.Instantiate(scene, "OutlinePooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlinePooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlinePooled
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOutlinePooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenOutlineCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenTransparencyCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenTonemapPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapPooled());
var entity = prefab.Instantiate(scene, "OutlineBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineBatched
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenOutlineBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenOutlineStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenTransparencyFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenTonemapBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapBatched());
var entity = prefab.Instantiate(scene, "OutlineCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineCached
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenOutlineCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenOutlineShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenTransparencyPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenTonemapCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCached());
var entity = prefab.Instantiate(scene, "OutlineStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineStreamed
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOutlineStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenOutlineDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenTransparencyBatched` | 批处理 | 75 | 状态记录 |
| `BkRenTonemapStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapStreamed());
var entity = prefab.Instantiate(scene, "OutlineShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineShared
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOutlineShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenOutlineIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenTransparencyCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenTonemapShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapShared());
var entity = prefab.Instantiate(scene, "OutlineDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineDeterministic
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenOutlineDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenOutlineVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenTransparencyStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenTonemapDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic());
var entity = prefab.Instantiate(scene, "OutlineIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineIncremental
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenOutlineIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `OutlineVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Outline 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenOutlineVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenTransparencyCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenTransparencyShared` | 共享配置 | 64 | 状态记录 |
| `BkRenTonemapIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("OutlineVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenOutlineVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapIncremental());
var entity = prefab.Instantiate(scene, "OutlineVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenOutlineVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenOutlineVerified
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenOutlineVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenTransparencyFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenTransparencyDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenTonemapVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapVerified());
var entity = prefab.Instantiate(scene, "TransparencyCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyCompact
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTransparencyCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenTransparencyPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenTransparencyIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenMeshCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCompact());
var entity = prefab.Instantiate(scene, "TransparencyFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyFast
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTransparencyFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenTransparencyBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenTransparencyVerified` | 强校验 | 119 | 状态记录 |
| `BkRenMeshFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshFast());
var entity = prefab.Instantiate(scene, "TransparencyPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTransparencyPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenTransparencyCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenTonemapCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenMeshPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshPooled());
var entity = prefab.Instantiate(scene, "TransparencyBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyBatched
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenTransparencyBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenTransparencyStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenTonemapFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenMeshBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshBatched());
var entity = prefab.Instantiate(scene, "TransparencyCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTransparencyCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenTransparencyShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenTonemapPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenMeshCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCached());
var entity = prefab.Instantiate(scene, "TransparencyStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyStreamed
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTransparencyStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenTransparencyDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenTonemapBatched` | 批处理 | 75 | 状态记录 |
| `BkRenMeshStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshStreamed());
var entity = prefab.Instantiate(scene, "TransparencyShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyShared
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTransparencyShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenTransparencyIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenTonemapCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenMeshShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshShared());
var entity = prefab.Instantiate(scene, "TransparencyDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyDeterministic
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTransparencyDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenTransparencyVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenTonemapStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenMeshDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshDeterministic());
var entity = prefab.Instantiate(scene, "TransparencyIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyIncremental
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenTransparencyIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TransparencyVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Transparency 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTransparencyVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenTonemapCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenTonemapShared` | 共享配置 | 64 | 状态记录 |
| `BkRenMeshIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TransparencyVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTransparencyVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshIncremental());
var entity = prefab.Instantiate(scene, "TransparencyVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTransparencyVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTransparencyVerified
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTransparencyVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapCompact`

**目标**：用「紧凑布局」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapCompact` | 紧凑布局 | 69 | 主功能块：字段裁剪为最小集，适合海量实体的内存敏感场景 |
| `BkRenTonemapFast` | 热路径优先 | 77 | 辅助输入 |
| `BkRenTonemapDeterministic` | 确定性 | 77 | 状态记录 |
| `BkRenMeshVerified` | 强校验 | 119 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapCompact");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshVerified());
var entity = prefab.Instantiate(scene, "TonemapCompact");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapCompact), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapCompact
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
PackFlags=0
```

**预算合计**

- 主块 69 ticks + 辅助 77 + 77 + 119 = **342 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.052%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTonemapCompact.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「紧凑布局」：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapFast`

**目标**：用「热路径优先」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapFast` | 热路径优先 | 77 | 主功能块：内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| `BkRenTonemapPooled` | 池化复用 | 91 | 辅助输入 |
| `BkRenTonemapIncremental` | 增量更新 | 75 | 状态记录 |
| `BkRenMaterialCompact` | 紧凑布局 | 69 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapFast");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCompact());
var entity = prefab.Instantiate(scene, "TonemapFast");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapFast), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

**预算合计**

- 主块 77 ticks + 辅助 91 + 75 + 69 = **312 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.872%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTonemapFast.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「热路径优先」：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapPooled`

**目标**：用「池化复用」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapPooled` | 池化复用 | 91 | 主功能块：实例由 BrickPool 复用，避免逐帧托管分配 |
| `BkRenTonemapBatched` | 批处理 | 75 | 辅助输入 |
| `BkRenTonemapVerified` | 强校验 | 119 | 状态记录 |
| `BkRenMaterialFast` | 热路径优先 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapPooled");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialFast());
var entity = prefab.Instantiate(scene, "TonemapPooled");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapPooled), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapPooled
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
PoolId=0
```

**预算合计**

- 主块 91 ticks + 辅助 75 + 119 + 77 = **362 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.172%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTonemapPooled.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「池化复用」：实例由 BrickPool 复用，避免逐帧托管分配。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapBatched`

**目标**：用「批处理」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapBatched` | 批处理 | 75 | 主功能块：按批合并更新，摊薄每实体调度开销 |
| `BkRenTonemapCached` | 缓存结果 | 95 | 辅助输入 |
| `BkRenMeshCompact` | 紧凑布局 | 69 | 状态记录 |
| `BkRenMaterialPooled` | 池化复用 | 91 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapBatched");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialPooled());
var entity = prefab.Instantiate(scene, "TonemapBatched");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapBatched), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapBatched
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
BatchSize=64
```

**预算合计**

- 主块 75 ticks + 辅助 95 + 69 + 91 = **330 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.98%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `24` 字节。

**验证清单**

1. `BkRenTonemapBatched.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「批处理」：按批合并更新，摊薄每实体调度开销。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapCached`

**目标**：用「缓存结果」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapCached` | 缓存结果 | 95 | 主功能块：缓存派生值，仅在脏标记变化时重算 |
| `BkRenTonemapStreamed` | 流式加载 | 99 | 辅助输入 |
| `BkRenMeshFast` | 热路径优先 | 77 | 状态记录 |
| `BkRenMaterialBatched` | 批处理 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapCached");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshFast());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialBatched());
var entity = prefab.Instantiate(scene, "TonemapCached");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapCached), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

**预算合计**

- 主块 95 ticks + 辅助 99 + 77 + 75 = **346 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.076%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `344` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTonemapCached.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「缓存结果」：缓存派生值，仅在脏标记变化时重算。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapStreamed`

**目标**：用「流式加载」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapStreamed` | 流式加载 | 99 | 主功能块：字段按块读写，适配流式资产与分帧加载 |
| `BkRenTonemapShared` | 共享配置 | 64 | 辅助输入 |
| `BkRenMeshPooled` | 池化复用 | 91 | 状态记录 |
| `BkRenMaterialCached` | 缓存结果 | 95 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapStreamed");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshPooled());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialCached());
var entity = prefab.Instantiate(scene, "TonemapStreamed");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapStreamed), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapStreamed
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
ChunkBytes=4096
```

**预算合计**

- 主块 99 ticks + 辅助 64 + 91 + 95 = **349 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.094%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTonemapStreamed.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「流式加载」：字段按块读写，适配流式资产与分帧加载。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapShared`

**目标**：用「共享配置」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapShared` | 共享配置 | 64 | 主功能块：多实体共享同一份只读配置，降低内存占用 |
| `BkRenTonemapDeterministic` | 确定性 | 77 | 辅助输入 |
| `BkRenMeshBatched` | 批处理 | 75 | 状态记录 |
| `BkRenMaterialStreamed` | 流式加载 | 99 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapShared");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshBatched());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialStreamed());
var entity = prefab.Instantiate(scene, "TonemapShared");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapShared), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapShared
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
RefCount=1
```

**预算合计**

- 主块 64 ticks + 辅助 77 + 75 + 99 = **315 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.89%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `336` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTonemapShared.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「共享配置」：多实体共享同一份只读配置，降低内存占用。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapDeterministic`

**目标**：用「确定性」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapDeterministic` | 确定性 | 77 | 主功能块：固定步长与定点顺序，用于回放与网络同步 |
| `BkRenTonemapIncremental` | 增量更新 | 75 | 辅助输入 |
| `BkRenMeshCached` | 缓存结果 | 95 | 状态记录 |
| `BkRenMaterialShared` | 共享配置 | 64 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapDeterministic");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCached());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialShared());
var entity = prefab.Instantiate(scene, "TonemapDeterministic");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapDeterministic
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
StepIndex=0
```

**预算合计**

- 主块 77 ticks + 辅助 75 + 95 + 64 = **311 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.866%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `72` 字节。

**验证清单**

1. `BkRenTonemapDeterministic.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「确定性」：固定步长与定点顺序，用于回放与网络同步。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapIncremental`

**目标**：用「增量更新」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapIncremental` | 增量更新 | 75 | 主功能块：只处理变更集，避免全量遍历 |
| `BkRenTonemapVerified` | 强校验 | 119 | 辅助输入 |
| `BkRenMeshStreamed` | 流式加载 | 99 | 状态记录 |
| `BkRenMaterialDeterministic` | 确定性 | 77 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapIncremental");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapIncremental());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshStreamed());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic());
var entity = prefab.Instantiate(scene, "TonemapIncremental");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapIncremental), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

**预算合计**

- 主块 75 ticks + 辅助 119 + 99 + 77 = **370 ticks**（登记值）。
- 占 16667 ticks 帧预算 `2.22%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `328` 字节；每次分配 `96` 字节。

**验证清单**

1. `BkRenTonemapIncremental.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「增量更新」：只处理变更集，避免全量遍历。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

### 场景 `TonemapVerified`

**目标**：用「强校验」策略搭建 Rendering 域的 Tonemap 功能块，并保持登记预算可核算。

**所需积木**

| 组件 | 变体 | 登记 ticks | 作用 |
| --- | --- | ---: | --- |
| `BkRenTonemapVerified` | 强校验 | 119 | 主功能块：逐字段范围与一致性校验，用于编辑器与调试构建 |
| `BkRenMeshCompact` | 紧凑布局 | 69 | 辅助输入 |
| `BkRenMeshShared` | 共享配置 | 64 | 状态记录 |
| `BkRenMaterialIncremental` | 增量更新 | 75 | 诊断观测 |

**搭建步骤**

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var prefab = new YamaEngine.Bricks.BrickPrefab("TonemapVerified");
prefab.With(new YamaEngine.Bricks.Rendering.BkRenTonemapVerified());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshCompact());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMeshShared());
prefab.With(new YamaEngine.Bricks.Rendering.BkRenMaterialIncremental());
var entity = prefab.Instantiate(scene, "TonemapVerified");
// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason
for (int i = 0; i < entity.Components.Count; i++)
    entity.Components[i].Validate(out var reason);
int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Rendering.BkRenTonemapVerified), 16667);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）

```text
kind=BkRenTonemapVerified
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
Checksum=0
```

**预算合计**

- 主块 119 ticks + 辅助 69 + 64 + 75 = **327 ticks**（登记值）。
- 占 16667 ticks 帧预算 `1.962%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。
- 托管内存 `320` 字节；每次分配 `48` 字节。

**验证清单**

1. `BkRenTonemapVerified.Validate` 用目录默认值返回 true；
2. `Clone` 后两实例的字段可独立修改；
3. `SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；
4. `ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；
5. `BrickCostVisitor` 聚合的 ticks 等于上表预算合计；
6. `BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；
7. `BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；
8. `BrickPool.Rent/Return` 复用实例，Created 计数不增长；
9. `BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；
10. 对应回归用例 `TestBrick_Rendering_*Contract` 与 `*CloneSerialize`。

**开销优化提示**

- 当前变体「强校验」：逐字段范围与一致性校验，用于编辑器与调试构建。
- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。
- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。
- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。

---

