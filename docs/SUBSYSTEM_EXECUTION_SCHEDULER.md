# 子系统执行调度器（分帧预算 / 批处理 / 账本）

> 由 `scripts/gen_execution_scheduler.py` 生成；数据快照 `docs/subsystem_execution_scheduler_manifest.json`。
> 数据来自两层真实执行清单（执行计划 1 + 深度执行层），不手工填数。

## 这层解决什么

前两层解决了「登记面 → 真实执行」，但执行仍是 `ExecuteAll()` 一次性顺序跑完。
本层把 616 条真实执行接入**类 Unity 搭积木 + 分帧预算切片 + 字段级开销台账**的开发逻辑：
- 每条按 `kind` 登记预算 ticks（与 Brick Kit 的 `BrickCost` 同为登记口径）；
- `Tick()` 按域序推进游标，一帧内累计预算不超过 `BudgetPerFrame`，放不下则登记一次 `skipped` 并停在本帧；
- 账本逐行记录 `index / name / domain / kind / budgetTicks / frame / result`，提供 `KindTicks()` / `DomainTicks()` 聚合；
- `IsWithinBudget(out reason)` 做超额判定，`RunToCompletion()` 推进到底，**异常原样抛出**。

- 总条目 **616**（执行计划 1 150 + 深度层 466），登记总预算 **1825 ticks**，覆盖 **37 个域**
- 方式分布：{'ctor': 27, 'field': 17, 'method': 42, 'prop': 4, 'component': 60, 'sm': 39, 'im': 327, 'ip': 100}

## 登记预算表

| 方式 | 预算 ticks | 说明 |
| --- | ---: | --- |
| `component` | 8 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `ctor` | 3 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `field` | 1 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `im` | 3 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `ip` | 1 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `method` | 2 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `prop` | 1 | 按执行方式登记的切片开销，不是 CPU 实测周期 |
| `sm` | 2 | 按执行方式登记的切片开销，不是 CPU 实测周期 |

## 提供的框架入口

| API | 作用 |
| --- | --- |
| `ExecuteAt(int)` | 跨两层按下标取真实执行结果，越界返回空串 |
| `Tick()` | 消耗一帧预算，返回本帧条目数 |
| `RunToCompletion()` | 推进到底，返回帧数 |
| `Ledger` / `DomainTicks` / `KindTicks()` | 逐行账本与两级聚合 |
| `IsWithinBudget(out reason)` / `Verify(out reason)` | 超额判定与自校验 |
| `Diagnostics()` | 条目、游标、帧、账本行、跳过数、预算内 |

## 口径边界

- **预算是登记值**，用于切片与断言；仓库仍无公开性能/出图实测数据，不宣称帧率或耗时优化。
- 调度器属于**执行驱动链**（审计 A1b），不是业务管线每帧循环；审计器已把它纳入执行驱动面单列披露。
- 登录账本的结果是执行摘要字符串，不是出图或画质数据。

## 再生

```bash
python3 scripts/gen_runtime_deep.py --collect
python3 scripts/gen_runtime_deep.py
python3 scripts/gen_execution_scheduler.py
python3 scripts/effective_code_audit.py
```
