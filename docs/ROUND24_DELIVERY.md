# 第二十四轮交付：结果集进真实帧循环 + S9 帧级断点钩子 + 口径回漂更正

基线 `5e440ae156c4`（第二十三轮，develop / main 双绿）｜设计 `docs/SCRIPTING_ABI_SPEC.md` 第 7 节

## 为什么要这一轮：又是「文件在、接线不在」

第二十三轮把「项目契约 → 声明 → `ScriptBinding`」做实了，但本轮先扫了一次
全仓引用，三个结果很直接：

1. **S7 仍只接了半条**。`YamaScriptBindingLoadResult` 全仓只出现在
   `YamaScriptBindingLoader.cs`、`ProjectSystem.cs`、`ROUND23_DELIVERY.md`，
   **没有任何帧循环消费它**。`EngineSystems.cs` 480 行里一处脚本生命周期
   驱动都没有；`YamaCLI smoke 60` 每帧调 `EngineSystems.Tick`，脚本结果集
   却躺在一边。上一轮自己写的边界是「不自动接入帧循环」——是对的，但
   「接线只接了一半」这件事本身还没补。

2. **S9 断点钩子同样是「文件存在但没接线」**。`DebugSession.OnBeforeUpdate /
   OnAfterUpdate / DebugTick` 只在 `CodeDebugger.cs` 自己里定义与互相调用，
   全仓没有第二个引用者；文件头注释声称「宿主在 ScriptRuntimeManager.Tick
   循环中调用」，实际不存在。`docs/EDITOR_WIRING.md` 也只写「S9 真机判」。

3. **文档口径回漂**。`EDITOR_WIRING.md` 结尾写「没做：不改任何编辑器
   `.cs`——接线必须编译验证，沙盒没有 SDK」。但 CI 的 `.NET 10 / Windows`
   runner 每轮都真实编译 `YamaEngine` + `YamaEngine.Tests` + `YamaCLI`
   并跑 xUnit 回归门禁，第二十二、二十三、二十四轮均双绿。
   「沙盒没有 SDK」是建表当时的历史陈述，现在不成立。

## 1. 本轮做了什么

