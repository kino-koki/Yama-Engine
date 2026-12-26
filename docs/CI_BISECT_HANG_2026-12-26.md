# CI 挂起定位：EngineApplication.Run（2026-12-26）

## 背景

`280f912` 的 CI run 401 首次让深度执行层通过 Build，但 Test 步骤从
05:24:52Z 起持续 in_progress 超过 10 分钟（历史绿灯基线 run 396 的 Test 仅需 26 秒）。
绿灯基线 `dfa2b93` 当时**深度层尚未提交**，所以这是深度层第一次真正跑进 Test 步骤。
job log 受 Azure Blob 403 阻挡，本地无 .NET SDK，无法本地复现。

## 方法：分段探针 + PR 并发 CI

`SubsystemExecutionDeep.cs` 已有 `ProbeFrom` / `ProbeTo` 守卫，被跳过的条目返回
`"skipped"`（长度 > 0），分段测试的断言 `r.Length > 0` 仍成立，可安全二分。
`build.yml` 的 push 只触发 main/master/develop，故改用 `pull_request` 事件并发触发。

| 轮次 | 分段 | 结论 |
| --- | --- | --- |
| 1（run 402–409） | 372 条分 8 段，每段 47 条 | 仅 `[94,141)`（run 404 / probe/depth-2）Test 步骤挂起；`[188,235)` 全绿；其余段快速 failure（probe 守卫引起，非挂起） |
| 2（run 410–415） | `[94,141)` 分 6 段，每段 8 条 | 仅 `[118,126)`（run 413 / probe/d94-3）挂起 |
| 3（run 416–423） | `[118,126)` 逐条 | 仅 **119 `YamaEngine.EngineApplication.Run#0`**（run 417 / probe/one-119）Test 步骤挂起；其余 7 条 Build/Test/Smoke 全 success |

## 根因

`EngineApplication.Run()` 的方法体是 `Initialize(); MainLoop(); Shutdown();`——短、无
BAD 关键词，能通过静态安全筛选；但 `MainLoop()` 是 Win32 窗口 + 引擎主循环，调用后
`dotnet test` 进程永不退出。这是**静态筛选看不到间接副作用**的深度缺陷，不是编译错误。

## 修复

`scripts/gen_runtime_deep.py` 新增：

- `EXCLUDE_MEMBERS`：显式登记 `YamaEngine.EngineApplication.Run`（带上述 CI 证据），
  scan 阶段不再生成该条目；
- `INDIRECT_HOST_CALL`：方法体内出现 `MainLoop(` / `RunLoop(` / `Application.Run(` /
  `StartMessagePump(` / `MessageLoop(` 即排除，防止同类宿主入口回归；
- 排除在 scan 内完成，下游清单、调度器、审计、验收、文档由 `regen_all.py` 同源再生。

## 诚实代价

| 指标 | 修复前（280f912） | 修复后 |
| --- | ---: | ---: |
| 深度层条目 | 372 | **371** |
| 两层总执行条目 | 522 | **521** |
| 强有效代码 A1+T | 962,946 | **962,241** |
| 广口径 A+T | 974,040 | **973,804** |
| A2 登记面 | 10,896 | **11,563** |

不为凑深度保留一条会让门禁挂死的条目。

## 清理

探针分支 `probe/depth-*`、`probe/d94-*`、`probe/one-*` 与 PR #1–#22 在定位完成后关闭并删除；
挂起的 run 401 / 417 主动取消。
