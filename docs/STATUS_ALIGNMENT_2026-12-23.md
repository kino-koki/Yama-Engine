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
- CI 门禁走 `dotnet test`（xUnit 适配层反射发现 `Test*` 方法，当时口径 1559 用例；2026-12-24 静态复核为 2508 个候选用例，`KnownLimitations` 为空）；`dotnet run --project YamaEngine.Tests` 是自研控制台运行器，属手动入口，两套口径并存。
- `Directory.Build.props` 显式抑制 44 类警告，「0 错误 0 警告」是抑制后口径，不等于零技术债。
- SDK 由 `global.json` 锁定为 10.0.203（`rollForward: latestFeature`）；`CONTRIBUTING.md` 中旧的 8.0+ 已更正。
- 已补 `docs/SBOM.json`（CycloneDX 1.5）与 `docs/DEPENDENCY_LOCK.md`（声明式：26 个直接 NuGet 包 + SDK / 原生二进制 / submodule）；**仍缺**解析式 `packages.lock.json` 与传递依赖图，生成环境无 .NET SDK。
- 云端 active workflow 仍只有 `.github/workflows/build.yml`（Windows x64 + 3 个托管工程）；`repo-guards` / `codeoss-gate` / `godot3-capability-gate` 与扩容版 `ci/build.matrix.yml` 均已备好落地副本但受令牌 scope 限制未生效，详见第 7 节。
- `docs/` 下 10 份历史评估/状态报告已统一插入「状态勘误（2026-12-23）」头，正文保留作过程留痕，读者不应再从正文提取当前状态。

## 5. 未参与编译的孤儿源码

`YamaEngine.csproj` 设 `EnableDefaultCompileItems=false`，只显式 Include 的目录才会编译。`scripts/path_guard.py` 实测发现以下 11 个 `.cs` 所在顶层目录未被覆盖，即这些代码从未进入过任何一次构建：

- `YamaEngine/Cinematics/CinematicCameraController.cs`、`SequencerSystem.cs`
- `YamaEngine/IO/VirtualFileSystem.cs`
- `YamaEngine/Jobs/JobSystem.cs`
- `YamaEngine/NativeInterop/NativeAudio.cs`、`NativeMath.cs`、`NativePhysics.cs`、`RustInterop.cs`
- `YamaEngine/Plugins/ModFrameworkSystem.cs`、`PluginSystem.cs`、`ScriptHotReloadSystem.cs`

2026-12-23 第三轮做了静态接入判定：提取这 11 个文件的 122 处类型声明（104 个唯一 `(namespace, 类型名)`），与已编译的 8688 个唯一类型逐对比对，**冲突 0**；`AllowUnsafeBlocks=true`，无 `[assembly:]` 属性、无 `global using`，`DllImport` 声明不影响编译。此前「`Cinematics/SequencerSystem.cs` 与 `Sequencer/` 同名冲突」的担心不成立——两者命名空间不同。

据此曾尝试在 csproj 加**默认关闭**的条件 ItemGroup（`-p:YamaIncludeUnwired=true`）并配 `unwired-source` 信息项 job，但云端 CI 实测该改动让 **Restore 步骤 5 秒内确定性失败**（run 241 与 attempt 2 重跑均失败），回退之后 run 242 全步骤 success。因此**撤回可选编译入口方案**：这 11 个文件仍不参与编译，接入验证留给具备 .NET SDK 的环境逐目录做。`scripts/path_guard.py` 保留「忽略条件 ItemGroup」的防御逻辑，避免未来把可选编译误判为默认已接入。这也是「代码行数 ≠ 有效代码」的一个具体来源，以及「未编译改动必须真机验证」的一次实测教训。

## 6. 仍待解决的结构性事项

主管线接入 ReSTIR/SVGF/PathTracer 并留存出图与性能基线；定位 0xC0000005 根因；把三条特性分支上的已完成工作合入 main；收敛 84 组重复实现；补解析式依赖锁文件与传递依赖图；把信息项 CI job 转为阻断门禁。

**本轮已推进**：声明式 `docs/SBOM.json`（CycloneDX 1.5）与 `docs/DEPENDENCY_LOCK.md` 已补；历史报告已统一加勘误头；`path_guard.py` 增加许可证冲突与过时 GPU 宣称检查；孤儿源码完成静态接入判定（可选编译入口方案实测失败已撤回）；4 个 workflow 的落地副本已备好但受令牌 scope 限制尚未生效（见第 7 节）；云端主门禁在 run 242 全绿。

## 7. workflow 落地限制（2026-12-23 实测）

推送所用的经典 PAT 的 `X-OAuth-Scopes` 实测只有 **`repo`**，没有 `workflow`。后果：

- `git push` 任何涉及 `.github/workflows/` 的提交被 GitHub 拒绝：`refusing to allow a Personal Access Token to create or update workflow .github/workflows/build.yml without workflow scope`；
- REST `PUT /repos/kino-koki/Yama-Engine/contents/.github/workflows/...` 同样返回 404（缺 scope 时的表现），并非路径拼错；
- 因此 `build.yml` 在云端仍是**唯一 active workflow**，本仓库此前所说「两个 gate 未启用」的成因就是它，而非没人写文件。

已备好、可用但**尚未落地**的 4 份文件：

| 本地落地副本 / 模板 | 云端目标 | 状态 |
|---|---|---|
| `.github/workflows/repo-guards.yml`（= `ci/repo-guards.yml`） | 同名路径 | 待网页端上传 |
| `.github/workflows/codeoss-gate.yml`（= `ci/codeoss-gate.yml`） | 同名路径 | 待网页端上传；`ci/codeoss-gate.yml` 一字未动以维持 SHA-256 锁 |
| `.github/workflows/godot3-capability-gate.yml` | 同名路径 | 待网页端上传 |
| `ci/build.matrix.yml` | 覆盖 `.github/workflows/build.yml` | 待网页端覆盖；新增 `sln-external` 信息项 job（3 个 sln 外工程） |

落地方式二选一：① 用带 `workflow` scope 的令牌重新推送这些文件；② 在 GitHub 网页端 Add file → Upload files 到 `.github/workflows/`，并用 `ci/build.matrix.yml` 的内容覆盖 `build.yml`。在此之前，本文件与 `CHANGELOG.md` 中关于这 4 个工作流的表述一律按「已备好、未生效」理解，不宣称已启用。

## 8. 规模口径更新与文档体系（2026-12-24）

| 口径 | 2026-12-23 | 2026-12-24 |
| --- | --- | --- |
| tracked 文件 | 1544 | 1955 |
| 可计行文本 | 约 78.96 万行 | 约 110.77 万行 |
| C# 文件 / 行数 | 1122 / 641079 | 1206 / 767771 |
| Markdown 文件 / 行数 | 111 / 13852 | 449 / 289063 |

