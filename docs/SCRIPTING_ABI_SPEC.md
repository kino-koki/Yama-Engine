# 脚本能力规格：GDScript 等价物与绑定 ABI

> 状态（第二十二轮更正）：**L2 已实现**，L3 已实现；L1 的 GDScript /
> YamaScript 等价物**仍未实现**，本轮也不实现 VM。
>
> 更正说明：本文前一版把状态误写成「规格、未实现」，并以「本地缺少编译器」
> 作为不落地的理由，还声称只交付判定标准。这与仓库现状不符——
> `YamaEngine/Scripting/Abi/*.cs` 早已落地，`YamaEngine.Tests/ScriptAbiTests.cs`
> 的 7 项断言由 `build.yml` 的 Test step（.NET 10 / Windows）每次真实执行。
> 属于与第二十轮 `fetch_codeoss.py` 同类的**文档口径回漂**，本轮如实更正，
> 不把已经做到的事说成没做，也不把没做到的事说成做到。
> **L2 已实现**，CI 有 .NET 10 编译器，不存在「等真机环境」这回事。

## 1. 分层现状（对齐 Godot 3）

| 层 | Godot 3 | Yama 现状 | 状态 |
|---|---|---|---|
| L1 语言 | GDScript / C# / VisualScript / C++ | C#(Roslyn) ✅、VisualScript 部分、C++ vcxproj 部分、**GDScript/YamaScript 等价物 ❌** | 缺 DSL/VM，未实现 |
| **L2 绑定 ABI** | Object/Node/Resource/信号/属性 | `ScriptBinding` / `NodeRef`+`NodeHandleTable` / `PropertyBag` / `SignalBus` / `LifecycleDispatcher` / `ScriptRegistry` / `ScriptVariant` | ✅ **已实现，全在 `YamaEngine/Scripting/Abi/`** |
| L3 生命周期 | `_ready/_process/_physics_process` | `IScriptLifecycle` + `LifecycleDispatcher`（单脚本抛错隔离） | ✅ 已实现 |
| L4 热重载 | 脚本热重载 + 状态保持 | `PropertyBag.Migrate` / `ScriptBinding.CaptureState`+`RestoreState`，`ScriptHotReloader`（双轨待收敛） | ABI 侧已实现 |
| L5 调试 | GDScript 调试器 | `CodeEditing.CodeDebugger` 接线待核验 | 未闭合 |

L2 的确定性自检：`YamaEngine.Tests/ScriptAbiTests.cs`（7 项）——
variant 往返、句柄表生命周期、PropertyBag 迁移与反射捕获、
SignalBus 抛错隔离、LifecycleDispatcher 抛错隔离、Registry+Binding 还原。

## 2. 第二十二轮补的是 L1↔L2 的声明接线，不是 VM

扫描发现：`.yama` 场景的 `Components` 只有 `CelPhysics2D` / `TileMap` /
`Camera` / `Light` 等内置组件，`yscene.schema.json` 的 `Components.items`
是裸 `{"type":"object"}`，**没有任何脚本绑定声明**。也就是说
「用 YAMA 开发游戏」在此之前只能摆场景，不能声明行为。

本轮的做法（**不动 `SceneSerializer` 的强类型组件路径，零回归**）：

- 独立 `schemas/yama-script.schema.json` 定义声明格式；
- 独立声明文件 `Templates/*/Content/Scripts/*.yscript`（第二十三轮由 `.yama`
  分离而来，与场景 `Main.yama` 不再是同一扩展名），不塞进场景 `Components`；
- `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` 把声明**真实还原**成
  `ScriptBinding`：类型名未注册即 fail-closed、节点走 `NodeHandleTable`、
  属性逐项灌入 `PropertyBag`、生命周期只对真正实现 `IScriptLifecycle`
  的实例注册、信号只声明连接点不谎报已连接；
- 项目契约 `yama.project.json` 新增 `scriptBinding: "Content/Scripts"`，
  由 `scripts/check_yama_project.py` 离线校验。

**明确边界**：这是**声明式绑定**，不是 VM、不是 DSL 解释器、不执行字节码；
`language-profile.json` 的 `scriptBinding.vmImplemented=false` 与
`contract.json` 的 `script_binding.vm_implemented=false` 都是硬声明。
不谎报「YAMA 脚本语言已实现」。

## 3. 最小 ABI（已实现）

```
YamaScript (语言层, 仍未实现 VM/DSL)
  └── 声明层 YamaScriptDeclaration (第二十二轮)
        └── ScriptBinding (ABI 层, 已实现)
              ├── NodeRef        : 引用场景节点，不持有原生指针
              ├── PropertyBag    : Get/Set(string) → variant
              ├── SignalBus      : Connect/Disconnect/Emit(string, args)
              ├── LifecycleHooks : OnReady/OnProcess(dt)/OnPhysics(dt)/OnDestroy
              └── ScriptRegistry : 类型名 → 工厂，供反序列化还原
```

**硬约束（声明层逐条锁成断言）**

1. ABI 只暴露 `variant` 子集：bool / int32 / int64 / single / double /
   string / Vector2 / Vector3 / Vector4。`Object` / `Array` / `Dictionary` /
   `ResourceRef` / `NodeRef` 一律拒绝（`object`、`array` 等非法 kind 由
   `TestR22IllegalKindIsRejected` 红灯）。
