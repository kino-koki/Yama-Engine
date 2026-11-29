# 第二十六轮交付：E3 断点 UI 订阅 + DAP 消息层闭环

基线 `67a927ebebcd`（第二十五轮，develop / main / feat 三分支双 CI 全绿）｜设计 `docs/SCRIPTING_ABI_SPEC.md` 第 9 节

## 1. 起点：E3 的两个「未核验」到底是真缺还是没查清

第二十五轮把 E3 的两个剩余项明确留到下一层，并写了「本轮不动 UI 文件」。
本轮先扫全仓引用确认状态，结论是**真缺接线**，不是没查清：

| 现象 | 实测 |
|---|---|
| `BreakpointHit` 全仓 7 处引用 | 订阅者只有 `YamaScriptHostTests`；`CodeDebugger.cs` 是定义方；其余都是文档 / 无关系统。**UI 订阅 0 处** |
| `CodeEditorViewModel.DebugSession` | `CodeEditorView.cs` 里只是 `get => _debugSession; set { _debugSession = value; }`，赋值不产生任何订阅 |
| `RefreshBreakpoints()` | `CodeEditorViewModel.cs` 注释原文：「由外部 DebugSession 提供断点数据; 此处仅演示刷新接口」 |
| `YamaDapClient.cs` | 89 行，只做 5 个 request 的 JSON 拼装 + `ParseStackTrace`；**全仓无消费端** |
| `NamedPipe` | 全仓 0 处 |
| `debug-protocol.schema.json` | description 原文：「跨进程 DAP 传输与断点 UI 订阅仍未核验」 |

又是前几轮反复出现的同一类问题：**文件在、API 在、接线不在**。

## 2. 本轮做了什么

### 2.1 断点 UI 真的订阅事件（改 UI 文件，不新建没人调用的绑定类）

`YamaEngine/CodeEditing/CodeEditorView.cs` 的 `CodeEditorViewModel`：

- `DebugSession` setter：赋值即订阅 `BreakpointHit` / `StateChanged`；
  换绑或置 `null` 先退订，避免悬空订阅与重复计数。
- `StartDebug`：从直接给字段赋值改成走 setter，并在订阅之后再
  `Attach()`，让 `StateChanged(Running)` 也能被 UI 收到；`StopDebug` /
  `Dispose` 显式退订。
- 新增可绑定属性：`DebugUiState`、`IsDebugPaused`、
  `BreakpointHitCount`、`DebugHitFile`、`DebugHitLine`、
  `DebugCallStack`、`DebugLocals`、`DebugBreakpointLines`。命中时从真实
  `DebugSession` 取调用栈 / 局部变量并逐项 `PropertyChanged`；
  `Continue()` 后清掉陈旧快照。
- `DebugBreakpointLines` 与编辑器边栏 `BreakpointMarks` 分开，避免
  会话断点与用户点出来的边栏标记互相覆盖。
- `CodeEditorViewModelAdvanced.RefreshBreakpoints()` 的「仅演示刷新接口」
  口径更正为指向真实接线点。

`BreakpointHitCount` 是关键：它让「UI 有没有订阅」变成可观测断言，
而不是靠读注释自证。

### 2.2 DAP 帧有了消费端（新增 `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs`）

| 组件 | 作用 |
|---|---|
| `YamaDebugFrameCodec` | 标准 DAP `Content-Length: N\r\n\r\n` + UTF-8 JSON 帧编解码；缺头 / 非整数 / 零长度 / 超长 / 截断显式抛 `InvalidDataException`，干净 EOF 返回 `null` |
| `YamaDebugFrameChannel` | 可注入 `inbound` / `outbound` 两个 `Stream` 的双工帧通道；`FramesSent` / `FramesReceived` 可观测；对可 seek 流维护读偏移，同进程 `MemoryStream` 也能多帧保序往返 |
| `YamaDebugSessionAdapter` | **消费 `YamaDapClient` 生成的 request 帧**：`setBreakpoints`（全量替换）/ `continue` / `stackTrace` / `evaluate` / `setExceptionBreakpoints` 作用到真实 `DebugSession`，返回标准 response |

`YamaDapClient.ParseStackTrace` 现在能解析适配器返回的 `stackFrames`，
完整闭环是：request 帧 → 字节流通道 → 适配器 → `DebugSession` →
response 帧 → 字节流通道 → 解析。

未知 command / 非法帧 / 内部异常一律 `success=false` + 显式 `message`
并计入 `FailedRequests`，**不吞异常、不制造假绿**。
`setExceptionBreakpoints` 只登记过滤器，`DebugSession` 没有对应 API，
不谎报引擎已实现异常断点。

### 2.3 契约与门禁同步

