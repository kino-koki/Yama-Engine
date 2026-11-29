# 编辑器 9 项能力接线核验表（Godot 3.5 官方编辑器特性逐项）

> 对照 Godot 3.5 官方《特性列表》的编辑器小节。远端 Yama 的编辑器文件不是「没有」，
> 而是**缺一份「已有文件 → 公共 API → 接线点 → 验收」的核验**。本表补的就是这一层。

| # | Godot 3.5 能力 | Yama 已有文件（远端实测） | 已有公共 API / 行数 | 接线点（待核验） | 验收 |
|---|---|---|---|---|---|
| E1 | 场景树编辑器 | `Editor/Panels/OutlinerPanel.cs`、`Editor/EditorSceneController.cs`、`Editor/EditorWorld.cs` | SceneController 488 行 | `MainEditorWindow` → `OutlinerPanel` → `EditorWorld` | S3 |
| E2 | 内置脚本编辑器 | `CodeEditing/CodeEditorView.cs`(2031)、`Editor/Panels/CodeEditorPanel.cs`(1577) | `CodeEditorViewModel` / `IntelliSenseEngine` / `CodeFormatter` | 双击 `.cs` → 面板加载 → 保存回写 | S7 |
| E3 | 脚本调试器 | `CodeEditing/CodeDebugger.cs`(463) | `Breakpoint` / `StepOver` / `GetCallStack` / `GetLocalVariables` / `EvaluateExpression` / `WatchWindow` | **断点 UI 是否订阅 `BreakpointHit` 事件**（代码有事件，UI 未核验） | S9 |
| E4 | 性能监控 | `Editor/Panels/StatsPanel.cs`(373)、`Diagnostics/{CPU,GPU,Memory,Network}Profiler.cs`、`FrameDebugger.cs`(142) | 36 个 Diagnostics 文件 | StatsPanel 是否实时读 profiler | S3 附 |
| E5 | 场景热编辑 | `Editor/EditorSceneController.cs` | 需核验关闭后持久化 | `EditorPlayModeController`(549) 停止时是否写回场景 | S4 |
| E6 | 脚本热重载 | `PluginSystem/ScriptHotReloadSystem.cs`(1102) **主**；`Scripting/ScriptHotReload.cs`(876, Remove) **归档** | `ScriptHotReloader` / `StateMigrator` / `FieldMapping` / `Before/AfterReloadEventArgs` | 文件监听 → Roslyn 增量编译 → collectible ALC 卸载 → 状态迁移 → 事件通知编辑器 | S8 |
| E7 | 实时摄像机复制 | `Editor/EditorCameraController.cs`、`YamaEditor/Controls/ViewportCamera3D.cs` | 需核验同步链路 | 编辑器相机 transform → 运行时相机（单向或双向） | S10 |
| E8 | 远程检查器 | `Editor/EditorEngineBridge.cs`(1412) | 需核验 IPC 通道（命名管道 / TCP / LiteNetLib） | 运行进程暴露属性读取端点；**改动不持久化** | S10 |
| E9 | 插件 / 资产库 | `PluginSystem/PluginMarketSystem.cs`(1073)、`PluginCoreSystem.cs`、`integrations/README.md` | 市场 / 安装 / 事件系统 | 编辑器菜单 → 市场 → 安装 → 重启生效 | S3 附 |
| E10 | 内部脚本编辑器外接 VSCode/VIM | `CodeEditing/CodeEditorCore.cs` | 需核验外部编辑器协议 | `EditorShortcuts` 里加 "Open in External Editor" | — |
| E11 | 内置离线类参考 | `ARCHITECTURE.md` / `USER_GUIDE.md` / 40 篇 `docs/` | 有手册，**无 API 类参考** | `docfx` + XML 注释 → `docs/api/index.html` | `scripts/gen_api_docs.ps1` |
| E12 | 多语言编辑器 | `Localization/` 8 文件（`StringTableSystem` 1046 / `RTLTextSystem` / `PluralRulesSystem`） | 表驱动 + RTL + 复数 | 先把编辑器 UI 字符串全量抽到 StringTable，补中/英 | S3 附 |