2. 脚本不持有非托管内存；所有跨边界对象由 `NodeRef` + 句柄表管理。
3. 热重载前后 `PropertyBag` 的 `[ScriptSerializeField]` 键逐项迁移
   （`PropertyBag.Migrate` 已实现，`ScriptAbiTests` 已验）。
4. 单脚本抛错被隔离，不中断整帧循环（`LifecycleDispatcher` 已实现）。
5. 调试消息遵循 `schemas/debug-protocol.schema.json`（接线待核验，未闭合）。

## 4. 为什么不直接用 C# 脚本充当 GDScript

Roslyn 每次变更都要增量编译 + ALC 卸载，冷启动比解释器慢，且对非程序作者
不友好。若目标是「Godot 3 级完整能力」，路径仍是
**L2 做实（已完成）→ 接 Roslyn（部分已有）→ 最后才考虑轻量 DSL**。
本轮没有跨过最后一步，也不假装跨过。

## 5. 验收

- S7：挂脚本 → 立方体旋转（L1+L2+L3）：**L2/L3 已具备，L1 未闭合**
- S8：运行中改常量 → 行为变化 + 字段保持（L4）：**ABI 侧已具备**
- S9：断点 / 单步 / 变量 / 表达式求值（L5）：**未闭合**

本轮新增的 `YamaScriptBindingTests.cs` 12 项 + 1 个程序集级 `[Fact]`，
验的是「声明 → ABI 还原」这条**已经真实存在的链路**，不是给未实现的 VM 开票。


## 6. 第二十三轮：声明真正被运行时消费

第二十二轮做完后再扫一次全仓，发现一个更实在的缺口：**没有任何运行时代码
引用 `YamaScriptDeclaration` / `CreateBinding` / `TryParse`**。引用它的只有
测试、编辑器命令面、文档与门禁脚本；`ProjectSystem.cs` 里的 `Content/Scripts`
只是文件夹常量，`SceneManager` 用的是 Roslyn 那一套 `ScriptRegistry`。
也就是说声明文件躺在磁盘上，引擎启动/场景加载时不会去读、不会还原成
`ScriptBinding`、不会挂到任何节点——接线只接了一半。

而且 `yama-script.schema.json` 的 required 只有 `schema/typeName/properties`，
**没有 target**：即便有加载器，也不知道该绑定到哪个场景对象。这是格式层
的硬伤，不是实现细节。

本轮补齐（仍不动 `SceneSerializer` / `SceneManager` 的强类型路径）：

| 产物 | 作用 |
|---|---|
| `*.yscript` 专用扩展名 | 与场景 `.yama` 分离，每个扩展名单一语义；3 个旧 `.yama` 声明显式删除 |
| schema `target` 必填 | `{ objectName, objectId? }`，由 `check_yama_project.py` 校验指向 `startupScene` 里**真实存在**的对象；C# 解析器同步严格校验顶层与 TypedValue 多余字段 |
| `YamaScriptBindingLoader.cs` | 枚举声明 → `TryParse` → 校验类型已注册 → 解析目标节点 → `CreateBinding` → 可选 `Instantiate`；所有失败显式进 `Errors`，fail-closed |
| `ProjectSystem.LoadScriptBindings` | 用项目契约 `scriptBinding` 目录的**显式加载入口**，把「项目契约 → 运行时」串起来 |

**诚实边界**：加载器不启动 VM、不是 DSL 解释器、不执行字节码、不自动接入
`EngineSystems` 帧循环；`RegisteredLifecycleCount` 只统计真正实现
`IScriptLifecycle` 的实例，工厂返回普通 `object` 时不注册、不伪造；
`Errors` 全部暴露给宿主决定（建议 fail-closed）。S7 仍未闭合：现在能
「还原出绑定」，但「挂进帧循环并按 `_process` 驱动」是下一步。


## 7. 第二十四轮：结果集真的被帧循环驱动（S7 闭合这一层）

第二十三轮做完后再扫一次，发现 `YamaScriptBindingLoadResult` 全仓只出现在
加载器、项目系统和交付文档里，**没有任何帧循环消费**；`EngineSystems.cs`
480 行里一处脚本生命周期驱动都没有；`YamaCLI smoke 60` 每帧调
`EngineSystems.Tick`，但脚本结果集躺在一边。也就是说上一轮把「能还原出
绑定」做实了，却还没「挂进帧循环按 `_process` 驱动」——S7 仍只接了半条。

同一轮还核验出 S9 的同类缺口：`DebugSession.OnBeforeUpdate /
OnAfterUpdate / DebugTick` 只在 `CodeDebugger.cs` 自己里定义与互相调用，
全仓没有第二个引用者；文件头注释声称「宿主在 ScriptRuntimeManager.Tick
循环中调用」，实际不存在。

本轮补齐（不改 `SceneSerializer` / `SceneManager` 强类型路径）：

