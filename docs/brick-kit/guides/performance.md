# 性能优化指南（热路径、缓存与分配）

> 手写指南。所有数值口径均为**登记预算**，用于预算切片与回归断言；不是真机性能实测。

## 先分清两种成本

1. **托管分配**：逐帧 `new`、闭包、LINQ、迭代器、反射序列化，会推高 GC 压力。
2. **计算与遍历**：全量扫描、重复求解、未缓存的派生值，会推高单帧 CPU 时间。

Brick Kit 对两者分别处理，并且都提供可核对的登记量（`BrickCost`、`BrickBudgetLedger`）。

## 零分配热路径的具体做法

| 做法 | 代码位置 | 避免的东西 |
| --- | --- | --- |
| 实体池 | `BrickScene._pool` (`Stack<BrickEntity>`) | 逐帧 new 实体 |
| 查询缓存 | `BrickScene._byType` | 重复全表扫描与临时列表 |
| 可复用缓冲 | `FillScratch` + `_scratch` | 每次查询的结果列表 |
| ref struct 游标 | `BrickCursor` | 委托闭包 / 迭代器分配 |
| 接口访问者 | `IBrickVisitor` / `BrickCostVisitor` | Action 闭包 |
| 纯字段计数 | `BrickHotPathCounter` | 锁与采样对象分配 |
| 手写序列化 | `BrickWriter` | 反射与临时对象图 |

注意 `BrickWriter` 内部用 `StringBuilder`，属于搭建/存档路径；
逐帧更新不调用序列化，避免把字符串成本带进热路径。

## 缓存友好与批处理

- `Query(Type)` 的结果按类型聚合，减少跨组件的类型判断次数。
- `Batched` 变体把同构组件合并成批，`BrickBatchScheduler` 把超出帧预算的工作推到后续帧。
- `Cached` 变体只在 `CacheVersion` / 脏标记变化时重算派生值。
- `Incremental` 变体配合 `BrickChangeSet`，只遍历 `DirtyMask` 命中的实体。

## 分帧预算切片

```csharp
var sched = new YamaEngine.Bricks.BrickBatchScheduler();
sched.BeginFrame(16667);
foreach (var cost in costs)
    if (!sched.TryConsume(cost)) { /* 计入 DeferredCount，下一帧再处理 */ }
```

`BrickScene.TickBudgeted` 是同一逻辑在场景侧的封装：逐组件累加登记 ticks，
`used + cost > frameTicks` 即停止并记录 `LastUsedTicks`。这能削平单帧尖峰，
但**不降低总工作量**——它把工作挪到后续帧，属于调度优化而非算法优化。

## 预算登记与告警

`BrickBudgetLedger.Record` 聚合 ticks / 托管字节 / 分配字节，`OverBudget` 判超额，
`FrameShare` 给出登记占比；`BrickDiagnostics.Describe` 把场景结构与预算汇成可解析文本，
`BrickReader` 可直接读回。所有数字都能与 `docs/brick-kit/CATALOG.json` 逐条核对。

## 不要做的事

- 不要把登记 ticks 当成 CPU 周期或毫秒发布。
- 不要在没有真机基线的情况下宣称帧率提升；本仓库目前无公开性能/出图数据。
- 不要为「零分配」把编辑器侧的可读性全部牺牲；`BrickPrefab`、字段提示与校验是给人用的。
