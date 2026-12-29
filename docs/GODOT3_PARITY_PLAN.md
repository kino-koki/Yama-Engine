# Godot 3 级能力接手路线（可执行验收版）

> 本文不是又一份能力矩阵：`GODOT3_CAPABILITY_MATRIX.md`（81 项）、`capability_matrix.csv`、
> `E2E_ACCEPTANCE.md`（S0–S12）已经把「还差什么」说清楚了。本文只回答两件事：
> **按什么顺序做**，以及**每一步凭什么算做完**。
>
> 口径：静态证据 ≠ 运行时等价。行数、登记数、typeof 条目一律不作为通过标准，
> 只认可复现的命令、产物与实测数据。

## 当前起点（2026-12-27）

| 项 | 事实 |
|---|---|
| 工程基线 | `Build & Verify` 云端 600+ 次运行，Windows + .NET 10，`-warnaserror` 三工程 + xUnit + smoke 60 |
| 已知口径 | 「0 错误 0 警告」是 `Directory.Build.props` 显式抑制后口径（现存 40 类 NoWarn） |
| 已有能力面 | 基础渲染闭环真机验证；GJK/EPA/SAT、NavMesh、DSP、Archetype ECS 等算法层真实手写 |
| 已落地增量 | `yama export --platform`（PR #180），S12 的 CLI 落点，`runtimeReady=false` 诚实标注 |
| 最大缺口 | 主管线未接 ReSTIR/SVGF/PathTracer、零公开出图与帧时间基线、编辑器/脚本/导出未过 S3–S12 |

## 里程碑与验收

### M0 · 工程基线守住（已达成，须持续守住）

- 验收：`build.yml` 三 build 全绿 + `dotnet test` + `yama smoke 60`。
- 纪律：新增 C# 一律走 PR 让云端 CI 编译验证后再合入 main；**不在无 SDK 环境直推未编译代码**。
- 反向约束：不再以「清掉一批 CS0169/CS0108」当作阶段性成果，除非它暴露并修复了真实功能缺陷。
- 正向案例（PR #184）：用静态探测定位全仓唯一 CS1717 自赋值并真修，随后拆除该类
  NoWarn 抑制（37 → 36 类），由云端 `-warnaserror` 实测背书；`scripts/nowarn_probe.py --gate`
  与 `docs/nowarn_baseline.json` 把「抑制类别只减不增」锁成阻断式判定。
  这才是 M0 认可的进展：**修真实缺陷 + 净减少抑制**，而非清尾批次。
- 正向案例（PR #185）：核验 2 处 `new` 修饰符均为合法隐藏后拆除 CS0109 抑制
  （36 → 35 类），云端 `-warnaserror` 绿灯背书；同时把 CS0420 的近似探针升级为
  精确探针，实测 16 处真实触发、将其从「拆除候选」纠正为「必要抑制」。
  **纠错与净减少同等重要**：误拆必要抑制会让门禁红灯，不是进展。

### M1 · 把可判定项从真机挪进无头 CI（进行中，本环境可推进）

目标：让 S11/S12 中「契约、清单、可复现性」部分不再依赖 Windows/GPU 就能被门禁判定。

- 已完成：`yama export` + 逐文件 SHA256 清单 + 6 平台契约模板；
  `yama cook`（确定性登记 + 真实依赖图 + 引擎烘焙器 + 无时间戳清单）；
  `yama scene`（16 字段 roundtrip 断言）；`scripts/verify_package.py --self-test` 6 用例，
  并接入 `ci/repo-guards.yml` 落地副本。S3/S11 的字段级与清单级判定已无头化。
- 已完成（PR #183）：`scripts/cli_contract_gate.py` 用真实模板数据做 39 项契约核对，
  在 Basic3D 造包上验证「好包放行 / 篡改与未登记文件被拦截 / 恢复后重新 PASS」；
  `ci/cli-e2e.yml` 落地副本备好「真调用三个命令并核对产物」的门禁（信息项）。
- 已完成（PR #186）：`yama matrix` 一条命令产出 6 平台契约包 + 跨平台配置总账，
  配置列取自真实 `CookPlatformConfig.ForPlatform`；`verify_package.py` 支持
  `--kind matrix`；`cli_contract_gate.py` 扩到 65 项，含 5 数据源多平台一致性
  交叉核对与 6 平台真实数据造包验收；`ci/cli-e2e.yml` 改 6 平台循环。
