# 第二十五轮交付：确定性固定步长物理时钟接线 + 唯一入口指定

基线 `5793fad0db1d`（第二十四轮，develop / main / feat 三分支双 CI 全绿）｜设计 `docs/SCRIPTING_ABI_SPEC.md` 第 8 节

## 1. 为什么要这一轮：实现早就有，接线却不在

第二十四轮结尾把下一步写成「真机把 `DispatchPhysics` 拆成固定步长物理时钟」。
本轮先扫全仓引用，结果不是「没有实现」，而是**同一类「文件在、接线不在」**：

| 已有实现 | 引用位置 | 为什么不能作为 `EngineSystems.Tick` 的时间源 |
|---|---|---|
| `TimeManager.GetFixedStepCount(ref float accumulator)` | `YamaEngine/Core/TimeManager.cs` | 全局单例 + `Stopwatch` 真实时钟；无头冒烟 / 单测不可复现，多个 `EngineSystems` 共享同一累加器 |
| `RuntimeGameLoop.RunFixedSteps(deltaTime)` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 构造必须传 `RuntimeWorld` + `IRenderDevice`，`RenderFrame` 走渲染设备；引入 GPU/渲染依赖 |
| `RuntimeLoopOptions.UseFixedStep` | 同上 | 默认 `false`，只服务 `RuntimeGameLoop`，不是 `EngineSystems.Tick` 的配置 |
| `FixedStep` / `Accumulator` / `MaxSubSteps` 字样 | `ECS/ComponentSystemGroup.cs`、`Reality/RealityPhysicsWorld.cs`、`Physics/PhysXIntegration.cs` 等 | 都不在 `EngineSystems.Tick` 调用链上 |

全仓 `FixedStep` 26 处、`Accumulator` 44 处、`MaxSubSteps` 10 处，而
`EngineSystems.Tick → YamaScriptHost.Tick` 仍是「每帧一次
`DispatchPhysics(deltaSeconds)`」；`language-profile.json` 与
`integrations/tuan_cli/contract.json` 都如实写着 `physicsFixedStep=false`。
第二十四轮自己写的硬边界「process 与 physics 同帧，不是固定步长物理时钟」
也还在。所以这一层确实没做。

## 2. 本轮做了什么