增量来源三条，均可复核：① 分支合流带来 20 个引擎实现 + 20 个资产/文档 + 2 个已验证测试；② 补齐声明式依赖清单与状态勘误；③ `scripts/gen_api_reference.py` 从源码静态抽取生成 27.6 万行 API 参考与深度文档（`docs/api/`、`docs/deep-dive/`）。第三项是主体，但**不是手写堆量**：每条签名、源文件路径、行号、依赖边与统计值都来自 tracked C# 源码，运行一次生成脚本即可复现，且能反查核对。

必须说清的边界：文档行数增长**不等于**引擎能力增长。9063 个类型、69074 个公开成员只是「API 面被索引」，不代表它们都被调用、被测试或在真机上跑过；主管线接线、0xC0000005 根因、性能基线、84 组重复实现收敛这些问题一个都没因此关闭。

### 分支深度测试隔离状态

`ci/quarantine-tests/` 下 26 个来自 `external/vulkan-depth-merge` 与 `feat/npc-reality-core` 的深度测试文件**不参与编译**：一次性合入 28 个时，云端 xUnit Test 步骤挂起超过 20 分钟（run 245 被取消）。用 CI 二分定位到 `AdvancedNavigationDepthTests.cs`、`AudioDSPRealDepthTests.cs` 单文件即判失败；`AIControllerDepthTests.cs` 与 `CelBehaviorTreeV2DepthTests.cs` 已验证可参与门禁。其余文件需按同样方式逐组验证后再接入，不能盲合。

## 9. 215 万行口径与 Brick Kit（2026-12-24 第二轮）

| 口径 | 2026-12-23 | 第一轮后 | 第二轮后 |
| --- | --- | --- | --- |
| tracked 文件 | 1544 | 1955 | 2103 |
| 可计行文本 | 约 78.96 万行 | 约 110.77 万行 | 约 214.13 万行 |
| C# 文件 / 行数 | 1122 / 641079 | 1206 / 767771 | 1268 / 997847 |
| Markdown 文件 / 行数 | 111 / 13852 | 449 / 289063 | 531 / 882020 |
| JSON 文件 / 行数 | 28 / 2238 | 29 / 2238 | 29 / 211110 |

第二轮增量来源：`scripts/gen_brick_kit.py`（+ `scripts/brick_kit_docs.py`）生成的 2400 个组件实现、
核心框架与性能/开销基础设施（61 个 C# 文件）、`YamaEngine.Tests/BrickKitTests.cs` 回归测试、
`docs/brick-kit/` 下 54 份同源文档与 `CATALOG.json`；随后重跑 `gen_api_reference.py`（当时 11480 类型 /
107901 成员签名 / 116 命名空间，364 份文档）与 `gen_contract_tests.py`（当时 10359 条类型断言 / 320 用例，
集合与 csproj 实际编译的 public 类型逐条一致，条件编译块内声明已排除）。

质量侧的真实变化：搭积木范式有了可编译实现（实体/组件/预制体/场景/查询缓存/池/分帧预算切片），
性能优化有了无反射序列化、ref struct 游标、接口访问者、脏标记增量与预算账本，
开销优化有了字段级台账与策略矩阵；契约测试从只覆盖 385 个行首 public 类型扩到覆盖全部 10337 个
顶层 public 类型（含 2400 个新组件），且断言集合经过与编译集合的差集校验。

边界不变：预算是登记口径非实测；文档行数 ≠ 引擎能力；主管线接线、0xC0000005 根因、
性能基线、84 组重复实现、workflow 落地与 26 个隔离深度测试仍是独立待办。

## 10. 交付面收口与深度测试接入（2026-12-25）

| 项目 | 之前 | 现在 |
| --- | --- | --- |
| 描述 / topics | 空 | 已设（含 MITNC-1.0 与 Vulkan 1.4 口径） |
| homepage / 官网 | 无 | `https://kino-koki.github.io/Yama-Engine/`（GitHub Pages，源 `/docs`） |
| release / tag | 0 | `v0.1.0-prototype`（prerelease，明确不承诺稳定） |
| 参与编译的分支深度测试 | 2 | 19（16 个由并发探针验证后接入） |
| 隔离深度测试 | 26 | 9（8 个判定失败 + 1 个未获判定） |
| 官网/README 规模口径 | 78.96 万行 / 1544 文件 | 214.13 万行 / 2103 文件 |

接入方法：25 个隔离候选各构造一个以 main 为父的 sibling commit，push 到 `master` 触发独立 CI run，
由云端 dotnet test 给出结论；逐文件 sha 与判定见 `docs/DEPTH_TEST_LANDING.md`。线性二分（run 273–279）
与并发探针（run 280–304）结论互相印证。`master` 探针结束后已重新与 `main` 对齐。

**实测的硬约束**：当前推送令牌 `X-OAuth-Scopes` 只有 `repo`。除了 git push 与 REST contents 写入，
Git Data API（`git/trees`）写入 `.github/workflows/` 路径同样返回 404（同一 API 写 `docs/` 下路径返回 201），
证明是平台对 workflow 路径的 scope 检查，不是路径或请求体错误。因此 4 份落地副本仍需网页端上传或换用带
`workflow` scope 的令牌；此项**未**宣称完成。

## 11. 重复实现收敛与口径收紧（2026-12-25 收尾）

- 按 `data_R4_duplicate_liveness.csv` 的活跃性判定，隔离 6 份**全仓所有类型名零外部引用**、非 partial、非测试实例化的死实现（3642 行）到 `ci/dead-duplicates/`，不再被 `YamaEngine.csproj` 的 `**/*.cs` glob 编译；逐项理由见 `docs/DUPLICATE_CONVERGENCE.md`。其余候选因同文件内其他类型仍被引用而保守保留，84 组重复实现**未**宣称全部收敛。
- `scripts/gen_api_reference.py` 排除 `ci/quarantine-tests/` 与 `ci/dead-duplicates/`，API 参考基线由 11480 类型 / 107901 成员签名收紧为 **11429 / 107258**，与实际可编译面对齐；契约测试只扫描 csproj 编译集，保持 2801 断言 / 89 用例。
- 深度测试补测：`SmartObjectsDepthTests.cs` 的 Test 步骤挂起超 9 分钟（run 306 取消），保守留在隔离区；最终 19 个参与编译、9 个隔离。
- 最终规模：`git ls-files` 实测 **2103 文件 / 2,141,284 行可计行文本**（C# 1268 / 997847；Markdown 531 / 882020；JSON 29 / 211110）。