## 三个最关键的「未核验」点

1. **E3 调试器**：`CodeDebugger` 的 API 完整度已接近 Godot 3 的 GDScript 调试器。
   第二十四轮已核验并补上**帧循环这一层**：`YamaScriptHost` 在
   `EngineSystems.Tick` 里调用 `OnBeforeFrame / OnAfterFrame`，断点命中真的
   阻止本帧脚本执行、能读局部变量与调用栈（xUnit 真实断言）。
   **仍未核验**：`BreakpointHit` 是否有断点 UI 订阅、跨进程 DAP 传输
   （`YamaDapClient.cs` 只做帧构造与解析，不启动进程）、PDB 源码行映射。
   所以 S9 只闭合了一层，不是全部。
2. **E6 热重载双轨**：见 `BUILD_DECISIONS.md` D1。命名空间已核验不同（不是 CS0101），
   但要**指定唯一入口** `YamaEngine.PluginSystem.ScriptHotReloader`，否则编辑器不知道订阅谁的事件。
3. **E7/E8 编辑器↔运行时 IPC**：`EditorEngineBridge.cs` 1412 行，但是否真有跨进程通道未核验。
   Godot 3 的「远程检查器 + 实时摄像机复制」都依赖这条通道，它是 S10 的前置。

## 本轮补了什么

- 上表（把 9 项官方特性逐项落到文件 + API + 验收 ID）
- `schemas/debug-protocol.schema.json`：把 E3/E8 的消息格式定死，便于后续接线
- `scripts/gen_api_docs.ps1` 规格（E11）
- `E2E_ACCEPTANCE.md` 的 S3/S4/S9/S10 四条验收场景

**历史口径更正（第二十四轮）**：建表当时以「无本地编译环境、接线必须
编译验证」为由未改编辑器 `.cs`，这个前提现在已不成立——CI 的 `.NET 10 / Windows` runner 每轮都
真实编译 `YamaEngine` + `YamaEngine.Tests` + `YamaCLI` 并跑 xUnit 回归门禁，
第二十二、二十三、二十四轮均为 develop / main 双绿。本轮据此改了
`EngineSystems.cs` 与 `CodeDebugger.cs`，把帧循环断点钩子真的接上。
仍没做的：断点 UI 订阅、跨进程 DAP 通道、PDB 源码行映射、真机 GPU 帧验证。


## 第二十四轮核验更新（E3）

| 项 | 之前 | 现在 |
|---|---|---|
| 帧循环断点钩子 | 只有 `OnBeforeUpdate/OnAfterUpdate/DebugTick` 定义，全仓无调用者 | `YamaScriptHost` → `EngineSystems.Tick` 真实调用 `OnBeforeFrame/OnAfterFrame` |
| 断点能否中断主循环 | 「静态看不出来 → S9 真机判」 | xUnit 断言：命中时 `ProcessInvocations` 不增长，`Continue()` 后恢复 |
| 局部变量 / 调用栈 | 依赖 Roslyn `ScriptInstance` | 帧实例回退，声明式绑定断点也能读 |
| 编译验证 | 以无本地编译环境为由未验证 | CI 每轮真实编译并跑 xUnit（口径已更正） |

**仍不成立**：源码级断点（PDB 行映射）、断点 UI 订阅、跨进程 DAP 传输、
S9 全部闭合。帧级断点是「声明文件路径 + 约定帧行 1」，如实标注。


## 第二十五轮核验更新（E3 剩余项 + 物理时钟）