- 下一步：启用 `ci/cli-e2e.yml` 取得 C# 命令（含 `yama matrix`）的运行实测证据，
  移除 `continue-on-error` 转阻断；在真机产出的包上跑
  `verify_package.py --package <包> --project <项目>` 做实地核对；
  补 `yama build` 的运行时编译入口，让 S12 从契约包走向可运行包。
- 通过标准：同一输入两次运行产出完全一致的 manifest；每个平台契约的
  `formatVersion`/`platform`/`resourceRoot`/`startupScene` 可被机器校验；破坏任一文件后校验失败。
- 所需权限：启用 `ci/` 下的静态 gate 副本需要**带 `workflow` scope 的令牌**或在网页端移动文件，
  当前经典 PAT 只有 `repo`，这是已知硬限制，不绕、不谎报。

### M2 · 主管线接线（核心，需 Windows + .NET 10 + Vulkan GPU）

目标：把「算法原型」变成「出图」。

- 入口：`YamaEngine/Rendering/SceneRendererReal.cs` 与
  `PathTracer.cs` / `ReSTIRDirectIllumination.cs` / `SVGFDenoiser.cs`，
  已有 `docs/UNWIRED_SURFACE_LEDGER.md` 登记 B1/B2 两个具体落点。
- 通过标准：默认开关可复现地跑出至少一张 PBR 帧截图 + 一份帧时间/显存基线，
  归档到 `docs/GPU_VALIDATION.md`；`0xC0000005` 有 minidump 与根因定位，而非仅托管异常兜底。
- 这一步是「从原型到引擎」的分水岭，也是当前最久没动的一项。**除真机外无替代路径**。
- 静态判定进展（PR #187）：`scripts/pipeline_wiring_gate.py` 把接线状态判成
  L0–L4 层级台账（`docs/PIPELINE_WIRING.md`），实测三条管线**全部停在 L2 bridged**：
  类型已实现、已实例化、CPU 桥接层已暴露入口且有 xUnit 覆盖，但
  `RenderScene` 主循环（1009–1164 行）内零调用，`PathTracer.Render(cmd, ...)`
  亦未接入。L3 的达成标准是主循环内逐帧驱动 `ExecuteAdvancedLighting`；
  L4 还需 `PathTracer.Render` GPU command-list 集成 + 真机出图与帧时间基线。
  `--gate` 把级别锁成「只升不降、升级须显式登记」，防止台账与源码漂移。
  这使 M2 的缺口可被机器追问，而非停留在「除真机外无替代路径」的笼统判断。
- 实质进展（PR #188）：补上主循环接缝——`IAdvancedLightingFrameSource` +
  `AdvancedLightingFrameDriver`（不依赖 GPU，纯 CPU 可回归），并在
  `RenderScene` 内插入 `DriveAdvancedLighting()` 逐帧调用点；新增 5 个 xUnit 用例。
  台账实测升级为 **ReSTIR L3 / SVGF L3 / PathTracer L2**（PathTracer 不连带升级，
  仍需主循环内挂点调用或 `Render(cmd, ...)`）。
  **L3 达成 ≠ 默认路径产出帧**：当前无生产侧帧数据源实现，未登记时是显式 no-op；
  L4 还要求 `docs/GPU_VALIDATION.md` 的真机出图与帧时间基线。M2 的剩余缺口
  因此被收窄为「真机 G-Buffer 帧源 + GPU command-list 集成 + 出图/帧时间」。
- 收口（PR #189）：`PathTracerHook` 解耦成 `IPathTracerRenderHook` 接口 +
  `PathTracerHookPolicy`（无 RHI 依赖），RenderScene 新增 2c 步以真实 cmd/相机/dt
  调用挂点；`FakePathTracerHook` 让调用路径可纯 CPU 回归。门禁 L3 收紧为必须有
  真实 `hook.Render(` 且剔除注释后判定。**三条管线现已全部 L3**，L4 仍是唯一
  未达层级，缺 `docs/GPU_VALIDATION.md` 的真机出图与帧时间基线。