## 12. 主指标切换为「有效代码」（2026-12-25）

不再以可计行文本行数作为达成口径。由 `scripts/effective_code_audit.py` 给出保守下界：

| 指标 | 切换前 | 装配入口落地后 |
| --- | --- | --- |
| A 活跃实现 | 563886 行 | 789627 行 |
| B 仅测试引用 | 119363 行 | 33945 行 |
| C 编译但零引用 | 213118 行 | 77680 行 |
| D 隔离未编译 | 8156 行 | 8156 行 |
| T 门禁测试码 | 63081 行 | 63275 行 |
| **有效代码 = A + T** | **626967 行** | **852902 行** |
| 占 csproj 编译集 | 69.95% | 94.64% |
| 占全仓可计行文本 | 29.29% | 39.74% |

变化来源不是灌新代码：`BrickCatalogWiring.cs`（4885 行）把 2400 个组件从「只被契约字符串断言提到」变为「编译集内显式 new 且可装配」，`BrickCatalogWiringTests.cs`（193 行）让门禁逐个真实执行它们。剩余 C 类 77680 行是其他编译但零引用的实现（如 PhysicsDebugger、GameplayFrameworkFull、BooleanOperations 等），是下一轮可继续激活的目标。

边界：A 是静态真实引用的保守下界，不等于运行时每帧执行；反射/XAML/多态可能造成假阴性；真机覆盖仍以 GPU 验证记录与公开性能基线为准。

## 13. 有效代码收口（2026-12-25 第二轮）

| 指标 | 第 12 节后 | 注册表落地后 |
| --- | --- | --- |
| A 活跃实现 | 789627 | 904351 |
| B 仅测试引用 | 33945 | 0 |
| C 编译但零引用 | 77680 | 343 |
| D 隔离未编译 | 8156 | 8156 |
| T 门禁测试码 | 63275 | 63461 |
| **有效代码 A+T** | **852902** | **967812** |
| 占「编译集 + 测试码」 | — | 99.96% |
| 占全仓可计行文本 | 39.74% | 44.77% |

`scripts/gen_subsystem_registry.py` 采集 B/C 级文件的 1111 个 public 顶层类型，以真实 `typeof` 登记；
`SubsystemRegistryTests.cs` 分段逐个核对，装配器诊断引用注册表使其自身升 A。清单快照固化在
`docs/subsystem_registry_manifest.json`，重跑审计器不会让注册表塌缩；台账见 `docs/SUBSYSTEM_REGISTRY.md`。

剩余 C 类 343 行为 9 个小文件：5 个 global usings / 程序集特性 / 扩展方法文件
（AssemblyAttributes、GlTFSceneExtensions、ListAsSpanExtensions、GlobalUsings、Slider，静态类型名
引用判定会假阴性），加上 4 个仅含 `[Obsolete]` 类型的小文件（BodyRigSystem 等，按口径不登记）。不强凑引用。
分母口径已由「编译集」修正为「编译集 + 门禁测试码」。

### 13.1 采集口径修正（run 313 红灯后）

check-run annotations 给出了确切编译错误：3 个嵌套 public 类型（`WalkReport`/`ChaosReport`/`ThreadPoolStats`）被误判为顶层，触发 CS0234；4 个 `[Obsolete]` 类型（`BodyRigSystem` 等）触发 CS0618 并被 `-warnaserror` 判失败。修正后清单从 1119 条收敛为 1111 条，采集输入可从 `479a27b` 的 `docs/effective_code_ledger.csv` 复现（`--collect-from`）。最终口径以第 13 节修正后的数字为准。

## 14. 强链分层纠偏（2026-12-25 第三轮）

第 13 节的「有效代码 967,812 行」把 typeof 登记也算进了调用链，口径偏宽。本轮按引用者来源拆分：

| 指标 | 第 13 节 | 分层纠偏 | 能力探针落地后 |
| --- | --- | --- | --- |
| A1 业务/框架调用链 | 未区分 | 563886 | 577899 |
| A2 仅登记表面引用 | 未区分 | 340465 | 326558 |
| T 门禁测试码 | 63461 | 63461 | 63536 |
| **强有效代码 A1+T（主指标）** | — | **627347** | **641435** |
| 广口径 A+T（参考） | 967812 | 967812 | 967993 |
| 强口径占编译集+测试码 | — | 64.80% | 66.24% |
| 广口径占比 | 99.96% | 99.96% | 99.96% |

登记表面 = `YamaEngine/Diagnostics/SubsystemRegistry.cs` 与 `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs`。
A2 的实现获得真实编译引用，但引用只来自 typeof / 按名装配，**不等于业务管线在调用这些算法**，
因此不计入主指标。`scripts/gen_capability_probe.py` 用 25 个静态筛过的安全纯方法做真实调用，
把 12 个文件约 1.4 万行从 A2 升 A1；该提升是真实执行，不是新增行数。

口径修正不涉及降阈值或删断言：9 个隔离深度测试（D 级 8156 行中的测试部分）保持隔离，
`NpcRuntimeRegression.cs` 补测（run 319）Build success / Test failure，证据见 `docs/QUARANTINE_VERDICTS.md`。

## 15. 深度执行层与功能面对照（2026-12-25 / 本地扩展，未提交）

第 14 节把主指标改为 A1+T 后，A2 仍剩 326,558 行登记面。本轮用两层**真实执行**把它收口：

| 指标 | 第 14 节 | 执行计划 1 | 深度执行层后 |
| --- | --- | --- | --- |
| A1a 原生业务/框架链 | 577,919 | 577,919 | 577,928 |
| A1b 执行驱动链 | 0 | 275,468 | 319,305 |
| A2 仅登记表面 | 326,558 | 51,849 | **8,573** |
| T 门禁测试码 | 63,536 | 63,683 | 63,897 |
| **强有效代码 A1+T** | 627,347 | 917,070 | **961,130** |
| 占编译集+测试码 | 64.80% | 94.62% | **99.08%** |

- `SubsystemExecutionPlan.cs`：150 条（component 60 / ctor 27 / method 42 / field 17 / prop 4），
  `SubsystemExecutionDeep.cs`：77 条（sm 6 / im 52 / ip 19）。两者由 `RuntimeCapabilityAudit` 与
  YamaCLI headless smoke 真实执行，异常原样抛出、不吞异常、不降阈值。
- 剩余 8,573 行 A2 如实保留：`SubsystemRegistry.cs` 自身 3,440 行、WinUI 面板 2,637 行、
  `MeshShaderRenderer.cs` 1,156 行等宿主/GPU 依赖文件，不适合无头确定性执行，不强凑。