| 项 | 之前 | 现在 |
|---|---|---|
| 脚本物理时间源 | 每帧一次 `DispatchPhysics(deltaSeconds)` | `FixedStepClock`（1/60、最多 8 步/帧、确定性、唯一入口） |
| 断点暂停时的物理时间 | 未定义 | 冻结：`return` 前不 `Advance`，累加器与步数均不增长 |
| `BreakpointHit` 的 UI 订阅 | 未核验 | **仍未核验**（本轮静态复核 `CodeEditorView.cs` / `CodeEditorViewModel.cs` 有 `DebugSession` 但无 `BreakpointHit` 订阅） |
| 跨进程 DAP 传输 | 未核验 | **仍未核验**（`YamaDapClient.cs` 只做帧构造与解析，不启动进程） |

E3 的「断点 UI 订阅」与「远程检查器跨进程通道」继续留到下一轮；本轮
不动 UI 文件，不改 `EditorEngineBridge.cs`，不把「未核验」写成「已做」。
固定步长是调度层，不是物理求解器精度，详见 `docs/SCRIPTING_ABI_SPEC.md` 第 8 节。


## 第二十六轮核验更新（E3 两项接线）

上一节表格里的「**仍未核验**」是第二十五轮当时的真实状态，作为历史记录保留，
不改写。本轮把其中两项接了起来：

| E3 剩余项 | 之前（第二十五轮） | 现在（第二十六轮） |
|---|---|---|
| 断点 UI 是否订阅 `BreakpointHit` | 未核验：`CodeEditorViewModel` 的 `DebugSession` 只是裸赋值，`RefreshBreakpoints()` 写着「仅演示刷新接口」 | **已接线**：`CodeEditorView.cs` 的 `DebugSession` setter 订阅 `BreakpointHit` / `StateChanged`；命中时把命中行 / 命中文件 / 调用栈 / 局部变量 / 暂停状态推进可绑定属性并触发 `PropertyChanged`；`StartDebug` 改走 setter；换绑 / `StopDebug` / `Dispose` 都退订，`BreakpointHitCount` 可观测 |
| 跨进程 DAP 传输 | 未核验：`YamaDapClient.cs` 只做帧构造与 `ParseStackTrace`，全仓无消费端、`NamedPipe` 0 处 | **部分接线**：新增 `YamaDebugTransport.cs`，含标准 `Content-Length` 帧编解码、可注入 `Stream` 的双工帧通道、`YamaDebugSessionAdapter`；`setBreakpoints` / `continue` / `stackTrace` / `evaluate` / `setExceptionBreakpoints` 帧真的作用到 `DebugSession` 并返回标准 response |

**仍然不成立（不谎报）**：

- **真实启动子进程 / NamedPipe 服务端监听 / TCP 端口仍未接线**。本轮接通的是
  「标准帧边界 + 消息层↔会话层闭环 + 可注入 Stream 通道」；把
  `NamedPipeClientStream` / `NetworkStream` 注入 `YamaDebugFrameChannel`
  即可跨进程，但宿主侧没有创建管道、没有起进程、没有监听端口。契约里
  `dapCrossProcessLaunched=false` 如实标注。
- `setExceptionBreakpoints` 只登记过滤器并返回成功，**不谎报引擎已实现
  异常断点**（`DebugSession` 没有对应 API）。未知 command / 非法帧 /
  内部异常一律 `success=false` + 显式 `message`，并计入
  `FailedRequests`，不吞、不制造假绿。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是帧级；
  不是 VM。S9 仍未全部闭合。
- `EditorEngineBridge.cs`（E8 远程检查器 IPC）本轮未改动，
  E7/E8 的编辑器↔运行时跨进程通道仍未核验。

验收：`DebugSessionUiTests` 8 项 + `DebugTransportTests` 10 项 +
1 个程序集级 `[Fact]` `TestRound26BreakpointUiAndDapLoopAreWired`，
全部走真实 `CodeEditorViewModel` / `DebugSession` / 字节流帧通道。
详见 `docs/ROUND26_DELIVERY.md` 与 `docs/SCRIPTING_ABI_SPEC.md` 第 9 节。


## 第二十七轮核验更新（E8 远程检查器）