| 产物 | 作用 |
|---|---|
| `YamaScriptHost.cs` | `Attach(loadResult)` 接管 Bindings/Instances/LoadedFiles，独占 `LifecycleDispatcher` 派发 `ready/process/physics/destroy`；结果不干净直接拒绝并暴露 Errors |
| `EngineSystems.ScriptHost` | 在真实 `Tick` 里调用 `ScriptHost.Tick(scaledDt, IsPaused)`；默认未 Attach → 完全 no-op，零回归 |
| `DebugSession.OnBeforeFrame / OnAfterFrame` | 帧级断点钩子，复用 Breakpoint / 条件求值 / WatchWindow / BreakpointHit；命中即阻止本帧脚本执行；`GetCallStack` / `GetLocalVariables` / `EvaluateExpression` 回退到帧实例 |
| 12 项反射测试 + 1 个程序集级 `[Fact]` | 真的 `new EngineSystems()` 走帧循环，断言断点命中时 `ProcessInvocations` 不增长 |

**硬边界（不谎报）**：

- 声明式绑定没有可执行 YAMA 源码，这里是**帧级**断点：`sourcePath` 为声明
  文件路径、`line` 为约定帧行 `FrameLine=1`，**不是 PDB 源码行映射**，
  不是源码级调试。
- `DispatchProcess` 与 `DispatchPhysics` 同帧调用，**不是固定步长物理时钟**。
- 单个脚本抛错由既有 `LifecycleDispatcher` 隔离，不中断整帧循环，异常完整
  暴露在 `LifecycleErrors` / `Errors`。
- 不是 VM、不执行字节码，`vmImplemented=false` 不变。
- `docs/EDITOR_WIRING.md` 的 E3「断点 UI 是否订阅 `BreakpointHit` / 跨进程
  DAP 传输」仍未核验；S9 只闭合了「帧循环能因断点暂停并读局部变量」这一层。


## 8. 第二十五轮：固定步长物理时钟接线，并指定唯一入口

第二十四轮结尾把下一步写成「真机把 `DispatchPhysics` 拆成固定步长物理时钟」。
本轮先扫了一次全仓，结果不是「没有实现」，而是**实现早就有、却没接进这条
帧循环**——又是同一类「文件在、接线不在」：

| 已有实现 | 为什么不能作为本帧循环的时间源 |
|---|---|
| `Core/TimeManager.cs::GetFixedStepCount(ref float)` | 全局单例 + `Stopwatch` 真实时钟；无头冒烟 / 单测不可复现，多个 `EngineSystems` 还会共享同一累加器 |
| `Runtime/RuntimeGameLoop.cs::RunFixedSteps` | 构造必须传 `RuntimeWorld` + `IRenderDevice`，`RenderFrame` 走渲染设备；引入 GPU/渲染依赖 |
| `RuntimeLoopOptions.UseFixedStep` | 默认 `false`，只服务 `RuntimeGameLoop`，不是 `EngineSystems.Tick` 的配置 |
| `ECS/ComponentSystemGroup.cs`、`Reality/RealityPhysicsWorld.cs` | 有 `FixedStep` 字样，但都不在 `EngineSystems.Tick` 调用链上 |

全仓 `FixedStep` 26 处、`Accumulator` 44 处、`MaxSubSteps` 10 处，而
`EngineSystems.Tick → YamaScriptHost.Tick` 仍是「每帧一次
`DispatchPhysics(deltaSeconds)`」，`language-profile.json` 与
`integrations/tuan_cli/contract.json` 都如实写着 `physicsFixedStep=false`。

### 8.1 唯一入口

新增 `Scripting/Abi/FixedStepClock.cs`，**指定为脚本 `_physics_process`
的唯一时间源**：确定性（只读调用方给的帧 delta，不读时钟）、无全局状态、
不碰渲染设备。默认步长 `1/60`、单帧最多 8 步，触顶后显式丢弃超额累计并
暴露 `DroppedSeconds` / `ClampedTicks`；NaN / Infinity / 负 delta 显式拒绝
并计入 `RejectedTicks`。全部状态可观测，不静默吞掉。

### 8.2 接线后的帧语义

| 钩子 | 第二十四轮 | 第二十五轮 |
|---|---|---|
| `OnProcess` | 每帧一次，传本帧 `deltaSeconds` | **不变**，每帧一次 |
| `OnPhysics` | 每帧一次，传本帧 `deltaSeconds` | 按 `FixedStep.Advance(deltaSeconds)` 返回的步数循环派发，每步传固定的 `FixedDeltaTime` |
| 断点暂停 / 引擎暂停 | 脚本不执行，但物理时钟无定义 | `return` 前**不调用 `Advance`**，物理时间冻结（`AccumulatorSeconds` / `TotalSteps` 均不增长） |
| 契约 | `physicsFixedStep=false` | `physicsFixedStep=true`，新增 `fixedStepEntry` / `maxFixedStepsPerTick` / `physicsSolverPrecisionClaimed=false` |

`YamaScriptHost.PhysicsInvocations` 的语义随之从「每帧一次」变成「固定步数」。
第二十四轮里 `== 3` 之类的期望值按真实步数改写（3 帧 × `0.016f ≈ 0.048s`
→ 2 步），**这是语义变更，不是删断言、不是放宽容差**。

### 8.3 硬边界（不谎报）