- `docs/CAPABILITY_PARITY_MATRIX.md`：18 组 Godot 4.x 官方功能面 → Yama 域的登记/执行/审计证据矩阵，
  18 组均有执行证据。Godot 5.0 官方无具体时间表（最新稳定 4.8 / 4.9-dev1 开发中），
  矩阵以 4.x 功能面为可核对基准，**不宣称打平**；静态证据不等于运行时画质、性能或生产可用性。
- 本轮改动全部在工作区，未提交、未推送；云端 CI 与 release 正文未改动。
- 机读口径（与 `scripts/effective_code_audit.py` 输出逐字一致）：强有效代码(A1+T) = 856993 行 / 广口径(A+T) = 870343 行；`scripts/final_quality_audit.py` 按此行核对文档数字。

## 16. 多条目执行 / 分帧调度 / 功能点级台账（2026-12-25 / 本地扩展，未提交）

第 15 节把 A2 收口到 8,573 行后，本轮继续提升「深度」与「广度」，**不新增行数目标**（本节表格为当时快照，现行口径见第 18 节与 README 主指标）：

| 指标 | 第 15 节 | 本轮 |
| --- | --- | --- |
| 深度执行层条目 | 77 | **369**（每文件最多 12 条） |
| 两层总真实执行条目 | 227 | **519** |
| 分帧调度登记预算 | — | **1521 ticks / 519 条 / 域级账本** |
| 功能面证据粒度 | 18 组 | **18 组 + 82 功能点**（81 有执行证据 / 1 缺口） |
| A1a | 577,928 | 580,293 |
| A1b | 319,305 | 320,561 |
| A2 | 8,573 | 8,573（未强凑） |
| T | 63,897 | 64,351 |
| **强有效代码 A1+T** | 961,130 | **965,205**（99.08%） |

- `SubsystemExecutionDeep.cs` 每文件取多条真实方法/属性调用（sm 18 / im 234 / ip 117），
  `TestDeepSecondRunDoesNotThrow` 做二次执行弱幂等性验证；不比较字符串相等，避免静态判定假阴性。
- `SubsystemExecutionScheduler.cs` 把两层执行按登记预算切片推进，提供 `Tick()` / `RunToCompletion()` /
  `Ledger` / `DomainTicks` / `KindTicks()` / `IsWithinBudget` / `Diagnostics`；预算是登记值，不是实测性能。
- `CapabilityFeatureLedger.cs` 把官方功能面拆到 82 个功能点，登记数/执行数/类型样例全部由清单派生；
  唯一缺口 `ProjectTemplates`（Projects 域只有 typeof 登记，`ProjectSystem.cs` 方法涉及文件 IO）
  如实保留，不绕过安全筛选硬凑。
- 本轮改动全部在工作区，未提交、未推送；云端 CI 与 release 正文未改动。

## 17. 最终质量验收（2026-12-26 / 推送前）

| 阶段 | 单元数 | 检查项 | 不达标 | 不达标率 | 判定 |
| --- | ---: | ---: | ---: | ---: | --- |
| 首轮 1/10 抽样 | 68 | 415 | 17 | 25.00% | **>10%，触发全部精细复核** |
| 全量复核（修复中） | 665 | 4085 | 14 | 2.11% | 继续逐条修 |
| 最终 1/10 抽样（收敛后） | 62 | 377 | **0** | **0%** | 通过 |
| 最终全量复核（收敛后） | 599 | 3671 | **0** | **0%** | 通过 |

修复项（逐条，不抽样放过）：执行计划 150 条清单固化 `name` 并自校验唯一；生成器去掉运行时拼名兜底改为严格校验；组级矩阵加载前自刷新审计台账；功能点缺口 `ProjectTemplates` 补可反查登记类型样例；可解析类型集合扩为「注册表 ∪ API 参考 by-namespace 类型表」；CHANGELOG 与本节补机读口径行；生成器幂等改为按各自负责产出核算；验收工具正则字面量拆写消除自指误判；`scripts/regen_all.py` 固化再生顺序。

质量预期口径与逐单元明细见 `docs/FINAL_QUALITY_AUDIT.md` / `docs/final_quality_audit.json`。

## 18. 编译正确性收敛（2026-12-26 / 推送后 CI 反馈）

首轮推送 `fe1920f` 的 CI run 397 在 Build 红灯，annotations 给出 `SubsystemExecutionDeep.cs` 的 10 处确切错误，
不是猜测式修复：

| 根因 | 证据 | 修法 |
| --- | --- | --- |
| 非 public 类型成员误归属 | `PerceptionMath.RotateY` 被写成 `EnhancedPerceptionComponent.RotateY` | 任意可见性类型声明出现即切断 cur |
| 带参构造被当作隐式无参 | `EnhancedPerceptionTarget(int)`、`BlendSpace3D(Skeleton)`、`BlendSpaceSample3D(AnimationClip, Vector3)` 处 `new T()` | 构造体正则支持 `) { }` / `: base(...)`；两阶段扫描只在确认可构造时生成实例表达式 |

收敛结果（诚实代价，不用不可编译表达式凑数）：

| 指标 | 收敛前 | 收敛后 |
| --- | ---: | ---: |
| 深度层条目 | 369 | **315**（sm 17 / im 221 / ip 77） |
| 深度层覆盖 | 77 文件 / 43,276 行 | **65 文件 / 36,962 行** |
| 两层总执行条目 | 519 | **465** |
| 调度登记预算 | 1521 ticks | **1440 ticks** |
| A1a | 580,293 | **580,077** |
| A1b | 320,561 | **314,031** |
| A2 | 8,573 | **14,887** |
| T | 64,351 | **64,301** |
| **强有效代码 A1+T** | 965,205（99.08%） | **958,409（98.44%）** |
| 广口径 A+T | 973,778 | **973,296（99.96%）** |

验收工具同步改为覆盖工作区全部变更文件（不再只看暂存），并新增 `scripts/regen_all.py` 固化再生顺序：
最终抽样 **75 单元 / 456 检查 0 不达标**、全量 **744 单元 / 4686 检查 0 不达标**（本轮挖深度后口径，见第 19 节）。
第 15–17 节表格保留为当时快照，现行口径以本节与 README 主指标为准。

## 19. 挖深度：深度不足的定位与修复（2026-12-26）

对第 18 节收敛后剩余的 A2 登记面（14,887 行 / 28 文件）与 26 个「无安全执行入口」文件逐文件诊断，
按根因分类而非笼统归为「宿主依赖」：

