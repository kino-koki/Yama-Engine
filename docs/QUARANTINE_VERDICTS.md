# 隔离源码判定台账（2026-12-25 收口）

> `ci/quarantine-tests/` 下 9 个深度测试与 `ci/dead-duplicates/` 下 6 个死实现计入
> `effective_code_audit.py` 的 **D 级（隔离未编译，8,156 行）**，不计入任何有效代码口径。
> 本文件固化「为什么隔离」的可核对证据，避免把它们当成待办黑洞或默默丢弃。

## 9 个隔离深度测试：云端单文件探针结论

方法：每个候选构造以当时 `main` 为父的 sibling commit，push 到 `master` 触发独立 CI run，
由云端 `dotnet test`（XunitAdapter）给出 success / failure / hang；**不用吞异常、降阈值或
Compile Remove 制造假绿**。逐文件探针 commit sha 见 `docs/DEPTH_TEST_LANDING.md`。

| 文件 | 探针 run | 结论 | 已知原因 |
| --- | --- | --- | --- |
| `AdvancedNavigationDepthTests.cs` | 280 | failure | 断言失败；check-run annotation 仅给出 `Process completed with exit code 1.`，Azure Blob job log 受网络策略 403，取不到具体断言 |
| `AudioDSPRealDepthTests.cs` | 281 | failure | 同上；源码含 `new Random`，属数值/位流一致性类用例 |
| `CelEQSDepthTests.cs` | 282 | failure | 同上 |
| `CelFSMDepthTests.cs` | 283 | failure | 同上 |
| `CelStateTreeDepthTests.cs` | 284 | failure | 同上 |
| `NpcRuntimeRegression.cs` | 319（补测） | failure | 原探针 291 的 CS0246（依赖其他隔离测试类）已随 19 个深度测试接入而消失，Build 通过；Test 步骤仍断言失败，收敛为真实语义不一致 |
| `RealityCombustionDistributedTests.cs` | 293 | failure | 同上 |
| `SmartObjectsDepthTests.cs` | 306 | hang | Test 步骤 >9 分钟无结论，run 已取消 |
| `UnityCinemachineDepthTests.cs` | 299 | failure | 同上 |

补测说明：run 319 的 BASE 是 `c486275`（已含 19 个接入的深度测试），用同一 sibling-commit
方法重新验证 `NpcRuntimeRegression.cs`，Build success、Test failure，证明它不是编译依赖残留，
而是测试期望与当前实现不一致。8 个 failure 的具体断言因 job log 403 无法取得，故**不做猜测式修复**。

已接入的 19 个深度测试与这 9 个隔离项互不冲突；`docs/DEPTH_TEST_LANDING.md` 记录逐文件 sha。

## 6 个死实现：最终处置

`ci/dead-duplicates/` 下 6 份（3,642 行）为**全仓零外部引用、非 partial、非测试实例化**的
近似重复实现，按 `docs/DUPLICATE_CONVERGENCE.md` 的静态证明隔离出编译集。处置结论：

- 保留为**参考实现**，供后续算法对照与复活评估，不删除、不吞异常、不改 csproj；
- 不计入 A1/A2/T 任何有效代码口径，也不计入广口径；
- `gen_api_reference.py` 排除该目录，API 索引与实际可编译面对齐。

| 文件 | 行数 | 原路径 |
| --- | ---: | --- |
| `ClusteredForwardRenderer.cs` | 302 | `YamaEngine/Rendering/` |
| `ContactSolverEnhanced.cs` | 451 | `YamaEngine/Physics/` |
| `EnhancedContactSolver.cs` | 737 | `YamaEngine/Physics/Real/` |
| `PBDSolver.cs` | 598 | `YamaEngine/Physics/` |
| `DestructibleSystem.cs` | 934 | `YamaEngine/Physics/` |
| `WwiseAudioSystem.cs` | 620 | `YamaEngine/Audio/` |

## 口径边界

- D 级隔离不等于「无用」：深度测试是失败/挂起的验证代码，死实现是可参考的算法副本；
  它们只是**未通过当前门禁或未进入调用链**，因此不算有效代码。
- 84 组近似重复实现中未收敛部分、主管线 GPU 接线、性能基线仍是独立待办，与本台账无关。
