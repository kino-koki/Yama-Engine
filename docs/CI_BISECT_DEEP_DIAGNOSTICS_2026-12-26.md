# 深度执行层诊断二分（2026-12-26）

## 背景与限制

`75a8589` 让 `SubsystemExecutionDeep.Execute` 把异常转成结构化 `ERR:<类型>:<消息>` 诊断，
并新增 `TestDeepNoDiagnostics` 断言诊断条目数必须为 0。这样"编译通过但运行时抛异常"的条目
不会再被静态计数成强有效代码。但 cloud run 480 的 Test 仍 failure，且：

- job log 受 Azure Blob 403 阻挡（`productionresultssa*.blob.core.windows.net` 策略拒绝）；
- `test-results` artifact 同样 403；
- check-run annotations 只有 2 条（Node.js 20 弃用警告 + `Process completed with exit code 1`），
  `Console.Error.WriteLine("::error::DEEPFAIL ...")` 没有被 xUnit 适配层转成注解；
- 沙盒无 .NET SDK 且安装源 403，无法本地复现。

因此采用**已有的 `ProbeFrom`/`ProbeTo` 守卫 + PR 并发 CI** 做可判定二分。被守卫跳过的条目返回
`"skipped"`（长度 > 0），分段测试断言 `r.Length > 0` 仍成立；`build.yml` 的 push 只触发
main/master/develop，故用 `pull_request` 事件触发探针。

## 判定链

| 轮次 | 分段 | run | 结论 |
| --- | --- | --- | --- |
| 前缀 | 8 个前缀 `[0,k)`，k=47..371 | 425–432 | 全部 failure；定位到 `[0,47)` 已含失败条目 |
| 段级 | 371 条分 47 段，每段 8 条 | 433–479 | 失败段 `[0,1,3,4,6,7,19,31,33,37,40,41]` 共 12 段；其余 35 段 Build/Test/Smoke 全绿 |
| 单条 | 12 个失败段 × 8 条 = 96 条逐条 | 480+ | 21 条失败、75 条通过 |

**唯一失败集合（21 条）**，全部为"静态可编译、运行时抛诊断"：

| 类别 | 条目 |
| --- | --- |
| 导入器读不存在的文件 | `AlembicImporterAdapter.Import#0`、`AnimationImporterAdapter.Import#0`、`PLYImporterAdapter.Import#0`、`STLImporterAdapter.Import#0` |
| MetaSound 图未初始化 / 音频缓冲状态 | `MetaSoundGraphInstance.ReadInput#2`、`MetaSoundGraphInstance.Eval#3`、`MetaSoundVoice.ReadSamples#5`、`MetaSoundVoice.RenderInto#6`、`MetaSoundVoice.RenderToClip#7` |
| 宿主绘制 / 调试 | `EnhancedSightSense.DebugDraw#7`、`EnhancedHearingSense.DebugDraw#9` |
| 数组长度不足 / 索引越界 | `YrVolumeConstraint.Volume#0`、`YrVolumeConstraint.Gradients#2`、`HZBBuilder.SampleDepth#1` |
| 线程 / 调度器状态 | `AsyncComputeManager.Stop#1`、`GetStats#2`、`Dispose#3`、`ComputeQueue#4`、`GraphScheduler#5` |
| 其余语义前置条件 | `NpcDecisionSystem.RegisterNpc#3`、`UnityFixedJoint.Create#0` |

35 个绿灯段（275 条）+ 75 条绿灯单条 = **350 条有 CI 绿灯证据的真实成功执行**。
`CI_EXCLUDED_ENTRIES` 以稳定名称（每文件 `#k` 序号）固化这 21 条，排除必须在命名之后进行，
否则序号漂移会让证据表与实际条目错位。

## 修复与代价

`gen_runtime_deep.py` 新增 `CI_EXCLUDED_ENTRIES`、`skipped['CI 实测诊断排除']` 与
`'CI 全文件排除'` 计数；`regen_all.py` 同源再生所有下游清单、调度器、审计、验收与文档。