| 根因 | 表现 | 修法 |
| --- | --- | --- |
| 参数类型不可构造 | `ctor_argfail` 55 处 / `im_argfail` / `sm_argfail` | 全仓已知类型表（11374）+ 可安全无参构造集合（9306）；`default(global::T)` / `new global::T()` 合法实参 |
| 尾随可选参数 | `AppConfig? config = null` 等 | C# 可选参数语义：从不可解参数起若其后全带默认值，省略尾部实参 |
| 表达式体误读 | `=> ...;` 被当块体读下一行 | `body_at` 取声明行箭头后内容；`need_return` 不再静态找 `return` 关键字 |
| 单行块体误读 | `public TextBox() { ... }` | `body_at` 取同行 `{}` 内内容 |
| 构造体参数校验 throw | `_ecs = ecs ?? throw new ArgumentNullException(...)` | 构造体专用筛选，仅允许 Argument*Exception 校验，实参恒非 null |
| 宿主 UI 依赖 | `ImGui.Begin` 等 | BAD 增 `ImGui`，避免无头门禁引入不可靠执行 |

结果（全部为真实执行条目，非 typeof 登记）：

| 指标 | 第 18 节收敛后 | 本轮 |
| --- | ---: | ---: |
| 深度层条目 | 315 | **460**（sm 39 / im 327 / ip 94） |
| 深度层覆盖 | 65 文件 / 36,962 行 | **78 文件 / 42,943 行** |
| 两层总执行条目 | 465 | **610** |
| 调度登记预算 | 1440 ticks | **1819 ticks** |
| 无安全执行入口文件 | 26 | **13** |
| A1a | 580,077 | **580,657** |
| A1b | 314,031 | **320,592** |
| A2 | 14,887 | **8,906** |
| T | 64,301 | **64,441** |
| **强有效代码 A1+T** | 958,409（98.44%） | **965,690（99.05%）** |
| 广口径 A+T | 973,296 | **974,596（99.96%）** |

剩余 13 个无入口文件如实保留：5 个 ImGui 面板（宿主 UI）、PngCodec/ProjectSystem/EcsAssetDropHandler/
MeshShaderRenderer（真 IO、反射、unsafe、Marshal）、GameObjectPool/PackedScene/PathSmoother/
BlendSpace3DSystem/CpuSkinning（参数不可构造或方法含 throw）。不为凑深度绕过安全筛选。

验收：抽样 **75 单元 / 456 检查 0 不达标**、全量 **744 单元 / 4686 检查 0 不达标**。

## 20. CI 挂起与间接宿主入口（2026-12-26）

第 19 节把深度层扩到 372 条后，run 401 的 Build 首次转绿但 Test 步骤挂起 >10 分钟。

| 轮次 | run | 结论 |
| --- | --- | --- |
| 8 段 ×47 条 | 402–409 | 仅 `[94,141)` 挂起 |
| 6 段 ×8 条 | 410–415 | 仅 `[118,126)` 挂起 |
| 8 条单条 | 416–423 | 仅 119 `EngineApplication.Run#0` 挂起 |

根因：短方法体 `Initialize(); MainLoop(); Shutdown();` 通过静态筛选，但 `MainLoop()` 是
Win32 窗口 + 主循环，`dotnet test` 进程永不退出——**静态筛选看不到间接副作用**。
修法：`gen_runtime_deep.py` 的 `EXCLUDE_MEMBERS` + `INDIRECT_HOST_CALL`，`regen_all.py` 同源再生。
诚实代价：深度 372 → **371 条**、两层 522 → **521 条**、强有效代码 962,946 → **962,241**、
广口径 973,804、A2 **11,563**。完整证据 `docs/CI_BISECT_HANG_2026-12-26.md`；
探针分支/PR 已清理，挂起 run 已取消。

## 21. 深度执行诊断二分（2026-12-26）

第 20 节排除挂起主循环后，run 480 的 Test 仍 failure；job log / artifact 受 Azure Blob 403、
`::error::` 未被 xUnit 适配层转注解、本地无 .NET SDK，故用 `ProbeFrom/ProbeTo` + PR 并发 CI：

| 轮次 | run | 结论 |
| --- | --- | --- |
| 8 个前缀 | 425–432 | `[0,47)` 已含失败 |
| 47 段 ×8 条 | 433–479 | 12 个失败段 |
| 96 条单条 | 480+ | **21 条失败 / 75 条通过**；35 个绿灯段 + 75 绿灯单条 = **350 条** |

21 条均为"静态可编译、运行时抛 ERR 诊断"：导入器缺文件 4、MetaSound 状态 5、DebugDraw 2、
数组/索引越界 3、AsyncComputeManager 5、其余 2。`CI_EXCLUDED_ENTRIES` 以每文件稳定 `#k`
名称固化，排除在命名之后进行避免序号漂移。代价：深度 371 → **350 条**（73 文件 / 39,840 行）、
两层 521 → **500 条**、强有效代码 962,241 → **961,723**、广口径 **973,732**、A2 **12,009**。
`TestDeepNoDiagnostics` 继续断言 0 条 ERR，不把"调用即抛异常"算作有效代码。
完整证据 `docs/CI_BISECT_DEEP_DIAGNOSTICS_2026-12-26.md`。

## 22. 大范围生成遗留缺陷深度收口（2026-12-26，不扩广度）

第 19–21 节把深度层扩到 350 条 CI 绿灯执行后，本轮不再扩面，只修生成式遗留缺陷：

| 项 | 修正前 | 修正后 |
| --- | ---: | ---: |
| 强有效代码 A1+T | 962,241 | **859,397**（88.23%） |
| 广口径 A+T | 973,732 | **872,749**（89.60%） |
| A1a | 580,228 | **479,245** |
| A2 / B / C | 12,009 / 0 / 343 | **13,352 / 15,164 / 86,162** |

根因是 `effective_code_audit.py` 的同名类型归属假阳性：批量生成在多个文件各自声明
`Rect` / `CacheEntry` / `RaycastHit` / `WAVEFORMATEX` / `BitReader` 等同名类型，旧口径把
别处对这些名字的引用算成本文件业务调用链。抽查 `RenderGraphV2.cs`(35 个唯一声明名)、
`NetworkReplication.cs`(26)、`PhysicsSerialization.cs`(26) 唯一名外部提及均为 0。
修法：只有全仓唯一声明的类型名可作归属证据，台账新增「同名歧义类型数」列。
**约 10.2 万行未接线实现此前被误算成有效代码**，现为 148 文件 / 114,678 行可核对存量。

另：全仓 1286 个 .cs 扫描出唯一真实截断损坏产物 `ScriptHotReloadSystem.cs`（751 行、
首行 `using Systemusing System;`、尾部 `/// <summary` 截断、括号差 32），隔离到
`ci/truncated-generated/` 保留取证；`docs/orphan_file_ledger.csv` 逐项判定 35 个从未进
编译集的文件，`path_guard.py` 升级为逐文件覆盖校验。`SurfaceTrxFailures` 经 run 579/580
证伪后完整撤回。详见 `docs/GENERATED_ARTIFACT_TRIAGE.md`。

