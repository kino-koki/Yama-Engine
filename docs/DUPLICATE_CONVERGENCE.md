# 重复实现收敛台账（2026-12-25）

> 依据 `data_R4_duplicate_liveness.csv` 的活跃性判定，只隔离**全仓 tracked C# 中所有类型名零外部引用**、
> 且非测试实例化、非 partial、无跨文件实现依赖的死实现；移入 `ci/dead-duplicates/` 后不再被
> `YamaEngine.csproj` 的 `**/*.cs` glob 编译，源码保留可查，不删除、不吞异常、不改 csproj。

## 本轮隔离 6 份 / 3642 行

| 组件 | 域 | 行数 | 原路径 | 隔离后 |
| --- | --- | ---: | --- | --- |
| `ClusteredForwardRenderer` | 渲染 | 302 | `YamaEngine/Rendering/ClusteredForwardRenderer.cs` | `ci/dead-duplicates/ClusteredForwardRenderer.cs` |
| `ContactSolverEnhanced` | 物理 | 451 | `YamaEngine/Physics/ContactSolverEnhanced.cs` | `ci/dead-duplicates/ContactSolverEnhanced.cs` |
| `EnhancedContactSolver` | 物理 | 737 | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | `ci/dead-duplicates/EnhancedContactSolver.cs` |
| `PBDSolver` | 物理 | 598 | `YamaEngine/Physics/PBDSolver.cs` | `ci/dead-duplicates/PBDSolver.cs` |
| `DestructibleSystem` | 物理 | 934 | `YamaEngine/Physics/DestructibleSystem.cs` | `ci/dead-duplicates/DestructibleSystem.cs` |
| `WwiseAudioSystem` | 音频 | 620 | `YamaEngine/Audio/WwiseAudioSystem.cs` | `ci/dead-duplicates/WwiseAudioSystem.cs` |

## 未处理的原因

- 其余「死代码」候选在**同文件内的其他类型**上仍有外部引用（例如 `ClusterForwardRenderer.cs` 的 `GPUClusterData` 被 `LightResolveProcessor.cs` 使用，`ColorGradingSystem.cs` 的 `WhiteBalance` 被深度测试使用），保守保留。
- 判定为「活跃」「仅测试用」「半死(Obsolete)」「被活跃 System 持有」的实现不动，避免改变运行时语义。
- 因此 84 组近似重复实现中仍有大量待逐组人工确认；本轮只做了可静态证明的 6 份。

## 复核方式

```bash
python3 scripts/gen_api_reference.py   # API 参考已排除 ci/quarantine-tests/ 与 ci/dead-duplicates/
python3 scripts/gen_contract_tests.py  # 契约只扫描 csproj 实际编译集
python3 scripts/path_guard.py
```

移出后由云端 `-warnaserror` 构建与 dotnet test 验证编译集没有断裂。

## 最终处置（2026-12-25）

6 份隔离实现保留为**参考实现**（见 `docs/QUARANTINE_VERDICTS.md`）：不删除、不复活、
不计入有效代码任何口径；`gen_api_reference.py` 已排除该目录。84 组近似重复实现中未收敛部分
仍需逐组人工确认活跃实现，本台账不宣称全部收敛。
