# 第二十七轮交付：E8 远程检查器 + 命名管道真实通道

基线 `3d672e68c209`（第二十六轮，三分支双 CI 全绿）｜设计 `docs/SCRIPTING_ABI_SPEC.md` 第 10 节

## 1. 起点：E8 的「未核验」是真缺接线，不是没查清

第二十六轮把 E3 两项接起来后，把「真实启动子进程 / NamedPipe 服务端监听 /
TCP 端口」明确留到下一层，并点名 `EditorEngineBridge` 是 E8 的现成落点。
本轮先扫全仓确认状态：

| 现象 | 实测 |
|---|---|
| `NamedPipeServerStream` | 全仓 **0 处** |
| `AnonymousPipeServerStream` | 全仓 **0 处** |
| `NamedPipeClientStream` | 4 处，全在 `YamaDebugTransport.cs` 注释 + 3 篇文档，**没有一行真代码** |
| `InspectNode` / `SetProperty` / `RemoteInspector` | 全仓 **0 处** |
| `debug-protocol.schema.json` | `type` 枚举早有 `inspect_node` / `set_property` / `get_locals` / `watch_add` / `watch_remove` / `pause`，**没有任何服务端分发** |
| `EDITOR_WIRING.md` | E8 行仍写「需核验 IPC 通道」；第二十六轮段末尾写「E7/E8 的编辑器↔运行时跨进程通道仍未核验」 |

又是前几轮反复出现的同一类问题：**协议声明在、文件在、接线不在**。

## 2. 本轮做了什么

### 2.1 新增 `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs`

| 组件 | 作用 |
|---|---|
| `YamaInspectorNode` / `YamaInspectorStore` | 运行时属性注册表，真读写。Godot 3.5 远程检查器的硬语义「改动不持久化」落成 `PersistedWrites` 恒为 0（**没有任何 File / 序列化落盘调用**），`WriteCount` 只统计内存写 |
| `YamaRemoteInspectorServer` | 消费 schema 里 6 类消息：`inspect_node` / `set_property` / `get_locals` / `watch_add` / `watch_remove` / `pause`。`Dispatch` 返回标准 `runtime->editor` response；`ServeOne` / `ServeUntilClosed` 走上一轮的 `YamaDebugFrameChannel`（`Content-Length` 帧） |
| `YamaNamedPipeDebugHost` | **真实 `System.IO.Pipes`**：`NamedPipeServerStream` 起监听、`WaitForConnectionAsync` 等连接、把接到的双工流交给帧通道跑消息循环；`NamedPipeClientStream` 编辑器侧入口；`ListenersCreated` / `ClientsCreated` 可观测 |
| `YamaRemoteInspectorClient` | 编辑器侧连接助手（`Connect` 带超时，连上后把流交给帧通道即可发消息） |
| `YamaEditorEngineInspectorAdapter` | **真引用 `EditorEngineBridge` 的公开状态**：`CurrentScene` / `ViewportWidth/Height` / `IsGpuAvailable` / `IsPostProcessEnabled` / `PhysicsRenderTargetCount` / `IsDisposed` → `editor/scene` / `editor/viewport` / `editor/runtime` 三个检查器节点；未注入时注册 `editor/offline` 降级节点，`BridgeAttached=false` |

帧层统一、消息层分开：DAP（`seq` / `command` / `arguments`）给调试器，
`debug-protocol`（`protocolVersion` / `direction` / `type` / `requestId` /
`payload` / `error`）给远程检查器，共用 `YamaDebugFrameCodec`。

失败路径一律显式：未知 type、非法 JSON、`protocolVersion≠1`、缺
`nodeId` / `name`、节点不存在 → `error` 非空 + `FailedRequests++`，
**不吞异常、不制造假绿**。`set_property` 响应带 `persisted:false`。

### 2.2 为什么不改 `EditorEngineBridge.cs`

它 1412 行，构造 `(string projectPath)` 会拉起 ECS / AssetDatabase /
`RHIDevice` / 视口 SwapChain 等重量级子系统，CI 是 Windows 无 GPU 环境，
不能碰。本轮选择**新增适配器读它的公开只读状态**：编译期真引用、
运行时由宿主注入实例，**不改原文件一个字**。CI 以 `Attach(null)` 验证
降级路径（`BridgeAttached=false`，不谎报已挂载）；真机由
`YamaEditor/Core/EditorCore.cs` 的 `EngineBridge` 注入后 `Refresh()`。

