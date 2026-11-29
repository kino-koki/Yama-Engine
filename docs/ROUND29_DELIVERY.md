# 第二十九轮交付：单一宿主会话编排器 + 统一调试绑定源

基线 `4365f29fccc2`（含第六次并行合入 3 个 commit）｜设计 `docs/SCRIPTING_ABI_SPEC.md` 第 12 节

## 1. 起点：端点都在，把端点串成会话的代码不在

第二十八轮把 E7 状态层接起来后，把「WinUI 帧循环接入 + 宿主跨进程
启动」列为下一层。本轮不碰 WinUI（仍不在 `dotnet CLI` 构建范围），
先扫全仓确认**编排状态层**确实缺位：

| 现象 | 实测 |
|---|---|
| `YamaHostSession` / `HostCoordinator` / `IProcessLauncher` / `DebugViewModel` | 全仓 **0 处** |
| `hostSessionWired` / `realProcessLaunched` / `xamlBindingApplied` | 全仓 **0 处** |
| `ProcessStartInfo` 7 处 | 全在 `YamaEditor/` WinUI 页面或渲染 / DCC 工具里，与调试会话无关 |
| `INotifyPropertyChanged` 8 处 | 全在 `YamaEditor/`（WinUI 工程，不在 `dotnet CLI` 构建范围）；`YamaEngine/CodeEditing/` 下**没有**统一绑定源 |
| E7 / E8 / DAP | 三个端点各自能跑，但三条 `YamaDebugFrameChannel` 各管各的，没有生命周期编排 |

这是前几轮反复出现的同一类问题：**协议/端点在、接线不在**。

## 2. 本轮做了什么

### 2.1 新增 `YamaEngine/Editor/CodeOss/YamaHostSession.cs`

| 组件 | 作用 |
|---|---|
| `YamaHostSessionPhase` | 7 状态：`Offline / Launching / Connecting / Running / Paused / Stopping / Faulted` |
| `YamaHostStreams` | 一对双工流，`CreateHostChannel()` 给宿主、`CreatePeerChannel()` 给运行时/测试注入 |
| `IYamaHostTransportFactory` | 可注入传输工厂。`Kind` / `LaunchesRealProcess` 是硬声明；`YamaMemoryTransportFactory` 用 `MemoryStream` 对，`LaunchesRealProcess` 恒 `false` |
| `YamaHostSessionCoordinator` | `Start` 一次建三条通道（dap / inspector / camera）与三个端点实例；合法转移用 **switch 白名单**（不依赖 Dictionary 遍历顺序）；非法转移 → `Faulted` + `FailedTransitions++` + `LastError` 非空；`Tick` 只在 `Running` 按 DAP > Inspector > Camera 优先级各取一帧，`Paused` 只计 `SkippedTicksWhilePaused` 不分发；`SnapshotState` / `RestoreState` 逐位回放 |

**不改前三个端点文件一个字**：`YamaDebugTransport.cs`（第二十六轮）、
`YamaRemoteInspector.cs`（第二十七轮）、`YamaCameraSync.cs`（第二十八轮）
都保持原样，编排器只组合它们的公开 API。

### 2.2 新增 `YamaEngine/CodeEditing/YamaDebugViewModel.cs`

纯 C# `INotifyPropertyChanged`，不引用任何 WinUI / XAML 类型，因此能在
`dotnet build -warnaserror` 与 `dotnet test` 里真编译真测试：

- 订阅 `DebugSession` 的 `BreakpointHit` / `StateChanged`，暴露
  `DebugStateText / IsPaused / BreakpointHitCount / HitLine / HitFunction /
  CallStackCount / LocalsCount`；
- `RefreshHost(host)` 由宿主帧循环**显式调用**，聚合 `HostPhase /
  HostTransportKind / HostRealProcessLaunched` 与三通道分发计数，
  不偷偷订阅跨层事件；
- `ApplyCameraPose` / `ApplyInspectorNodeCount` 由宿主 Tick 后喂入；
- `ToJson()` 统一导出，含 `xamlBindingApplied:false` 硬声明；
- `Attach` 换绑先退订、`Dispose` 退订，不悬空订阅。

### 2.3 契约精确拆字段（不把「部分接线」写成「全部完成」）

| 字段 | 值 | 语义 |
|---|---|---|
| `hostSessionWired` | `true` | 编排状态层 + 可注入工厂已接线 |
| `hostRealProcessLaunched` | `false` | 未起真实子进程 |
| `hostTransportKind` | `"in-memory"` | CI 用内存 Stream |
| `debugViewModelWired` | `true` | 纯 C# 统一绑定源已接线 |
| `xamlBindingApplied` | `false` | XAML 文件一行未改 |
| E8 `dapChildProcessLaunched` / `dapCrossProcessLaunched` | `false` | 沿用第二十七轮口径，未回退 |
| E7 `e7EditorUiLoopWired` / `e7CrossProcessSync` | `false` | 沿用第二十八轮口径，未回退 |

`build_codeoss_minimal.py` / `fetch_codeoss.py` 加对应校验与两个新文件
存在性检查；hook 44→46；`test_tuan_integration.py` `checked` 44→46；
`debug-protocol.schema.json` 只更新 description，**复用既有 19 类消息、
不新增消息类型**（编排器消费的是已有协议，不是新协议）。