`language-profile.json` / `contract.json` 新增
`breakpointUiSubscribed=true`、`breakpointUiEntry`、`dapSessionAdapter`、
`dapFraming=Content-Length`、`dapCrossProcessLaunched=false`；
`build_codeoss_minimal.py` / `fetch_codeoss.py` 加对应校验与文件存在性检查；
hook 38→40；`test_tuan_integration.py` `checked` 38→40；
`debug-protocol.schema.json` description 更新（保留「不是 PDB」口径）。

## 3. 明确没做的（不谎报）

- **真实启动子进程 / NamedPipe 服务端监听 / TCP 端口仍未接线**。本轮
  接通的是「标准帧边界 + 消息层↔会话层闭环 + 可注入 Stream 通道」：
  把 `NamedPipeClientStream` / `NetworkStream` 注入
  `YamaDebugFrameChannel` 即可跨进程，但宿主侧没有创建管道、没有起进程、
  没有监听端口。契约 `dapCrossProcessLaunched=false` 如实标注。
- `EditorEngineBridge.cs`（E8 远程检查器 IPC）本轮未改动；E7/E8 的
  编辑器↔运行时跨进程通道仍未核验。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是**帧级**
  （声明文件路径 + 约定帧行 1），不是源码级调试；不是 VM、
  不执行字节码，`vmImplemented=false` 不变。
- 固定步长仍是**调度层**、不是物理求解器精度；`PhysicsScene.Update`
  仍是每帧一次传空 `transforms` 的 stub，Reality 物理内核未接入该帧循环。
- 上游 1.8 GB web-only workbench 未编译；L3 物理裁剪未做；
  Python 独立门禁模板未启用（token 仅 repo scope，写 workflow 实测 404）。
- G4–G8 未闭合，不宣称已达 SOTA；未向 `kino-koki/Tuan-CLI` 写入任何文件。
- 不删断言、不塞隔离清单、不放宽容差、不吞异常。

## 4. 数字同步

| 项 | 前 | 后 |
|---|---|---|
| 引擎侧命令 | 14 | **14**（不变） |
| 受校验配置 | 9 | **9**（不变，重定标 SHA-256） |
| hook 静态核查 | 38 | **40** |
| 反射断言 | 337 | **355**（`DebugSessionUiTests` 8 + `DebugTransportTests` 10） |
| `[Fact]` | 19 | **20** |

9 个 SHA-256 重新定标，Python `hashlib` 与 C# `Convert.ToHexString`
同口径，LF / CRLF 双视图通过。

## 5. 本地验收覆盖

`fetch --check`、9 文件 `--check`、3 个模板 `--project`、10 类声明篡改反例、
unittest、hook 40 项、MCP 往返、CRLF 双口径、C# 括号平衡 / CS0136 /
Python 式误用粗检、9 摘要逐位比对、断言计数 355/20，以及新增的
「BreakpointHit 订阅 / StateChanged 订阅 / StartDebug 走 setter /
Content-Length 帧 / 会话适配器 / dapCrossProcessLaunched=false」静态检查。

## 7. 第三次并行合入与测试工程 csproj 回退（如实记录）

推送前再次核对分支，发现 `main` 又从 `67a927ebebcd` 前进到
`90b4207cb079`，是两个并行 AI NPC commit：

| commit | 内容 |
|---|---|
| `4d8c11974528` | `integrate NpcToNpcConversation into social simulation` |
| `90b4207cb079` | `NpcDecisionSystem — ECS-frame-driven NPC decision loop` |

新增 `YamaEngine/NPC/NpcDecisionSystem.cs`，修改
`NpcBrain.cs` / `NpcBrainTests.cs` / `Program.cs` /
`YamaEngine.Tests.csproj` 共 4 个文件。**这批合入自己的 CI 是 success**，
与前两批红灯不同。

但 `YamaEngine.Tests.csproj` 里被加了 7 条 `Compile Remove`：

```
CodeOssBridgeTests.cs / CodeOssBridgeFifteenthTests.cs /
CodeOssMinimalBridgeTests.cs / RepoContractTests.cs /
YamaLanguageProfileTests.cs / YamaScriptBindingTests.cs /
RealityPhysics*.cs
```

注释理由是「Reality 命名空间在主项目已被排除，测试暂不可用」，
这与第二十四轮修复后的事实不符：主项目 csproj 已恢复
`Reality\\**\\*.cs` 的 Compile Include，Reality 源文件一个没少。
更关键的是 —— `RepoContractTests.cs` 被排除后，本轮新增的
`[Fact] TestRound26BreakpointUiAndDapLoopAreWired` **根本不会被编译执行**，
`[Fact] 20` 就成了一个只写在文档里的数字。这是通过删测试制造假绿，
前几轮已明确拒绝过。