### 2.3 契约精确拆字段（不把「部分接线」写成「全部完成」）

| 字段 | 值 | 语义 |
|---|---|---|
| `remoteInspectorWired` | `true` | E8 消息服务端 + 属性注册表 + 桥接适配器已接线 |
| `dapPipeListenerWired` | `true` | **命名管道监听这一层**已接线 |
| `dapChildProcessLaunched` | `false` | 未起子进程 |
| `dapCrossProcessLaunched` | `false` | **整体跨进程会话**（起子进程 + 跑完整会话）仍未做，沿用第二十六轮口径 |

`build_codeoss_minimal.py` / `fetch_codeoss.py` 加对应校验与文件存在性检查；
hook 40→42；`test_tuan_integration.py` `checked` 40→42；
`debug-protocol.schema.json` description 更新并补 `set_property` 的
`nodeId` / `name` / `value` 必填条件。

## 3. 明确没做的（不谎报）

- **没起子进程、CI 没跑 `WaitForConnection` 端到端**。本轮接的是
  「真实管道类型 + 监听/等连接逻辑 + 帧循环 + 消息分发」；CI 用可注入
  双工 `Stream` 验证帧与消息闭环，并断言 `NamedPipeServerStream` /
  `NamedPipeClientStream` 被真实构造，不跑真连接（避免 Windows runner
  偶发超时红灯）。宿主 `Process.Start` 注入后才有真跨进程会话。
- TCP 端口 / LiteNetLib 通道本轮未做；`EditorEngineBridge.cs` 主体未改；
  E7 实时摄像机复制（编辑器↔运行时 transform 双向同步）仍未核验；
  XAML 绑定层未做。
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
| hook 静态核查 | 40 | **42** |
| 反射断言 | 355 | **365**（`RemoteInspectorTests` 10 项） |
| `[Fact]` | 20 | **21**（`TestRound27RemoteInspectorPipeAndProtocolAreWired`） |

9 个 SHA-256 重新定标，Python `hashlib` 与 C# `Convert.ToHexString`
同口径，LF / CRLF 双视图通过。

**同步修正（上一轮红灯的教训）**：`YamaScriptHostTests.cs` 里
`Require(sota.Contains("355 项"))` 改成 `"365 项"`。第二十六轮第二次
Test 红灯的根因就是「改了 SOTA 文档计数、漏了同步 C# 侧字符串断言」；
本轮一次做对，并把 `"355 项"` 加入本地验收的旧计数残留检查。

## 5. 本地验收覆盖

`fetch --check`、9 文件 `--check`、3 个模板 `--project`、10 类声明篡改反例、
unittest、hook 42 项、MCP 往返、CRLF 双口径、C# 括号平衡 / CS0136 /
Python 式误用粗检、9 摘要逐位比对、断言计数 365/21，以及新增的
「远程检查器 / 命名管道 / 不谎报子进程」静态检查与全仓旧计数残留检查。

## 6. 下一步

宿主 `Process.Start` 起运行时子进程并把 `NamedPipeClientStream` 注入，
跑完整跨进程会话（真机）；`YamaEditor/Core/EditorCore.cs` 的
`EngineBridge` 注入 `YamaEditorEngineInspectorAdapter` 并在 Tick 后 Refresh；
E7 编辑器↔运行时相机 transform 双向同步；断点 UI 的 XAML 绑定层；
PDB 源码行映射（需要真 YAMA 编译器）；把 `PhysicsScene.Update` 接进
固定步长并连 Reality 内核（需要真机）；真机编译并按
`language-profile.json` 做 L3 物理裁剪。


> 后续（第二十八轮）：E7 编辑器↔运行时相机 transform 双向同步状态层
> 接线 —— 逐位 pose、revision LWW、echo suppression、显式冲突计数、
> 确定性回放、`camera_pose` / `camera_ack` 帧协议，真实例化
> `EditorCameraController` 做 Capture/Apply 往返。反射断言 365→375、
> `[Fact]` 21→22、hook 42→44。**仍未接入 WinUI 编辑器帧循环、
> 仍未跨进程**，如实标注。详见 `docs/ROUND28_DELIVERY.md`。
