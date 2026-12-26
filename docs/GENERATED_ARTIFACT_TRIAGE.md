# 大范围生成遗留缺陷：深度收口（2026-12-26）

> 本轮不扩广度：不新增功能、不新增功能点、不把未接线实现接入主管线。
> 只做三件事：**把虚高的有效代码口径打回真实**、**把生成式残留逐文件判定并隔离损坏产物**、
> **撤回实测无效的诊断基础设施**。所有数字可由仓库内脚本复现。

## 1. 最严重的一条：同名类型归属造成 10.2 万行虚高

`effective_code_audit.py` 旧口径把「某个声明类型名出现在其他编译文件」直接算作本文件被引用。
逐文件批量生成在多个文件里各自声明了同名类型（`Rect`、`CacheEntry`、`RaycastHit`、
`WAVEFORMATEX`、`WAVEHDR`、`PendingBuffer`、`BitReader`、`NetworkReplicationSystem` 等），
于是**别处对同名类型的真实引用被计成本文件的业务调用链**。

实测样例（修正前被判 A1a，实际唯一声明类型全仓零外部提及）：

| 文件 | 行数 | 撞名类型 | 撞名在其他编译文件被提及 |
| --- | ---: | --- | --- |
| `YamaEngine/Modeling/UVUnwrapTools.cs` | 1163 | `Rect` | 6 个 |
| `YamaEngine/ECS/EntityQueryCache.cs` | 554 | `CacheEntry` | 4 个 |
| `YamaEngine/Physics/PhysXIntegration.cs` | 497 | `RaycastHit` | 5 个 |
| `YamaEngine/Audio/MiniaudioBackend.cs` | 187 | `PendingBuffer` / `WAVEFORMATEX` / `WAVEHDR` | 1–2 个 |

抽查 `RenderGraphV2.cs`（35 个唯一声明名）、`NetworkReplication.cs`（26 个）、
`PhysicsSerialization.cs`（26 个）：唯一声明名被其他文件提及数均为 **0**，
修正前却全部靠 1–6 个同名歧义类型混进 A1a。

**修法**：只有「全仓唯一声明」的类型名才能作为本文件的引用归属证据；多文件同名声明的
类型名从归属判定中剔除（静态无法消歧，保守下界）。台账新增「同名歧义类型数」列披露。

| 指标 | 修正前 | 修正后 |
| --- | ---: | ---: |
| 强有效代码 A1+T | 961,723 | **859,397** |
| 广口径 A+T | 973,732 | **872,749** |
| A1a | 580,228 | **479,245** |
| A1b | 317,049 | **315,706** |
| A2 | 12,009 | **13,352** |
| B | 0 | **15,164** |
| C | 343 | **86,162** |
| 强有效占「编译集+测试」 | 98.73% | **88.23%** |
| 广口径占比 | 99.96% | **89.60%** |

这不是「代码变少了」，是过去把约 10.2 万行未接线实现误算成有效代码。C/A2/B 合计
**148 文件 / 114,678 行**现为可核对的未接线存量，不再是黑洞。

## 2. 全仓扫描截断 / 拼接式生成产物

对全仓 **1286 个 .cs** 做大括号净差与尾部截断扫描，疑似 4 个：

| 文件 | 净差 | 结论 |
| --- | ---: | --- |
| `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 32 | **真实截断损坏**：751 行，首行 `using Systemusing System;` 拼接残留，尾部停在 `/// <summary`，`{` 57 / `}` 25 |
| `YamaEngine.Tests/YamaScriptBindingLoaderTests.cs` | 3 | 字符串插值里的 `{` 造成假阳性，编译集内且 CI 全绿 |
| `YamaEngine/CodeEditing/CodeFormatter.cs` | 3 | 同上 |
| `YamaEngine/GameFramework/SceneManagementReal.cs` | 3 | 同上 |

损坏产物已 `git mv` 到 `ci/truncated-generated/ScriptHotReloadSystem.cs`：**保留原始字节取证，
不补写、不接入编译集、不计入任何有效代码口径**。它原本就不在 csproj 编译集内，因此此前
从未被 `-warnaserror` 或 `dotnet test` 发现——这正是「生成了但没人编译」的典型代价。

## 3. 35 个「生成了但从未进编译集」的文件逐项判定