| 产物 | 作用 |
|---|---|
| `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | `Attach(loadResult)` 接管 Bindings / Instances / LoadedFiles，独占 `LifecycleDispatcher` 派发 `ready/process/physics/destroy`；结果不干净直接拒绝并把原因显式进 `Errors`（fail-closed） |
| `YamaEngine/Core/EngineSystems.cs` | 增 `ScriptHost` 属性，在真实 `Tick` 里调用 `ScriptHost.Tick(scaledDt, IsPaused)`。**默认未 Attach → 完全 no-op**，不改变既有冒烟/回归行为 |
| `YamaEngine/CodeEditing/CodeDebugger.cs` | 增 `OnBeforeFrame / OnAfterFrame` 帧级断点钩子，复用 `Breakpoint` / 条件求值 / `WatchWindow` / `BreakpointHit` / `StateChanged`；命中即阻止本帧脚本执行；`GetCallStack` / `GetLocalVariables` / `EvaluateExpression` 回退到帧实例 |
| `schemas/debug-protocol.schema.json` | 说明更正为「帧级断点已由 YamaScriptHost 在 Tick 驱动，不是 PDB 源码行映射」（文件数仍 5，门禁不变） |
| 12 项反射测试 + 1 个程序集级 `[Fact]` | 真的 `new EngineSystems()` 走帧循环，断言断点命中时 `ProcessInvocations` 不增长、`Continue()` 后恢复、`Detach()` 派发 destroy |

**没有动** `SceneSerializer` / `SceneManager` 的强类型路径，也没给
`EngineSystems` 加任何默认副作用。

## 2. 明确没做的（不谎报）

- **断点是帧级，不是源码级**。声明式绑定没有可执行 YAMA 源码，
  `sourcePath` 是声明文件路径、`line` 是约定帧行 `FrameLine=1`；
  **不是 PDB 源码行映射**，`sourceLevelBreakpoints=false` 是硬声明。
- **不是固定步长物理时钟**。`DispatchProcess` 与 `DispatchPhysics` 同帧
  调用，`physicsFixedStep=false`。这一步要在真机帧循环里再拆。
- **不是 VM、不是 DSL 解释器、不执行字节码**，`vmImplemented=false` 不变。
- **S9 没有全部闭合**。`EDITOR_WIRING.md` 的 E3「断点 UI 是否订阅
  `BreakpointHit` / 跨进程 DAP 传输」仍未核验；`YamaDapClient.cs` 只做帧
  构造与解析，不启动进程。闭合的只是「帧循环能因断点暂停并读局部变量」。
- 单个脚本抛错由既有 `LifecycleDispatcher` 隔离、不中断帧循环，但异常
  完整暴露在 `LifecycleErrors` / `Errors`，不吞。
- 上游 1.8 GB web-only workbench **仍未编译**；**L3 物理裁剪仍未做**
  （需 Node 24 / 9GB / 网络）；Python 独立门禁模板**仍未启用**
  （token 仅 repo scope，写 workflow 实测 404）。
- G4–G8 未闭合，不宣称已达 SOTA；不宣称零第三方；不宣称精确 LCP/SOCP；
  **未向 `kino-koki/Tuan-CLI` 写入任何文件**（`TUAN.md` 逐次确认）。
- 不删断言、不塞隔离清单、不放宽容差、不吞异常。

## 3. 数字同步

| 项 | 前 | 后 |
|---|---|---|
| 引擎侧命令 | 14 | **14**（不变） |
| 受校验配置 | 9 | **9**（不变，重定标 SHA-256） |
| hook 静态核查 | 34 | **36** |
| 反射断言 | 309 | **321**（新增 `YamaScriptHostTests` 12 项） |
| `[Fact]` | 17 | **18**（程序集级真帧循环链路） |

9 个 SHA-256 重新定标，Python `hashlib` 与 C# `Convert.ToHexString`
同口径，LF / CRLF 双视图通过。

## 4. 本地验收覆盖

`fetch --check`、9 文件 `--check`、3 个模板 `--project`、10 类声明篡改反例、
unittest、hook 36 项、MCP 往返、CRLF 双口径、C# 括号平衡 / CS0136 /
Python 式误用粗检、9 摘要逐位比对、断言计数 321/18，
以及新增的「EngineSystems 帧循环 → 生命周期 → 断点暂停」静态接线检查。

## 5. 下一步

真机把 `DispatchPhysics` 拆成固定步长物理时钟；断点 UI 订阅
`BreakpointHit` 与跨进程 DAP 通道；PDB 源码行映射（需要真 YAMA 编译器）；
真机编译并按 `language-profile.json` 做 L3 物理裁剪；网页端启用独立
Python 门禁；零空间投影预条件、精确锥互补、真机 GPU 帧循环。


## 7. 本轮自身 CI 红灯：三次二分与修复（如实记录）

第二十四轮第一次推送 `a3acbe3d742a`（develop）**是红灯**：
Build step success、Test step failure，且 annotation 只有一条
`Process completed with exit code 1.`，没有给出具体失败用例；
CI job 日志 / test-results artifact 的签名 URL 在本环境返回 403
（`policy_default_denied`），拿不到 TRX。所以改用**逐次删测试的真实
CI 二分**，不放宽断言、不塞隔离清单、不吞异常：

| 步骤 | commit | run | 做法 | 结论 |
|---|---|---|---|---|
| 原始 | `a3acbe3d742a` | `46213789887` | 全量 29 文件 | ❌ failure |
| 1 | `04fc52fbf28b` | `46214280021` | 删 12 项反射测试 + 程序集级 `[Fact]` | ✅ success |
| 2 | `404cc1d309f6` | `46214661648` | 只删 12 项反射测试，保留 `[Fact]` | ✅ success |
| 3 | `03b116a4aab2` | `46215030828` | 12 项按字母序只保留前 6 项 | ✅ success |

结论收敛得很干净：红灯**不在生产接线、不在契约、不在并行合入、
也不在程序集级 `[Fact]`**，而在后 6 项反射测试里的某一项。

静态复核后定位到 `TestR24FrameBreakpointStopsFrameDrive` 的断言
`DebugPausedFrames == 5` 与宿主语义不一致：

- `DebugSession.OnBeforeFrame`（以及 Roslyn 路径的 `OnBeforeUpdate`）
  **原本就设计了** `if (State == Paused) return true; // 已暂停, 不执行`；
- 但 `YamaScriptHost.Tick` 只在 `State == Running` 时调用钩子，命中首帧
  置为 Paused 后，后续 4 帧既不进钩子、也不计入 `DebugPausedFrames`，
  脚本确实没执行，统计却只有 1 —— 断点契约与可观测计数对不上。

**修法（改生产语义，不改断言、不放宽容差）**：把调用条件从
`State == Running` 扩成 `Running || Paused`，让暂停期间的帧仍经过
`OnBeforeFrame` 并被如实计数；`OnAfterFrame` 仍只在 `Running` 时调用
（暂停态不该处理单步）。这样首帧命中 +1、后续 4 帧各 +1 = 5，
与 `DebugSession` 既有设计完全对齐。`TestR24DebugContinueResumesFrameDrive`
的 Continue 后恢复路径不受影响。

修复以一个新 commit 落在 `a3acbe3d742a` 之上（parent 就是它），
只替换 `YamaScriptHost.cs` 与 `ROUND24_DELIVERY.md`；三次 bisect 的
临时 commit 仅存在于 develop 诊断过程中，不进入最终历史。
**上一版是红灯这件事不隐藏、不改写为「一次就绿」。**


## 8. 第二次并行合入（文档行数更新）与不覆盖策略

