# 开销优化与预算治理

> 手写指南。说明 `docs/brick-kit/budget/` 与 `performance/OPTIMIZATION_MATRIX.md` 的口径和使用方式。

## 三层账本

1. **字段级**：`docs/brick-kit/budget/<域>.md` 的「字段级开销账」按字段类型登记字节与校验成本。
2. **组件级**：`BrickCost`（CpuTicks / ManagedBytes / AllocBytes），由目录公式确定性计算。
3. **场景级**：`BrickScene.TotalCost()`、`BrickBudgetLedger`、`BrickDiagnostics.Describe` 聚合。

## 变体即开销档位

| 变体 | 主要省什么 | 代价 |
| --- | --- | --- |
| Compact | 托管内存 | 可配置字段更少 |
| Fast | 热路径稳定 | 校验与配置灵活性下降 |
| Pooled / Compact / Shared / Batched | 分配字节为 0 | 需要池生命周期管理 |
| Cached | 重复派生计算 | 需要脏标记正确性 |
| Streamed | 单帧加载峰值 | 状态机更复杂 |
| Incremental | 全量遍历 | 依赖 DirtyMask 准确 |
| Verified | 排查成本 | 逐字段校验和开销更高 |
| Deterministic | 回放/同步排障 | 固定步长，不能跳步 |

## 预算切片的判定链

`EstimateCost()` → `BrickBatchScheduler.TryConsume()` / `BrickScene.TickBudgeted()`
→ `BrickBudgetLedger.OverBudget()` → `BrickDiagnostics.Describe()` 报告。
四步用的是同一个 `BrickCost` 登记值，因此「代码判定」与「文档台账」不会出现两套口径。

## 回归保护

`YamaEngine.Tests/BrickKitTests.cs` 把登记 ticks、托管字节、分配字节、字段数、
序列化往返、克隆独立性与策略行为都写成断言；目录一改而生成器没重跑，CI 会红灯。
`docs/brick-kit/regression/` 是同一套断言的可读清单。

## 已知边界

- 预算是登记模型，不是剖析器结果；真实热点仍需采样与真机测量。
- 84 组近似重复实现、44 类警告抑制、1414 个编译错误历史等工程债并未因预算治理消失。
- 主管线接线（ReSTIR/SVGF/PathTracer）、0xC0000005 根因与性能基线仍是独立待办。