`docs/orphan_file_ledger.csv` 逐文件固化：未编译原因（显式 `Compile Remove` / 顶层目录未纳入
`Compile Include`）、声明类型数、唯一声明名数、唯一名外部提及数、性质标签、处置结论。

性质分布：测试/自跑 19、PInvoke 4、反射 4、扩展方法 2、内嵌 Python 生成器 2、
普通实现 3、反射+截断损坏 1。`path_guard.py` 从「对 5 个已知目录输出模糊 WARN、从不核对文件」
升级为**逐文件覆盖校验**：现存 10 个 ORPHAN 必须都在台账里，缺失即 error；台账 35 行覆盖
全部 35 个未编译文件。8 条 DCC 默认安装路径 WARN 为允许项——`DCCBridge.SetApplicationPath`
已有公开 API 可覆盖，不需要改代码。

## 4. 撤回实测无效的诊断基础设施

`2881eec` 加的 `Directory.Build.props` → `SurfaceTrxFailures`（`AfterTargets="VSTest"`，
把 trx 失败用例以 `::error::TRXFAIL` 输出）在两种实现下都被 CI 证伪：

| 实现 | 探针 run | 注解结果 |
| --- | --- | --- |
| 内联 PowerShell | 579 | 仍只有 2 条（Node20 警告 + exit code 1） |
| 独立 `ci/surface_trx_failures.ps1` | 580 | 同上，无 TRXFAIL |

原因：MSBuild `<Exec>` 输出经 `dotnet test` 的 MSBuild 层捕获后不再以行首工作流命令到达
step stdout。本轮已**完整撤回该 target 与脚本**，避免留一个看似有用实则无效的机制。
`docs/CI_BISECT_DEEP_DIAGNOSTICS_2026-12-26.md` 记录证伪链；CI 内部诊断量不可回读
（job log / artifact 403、无 `workflow` scope）仍是硬限制，失败定位继续用已验证的
`ProbeFrom/ProbeTo` + PR 并发 CI 二分。

同批保留的真修复：`final_quality_audit.py` 抽样模式不再覆盖 `docs/` 下的全量验收证据
（抽样只写 `artifacts/`）。

## 5. 边界（不宣称修好的部分）

- C 类是**静态保守下界**：扩展方法、PInvoke、反射注册、Obsolete 兼容壳可能造成假阴性，
  因此不删除、不强行接线，只登记证据。
- 114,678 行未接线存量与既存的「主管线接线缺口 / 84 组近似重复实现 / 0xC0000005 根因 /
  性能基线 / workflow 落地」仍是独立待办，本轮按「不扩广度」要求**没有**把它们接入。
- 所有 C# 改动仅限脚本与配置；本轮未新增或修改任何参与编译的引擎 .cs 源码，
  云端 Build `-warnaserror` / dotnet test / Headless Smoke 由 CI 实测复核。

## 6. 排除规则收紧后暴露的连锁缺陷（同轮真修）

排除 `ci/truncated-generated/` 后，`gen_api_reference.py` 不会自动删除上一轮的
`by-subsystem/ci.md` / `deep-dive/ci.md`，751 行截断文件继续以 19 个类型条目留在 API 面。
连带清出 4 个早已无对应源码的陈旧命名空间页（`MockEngine`、
`YamaEngine.Scripting.Generated` 的 by-namespace / signatures 各一份）。逐项真修：

| 缺陷 | 修复 |
| --- | --- |
| 生成产物陈旧残留 | `gen_api_reference.py` 生成前清理带本生成器头标记的 .md，手写文档不受影响 |
| `effective_code_audit.line_count` 对"已删未提交 tracked 文件"崩溃 | 返回 0，并注明理由（git ls-files 仍列出删除项） |
| `final_quality_audit` 把删除记录当文件单元判「文件可读」失败 | 只验收工作区现存文件 |
| 任何新改动的 `scripts/gen_*.py` 未登记 `GENERATOR_OUTPUTS` 就误判「生成器幂等」失败 | 补登记 `gen_api_reference.py` 及其产出；`check_file` 缺口由登记消除 |

最终 `regen_all.py --full`：全量验收 **624 单元 / 4236 检查 / 0 不达标**，
`path_guard` PASS，`effective_code_audit` 口径与 README / EFFECTIVE_CODE_AUDIT /
CHANGELOG / STATUS 第 22 节一致。API 参考收敛到 **11435 类型 / 107515 成员签名**。