上面表格里 E8 的「需核验 IPC 通道」、第二十六轮段末尾的
「`EditorEngineBridge.cs` 本轮未改动，E7/E8 的编辑器↔运行时跨进程通道
仍未核验」，都是当时真实状态，作为历史记录保留，不改写。本轮把 E8
的通道与消息层接了起来：

| E8 项 | 之前（第二十六轮） | 现在（第二十七轮） |
|---|---|---|
| IPC 通道 | 未核验；全仓 `NamedPipeServerStream` 0 处、`AnonymousPipeServerStream` 0 处，`NamedPipeClientStream` 只出现在注释与文档里 | **已接线**：`YamaNamedPipeDebugHost` 真实构造 `NamedPipeServerStream` 起监听、`WaitForConnectionAsync` 等连接，接到的双工流交给 `YamaDebugFrameChannel` 跑帧循环；编辑器侧 `NamedPipeClientStream` 连接助手就位 |
| `debug-protocol.schema.json` 的消息 | `inspect_node` / `set_property` / `get_locals` / `watch_add` / `watch_remove` / `pause` 只在 type 枚举里，全仓 `InspectNode` / `SetProperty` / `RemoteInspector` 0 处 | **已接线**：`YamaRemoteInspectorServer.Dispatch` 分发这 6 类消息到 `YamaInspectorStore`，帧边界复用上一轮的 `Content-Length`；未知 type / 非法 JSON / `protocolVersion≠1` 返回 `error` 非空并计入 `FailedRequests` |
| 「改动不持久化」 | 只在表格里写着，无实现 | **已实现**：`YamaInspectorStore` 只写内存字典，`PersistedWrites` 恒为 0，`WriteCount` 可观测；`set_property` 响应带 `persisted:false` |
| 编辑器状态来源 | 未接线 | **已接线**：`YamaEditorEngineInspectorAdapter` 真引用 `EditorEngineBridge` 的公开状态（`CurrentScene` / `ViewportWidth/Height` / `IsGpuAvailable` / `IsPostProcessEnabled` / `PhysicsRenderTargetCount` / `IsDisposed`）映射成检查器节点；**不改那个 1412 行 GPU 类一个字**，实例由宿主注入 |

**仍然不成立（不谎报）**：

- **没起子进程、CI 没跑 `WaitForConnection` 端到端**。本轮接的是
  「真实管道类型 + 监听/等待连接逻辑 + 帧循环 + 消息分发」；CI 用可注入
  双工 `Stream` 验证帧与消息闭环，并断言 `NamedPipeServerStream` /
  `NamedPipeClientStream` 被真实构造，不跑真连接（避免 Windows runner
  偶发超时红灯）。契约精确拆成 `dapPipeListenerWired=true`、
  `dapChildProcessLaunched=false`、`dapCrossProcessLaunched=false`
  —— 整体跨进程会话仍需宿主 `Process.Start` 注入。
- TCP 端口 / LiteNetLib 通道本轮未做；`EditorEngineBridge.cs` 主体未改
  （它的构造会拉起 ECS / AssetDatabase / RHI 设备，CI 无 GPU 环境不能碰）。
- E7 实时摄像机复制（编辑器↔运行时 transform 双向同步）仍未核验；
  XAML 绑定层未做。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是帧级；不是 VM。
  S9 / S10 仍未全部闭合。

验收：`RemoteInspectorTests` 10 项 + 1 个程序集级 `[Fact]`
`TestRound27RemoteInspectorPipeAndProtocolAreWired`，走真实
`YamaInspectorStore` / `YamaRemoteInspectorServer` / 字节流帧通道 /
真实 `NamedPipeServerStream` 构造。详见 `docs/ROUND27_DELIVERY.md`
与 `docs/SCRIPTING_ABI_SPEC.md` 第 10 节。


## 第二十八轮核验更新（E7 相机双向同步状态层）