## 3. 明确没做的（不谎报）

- **未起真实子进程、未跨进程**。`YamaMemoryTransportFactory` 用
  `MemoryStream` 对做双工通道，`LaunchesRealProcess` 恒 `false` 并透传到
  `host.RealProcessLaunched`；真机才注入 `Process.Start` +
  `NamedPipeClientStream` 的真工厂。
- **XAML 绑定层未做**。`xamlBindingApplied=false` 是硬声明；
  所有 `YamaEditor/**/*.xaml` 一行未改，本轮只提供可绑定数据源。
- `EditorCore.cs` / `App.xaml.cs` / `EditorEngineBridge.cs` /
  `EditorCameraController.cs` / 前三个端点文件均一行未改；
  未接 WinUI 帧循环；TCP / LiteNetLib 通道未做。
- 快照只回放编排层自身状态与分发计数；DAP / Inspector / Camera
  端点内部累计计数是会话内累积，**不纳入回放**
  （`TestR29SnapshotRestoreIsBitExact` 明确断言新实例端点计数为 0）。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是**帧级**
  （声明文件路径 + 约定帧行 1），不是源码级调试；不是 VM、
  不执行字节码，`vmImplemented=false` 不变。
- 固定步长仍是**调度层**、不是物理求解器精度；`PhysicsScene.Update`
  仍是每帧一次传空 `transforms` 的 stub，Reality 物理内核未接入该帧循环。
- 上游 1.8 GB web-only workbench 未编译；L3 物理裁剪未做；
  Python 独立门禁模板未启用（token 仅 repo scope，写 workflow 实测 404）。
- G4–G8 未闭合，不宣称已达 SOTA；未向 `kino-koki/Tuan-CLI` 写入任何文件。
- 不删断言、不塞隔离清单、不放宽容差、不吞异常。

## 3.1 第六次并行合入，如实记录

本轮起点 main 已从 `158d229bd69d` 前进到 `4365f29fccc2`，含三个
并行 commit（去重后 12 个改动文件）：

| commit | 内容 | 改动文件 |
|---|---|---|
| `e503c1a49963` | NPC 情绪唤醒驱动人群渲染 LOD | `NpcPerceptionRenderLodTests.cs`（新增）/ `Program.cs` / `CrowdRenderingSystem.cs` |
| `8a97488eb611` | NPC 需求/动机系统（饥饿/精力/社交/安全/目标） | `NpcBrainTests.cs` / `Program.cs` / `NpcBrain.cs` / `NpcSystem.cs` |
| `4365f29fccc2` | RealPhysicsEngine 自适应子步防高速穿透 | `PhysicsRealismTests.cs` / `Program.cs` / `RealPhysicsEngine.cs` |

develop / feat 当时仍停在 `158d229bd69d`。两个 csproj 都健康：测试工程
无 `Compile Remove`，主项目保留 `Reality` / `Editor` / `CodeEditing`
Include；`8a97488eb611` 的 CI 是 success，`4365f29fccc2` 的 CI 在本轮
推送前复核为 success。本轮 commit 以当前 main 为 parent 建树，12 个
并行文件原样保留，**不 force-push 覆盖任何并行历史**，不改任何断言、
不塞隔离清单、不放宽容差。

## 4. 数字同步

| 项 | 前 | 后 |
|---|---|---|
| 引擎侧命令 | 14 | **14**（不变） |
| 受校验配置 | 9 | **9**（不变，重定标 SHA-256） |
| hook 静态核查 | 44 | **46** |
| 反射断言 | 375 | **387**（`HostSessionTests` 8 + `DebugViewModelTests` 4） |
| `[Fact]` | 22 | **23**（`TestRound29HostSessionAndViewModelAreWired`） |

9 个 SHA-256 重新定标，Python `hashlib` 与 C# `Convert.ToHexString`
同口径，LF / CRLF 双视图通过。

**同步修正（上一轮红灯的教训）**：`YamaScriptHostTests.cs` 里
`Require(sota.Contains("375 项"))` 改成 `"387 项"`；并把 `"375 项"`
加入本地验收的旧计数残留黑名单。

## 5. 本地验收覆盖

`fetch --check`、9 文件 `--check`、3 个模板 `--project`、10 类声明篡改
反例、unittest、hook 46 项、MCP 往返、CRLF 双口径、C# 括号平衡 /
CS0136 / Python 式误用粗检、9 摘要逐位比对、断言计数 387/23，
以及新增的「宿主编排 / 统一绑定源 / 不谎报真进程与 XAML」静态检查
与全仓旧计数残留检查。基线从线上当前 main `4365f29fccc2` 拉取完整
tree（含 3 个并行 commit），不再拼接。

## 6. 下一步

真机注入 `Process.Start` + `NamedPipeClientStream` 的真传输工厂，
把 `hostRealProcessLaunched` 翻真并跑端到端跨进程会话；把
`EditorCore.cs` 的 `EngineBridge` 注入 E7/E8 适配器并接进 WinUI 帧循环；
XAML 绑定层把 `YamaDebugViewModel` 挂到实际视图；PDB 源码行映射
（需要真 YAMA 编译器）；把 `PhysicsScene.Update` 接进固定步长并连
Reality 内核（需要真机）；真机编译并按 `language-profile.json` 做
L3 物理裁剪。