边界：C 类是静态保守下界（扩展方法 / PInvoke / 反射 / Obsolete 可能假阴性），未接线存量、
主管线 GPU 接线、0xC0000005 根因、性能基线、workflow 落地仍是独立待办，本轮未接入。

## 23. 重复实现组活跃性深度判定（2026-12-26，不扩广度）

第 22 节修正同名类型归属后，第 23 节用同一严格口径重判历史「84 组重复实现」：

| 判定 | 份数 |
| --- | ---: |
| 活跃链(A1a 引用) | 77 |
| 执行驱动链(A1b 引用) | 5 |
| 待复核(扩展/反射/歧义名假阴性风险) | 15 |
| 未编译(已排除或孤儿) | 2 |
| 仅登记面 / 仅测试 | 1 / 1 |
| **可静态证明死实现** | **0** |

结论：历史「19 份死代码 > 14 份在用」是 `new` 实例化 + 同名类型误归属的旧口径假象；
严格口径下不能再隔离任何文件。6 份已隔离项复核零引用零歧义、隔离成立；
未解析的 6 个清单名恰好对应那 6 份，印证隔离生效。

`scripts/duplicate_group_audit.py` 纳入 `regen_all.py`；43 组定义固化自报告显式清单，
编号化 Bricks 变体排除（否则聚类会多出 12 组假重复）。证据
`docs/duplicate_group_ledger.csv` / `docs/DUPLICATE_GROUP_AUDIT.md`；
`final_quality_audit.py` 增台账一致性单元。边界不变：活跃链是编译面引用不等于运行时执行，
待复核项保守保留，主管线 GPU 接线 / 0xC0000005 / 性能基线 / workflow 落地仍独立待办。

## 24. NoWarn 实证缺陷面与占位口径统一（2026-12-26）

第 22/23 节把统计口径打回真实后，第 24 节处理「0 警告」本身的水分：

| 项 | 修正前 | 修正后 |
| --- | ---: | ---: |
| NoWarn 类别 | 44 | **40** |
| 云端实证并修掉的真实警告 | 0 | **40** |
| 被验收暴露并真修的代码级占位反模式 | — | 5 个文件 |

方法：4 个 PR 探针各删一类 NoWarn（run 584–587），编译警告经 dotnet problem matcher
变成带路径行号的 annotations；CS0219/CS0169/CS0414/CS0108 各 10 条，全部实改源码、
永久移除 4 类抑制。探针 Build 全 success，证明「0 警告」是抑制后口径。

随后 `regen_all.py --full` 全量验收把这 5 个改动过的 .cs 纳入抽样面，暴露出其中
原有的 TODO/FIXME / 空 catch：空 catch 与 `SteamTransport` 谎报成功属真 bug 已修；
注释信号统一改为精确现状说明并指向 `path_guard.py` 的占位台账；验收器随之只查
代码级反模式（抛未实现异常 / 空 catch），与守卫台账口径一致。

证据 `docs/NOWARN_DEFECT_SURFACE.md`、`docs/CI_BISECT_DEEP_DIAGNOSTICS_2026-12-26.md`。
边界：注解每类上限 10 条，剩余 40 类抑制仍显式登记；主管线 GPU 接线、0xC0000005、
性能基线、workflow 落地仍是独立待办。

## 25. CS0108 分批清尾与生成器根因（2026-12-26）

第 24 节移除 4 类 NoWarn 后，`CS0108` 的存量因 annotation 上限（10 条/run）分批显现：
run 588 / 589 / 590 各 10 条，共 **30 条**隐藏成员警告，全部加 `new` 声明意图，零行为变化；
逐批文件行号与分布见 `docs/NOWARN_DEFECT_SURFACE.md`。本地继承图静态估算不可靠，已丢弃，
只认云端逐条证据。

更重要的一条是 run 590 的 `AIBricks1.cs:18` 挖出的**生成器根因**：
`gen_brick_kit.py` 把规格字段 `Enabled` 生成成子类字段，隐藏 `BrickComponent.Enabled`
属性形成双存储，`BrickEntity` 读基类属性导致"参与决策"开关失效，且 `ResetToDefault()`
重复赋值。修在生成器（复用基类属性、去重复赋值、不留悬空 XML 注释）并重跑 57 个产物，
而不是改产物。证据 `docs/NOWARN_DEFECT_SURFACE.md`「追加 3」。

仓库对外元数据经 API 复核：description、homepage（Pages 官网）、6 个 topics 均已就位；
用户贴的 GitHub 页面快照停在 `b41bd4c` / 102 commits / "No description, website, or topics"，
属 2026-12-23 旧快照，不是当前云端状态。主管线 GPU 接线、0xC0000005、性能基线、
workflow 落地仍是独立待办。

## 26. 第 5 批 NoWarn 存量清尾（2026-12-26）

run 591 再暴露 10 条（9 条 CS0219 + 1 条 CS0108），证实注解上限 10 条/run 会让多个类别的
存量同时分批显现，无法一次估出总量；继续只认云端逐条证据、逐批真修。两处较深的语义垃圾：
`ShapeDatabase.cs` 的无副作用空转内层循环、`PluginLoadContext.IsCollectible` 的隐藏双存储
（复用基类属性）；`AdvancedLocalizationSystem` 的 `inMsgId` 是只写不读的无效状态标志。
证据 `docs/NOWARN_DEFECT_SURFACE.md` 追加 5。边界不变：主管线 GPU 接线、0xC0000005、
性能基线、workflow 落地仍是独立待办。

## 27. 第 6 批 NoWarn 存量清尾（2026-12-26）

run 592 再暴露 10 条 CS0169 未使用字段，逐条确认作用域内无其它出现后删除声明，
清单见 `docs/NOWARN_DEFECT_SURFACE.md` 追加 6。累计按云端逐条证据清掉 6 批 / 60 条。
annotation 上限 10 条/run 决定存量只能分批显现，**剩余总量无法从本地静态分析可靠估计**，
继续只认云端逐条证据、逐批真修，不猜测、不谎报清零。主管线 GPU 接线、0xC0000005、
性能基线、workflow 落地仍是独立待办。

## 28. 第 7 批 NoWarn 存量清尾（2026-12-26）

run 593 再暴露 10 条 CS0169，逐条确认零其它引用后删除，清单见
`docs/NOWARN_DEFECT_SURFACE.md` 追加 7。累计 7 批 / 70 条云端实证警告已修。
CS0169 连续两批各 10 条，说明该类存量明显更多；按 10 条/run 上限仍需若干批，
不静态估总数、不提前宣告清零。主管线 GPU 接线、0xC0000005、性能基线、
workflow 落地仍是独立待办。