- **这是调度层固定步长，不是物理求解器精度**。它只决定脚本 `OnPhysics`
  何时被调用、传多大 delta。`EngineSystems.PhysicsScene.Update` 仍是每帧
  一次且传空 `transforms` 的 stub；`Reality` 物理内核未接入该帧循环。
  不宣称精确锥互补、不宣称 LCP/SOCP、不宣称真机 GPU 帧。
- 断点暂停只冻结**脚本侧**时钟，不改变 `EngineSystems.IsPaused`，
  `PhysicsScene.Update` 仍按帧执行。这一点如实写在 `EngineSystems.Tick`
  的口径注释里。
- 断点仍是**帧级**（声明文件路径 + 约定帧行 1），不是 PDB 源码行映射；
  不是 VM、不执行字节码，`vmImplemented=false` 不变。
- `docs/EDITOR_WIRING.md` 的 E3「断点 UI 是否订阅 `BreakpointHit` /
  跨进程 DAP 传输」本轮静态复核仍为空，未接线。
- 上游 workbench 未编译、L3 物理裁剪未做、Python 独立门禁未启用、
  G4–G8 未闭合、未向 Tuan-CLI 写文件。

### 8.4 验收

`FixedStepClockTests` 10 项（纯确定性、无浮点宽容量）+ `YamaScriptHostTests`
新增 6 项（真实 `EngineSystems.Tick`）+ 1 个程序集级 `[Fact]`，断言覆盖：
短帧凑步、超大帧钳制、非法 delta 拒绝、Reset、60 帧无漂移、固定 delta
恒定、暂停/断点冻结时钟、契约与文档口径。同步 hook 36→38、反射断言
321→337、`[Fact]` 18→19，9 个 SHA-256 重定标。详见 `docs/ROUND25_DELIVERY.md`。


## 9. 第二十六轮：E3 断点 UI 订阅 + DAP 消息层闭环

第二十五轮把 E3 的两个剩余项明确留到下一层：**断点 UI 订阅**与
**跨进程 DAP 通道**。本轮先扫全仓确认状态，再接线。

### 9.1 扫描事实

- `CodeEditorView.cs` 的 `CodeEditorViewModel` 有 `DebugSession` 字段、
  `StartDebug` / `StopDebug` / `GetCallStack` / `GetLocalVariables`，
  但 `DebugSession` 属性只是 `get => _debugSession; set { _debugSession = value; }`。
  全仓 `BreakpointHit` 的订阅者只有 `YamaScriptHostTests`，**UI 一个都没有**。
  `CodeEditorViewModel.cs` 的 `RefreshBreakpoints()` 注释直接写着
  「由外部 DebugSession 提供断点数据; 此处仅演示刷新接口」。
- `YamaDapClient.cs` 只有 89 行，做 `SetBreakpoints` / `Continue` /
  `StackTrace` / `SetExceptionBreakpoints` / `Evaluate` 的 JSON 拼装与
  `ParseStackTrace`，**没有任何消费端**；全仓 `NamedPipe` 0 处，
  `debug-protocol.schema.json` 的 description 也写着「跨进程 DAP 传输与
  断点 UI 订阅仍未核验」。

又是同一类「文件在、接线不在」。

### 9.2 断点 UI 订阅（E3 剩余项 1）

改 `CodeEditorView.cs` 的 `CodeEditorViewModel`，不是再新建一个没人调用的
绑定类：

| 改动 | 语义 |
|---|---|
| `DebugSession` setter | 赋值即订阅 `BreakpointHit` / `StateChanged`；换绑或置 null 先退订，避免悬空订阅与重复计数 |
| `StartDebug` | 改成 `DebugSession = session` 走 setter，再 `session.Attach()`，让 `StateChanged(Running)` 也能被 UI 收到 |
| `StopDebug` / `Dispose` | 显式退订并清空调试快照 |
| 新增可绑定属性 | `DebugUiState` / `IsDebugPaused` / `BreakpointHitCount` / `DebugHitFile` / `DebugHitLine` / `DebugCallStack` / `DebugLocals` / `DebugBreakpointLines`，命中时全部触发 `PropertyChanged` |
| `Continue()` | `StateChanged(Running)` 清掉上一次命中快照，UI 不显示陈旧帧 |

`DebugBreakpointLines` 与编辑器边栏 `BreakpointMarks` 分开，避免
「会话断点」和「用户点出来的边栏标记」互相覆盖。
`CodeEditorViewModelAdvanced.RefreshBreakpoints()` 的「仅演示刷新接口」
口径一并更正为指向真实接线点。

### 9.3 DAP 消息层闭环（E3 剩余项 2）

新增 `Editor/CodeOss/YamaDebugTransport.cs`：

1. `YamaDebugFrameCodec`：标准 DAP `Content-Length: N\r\n\r\n` + UTF-8
   JSON 帧编解码；缺头 / 非整数长度 / 零长度 / 超长 / 截断帧显式抛
   `InvalidDataException`，干净 EOF 返回 `null`。
2. `YamaDebugFrameChannel`：可注入 `inbound` / `outbound` 两个 `Stream`
   的双工帧通道，`FramesSent` / `FramesReceived` 可观测；对可 seek 的流
   自行维护读偏移，因此同进程内用 `MemoryStream` 也能顺序往返多帧；
   换成 `NamedPipeClientStream` / `NetworkStream` 即为真实跨进程字节流。