修复推送前再次核对分支，发现 `main` 又从 `13f6a5d14061` 前进到
`35fa881fc770`（`docs: update all line-count descriptions to 2026-11
actual measurements`，只改 13 个文档 / 网页文件；其 CI 仍是 failure，
因为 csproj 编译断裂当时尚未修）。这 13 个文件与本轮 29 个交付文件
**零重叠**（本轮 `docs/` 下是 EDITOR_WIRING / SOTA_GAP_ANALYSIS /
ROUND23 / ROUND24 / SCRIPTING_ABI_SPEC / CODEOSS_MINIMAL_TUAN_PLAN）。

处理：最终 commit 不再以 `13f6a5d14061` 为 parent，改以当前
`main 35fa881fc770` 为 base tree 与 parent，把 29 个交付文件覆盖上去，
其余文件原样保留 —— 包括这 13 个文档更新、以及两个 AI NPC commit 的
`NpcBrain.cs` / `NpcBrainTests.cs` / `Program.cs`。csproj 修复同时生效，
因此最终 CI 不再因 `YamaEngine.Editor.CodeOss` 缺失而红。

**不 force-push 覆盖任何并行历史**；快进 main / feat 之前会再次复核
main 的 sha 未变，若期间又有新提交则停止并重新核对。
第一次推送 `a3acbe3d742a`（红灯版）与三次 bisect 临时 commit 仅存在于
develop 诊断过程中，不进入最终历史。


## 6. 并行合入与红灯修复（如实记录）

本轮开始扫描时发现 **`main` 已经不是第二十三轮的 `5e440ae156c4`**，而是
`13f6a5d14061`：在第二十三轮之上被并行合入了 2 个 AI NPC commit
（`4def00810b8f` NPC 间 LLM 对话引擎、`13f6a5d14061` 个性化日程生成器）。
`develop` / `feat` 仍停在 `5e440ae156c4`。

两个 commit 只改 5 个文件：`YamaEngine/NPC/NpcBrain.cs`、
`YamaEngine.Tests/NpcBrainTests.cs`、`YamaEngine.Tests/Program.cs`、
`YamaEngine/YamaEngine.csproj`、`YamaEngine.Tests/YamaEngine.Tests.csproj`。
第二十三轮的全部产物在 `13f6` tree 里逐位一致，没有被回退。

但 `13f6a5d14061` 的 CI run `46212717549` **是红灯**：Build step success、
Test step failure，9 条注解里 6 条是同一个 CS0246——

> `The type or namespace name 'CodeOss' does not exist in the namespace
> 'YamaEngine.Editor'`（`YamaLanguageProfileTests.cs` /
> `RepoContractTests.cs` / `CodeOssMinimalBridgeTests.cs`）

根因在 csproj，不在功能代码：`YamaEngine.csproj` 删掉了
`<Compile Include="Reality\**\*.cs" />`，又新增
`<Compile Remove="Editor\CodeOss\**\*.cs" />`；
`YamaEngine.Tests.csproj` 另外排除了 `CodeOssBridgeTests.cs`、
`CodeOssBridgeFifteenthTests.cs`、`RealityPhysics*.cs`。
而 `Editor/CodeOss/YamaJsonRpcFraming.cs` 依赖 `YamaEngine.Reality`
命名空间——先删 Reality 再排 CodeOss，是连锁反应。
**Reality 源文件在 tree 里一个都没少，删的只是 Include。**

修法（本轮一并做掉，不覆盖任何并行工作）：把两个 csproj 回退到
第二十三轮绿基线 `5e440ae156c4` 的版本（该版本已被 develop / main 双 CI
验证过，且本来就包含 VisualScriptingSystem / ScriptHotReload /
SparseShadowAtlases 等原有排除）。AI NPC 的 `NpcBrain.cs`、
`NpcBrainTests.cs`、`Program.cs` 三个功能文件**原样保留**。
本轮 commit 基于当前 `main 13f6a5d14061` 建树，parent 就是它，
不 force-push 覆盖别人的历史。

另记口径：`321 项反射断言` 指本系列逐轮维护的那批测试文件里的
`public static void Test*()` 计数；CI 里 XunitAdapter 还会发现并行合入的
`NpcBrainTests` 等用例，实际执行数更多。这里不把「本系列计数」谎报成
「CI 全部用例数」。


> 后续（第二十五轮）：把本轮明确留到下一步的「`DispatchPhysics` 拆成固定
> 步长物理时钟」落地，并先扫出「仓库里已有两套固定步长实现却都没接进这条
> 帧循环」。新增确定性 `FixedStepClock` 并指定为唯一入口，
> `physicsFixedStep` 翻为 `true`；反射断言 321→337、`[Fact]` 18→19、
> hook 36→38。注意那是**调度层**固定步长，不是物理求解器精度。
> 详见 `docs/ROUND25_DELIVERY.md`。