- L4 门槛加固（PR #190）：`scripts/gpu_validation_capture.py` 定义真机证据契约并
  `--verify` 严格校验（环境/出图 SHA256/≥30 帧实测序列/显存/崩溃根因/§3 检查项），
  `pipeline_wiring_gate` 的 L4 从「文件存在」改为「证据通过校验」；
  `docs/GPU_VALIDATION_TEMPLATE.md` 给出 4 步真机采集流程。反例实测占位文档与
  纸面 JSON 均无法升 L4。**真机一到即可按模板采集并 `--verify`，随后显式
  `--init-baseline` 登记 L4；在此之前 L4 保持 MISS。**
- 采集链路补完（PR #191）：`gpu_validation_capture.py --collect` 把
  `ProfilerReportData` / `CrashReport` / `vulkaninfo` / PNG / minidump 等真实产物
  **转写**成带 `sources` 溯源的证据，只搬运不生成测量值；内置 `--verify` 通过才
  落盘。模板升级为 5 步流程。现在真机侧从「手工填 JSON」缩短为
  「导出引擎产物 → 喂给 --collect → 独立 --verify → 显式登记 L4」。
- 治理层收口（PR #192）：`scripts/gate_coverage_audit.py` 把「8 套静态守卫
  全部只在 `ci/*.yml` 副本、云端生效 0/8」变成机器判定台账，三态区分
  active / pending-copy / uncovered，`docs/GATE_COVERAGE.md` 给出启用条件。
  这澄清了此前「八套守卫全绿」的准确含义：**本地镜像证据，非云端背书**。
  启用副本需 `workflow` scope 令牌或网页端操作，属权限边界而非代码缺口。
- 真实缺陷修复（PR #193）：查出 `PathTracer.DetectCameraMovement` 注释与代码矛盾
  （说「始终假设移动」，实为 `_frameIndex == 1`，只有首帧重置累积 → 相机移动拖影）。
  抽成无 RHI 依赖的 `CameraMotionDetector`，逐帧比 view/proj/相机位置且历史每帧更新，
  PathTracer 仅委托判定、GPU 管线不变；11 个纯 CPU 用例进入云端 xUnit 套件。
  这属于**渐进式累积正确性**的实质改进，但仍不是画质验证：拖影改善与帧时间
  需真机出图，L4 保持 MISS。
- 状态一致性修复（PR #194）：从既有 MicroCluster 测试的盲区复现并修掉两处
  CPU 缺陷——自动 ID 撞显式 ID 静默覆盖字典、`RemoveCluster` 未清当前帧可见集合
  （已删除 ID 会被 `PopulateCullResult` 当有效图元消费）；用例 7 → 11。
  同时纠正 `PHASE1_GPU_VALIDATION_GUIDE.md` §4 中 2026-11-02 的过时结论
  （原称 BeginFrame/EndFrame 空方法），逐项区分 CPU 已落地与仍占位/空方法的部位。
  口径不变：**CPU 套件绿灯不能替代真机出图**，L4 保持 MISS。
- 测试治理收口（PR #195）：补回本会话新增却漏登记到 `Program.cs` 显式清单的
  15 个用例；新增 `test_inventory_gate.py` 逐类锁定「声明但未登记」集合，
  显式登记 1775 条历史欠账（由 XunitAdapter 反射覆盖，不假装修平）。
  这澄清了「云端 xUnit 套件真实执行」的准确含义：**反射发现路径覆盖，
  显式清单路径需同步登记**；门禁保证两条路径差距不再扩大。
  覆盖审计随之变为 9 套守卫、云端生效仍 0/9。
- CLI 健壮性收口（PR #196）：修掉 `TryParseOptions` 三处边界（参数名被当值
  吞掉 / 缺值文案自相矛盾 / 重复参数静默覆盖）、`PrepareOutput` 跨命令
  「任一清单即整目录删除」的误删风险，以及「已存在空目录被误拒」的注释-代码
  矛盾。`cli_contract_gate` 扩到 86 项（含 12 例等价语义回归，明确标注非 C#
  运行实测）。这是 CLI 入口的正确性加固，不涉及渲染能力，L4 保持 MISS。
- 遗留边界收口（PR #197）：给 SceneCommand 补**不删目录**的
  `EnsureReportOutput` 守卫（上一轮保留差异的理由是不引入数据丢失风险，
  本轮补的是不向无关目录写报告），契约门禁 86 → 95 项并用结构断言钉死
  「方法体不得含 Directory.Delete」；同时修正 `test_inventory_gate` 按
  「最近 class 声明」归属方法的解析失真（嵌套辅助类导致 52 条假 orphanCalls），
  改为大括号配对的 class 块归属，并把 orphanHash 纳管。基线显式重算：
  类 230→228、欠账 1775→1723、无声明调用 52→0，声明/登记数不变——
  **解析精度提升，不是修平欠账**。L4 保持 MISS。