第二十七轮段末尾写的「E7 实时摄像机复制（编辑器↔运行时 transform 双向
同步）仍未核验」是当时真实状态，作为历史记录保留，不改写。本轮把 E7
的**状态层与帧协议**接了起来：

| E7 项 | 之前（第二十七轮） | 现在（第二十八轮） |
|---|---|---|
| 同步状态 | 全仓 `CameraTransform` / `RemoteCamera` / `cameraSync` / `camera_sync` / `ReplicationTransform` / `transform_sync` 均 0 处 | **已接线**：`YamaCameraSync.cs` 的 `YamaCameraPose`（逐位 float 比较 + 自研 JSON）、`YamaCameraSyncLink`（revision LWW + echo suppression + 显式冲突计数 + 确定性状态快照/回放） |
| 帧协议 | `debug-protocol.schema.json` 无相机消息 | **已接线**：`camera_pose` / `camera_ack` 两类消息，`YamaCameraSyncEndpoint` 复用 `YamaDebugFrameChannel` 的 `Content-Length` 帧；未知 type / 非法 JSON / `protocolVersion≠1` / 缺 pose 一律 `error` 非空 + `FailedRequests++` |
| 编辑器相机来源 | 未接线 | **真实例化**：`YamaEditorCameraAdapter` 真引用 `EditorCameraController.CreateSnapshot()` / `RestoreSnapshot()`；无参构造只 `new EditorCamera()` + `RecalculateVectors()`，不拉 RHI / GPU，CI 可不降级验证；**不改那个 994 行文件一个字** |

**仍然不成立（不谎报）**：

- **未接入 WinUI 编辑器帧循环**。`YamaEditor` 是 WinUI 3 工程，
  `build.yml` 明确注明它不在 `dotnet CLI` 构建范围（依赖 Windows App SDK
  与 VS C++ 工作负载）。本轮只在 `YamaEngine`（`dotnet build` 范围内）
  新增状态层，用可注入双工 `Stream` 验证闭环；`EditorCore.cs` /
  `App.xaml.cs` / `ViewportCamera3D.cs` 一行未改。
- **未跨进程**。契约精确拆成 `e7CameraSyncWired=true`、
  `e7EditorUiLoopWired=false`、`e7CrossProcessSync=false`；
  `dapChildProcessLaunched` / `dapCrossProcessLaunched` 仍为 false。
- `EditorEngineBridge.cs` 主体未改；XAML 绑定层、PDB 源码行映射
  （需要真 YAMA 编译器）、VM、物理求解器精度仍未做。
- 断点仍是帧级（声明文件路径 + 约定帧行 1）；S7 / S9 / S10 仍未全部闭合。

**第五次并行合入，如实记录**：main 在本轮起点已从 `4179b3300e83`
前进到 `027174554c0b`，含 `a7484e7b766b`（NavMesh detail mesh /
SampleHeight 重心插值）、`dd1567ad6a3f`（NPC 空间感知）、
`027174554c0b`（感知启发式回退）三个 commit，去重后 8 个改动文件；
develop / feat 当时仍停在 `4179b3300e83`。两个 csproj 都健康
（测试工程无 `Compile Remove`，主项目保留 `Reality` / `Editor`
Include），最新 main 的 CI 是 success。本轮 commit 以当前 main 为 parent
建树，8 个并行文件原样保留，不 force-push 覆盖任何并行历史。

验收：`CameraSyncTests` 10 项 + 1 个程序集级 `[Fact]`
`TestRound28CameraSyncLoopIsWired`，走真实 `EditorCameraController`
实例化、字节流帧通道、逐位 pose 与 echo suppression。详见
`docs/ROUND28_DELIVERY.md` 与 `docs/SCRIPTING_ABI_SPEC.md` 第 11 节。


## 第二十九轮核验更新（单一宿主会话编排器 + 统一调试绑定源）