3. `YamaDebugSessionAdapter`：**消费 `YamaDapClient` 生成的 request 帧**，
   把命令作用到真实 `DebugSession` 并返回标准 DAP response：

   | command | 作用 |
   |---|---|
   | `setBreakpoints` | 按 `source.path` 全量替换该 source 的断点（先清旧再加新），返回已验证断点列表 |
   | `continue` | 调 `DebugSession.Continue()`，`LastContinueChangedState` 可观测 |
   | `stackTrace` | 从 `GetCallStack()` 构造 `stackFrames`，可被 `YamaDapClient.ParseStackTrace` 直接解析 |
   | `evaluate` | 调 `EvaluateExpression()`，返回 `result` / `type` |
   | `setExceptionBreakpoints` | **只登记过滤器**，不谎报引擎已实现异常断点 |

   未知 command / 非法帧 / 内部异常返回 `success=false` + 显式
   `message`，并计入 `FailedRequests`，不吞、不制造假绿。

### 9.4 硬边界（不谎报）

- **真实启动子进程 / NamedPipe 服务端监听 / TCP 端口仍未接线**。本轮
  接通的是「标准帧边界 + 消息层↔会话层闭环 + 可注入 Stream 通道」；
  宿主侧没有创建管道、没有起进程、没有监听端口。契约
  `dapCrossProcessLaunched=false` 如实标注。
- `EditorEngineBridge.cs`（E8 远程检查器 IPC）本轮未改动，E7/E8 的
  编辑器↔运行时跨进程通道仍未核验。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是帧级
  （声明文件路径 + 约定帧行 1）；不是 VM、不执行字节码。
- 固定步长仍是**调度层**、不是物理求解器精度；`PhysicsScene.Update`
  仍是每帧一次传空 `transforms` 的 stub，Reality 物理内核未接入该帧循环。
- 上游 workbench 未编译、L3 物理裁剪未做、Python 独立门禁未启用、
  G4–G8 未闭合；未向 Tuan-CLI 写入任何文件。

### 9.5 验收与数字

`DebugSessionUiTests` 8 项（真实 `CodeEditorViewModel` + `DebugSession`，
断言 `BreakpointHitCount` / `PropertyChanged` / 换绑退订 / Dispose 退订）
+ `DebugTransportTests` 10 项（帧边界、非法帧拒绝、多帧保序、适配器
闭环、未知命令显式失败）+ 1 个程序集级 `[Fact]`。

同步：hook 38→40、反射断言 337→355、`[Fact]` 19→20、
9 个 SHA-256 重定标；命令 14、受校验配置 9 不变。
第三次并行合入的测试工程 csproj 回退见第 7 节。
详见 `docs/ROUND26_DELIVERY.md`。


## 10. 第二十七轮：E8 远程检查器 —— 命名管道通道 + 消息协议闭环

第二十六轮把 E3 的两项接起来后，明确留了「真实启动子进程 / NamedPipe
服务端监听 / TCP 端口仍未接线」，并把 `EditorEngineBridge` 点名为
E8 的现成落点。本轮先扫全仓确认，再接线。

### 10.1 扫描事实

| 现象 | 实测 |
|---|---|
| `NamedPipeServerStream` | 全仓 **0 处** |
| `AnonymousPipeServerStream` | 全仓 **0 处** |
| `NamedPipeClientStream` | 4 处，全在 `YamaDebugTransport.cs` 注释 + 3 篇文档，**没有一行真代码** |
| `InspectNode` / `SetProperty` / `RemoteInspector` | 全仓 **0 处** |
| `debug-protocol.schema.json` | `type` 枚举早有 `inspect_node` / `set_property` / `get_locals` / `watch_add` / `watch_remove` / `pause`，**但没有任何服务端分发** |
| `EDITOR_WIRING.md` | E8 行仍写「需核验 IPC 通道」；第二十六轮段末尾写「E7/E8 的编辑器↔运行时跨进程通道仍未核验」 |

又是同一类问题：**协议声明在、文件在、接线不在**。

### 10.2 新增 `Editor/CodeOss/YamaRemoteInspector.cs`

| 组件 | 作用 |
|---|---|
| `YamaInspectorNode` / `YamaInspectorStore` | 运行时属性注册表，真读写；`PersistedWrites` 恒为 0（无 File / 序列化落盘调用），`WriteCount` 只统计内存写 —— Godot 3「改动不持久化」变成可观测断言 |
| `YamaRemoteInspectorServer` | 消费 schema 里 6 类消息：`inspect_node` / `set_property` / `get_locals` / `watch_add` / `watch_remove` / `pause`；`Dispatch` 返回标准 `runtime->editor` response，`ServeOne` / `ServeUntilClosed` 走 `YamaDebugFrameChannel` 的 `Content-Length` 帧 |
| `YamaNamedPipeDebugHost` | **真实 `System.IO.Pipes`**：`NamedPipeServerStream` 起监听、`WaitForConnectionAsync` 等连接、把双工流交给帧通道跑消息循环；`NamedPipeClientStream` 编辑器侧入口；`ListenersCreated` / `ClientsCreated` 可观测 |
| `YamaEditorEngineInspectorAdapter` | 真引用 `EditorEngineBridge` 的公开状态（`CurrentScene` / `ViewportWidth/Height` / `IsGpuAvailable` / `IsPostProcessEnabled` / `PhysicsRenderTargetCount` / `IsDisposed`）映射成 `editor/scene` / `editor/viewport` / `editor/runtime` 三个节点；未注入时注册 `editor/offline` 降级节点，`BridgeAttached=false` |