| 产物 | 作用 |
|---|---|
| `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 确定性累加器：**指定为脚本 `_physics_process` 的唯一入口**。不读时钟、无全局状态、不碰渲染；默认 `1/60`、最多 8 步/帧；触顶显式丢弃超额并暴露 `DroppedSeconds` / `ClampedTicks`；NaN / Infinity / 负 delta 显式拒绝并计入 `RejectedTicks` |
| `YamaScriptHost.cs` | `OnProcess` 仍每帧一次；`OnPhysics` 改成按 `FixedStep.Advance(deltaSeconds)` 返回的步数循环派发，**每步传固定的 `FixedDeltaTime`**；断点暂停 / 引擎暂停的帧在 `return` 前不 `Advance`，物理时间冻结；`Attach` / `Detach` 重置时钟 |
| `EngineSystems.cs` | 只加口径注释：脚本物理时间源是 `ScriptHost.FixedStep`，`PhysicsScene.Update` 仍每帧一次且传空 `transforms`（stub），Reality 物理内核未接入。调用点 `ScriptHost.Tick(scaledDt, IsPaused)` 不变，零回归 |
| 契约 / 门禁 | `physicsFixedStep=true`、`fixedStepEntry`、`fixedStepDeltaSeconds`、`maxFixedStepsPerTick=8`、`physicsSolverPrecisionClaimed=false`；`build_codeoss_minimal.py` / `fetch_codeoss.py` 校验翻转并加唯一入口检查；hook 36→38 |
| 测试 | `FixedStepClockTests` 10 项纯确定性测试 + `YamaScriptHostTests` 新增 6 项（真实 `EngineSystems.Tick`）+ 1 个程序集级 `[Fact]` |

`YamaScriptHost.PhysicsInvocations` 语义从「每帧一次」变成「固定步数」。
第二十四轮里 `== 3` / `== 2` 的期望值按真实步数改写（3 帧 × `0.016f ≈
0.048s` → 2 个 `1/60` 步）。**这是语义变更，不是删断言、不是放宽容差**；
所有新增断言都是精确整数比较或严格大小比较，没有「放宽浮点容差凑绿」。

## 3. 明确没做的（不谎报）

- **这是调度层固定步长，不是物理求解器精度**。它只决定脚本 `OnPhysics`
  何时被调用、传多大 delta。`EngineSystems.PhysicsScene.Update` 仍是每帧
  一次且传空 `transforms` 的 stub；`Reality` 物理内核未接入该帧循环。
  不宣称精确锥互补、不宣称 LCP/SOCP、不宣称真机 GPU 帧循环。
- 断点暂停只冻结**脚本侧**时钟，不改变 `EngineSystems.IsPaused`；
  `PhysicsScene.Update` 仍按帧执行。口径已写进帧循环注释。
- 断点仍是**帧级**（声明文件路径 + 约定帧行 `FrameLine=1`），不是 PDB
  源码行映射，不是源码级调试。
- **E3 的断点 UI 订阅与跨进程 DAP 传输本轮静态复核仍为空，未接线**：
  `CodeEditorView.cs` / `CodeEditorViewModel.cs` 里有 `DebugSession`，
  但没有 `BreakpointHit` 订阅；`YamaDapClient.cs` 只做帧构造与解析、
  不启动进程。不把「未核验」写成「已做」。
- 不是 VM、不是 DSL 解释器、不执行字节码，`vmImplemented=false` 不变。
- 上游 1.8 GB web-only workbench 仍未编译；L3 物理裁剪仍未做
  （需 Node 24 / 9GB / 网络）；Python 独立门禁模板仍未启用
  （token 仅 repo scope，写 workflow 实测 404）。
- G4–G8 未闭合，不宣称已达 SOTA；不宣称零第三方；未向
  `kino-koki/Tuan-CLI` 写入任何文件。
- 不删断言、不塞隔离清单、不放宽容差、不吞异常。

## 4. 数字同步

| 项 | 前 | 后 |
|---|---|---|
| 引擎侧命令 | 14 | **14**（不变） |
| 受校验配置 | 9 | **9**（不变，重定标 SHA-256） |
| hook 静态核查 | 36 | **38** |
| 反射断言 | 321 | **337**（`FixedStepClockTests` 10 + host 新增 6） |
| `[Fact]` | 18 | **19** |

9 个 SHA-256 重新定标，Python `hashlib` 与 C# `Convert.ToHexString`
同口径，LF / CRLF 双视图通过。

## 5. 本地验收覆盖

`fetch --check`、9 文件 `--check`、3 个模板 `--project`、10 类声明篡改反例、
unittest、hook 38 项、MCP 往返、CRLF 双口径、C# 括号平衡 / CS0136 /
Python 式误用粗检、9 摘要逐位比对、断言计数 337/19，以及新增的
「fixedStepEntry 唯一入口 / physicsFixedStep=true /
physicsSolverPrecisionClaimed=false / FixedStep.Advance 真接线」静态检查。

## 6. 下一步

断点 UI 订阅 `BreakpointHit` 与跨进程 DAP 通道；把 `PhysicsScene.Update`
真正接进固定步长（并接 Reality 物理内核，需要真机）；PDB 源码行映射
（需要真 YAMA 编译器）；真机编译并按 `language-profile.json` 做 L3 物理
裁剪；网页端启用独立 Python 门禁；零空间投影预条件、精确锥互补、
真机 GPU 帧循环。


> 后续（第二十六轮）：把本轮明确留到下一层的 E3 两项接起来 —— 断点 UI
> 真的订阅 `BreakpointHit` / `StateChanged`，DAP 帧有了消费端
> （`Content-Length` 帧编解码 + Stream 通道 + `YamaDebugSessionAdapter`）。
> 反射断言 337→355、`[Fact]` 19→20、hook 38→40。
> **真实启动子进程 / 命名管道监听 / TCP 端口仍未接线**，如实标注。
> 详见 `docs/ROUND26_DELIVERY.md`。