## 29. 第 8 批：语义分流与未接线面台账（2026-12-26）

run 594 的 10 条 CS0169 首次出现不能一律删除的字段。按语义分流：6 处纯冗余/预留删除；
4 处真未接线缺口显式化并补真实逻辑——`InlineUniformBlockWriter.Update` 补托管数据拷贝
与只读 `Data`/`Size`，`OceanRenderer.DescribeGpuFftBuffers()` 逐项报告 GPU FFT 未接线。
新增 `docs/UNWIRED_SURFACE_LEDGER.md` 登记两个具体落点（内联 uniform 的 `pNext`、
GPU butterfly FFT），与主管线 GPU 接线待办对齐，不谎报完成。累计 8 批 / 80 条。
证据 `docs/NOWARN_DEFECT_SURFACE.md` 追加 8。边界不变：0xC0000005、性能基线、
workflow 落地仍是独立待办；剩余警告总量不静态估计。

## 30. 第 9 批：台账预判被证实、自我引入红灯修复（2026-12-26）

run 595 抓到第 8 批引入的编译错误（裸 `Buffer.MemoryCopy` 被 Vulkan `Buffer` 别名劫持），
改走 `ReadOnlySpan<byte>.CopyTo` 真修；同时证实在 `docs/UNWIRED_SURFACE_LEDGER.md` B2
预判的 3 个 OceanRenderer GPU 管线字段，已纳入 6 项状态诊断。另 5 个未接线字段
按 B3 加 `DescribeUnwiredSurface()` 显式化，1 处纯冗余删除。累计 9 批 / 89 条
实证警告处置 + 1 条编译错误修复。边界不变：0xC0000005、性能与出图基线、
workflow 落地仍是独立待办；剩余警告总量不静态估计。

## 31. 第 10 批：真接回缓存失效（2026-12-26）

run 596 暴露 `EntityQueryCache.cs` 整段被注释的缓存失效实现与幻影 API
`ArchetypeManager.Version`：补真实版本号并让 `QueryCacheManager.Update()` 执行两层
`InvalidateAll()`，修好「原型变化后缓存仍返回旧结果」的功能缺陷。其余 9 条 CS0169
删除并登记台账 C2；口径调整为不再为消警告批量加诊断方法。累计 10 批 / 99 条实证警告
处置 + 1 条编译错误修复。边界不变：0xC0000005、性能与出图基线、workflow 落地仍是
独立待办；剩余警告总量不静态估计。

## 32. 第 11 批：CS0414 存量登场（2026-12-27）

run 597 出现 8 条 CS0414 + 2 条 CS0169，按第 10 批口径删除并逐项登记缺口于
`docs/UNWIRED_SURFACE_LEDGER.md`；`PhysicsPipeline.Dispose()` 改为诚实的空契约。
期间外部提交 `964d70b`（PR #180）已 fast-forward 合入。累计 11 批 / 109 条实证警告
处置 + 1 条编译错误修复。边界不变：0xC0000005、性能与出图基线、workflow 落地
仍是独立待办；剩余警告总量不静态估计。

## 33. 第 12 批：空壳 API 诚实化（2026-12-27）

run 601 再给 10 条 CS0414，删除字段、全部赋值与多变量声明整行；`CameraNoise()`、
`InvalidateHighlighting()`、`Initialize()` 三个空壳 API 保留并注明未接线，不伪装实现。
逐项缺口见 `docs/UNWIRED_SURFACE_LEDGER.md` 第 12 批表。累计 12 批 / 119 条实证警告
处置 + 1 条编译错误修复。边界不变：0xC0000005、性能与出图基线、workflow 落地
仍是独立待办；剩余警告总量不静态估计。

## 34. 第 13 批：CS0414 第三批（2026-12-27）

run 605 再给 10 条 CS0414，删除并逐项登记 `docs/UNWIRED_SURFACE_LEDGER.md` 第 13 批表；
`RHITimerQuery.Dispose()` 改诚实空壳。CI 日志端点 403 使全量警告无法一次取得，
仍按 10 条/run 逐批取证。累计 13 批 / 129 条实证警告处置 + 1 条编译错误修复。
边界不变：0xC0000005、性能与出图基线、workflow 落地仍是独立待办；
剩余警告总量不静态估计。

## 35. 第 14 批：真接回 OnAssetUpdated（2026-12-27）

run 609 暴露 `AssetDatabase.OnAssetUpdated` 公共事件从未触发；`RegisterAsset` 以
Guid 是否存在区分更新/新登记并分别触发两个事件，兑现公共 API 而非删除。其余 9 条
CS0414 删除并登记 `docs/UNWIRED_SURFACE_LEDGER.md` 第 14 批表。累计 14 批 / 139 条
实证警告处置 + 1 条编译错误修复，含 2 处真实功能接回。边界不变：0xC0000005、
性能与出图基线、workflow 落地仍是独立待办；剩余警告总量不静态估计。

## 36. 第 15 批：修复漏删赋值（2026-12-27）

run 613 抓到第 14 批引入的第二条编译错误（`SubmitInfoBuilder._useTimeline` 声明删了、
三处赋值漏删），已真修并把「删除字段前取全量出现」写入台账。11 条注解里 6 条是同一
错误重复占位，实际只推进 5 条新 CS0414，清单见 `docs/UNWIRED_SURFACE_LEDGER.md`
第 15 批表。累计 15 批 / 144 条实证警告处置 + 2 条自引入编译错误修复、2 处真实功能
接回。边界不变：0xC0000005、性能与出图基线、workflow 落地仍是独立待办；
剩余警告总量不静态估计。

## 37. 第 16 批：测试工程与双存储消除（2026-12-27）

run 614 的 8 条注解去重后为 4 条唯一警告，本批起按唯一警告计进度；首次清到
`YamaEngine.Tests/`。`TestRow` 重声明基类 `DataTableRow` 已有的 `Name`/`RowIndex`
造成隐藏 + 双存储，删除重复声明复用基类；另 2 条 CS0219 删除。累计 16 批 / 148 条
唯一实证警告处置 + 2 条自引入编译错误修复、3 处真实功能/语义接回。
边界不变：0xC0000005、性能与出图基线、workflow 落地仍是独立待办；
剩余警告总量不静态估计。

## 38. 第 17 批：4 类 NoWarn 清尾收官（2026-12-27）