| 指标 | 排除前 | 排除后 |
| --- | ---: | ---: |
| 深度层条目 | 371 | **350** |
| 深度层覆盖 | 74 文件 / 40,286 行 | **73 文件 / 39,840 行** |
| 两层总执行条目 | 521 | **500** |
| 强有效代码 A1+T | 962,241 | **961,723** |
| 广口径 A+T | 973,804 | **973,732** |
| A2 登记面 | 11,563 | **12,009** |

不为凑深度把"调用即抛异常"的条目算作有效代码。诊断机制继续保留：`TestDeepNoDiagnostics`
断言 0 条 ERR，任何后续回归仍会直接判红。

## 清理

探针分支 `probe/prefix-*`、`probe/seg-*`、`probe/i-*` 与对应 PR 在定位完成后关闭并删除。

## 追加：trx 注解回读尝试与证伪（2026-12-26）

为摆脱"红灯只有一条 `Process completed with exit code 1` 注解"的盲区，尝试在
`Directory.Build.props` 加 `AfterTargets="VSTest"` 的 `SurfaceTrxFailures` target：
读 `--logger trx` 产出的 trx，把失败用例以 `::error::TRXFAIL <name> -> <message>`
工作流命令输出，期望转成 check-run annotation。两种实现都实测证伪：

| 实现 | 探针 run | 结果 |
| --- | --- | --- |
| 内联 PowerShell 命令（含 XmlNamespaceManager / 工作流命令转义） | 579 | 注解仍只有 2 条（Node20 警告 + exit code 1） |
| 独立 `ci/surface_trx_failures.ps1` + `StandardOutputImportance="High"` | 580 | 同上，无 TRXFAIL |

结论：MSBuild `<Exec>` 的输出经 `dotnet test` 的 MSBuild 层捕获后不再以行首工作流命令形式
到达 step stdout；此环境同时缺 job log（403）、artifact（403）与 workflow 写权限
（token 无 `workflow` scope），**CI 内部诊断量不可回读**这一限制未解除。
失败定位继续采用已验证的 `ProbeFrom/ProbeTo` + PR 并发 CI 二分，不做猜测式修复。
探针分支 `diag/trx-probe` 与 PR #174 已关闭删除。

`final_quality_audit.py` 的抽样覆盖全量证据缺陷（同批发现）已真实修复：抽样只写
`artifacts/`，`docs/final_quality_audit.json` 与 `FINAL_QUALITY_AUDIT.md` 只由 `--full` 生成。

## 追加 2：raw stdout fd 1 尝试与第三次证伪（2026-12-26）

第三种机制：怀疑 xUnit 2 把 `Console.Out/Error` 重定向到测试输出捕获器，导致
`::error::DEEPFAIL` 工作流命令到不了 step stdout。于是在 `XunitAdapter.RunTestCase`
的 catch 里用 `new StreamWriter(Console.OpenStandardOutput())` **绕过 `Console.SetOut`
直接写 fd 1**，把 `TargetInvocationException.InnerException` 的类型与消息以
工作流命令输出（转义 `%`/CR/LF、限长 600、诊断失败不影响 throw）。

| 实现 | 探针 run | 注解结果 |
| --- | --- | --- |
| raw stdout fd 1 + 隔离测试 `NpcRuntimeRegression.cs`（13 个 Test*） | 583 | 仍只有 2 条（Node20 警告 + exit code 1），无 DEEPFAIL |

三次证伪合并结论：`dotnet test` 的 VSTest/testhost 输出不进入 Actions 的
workflow-command 解析流；而**编译错误/警告会由 runner 内置 dotnet problem matcher
转成 annotation**（run 313/314 的 CS0234 / CS0618 即由此取得）。因此：
- 编译面的真实缺陷可以通过「去掉一类 NoWarn 让 Build 红」取得逐文件行号；
- 测试断言面的具体失败信息在此环境不可回读，`QUARANTINE_VERDICTS.md` 的
  9 个隔离深度测试继续按「不猜测式修复、不降阈值」处置。
探针分支 `diag/fd1-probe` 与 PR #175 已关闭删除。