- 门禁判据加固（PR #198）：复现并修掉 `pipeline_wiring_gate.code_only()` 只剔
  `//` 的三类虚假升级（块注释里的假调用冒充 L3 接线）与两类假回退（字符串里
  `//` 误截、注释里 `}` 截断方法体），改为 C# 词法级等长屏蔽；补 `--self-test`
  12 例。`cli_contract_gate` 新增 G 组锁定 `KnownMarkers` ↔ `GENERATED` ↔
  命令 marker 表 ↔ `CLI_CONTRACT`（95 → 99 项）。
  **收紧判据后三条管线仍是 L3，基线无需重算** —— 当前 L3 是真实调用点。
  口径：无 C# 改动，L4 保持 MISS。
- 判据抗冒充加固（PR #199）：复现并修掉 `cli_contract_gate` 与
  `pipeline_wiring_gate` 同构的「注释冒充修复/契约」漏洞（把实现删掉、
  注释里写回 token 仍 99/99 PASS）。抽出共享 `scripts/csharp_lex.py`
  提供纯代码视图与「只剔注释、保留字符串文案」两种视图，
  `pipeline_wiring_gate` 去重 62 行（461→398）；补
  `cli_contract_gate --self-test` 10 例与 `csharp_lex --self-test` 17 例。
  覆盖审计纳入第 10 套守卫，**云端生效仍 0/10**；
  `pipeline_wiring` 三条 L3 基线不变。口径：无 C# 改动，L4 保持 MISS。
- 判定残留收口（PR #200）：`measure()` 内散落的原始文本 `in t` /
  `re.search(..., d)` 仍能被纯注释冒充（4 个能力标记全 True、三条 L0 全 PASS）。
  改为判定统一走 `csharp_lex.code_only` 视图、展示仍用原文，
  `PIPELINE_WIRING.md` 逐字节未变；`--self-test` 12 → 14 例
  （含防冒充与防假回退两例）。三条 L3 基线不变、无 C# 改动，
  L4 保持 MISS。
- 引擎侧性能优化（PR #201，本路线首个真实 C# 性能改动）：`AssetSigner.Sign`
  / `Verify` 从整文件 `byte[]` 改 `ComputeHash(Stream)` 流式、`Verify` 长度
  短路提前，`SignCookDirectory` 用 `IncrementalHash` 替代 StringBuilder 大
  字符串 + 整串字节数组。**哈希结果逐字节不变、签名兼容不破**；8 个纯 CPU
  用例含 4MB 文件分配防回退，测试清单基线显式重算（3451→3459 声明）。
  云端 `-warnaserror` + xUnit 真实执行背书。口径：CPU/IO 层，不改 GPU 路径，
  L4 保持 MISS。
- 引擎侧性能优化第二波（PR #202）：`BuildPipelineReal.ComputeScriptHashes`
  / `ComputeFileHash` 与 `ShaderVariantManager.ComputeFileHash` 三处
  `File.ReadAllBytes` 改 `SHA256.HashData(stream)`，去掉脚本清单与缓存键
  路径上的整文件数组与每文件 SHA256 实例。**哈希与清单格式逐字节不变**；
  7 个反射调 private 方法的纯 CPU 用例（含 3 条分配防回退），
  清单基线重算（3459→3466 声明）。首次 CI 红灯、日志读取被 403 拒后
  加固阈值与格式断言转绿，如实记录。口径：CPU/IO 层，不改 GPU 路径，
  L4 保持 MISS。
- 深度优化（PR #203）：新增共享 `YamaEngine/Core/HashUtil.cs`，把全仓
  **38 → 1** 处一次性 `SHA256.Create()`、**12 → 0** 处三段式 hex、
  **14 → 0** 处两段式 hex 收敛到静态 `SHA256.HashData` +
  `Convert.ToHexStringLower`，覆盖 20 个 C# 文件 36 处调用点。
  唯一保留的是 `PackageManager.cs` 的 `TransformBlock` 增量哈希（确需
  HashAlgorithm 接口）。三种 hex 写法恒等 ⇒ 缓存键与签名口径逐字节不变。
  新增 `hash_hotspot_gate`（9 例自测，含修掉自身嵌套括号漏报）、
  `HashUtilTests` 10 例，覆盖审计 **0/11**。
  口径：CPU/IO 层，不改 GPU 路径，L4 保持 MISS。