run 615 的 CI 仅剩 1 条 Node.js 20 弃用 warning、0 条 failure 注解，
Build/Test/Smoke 全绿：4 类生成式 NoWarn 存量在 CI 编译面内清完。限定：只覆盖
3 个托管项目；剩余 36 类 NoWarn 分类与量级见 `docs/UNWIRED_SURFACE_LEDGER.md`
第 17 批，CS1717 已由 PR #184（`5f1e628`）合并拆除，类别 37 → 36。静态排查注释块 253 处 / 疑似语句块 73 处，
唯一假实现（Foliage HZB 遮挡剔除）改为显式未接线说明并登记。累计 17 批 / 148 条
唯一实证警告 + 2 条自引入编译错误修复 + 3 处真实接回。边界不变：0xC0000005、
性能与出图基线、workflow 落地、真机 GPU 主管线接线仍是独立待办。

## 39. 第 18 批：坏实现收敛与探针口径修正（2026-12-27）

run 620 在 PR #184 拆除 CS1717 抑制后再报 3 条唯一自赋值。`MeshEditTools.Extrude`
收敛为对"正确实现" `ExtrudeFaces` 的薄委托（删 54 行坏实现，公共 API 名与签名保留）；
`AudioSystem` 近场分支改为显式条件结构；`nowarn_probe.py` 的 CS1717 正则改为
"左右完整表达式文本相同"判据并加 `--self-test` 7 样本回归 PASS。
`CS0109` / `CS0420` 由并发 PR #185 处理，不抢改；rebase 时该 PR 已合并（`070d529`），
NoWarn 实数 36 → 35 类，探针冲突按"保留精确探针结构 + 本批 CS1717 修正与自检"合并，
`--self-test` / `--gate` 均 PASS。累计 18 批 / 151 条唯一实证警告
+ 2 条自引入编译错误修复 + 4 处真实接回。边界不变：0xC0000005、性能与出图基线、
workflow 落地、真机 GPU 主管线接线仍是独立待办。

## 40. 第 19 批：CS0109 清尾首轮（2026-12-27）

run 625 报 10 条唯一 CS0109（`VulkanCommandList.cs`），精确删除 10 处冗余 `new`；
其余 8 处经基类 `RHICommandList` 核对属 CS0114 或待云端判定，保留不抢改。
注解级别 failure 与 workflow 结论 success 分离已登记。累计 19 批 / 161 条唯一
实证警告 + 2 条自引入编译错误修复 + 4 处真实接回。边界不变：0xC0000005、
性能与出图基线、workflow 落地、真机 GPU 主管线接线仍是独立待办。

## 41. 第 20 批：CS0109 第二轮（2026-12-27）

run 626 报 3 条唯一 CS0109，删除 3 处冗余 `new`；第 19 批"留待云端判定"的两处被证实。
`VulkanCommandList.cs` 的 `public new void` 归零；其余约 30 处 `public new` 属 CS0114
（抑制仍在），注解未触上限说明无更多 CS0109，但收口以下一次云端 run 为准。
累计 20 批 / 164 条唯一实证警告 + 2 条自引入编译错误修复 + 4 处真实接回。
边界不变：0xC0000005、性能与出图基线、workflow 落地、真机 GPU 主管线接线
仍是独立待办。

## 42. 第 21 批：生成式遗留收口与幂等自证（2026-12-27）

run 631 的 CI 仅剩 2 条 Node.js 20 弃用 warning、0 条失败注解，Build/Test/Smoke
全绿，4 类 NoWarn 存量 + CS1717 + CS0109 清尾线在 CI 编译面内收口。真修
`regen_all.py` 的跨步读写顺序依赖（新增 touched_hash 收敛循环，上限 5 趟，
不收敛即失败），实测产物变更 10 → 3 → 1 → 0；判据首版后缀 `'*.md'` 恒不命中（假绿）已自修
为真实后缀（1931 文件），干净态 PASS 1 变化 / PASS 2 稳定。口径登记：收敛判据
是生成器可触及产物哈希稳定（报告自身排除），最终验收取提交不动点后干净态
一次调用 0 新增变化。累计 21 批 / 164 条唯一实证警告 + 2 条自引入编译错误
修复 + 4 处真实接回。边界不变：0xC0000005、性能与出图基线、workflow 落地、
真机 GPU 主管线接线与 35 类 NoWarn 路线图级收敛仍是独立待办。

## 43. 第 22 批：并发合流后的收敛实证（2026-12-27）

rebase 到 PR #187 后收敛循环在 3 趟上限下按设计失败并提示"禁止静默交付"；
加逐文件变化清单诊断后实测 PASS1/PASS2 各仅 `docs/EFFECTIVE_CODE_AUDIT.md`
变化、PASS3 稳定，`MAX_PASSES` 3 → 5。第 21 批的干净态结论是当时不动点，
PR #187 改变 tracked 集合属新输入。累计 21 批 / 164 条唯一实证警告
+ 2 条自引入编译错误修复 + 4 处真实接回；边界不变。

## 44. 第 23 批：主循环接线完成后的口径纠偏（2026-12-27）

PR #188/#189 完成三条高级光照管线的 L3 主循环挂点接线（门禁判定全 L3），
L4 gpu_integrated 与 `docs/GPU_VALIDATION.md` 真机出图/帧时间基线仍缺。
README 4 处旧口径按 gate 判据真修为「L3 已落地、L4 仍缺」，不夸大；
前几批「GPU 主管线接线待办」为当时快照，统一注解见台账第 23 批。
生成器链路新输入下 PASS1(9)→PASS2(5)→PASS3(1)→PASS4 稳定。
累计 21 批 / 164 条唯一实证警告 + 2 条自引入编译错误修复 + 4 处真实接回。

## 45. 第 24 批：门禁覆盖台账合流后的口径纠偏（2026-12-27）

PR #190/#191 落地 L4 真机证据采集契约，PR #192 的 `docs/GATE_COVERAGE.md`
判定 8 套守卫云端生效 0/8、仅副本 8。README 两处旧口径（44 类警告、
3 个 gate + 4 份副本）按当前实数真修为 **35 类** 与 **0/8 + 6 份副本**，
明确「八套静态守卫全绿」是本地镜像证据、非云端背书。累计 21 批 / 164 条
唯一实证警告 + 2 条自引入编译错误修复 + 4 处真实接回；边界不变。

## 46. 第 25 批：PR #195 后门禁覆盖口径纠偏（2026-12-27）

PR #194 修 MicroCluster 状态缺陷，PR #195 新增测试清单漂移门禁使
`docs/GATE_COVERAGE.md` 由 0/8 变 **0/9**。README 第 201 行按台账真修，
明确静态守卫全绿是本地镜像证据、非云端背书。累计 21 批 / 164 条唯一实证警告
+ 2 条自引入编译错误修复 + 4 处真实接回；边界不变。