帧层统一、消息层分开：DAP（`seq` / `command` / `arguments`）给调试器，
`debug-protocol`（`protocolVersion` / `direction` / `type` / `requestId` /
`payload` / `error`）给远程检查器，两者共用 `YamaDebugFrameCodec`。

失败路径一律显式：未知 type、非法 JSON、`protocolVersion≠1`、缺
`nodeId` / `name`、节点不存在 → `error` 非空 + `FailedRequests++`，
不吞异常、不制造假绿。`set_property` 响应带 `persisted:false`。

### 10.3 为什么不改 `EditorEngineBridge.cs`

它 1412 行，构造 `(string projectPath)` 会拉起 ECS / AssetDatabase /
`RHIDevice` / 视口 SwapChain 等重量级子系统，CI 是 Windows 无 GPU 环境，
不能碰。本轮选择**新增适配器读它的公开只读状态**，编译期真引用、
运行时由宿主注入实例，不改原文件一个字。CI 以 `Attach(null)` 验证
降级路径（`BridgeAttached=false`，不谎报已挂载）；真机由
`YamaEditor/Core/EditorCore.cs` 的 `EngineBridge` 注入后 `Refresh()`。

### 10.4 硬边界（不谎报）

- **没起子进程、CI 没跑 `WaitForConnection` 端到端**。接的是「真实管道
  类型 + 监听/等连接逻辑 + 帧循环 + 消息分发」；CI 用可注入双工
  `Stream` 验证帧与消息闭环，并断言真实 `NamedPipeServerStream` /
  `NamedPipeClientStream` 被构造。契约精确拆字段：
  `dapPipeListenerWired=true`、`dapChildProcessLaunched=false`、
  `dapCrossProcessLaunched=false`（整体跨进程会话 = 起子进程跑完整
  会话，仍未做）。宿主 `Process.Start` 注入后才有真跨进程会话。
- TCP 端口 / LiteNetLib 通道、E7 实时摄像机复制（transform 双向同步）、
  XAML 绑定层，本轮均未做。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是帧级
  （声明文件路径 + 约定帧行 1）；不是 VM、不执行字节码。
- 固定步长仍是**调度层**、不是物理求解器精度；`PhysicsScene.Update`
  仍是每帧一次传空 `transforms` 的 stub，Reality 物理内核未接入该帧循环。
- 上游 workbench 未编译、L3 物理裁剪未做、Python 独立门禁未启用、
  G4–G8 未闭合；未向 Tuan-CLI 写入任何文件。

### 10.5 验收与数字

`RemoteInspectorTests` 10 项（注册表 / 不持久化 / 六类消息分发 /
fail-closed / 帧往返 / 降级路径 / 真实管道构造）+ 1 个程序集级 `[Fact]`
`TestRound27RemoteInspectorPipeAndProtocolAreWired`。

同步：hook 40→42、反射断言 355→365、`[Fact]` 20→21、
9 个 SHA-256 重定标；命令 14、受校验配置 9 不变。
**同时同步了 `YamaScriptHostTests.cs` 里 `sota.Contains("355 项")`
→ `"365 项"`** —— 第二十六轮第二次 Test 红灯的根因就是改了文档计数
漏改 C# 侧断言，本轮一次做对，并在本地验收里把 `"355 项"` 加入
旧计数残留检查。详见 `docs/ROUND27_DELIVERY.md`。


## 11. 第二十八轮：E7 编辑器↔运行时相机 transform 双向同步（状态层）

第二十七轮把 E8 接起来后，「下一步」第一条就是 E7 编辑器↔运行时相机
transform 双向同步，并在 `EDITOR_WIRING.md` 里标成「仍未核验」。
本轮先扫全仓确认，再接线。

### 11.1 扫描事实

| 现象 | 实测 |
|---|---|
| `CameraTransform` / `RemoteCamera` / `ReplicationTransform` | 全仓 **0 处** |
| `cameraSync` / `camera_sync` / `transform_sync` | 全仓 **0 处** |
| `EditorCameraController.cs` | 994 行，**已有** `EditorCameraSnapshot` / `CreateSnapshot()` / `RestoreSnapshot()`；无参构造只 `new EditorCamera()` + `RecalculateVectors()`，**不拉 RHI / GPU** |
| `build.yml` | 明确注明 `YamaEditor` 是 WinUI 3 工程，依赖 Windows App SDK 与 VS C++ 工作负载，**不在 `dotnet CLI` 构建范围** |
| `EDITOR_WIRING.md` | 第二十七轮段末尾写「E7 实时摄像机复制（编辑器↔运行时 transform 双向同步）仍未核验」 |

