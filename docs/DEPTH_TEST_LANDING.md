# 分支深度测试接入台账（2026-12-25，云端 CI 实测）

> 判定方法：每个候选构造以 main 为父的 sibling commit，push 到 `master` 触发独立 CI run；
> 由云端 `dotnet test`（xUnit 适配层）给出 success/failure，不用吞异常、降阈值或 Compile Remove 制造假绿。
> 25 个隔离候选逐一实测，24 个完成判定，1 个补测后 Test 步骤挂起超 9 分钟（run 306 取消），按「不可接入」保守隔离。

## 判定汇总

- 可接入并已移入 `YamaEngine.Tests/`：**16** 个
- 判定失败，保留在 `ci/quarantine-tests/`：**8** 个
- 挂起/未获判定，保守隔离：**1** 个

## 逐文件判定（sha 为探针 commit）

| 文件 | 判定 | 探针 commit |
| --- | --- | --- |
| `AdvancedNavigationDepthTests.cs` | failure | `b05aa69a` |
| `AudioDSPRealDepthTests.cs` | failure | `45c1013f` |
| `CelEQSDepthTests.cs` | failure | `f724e58b` |
| `CelFSMDepthTests.cs` | failure | `fe4b759f` |
| `CelStateTreeDepthTests.cs` | failure | `94b105e7` |
| `EnhancedPerceptionDepthTests.cs` | success | `64227b2b` |
| `LLMIntelligenceDepthTests.cs` | success | `bbe51078` |
| `MassCrowdDepthTests.cs` | success | `b6ba79b4` |
| `NavMeshBakingRealDepthTests.cs` | success | `a0d3d1d9` |
| `NavMeshQueryRealDepthTests.cs` | success | `54f343c2` |
| `NpcRuntimeDeepTests.cs` | success | `3b6a9b34` |
| `NpcRuntimeRegression.cs` | failure | `eaa90cb7` |
| `NpcRuntimeTests.cs` | success | `1b85d6f3` |
| `RealityCombustionDistributedTests.cs` | failure | `bd6682a6` |
| `SimulationBridgeTests.cs` | success | `8ea1a9b8` |
| `SmartObjectsDepthTests.cs` | hang（Test 步骤 >9 分钟无结论，run 306 已取消） | `d4324a08` |
| `UnityAssetDatabaseDepthTests.cs` | success | `efdf6e65` |
| `UnityBuildPipelineDepthTests.cs` | success | `3a0c85bc` |
| `UnityBundleVersionDepthTests.cs` | success | `d7406143` |
| `UnityCinemachineDepthTests.cs` | failure | `95d23d43` |
| `UnityColorGradingDepthTests.cs` | success | `3e6ee054` |
| `UnityCoroutineYieldDepthTests.cs` | success | `f7d2cfd6` |
| `UnityEditorSerializationDepthTests.cs` | success | `6a068f0c` |
| `UnityPackageVersionDepthTests.cs` | success | `67475244` |
| `UnitySceneManagerDepthTests.cs` | success | `338698c1` |

## 结论与边界

- success 的文件已参与 `YamaEngine.Tests.csproj` 默认编译与 CI 门禁；failure/unknown 的文件不参与编译，
  保留源码供后续逐个定位（已知单文件失败者包括 AdvancedNavigation / AudioDSPReal / CelEQS / CelFSM / CelStateTree）。
- 25 个探针 run 与结论均可在仓库 Actions 历史按 commit sha 反查；
  线性二分（run 273–279）与并发探针（run 280–304）两套路径的结论互相印证。
- 本报告只说明「能否通过当前门禁」，不宣称这些测试覆盖了引擎全部能力。