- 算法与结构迭代（PR #204）：CRC32 全仓 **8 份实现收敛到单一
  `YamaEngine/Core/Crc32.cs`**——4 处逐位 O(8n) 升级为表驱动 O(n)，
  2 份 `[ThreadStatic]` 每线程表 + 3 份各自 static 表改为进程级唯一
  一份；多项式常量 8→1、表生成函数 4 套→0、8 个文件净减 158 行。
  公开 API 签名与全部辅助方法原样保留，调用方零改动；
  PNG/网络/存档/bundle 的 CRC 值逐位不变（10 个纯 CPU 回归 +
  反射核对 5 个私有壳）。新增 `crc32_algorithm_gate`（8 例自测，
  刻意不限制非 CRC 用途的 `[ThreadStatic]`），覆盖审计 **0/12**。
  两次 CI 红灯均为测试侧问题并如实记录。口径：CPU 算法层，
  不改 GPU 路径，L4 保持 MISS。
- 算法与结构迭代（PR #205）：Adler-32 **4 份「每字节 2 次取模」实现
  收敛到单一 `YamaEngine/Core/Adler32.cs`，升级为 zlib NMAX=5552
  延迟取模（每 5552 字节才取模 2 次，结果逐位等价，uint 边界
  363,767,040 < 2^32）**；2 份重复 zlib 压缩壳 → `Core/ZlibUtil.cs`。
  4 个文件净减 61 行，`65521` 常量 5→1、CMF 头 2→1、旧逐位特征 4→0。
  9 个纯 CPU 回归（含 RFC 1950 标准向量、Nmax 边界、不对齐分段增量、
  zlib 容器逐字节比对与解压还原、反射核对 6 个私有壳）；
  新增 `adler32_algorithm_gate`（8 例自测），覆盖审计 **0/13**。
  PR CI 一次绿灯。口径：CPU 算法层，不改 GPU 路径，L4 保持 MISS。

### M3 · 编辑器与脚本闭环（需 Windows App SDK 1.8 + VS）

- 对应 S3–S10：项目→场景→保存→重启 roundtrip、场景热编辑语义、挂脚本运行、
  热重载状态迁移、调试器断点/单步/变量、远端检查器与实时摄像机复制。
- 通过标准：逐条按 `E2E_ACCEPTANCE.md` 的命令执行并归档输出；任一红即不算达成。
- 前置：`EDITOR_WIRING.md` E1–E9 的接线核验、`BUILD_DECISIONS.md` D1 热重载双轨收敛。

### M4 · 导出矩阵与生态（需真机编译 + 签名环境）

- 对应 S11/S12 终态：6 平台 `runtimeBinary` 真编译、`requiredNative` 落地、
  干净机器解压即运行、签名 / 商店分发、外部 PR 与签名 tag。
- 通过标准：每个平台出一份真实可运行包 + 干净机器启动记录；`capability_matrix.csv` G3-081
  从 `缺失` 变为有外部验证证据。

## 判定规则

- M0 绿 + M1 脚本化验收通过 = 工程与契约层可信，**不等于**达到 Godot 3 能力。
- **M2–M4 任一条未过，不宣称「达到 Godot 3 级别」**。
- 每一步都要求：可复现命令 → 真实产物 → 归档证据；缺任一环视为未完成。

## 环境/权限清单（诚实列出）

| 缺什么 | 影响 | 谁能补 |
|---|---|---|
| 本地无 .NET SDK / Windows / GPU | 无法本地编译验证 C#，只能靠云端 CI 与真机 | PR + GitHub Actions 已覆盖编译；真机项仍需本人执行 |
| PAT 仅 `repo` scope | 无法写入 `.github/workflows/`，静态 gate 副本未生效 | 换带 `workflow` scope 的令牌，或网页端移动 `ci/*.yml` |
| MITNC-1.0 非 OSI 开源 + 定向排除条款 | 限制企业采用与外部贡献 | 生态目标明确后再评估许可证调整 |