与前几轮同类：**协议/状态声明缺位，不是没查清**。但和 E8 不同，
`EditorCameraController()` 可以在 CI 里真实例化，所以本轮能做到
「真 Capture / 真 Apply」而不只是降级路径。

### 11.2 新增 `Editor/CodeOss/YamaCameraSync.cs`

| 组件 | 作用 |
|---|---|
| `YamaCameraPose` | 与 `EditorCameraSnapshot` 一一对应的扁平数值姿态；自研 JSON（`InvariantCulture` 的 `"R"` 往返），`ExactEquals` 用 `SingleToInt32Bits` **逐位**比较——1 ulp 差异也判为不等。`Revision` / `Origin` 是同步元数据，不参与姿态内容比较 |
| `YamaCameraSyncLink` | 双向状态机：`PushLocal` 分配 revision 并入待发队列；`ReceiveRemote` 按 revision 做 last-writer-wins。**echo suppression 是硬要求**：远端姿态应用后绝不产生回环 outbound，否则两端无限震荡（Godot 3 远程摄像机复制的经典坑）；同 revision 但内容分歧 → `Conflicts++` 且保留本地、**不静默覆盖**；`SnapshotState` / `RestoreState` 逐位回放，不读时钟、不用 Dictionary 遍历顺序 |
| `YamaCameraSyncEndpoint` | `camera_pose` 请求 / `camera_ack` 响应，复用 `YamaDebugFrameCodec` 的 `Content-Length` 帧与 `debug-protocol` 消息结构。把 `camera_ack` 当请求、未知 type、非法 JSON、`protocolVersion≠1`、缺 `payload.pose` 一律 `error` 非空 + `FailedRequests++` |
| `YamaEditorCameraAdapter` | **真引用** `EditorCameraController.CreateSnapshot()` / `RestoreSnapshot()`；`Attached` 可观测，未注入时 `Capture()==null` / `Apply()==false`，不谎报已挂载 |

帧层统一、消息层分开：DAP 给调试器，`debug-protocol` 给远程检查器与
E7 相机同步，三者共用 `YamaDebugFrameCodec`。

### 11.3 为什么不改 `EditorCore.cs` / `EditorEngineBridge.cs`

`YamaEditor` 是 WinUI 3 工程，`build.yml` 明确说明它不在 `dotnet CLI`
可构建范围（依赖 Windows App SDK / VS C++ 工作负载）。本轮所有新增都在
`YamaEngine/Editor/CodeOss/`，由主项目 `<Compile Include="Editor\**\*.cs" />`
自动纳入，真实参与 `dotnet build -warnaserror` 与 `dotnet test`。
`EditorCameraController.cs` 一个字未改；`EditorEngineBridge.cs` 一个字未改
（E8 那轮的结论继续成立）；`EditorCore.cs` 的 `EngineBridge` 注入留到真机。

### 11.4 硬边界（不谎报）

- **未接入 WinUI 编辑器帧循环、未跨进程**。CI 用可注入双工 `Stream`
  验证双向闭环、echo suppression、冲突计数、状态回放，以及**真实例化**
  `EditorCameraController` 的 Capture/Apply 往返；`e7EditorUiLoopWired=false`、
  `e7CrossProcessSync=false` 是硬声明。
- 契约精确拆字段，不把「部分接线」写成「全部完成」：
  `e7CameraSyncWired=true` 只表示状态层 + 帧协议，
  E8 的 `dapChildProcessLaunched` / `dapCrossProcessLaunched` 仍为 false。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是**帧级**
  （声明文件路径 + 约定帧行 1），不是源码级调试；不是 VM、
  不执行字节码，`vmImplemented=false` 不变。
- 固定步长仍是**调度层**、不是物理求解器精度；`PhysicsScene.Update`
  仍是每帧一次传空 `transforms` 的 stub，Reality 物理内核未接入该帧循环。
- 上游 workbench 未编译、L3 物理裁剪未做、Python 独立门禁未启用
  （token 仅 repo scope，写 workflow 实测 404）、G4–G8 未闭合；
  未向 Tuan-CLI 写入任何文件。
- 不删断言、不塞隔离清单、不放宽容差、不吞异常。

### 11.5 验收与数字

`CameraSyncTests` 10 项（逐位 pose / JSON 往返 / revision 与待发 /
echo suppression / 显式冲突 / 状态回放 / 帧闭环 / fail-closed /
真控制器往返 / 降级路径）+ 1 个程序集级 `[Fact]`
`TestRound28CameraSyncLoopIsWired`。

同步：hook 42→44、反射断言 365→375、`[Fact]` 21→22、
9 个 SHA-256 重定标；命令 14、受校验配置 9 不变。
**同时同步 `YamaScriptHostTests.cs` 里 `sota.Contains("365 项")`
→ `"375 项"`**，并把 `"365 项"` 加入本地验收的旧计数残留黑名单
（第二十六轮第二次 Test 红灯的根因就是漏改这个字符串断言）。

本地验收基线改为从线上当前 main `027174554c0b` 拉取的完整 tree
（含第五次并行合入的 3 个 commit / 去重后 8 个文件），不再复用上一轮目录。
详见 `docs/ROUND28_DELIVERY.md`。


## 12. 第二十九轮：单一宿主会话编排器 + 统一调试绑定源

