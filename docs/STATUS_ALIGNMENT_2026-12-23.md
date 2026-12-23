# 状态口径勘误（2026-12-23）

本文件集中声明 `docs/` 下历史评估/状态报告与当前事实的差异。历史报告保留原文作为过程留痕，**不再作为当前状态依据**；对外状态以本文件、`README.md`、`docs/website/status.html` 与 `CHANGELOG.md` 为准。

## 1. GPU 与运行时状态

| 历史表述 | 当前口径 | 依据 |
|---|---|---|
| 「高级渲染算法未在真实 GPU 上完成端到端验证」「编译通过 ≠ GPU 已验证」「渲染管线从未在真实 GPU 跑过完整 PBR 帧」 | 基础渲染闭环已在真机验证，P0 崩溃防御已落地；`MicroClusterVisibility` 已有 CPU 剔除 + LOD + GPU pass 录制并接入 `SceneRendererReal` 事件。 | `docs/PHASE1_GPU_VALIDATION_GUIDE.md`（2026-11-02）；`YamaEngine/MicroCluster/MicroClusterVisibility.cs`；`YamaEngine/Rendering/WorldIntegrationHelper.cs` |
| 「GPU 端到端未验证」「高级特性已稳定」 | 两者都不准确：真机验证的是基础链路；`ReSTIRPipeline` / `SVGFPipeline` / `PathTracer` 实现完整，但 `SceneRendererReal` 对它们的调用为 0 行。差距是**主管线接线**与**零公开性能/出图数据**，不是 GPU 是否跑过。 | `docs/PHASE1_GPU_VALIDATION_GUIDE.md`；`YamaEngine/Rendering/SceneRendererReal.cs` |
| 「VulkanPipelineState 原生崩溃 0xC0000005 完全未处理」 | 空 PSO 句柄路径已转为托管异常（`VulkanCommandList.SetPipelineState`），`Dispose()`/`Reset()` 清空句柄，`EngineApplication` 打印首次渲染完整堆栈；根因（描述符生命周期/同步/资源销毁竞态）仍未定位。 | `docs/PHASE1_GPU_VALIDATION_GUIDE.md` |

涉及上述过时表述的历史文档（保留原文、不改写）：`CODE_TRUTH_REPORT.md`、`COMPLETION_REPORT.md`、`DEEP_REVIEW_REPORT.md`、`DEVELOPMENT_ROADMAP.md`、`ENGINE_EVALUATION_REPORT.md`、`EVALUATION_AND_SPEC_2026-08-22.md`、`EVALUATION_REPORT.md`、`FOUNDATION_STATUS.md`、`GODOT3_CAPABILITY_MATRIX.md`、`渲染系统深度审查报告.md`。

## 2. 规模与快照口径

| 口径 | 数值 | 说明 |
|---|---|---|
| 全仓 tracked 文件 | 1544 | `git ls-files \| wc -l`（2026-12-23，tip `7c10789`） |
| 可计行文本 | 约 78.96 万行 | 含 C#/HLSL/HTML/配置等，习称「80 余万行」 |
| C# 文件 / 行数 | 1122 文件 / 641079 行 | `CODE_TRUTH_REPORT.md` 口径，含注释与空行 |
| 官网早期快照 | 817 C# 文件 / 319K 行 | 已过时，官网首页与 why 页本次已更新 |
| README 引擎库快照 | 909 文件 / 59.3 万行 | 2026-11 的 `YamaEngine/` 子目录快照，README 已标注不作规模基准 |

各快照统计范围不同（是否含注释空行、是否只算 `.cs`、是否只算子目录），比较时必须注明口径。

## 3. 许可证

`LICENSE` 为 MITNC-1.0 (MIT + NO CLAUDE License, `LicenseRef-MITNC-1.0`)，源码可用、**非 OSI 开源**，含针对特定主体的排除条款与 TDM opt-out。任何写「MIT 许可」「商用无需授权费」「商业使用没有法律障碍」的对外文本均已在本轮统一。

注意：`ide/codeoss/product.json`、`MINIMAL.lock.json`、`UPSTREAM.lock.json`、`docs/THIRD_PARTY_INVENTORY.json` 中的 `MIT` 描述的是 **Code-OSS / 第三方依赖自身**的许可证，属正确标注，**不应改动**。`NOTICE` 已合入 main 并修正 Roslyn 标注为 Apache-2.0。

## 4. 构建与测试口径

- `YamaEditor.sln` 只收 7 个工程；`YamaVulkanSandbox`、`YamaCel2DSandbox`、`tools/NanRepro` 三个工程不在 sln 内，需单独 `dotnet restore`。
- CI 门禁走 `dotnet test`（xUnit 适配层反射发现 `Test*` 方法，门禁口径 1559 用例）；`dotnet run --project YamaEngine.Tests` 是自研控制台运行器，属手动入口，两套口径并存。
- `Directory.Build.props` 显式抑制 44 类警告，「0 错误 0 警告」是抑制后口径，不等于零技术债。
- SDK 由 `global.json` 锁定为 10.0.203（`rollForward: latestFeature`）；`CONTRIBUTING.md` 中旧的 8.0+ 已更正。

## 5. 未参与编译的孤儿源码

`YamaEngine.csproj` 设 `EnableDefaultCompileItems=false`，只显式 Include 的目录才会编译。`scripts/path_guard.py` 实测发现以下 11 个 `.cs` 所在顶层目录未被覆盖，即这些代码从未进入过任何一次构建：

- `YamaEngine/Cinematics/CinematicCameraController.cs`、`SequencerSystem.cs`
- `YamaEngine/IO/VirtualFileSystem.cs`
- `YamaEngine/Jobs/JobSystem.cs`
- `YamaEngine/NativeInterop/NativeAudio.cs`、`NativeMath.cs`、`NativePhysics.cs`、`RustInterop.cs`
- `YamaEngine/Plugins/ModFrameworkSystem.cs`、`PluginSystem.cs`、`ScriptHotReloadSystem.cs`

不能盲目加 `<Compile Include>`：`Cinematics/SequencerSystem.cs` 与 `Sequencer/`、`Plugins/PluginSystem.cs` 与 `PluginSystem/` 存在同名类型冲突风险，会直接破坏 0 错误门禁。已在 csproj 中显性登记，需逐文件判定重命名、合并或删除后再接入。这也是「代码行数 ≠ 有效代码」的一个具体来源。

## 6. 仍待解决的结构性事项

主管线接入 ReSTIR/SVGF/PathTracer 并留存出图与性能基线；定位 0xC0000005 根因；把三条特性分支上的已完成工作合入 main；启用 `ci/` 下两个 gate 并扩容构建矩阵；收敛 84 组重复实现；补 SBOM 与依赖锁文件。这些属于工程路线图，不因本次文档与合规收口而关闭。