**处理**：把 `YamaEngine.Tests.csproj` 回退到第二十五轮
`67a927ebebcd` 的 26 行绿基线（无 Compile Remove），其余 4 个
功能文件（含新增的 `NpcDecisionSystem.cs`）原样保留，最终 commit
以当前 main `90b4207cb079` 为 parent 建树。不 force-push 覆盖任何
并行历史，不改任何断言、不塞隔离清单、不放宽容差。

> 计数口径说明：本轮文档里的「反射断言 355 / `[Fact]` 20」沿用前几轮
> 的**受校验门禁测试文件集合**口径（`verify_round26.py` 的固定文件列表），
> 不含并行 AI NPC 在 `NpcBrainTests.cs` 里新增的测试；那些测试由
> CI 的 `XunitAdapter` 反射发现并真实执行，只是不计入这套跨轮对比数字。

## 8. 本轮自身 CI 红灯：CS0104 类型二义（如实记录）

第一次推送 `cce822afb0c0`（develop，run `46221492493`）**是红灯**：
Build step `failure`，check-run annotation 给了 10 条完全一样的错：

```
YamaEngine/Editor/CodeOss/YamaDebugTransport.cs
'StackFrame' is an ambiguous reference between
'YamaEngine.CodeEditing.StackFrame' and 'System.Diagnostics.StackFrame'
```

根因很直接：主项目 `YamaEngine.csproj` 里有全局
`<Using Include="System.Diagnostics" />`，会把
`System.Diagnostics.StackFrame` 隐式引入每个 `.cs`；而新增的
`YamaDebugTransport.cs` 又 `using YamaEngine.CodeEditing;`，
裸写 `StackFrame` 就撞了 CS0104。`CodeEditorView.cs` 不撞，是因为它
本身就在 `YamaEngine.CodeEditing` 命名空间内，同命名空间类型优先。

**修法（改类型限定，不改断言、不放宽门禁）**：把新文件里两处
`StackFrame` 改成全限定名 `YamaEngine.CodeEditing.StackFrame`。
因为 annotation 直接给出了文件与原因，这次不需要像第二十四轮那样做
逐次删测试的真实 CI 二分。

**第二次红灯（同轮，Test 阶段）**：修复版推送
`0193379d9900`（develop，run `46222104887`）**Build 已 success，
Test step 仍然 failure**。annotation 只给一条
`Process completed with exit code 1`，日志/TRX 下载在本环境 403，
于是改用「逐条核对既有 C# 断言」的静态排查，找到真因：

```
YamaEngine.Tests/YamaScriptHostTests.cs:286
Require(sota.Contains("337 项", StringComparison.Ordinal), "SOTA 计数应同步");
```

本轮把 `docs/SOTA_GAP_ANALYSIS.md` 的计数从 **337 项**改成 **355 项**，
却漏了同步这个既有反射测试里的字符串断言。它是 `XunitAdapter` 真实
发现的 `public static void Test*`，CI 的 Test step 必然红。这是
「改了文档计数、漏了 C# 侧断言」的口径漂移，不是新增测试逻辑错误，
也不是第三次并行合入或 csproj 回退引入的回归。

**修法**：把 `YamaScriptHostTests.cs` 纳入交付，`337 项` → `355 项`
（同步断言以匹配新事实，**不删断言、不放宽容差、不塞隔离清单**）；
并在本地验收里新增「全仓 C# 测试不得残留旧轮次计数断言」的静态检查，
防止下一轮再漏。

两次红灯版本仅存在于 develop 诊断过程中，最终 commit 重新落在
`90b4207cb079` 之上，不进入最终历史。**两版是红灯这件事不隐藏、
不改写为「一次就绿」。**

> 附带结论：第一次红灯停在 **Build** 阶段而非 Test，说明第三次并行
> 合入里被 `Compile Remove` 排除的那批测试回退 csproj 后**编译是通过的**，
> 并行作者注释里「Reality / CodeOss 测试暂不可用」的前提确实不成立。

## 6. 下一步

把 `NamedPipeClientStream` / `NetworkStream` 真正注入宿主并起子进程
（E8 的 `EditorEngineBridge` 是现成落点）；断点 UI 的 XAML 绑定层；
PDB 源码行映射（需要真 YAMA 编译器）；把 `PhysicsScene.Update` 接进
固定步长并连 Reality 内核（需要真机）；真机编译并按
`language-profile.json` 做 L3 物理裁剪。


> 后续（第二十七轮）：E8 远程检查器接线 —— 运行时属性注册表
> （改动不持久化）、`debug-protocol` 六类消息的服务端分发、真实
> `NamedPipeServerStream` 监听与帧循环、`EditorEngineBridge` 公开状态
> 适配器。反射断言 355→365、`[Fact]` 20→21、hook 40→42。
> **仍未起子进程、CI 未跑 WaitForConnection 端到端**，如实标注。
> 详见 `docs/ROUND27_DELIVERY.md`。