第二十八轮把 E7 状态层接起来后，把「WinUI 帧循环接入 + 宿主跨进程
启动」列为下一层。本轮不碰 WinUI，先补**编排状态层**——这是前几轮
反复出现的同一类问题：端点都在，把它们串成一条会话的代码不在。

### 12.1 扫描事实

| 现象 | 实测 |
|---|---|
| `YamaHostSession` / `HostCoordinator` / `IProcessLauncher` / `DebugViewModel` | 全仓 **0 处** |
| `hostSessionWired` / `realProcessLaunched` / `xamlBindingApplied` | 全仓 **0 处** |
| `ProcessStartInfo` 7 处 | 全在 `YamaEditor/` WinUI 页面或渲染 / DCC 工具里，与调试会话无关 |
| `INotifyPropertyChanged` 8 处 | 全在 `YamaEditor/`（WinUI 工程，不在 `dotnet CLI` 构建范围）；`YamaEngine/CodeEditing/` 下**没有**统一绑定源 |
| E7 / E8 / DAP | 三个端点各自能跑，但三条 `YamaDebugFrameChannel` 各管各的，没有生命周期编排 |

### 12.2 新增 `Editor/CodeOss/YamaHostSession.cs`

| 组件 | 作用 |
|---|---|
| `YamaHostSessionPhase` | 7 状态：`Offline / Launching / Connecting / Running / Paused / Stopping / Faulted` |
| `YamaHostStreams` | 一对双工流，`CreateHostChannel()` 给宿主、`CreatePeerChannel()` 给运行时/测试注入 |
| `IYamaHostTransportFactory` | 可注入传输工厂。`Kind` / `LaunchesRealProcess` 是硬声明；`YamaMemoryTransportFactory` 用 `MemoryStream` 对，`LaunchesRealProcess` 恒 `false` |
| `YamaHostSessionCoordinator` | `Start` 一次建三条通道（dap / inspector / camera）与三个端点实例；合法转移用 **switch 白名单**（不依赖 Dictionary 遍历顺序）；非法转移 → `Faulted` + `FailedTransitions++` + `LastError` 非空；`Tick` 只在 `Running` 按 DAP > Inspector > Camera 优先级各取一帧，`Paused` 只计 `SkippedTicksWhilePaused` 不分发；`SnapshotState` / `RestoreState` 逐位回放 |

**不改前三个端点文件一个字**：`YamaDebugTransport.cs`（第二十六轮）、
`YamaRemoteInspector.cs`（第二十七轮）、`YamaCameraSync.cs`（第二十八轮）
都保持原样，编排器只组合它们的公开 API。

### 12.3 新增 `CodeEditing/YamaDebugViewModel.cs`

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

### 12.4 硬边界（不谎报）

- **未起真实子进程、未跨进程**：`hostRealProcessLaunched=false`；
  `dapChildProcessLaunched` / `dapCrossProcessLaunched` 仍为 false；
  E7 的 `e7EditorUiLoopWired` / `e7CrossProcessSync` 仍为 false。
- **XAML 绑定层未做**：`xamlBindingApplied=false`，
  `YamaEditor/**/*.xaml` 一行未改；只提供可绑定数据源。
- 快照只回放编排层自身状态与分发计数；DAP / Inspector / Camera
  端点内部累计计数是会话内累积，**不纳入回放**
  （`TestR29SnapshotRestoreIsBitExact` 明确断言新实例端点计数为 0）。
- `EditorCore.cs` / `App.xaml.cs` / `EditorEngineBridge.cs` /
  `EditorCameraController.cs` 均未改；未接 WinUI 帧循环；
  TCP / LiteNetLib 通道未做。
- PDB 源码行映射仍未做（需要真 YAMA 编译器）；断点仍是**帧级**；
  不是 VM、不执行字节码；固定步长仍是**调度层**；
  `PhysicsScene.Update` 仍是 stub，Reality 物理内核未接入该帧循环。
- 上游 workbench 未编译、L3 物理裁剪未做、Python 独立门禁未启用
  （token 仅 repo scope，写 workflow 实测 404）、G4–G8 未闭合；
  未向 Tuan-CLI 写入任何文件。不删断言、不塞隔离清单、不放宽容差、
  不吞异常。

### 12.5 验收与数字

`HostSessionTests` 8 项（启动 / 非法转移 / 三通道分发 / 暂停冻结 /
Stop-Reset 生命周期 / 快照回放 / 工厂确定性 / 结构化响应）+
`DebugViewModelTests` 4 项（PropertyChanged / 状态与断点订阅 /
聚合导出 / 换绑退订）+ 1 个程序集级 `[Fact]`
`TestRound29HostSessionAndViewModelAreWired`。

同步：hook 44→46、反射断言 375→387、`[Fact]` 22→23、
9 个 SHA-256 重定标；命令 14、受校验配置 9 不变。
**同时同步 `YamaScriptHostTests.cs` 里 `sota.Contains("375 项")`
→ `"387 项"`**，并把 `"375 项"` 加入本地验收的旧计数残留黑名单。

本地验收基线从线上当前 main `4365f29fccc2` 拉取完整 tree，
不再拼接。详见 `docs/ROUND29_DELIVERY.md`。