第二十八轮段末尾把「真机把 `EditorCore.cs` 的 `EngineBridge` 注入适配器
并接进 WinUI 帧循环」「宿主 `Process.Start` 起运行时子进程」列为下一层。
本轮不碰 WinUI（仍不在 `dotnet CLI` 构建范围），改为先把**编排状态层**
补上：三个端点此前各自能跑，但没有任何统一宿主会话。

| 项 | 之前（第二十八轮） | 现在（第二十九轮） |
|---|---|---|
| 宿主会话 | 全仓 `YamaHostSession` / `HostCoordinator` / `IProcessLauncher` / `hostSessionWired` 均 0 处 | **已接线**：`YamaHostSession.cs` 的 7 状态确定性状态机 + 可注入 `IYamaHostTransportFactory` + 三通道统一 `Tick` |
| 端点关系 | E7 相机 / E8 检查器 / DAP 调试三条通道各管各的 | **统一编排**：`Start` 一次建三条通道与三个端点实例，`Tick` 按 DAP > Inspector > Camera 优先级分发，`Pause` 冻结、`Stop` 回收 |
| 调试绑定源 | `INotifyPropertyChanged` 8 处全在 `YamaEditor/`（WinUI 工程），`YamaEngine/CodeEditing/` 下无统一源 | **已接线**：`YamaDebugViewModel.cs` 纯 C# 绑定源，订阅 `BreakpointHit` / `StateChanged`，聚合宿主 / 相机 / 检查器状态，CI 可真编译真测试 |

**仍然不成立（不谎报）**：

- **未起真实子进程、未跨进程**。`YamaMemoryTransportFactory` 用
  `MemoryStream` 对做双工通道，`LaunchesRealProcess` 恒 `false` 并透传到
  `host.RealProcessLaunched`；真机才注入 `Process.Start` +
  `NamedPipeClientStream` 的真工厂。契约精确拆成
  `hostSessionWired=true`（编排状态层 + 可注入工厂）、
  `hostRealProcessLaunched=false`、`dapChildProcessLaunched` /
  `dapCrossProcessLaunched` 仍为 false。
- **XAML 绑定层未做**。`xamlBindingApplied=false` 是硬声明；
  所有 `YamaEditor/**/*.xaml` 一行未改，本轮只提供可绑定数据源
  （`YamaDebugViewModel`），不谎报 UI 已绑定。
- `EditorCore.cs` / `App.xaml.cs` / `EditorEngineBridge.cs` /
  `EditorCameraController.cs` / 前三个端点文件均一行未改；
  未接 WinUI 帧循环；TCP / LiteNetLib 通道未做。
- 快照只回放编排层自身状态与分发计数，DAP / Inspector / Camera
  端点内部累计计数是会话内累积，**不纳入回放**，已写成断言。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是帧级
  （声明文件路径 + 约定帧行 1）；不是 VM，`vmImplemented=false` 不变；
  固定步长仍是调度层、不是物理求解器精度。

验收：`HostSessionTests` 8 项 + `DebugViewModelTests` 4 项 + 1 个程序集级
`[Fact]` `TestRound29HostSessionAndViewModelAreWired`。详见
`docs/ROUND29_DELIVERY.md` 与 `docs/SCRIPTING_ABI_SPEC.md` 第 12 节。

**第六次并行合入，如实记录**：本轮起点 main 已从 `158d229bd69d`
前进到 `4365f29fccc2`，含 `e503c1a49963`（NPC 情绪唤醒驱动人群渲染
LOD）、`8a97488eb611`（NPC 需求/动机系统）、`4365f29fccc2`
（RealPhysicsEngine 自适应子步防高速穿透）三个 commit，去重后
12 个改动文件；develop / feat 当时仍停在 `158d229bd69d`。两个 csproj
都健康（测试工程无 `Compile Remove`，主项目保留 `Reality` / `Editor`
/ `CodeEditing` Include），`8a97488eb611` 的 CI 是 success。本轮 commit
以当前 main 为 parent 建树，12 个并行文件原样保留，不 force-push
覆盖任何并行历史。
