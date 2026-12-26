# API 参考 · Editor

> 源码目录 `Editor` 下 55 个 C# 文件、299 个类型声明、2368 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 55 |
| 类型声明 | 299 |
| 公开/受保护成员 | 2368 |
| 带 XML/行注释的类型 | 257 |
| 源码行数（含注释与空行） | 30105 |
| 涉及命名空间 | 4 |

---

## 本组命名空间

- `YamaEngine.Editor.LevelEditor` — 130 个类型
- `YamaEngine.Editor` — 102 个类型
- `YamaEngine.Editor.Panels` — 39 个类型
- `YamaEngine.Editor.CodeOss` — 28 个类型

## 类型与成员

### 源文件 `YamaEngine/Editor/CodeOss/YamaCameraSync.cs`

该文件 437 行；下列 6 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Editor.CodeOss.YamaCameraPose`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCameraSync.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 编辑器↔运行时相机姿态（第二十八轮，E7）。 / 字段与 YamaEngine.Editor.EditorCameraSnapshot 一一对应，但用扁平

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string OriginEditor = "editor"` | 22 |  |
| `const string OriginRuntime = "runtime"` | 23 |  |
| `float Px, Py, Pz` | 25 |  |
| `float Yaw, Pitch, Roll` | 26 |  |
| `float Fov, Near, Far` | 27 |  |
| `bool Ortho` | 28 |  |
| `float OrthoWidth` | 29 |  |
| `float Otx, Oty, Otz` | 30 |  |
| `float OrbitDistance` | 31 |  |
| `int Mode` | 32 |  |
| `long Revision` | 33 |  |
| `string Origin = OriginEditor` | 34 |  |
| `bool ExactEquals(YamaCameraPose? other)` | 36 |  |
| `YamaCameraPose Clone()` | 50 |  |
| `string ToJson()` | 64 |  |
| `static YamaCameraPose FromJson(JsonElement e)` | 83 |  |
| `static YamaCameraPose FromJson(string json)` | 99 |  |

#### `YamaEngine.Editor.CodeOss.YamaCameraSyncDecision`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCameraSync.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>ReceiveRemote 的判定结果，全部可观测，不静默覆盖。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Applied` | 125 |  |
| `bool Conflict` | 126 |  |
| `bool EchoSuppressed` | 127 |  |
| `string Reason` | 128 |  |
| `long Revision` | 129 |  |

#### `YamaEngine.Editor.CodeOss.YamaCameraSyncState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCameraSync.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>可回放的确定性同步状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? LocalJson` | 135 |  |
| `long Revision` | 136 |  |
| `long AppliedLocal` | 137 |  |
| `long AppliedRemote` | 138 |  |
| `long EchoesSuppressed` | 139 |  |
| `long Conflicts` | 140 |  |

#### `YamaEngine.Editor.CodeOss.YamaCameraSyncLink`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCameraSync.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 编辑器↔运行时相机双向同步状态机（第二十八轮）。 / 三件事是硬要求，都做成可观测计数而不是注释：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long AppliedLocal` | 163 |  |
| `long AppliedRemote` | 164 |  |
| `long EchoesSuppressed` | 165 |  |
| `long Conflicts` | 166 |  |
| `int PendingOutboundCount` | 167 |  |
| `YamaCameraPose? Local` | 168 |  |
| `long Revision` | 169 |  |
| `YamaCameraPose PushLocal(YamaCameraPose pose)` | 172 | summary>本地（编辑器）产生新姿态：revision++ 并入 outbound 队列。</summary> |
| `IReadOnlyList<YamaCameraPose> DrainOutbound()` | 186 | summary>取走待发姿态（清空队列）。</summary> |
| `YamaCameraSyncDecision ReceiveRemote(YamaCameraPose pose)` | 194 | summary>收到远端姿态；不产生回环 outbound。</summary> |
| `YamaCameraSyncState SnapshotState()` | 247 |  |
| `void RestoreState(YamaCameraSyncState state)` | 254 |  |

#### `YamaEngine.Editor.CodeOss.YamaCameraSyncEndpoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCameraSync.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / E7 帧协议端点（第二十八轮）。与 E8 共用 YamaDebugFrameCodec 的 / Content-Length 帧边界和 debug-protocol 的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long HandledRequests` | 281 |  |
| `long FailedRequests` | 282 |  |
| `long AcksGenerated` | 283 |  |
| `YamaCameraSyncLink Link` | 284 |  |
| `YamaCameraSyncEndpoint(YamaCameraSyncLink link)` | 286 |  |
| `YamaCameraPose SendPose(YamaDebugFrameChannel channel, YamaCameraPose pose,` | 290 | summary>本地产生姿态并作为 camera_pose 帧发出。</summary> |
| `string Handle(string requestJson)` | 305 | summary>处理一条请求，返回 runtime->editor 的 camera_ack response。</summary> |
| `bool ServeOne(YamaDebugFrameChannel channel)` | 363 | summary>从帧通道收一帧、处理、回一帧；干净 EOF 返回 false。</summary> |

#### `YamaEngine.Editor.CodeOss.YamaEditorCameraAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCameraSync.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 真引用 YamaEngine.Editor.EditorCameraController（第二十八轮）。 / 与 E8 不同：EditorCameraController() 无参构造只 new EditorCamera +

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Attached` | 386 |  |
| `YamaEditorCameraAdapter(EditorCameraController? controller = null)` | 387 |  |
| `void Attach(EditorCameraController? controller)` | 390 |  |
| `YamaCameraPose? Capture()` | 392 |  |
| `bool Apply(YamaCameraPose pose)` | 399 |  |
| `bool Matches(YamaCameraPose pose)` | 417 | summary>Capture 出来的姿态与给定姿态内容逐位一致（忽略 revision / origin）。</summary> |

### 源文件 `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs`

该文件 90 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`, `YamaEngine.Reality`

#### `YamaEngine.Editor.CodeOss.YamaCodeOssBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 Yama ↔ Code - OSS 统一门面：干净 MIT 配置 + 扩展清单 + LSP/DAP 客户端 / + 命令路由。不执行外部进程（命令只返回可执行的结构化意图，由宿主调用）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaCodeOssProduct Product` | 14 |  |
| `string ManifestJson` | 15 |  |
| `YamaLanguageProfile Profile` | 16 |  |
| `YamaLspClient Lsp` | 17 |  |
| `YamaDapClient Dap` | 18 |  |
| `List<string> Diagnostics` | 19 |  |
| `YamaCodeOssBridge(string productJson, string version)` | 21 |  |
| `bool IsCleanMitBuild` | 31 |  |
| `(bool Handled, string Intent, string Payload) Dispatch(string command)` | 35 | summary>命令路由：返回 (handled, intent, payload)。逐位确定。</summary> |
| `int InitializeFrame(string rootUri)` | 87 | summary>构造 initialize 请求并返回帧字节数（供宿主接线前自检）。</summary> |

### 源文件 `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs`

该文件 140 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`, `YamaEngine.Reality`

#### `YamaEngine.Editor.CodeOss.YamaCodeOssProduct`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 Code - OSS 干净 MIT 构建配置解析与校验。 / 只解析本仓库 ide/codeoss/product.json 的字段，不引用任何 VS Code 源码。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NameShort` | 14 |  |
| `string NameLong` | 15 |  |
| `string LicenseName` | 16 |  |
| `string Version` | 17 |  |
| `string Commit` | 18 |  |
| `bool TelemetryEnabled` | 19 |  |
| `string TelemetryEndpoint` | 20 |  |
| `bool HasExtensionsGallery` | 21 |  |
| `string Bridge` | 22 |  |
| `bool HasMinimalSection` | 26 |  |
| `string MinimalProfile` | 27 |  |
| `string MinimalBuildTarget` | 28 |  |
| `bool MinimalCompiledInThisRepo` | 29 |  |
| `bool MinimalNoElectron` | 30 |  |
| `bool MinimalNoNativeModules` | 31 |  |
| `bool MinimalNoMarketplace` | 32 |  |
| `bool MinimalNoTelemetry` | 33 |  |
| `bool MinimalNoBranding` | 34 |  |
| `bool MinimalNoBuiltinExtensionDownload` | 35 |  |
| `bool MinimalNoUpdateService` | 36 |  |
| `bool HasLanguageProfileSection` | 39 |  |
| `string LanguageProfileFile` | 40 |  |
| `string LanguageProfilePrimary` | 41 |  |
| `bool LanguageProfileEnforced` | 42 |  |
| `bool LanguageProfileStrictYamaProject` | 43 |  |
| `static YamaCodeOssProduct FromJson(string json)` | 45 |  |
| `bool IsCleanMitBuild` | 107 | summary>干净 MIT 构建的 6 项硬校验（与 scripts/fetch_codeoss.py 同口径）。</summary> |
| `bool IsMinimalWebBuild` | 119 | summary> |
| `bool IsYamaFirstLanguage` | 133 | summary>YAMA 主语言强制声明（与 language-profile.json 同口径）。</summary> |

### 源文件 `YamaEngine/Editor/CodeOss/YamaDapClient.cs`

该文件 89 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`, `YamaEngine.Reality`

#### `YamaEngine.Editor.CodeOss.YamaDapClient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaDapClient.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 DAP 1.x 客户端（消息层）：断点 / 继续 / 调用栈。 / 与 YamaEngine 的 CodeDebugger 通过此协议对接；此处只负责帧构造与解析，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LastSeq` | 16 |  |
| `string SetBreakpoints(string sourcePath, int[] lines)` | 26 |  |
| `string Continue(int threadId)` | 40 |  |
| `string StackTrace(int threadId)` | 43 |  |
| `string SetExceptionBreakpoints(string[] filters)` | 48 | summary>第十五轮：DAP 异常断点过滤器。</summary> |
| `string Evaluate(int frameId, string expression)` | 62 | summary>第十五轮：DAP 帧内表达式求值。</summary> |
| `static List<(int FrameId, string Name, int Line)> ParseStackTrace(string json)` | 70 | summary>解析 stackTrace 响应，返回 (frameId, name, line) 列表。</summary> |

### 源文件 `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs`

该文件 316 行；下列 3 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`, `YamaEngine.CodeEditing`

#### `YamaEngine.Editor.CodeOss.YamaDebugFrameCodec`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaDebugTransport.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 标准 DAP Content-Length 帧编解码（第二十六轮）。 / 之前 YamaDapClient.cs 只把 request 拼成 JSON 字符串、再解析 stackTrace

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int DefaultMaxFrameBytes = 1 << 20` | 22 |  |
| `const int MaxHeaderBytes = 4096` | 23 |  |
| `static byte[] Encode(string json)` | 25 |  |
| `static string? Decode(Stream input, int maxFrameBytes = DefaultMaxFrameBytes)` | 38 | summary>读一帧；流干净结束（无半帧）返回 null，否则返回 JSON 文本。</summary> |

#### `YamaEngine.Editor.CodeOss.YamaDebugFrameChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaDebugTransport.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 可注入 Stream 的双工帧通道。inbound/outbound 可以是 MemoryStream / （本地回环测试），也可以是 NamedPipeClientStream / NetworkStream

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long FramesSent` | 100 |  |
| `long FramesReceived` | 101 |  |
| `int MaxFrameBytes` | 102 |  |
| `YamaDebugFrameChannel(Stream inbound, Stream outbound,` | 104 |  |
| `void Send(string json)` | 114 |  |
| `string? Receive()` | 123 |  |

#### `YamaEngine.Editor.CodeOss.YamaDebugSessionAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaDebugTransport.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / DAP 消息层 ↔ DebugSession 会话层的适配器（第二十六轮新接线）。 / 消费 YamaDapClient 生成的 request 帧，把命令真的作用到 DebugSession，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LastSeq` | 147 |  |
| `long HandledRequests` | 148 |  |
| `long FailedRequests` | 149 |  |
| `bool LastContinueChangedState` | 150 |  |
| `IReadOnlyList<string> LastExceptionFilters` | 151 |  |
| `DebugSession Session` | 152 |  |
| `YamaDebugSessionAdapter(DebugSession session)` | 154 |  |
| `string Handle(string requestJson)` | 159 |  |

### 源文件 `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs`

该文件 88 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`, `YamaEngine.Reality`

#### `YamaEngine.Editor.CodeOss.YamaExtensionManifest`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 Code - OSS 扩展清单生成（VS Code extension package.json 的 contributes 面）。 / 不引用任何扩展 SDK；产出纯 JSON，供 workbench 加载。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string[] Commands = new string[]` | 14 |  |
| `static readonly string[] ForbiddenBuiltinLanguages = new string[]` | 24 | summary>不得内置的语言模块 id（可插拔模块默认不安装）。</summary> |
| `static string Build(string version)` | 29 |  |
| `static string Build(string version, YamaLanguageProfile profile)` | 32 |  |
| `static bool IsWellFormed(string json)` | 59 |  |

### 源文件 `YamaEngine/Editor/CodeOss/YamaHostSession.cs`

该文件 270 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text.Json`

#### `YamaEngine.Editor.CodeOss.YamaHostSessionPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaHostSession.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>宿主会话状态（第二十九轮）。7 个状态，转移表确定性、不查时钟。</summary>

#### `YamaEngine.Editor.CodeOss.YamaHostStreams`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaHostSession.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>一对双工流：宿主读 inbound、写 outbound。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaHostStreams(Stream inbound, Stream outbound)` | 20 |  |
| `YamaDebugFrameChannel CreateHostChannel()` | 29 | summary>宿主侧通道：读运行时来的帧、写发给运行时的帧。</summary> |
| `YamaDebugFrameChannel CreatePeerChannel()` | 32 | summary>对端（运行时/测试注入）通道：读宿主写的、写宿主读的。</summary> |

#### `YamaEngine.Editor.CodeOss.IYamaHostTransportFactory`

- 类别：`public interface`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaHostSession.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 可注入传输工厂（第二十九轮）。CI 注入内存 Stream 假实现， / 真机注入 Process.Start + NamedPipeClientStream 的真实现。

#### `YamaEngine.Editor.CodeOss.YamaMemoryTransportFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaHostSession.cs:49`
- 继承/泛型尾缀：`: IYamaHostTransportFactory`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>内存双工工厂：每个 endpointId 一对 MemoryStream，零进程、零管道。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Kind` | 53 |  |
| `bool LaunchesRealProcess` | 54 |  |
| `int Connections` | 55 |  |
| `IReadOnlyCollection<string> EndpointIds` | 56 |  |
| `YamaHostStreams Connect(string endpointId)` | 58 |  |

#### `YamaEngine.Editor.CodeOss.YamaHostSessionSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaHostSession.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>可回放的会话状态（只覆盖编排层自身，不谎报端点内部计数已回放）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Phase` | 74 |  |
| `string TransportKind` | 75 |  |
| `bool RealProcessLaunched` | 76 |  |
| `long HandledDap` | 77 |  |
| `long HandledInspector` | 78 |  |
| `long HandledCamera` | 79 |  |
| `long FailedTransitions` | 80 |  |
| `long SkippedTicksWhilePaused` | 81 |  |
| `string LastError` | 82 |  |
| `string ToJson()` | 84 |  |
| `static YamaHostSessionSnapshot FromJson(string json)` | 85 |  |

#### `YamaEngine.Editor.CodeOss.YamaHostSessionCoordinator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaHostSession.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 单一宿主会话编排器（第二十九轮）。把第二十六轮 DAP 适配器、 / 第二十七轮 E8 远程检查器、第二十八轮 E7 相机同步三个独立端点，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string EndpointDap = "dap"` | 110 |  |
| `const string EndpointInspector = "inspector"` | 111 |  |
| `const string EndpointCamera = "camera"` | 112 |  |
| `YamaHostSessionCoordinator(IYamaHostTransportFactory factory)` | 120 |  |
| `YamaHostSessionPhase Phase` | 123 |  |
| `string TransportKind` | 124 |  |
| `bool RealProcessLaunched` | 125 |  |
| `long HandledDap` | 126 |  |
| `long HandledInspector` | 127 |  |
| `long HandledCamera` | 128 |  |
| `long FailedTransitions` | 129 |  |
| `long SkippedTicksWhilePaused` | 130 |  |
| `string LastError` | 131 |  |
| `bool IsConnected` | 132 |  |
| `YamaDebugSessionAdapter? DapAdapter` | 134 |  |
| `YamaRemoteInspectorServer? InspectorServer` | 135 |  |
| `YamaCameraSyncEndpoint? CameraEndpoint` | 136 |  |
| `YamaDebugFrameChannel? PeerChannel(string endpointId)` | 139 | summary>对端注入通道：测试/运行时侧用它往宿主发帧。</summary> |
| `bool Start()` | 184 | summary>启动会话：建三条通道 + 三个端点实例，走 Launching→Connecting→Running。</summary> |
| `bool Pause()` | 208 |  |
| `bool Resume()` | 209 |  |
| `bool Stop()` | 211 |  |
| `bool Reset()` | 217 |  |
| `int Tick()` | 220 | summary>一次宿主帧：按 DAP → Inspector → Camera 优先级各取一帧，返回处理总数。</summary> |
| `YamaHostSessionSnapshot SnapshotState()` | 250 |  |
| `void RestoreState(YamaHostSessionSnapshot s)` | 259 |  |

### 源文件 `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs`

该文件 86 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`, `YamaEngine.Reality`

#### `YamaEngine.Editor.CodeOss.YamaJsonRpcFraming`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 LSP / DAP 的 Content-Length 帧编解码（协议规范：LSP 3.17 base protocol）。 / 纯字节/字符串变换，不依赖任何第三方库、不启动进程。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string HeaderName = "Content-Length"` | 14 |  |
| `static byte[] Encode(string jsonPayload)` | 16 |  |
| `static bool TryDecode(byte[] frame, out string jsonPayload)` | 29 | summary>从一帧字节里解析出 JSON 载荷；头部非法返回 false。</summary> |
| `static string JsonRpc(string method, int id, string paramsJson)` | 60 |  |
| `static string Quote(string s)` | 69 |  |

### 源文件 `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs`

该文件 157 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Editor.CodeOss.YamaLanguageProfile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 YAMA 语言面契约：主语言强制 + 系统级保留语言 + 可插拔语言模块。 / 不引用任何 VS Code 源码，不裁剪上游二进制；只定义本仓库声明的能力面。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Schema` | 14 |  |
| `string PrimaryId` | 15 |  |
| `bool PrimaryEnforced` | 16 |  |
| `string[] PrimaryExtensions` | 17 |  |
| `string ProjectContract` | 18 |  |
| `bool StrictYamaProject` | 19 |  |
| `List<string> RequiredSystemIds` | 20 |  |
| `List<string> OptionalIds` | 21 |  |
| `List<string> InstalledOptionalIds` | 22 |  |
| `List<string> ForbiddenDefaults` | 23 |  |
| `bool HasScriptBindingSection` | 26 |  |
| `string ScriptBindingSchema` | 27 |  |
| `string ScriptBindingAbi` | 28 |  |
| `bool VmImplemented` | 29 |  |
| `static YamaLanguageProfile FromJson(string json)` | 31 |  |
| `static YamaLanguageProfile BuiltIn` | 82 | summary>内嵌最小契约：Build() 不读磁盘也可生成扩展清单。</summary> |
| `bool IsYamaFirst` | 116 | summary>YAMA 优先：主语言强制 + .yama 绑定 + 严格项目门禁 + 可选模块零内置。</summary> |
| `bool HasHonestDeclaredScriptBinding` | 126 | summary>行为层声明必须是「声明式绑定 / 未实现 VM」，不得谎报。</summary> |
| `bool IsBuiltIn(string id)` | 131 |  |
| `string ManifestLanguagesJson()` | 135 | summary>生成 contributes.languages：只含主语言 + 系统级保留语言。</summary> |

### 源文件 `YamaEngine/Editor/CodeOss/YamaLspClient.cs`

该文件 93 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Text`, `System.Text.Json`, `YamaEngine.Reality`

#### `YamaEngine.Editor.CodeOss.YamaLspClient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaLspClient.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 自研 LSP 3.17 客户端（消息层）。构造 initialize / didOpen / shutdown 请求， / 解析响应。传输层由调用方接入 stdio；此处不启动进程、不引用第三方 SDK。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LastId` | 15 |  |
| `string Initialize(string rootUri)` | 17 |  |
| `string DidOpen(string uri, string languageId, int version, string text)` | 27 |  |
| `string Shutdown()` | 36 |  |
| `string DidChange(string uri, int version, string text)` | 43 | summary>第十五轮：LSP textDocument/didChange（全量同步）。</summary> |
| `string Completion(string uri, int line, int character)` | 53 | summary>第十五轮：LSP completion 请求（补全位置）。</summary> |
| `string Definition(string uri, int line, int character)` | 64 | summary>第十五轮：LSP definition 请求（符号跳转）。</summary> |
| `byte[] FrameInitialize(string rootUri)` | 73 |  |
| `static bool TryParseResponse(string json, out int id,` | 77 | summary>解析 JSON-RPC 响应：返回 (id, hasError, resultJson)。</summary> |

### 源文件 `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs`

该文件 387 行；下列 6 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Pipes`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Editor.CodeOss.YamaInspectorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 远程检查器节点（第二十七轮，E8）。 / 运行时进程里一个可检查对象的属性快照；所有值都是字符串，避免跨进程序列化

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeId` | 19 |  |
| `string Name` | 20 |  |
| `string TypeName` | 21 |  |
| `Dictionary<string, string> Properties` | 22 |  |

#### `YamaEngine.Editor.CodeOss.YamaInspectorStore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 运行时属性注册表。Godot 3.5「远程检查器」的硬语义是**改动不持久化**： / 这里 PersistedWrites 恒为 0，没有任何 File/序列化落盘调用；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeCount` | 34 |  |
| `long WriteCount` | 35 |  |
| `long PersistedWrites` | 36 |  |
| `IEnumerable<string> NodeIds` | 37 |  |
| `bool Register(string nodeId, string name, string typeName,` | 39 |  |
| `YamaInspectorNode? Find(string nodeId)` | 53 |  |
| `bool SetProperty(string nodeId, string name, string value)` | 57 |  |
| `IReadOnlyDictionary<string, string> Snapshot(string nodeId)` | 66 |  |
| `bool Remove(string nodeId)` | 73 |  |
| `void Clear()` | 76 |  |

#### `YamaEngine.Editor.CodeOss.YamaRemoteInspectorServer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 远程检查器消息服务端（第二十七轮）。 / schemas/debug-protocol.schema.json 的 type 枚举里早就有

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long HandledRequests` | 98 |  |
| `long FailedRequests` | 99 |  |
| `bool IsPaused` | 100 |  |
| `IReadOnlyList<string> Watches` | 101 |  |
| `IReadOnlyDictionary<string, string> Locals` | 102 |  |
| `YamaInspectorStore Store` | 103 |  |
| `YamaRemoteInspectorServer(YamaInspectorStore store)` | 105 |  |
| `void SetLocal(string name, string value)` | 109 | summary>宿主注入运行时局部变量快照，供 get_locals 返回。</summary> |
| `string Dispatch(string requestJson)` | 116 | summary>处理一条 editor->runtime 消息，返回 runtime->editor response。</summary> |
| `bool ServeOne(YamaDebugFrameChannel channel)` | 163 | summary>从帧通道收一帧、分派、回一帧；干净 EOF 返回 false。</summary> |
| `int ServeUntilClosed(YamaDebugFrameChannel channel, CancellationToken ct = default)` | 173 | summary>持续服务直到流干净结束或被取消，返回已服务的帧数。</summary> |

#### `YamaEngine.Editor.CodeOss.YamaEditorEngineInspectorAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs:267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 把 EditorEngineBridge 的公开只读状态映射成远程检查器节点（第二十七轮）。 / 这是 E8「编辑器↔运行时」的接线点：**真引用 EditorEngineBridge 的公开

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool BridgeAttached` | 272 |  |
| `YamaInspectorStore Store` | 273 |  |
| `YamaEditorEngineInspectorAdapter(YamaInspectorStore store)` | 275 |  |
| `void Attach(EditorEngineBridge? bridge)` | 278 |  |
| `void Refresh()` | 309 | summary>宿主在 Tick 后调用，重新同步公开状态（仍是内存快照，不落盘）。</summary> |

#### `YamaEngine.Editor.CodeOss.YamaNamedPipeDebugHost`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary> / 命名管道宿主（第二十七轮）。**真实使用 System.IO.Pipes**： / NamedPipeServerStream 起监听、WaitForConnectionAsync 等连接、把接到的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string DefaultPipeName = "yama-remote-inspector"` | 335 |  |
| `int ListenersCreated` | 337 |  |
| `int ClientsCreated` | 338 |  |
| `string ServerStreamTypeName` | 339 |  |
| `string ClientStreamTypeName` | 340 |  |
| `NamedPipeServerStream CreateServerStream(string pipeName)` | 342 |  |
| `NamedPipeClientStream CreateClientStream(string pipeName)` | 352 |  |
| `async Task<int> RunAsync(string pipeName, YamaRemoteInspectorServer server,` | 363 | summary>起监听 → 等连接 → 跑帧循环，返回服务过的帧数。宿主注入 ct 控制生命周期。</summary> |

#### `YamaEngine.Editor.CodeOss.YamaRemoteInspectorClient`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs:375`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.CodeOss`
- 源码注释摘要：summary>编辑器侧连接助手：连上之后把流交给 YamaDebugFrameChannel 即可发消息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NamedPipeClientStream Connect(string pipeName, int timeoutMs,` | 377 |  |

### 源文件 `YamaEngine/Editor/EditorAudioBridge.cs`

该文件 341 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Audio`

#### `YamaEngine.Editor.AudioSourceGizmoInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorAudioBridge.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 音频源 Gizmo 可视化所需的数据。由编辑器读取以在场景视图中绘制音源图标和衰减球。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 33 | summary>音源世界位置。</summary> |
| `float MinDistance` | 36 | summary>最小衰减距离。</summary> |
| `float MaxDistance` | 39 | summary>最大衰减距离。</summary> |
| `float CurrentVolume` | 42 | summary>当前音量（0-1）。</summary> |
| `bool IsPlaying` | 45 | summary>是否正在播放。</summary> |
| `string Name` | 48 | summary>音源名称/标签。</summary> |
| `bool IsLooping` | 51 | summary>是否循环。</summary> |
| `bool Is3D` | 54 | summary>是否 3D 空间化。</summary> |

#### `YamaEngine.Editor.EditorAudioBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorAudioBridge.cs:65`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器音频桥接。为编辑器 UI 提供对 <see cref="AdvancedAudioEngine"/> 的受控访问， / 同时管理编辑器自身的音频预览功能（与 PlayMode 音频隔离）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<float>? OnMasterVolumeChanged` | 80 | summary>音量变化事件。</summary> |
| `event Action<bool>? OnMuteChanged` | 83 | summary>静音状态变化事件。</summary> |
| `AdvancedAudioEngine AudioEngine` | 88 | summary>底层音频引擎。</summary> |
| `float MasterVolume` | 91 | summary>主音量（0-1）。影响编辑器预览和 PlayMode 音频。</summary> |
| `bool IsMuted` | 105 | summary>是否静音。</summary> |
| `EditorAudioBridge(AdvancedAudioEngine audioEngine)` | 121 |  |
| `void Dispose()` | 126 |  |
| `Guid? PlayPreview(string clipName, float volume = 1f)` | 139 | summary> |
| `Guid? PlayPreview3D(string clipName, Vector3 position, float volume = 1f)` | 154 | summary> |
| `void StopPreview(Guid instanceId)` | 167 | summary>停止指定预览实例。</summary> |
| `void StopAllPreviews()` | 174 | summary>停止所有编辑器预览音效。</summary> |
| `void PauseAll()` | 192 | summary>暂停所有音频（包括 PlayMode 和预览）。</summary> |
| `void ResumeAll()` | 198 | summary>恢复所有音频。</summary> |
| `void StopAll()` | 204 | summary>停止所有音频（包括 PlayMode 和预览）。</summary> |
| `AudioBackendType? CurrentBackendType` | 215 | summary>当前激活的后端类型（无后端时为 null）。</summary> |
| `bool IsBackendInitialized` | 218 | summary>后端是否已成功初始化。</summary> |
| `static IReadOnlyList<AudioBackendType> AvailableBackends` | 221 | summary>所有可选后端（供编辑器 UI 下拉选择）。</summary> |
| `bool InitializeBackend(AudioBackendType backendType)` | 232 | summary>选择并初始化指定音频后端。返回是否成功。</summary> |
| `static string GetBackendDisplayName(AudioBackendType type)` | 238 | summary>后端显示名称（供 UI）。</summary> |
| `AudioDebugStats GetStats()` | 258 | summary> |
| `List<AudioSourceGizmoInfo> GetActiveSourceGizmos()` | 274 | summary> |
| `void SetSoundClassVolume(string soundClassName, float volume)` | 299 | summary>设置指定 SoundClass 的音量。</summary> |
| `float GetSoundClassVolume(string soundClassName)` | 305 | summary>获取指定 SoundClass 的音量。</summary> |
| `void MuteSoundClass(string soundClassName, bool muted)` | 312 | summary>静音指定 SoundClass。</summary> |

#### `YamaEngine.Editor.AudioDebugStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorAudioBridge.cs:324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>音频引擎调试统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveInstanceCount` | 327 | summary>活跃播放实例数。</summary> |
| `int TotalClipCount` | 330 | summary>已注册音频剪辑总数。</summary> |
| `float MasterPeakLevel` | 333 | summary>主总线峰值电平（dB）。</summary> |
| `float MasterVolume` | 336 | summary>当前主音量。</summary> |
| `bool IsMuted` | 339 | summary>是否静音。</summary> |

### 源文件 `YamaEngine/Editor/EditorCameraController.cs`

该文件 994 行；下列 4 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Editor.CameraMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorCameraController.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器相机控制模式。 / /summary>

#### `YamaEngine.Editor.EditorCamera`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCameraController.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器相机核心数据。 / 封装位置、朝向、欧拉角、投影参数, 是 EditorCameraController 的数据载体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position = new Vector3(0.0f, 5.0f, 10.0f)` | 64 | summary>相机世界位置。</summary> |
| `Vector3 Forward = new Vector3(0.0f, -0.45f, -0.89f)` | 67 | summary>相机前向向量 (看向的方向, 单位向量)。</summary> |
| `Vector3 Up = Vector3.UnitY` | 70 | summary>相机上向量 (单位向量)。</summary> |
| `Vector3 Right = Vector3.UnitX` | 73 | summary>相机右向量 (单位向量)。</summary> |
| `float Yaw = -0.45f` | 78 | summary>偏航角 Yaw (绕 Y 轴旋转, 弧度)。</summary> |
| `float Pitch = -0.45f` | 81 | summary>俯仰角 Pitch (绕 X 轴旋转, 弧度)。</summary> |
| `float Roll = 0.0f` | 84 | summary>翻滚角 Roll (绕 Z 轴旋转, 弧度, 编辑器通常为 0)。</summary> |
| `float FieldOfView = 60.0f` | 89 | summary>视场角 (度, 默认 60)。</summary> |
| `float NearClip = 0.1f` | 92 | summary>近裁剪面 (默认 0.1)。</summary> |
| `float FarClip = 10000.0f` | 95 | summary>远裁剪面 (默认 10000)。</summary> |
| `float OrthographicWidth = 20.0f` | 98 | summary>正交模式宽度 (仅 IsOrthographic=true 时生效)。</summary> |
| `bool IsOrthographic = false` | 101 | summary>是否为正交投影。</summary> |
| `float MoveSpeed = 10.0f` | 106 | summary>移动速度 (单位/秒, 默认 10)。</summary> |
| `float RotateSpeed = 2.0f` | 109 | summary>旋转灵敏度 (默认 2)。</summary> |
| `float ZoomSpeed = 5.0f` | 112 | summary>缩放灵敏度 (默认 5)。</summary> |
| `float SmoothFactor = 8.0f` | 115 | summary>平滑因子 (指数衰减系数, 默认 8, 越大越灵敏)。</summary> |
| `Vector3 OrbitTarget = Vector3.Zero` | 120 | summary>轨道中心点 (Orbit 模式下相机围绕此点旋转)。</summary> |
| `float OrbitDistance = 12.0f` | 123 | summary>到 OrbitTarget 的距离 (默认 5)。</summary> |
| `float Aspect = 1.777f; // 16:9` | 128 | summary>视口宽高比 (由控制器在 Resize 时更新)。</summary> |
| `void RecalculateVectors()` | 133 | summary>根据当前欧拉角重新计算 Forward / Right / Up。</summary> |
| `void ExtractEulerAnglesFromForward()` | 164 | summary>从 Forward 向量提取 Yaw 和 Pitch (重写欧拉角)。</summary> |
| `void ExtractForwardFromEuler()` | 176 | summary>从欧拉角提取 Forward 向量 (不改变 Position)。</summary> |

#### `YamaEngine.Editor.EditorCameraController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCameraController.cs:199`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：49
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器相机控制器: 接收编辑器 UI 的鼠标/键盘事件, / 驱动 EditorCamera 的位置/旋转/投影更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorCamera Camera` | 232 | summary>公开相机数据引用。</summary> |
| `Vector3 Position` | 236 |  |
| `float FieldOfView` | 237 |  |
| `float NearClip` | 238 |  |
| `float FarClip` | 239 |  |
| `float MoveSpeed` | 240 |  |
| `float RotateSpeed` | 241 |  |
| `float ZoomSpeed` | 242 |  |
| `float Aspect` | 243 |  |
| `CameraMode Mode` | 259 | summary>当前控制模式。</summary> |
| `EditorCameraController()` | 292 | summary>创建编辑器相机控制器, 使用默认参数。</summary> |
| `EditorCameraController(EditorCamera camera)` | 309 | summary>创建编辑器相机控制器, 使用指定相机实例。</summary> |
| `void OrbitRotate(float deltaX, float deltaY)` | 334 | summary> |
| `void Pan(float deltaX, float deltaY)` | 354 | summary> |
| `void Zoom(float delta)` | 380 | summary> |
| `void FlyForward(float amount)` | 410 | summary> |
| `void FlyStrafe(float amount)` | 420 | summary> |
| `void FlyVertical(float amount)` | 430 | summary> |
| `void FocusOn(Vector3 target)` | 441 | summary> |
| `void FocusOnBounds(Vector3 center, float size)` | 468 | summary> |
| `void LookAt(Vector3 target)` | 488 | summary> |
| `void SetViewTop()` | 511 | summary>切换到顶视图 (Y 轴向下看)。</summary> |
| `void SetViewBottom()` | 519 | summary>切换到底视图 (Y 轴向上看)。</summary> |
| `void SetViewFront()` | 527 | summary>切换到前视图 (Z 轴负方向看, 即 -Z)。</summary> |
| `void SetViewBack()` | 535 | summary>切换到后视图 (Z 轴正方向看, 即 +Z)。</summary> |
| `void SetViewLeft()` | 543 | summary>切换到左视图 (X 轴正方向看)。</summary> |
| `void SetViewRight()` | 551 | summary>切换到右视图 (X 轴负方向看)。</summary> |
| `void SetViewPerspective()` | 559 | summary>切换到透视自由视角 (倾斜 30 度角)。</summary> |
| `Matrix4x4 ViewMatrix` | 574 | summary> |
| `Matrix4x4 ProjectionMatrix` | 589 | summary> |
| `Matrix4x4 ViewProjectionMatrix` | 616 | summary>View * Projection 组合矩阵。</summary> |
| `Matrix4x4 InverseProjectionMatrix` | 619 | summary>投影矩阵的逆矩阵。</summary> |
| `Matrix4x4 InverseViewMatrix` | 631 | summary>视图矩阵的逆矩阵 (相机世界矩阵)。</summary> |
| `Vector3 WorldToNDC(Vector3 worldPos)` | 651 | summary> |
| `(Vector3 Origin, Vector3 Direction) ScreenToWorldRay(` | 666 | summary> |
| `(Vector3 Origin, Vector3 Direction) ScreenToWorldRay(` | 696 | summary> |
| `void Resize(int width, int height)` | 707 | summary> |
| `void Update(float deltaTime)` | 722 | summary> |
| `void SetPositionImmediate(Vector3 position)` | 812 | summary>立即设置位置 (无平滑)。</summary> |
| `void SetEulerImmediate(float yaw, float pitch, float roll)` | 819 | summary>立即设置欧拉角 (无平滑)。</summary> |
| `void SetOrbitTargetImmediate(Vector3 target)` | 831 | summary>立即设置轨道目标 (无平滑)。</summary> |
| `void SetOrbitDistanceImmediate(float distance)` | 838 | summary>立即设置轨道距离 (无平滑)。</summary> |
| `void SetFieldOfViewImmediate(float fovDegrees)` | 845 | summary>立即设置 FOV (无平滑)。</summary> |
| `void SetOrthographicImmediate(bool orthographic)` | 852 | summary>立即设置正交模式 (无平滑)。</summary> |
| `void Reset()` | 890 | summary> |
| `float GetCurrentSpeed()` | 913 | summary> |
| `EditorCameraSnapshot CreateSnapshot()` | 922 | summary> |
| `void RestoreSnapshot(EditorCameraSnapshot snapshot)` | 944 | summary> |
| `void Dispose()` | 964 |  |

#### `YamaEngine.Editor.EditorCameraSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCameraController.cs:979`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 981 |  |
| `float Yaw` | 982 |  |
| `float Pitch` | 983 |  |
| `float Roll` | 984 |  |
| `float FieldOfView` | 985 |  |
| `float NearClip` | 986 |  |
| `float FarClip` | 987 |  |
| `bool IsOrthographic` | 988 |  |
| `float OrthographicWidth` | 989 |  |
| `Vector3 OrbitTarget` | 990 |  |
| `float OrbitDistance` | 991 |  |
| `CameraMode Mode` | 992 |  |

### 源文件 `YamaEngine/Editor/EditorCommands.cs`

该文件 435 行；下列 9 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Assets`

#### `YamaEngine.Editor.EditorCommandStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool CanUndo` | 12 |  |
| `bool CanRedo` | 13 |  |
| `int UndoCount` | 14 |  |
| `int RedoCount` | 15 |  |
| `string UndoDescription` | 16 |  |
| `string RedoDescription` | 17 |  |
| `void Execute(IEditorCommand command)` | 19 |  |
| `bool Undo()` | 27 |  |
| `bool Redo()` | 36 |  |
| `void Clear()` | 45 |  |

#### `YamaEngine.Editor.CreateObjectCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:52`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 60 |  |
| `CreateObjectCommand(AssetDatabase assets, string name, string meshAssetPath, Vector3 position)` | 62 |  |
| `void Execute()` | 70 |  |
| `void Undo()` | 84 |  |
| `string Name` | 92 |  |
| `bool CanMergeWith(IEditorCommand next)` | 93 |  |
| `void Execute(EditorWorkspace workspace)` | 94 |  |
| `void Undo(EditorWorkspace workspace)` | 95 |  |

#### `YamaEngine.Editor.DeleteObjectCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:98`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 103 |  |
| `DeleteObjectCommand(AssetDatabase assets, SceneObject target)` | 105 |  |
| `void Execute()` | 111 |  |
| `void Undo()` | 116 |  |
| `string Name` | 124 |  |
| `bool CanMergeWith(IEditorCommand next)` | 125 |  |
| `void Execute(EditorWorkspace workspace)` | 126 |  |
| `void Undo(EditorWorkspace workspace)` | 127 |  |

#### `YamaEngine.Editor.MoveObjectCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:130`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 136 |  |
| `MoveObjectCommand(SceneObject target, Vector3 after)` | 138 |  |
| `void Execute()` | 145 |  |
| `void Undo()` | 151 |  |
| `string Name` | 157 |  |
| `bool CanMergeWith(IEditorCommand next)` | 158 |  |
| `void Execute(EditorWorkspace workspace)` | 159 |  |
| `void Undo(EditorWorkspace workspace)` | 160 |  |

#### `YamaEngine.Editor.SetObjectPropertyCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:163`
- 继承/泛型尾缀：`<T> : IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 172 |  |
| `SetObjectPropertyCommand(` | 174 |  |
| `void Execute()` | 189 |  |
| `void Undo()` | 194 |  |
| `string Name` | 199 |  |
| `bool CanMergeWith(IEditorCommand next)` | 200 |  |
| `void Execute(EditorWorkspace workspace)` | 201 |  |
| `void Undo(EditorWorkspace workspace)` | 202 |  |

#### `YamaEngine.Editor.RotateObjectCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:206`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>旋转对象命令: 记录旋转前后的四元数, 支持撤销/重做。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 212 |  |
| `RotateObjectCommand(SceneObject target, Quaternion after)` | 214 |  |
| `void Execute()` | 221 |  |
| `void Undo()` | 227 |  |
| `string Name` | 233 |  |
| `bool CanMergeWith(IEditorCommand next)` | 234 |  |
| `void Execute(EditorWorkspace workspace)` | 235 |  |
| `void Undo(EditorWorkspace workspace)` | 236 |  |

#### `YamaEngine.Editor.ScaleObjectCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:240`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>缩放对象命令: 记录缩放前后的向量, 支持撤销/重做。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 246 |  |
| `ScaleObjectCommand(SceneObject target, Vector3 after)` | 248 |  |
| `void Execute()` | 255 |  |
| `void Undo()` | 261 |  |
| `string Name` | 267 |  |
| `bool CanMergeWith(IEditorCommand next)` | 268 |  |
| `void Execute(EditorWorkspace workspace)` | 269 |  |
| `void Undo(EditorWorkspace workspace)` | 270 |  |

#### `YamaEngine.Editor.DuplicateObjectCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:274`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>复制对象命令: 深拷贝一个场景对象, 撤销时移除复制的对象。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 281 |  |
| `DuplicateObjectCommand(AssetDatabase assets, SceneObject source, Vector3 offset = default)` | 283 |  |
| `void Execute()` | 290 |  |
| `void Undo()` | 307 |  |
| `string Name` | 344 |  |
| `bool CanMergeWith(IEditorCommand next)` | 345 |  |
| `void Execute(EditorWorkspace workspace)` | 346 |  |
| `void Undo(EditorWorkspace workspace)` | 347 |  |

#### `YamaEngine.Editor.BatchTransformCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorCommands.cs:351`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>批量变换命令: 对多个对象执行移动/旋转/缩放, 作为一个原子操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 362 |  |
| `BatchTransformCommand(` | 364 |  |
| `void Execute()` | 401 |  |
| `void Undo()` | 416 |  |
| `string Name` | 430 |  |
| `bool CanMergeWith(IEditorCommand next)` | 431 |  |
| `void Execute(EditorWorkspace workspace)` | 432 |  |
| `void Undo(EditorWorkspace workspace)` | 433 |  |

### 源文件 `YamaEngine/Editor/EditorEngineBridge.cs`

该文件 1412 行；下列 3 个类型声明。
文件级 using（16）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Numerics`, `System.Threading.Tasks`, `YamaEngine.Assets`, `YamaEngine.Assets.Importers`, `YamaEngine.Audio`, `YamaEngine.ECS`, `YamaEngine.Input`, `YamaEngine.Modeling`, `YamaEngine.Physics`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Scenes`

#### `YamaEngine.Editor.EditorScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorEngineBridge.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器场景的轻量级信息载体。由 <see cref="EditorEngineBridge.GetCurrentScene"/> 返回, / 供编辑器 UI 层使用, 避免引擎层反向依赖 YamaEditor.EngineScene。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 54 | summary>场景名称。</summary> |
| `bool IsActive` | 57 | summary>是否处于活动状态。</summary> |
| `int ObjectCount` | 60 | summary>场景中的对象数量。</summary> |
| `string FilePath` | 63 | summary>当前场景文件的磁盘路径 (空表示未保存)。</summary> |
| `override string ToString()` | 65 |  |

#### `YamaEngine.Editor.TextureHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Editor/EditorEngineBridge.cs:76`
- 继承/泛型尾缀：`: IEquatable<TextureHandle>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 纹理资源的弱句柄, 由 <see cref="EditorEngineBridge.ImportTexture"/> 返回。 / 内部持有资产的 <see cref="Guid"/> 和可选的 RHI 纹理引用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Guid AssetGuid` | 79 | summary>资产 GUID。</summary> |
| `readonly string AssetPath` | 82 | summary>资产元数据路径 (相对项目根)。</summary> |
| `bool IsValid` | 85 | summary>是否有效。</summary> |
| `TextureHandle(Guid guid, string assetPath)` | 87 |  |
| `bool Equals(TextureHandle other)` | 93 |  |
| `override bool Equals(object? obj)` | 94 |  |
| `override int GetHashCode()` | 95 |  |
| `static bool operator ==(TextureHandle a, TextureHandle b)` | 96 |  |
| `static bool operator !=(TextureHandle a, TextureHandle b)` | 97 |  |
| `override string ToString()` | 99 |  |

#### `YamaEngine.Editor.EditorEngineBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorEngineBridge.cs:110`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：59
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器-引擎桥接层。连接 WinUI 编辑器和引擎核心, 提供编辑器所需的所有引擎操作接口。 / 此类是编辑器访问引擎的唯一入口, 封装了 ECS / Physics / Assets / Selection / RHI 等子系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityComponentSystem ECS` | 115 | summary>ECS 实体组件系统 (运行时实体管理)。</summary> |
| `IPhysicsWorld? Physics` | 118 | summary>物理世界 (IPhysicsWorld 实现, 使用 PhysicsWorldReal)。</summary> |
| `AssetDatabase Assets` | 121 | summary>资产数据库 (资产索引 + 场景对象管理)。</summary> |
| `SelectionSystem Selection` | 124 | summary>编辑器选择系统 (管理当前选中的对象)。</summary> |
| `PieStateMachine PIE` | 127 | summary>PIE (Play-In-Editor) 状态机。</summary> |
| `LayerSystem Layers` | 130 | summary>层系统 (管理编辑器层定义)。</summary> |
| `InputSystem Input` | 133 | summary>输入系统。</summary> |
| `AdvancedAudioEngine? Audio` | 136 | summary>音频引擎 (可能为 null)。</summary> |
| `RHIDevice? RhiDevice` | 141 | summary>RHI 设备 (可能为 null, 当 GPU 不可用时)。</summary> |
| `RHISwapChain? ViewportSwapChain` | 144 | summary>编辑器视口的 SwapChain。</summary> |
| `bool IsGpuAvailable` | 147 | summary>是否成功初始化了真实 GPU 设备。</summary> |
| `void RegisterPhysicsRenderTarget(int bodyIndex, string sceneObjectId)` | 192 | summary> |
| `int PhysicsRenderTargetCount` | 200 | summary> |
| `EditorScene CurrentScene` | 205 | summary>当前场景信息。</summary> |
| `int ViewportWidth` | 208 | summary>编辑器视口宽度。</summary> |
| `int ViewportHeight` | 211 | summary>编辑器视口高度。</summary> |
| `EditorCameraController? Camera` | 214 | summary>编辑器相机（可能为 null，当 GPU 不可用时）。</summary> |
| `bool IsDisposed` | 217 | summary>是否已被释放。</summary> |
| `event Action<string>? OnLogMessage` | 220 | summary>日志消息事件 (编辑器可订阅以显示到控制台)。</summary> |
| `EditorEngineBridge(string projectPath)` | 230 | summary> |
| `void Initialize(RHIDevice? device = null)` | 275 | summary> |
| `RHISwapChain? CreateViewportSwapChain(IntPtr hwnd, int width, int height)` | 363 | summary> |
| `void ResizeViewport(int width, int height)` | 475 | summary> |
| `void RenderViewportScene()` | 507 | summary> |
| `EditorScene GetCurrentScene()` | 653 | summary> |
| `void SelectActor(Guid actorId, bool additive = false)` | 666 | summary> |
| `List<Guid> GetSelectedActors()` | 680 | summary> |
| `void ClearSelection()` | 693 | summary> |
| `Guid CreateActor(string name, Vector3 position)` | 709 | summary> |
| `void DeleteActor(Guid actorId)` | 751 | summary> |
| `Guid DuplicateActor(Guid actorId)` | 786 | summary> |
| `void SetActorTransform(Guid actorId, Vector3 pos, Quaternion rot, Vector3 scale)` | 832 | summary> |
| `(Vector3 pos, Quaternion rot, Vector3 scale) GetActorTransform(Guid actorId)` | 864 | summary> |
| `void SaveScene(string path)` | 880 | summary> |
| `void LoadScene(string path)` | 903 | summary> |
| `void CreateNewScene(string name = "Untitled Scene")` | 961 | summary> |
| `void PlayInEditor()` | 989 | summary> |
| `void StopPIE()` | 998 | summary> |
| `void PausePIE()` | 1007 | summary> |
| `Guid ImportModel(string path)` | 1022 | summary> |
| `TextureHandle ImportTexture(string path)` | 1089 | summary> |
| `async Task<bool> ImportModelAsync(string filePath)` | 1121 | summary>导入3D模型文件并在场景中创建渲染对象。</summary> |
| `void ClearImportedModels()` | 1142 | summary>清除场景中所有导入的模型，保留默认测试网格。</summary> |
| `void Tick(float dt)` | 1155 | summary> |
| `SceneObject? FindActor(Guid actorId)` | 1236 | summary> |
| `int GetActorEntityId(Guid actorId)` | 1258 | summary> |
| `List<Guid> GetAllActors()` | 1266 | summary> |
| `List<(Guid id, string name)> GetAllActorNames()` | 1277 | summary> |
| `void ViewportMouseDrag(float deltaX, float deltaY, bool altHeld, bool middleButton)` | 1310 | summary>视口鼠标左键拖拽（轨道旋转或飞行）。</summary> |
| `void ViewportPan(float deltaX, float deltaY)` | 1316 | summary>视口鼠标中键拖拽（平移）。</summary> |
| `void ViewportZoom(float delta)` | 1322 | summary>视口滚轮（缩放）。</summary> |
| `void ViewportFly(float forward, float strafe, float vertical)` | 1328 | summary>视口键盘WASD（飞行移动）。</summary> |
| `void FocusSelection()` | 1337 | summary>聚焦选中物体。</summary> |
| `void SetPostProcessBloom(float intensity)` | 1350 | summary>设置泛光强度。</summary> |
| `void SetPostProcessDOF(float focusDistance)` | 1353 | summary>设置景深对焦距离。</summary> |
| `void TogglePostProcess(PostProcessEffectType effect)` | 1356 | summary>切换指定后处理特效。</summary> |
| `bool IsPostProcessEnabled` | 1359 | summary>后处理是否启用。</summary> |
| `void SetPostProcessEnabled(bool enabled)` | 1362 | summary>设置后处理全局开关。</summary> |
| `void Dispose()` | 1372 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Editor/EditorGizmo.cs`

该文件 422 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Editor.Panels`, `YamaEngine.Input`, `YamaEngine.Rendering`

#### `YamaEngine.Editor.EditorGizmo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorGizmo.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>编辑器 Gizmo 管理器: 封装 GizmoSystem 的编辑器级逻辑。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool PositionSnapEnabled = true` | 37 |  |
| `float PositionSnapSize = 0.25f` | 38 |  |
| `bool RotationSnapEnabled = true` | 39 |  |
| `float RotationSnapDegrees = 15.0f` | 40 |  |
| `bool ScaleSnapEnabled = false` | 41 |  |
| `float ScaleSnapSize = 0.25f` | 42 |  |
| `Vector3 Position` | 53 |  |
| `Quaternion Rotation` | 54 |  |
| `Vector3 Scale` | 55 |  |
| `GizmoMode Mode` | 60 |  |
| `bool UseWorldSpace` | 66 |  |
| `GizmoAxis ActiveAxis` | 72 |  |
| `bool IsDragging` | 73 |  |
| `float ScreenSize` | 74 |  |
| `EditorGizmo(GizmoSystem gizmo, AssetDatabase assets, EditorCommandStack undo)` | 80 |  |
| `void SetMode(GizmoMode mode)` | 90 | summary>设置变换模式并切换 Gizmo。</summary> |
| `void ToggleSpace()` | 96 | summary>切换世界 / 本地坐标系。</summary> |
| `void SyncSnapSettings(SnapSettings snap)` | 102 | summary>从 ToolbarPanel 的 SnapSettings 同步捕捉参数。</summary> |
| `SceneObject Pick(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, uint layerMask = 0)` | 120 | summary>执行射线拾取, 返回最近命中的对象。</summary> |
| `SceneObject PickAndSelect(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize,` | 128 | summary>执行拾取并更新选择系统。</summary> |
| `void PostUpdate(EditorContext ctx, ViewportCamera cam, Vector2 viewportSize)` | 164 | summary> |
| `void ApplyBoxSelect(Vector2 min, Vector2 max, ViewportCamera cam,` | 329 | summary>执行屏幕空间框选。</summary> |
| `BoundingBox ComputeSelectionBounds(List<SceneObject> selection)` | 358 | summary>计算选中对象的合并包围盒 (世界空间)。</summary> |
| `Vector3 GetMultiSelectCenter(List<SceneObject> selection)` | 379 | summary>计算多选 Gizmo 位置 (选中对象包围盒中心)。</summary> |
| `GizmoAxis HitTest(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | 391 | summary>测试鼠标悬停在哪个 Gizmo 轴上 (代理 GizmoSystem.HitTest)。</summary> |
| `Vector3 GetGizmoPosition(List<SceneObject> selection, ViewportCamera cam)` | 397 | summary>获取当前 Gizmo 的世界位置 (代理 GizmoSystem.GetGizmoPosition)。</summary> |
| `bool IsMouseOverGizmo(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | 405 | summary>检查点击是否落在 Gizmo 上 (而非场景对象)。</summary> |
| `void Reset()` | 414 | summary>重置 Gizmo 状态。</summary> |

### 源文件 `YamaEngine/Editor/EditorPlayModeController.cs`

该文件 549 行；下列 4 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.ECS`, `YamaEngine.Runtime.Physics`, `YamaEngine.Scripting`

#### `YamaEngine.Editor.PlayModeState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorPlayModeController.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>编辑器播放模式状态。</summary>

#### `YamaEngine.Editor.EditorStateSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorPlayModeController.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器场景状态快照。在进入 Play 模式前捕获，Stop 时恢复。 / 包含 Transform、脚本字段值等可序列化状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime CaptureTime` | 55 | summary>快照时间戳。</summary> |
| `Dictionary<int, TransformSnapshot> Transforms` | 58 | summary>实体 Transform 状态 [EntityId → (Position, Rotation, Scale)]。</summary> |
| `Dictionary<int, Dictionary<string, Dictionary<string, object?>>> ScriptFields` | 61 | summary>脚本字段值 [EntityId → [ScriptTypeName → [FieldName → Value]]]。</summary> |
| `List<int> SpawnedEntities` | 64 | summary>已销毁的实体 ID 列表（Play 模式中新建但在 Stop 时要删除的）。</summary> |

#### `YamaEngine.Editor.TransformSnapshot`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Editor/EditorPlayModeController.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>单个实体的 Transform 快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Position` | 70 |  |
| `readonly Quaternion Rotation` | 71 |  |
| `readonly Vector3 Scale` | 72 |  |
| `TransformSnapshot(Vector3 position, Quaternion rotation, Vector3 scale)` | 74 |  |

#### `YamaEngine.Editor.EditorPlayModeController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorPlayModeController.cs:90`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器播放模式控制器。管理 Play/Stop/Pause 状态切换，驱动脚本生命周期和物理模拟。 / 这是让编辑器 "F5 Play 按钮" 真正工作的核心类。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, LogLevel>? OnLog` | 108 | summary>控制器日志事件 (消息, 级别)。</summary> |
| `event Action<PlayModeState, PlayModeState>? OnStateChanged` | 111 | summary>状态变化事件 (旧状态, 新状态)。</summary> |
| `event Action? OnHotReloadCompleted` | 114 | summary>热重载完成事件。</summary> |
| `PlayModeState State` | 119 | summary>当前播放模式状态。</summary> |
| `bool IsInPlayMode` | 122 | summary>是否在播放模式（包含暂停）。</summary> |
| `bool IsPlaying` | 125 | summary>是否正在播放（未暂停）。</summary> |
| `bool IsPaused` | 128 | summary>是否暂停。</summary> |
| `float PlayTimeSeconds` | 131 | summary>累计运行时间（秒）。仅在 Playing 状态累加。</summary> |
| `int PlayFrameIndex` | 134 | summary>当前帧号（从 Play 开始计数）。</summary> |
| `float FixedDeltaTime` | 137 | summary>固定时间步长（用于 FixedUpdate）。</summary> |
| `int MaxFixedStepsPerFrame` | 140 | summary>每帧最大固定步数。</summary> |
| `EditorPlayModeController(` | 146 |  |
| `void Dispose()` | 159 |  |
| `void Play()` | 176 | summary> |
| `void Stop()` | 217 | summary> |
| `void Pause()` | 255 | summary>暂停播放。</summary> |
| `void Resume()` | 266 | summary>从暂停恢复。</summary> |
| `void TogglePause()` | 277 | summary>切换 Play/Pause 状态。</summary> |
| `void Tick(float deltaTime)` | 291 | summary> |
| `void RequestHotReload()` | 351 | summary> |
| `event Action<ScriptStateSnapshot>? OnHotReloadRequested` | 364 | summary>热重载请求事件。参数为当前状态快照，订阅者负责编译并调用 CompleteHotReload。</summary> |
| `void CompleteHotReload(ScriptStateSnapshot? previousState = null)` | 369 | summary> |
| `EditorStateSnapshot CaptureStateSnapshot()` | 385 | summary>捕获当前场景状态快照。</summary> |
| `void RestoreStateSnapshot(EditorStateSnapshot snapshot)` | 438 | summary>从快照恢复场景状态。</summary> |
| `int SpawnEntity(string name, Vector3 position, Quaternion? rotation = null, Vector3? scale = null)` | 481 | summary> |
| `void StepSingleFrame(float deltaTime = 1f / 60f)` | 525 | summary> |

### 源文件 `YamaEngine/Editor/EditorSceneController.cs`

该文件 488 行；下列 3 个类型声明。
文件级 using（8）：`System`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine.ECS`, `YamaEngine.Scenes`, `YamaEngine.Scripting`

#### `YamaEngine.Editor.SceneFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorSceneController.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>场景文件格式。</summary>

#### `YamaEngine.Editor.SceneLoadResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorSceneController.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>场景加载结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 50 | summary>是否成功。</summary> |
| `int EntityCount` | 53 | summary>加载的实体数量。</summary> |
| `int ScriptCount` | 56 | summary>加载的脚本数量。</summary> |
| `string[] MissingAssets` | 59 | summary>缺失的资产引用列表。</summary> |
| `string? ErrorMessage` | 62 | summary>错误消息（失败时）。</summary> |

#### `YamaEngine.Editor.EditorSceneController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorSceneController.cs:73`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器场景控制器。提供对 <see cref="SceneManager"/> 的编辑器友好封装， / 支持 JSON/YAML 双格式、场景备份、资产验证和撤销栈集成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, SceneFormat>? OnSceneSaved` | 90 | summary>场景保存成功。</summary> |
| `event Action<string, SceneLoadResult>? OnSceneLoaded` | 93 | summary>场景加载成功。</summary> |
| `event Action<string>? OnSceneNew` | 96 | summary>新建场景。</summary> |
| `event Action<string>? OnError` | 99 | summary>错误事件。</summary> |
| `event Action<bool>? OnDirtyChanged` | 102 | summary>Dirty 状态变化。</summary> |
| `SceneManager SceneManager` | 107 | summary>底层场景管理器。</summary> |
| `string? CurrentScenePath` | 110 | summary>当前场景文件路径（如果已保存/加载过）。</summary> |
| `string CurrentSceneName` | 113 | summary>当前场景名称。</summary> |
| `bool IsDirty` | 116 | summary>场景是否有未保存的更改。</summary> |
| `SceneFormat DefaultFormat` | 128 | summary>默认保存格式。</summary> |
| `string AutoSaveDirectory` | 135 | summary>自动保存目录。</summary> |
| `EditorSceneController(` | 141 |  |
| `void Dispose()` | 151 |  |
| `bool SaveScene(string path)` | 164 | summary> |
| `bool QuickSave()` | 202 | summary> |
| `bool SaveSceneAs(string path, SceneFormat format)` | 215 | summary> |
| `SceneLoadResult LoadScene(string path)` | 229 | summary> |
| `void NewScene(string name = "Untitled")` | 291 | summary> |
| `bool ExportToYaml(string path)` | 344 | summary>将当前场景导出为 YAML 文件。</summary> |
| `bool ImportFromYaml(string path)` | 363 | summary>从 YAML 文件导入场景（不清空当前 ECS，追加模式）。</summary> |
| `string[] ListAutoSaves()` | 392 | summary>列出所有可用的自动保存文件（按时间倒序）。</summary> |
| `SceneLoadResult RecoverLastAutoSave()` | 402 | summary>恢复到最近的自动保存文件。</summary> |
| `void MarkDirty()` | 475 | summary>标记场景为已修改（由编辑器在实体/组件/脚本变更后调用）。</summary> |
| `void ClearDirty()` | 482 | summary>清除 Dirty 标记（谨慎使用）。</summary> |

### 源文件 `YamaEngine/Editor/EditorShortcuts.cs`

该文件 324 行；下列 2 个类型声明。
文件级 using（7）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Input`

#### `YamaEngine.Editor.EditorShortcut`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Editor/EditorShortcuts.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>编辑器快捷键定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly InputKey Key` | 44 |  |
| `readonly bool Ctrl` | 45 |  |
| `readonly bool Shift` | 46 |  |
| `readonly bool Alt` | 47 |  |
| `readonly string Description` | 48 |  |
| `readonly string Category` | 49 |  |
| `readonly Action<EditorContext> Handler` | 50 |  |
| `EditorShortcut(InputKey key, bool ctrl, bool shift, bool alt,` | 52 |  |
| `bool HasModifier` | 65 | summary>是否有修饰键 (Ctrl / Shift / Alt)。</summary> |
| `string DisplayString` | 68 | summary>格式化为可读字符串。</summary> |
| `bool Matches(InputSystem input)` | 81 |  |

#### `YamaEngine.Editor.EditorShortcutManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorShortcuts.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>快捷键管理器: 注册 / 检测 / 查询快捷键。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LastTriggered` | 121 | summary>上次触发的快捷键描述 (供状态栏显示)。</summary> |
| `IReadOnlyList<EditorShortcut> Shortcuts` | 124 | summary>所有已注册的快捷键。</summary> |
| `void Initialize(EditorContext ctx)` | 127 | summary>初始化并注册默认快捷键。</summary> |
| `void Register(InputKey key, bool ctrl, bool shift, bool alt,` | 135 |  |
| `void Register(InputKey key, string description, Action<EditorContext> handler)` | 148 |  |
| `void Register(InputKey key, string description, string category, Action<EditorContext> handler)` | 151 |  |
| `bool Unregister(InputKey key, bool ctrl, bool shift, bool alt)` | 154 |  |
| `void Clear()` | 161 |  |
| `void Update(EditorContext ctx)` | 166 | summary>每帧检测并触发快捷键 (由 MainEditorWindow 调用)。</summary> |
| `void RegisterDefaults(EditorContext ctx)` | 199 | summary>注册引擎默认快捷键集。</summary> |
| `IEnumerable<IGrouping<string, EditorShortcut>> GetByCategory()` | 319 | summary>按类别获取快捷键列表 (供 Help 菜单使用)。</summary> |

### 源文件 `YamaEngine/Editor/EditorUI.cs`

该文件 644 行；下列 16 个类型声明。
文件级 using（11）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.ECS`, `YamaEngine.Input`, `YamaEngine.RHI`

#### `YamaEngine.Editor.EditorThemePreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`

#### `YamaEngine.Editor.EditorTheme`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Dark"` | 41 |  |
| `EditorThemePreset Preset = EditorThemePreset.Dark` | 42 |  |
| `Vector4 Background = new(0.10f, 0.10f, 0.12f, 1.00f)` | 44 |  |
| `Vector4 Panel = new(0.16f, 0.16f, 0.19f, 1.00f)` | 45 |  |
| `Vector4 PanelHover = new(0.22f, 0.22f, 0.26f, 1.00f)` | 46 |  |
| `Vector4 PanelActive = new(0.26f, 0.26f, 0.30f, 1.00f)` | 47 |  |
| `Vector4 Text = new(0.90f, 0.90f, 0.92f, 1.00f)` | 48 |  |
| `Vector4 TextDim = new(0.55f, 0.55f, 0.60f, 1.00f)` | 49 |  |
| `Vector4 Accent = new(0.26f, 0.59f, 0.98f, 1.00f)` | 50 |  |
| `Vector4 AccentHover = new(0.35f, 0.66f, 1.00f, 1.00f)` | 51 |  |
| `Vector4 Border = new(0.25f, 0.25f, 0.28f, 0.60f)` | 52 |  |
| `Vector4 Separator = new(0.20f, 0.20f, 0.23f, 1.00f)` | 53 |  |
| `Vector4 Success = new(0.30f, 0.70f, 0.40f, 1.00f)` | 54 |  |
| `Vector4 Warning = new(0.95f, 0.75f, 0.20f, 1.00f)` | 55 |  |
| `Vector4 Error = new(0.90f, 0.30f, 0.30f, 1.00f)` | 56 |  |
| `void ApplyPreset(EditorThemePreset preset)` | 58 |  |
| `void ApplyToImGuiStyle()` | 91 |  |
| `string SaveToJson()` | 151 |  |
| `static EditorTheme? LoadFromJson(string json)` | 157 |  |
| `void SaveToFile(string path)` | 164 |  |
| `static EditorTheme? LoadFromFile(string path)` | 170 |  |

#### `YamaEngine.Editor.EditorThemeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorTheme Current` | 180 |  |
| `EditorThemeManager()` | 182 |  |
| `void Register(string name, EditorTheme theme)` | 195 |  |
| `EditorTheme? Get(string name)` | 202 |  |
| `IEnumerable<string> Available` | 203 |  |
| `void SetActive(string name)` | 205 |  |
| `void ApplyCurrent()` | 211 |  |

#### `YamaEngine.Editor.ConsoleLogEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:217`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsoleLogEntry()` | 219 |  |
| `DateTime Time` | 220 |  |
| `LogLevel Level` | 221 |  |
| `string Message = string.Empty` | 222 |  |
| `string Category = string.Empty` | 223 |  |
| `string Source = string.Empty` | 224 |  |

#### `YamaEngine.Editor.IEditorConsole`

- 类别：`public interface`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>控制台日志收集接口, 由 ConsolePanel 实现。</summary>

#### `YamaEngine.Editor.DockDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`

#### `YamaEngine.Editor.DockNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`

#### `YamaEngine.Editor.RectangleF`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Width, Height` | 256 |  |
| `RectangleF(float x, float y, float w, float h)` | 257 |  |
| `Vector2 Position` | 258 |  |
| `Vector2 Size` | 259 |  |

#### `YamaEngine.Editor.DockNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DockNodeType Type = DockNodeType.Empty` | 264 |  |
| `RectangleF Rect` | 265 |  |
| `DockNode? Parent` | 266 |  |
| `DockNode? ChildA` | 267 |  |
| `DockNode? ChildB` | 268 |  |
| `readonly List<string> Panels = new()` | 269 |  |

#### `YamaEngine.Editor.DockSpace`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 停靠空间: 维护已注册面板, 并提供 JSON 布局序列化 (可见性 / 顺序)。 / 实际 ImGui 停靠由 MainEditorWindow 通过 ImGui.DockSpace 提供;

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Size` | 282 |  |
| `DockNode? Root` | 283 |  |
| `DockSpace(Vector2 size)` | 285 |  |
| `void RegisterPanel(IEditorPanel panel)` | 291 |  |
| `void UnregisterPanel(string id)` | 298 |  |
| `IEditorPanel GetPanel(string id)` | 304 |  |
| `IEnumerable<IEditorPanel> Panels` | 305 |  |
| `IEnumerable<string> PanelIds` | 306 |  |
| `void SetPanelVisible(string id, bool visible)` | 308 |  |
| `void Dock(IEditorPanel panel, DockNode target, DockDirection dir)` | 313 |  |
| `void Render(EditorContext ctx)` | 319 |  |
| `void SaveLayout(string path)` | 324 |  |
| `void LoadLayout(string path)` | 352 |  |

#### `YamaEngine.Editor.EditorContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:379`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器共享上下文: 为所有面板提供对核心系统与世界状态的访问, / 以及面板间通信的后向引用 (Editor -> MainEditorWindow)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly EditorWorld World` | 381 |  |
| `readonly AssetDatabase Assets` | 382 |  |
| `readonly EntityComponentSystem Ecs` | 383 |  |
| `readonly InputSystem Input` | 384 |  |
| `EditorTheme Theme` | 385 |  |
| `IEditorConsole? Console` | 386 |  |
| `MainEditorWindow? Editor` | 387 |  |
| `float DeltaTime` | 389 |  |
| `float ElapsedTime` | 390 |  |
| `float Fps` | 391 |  |
| `EditorContext(EditorWorld world, AssetDatabase assets, EntityComponentSystem ecs,` | 393 |  |
| `SelectionSystem? Selection` | 403 |  |
| `EditorCommandStack? Undo` | 404 |  |
| `EditorSceneManager? SceneManager` | 405 |  |
| `PieStateMachine? Pie` | 406 |  |
| `LayerSystem? Layers` | 407 |  |
| `EditorCamera? Camera` | 408 |  |
| `EditorAudioBridge? AudioBridge` | 411 | summary>编辑器音频桥（可能为 null，当音频引擎未创建时）。供音频设置面板访问。</summary> |

#### `YamaEngine.Editor.IEditorPanel`

- 类别：`public interface`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:417`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>可插拔编辑器面板接口。</summary>

#### `YamaEngine.Editor.EditorPanel`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:432`
- 继承/泛型尾缀：`: IEditorPanel`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 面板基类: 封装 ImGui 窗口的 Begin/End 生命周期、关闭按钮、 / 最小尺寸约束、首次初始化与异常保护。子类只需重写 OnDraw。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Title` | 434 |  |
| `string Id` | 435 |  |
| `bool IsVisible` | 436 |  |
| `bool IsClosed` | 437 |  |
| `bool CanClose` | 438 |  |
| `Vector2 MinSize` | 439 |  |
| `string WindowLabel` | 442 | summary>传递给 ImGui.Begin 的完整标签 (使用 ### 保持停靠位置稳定)。</summary> |
| `EditorPanel(string title, string? id = null)` | 446 |  |
| `virtual void Initialize(EditorContext ctx)` | 452 |  |
| `abstract void OnDraw(EditorContext ctx)` | 455 | summary>子类实现面板内容绘制。</summary> |
| `virtual ImGuiWindowFlags GetWindowFlags()` | 458 | summary>子类可重写以自定义窗口标志。</summary> |
| `void Render(EditorContext ctx)` | 460 |  |

#### `YamaEngine.Editor.CommandRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:503`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void CommandHandler(string[] args, EditorContext ctx)` | 508 |  |
| `string Name` | 512 |  |
| `string Description` | 513 |  |
| `CommandHandler Handler` | 514 |  |
| `void Register(string name, string description, CommandHandler handler)` | 517 |  |
| `bool Unregister(string name)` | 523 |  |
| `IEnumerable<string> GetCommandNames()` | 525 |  |
| `IEnumerable<(string Name, string Desc)> GetCommands()` | 526 |  |
| `void SetCvar(string name, string value)` | 528 |  |
| `string GetCvar(string name, string def = "")` | 529 |  |
| `IEnumerable<KeyValuePair<string, string>> GetCvars()` | 530 |  |
| `bool Execute(string line, EditorContext ctx)` | 532 |  |

#### `YamaEngine.Editor.EditorMathExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:598`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ToEuler(this Quaternion q)` | 600 |  |
| `static Quaternion FromEuler(Vector3 e)` | 618 |  |
| `static Vector3 ToEulerDegrees(this Quaternion q)` | 630 |  |
| `static Quaternion FromEulerDegrees(Vector3 deg)` | 631 |  |
| `static float ClampSafe(this float v, float min, float max)` | 633 |  |
| `static float Lerp(float a, float b, float t)` | 634 |  |

#### `YamaEngine.Editor.LinqHelper`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Editor/EditorUI.cs:637`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IEnumerable<T> SelectNotNull<S, T>(this IEnumerable<S> src, Func<S, T?> sel) where T : class` | 639 |  |

### 源文件 `YamaEngine/Editor/EditorViewport.cs`

该文件 1282 行；下列 15 个类型声明。
文件级 using（13）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.Input`, `YamaEngine.Particles`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Rendering.ParticleRenderer = ParticleRenderer`, `YamaEngine.VFX`

#### `YamaEngine.Editor.ViewportCameraMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>视口摄像机控制模式。</summary>

#### `YamaEngine.Editor.GizmoMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>Gizmo 操作类型。</summary>

#### `YamaEngine.Editor.GizmoAxis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>Gizmo 当前拖拽的子部件 (用于决定约束轴)。</summary>

#### `YamaEngine.Editor.ViewportLayout`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>视口布局类型。</summary>

#### `YamaEngine.Editor.ViewportRenderTarget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:88`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 视口离屏渲染目标。负责创建并管理供视口渲染的颜色 / 深度纹理, / 以及对应的 RTV / DSV 描述符。当视口尺寸变化时自动重建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture ColorTexture` | 100 | summary>颜色纹理 (供 ImGui 采样 / 后处理输入)。</summary> |
| `RHITexture DepthTexture` | 102 | summary>深度纹理 (Gizmo 深度测试 / 拾取)。</summary> |
| `RHIDescriptorHandle RTV` | 103 |  |
| `RHIDescriptorHandle DSV` | 104 |  |
| `int Width` | 105 |  |
| `int Height` | 106 |  |
| `Vector4 ClearColor = new(0.12f, 0.14f, 0.18f, 1.0f)` | 109 | summary>颜色清空值 (引擎默认天蓝色)。</summary> |
| `ViewportRenderTarget(RHIDevice device, int width, int height)` | 111 |  |
| `void Resize(int width, int height)` | 120 | summary>按新尺寸重建渲染目标 (尺寸相同时跳过)。</summary> |
| `void Clear(RHICommandList cmd)` | 174 | summary>清空颜色与深度缓冲 (在命令录制开始时调用)。</summary> |
| `void Dispose()` | 181 |  |

#### `YamaEngine.Editor.ViewportCamera`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 视口摄像机控制器。封装位置 / 朝向 / 投影, 并按当前模式响应输入。 / 同时生成 view / projection 矩阵供渲染器与拾取使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position = new(0, 5, 12)` | 197 | summary>相机世界位置。</summary> |
| `Vector3 YawPitchRoll = new(-0.4f, 0.6f, 0)` | 199 | summary>欧拉角 (弧度): X=pitch, Y=yaw, Z=roll。</summary> |
| `Vector3 OrbitFocus = Vector3.Zero` | 201 | summary>轨道模式焦点。</summary> |
| `float OrbitDistance = 12.0f` | 203 | summary>轨道距离。</summary> |
| `float FieldOfView = 60.0f` | 205 | summary>视场角 (度)。</summary> |
| `float NearClip = 0.1f` | 207 | summary>近裁剪面。</summary> |
| `float FarClip = 2000.0f` | 209 | summary>远裁剪面。</summary> |
| `float OrthographicSize = 10.0f` | 211 | summary>正交视图尺寸 (半高)。</summary> |
| `ViewportCameraMode Mode = ViewportCameraMode.Orbit` | 213 | summary>当前控制模式。</summary> |
| `OrthoView OrthoViewMode = OrthoView.Perspective` | 215 | summary>正交视图朝向 (用于四视图)。</summary> |
| `float MoveSpeed = 8.0f` | 218 | summary>飞行模式移动速度 (单位/秒)。</summary> |
| `float BoostMultiplier = 3.0f` | 220 | summary>飞行模式加速倍率 (按住 Shift)。</summary> |
| `float LookSensitivity = 0.25f` | 222 | summary>转向灵敏度。</summary> |
| `float ZoomSensitivity = 0.1f` | 224 | summary>缩放灵敏度。</summary> |

#### `YamaEngine.Editor.OrthoView`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>正交视图朝向枚举。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Forward` | 232 | summary>前向向量 (相机看向的方向)。</summary> |
| `Vector3 Right` | 242 |  |
| `Vector3 Up` | 243 |  |
| `void SetAspect(float aspect)` | 246 | summary>更新宽高比。</summary> |
| `float Aspect` | 249 | summary>当前宽高比。</summary> |
| `Matrix4x4 ViewMatrix` | 252 | summary>视图矩阵。</summary> |
| `Matrix4x4 ProjectionMatrix` | 266 | summary>投影矩阵 (透视 / 正交)。</summary> |
| `Matrix4x4 ViewProjection` | 282 | summary>View * Projection。</summary> |
| `void Update(InputSystem input, float dt, bool viewportFocused)` | 290 | summary> |
| `Vector3 WorldToScreen(Vector3 world)` | 354 | summary>将世界坐标点投影到屏幕 NDC (-1..1)。</summary> |
| `Ray ScreenToWorldRay(Vector2 screenPx, Vector2 viewportSize)` | 362 | summary>由屏幕坐标 (像素) + 深度反投影到世界射线。</summary> |
| `void FrameBounds(BoundingBox bounds)` | 380 | summary>聚焦到指定包围盒 (帧到视野中央)。</summary> |

#### `YamaEngine.Editor.Ray`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:391`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>3D 射线 (起点 + 方向)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 393 |  |
| `Vector3 Direction` | 394 |  |
| `Ray(Vector3 origin, Vector3 dir)` | 395 |  |

#### `YamaEngine.Editor.GizmoSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:402`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / Gizmo 系统: 渲染并处理移动 / 旋转 / 缩放 / 框选操纵器。 / 通过屏幕空间测试确定悬停轴, 拖拽时产生增量并应用到选中对象。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GizmoMode Mode = GizmoMode.Move` | 405 | summary>当前 Gizmo 模式。</summary> |
| `GizmoAxis ActiveAxis = GizmoAxis.None` | 407 | summary>当前悬停 / 拖拽的轴。</summary> |
| `bool IsDragging` | 409 | summary>是否正在拖拽。</summary> |
| `float ScreenSize = 80.0f` | 411 | summary>Gizmo 绘制尺寸 (屏幕像素)。</summary> |
| `bool UseWorldSpace = false` | 413 | summary>是否使用世界空间 (false = 相对选中对象局部)。</summary> |
| `Vector3 GetGizmoPosition(List<SceneObject> selection, ViewportCamera cam)` | 420 | summary>由当前相机与选中对象计算 Gizmo 世界位置。</summary> |
| `void BeginDrag(Vector2 screenPos, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | 431 | summary>开始拖拽 (按下鼠标时调用)。</summary> |
| `GizmoDelta UpdateDrag(Vector2 screenPos, ViewportCamera cam, Vector2 viewportSize)` | 446 | summary>拖拽中, 返回应用到选中对象的变换增量。</summary> |
| `void EndDrag()` | 498 | summary>结束拖拽。</summary> |
| `GizmoAxis HitTest(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | 510 | summary>测试鼠标在哪个 Gizmo 轴上 (简化: 根据屏幕投影距离)。</summary> |

#### `YamaEngine.Editor.GizmoDelta`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:544`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>Gizmo 拖拽产生的变换增量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Translation` | 546 |  |
| `Vector3 Scale` | 547 |  |
| `Quaternion Rotation` | 548 |  |
| `Vector2 BoxSelectMin` | 549 |  |
| `Vector2 BoxSelectMax` | 550 |  |

#### `YamaEngine.Editor.ViewportOverlay`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:557`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 视口叠加层: 绘制无限网格 / 世界坐标轴 / 选择高亮 / 对象包围盒。 / 以线段列表形式提供给 RHI 命令录制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ShowGrid = true` | 560 | summary>是否显示网格。</summary> |
| `bool Enabled = true` | 562 | summary>覆盖层是否启用。</summary> |
| `bool ShowWorldAxes = true` | 564 | summary>是否显示世界坐标轴。</summary> |
| `bool ShowSelectionBounds = true` | 566 | summary>是否显示选中对象包围盒。</summary> |
| `float GridSize = 1.0f` | 568 | summary>网格大小 (单元)。</summary> |
| `int GridHalfExtent = 50` | 570 | summary>网格单元数 (半边)。</summary> |
| `Vector3 GridColor = new(0.3f, 0.3f, 0.32f)` | 572 | summary>网格颜色。</summary> |
| `Vector3 SelectionColor = new(1.0f, 0.55f, 0.1f)` | 574 | summary>选中高亮颜色。</summary> |
| `List<(Vector3 a, Vector3 b)> BuildGridLines(ViewportCamera cam)` | 577 | summary>构造网格线段 (在 XZ 平面)。</summary> |
| `List<(Vector3 a, Vector3 b, Vector3 color)> BuildWorldAxes()` | 596 | summary>构造世界坐标轴线段 (X 红 / Y 绿 / Z 蓝)。</summary> |
| `List<(Vector3 a, Vector3 b)> BuildSelectionBounds(List<SceneObject> selection)` | 608 | summary>构造选中对象包围盒线段。</summary> |

#### `YamaEngine.Editor.ViewportPostProcessPreview`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:641`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 视口后处理预览: 在编辑器内对视口渲染结果应用 PostProcessingSettings, / 便于美术在不进入运行时的情况下调参。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled = true` | 644 | summary>是否启用后处理预览。</summary> |
| `PostProcessingSettings Settings = new()` | 646 | summary>预览用的后处理设置 (可与游戏内设置不同)。</summary> |
| `TonemapOperator Tonemap = TonemapOperator.ACES` | 648 | summary>当前预览的色调映射算子。</summary> |
| `bool ShowHistogram = false` | 650 | summary>是否显示曝光直方图叠加。</summary> |
| `void Apply(RHICommandList cmd, RHITexture input, RHITexture output)` | 653 | summary>将后处理应用到输入纹理, 输出到目标 (此处记录为命令, 实际由渲染器执行)。</summary> |

#### `YamaEngine.Editor.RayPicking`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:669`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 射线拾取: 将屏幕点击转换为世界射线, 与场景对象包围盒求交, 返回最近命中。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SceneObject Pick(AssetDatabase assets, Ray ray, uint layerMask = 0)` | 676 | summary>对场景中所有可见对象执行射线拾取。</summary> |

#### `YamaEngine.Editor.ViewportCapture`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:728`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 截屏与帧录制: 将视口颜色纹理读回 CPU 并保存为 PNG 序列。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRecording` | 734 | summary>是否正在录制。</summary> |
| `int TargetFps = 30` | 736 | summary>录制帧率上限。</summary> |
| `ViewportCapture(RHIDevice device, string outputDir)` | 738 |  |
| `string CaptureFrame(RHITexture colorTexture)` | 746 | summary>截取单帧到文件。</summary> |
| `void StartRecording()` | 757 | summary>开始连续录制。</summary> |
| `string StopRecording()` | 760 | summary>停止录制并返回输出目录。</summary> |

#### `YamaEngine.Editor.EditorViewport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorViewport.cs:768`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器视口: 整合渲染目标 / 相机 / Gizmo / 叠加层 / 后处理预览 / 拾取 / 拖放 / 截屏, / 并提供 IMGUI 叠加绘制回调。一个 EditorViewport 实例代表一个可见视口单元;

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ViewportRenderTarget RenderTarget` | 779 | summary>渲染目标 (离屏颜色 + 深度)。</summary> |
| `ViewportCamera Camera = new()` | 781 | summary>视口摄像机。</summary> |
| `GizmoSystem Gizmo = new()` | 783 | summary>Gizmo 系统。</summary> |
| `ViewportOverlay Overlay = new()` | 785 | summary>叠加层。</summary> |
| `bool ShowGrid` | 787 | summary>是否显示网格（代理到 <see cref="ViewportOverlay.ShowGrid"/>）。</summary> |
| `ViewportPostProcessPreview PostProcess = new()` | 789 | summary>后处理预览。</summary> |
| `ViewportCapture Capture` | 791 | summary>截屏 / 录制。</summary> |
| `ViewportLayout Layout = ViewportLayout.SinglePerspective` | 799 | summary>当前布局。</summary> |
| `Vector2 Size = new(800, 600)` | 801 | summary>视口像素尺寸 (由 ImGui 传入)。</summary> |
| `bool IsFocused` | 803 | summary>视口是否被聚焦 (接收输入)。</summary> |
| `Action<Vector2> OnImGuiOverlay` | 805 | summary>IMGUI 叠加绘制回调 (在视口上方绘制 UI)。</summary> |
| `EditorViewport(RHIDevice device, IRenderDevice renderDevice,` | 810 |  |
| `void ApplyLayout(ViewportLayout layout)` | 843 | summary>应用视口布局, 创建/销毁子视口。</summary> |
| `void Resize(int width, int height)` | 864 | summary>调整视口尺寸 (由 ImGui resize 回调驱动)。</summary> |
| `void Update(InputSystem input, float dt)` | 873 | summary>每帧更新: 相机输入 + Gizmo + 子视口。</summary> |
| `void Render(float dt)` | 916 | summary>渲染视口: 清空 -> 渲染场景 -> 后处理 -> 叠加层 -> 截屏。</summary> |
| `SceneObject HandlePick(Vector2 screenPx, bool additive)` | 1220 | summary>处理点击拾取 (鼠标左键单击, 非拖拽)。</summary> |
| `void HandleDropAsset(string assetPath, Vector2 dropPos)` | 1231 | summary>处理资源拖放到视口。</summary> |
| `void DrawImGui()` | 1248 | summary>IMGUI 绘制: 视口图像 + 叠加 UI。</summary> |
| `void FrameSelection()` | 1257 | summary>聚焦到当前选择。</summary> |
| `void Dispose()` | 1270 |  |

### 源文件 `YamaEngine/Editor/EditorWorkflowSuite.cs`

该文件 352 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Editor.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:9`
- 继承/泛型尾缀：`EditorObjectId(Guid Value)`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EditorObjectId NewId()` | 11 |  |
| `override string ToString()` | 12 |  |

#### `YamaEngine.Editor.EditorSelectionChanged`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:15`
- 继承/泛型尾缀：`(IReadOnlyList<EditorObjectId> OldSelection, IReadOnlyList<EditorObjectId> NewSelection, DateTime Time)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`

#### `YamaEngine.Editor.EditorSelectionSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<EditorObjectId> Items` | 21 |  |
| `IReadOnlyList<EditorSelectionChanged> History` | 22 |  |
| `EditorSelectionChanged Replace(IEnumerable<EditorObjectId> ids)` | 24 |  |
| `bool Toggle(EditorObjectId id)` | 36 |  |

#### `YamaEngine.Editor.IEditorCommand`

- 类别：`public interface`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`

#### `YamaEngine.Editor.EditorUndoStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UndoCount` | 63 |  |
| `int RedoCount` | 64 |  |
| `void Execute(EditorWorkspace workspace, IEditorCommand command)` | 66 |  |
| `bool Undo(EditorWorkspace workspace)` | 81 |  |
| `bool Redo(EditorWorkspace workspace)` | 89 |  |

#### `YamaEngine.Editor.SceneHierarchyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorObjectId Id` | 101 |  |
| `string Name` | 102 |  |
| `EditorObjectId? ParentId` | 103 |  |
| `Vector3 LocalPosition` | 104 |  |
| `Quaternion LocalRotation` | 105 |  |
| `Vector3 LocalScale` | 106 |  |
| `IReadOnlyList<SceneHierarchyNode> Children` | 107 |  |
| `SceneHierarchyNode(EditorObjectId id, string name)` | 109 |  |
| `void Rename(string name)` | 115 |  |
| `void Attach(SceneHierarchyNode child)` | 121 |  |
| `bool Detach(EditorObjectId childId)` | 129 |  |
| `IEnumerable<SceneHierarchyNode> WalkDepthFirst()` | 138 |  |

#### `YamaEngine.Editor.SceneHierarchyModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyCollection<SceneHierarchyNode> Nodes` | 151 |  |
| `SceneHierarchyNode CreateRoot(string name)` | 153 |  |
| `bool TryGet(EditorObjectId id, out SceneHierarchyNode node)` | 161 |  |
| `void Parent(EditorObjectId childId, EditorObjectId parentId)` | 173 |  |
| `IReadOnlyList<SceneHierarchyNode> Roots()` | 183 |  |
| `IReadOnlyList<string> Validate()` | 192 |  |

#### `YamaEngine.Editor.InspectorProperty`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:210`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 212 |  |
| `Type ValueType` | 213 |  |
| `object? Value` | 214 |  |
| `bool IsDirty` | 215 |  |
| `InspectorProperty(string path, Type valueType, object? value)` | 217 |  |
| `bool TrySet(object? value, out string error)` | 224 |  |
| `void Accept()` | 238 |  |

#### `YamaEngine.Editor.InspectorSession`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, InspectorProperty> Properties` | 244 |  |
| `InspectorProperty Bind(string path, Type type, object? value)` | 246 |  |
| `IReadOnlyList<string> Apply(Dictionary<string, object?> patch)` | 253 |  |

#### `YamaEngine.Editor.EditorWorkspace`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:270`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneHierarchyModel Hierarchy` | 272 |  |
| `EditorSelectionSet Selection` | 273 |  |
| `InspectorSession Inspector` | 274 |  |
| `EditorUndoStack Undo` | 275 |  |
| `Dictionary<string, object> Services` | 276 |  |
| `T GetOrCreateService<T>(Func<T> factory) where T : notnull` | 278 |  |

#### `YamaEngine.Editor.RenameNodeCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:288`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 293 |  |
| `RenameNodeCommand(EditorObjectId id, string newName)` | 295 |  |
| `bool CanMergeWith(IEditorCommand next)` | 301 |  |
| `void Execute(EditorWorkspace workspace)` | 303 |  |
| `void Undo(EditorWorkspace workspace)` | 310 |  |

#### `YamaEngine.Editor.EditorCommandRouter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorkflowSuite.cs:316`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(string name, Action<EditorWorkspace, string[]> handler)` | 320 |  |
| `bool Dispatch(EditorWorkspace workspace, string commandLine)` | 326 |  |
| `static EditorCommandRouter CreateDefault()` | 335 |  |

### 源文件 `YamaEngine/Editor/EditorWorld.cs`

该文件 1059 行；下列 13 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Scenes`

#### `YamaEngine.Editor.PieState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>PIE (Play-In-Editor) 状态。</summary>

#### `YamaEngine.Editor.EditorLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>层定义。每个对象可属于一个层, 层可控制可见性 / 拾取 / 渲染。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 50 | summary>层索引 (位掩码位)。</summary> |
| `string Name` | 52 | summary>层名称。</summary> |
| `bool IsVisible = true` | 54 | summary>是否在视口中可见。</summary> |
| `bool IsPickable = true` | 56 | summary>是否可被拾取。</summary> |
| `Vector3 Color = Vector3.One` | 58 | summary>颜色 (用于层级面板标签)。</summary> |
| `EditorLayer(int index, string name)` | 60 |  |

#### `YamaEngine.Editor.LayerSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 层系统: 管理所有编辑器层定义, 提供按层过滤 / 可见性 / 拾取掩码计算。 / 引擎内置 0..7 共 8 个层 (Default / TransparentFX / IgnoreRaycast / Water / UI 等)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxLayers = 32` | 75 | summary>最大层数 (位掩码宽度)。</summary> |
| `IReadOnlyList<EditorLayer> Layers` | 77 |  |
| `LayerSystem()` | 79 |  |
| `EditorLayer? AddLayer(string name)` | 90 | summary>添加层。</summary> |
| `EditorLayer? GetLayer(string name)` | 100 | summary>按名称查找层。</summary> |
| `EditorLayer? GetLayer(int index)` | 104 | summary>按索引获取层。</summary> |
| `void SetVisible(int index, bool visible)` | 108 | summary>设置层可见性。</summary> |
| `uint ComputeVisibleMask()` | 115 | summary>计算当前可见对象的层掩码。</summary> |
| `uint ComputePickableMask()` | 123 | summary>计算可拾取对象的层掩码。</summary> |
| `string Serialize()` | 131 | summary>序列化层定义到 JSON。</summary> |

#### `YamaEngine.Editor.SelectionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 选择系统: 管理当前选中的对象集合。支持单选 / 多选 (Ctrl) / 框选 / 层选择 / 反选。 / 维护一个主选择 (最后选中的对象) 供检查器显示。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 148 |  |
| `SceneObject? Active` | 153 | summary>主选择 (最后选中, Inspector 显示目标)。</summary> |
| `event Action<IReadOnlyList<SceneObject>>? OnSelectionChanged` | 156 | summary>选中数量变化事件。</summary> |
| `IReadOnlyList<SceneObject> Selected` | 158 |  |
| `int Count` | 159 |  |
| `SelectionSystem(AssetDatabase assets)` | 161 |  |
| `void Select(SceneObject obj, bool additive = false)` | 164 | summary>单选 (清除其他)。</summary> |
| `void Select(IEnumerable<SceneObject> objects, bool additive = false)` | 176 | summary>多选。</summary> |
| `void BoxSelect(IEnumerable<SceneObject> candidates, bool additive = false)` | 191 | summary>框选: 给定屏幕矩形命中的对象集合。</summary> |
| `void SelectByLayer(int layerIndex)` | 205 | summary>层选择: 选中指定层的所有对象。</summary> |
| `void Invert()` | 222 | summary>反选。</summary> |
| `void Deselect(SceneObject obj)` | 233 | summary>取消选中某个对象。</summary> |
| `void Clear()` | 244 | summary>清空选择。</summary> |
| `void SelectAll()` | 252 | summary>全选。</summary> |

#### `YamaEngine.Editor.EditorClipboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 剪贴板系统: 序列化选中对象到内存, 支持复制 / 粘贴 / 实例化。 / 实例化 (Instantiate) 创建引用同一预制体的实例; 复制 (Duplicate) 创建深拷贝。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 278 |  |
| `EditorClipboard(AssetDatabase assets, EditorCommandStack undo)` | 285 |  |
| `void Copy(IEnumerable<SceneObject> selection)` | 292 | summary>复制选中对象到剪贴板 (深拷贝)。</summary> |
| `void Cut(IEnumerable<SceneObject> selection)` | 303 | summary>剪切 (复制后删除原对象, 进撤销栈)。</summary> |
| `void Paste(Vector3? position = null)` | 311 | summary>粘贴 (从剪贴板创建新对象, 进撤销栈)。</summary> |
| `SceneObject Instantiate(SceneObject prefabSource, Vector3 position)` | 322 | summary>实例化预制体 (创建引用同一源的实例)。</summary> |

#### `YamaEngine.Editor.PrefabEditMode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / Prefab 编辑模式: 进入预制体独立编辑场景, 修改后可应用覆盖回源预制体。 / 维护覆盖 (Override) 列表以高亮被修改的属性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 368 |  |
| `SceneObject? EditingInstance` | 372 | summary>当前正在编辑的预制体实例。</summary> |
| `bool IsActive` | 374 | summary>是否处于 Prefab 编辑模式。</summary> |
| `readonly Dictionary<string, bool> Overrides = new()` | 376 | summary>覆盖列表 (属性名 -> 是否被修改)。</summary> |
| `PrefabEditMode(AssetDatabase assets)` | 378 |  |
| `void Enter(SceneObject instance)` | 381 | summary>进入 Prefab 编辑模式。</summary> |
| `void Exit()` | 388 | summary>退出 (不应用)。</summary> |
| `void MarkOverride(string propertyName)` | 391 | summary>记录属性覆盖。</summary> |
| `bool ApplyOverrides(string prefabPath)` | 394 | summary>应用所有覆盖回源预制体 (写入磁盘)。</summary> |
| `void RevertOverrides()` | 412 | summary>放弃所有覆盖 (恢复到源预制体状态)。</summary> |

#### `YamaEngine.Editor.AlignMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:425`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>对齐方式。</summary>

#### `YamaEngine.Editor.TransformTools`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:431`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 变换工具: 对选中对象集合执行对齐 / 分布 / 捕捉等批量操作。 / 所有操作通过命令栈以支持撤销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void AlignX(SelectionSystem selection, AlignMode mode, EditorCommandStack undo)` | 434 | summary>沿 X 轴对齐选中对象。</summary> |
| `static void AlignY(SelectionSystem selection, AlignMode mode, EditorCommandStack undo)` | 452 | summary>沿 Y 轴对齐。</summary> |
| `static void AlignZ(SelectionSystem selection, AlignMode mode, EditorCommandStack undo)` | 470 | summary>沿 Z 轴对齐。</summary> |
| `static void DistributeX(SelectionSystem selection, EditorCommandStack undo)` | 488 | summary>均匀分布选中对象 (沿 X 轴)。</summary> |
| `static void SnapToGrid(SelectionSystem selection, float gridSize, EditorCommandStack undo)` | 503 | summary>捕捉到网格 (按 gridSize 取整)。</summary> |
| `static void ResetTransform(SelectionSystem selection, EditorCommandStack undo)` | 516 | summary>重置变换到原点 / 单位。</summary> |

#### `YamaEngine.Editor.PieStateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:544`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / PIE 状态机: 管理编辑 / 运行 / 暂停 / 恢复之间的转换。 / 进入 Playing 前快照编辑器场景; 退出时恢复, 保证编辑数据不被运行时修改污染。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 546 |  |
| `PieState State` | 549 | summary>当前状态。</summary> |
| `event Action<PieState, PieState>? OnStateChanged` | 551 | summary>状态切换事件。</summary> |
| `PieStateMachine(AssetDatabase assets)` | 557 |  |
| `bool IsPlaying` | 560 | summary>是否在运行中。</summary> |
| `bool IsPaused` | 562 | summary>是否暂停。</summary> |
| `void Play()` | 565 | summary>开始运行。</summary> |
| `void Pause()` | 574 | summary>暂停。</summary> |
| `void Resume()` | 581 | summary>从暂停恢复运行。</summary> |
| `void StepFrame()` | 588 | summary>单步一帧 (从暂停状态前进一帧)。</summary> |
| `void Stop()` | 595 | summary>停止运行, 恢复编辑器场景。</summary> |
| `Guid Id` | 635 |  |
| `string Name` | 636 |  |
| `float[] Pos` | 637 |  |
| `float[] Rot` | 638 |  |
| `float[] Scl` | 639 |  |
| `string MeshAssetPath` | 640 |  |
| `float[] BaseColor` | 641 |  |
| `float Metallic` | 642 |  |
| `float Roughness` | 643 |  |
| `int Layer` | 644 |  |
| `bool IsVisible` | 645 |  |

#### `YamaEngine.Editor.AutoSaveSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:699`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 自动保存系统: 定时将编辑器场景保存到临时备份, 异常退出时可恢复。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 701 |  |
| `float IntervalSeconds = 300f` | 707 | summary>自动保存间隔 (秒)。</summary> |
| `int MaxBackups = 10` | 709 | summary>保留备份数量。</summary> |
| `DateTime LastSaveTime` | 711 | summary>最近一次保存时间。</summary> |
| `string StatusText = ""` | 713 | summary>状态文本 (供状态栏显示)。</summary> |
| `AutoSaveSystem(AssetDatabase assets)` | 715 |  |
| `void Update(float dt)` | 723 | summary>每帧更新 (由主循环调用)。</summary> |
| `void Save()` | 735 | summary>立即保存。</summary> |
| `List<string> ListBackups()` | 763 | summary>列出可恢复的备份。</summary> |

#### `YamaEngine.Editor.EditorSceneManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:777`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器场景管理: 封装对 AssetDatabase 场景对象的操作, / 并在 PIE 时隔离编辑器场景与运行时场景 (通过快照)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 779 |  |
| `string CurrentScenePath = ""` | 784 | summary>当前场景文件路径。</summary> |
| `string CurrentSceneName = "Untitled"` | 786 | summary>当前场景名称。</summary> |
| `bool IsDirty` | 788 | summary>场景是否被修改 (脏标记)。</summary> |
| `event Action? OnSceneChanged` | 791 | summary>场景变更事件。</summary> |
| `event Action<bool>? OnDirtyChanged` | 793 | summary>脏标记变化事件。</summary> |
| `EditorSceneManager(AssetDatabase assets, EditorCommandStack undo)` | 795 |  |
| `void MarkDirty()` | 803 | summary>标记为已修改。</summary> |
| `void ClearDirty()` | 809 | summary>清除脏标记。</summary> |
| `void NewScene(string name = "Untitled")` | 815 | summary>新建空场景。</summary> |
| `bool LoadScene(string path)` | 826 | summary>加载场景。</summary> |
| `bool SaveScene()` | 838 | summary>保存场景 (覆盖当前路径)。</summary> |
| `bool SaveSceneAs(string path)` | 846 | summary>另存为。</summary> |
| `SceneObject CreateObject(string? name = null, string meshType = "Box", Vector3? position = null)` | 859 | summary>创建对象 (进撤销栈)。</summary> |
| `void DeleteObjects(IEnumerable<SceneObject> objects)` | 868 | summary>删除选中对象 (进撤销栈)。</summary> |
| `SceneObject? FindObject(string name)` | 876 | summary>按名称查找对象。</summary> |

#### `YamaEngine.Editor.EditorWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:888`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 编辑器世界: 顶层聚合, 持有场景管理 / 撤销栈 / 选择 / 剪贴板 / 层 / Prefab 编辑 / PIE 状态机 / 自动保存 / 编辑器摄像机。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RHIDevice? Device` | 891 | summary>RHI 设备 (可为空, 供无渲染环境下使用)。</summary> |
| `readonly AssetDatabase Assets` | 893 | summary>资产数据库。</summary> |
| `readonly EntityComponentSystem Ecs` | 895 | summary>ECS。</summary> |
| `readonly IRenderDevice? RenderDevice` | 897 | summary>渲染设备 (可为空)。</summary> |
| `readonly EditorCommandStack UndoStack = new()` | 900 | summary>撤销 / 重做栈。</summary> |
| `readonly EditorSceneManager SceneManager` | 902 | summary>场景管理。</summary> |
| `readonly SelectionSystem Selection` | 904 | summary>选择系统。</summary> |
| `readonly EditorClipboard Clipboard` | 906 | summary>剪贴板。</summary> |
| `readonly LayerSystem Layers = new()` | 908 | summary>层系统。</summary> |
| `readonly PrefabEditMode PrefabEdit` | 910 | summary>Prefab 编辑模式。</summary> |
| `readonly PieStateMachine Pie` | 912 | summary>PIE 状态机。</summary> |
| `readonly AutoSaveSystem AutoSave` | 914 | summary>自动保存。</summary> |
| `readonly EditorCamera Camera` | 916 | summary>编辑器摄像机。</summary> |
| `float DeltaTime` | 919 | summary>每帧统计。</summary> |
| `float ElapsedTime` | 920 |  |
| `EditorWorld(RHIDevice device, IRenderDevice renderDevice,` | 922 |  |
| `EditorWorld(EntityComponentSystem ecs, AssetDatabase assets, YamaEngine.Core.EngineSystems engineSystems)` | 948 | summary> |
| `void Update(float dt)` | 954 | summary>每帧更新: 自动保存 + PIE 单步。</summary> |
| `void Play()` | 962 | summary>开始 PIE 运行。</summary> |
| `void Stop()` | 965 | summary>停止 PIE 运行。</summary> |
| `void TogglePause()` | 968 | summary>暂停 / 恢复切换。</summary> |
| `bool Undo()` | 975 | summary>撤销。</summary> |
| `bool Redo()` | 978 | summary>重做。</summary> |
| `void Copy()` | 981 | summary>复制选中。</summary> |
| `void Paste()` | 984 | summary>粘贴。</summary> |
| `void Cut()` | 987 | summary>剪切选中。</summary> |
| `void Duplicate()` | 990 | summary>复制 (Duplicate) 选中对象。</summary> |
| `void Delete()` | 1011 | summary>删除选中。</summary> |
| `void SelectAll()` | 1014 | summary>全选。</summary> |
| `void FrameSelection()` | 1017 | summary>帧选 (聚焦到当前选择)。</summary> |
| `void Dispose()` | 1031 | summary>释放编辑器世界及其子系统。</summary> |

#### `YamaEngine.Editor.EditorMatrixExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/EditorWorld.cs:1048`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>Matrix4x4 扩展方法 (提取基向量与平移)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Forward(this Matrix4x4 m)` | 1051 | summary>提取前向 (第三行/列, 取决于约定; 这里使用 row-major 视图)。</summary> |
| `static Vector3 Up(this Matrix4x4 m)` | 1053 | summary>提取上向。</summary> |
| `static Vector3 Right(this Matrix4x4 m)` | 1055 | summary>提取右向。</summary> |
| `static Vector3 Translation(this Matrix4x4 m)` | 1057 | summary>提取平移。</summary> |

### 源文件 `YamaEngine/Editor/GizmoSystem.cs`

该文件 1334 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.GizmoTransformMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>Gizmo 操作模式。</summary>

#### `YamaEngine.Editor.GizmoCoordinateSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>Gizmo 坐标系。</summary>

#### `YamaEngine.Editor.GizmoAxisHit`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / Gizmo 活动轴 (低层定义, 用于 TransformGizmo)。 / 注意: EditorViewport.cs 中已定义 GizmoAxis 枚举 (含 Center/BoxSelect 等高层概念),

#### `YamaEngine.Editor.GizmoState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / Gizmo 交互状态: 记录当前拖拽的完整上下文, / 用于在每帧计算增量 (CalculateDragDelta)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Active` | 99 | summary>是否处于活动状态 (有选中对象时激活)。</summary> |
| `GizmoAxisHit HoverAxis` | 102 | summary>当前悬停的轴。</summary> |
| `bool Dragging` | 105 | summary>是否正在拖拽。</summary> |
| `Vector3 DragStartWorldPos` | 108 | summary>拖拽开始时的世界坐标 (射线与拖拽平面的交点)。</summary> |
| `Vector2 DragStartMousePos` | 111 | summary>拖拽开始时的鼠标屏幕坐标。</summary> |
| `Matrix4x4 DragStartObjectTransform` | 114 | summary>拖拽开始时的对象变换矩阵。</summary> |
| `Vector3 DragStartObjectPosition` | 117 | summary>拖拽开始时的对象位置。</summary> |
| `Quaternion DragStartObjectRotation` | 120 | summary>拖拽开始时的对象旋转 (四元数)。</summary> |
| `Vector3 DragStartObjectScale` | 123 | summary>拖拽开始时的对象缩放。</summary> |
| `Vector3 LastDragWorldPos` | 126 | summary>上次拖拽的世界坐标 (用于增量计算)。</summary> |
| `float AccumulatedAngle` | 129 | summary>拖拽累计偏移 (用于旋转角度计算)。</summary> |
| `void Reset()` | 132 | summary>重置状态。</summary> |

#### `YamaEngine.Editor.GizmoColors`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / Gizmo 颜色定义: 遵循 3ds Max / Maya / Unity 的轴颜色约定。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly Vector4 AxisX = new Vector4(1.0f, 0.2f, 0.2f, 1.0f)` | 158 | summary>X 轴颜色 (红)。</summary> |
| `static readonly Vector4 AxisY = new Vector4(0.2f, 1.0f, 0.2f, 1.0f)` | 161 | summary>Y 轴颜色 (绿)。</summary> |
| `static readonly Vector4 AxisZ = new Vector4(0.2f, 0.4f, 1.0f, 1.0f)` | 164 | summary>Z 轴颜色 (蓝)。</summary> |
| `static readonly Vector4 AxisXHighlight = new Vector4(1.0f, 0.5f, 0.5f, 1.0f)` | 167 | summary>X 轴高亮颜色。</summary> |
| `static readonly Vector4 AxisYHighlight = new Vector4(0.5f, 1.0f, 0.5f, 1.0f)` | 170 | summary>Y 轴高亮颜色。</summary> |
| `static readonly Vector4 AxisZHighlight = new Vector4(0.5f, 0.6f, 1.0f, 1.0f)` | 173 | summary>Z 轴高亮颜色。</summary> |
| `static readonly Vector4 PlaneXY = new Vector4(0.2f, 0.4f, 1.0f, 0.25f)` | 176 | summary>XY 平面颜色 (半透明蓝)。</summary> |
| `static readonly Vector4 PlaneXZ = new Vector4(0.2f, 1.0f, 0.2f, 0.25f)` | 179 | summary>XZ 平面颜色 (半透明绿)。</summary> |
| `static readonly Vector4 PlaneYZ = new Vector4(1.0f, 0.2f, 0.2f, 0.25f)` | 182 | summary>YZ 平面颜色 (半透明红)。</summary> |
| `static readonly Vector4 ScreenColor = new Vector4(0.8f, 0.8f, 0.8f, 1.0f)` | 185 | summary>屏幕空间颜色。</summary> |
| `static readonly Vector4 Inactive = new Vector4(0.5f, 0.5f, 0.5f, 0.6f)` | 188 | summary>非活动 (禁用) 颜色。</summary> |
| `static Vector4 GetAxisColor(GizmoAxisHit axis, bool highlight = false)` | 191 | summary>获取轴颜色。</summary> |
| `static Vector3 GetAxisDirection(GizmoAxisHit axis)` | 207 | summary>获取轴方向向量。</summary> |

#### `YamaEngine.Editor.GizmoVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 230 |  |
| `Vector4 Color` | 231 |  |
| `GizmoVertex(Vector3 position, Vector4 color)` | 233 |  |

#### `YamaEngine.Editor.GizmoMeshData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:247`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / Gizmo 网格数据: 包含一个或多个子网格 (每轴一个)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<GizmoVertex> Vertices = new()` | 250 | summary>顶点缓冲。</summary> |
| `List<uint> Indices = new()` | 253 | summary>索引缓冲 (uint32)。</summary> |
| `List<(int IndexStart, int IndexCount, GizmoAxisHit Axis)> SubMeshes = new()` | 256 | summary>每个子网格的起始索引和索引数 (用于独立着色)。</summary> |
| `void Clear()` | 258 |  |

#### `YamaEngine.Editor.TransformGizmo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/GizmoSystem.cs:275`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 变换手柄系统: 完整的移动/旋转/缩放 Gizmo 实现。 / 提供射线拾取 (HitTest), 拖拽计算 (CalculateDragDelta),

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float AxisLength = 1.0f` | 280 | summary>轴总长度 (世界单位)。</summary> |
| `const float ShaftRadius = 0.03f` | 283 | summary>轴圆柱半径。</summary> |
| `const float HeadLength = 0.25f` | 286 | summary>圆锥体 (箭头) 长度。</summary> |
| `const float HeadRadius = 0.08f` | 289 | summary>圆锥体底面半径。</summary> |
| `const int CylinderSegments = 8` | 292 | summary>圆柱体段数。</summary> |
| `const int ConeSegments = 8` | 295 | summary>圆锥体段数。</summary> |
| `const float HitTolerance = 8.0f` | 298 | summary>射线拾取容差 (像素)。</summary> |
| `GizmoTransformMode Mode = GizmoTransformMode.Translate` | 306 | summary>当前操作模式。</summary> |
| `GizmoCoordinateSpace Space = GizmoCoordinateSpace.World` | 309 | summary>当前坐标系 (World / Local)。</summary> |
| `GizmoState State` | 312 | summary>交互状态。</summary> |
| `float ScreenSize = 80.0f` | 315 | summary>屏幕空间大小 (像素)。</summary> |
| `bool PositionSnapEnabled` | 318 | summary>位置捕捉启用。</summary> |
| `float PositionSnapSize = 1.0f` | 321 | summary>位置捕捉步长。</summary> |
| `bool RotationSnapEnabled` | 324 | summary>旋转捕捉启用。</summary> |
| `float RotationSnapDegrees = 15.0f` | 327 | summary>旋转捕捉步长 (度)。</summary> |
| `bool ScaleSnapEnabled` | 330 | summary>缩放捕捉启用。</summary> |
| `float ScaleSnapSize = 0.1f` | 333 | summary>缩放捕捉步长。</summary> |
| `TransformGizmo()` | 342 |  |
| `GizmoAxisHit HitTest(` | 364 | summary> |
| `(Vector3 Translation, Quaternion Rotation, Vector3 Scale) CalculateDragDelta(` | 507 | summary> |
| `GizmoMeshData BuildGizmoMeshes()` | 785 | summary> |
| `Matrix4x4 GetGizmoTransform(Matrix4x4 objectWorldMatrix)` | 994 | summary> |
| `Quaternion GetGizmoRotation(Matrix4x4 objectWorldMatrix)` | 1013 | summary> |
| `static Matrix4x4 ApplyTransform(` | 1037 | summary> |
| `static Matrix4x4 ApplyTransform(` | 1074 | summary> |
| `void BeginDrag(GizmoAxisHit axis, Vector3 worldPos, Vector2 mousePos, Matrix4x4 objectTransform)` | 1109 | summary>开始拖拽。</summary> |
| `void UpdateDrag(Vector3 currentWorldPos)` | 1127 | summary>更新拖拽 (每帧调用)。</summary> |
| `void EndDrag()` | 1133 | summary>结束拖拽。</summary> |
| `void SetHoverAxis(GizmoAxisHit axis)` | 1141 | summary>设置悬停轴。</summary> |
| `void SetActive(bool active)` | 1147 | summary>激活/停用 Gizmo。</summary> |
| `Vector3 GetDragPlaneNormal(GizmoAxisHit axis, Vector3 cameraForward, Quaternion gizmoRotation)` | 1161 | summary> |
| `static Vector3 RayPlaneIntersect(` | 1264 | summary> |
| `static void Decompose(Matrix4x4 m, out Vector3 translation, out Quaternion rotation, out Vector3 scale)` | 1311 | summary>分解矩阵为TRS。</summary> |
| `static Matrix4x4 Compose(Vector3 translation, Quaternion rotation, Vector3 scale)` | 1320 | summary>从TRS构建矩阵。</summary> |
| `void Dispose()` | 1328 |  |

### 源文件 `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs`

该文件 406 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.LevelEditor.SnapMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>吸附模式。</summary>

#### `YamaEngine.Editor.LevelEditor.GridSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>网格设置: 控制网格间距与步长。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PrimarySize` | 42 | summary>主网格大小 (世界单位)。</summary> |
| `float SubdivisionSize` | 44 | summary>细分网格大小 (子网格)。</summary> |
| `float RotationStep` | 47 | summary>旋转吸附步长 (度)。</summary> |
| `float ScaleStep` | 49 | summary>缩放吸附步长。</summary> |
| `bool ShowPrimaryGrid` | 52 | summary>是否显示主网格。</summary> |
| `bool ShowSubGrid` | 54 | summary>是否显示子网格。</summary> |
| `bool ShowAxes` | 56 | summary>是否显示坐标轴。</summary> |
| `Vector3 PrimaryLineColor` | 59 | summary>主网格线颜色。</summary> |
| `Vector3 SubLineColor` | 61 | summary>子网格线颜色。</summary> |
| `Vector3 AxisXColor` | 63 | summary>X 轴颜色。</summary> |
| `Vector3 AxisYColor` | 65 | summary>Y 轴颜色。</summary> |
| `Vector3 AxisZColor` | 67 | summary>Z 轴颜色。</summary> |
| `Vector3 PlaneNormal` | 70 | summary>网格平面法线 (默认 Y 轴, 即 XZ 平面)。</summary> |
| `int SubdivisionsPerPrimary` | 73 | summary>主网格每主格的细分数。</summary> |

#### `YamaEngine.Editor.LevelEditor.GridRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 无限网格渲染器: 构建网格线段供视口叠加层绘制。 / 自适应密度 (根据摄像机距离动态调整网格密度)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 89 | summary>是否启用。</summary> |
| `GridRenderer(GridSettings settings)` | 91 |  |
| `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildGridLines(` | 97 | summary>构建网格线段 (XZ 平面, 自适应密度)。</summary> |
| `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildOriginMarker(float yPlane)` | 172 | summary>构建原点标记。</summary> |

#### `YamaEngine.Editor.LevelEditor.GridWorkspace`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>网格工作区: 不同区域使用不同的网格大小。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 192 | summary>工作区名称。</summary> |
| `GridSettings Settings` | 194 | summary>网格设置。</summary> |
| `bool IsActive` | 196 | summary>是否激活。</summary> |
| `GridWorkspace(string name)` | 198 |  |

#### `YamaEngine.Editor.LevelEditor.GridSnappingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 网格吸附系统: 管理吸附模式/设置/自定义工作区, 提供吸附计算。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SnapMode ActiveSnapMode` | 214 | summary>当前吸附模式。</summary> |
| `bool PositionSnapEnabled` | 217 | summary>是否启用位置吸附。</summary> |
| `bool RotationSnapEnabled` | 219 | summary>是否启用旋转吸附。</summary> |
| `bool ScaleSnapEnabled` | 221 | summary>是否启用缩放吸附。</summary> |
| `GridSettings Settings` | 224 | summary>网格设置 (默认工作区)。</summary> |
| `GridRenderer Renderer` | 227 | summary>网格渲染器。</summary> |
| `readonly List<GridWorkspace> Workspaces = new()` | 230 | summary>自定义工作区列表。</summary> |
| `event Action<SnapMode, SnapMode> OnSnapModeChanged` | 233 | summary>吸附模式切换事件。</summary> |
| `GridSnappingSystem()` | 239 |  |
| `void SetSnapMode(SnapMode mode)` | 245 | summary>切换吸附模式。</summary> |
| `void BeginTemporaryOverride(SnapMode tempMode)` | 253 | summary>临时启用/禁用吸附 (按住快捷键时)。</summary> |
| `void EndTemporaryOverride()` | 262 | summary>结束临时吸附 (释放快捷键)。</summary> |
| `Vector3 SnapToGrid(Vector3 position)` | 270 | summary>吸附位置到网格。</summary> |
| `Vector3 SnapToIncrement(Vector3 position)` | 281 | summary>按增量吸附位置。</summary> |
| `Vector3 SnapToSurface(Vector3 position, Vector3 surfaceNormal, float offset = 0f)` | 292 | summary>吸附位置到表面 (射线与表面求交)。</summary> |
| `Vector3 SnapToVertex(Vector3 position, IReadOnlyList<Vector3> vertices, float threshold = 1f)` | 301 | summary>吸附位置到最近顶点。</summary> |
| `Quaternion SnapRotation(Quaternion rotation)` | 321 | summary>吸附旋转到步长。</summary> |
| `Vector3 SnapScale(Vector3 scale)` | 335 | summary>吸附缩放到步长。</summary> |
| `Vector3 SnapPosition(Vector3 position, IReadOnlyList<Vector3> vertices = null)` | 346 | summary>通用吸附入口: 根据当前模式自动选择吸附方式。</summary> |
| `GridWorkspace AddWorkspace(string name, float gridSize)` | 358 | summary>添加自定义工作区。</summary> |
| `bool SwitchWorkspace(string name)` | 369 | summary>切换到指定工作区。</summary> |

### 源文件 `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs`

该文件 2407 行；下列 42 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.Input`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.Editor.LevelEditor.LevelEditorMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>关卡编辑器模式枚举。</summary>

#### `YamaEngine.Editor.LevelEditor.CoordinateSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>坐标空间。</summary>

#### `YamaEngine.Editor.LevelEditor.EditorMouseButton`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>鼠标按钮。</summary>

#### `YamaEngine.Editor.LevelEditor.BrushShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>笔刷形状。</summary>

#### `YamaEngine.Editor.LevelEditor.TriggerShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>触发器形状。</summary>

#### `YamaEngine.Editor.LevelEditor.VolumeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>体积类型。</summary>

#### `YamaEngine.Editor.LevelEditor.PathType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>路径类型。</summary>

#### `YamaEngine.Editor.LevelEditor.LandscapeBrushOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形笔刷操作。</summary>

#### `YamaEngine.Editor.LevelEditor.FoliageBrushOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>植被笔刷操作。</summary>

#### `YamaEngine.Editor.LevelEditor.SelectSubMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>选择子模式。</summary>

#### `YamaEngine.Editor.LevelEditor.TransformSubType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>变换子类型。</summary>

#### `YamaEngine.Editor.LevelEditor.TransformAxis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>变换轴向。</summary>

#### `YamaEngine.Editor.LevelEditor.MouseAction`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>鼠标动作。</summary>

#### `YamaEngine.Editor.LevelEditor.ModifierKeys`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`

#### `YamaEngine.Editor.LevelEditor.PieState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>PIE (Play-In-Editor) 状态。</summary>

#### `YamaEngine.Editor.LevelEditor.HierarchySortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>层级树排序模式。</summary>

#### `YamaEngine.Editor.LevelEditor.HierarchyNodeState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>层级树节点展开状态。</summary>

#### `YamaEngine.Editor.LevelEditor.EditorMouseEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>编辑器鼠标事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 ScreenPosition` | 232 |  |
| `Vector2 WorldPosition` | 233 |  |
| `EditorMouseButton Button` | 234 |  |
| `MouseAction Action` | 235 |  |
| `Vector2 Delta` | 236 |  |
| `float WheelDelta` | 237 |  |
| `ModifierKeys Modifiers` | 238 |  |
| `bool Shift` | 239 |  |
| `bool Ctrl` | 240 |  |
| `bool Alt` | 241 |  |

#### `YamaEngine.Editor.LevelEditor.EditorKeyEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>键盘事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int KeyCode` | 247 |  |
| `char Character` | 248 |  |
| `bool IsDown` | 249 |  |
| `ModifierKeys Modifiers` | 250 |  |

#### `YamaEngine.Editor.LevelEditor.ToolRenderContext`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>编辑器工具渲染上下文。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 ViewportSize` | 256 |  |
| `bool IsOverlayPass` | 257 |  |
| `float DeltaTime` | 258 |  |
| `float ElapsedTime` | 259 |  |

#### `YamaEngine.Editor.LevelEditor.DragDropEventArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:263`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>拖放事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 265 |  |
| `string AssetType` | 266 |  |
| `Vector2 ScreenPosition` | 267 |  |
| `Vector3 WorldPosition` | 268 |  |
| `bool IsAccepted` | 269 |  |

#### `YamaEngine.Editor.LevelEditor.LevelEditorVectorExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>Vector2 (地面 XZ 平面屏幕坐标) -> 世界 Vector3 (Y=0)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ToXZ(this Vector2 v)` | 277 |  |

#### `YamaEngine.Editor.LevelEditor.LevelEditorUndoSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 撤销/重做事务系统: 支持复合命令 (一次操作包含多个子命令), / 事务式分组 (BeginTransaction/CommitTransaction) 以及命令描述。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UndoCount` | 297 | summary>撤销栈中命令数。</summary> |
| `int RedoCount` | 299 | summary>重做栈中命令数。</summary> |
| `bool CanUndo` | 301 | summary>是否可撤销。</summary> |
| `bool CanRedo` | 303 | summary>是否可重做。</summary> |
| `string UndoDescription` | 305 | summary>撤销描述。</summary> |
| `string RedoDescription` | 307 | summary>重做描述。</summary> |
| `bool IsInTransaction` | 309 | summary>是否处于事务中。</summary> |
| `event Action? OnStateChanged` | 312 | summary>撤销/重做状态变更事件。</summary> |
| `void Execute(IEditorCommand command)` | 315 | summary>执行命令 (进撤销栈)。</summary> |
| `bool Undo()` | 335 | summary>撤销。</summary> |
| `bool Redo()` | 346 | summary>重做。</summary> |
| `void Clear()` | 357 | summary>清除撤销/重做栈。</summary> |
| `void BeginTransaction(string description)` | 367 | summary>开始事务 (后续 Execute 将被收集为复合命令)。</summary> |
| `void CommitTransaction()` | 377 | summary>提交事务 (将收集的命令作为原子操作执行)。</summary> |
| `void RollbackTransaction()` | 396 | summary>回滚事务 (丢弃收集的命令)。</summary> |

#### `YamaEngine.Editor.LevelEditor.CompositeEditorCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:417`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>复合编辑器命令: 将多个命令作为原子操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 422 |  |
| `int Count` | 423 |  |
| `CompositeEditorCommand(string description)` | 425 |  |
| `void Add(IEditorCommand cmd)` | 430 |  |
| `void Execute()` | 435 |  |
| `void Undo()` | 440 |  |
| `string Name` | 446 |  |
| `bool CanMergeWith(IEditorCommand next)` | 447 |  |
| `void Execute(EditorWorkspace workspace)` | 448 |  |
| `void Undo(EditorWorkspace workspace)` | 449 |  |

#### `YamaEngine.Editor.LevelEditor.LevelEditorTool`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:457`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 关卡编辑器工具基类: 定义所有工具的生命周期接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract LevelEditorMode Mode` | 460 | summary>工具对应的编辑模式。</summary> |
| `abstract string DisplayName` | 462 | summary>工具显示名称。</summary> |
| `bool IsActive` | 464 | summary>工具是否处于激活状态。</summary> |
| `virtual string? ShortcutKey` | 466 | summary>关联的快捷键 (可空)。</summary> |
| `virtual string Tooltip` | 468 | summary>工具提示。</summary> |
| `virtual string IconName` | 470 | summary>工具图标名称 (用于工具栏图标)。</summary> |
| `virtual void OnActivate()` | 472 |  |
| `virtual void OnDeactivate()` | 473 |  |
| `virtual void OnMouseEvent(EditorMouseEvent e)` | 474 |  |
| `virtual void OnKeyEvent(EditorKeyEvent e)` | 475 |  |
| `virtual void OnUpdate(float dt)` | 476 |  |
| `virtual void OnRenderOverlay(ToolRenderContext ctx)` | 477 |  |

#### `YamaEngine.Editor.LevelEditor.SelectTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:485`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 选择工具: 点选/框选/套索/刷选, 配合 Shift/Ctrl 多选/反选。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 487 |  |
| `override string DisplayName` | 488 |  |
| `override string ShortcutKey` | 489 |  |
| `override string Tooltip` | 490 |  |
| `SelectSubMode SubMode` | 492 |  |
| `Vector2? BoxSelectStart` | 493 |  |
| `Vector2? BoxSelectEnd` | 494 |  |
| `readonly List<Vector2> LassoPoints = new()` | 495 |  |
| `readonly List<Vector2> PaintStroke = new()` | 496 |  |
| `bool IsDragging` | 497 |  |
| `float BrushRadius` | 498 |  |
| `event Action<List<Guid>, bool>? OnSelectionChanged` | 500 |  |
| `event Action<string>? OnSelectByType` | 501 |  |
| `event Action? OnInvertSelection` | 502 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 506 |  |
| `override void OnKeyEvent(EditorKeyEvent e)` | 555 |  |
| `(Vector2 Min, Vector2 Max)? GetBoxSelectRect()` | 561 |  |
| `void RequestSelectByType(string typeName)` | 568 |  |
| `bool IsInPaintBrush(Vector2 point)` | 571 | summary>检测屏幕点是否在刷选笔刷范围内。</summary> |

#### `YamaEngine.Editor.LevelEditor.TransformTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:585`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 变换工具: 移动/旋转/缩放, 世界/本地/自定义轴坐标空间, 精确数值输入。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 587 |  |
| `override string DisplayName` | 588 |  |
| `override string Tooltip` | 589 |  |
| `TransformSubType SubType` | 591 |  |
| `CoordinateSpace Space` | 592 |  |
| `Vector3 CustomAxis = Vector3.UnitY` | 593 |  |
| `TransformAxis ActiveAxis` | 594 |  |
| `bool IsDragging` | 595 |  |
| `Vector3 PreciseTranslation = Vector3.Zero` | 597 |  |
| `Vector3 PreciseRotation = Vector3.Zero` | 598 |  |
| `Vector3 PreciseScale = Vector3.One` | 599 |  |
| `bool UsePreciseInput` | 600 |  |
| `Vector3 AccumulatedTranslation` | 602 |  |
| `Quaternion AccumulatedRotation = Quaternion.Identity` | 603 |  |
| `Vector3 AccumulatedScale = Vector3.One` | 604 |  |
| `float GizmoScreenSize = 80f` | 606 |  |
| `float SnapValue` | 607 |  |
| `bool UseSnapping` | 608 |  |
| `event Action<TransformSubType, Vector3, Quaternion, Vector3>? OnApplyTransform` | 610 |  |
| `event Action? OnTransformBegin` | 611 |  |
| `event Action? OnTransformEnd` | 612 |  |
| `LevelEditorMode GetActualMode()` | 614 |  |
| `override void OnActivate()` | 621 |  |
| `override void OnDeactivate()` | 627 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 633 |  |
| `override void OnKeyEvent(EditorKeyEvent e)` | 656 |  |
| `void ApplyPreciseInput()` | 667 |  |
| `void Accumulate(Vector3 translation, Quaternion rotation, Vector3 scale)` | 679 |  |
| `void ResetAccumulated()` | 686 |  |
| `Vector3 SnapToGrid(Vector3 value)` | 694 | summary>捕捉到网格。</summary> |
| `Matrix4x4 GetSpaceMatrix(Quaternion objectRotation)` | 713 |  |

#### `YamaEngine.Editor.LevelEditor.PlaceTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:730`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 放置工具: 拖放放置/随机旋转/表面对齐/批量散射。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 732 |  |
| `override string DisplayName` | 733 |  |
| `override string ShortcutKey` | 734 |  |
| `override string Tooltip` | 735 |  |
| `string AssetPath` | 737 |  |
| `bool RandomRotation` | 738 |  |
| `float RandomRotationRange` | 739 |  |
| `bool AlignToSurface` | 740 |  |
| `float SurfaceOffset` | 741 |  |
| `float ScatterRadius` | 742 |  |
| `float ScatterDensity` | 743 |  |
| `float ScaleVariance` | 744 |  |
| `bool IsScatterMode` | 745 |  |
| `int PlacedCount` | 746 |  |
| `float SnapToGridSize` | 747 |  |
| `bool SnapEnabled` | 748 |  |
| `event Action<string, Vector3, Quaternion, Vector3>? OnPlaceRequest` | 750 |  |
| `event Action<string, Vector3, float, float, float, float>? OnScatterRequest` | 751 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 755 |  |
| `void HandleDragDrop(DragDropEventArgs args)` | 782 | summary>处理外部拖放 (从内容浏览器拖入视口)。</summary> |
| `void ResetCount()` | 797 |  |

#### `YamaEngine.Editor.LevelEditor.LandscapeTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:814`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 地形工具: 升高/降低/平滑/平坦/侵蚀/噪声。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 816 |  |
| `override string DisplayName` | 817 |  |
| `override string Tooltip` | 818 |  |
| `LandscapeBrushOp BrushOp` | 820 |  |
| `float BrushStrength` | 821 |  |
| `float BrushRadius` | 822 |  |
| `float BrushFalloff` | 823 |  |
| `BrushShape Shape` | 824 |  |
| `int TargetLayer` | 825 |  |
| `float FlattenHeight` | 826 |  |
| `float NoiseScale` | 827 |  |
| `float NoiseStrength` | 828 |  |
| `int NoiseOctaves` | 829 |  |
| `event Action<LandscapeBrushOp, Vector3, float, float, float, BrushShape>? OnBrushApply` | 831 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 833 |  |

#### `YamaEngine.Editor.LevelEditor.FoliageTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:847`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>植被工具: 在地形上散射/删除植被。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 849 |  |
| `override string DisplayName` | 850 |  |
| `FoliageBrushOp BrushOp` | 852 |  |
| `float BrushRadius` | 853 |  |
| `float Density` | 854 |  |
| `float RandomRotationRange` | 855 |  |
| `float RandomScaleMin` | 856 |  |
| `float RandomScaleMax` | 857 |  |
| `bool SnapToGround` | 858 |  |
| `float GroundOffset` | 859 |  |
| `readonly List<string> FoliageTypes = new()` | 860 |  |
| `int SelectedTypeIndex` | 861 |  |
| `event Action<string, Vector3, float, float, float, float, bool, float>? OnFoliagePaint` | 863 |  |
| `event Action<Vector3, float>? OnFoliageErase` | 864 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 868 |  |

#### `YamaEngine.Editor.LevelEditor.TriggerTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:892`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>触发器工具: 创建和编辑触发区域。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 894 |  |
| `override string DisplayName` | 895 |  |
| `TriggerShape Shape` | 897 |  |
| `Vector3 BoxSize` | 898 |  |
| `float SphereRadius` | 899 |  |
| `float CapsuleRadius` | 900 |  |
| `float CapsuleHalfHeight` | 901 |  |
| `readonly List<Vector2> PolygonVertices = new()` | 902 |  |
| `float PolygonHeight` | 903 |  |
| `string NameTemplate` | 904 |  |
| `event Action<TriggerShape, Vector3, Vector3, float, float, float, List<Vector2>, float, string>? OnTriggerCreate` | 906 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 908 |  |

#### `YamaEngine.Editor.LevelEditor.VolumeTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:922`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>体积工具: 创建和编辑各类体积。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 924 |  |
| `override string DisplayName` | 925 |  |
| `VolumeType VolumeKind` | 927 |  |
| `Vector3 VolumeSize` | 928 |  |
| `bool UseSphere` | 929 |  |
| `float SphereRadius` | 930 |  |
| `float Priority` | 931 |  |
| `event Action<VolumeType, Vector3, Vector3, bool, float, float>? OnVolumeCreate` | 933 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 935 |  |

#### `YamaEngine.Editor.LevelEditor.PathPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:948`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>路径点数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 950 |  |
| `float ArriveSpeed` | 951 |  |
| `bool IsKeyframe` | 952 |  |
| `float CustomData` | 953 |  |

#### `YamaEngine.Editor.LevelEditor.PathTool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:957`
- 继承/泛型尾缀：`: LevelEditorTool`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>路径工具: 创建和编辑路径。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LevelEditorMode Mode` | 959 |  |
| `override string DisplayName` | 960 |  |
| `PathType PathType` | 962 |  |
| `readonly List<PathPoint> Points = new()` | 963 |  |
| `bool IsClosed` | 964 |  |
| `int SplineResolution` | 965 |  |
| `float SplineTension` | 966 |  |
| `bool ShowConnections` | 967 |  |
| `bool ShowNormals` | 968 |  |
| `int SelectedPointIndex` | 969 |  |
| `event Action<List<PathPoint>, bool, int>? OnPathChanged` | 971 |  |
| `event Action<int>? OnPointSelected` | 972 |  |
| `override void OnMouseEvent(EditorMouseEvent e)` | 974 |  |
| `void ClearPath()` | 995 |  |
| `void UpdatePoint(int index, Vector3 position)` | 1002 |  |

#### `YamaEngine.Editor.LevelEditor.HierarchyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1015`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 层级树节点: 表示场景中一个 Actor/对象, 维护父子关系和 UI 状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneObject? SceneObject` | 1018 | summary>关联的场景对象。</summary> |
| `HierarchyNode? Parent` | 1020 | summary>父节点。</summary> |
| `readonly List<HierarchyNode> Children = new()` | 1022 | summary>子节点列表。</summary> |
| `HierarchyNodeState State = HierarchyNodeState.Collapsed` | 1024 | summary>展开状态。</summary> |
| `string DisplayName` | 1026 | summary>显示名称 (可被搜索过滤)。</summary> |
| `Guid Id` | 1028 | summary>对象 GUID。</summary> |
| `int Depth` | 1030 | summary>深度 (根节点=0)。</summary> |
| `bool IsRoot` | 1032 | summary>是否为根节点。</summary> |
| `bool IsVisibleInTree = true` | 1034 | summary>可见性 (由用户控制, 独立于 SceneObject.IsVisible)。</summary> |
| `void AddChild(HierarchyNode child)` | 1037 | summary>添加子节点。</summary> |
| `bool RemoveChild(HierarchyNode child)` | 1046 | summary>移除子节点。</summary> |
| `List<HierarchyNode> GetDescendants()` | 1055 | summary>递归获取所有后代节点。</summary> |
| `HierarchyNode? FindByName(string name, bool ignoreCase = true)` | 1067 | summary>递归查找节点 (按名称, 忽略大小写)。</summary> |
| `HierarchyNode? FindById(Guid id)` | 1085 | summary>递归查找节点 (按 GUID)。</summary> |

#### `YamaEngine.Editor.LevelEditor.HierarchyTreeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 场景层级树管理器: 维护 Actor 层级结构, 支持搜索/排序/展开/折叠/父子关系操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SearchFilter` | 1109 | summary>搜索过滤文本。</summary> |
| `HierarchySortMode SortMode` | 1111 | summary>排序模式。</summary> |
| `bool ShowHiddenObjects` | 1113 | summary>是否显示隐藏对象。</summary> |
| `event Action? OnTreeChanged` | 1116 | summary>树结构变更事件。</summary> |
| `event Action<List<Guid>, bool>? OnSelectionRequest` | 1118 | summary>选择请求事件 (从层级树发起)。</summary> |
| `event Action<Guid, string>? OnRenameRequest` | 1120 | summary>重命名请求事件。</summary> |
| `event Action<Guid, bool>? OnNodeExpandChanged` | 1122 | summary>展开/折叠事件。</summary> |
| `IReadOnlyList<HierarchyNode> Roots` | 1124 |  |
| `HierarchyTreeManager(AssetDatabase assets, LevelEditorUndoSystem undo)` | 1126 |  |
| `void RebuildFromScene()` | 1133 | summary>从场景对象列表重建层级树。</summary> |
| `void AddObject(SceneObject obj)` | 1161 | summary>添加场景对象到树。</summary> |
| `bool RemoveObject(Guid id)` | 1171 | summary>从树中移除场景对象。</summary> |
| `bool SetParent(Guid childId, Guid? newParentId)` | 1184 | summary>设置父节点 (重新排序层级)。</summary> |
| `List<HierarchyNode> GetVisibleNodes()` | 1218 | summary>获取扁平化的可见节点列表 (考虑搜索过滤和展开状态)。</summary> |
| `void ToggleExpand(Guid id)` | 1227 | summary>展开/折叠节点。</summary> |
| `void ExpandAll()` | 1238 | summary>展开所有节点。</summary> |
| `void CollapseAll()` | 1245 | summary>折叠所有节点。</summary> |
| `void RequestSelection(Guid id, bool additive)` | 1252 | summary>请求选择节点。</summary> |
| `void RequestRename(Guid id, string newName)` | 1258 | summary>请求重命名节点。</summary> |

#### `YamaEngine.Editor.LevelEditor.DragDropManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1380`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 拖放管理器: 处理从外部 (内容浏览器/文件系统) 拖入资产到编辑器视口。 / 支持网格/模型/材质/预制体/纹理等资产类型。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsDragging` | 1386 | summary>是否正在拖拽。</summary> |
| `string? CurrentDragAssetPath` | 1388 | summary>当前拖拽的资产路径。</summary> |
| `string? CurrentDragAssetType` | 1390 | summary>当前拖拽的资产类型。</summary> |
| `event Action<string, string>? OnDragBegin` | 1396 | summary>拖拽开始事件。</summary> |
| `event Action? OnDragEnd` | 1398 | summary>拖拽结束事件。</summary> |
| `event Action<string, Vector3, Quaternion, Vector3>? OnAssetDropped` | 1400 | summary>资产放置事件。</summary> |
| `Vector3 HoverWorldPosition` | 1403 | summary>拖拽悬停位置 (世界坐标)。</summary> |
| `Vector2 HoverScreenPosition` | 1405 | summary>拖拽悬停位置 (屏幕坐标)。</summary> |
| `static readonly HashSet<string> SupportedAssetTypes = new(StringComparer.OrdinalIgnoreCase)` | 1408 | summary>支持的拖放资产类型。</summary> |
| `DragDropManager(AssetDatabase assets, LevelEditorUndoSystem undo)` | 1413 |  |
| `void BeginDrag(string assetPath, string assetType)` | 1420 | summary>开始拖拽。</summary> |
| `void UpdateDragPosition(Vector2 screenPos, Vector3 worldPos)` | 1431 | summary>更新拖拽位置。</summary> |
| `bool HandleDrop(Vector3 worldPosition, Func<string, Vector3, Vector2, Ray>? screenToWorldRay = null)` | 1438 | summary>处理放置。</summary> |
| `void EndDrag()` | 1471 | summary>结束拖拽。</summary> |
| `static bool IsSupportedAssetType(string type)` | 1481 | summary>检查资产类型是否支持拖放。</summary> |

#### `YamaEngine.Editor.LevelEditor.LevelEditorPieStateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1493`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / Play-In-Editor (PIE) 状态机: 管理编辑/运行/暂停/恢复之间的转换。 / 进入 Playing 前快照编辑器场景; 退出时恢复。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PieState State` | 1495 |  |
| `event Action<PieState, PieState>? OnStateChanged` | 1496 |  |
| `float PlayTime` | 1503 | summary>PIE 运行时长 (秒)。</summary> |
| `ulong FrameCount` | 1505 | summary>PIE 帧计数。</summary> |
| `LevelEditorPieStateMachine(AssetDatabase assets, EntityComponentSystem ecs)` | 1510 |  |
| `bool IsPlaying` | 1516 |  |
| `bool IsPaused` | 1517 |  |
| `bool IsEditing` | 1518 |  |
| `void Play()` | 1521 | summary>开始运行。</summary> |
| `void Pause()` | 1532 | summary>暂停。</summary> |
| `void Resume()` | 1539 | summary>恢复运行。</summary> |
| `void StepFrame()` | 1546 | summary>单步一帧。</summary> |
| `void Stop()` | 1554 | summary>停止运行, 恢复编辑器场景。</summary> |
| `void Update(float dt)` | 1563 | summary>每帧更新 (仅在 Playing 状态)。</summary> |
| `Guid Id` | 1600 |  |
| `string? Name` | 1601 |  |
| `float[]? Pos` | 1602 |  |
| `float[]? Rot` | 1603 |  |
| `float[]? Scl` | 1604 |  |
| `string? MeshAssetPath` | 1605 |  |
| `float[]? BaseColor` | 1606 |  |
| `float Metallic` | 1607 |  |
| `float Roughness` | 1608 |  |
| `int Layer` | 1609 |  |
| `bool IsVisible` | 1610 |  |

#### `YamaEngine.Editor.LevelEditor.EditorPreferences`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1662`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 编辑器偏好设置: 持久化的用户配置, 包括网格/捕捉/快捷键/视口/PIE 等。 / 支持 JSON 序列化/反序列化到磁盘。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GridSize` | 1665 |  |
| `int GridHalfExtent` | 1666 |  |
| `bool ShowGrid` | 1667 |  |
| `bool ShowWorldAxes` | 1668 |  |
| `bool SnapToGrid` | 1669 |  |
| `float SnapValue` | 1670 |  |
| `float SnapAngleValue` | 1671 |  |
| `float SnapScaleValue` | 1672 |  |
| `float FieldOfView` | 1675 |  |
| `float NearClip` | 1676 |  |
| `float FarClip` | 1677 |  |
| `float CameraMoveSpeed` | 1678 |  |
| `float CameraBoostMultiplier` | 1679 |  |
| `float CameraLookSensitivity` | 1680 |  |
| `bool HighlightSelected` | 1683 |  |
| `float OutlineWidth` | 1684 |  |
| `bool ShowSelectionBounds` | 1685 |  |
| `bool ShowGizmo` | 1686 |  |
| `float GizmoSize` | 1687 |  |
| `bool AutoSaveBeforePlay` | 1690 |  |
| `float MaxPlayTime` | 1691 |  |
| `bool ShowPIEOverlay` | 1692 |  |
| `float AutoSaveInterval` | 1695 |  |
| `int MaxAutoSaveBackups` | 1696 |  |
| `string ThemeName` | 1699 |  |
| `float UILayerOpacity` | 1700 |  |
| `float OutlinerSplitRatio` | 1701 |  |
| `float InspectorSplitRatio` | 1702 |  |
| `Dictionary<string, string> KeyBindings` | 1705 |  |
| `string PreferencesFilePath` | 1728 |  |
| `event Action? OnPreferencesChanged` | 1731 | summary>偏好设置变更事件。</summary> |
| `void ApplyKeyBindings(CommandRegistry registry, EditorContext ctx)` | 1734 | summary>应用快捷键绑定到命令注册表。</summary> |
| `bool SaveToFile(string? path = null)` | 1740 | summary>保存到 JSON 文件。</summary> |
| `bool LoadFromFile(string? path = null)` | 1758 | summary>从 JSON 文件加载。</summary> |

#### `YamaEngine.Editor.LevelEditor.LevelEditorClipboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1817`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 编辑器剪贴板: 支持复制/剪切/粘贴/实例化, 维护内部剪贴板数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasContent` | 1827 | summary>剪贴板是否有内容。</summary> |
| `int Count` | 1829 | summary>剪贴板中的对象数量。</summary> |
| `event Action? OnClipboardChanged` | 1832 | summary>剪贴板变更事件。</summary> |
| `LevelEditorClipboard(AssetDatabase assets, LevelEditorUndoSystem undo)` | 1834 |  |
| `void Copy(IEnumerable<SceneObject> selection)` | 1841 | summary>复制。</summary> |
| `void Cut(IEnumerable<SceneObject> selection)` | 1854 | summary>剪切。</summary> |
| `List<SceneObject> Paste(Vector3? position = null)` | 1866 | summary>粘贴。</summary> |
| `void Clear()` | 1894 | summary>清空剪贴板。</summary> |

#### `YamaEngine.Editor.LevelEditor.ToolbarManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:1932`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 工具栏管理器: 管理当前活动工具、工具切换、快捷键绑定。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LevelEditorTool? CurrentTool` | 1937 |  |
| `LevelEditorMode CurrentMode` | 1938 |  |
| `event Action<LevelEditorMode, LevelEditorMode>? OnToolChanged` | 1940 |  |
| `void RegisterTool(LevelEditorTool tool)` | 1942 |  |
| `bool SwitchTo(LevelEditorMode mode)` | 1950 |  |
| `bool SwitchByShortcut(string key)` | 1964 |  |
| `void HandleKeyEvent(EditorKeyEvent e)` | 1972 |  |
| `void HandleMouseEvent(EditorMouseEvent e)` | 1981 |  |
| `void Update(float dt)` | 1986 |  |
| `void RenderOverlay(ToolRenderContext ctx)` | 1991 |  |
| `T? GetTool<T>(LevelEditorMode mode) where T : LevelEditorTool` | 1996 |  |
| `IReadOnlyDictionary<LevelEditorMode, LevelEditorTool> GetAllTools()` | 2003 |  |
| `void InitializeDefaults()` | 2006 | summary>使用默认工具集初始化。</summary> |

#### `YamaEngine.Editor.LevelEditor.LevelEditorCore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/LevelEditorCore.cs:2027`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 关卡编辑器核心: 顶层控制器, 聚合所有子系统: / 工具栏 / 撤销重做 / 剪贴板 / 层级树 / 拖放 / PIE / 偏好设置

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly LevelEditorUndoSystem UndoSystem = new()` | 2034 |  |
| `readonly LevelEditorClipboard Clipboard` | 2035 |  |
| `readonly HierarchyTreeManager Hierarchy` | 2036 |  |
| `readonly DragDropManager DragDrop` | 2037 |  |
| `readonly LevelEditorPieStateMachine Pie` | 2038 |  |
| `readonly EditorPreferences Preferences = new()` | 2039 |  |
| `readonly ToolbarManager Toolbar = new()` | 2040 |  |
| `LevelEditorMode CurrentMode` | 2043 | summary>当前编辑器模式。</summary> |
| `LevelEditorTool? CurrentTool` | 2045 | summary>当前活动工具。</summary> |
| `string CurrentSceneName` | 2048 | summary>当前场景名称。</summary> |
| `string CurrentScenePath` | 2050 | summary>当前场景文件路径。</summary> |
| `bool IsDirty` | 2052 | summary>场景是否被修改。</summary> |
| `event Action<LevelEditorMode, LevelEditorMode>? OnModeChanged` | 2055 | summary>模式变更事件。</summary> |
| `event Action<bool>? OnDirtyChanged` | 2057 | summary>场景脏标记变更事件。</summary> |
| `event Action<PieState, PieState>? OnPieStateChanged` | 2059 | summary>PIE 状态变更事件。</summary> |
| `LevelEditorCore(AssetDatabase assets, EntityComponentSystem ecs)` | 2063 |  |
| `void Update(float dt)` | 2099 | summary>每帧更新。</summary> |
| `void HandleMouseEvent(EditorMouseEvent e)` | 2106 | summary>处理鼠标事件。</summary> |
| `void HandleKeyEvent(EditorKeyEvent e)` | 2113 | summary>处理键盘事件 (含全局快捷键)。</summary> |
| `void ExecuteCommand(IEditorCommand cmd)` | 2177 | summary>执行命令。</summary> |
| `void BeginTransaction(string description)` | 2184 | summary>开始事务。</summary> |
| `void CommitTransaction()` | 2190 | summary>提交事务。</summary> |
| `void RollbackTransaction()` | 2197 | summary>回滚事务。</summary> |
| `bool Undo()` | 2203 | summary>撤销。</summary> |
| `bool Redo()` | 2211 | summary>重做。</summary> |
| `void Copy()` | 2223 | summary>复制选中对象。</summary> |
| `void Cut()` | 2230 | summary>剪切选中对象。</summary> |
| `void Paste()` | 2238 | summary>粘贴。</summary> |
| `void Duplicate()` | 2251 | summary>复制 (Duplicate) 选中对象。</summary> |
| `void Delete()` | 2272 | summary>删除选中对象。</summary> |
| `void SelectAll()` | 2285 | summary>全选。</summary> |
| `void NewScene(string name = "Untitled")` | 2295 | summary>新建场景。</summary> |
| `bool LoadScene(string path)` | 2307 | summary>加载场景。</summary> |
| `bool SaveScene()` | 2320 | summary>保存场景。</summary> |
| `bool SaveSceneAs(string path)` | 2334 | summary>另存为。</summary> |
| `SceneObject? CreateObject(string name, string meshType, Vector3 position)` | 2348 | summary>创建对象。</summary> |
| `void TogglePie()` | 2362 | summary>切换 PIE 模式。</summary> |
| `void LoadPreferences()` | 2373 | summary>加载偏好设置。</summary> |
| `void SavePreferences()` | 2376 | summary>保存偏好设置。</summary> |
| `bool HandleDragDrop(string assetPath, Vector3 worldPosition)` | 2383 | summary>处理拖放放置。</summary> |
| `void Dispose()` | 2401 |  |

### 源文件 `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs`

该文件 445 行；下列 12 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.LevelEditor.PrefabInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>预制体实例: 运行时/编辑器中的预制体实例数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid InstanceId` | 29 | summary>实例 ID。</summary> |
| `string SourcePrefabGuid` | 31 | summary>源预制体 GUID。</summary> |
| `string SourcePrefabPath` | 33 | summary>源预制体资产路径。</summary> |
| `bool IsNested` | 35 | summary>是否为嵌套预制体实例。</summary> |
| `readonly List<PrefabOverrideEntry> Overrides = new()` | 38 | summary>覆盖列表。</summary> |
| `readonly List<PrefabNestedInstance> NestedInstances = new()` | 40 | summary>嵌套预制体实例列表。</summary> |
| `Vector3 Position` | 43 | summary>实例世界位置。</summary> |
| `Quaternion Rotation` | 45 | summary>实例旋转。</summary> |
| `Vector3 Scale` | 47 | summary>实例缩放。</summary> |
| `bool IsLoadedInScene` | 50 | summary>是否已加载到场景。</summary> |
| `void AddOverride(string propertyPath, string originalValue, string overrideValue)` | 53 | summary>添加属性覆盖。</summary> |
| `bool RemoveOverride(string propertyPath)` | 66 | summary>移除属性覆盖 (恢复原始值)。</summary> |
| `bool HasOverride(string propertyPath)` | 72 | summary>检查是否有指定路径的覆盖。</summary> |
| `PrefabOverrideEntry GetOverride(string propertyPath)` | 76 | summary>获取指定路径的覆盖。</summary> |
| `IEnumerable<string> GetOverriddenPaths()` | 80 | summary>获取所有被覆盖的属性路径。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabOverrideEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>属性覆盖条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PropertyPath` | 90 | summary>属性路径 (格式 "Root.Child[0].Position")。</summary> |
| `string OriginalValue` | 92 | summary>原始值 (序列化 JSON)。</summary> |
| `string OverrideValue` | 94 | summary>覆盖值 (序列化 JSON)。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabNestedInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>嵌套预制体实例: 预制体内部的子预制体引用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid NestedInstanceId` | 105 | summary>嵌套实例 ID。</summary> |
| `string NestedPrefabGuid` | 107 | summary>嵌套预制体 GUID。</summary> |
| `string ParentPath` | 109 | summary>父对象中的属性路径 (挂载点)。</summary> |
| `Vector3 LocalPosition` | 111 | summary>局部位置偏移。</summary> |
| `Quaternion LocalRotation` | 113 | summary>局部旋转偏移。</summary> |
| `Vector3 LocalScale` | 115 | summary>局部缩放。</summary> |
| `readonly List<PrefabOverrideEntry> Overrides = new()` | 118 | summary>嵌套实例自身的覆盖。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabEditModeController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>预制体编辑模式: 双击预制体进入独立编辑环境。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsActive` | 129 | summary>是否处于预制体编辑模式。</summary> |
| `string EditingPrefabPath` | 132 | summary>当前编辑的预制体路径。</summary> |
| `string EditingPrefabGuid` | 134 | summary>当前编辑的预制体 GUID。</summary> |
| `readonly Dictionary<string, PrefabOverrideEntry> EditOverrides = new()` | 137 | summary>编辑模式下的覆盖记录。</summary> |
| `event Action<string> OnEnterEditMode` | 140 | summary>进入编辑模式事件。</summary> |
| `event Action<bool> OnExitEditMode; // bool = applied` | 142 | summary>退出编辑模式事件。</summary> |
| `void Enter(string prefabPath, string prefabGuid)` | 145 | summary>进入预制体编辑模式。</summary> |
| `void ExitAndApply()` | 156 | summary>退出预制体编辑模式 (应用变更)。</summary> |
| `void ExitAndDiscard()` | 165 | summary>退出预制体编辑模式 (放弃变更)。</summary> |
| `void RecordEditOverride(string path, string original, string overrideValue)` | 174 | summary>记录编辑覆盖。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 预制体更新传播器: 当源预制体被修改后, 将变更传播到所有已注册实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, int> OnPropagationComplete` | 198 | summary>更新传播事件。</summary> |
| `void RegisterInstance(PrefabInstance instance)` | 201 | summary>注册实例。</summary> |
| `void UnregisterInstance(Guid instanceId)` | 210 | summary>注销实例。</summary> |
| `IReadOnlyList<PrefabInstance> GetInstances(string prefabGuid)` | 217 | summary>获取预制体的所有实例。</summary> |
| `int PropagateChanges(string prefabGuid)` | 228 | summary> |
| `void Clear()` | 245 | summary>清除注册表。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabOverrideExtractor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:255`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 覆盖提取器: 从实例的修改创建新的预制体变体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ExtractToVariant(` | 258 | summary>提取覆盖到新变体。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabVariant`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>预制体变体描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 287 | summary>变体 GUID。</summary> |
| `string Name` | 289 | summary>变体名称。</summary> |
| `string ParentPrefabGuid` | 291 | summary>父预制体 GUID。</summary> |
| `readonly List<PrefabOverrideEntry> Overrides = new()` | 293 | summary>变体覆盖列表。</summary> |
| `readonly List<string> AddedObjects = new()` | 295 | summary>变体添加的对象 (额外对象, 父预制体中没有)。</summary> |
| `readonly List<string> RemovedObjects = new()` | 297 | summary>变体移除的对象 (父预制体中有但变体中删除)。</summary> |
| `string AssetPath` | 299 | summary>变体资产路径。</summary> |
| `void AddOverride(string path, string value)` | 302 | summary>添加覆盖。</summary> |
| `void MarkObjectAdded(string objectPath)` | 313 | summary>标记添加的对象。</summary> |
| `void MarkObjectRemoved(string objectPath)` | 321 | summary>标记移除的对象。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabPacker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>预制体打包器: 将场景对象打包为预制体资产。</summary>

#### `YamaEngine.Editor.LevelEditor.PackMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>打包模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Pack(` | 348 | summary>将场景对象打包为预制体。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabUnpacker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:369`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>预制体解包器: 将预制体实例解包为普通场景对象。</summary>

#### `YamaEngine.Editor.LevelEditor.UnpackMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>解包模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool Unpack(` | 381 | summary>将预制体实例解包为普通场景对象。</summary> |

#### `YamaEngine.Editor.LevelEditor.PrefabWorkflowManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 预制体工作流管理器: 聚合编辑模式/传播/提取/变体/打包解包。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PrefabEditModeController EditMode` | 410 | summary>编辑模式控制器。</summary> |
| `PrefabUpdatePropagator Propagator` | 412 | summary>更新传播器。</summary> |
| `PrefabOverrideExtractor Extractor` | 414 | summary>覆盖提取器。</summary> |
| `readonly List<PrefabInstance> AllInstances = new()` | 417 | summary>所有已注册的预制体实例。</summary> |
| `event Action OnStateChanged` | 420 | summary>工作流状态变更事件。</summary> |
| `void RegisterInstance(PrefabInstance instance)` | 423 | summary>注册新实例。</summary> |
| `void UnregisterInstance(Guid instanceId)` | 432 | summary>注销实例。</summary> |
| `string CreateVariantFromInstance(PrefabInstance instance, string variantName, string outputPath)` | 440 | summary>从实例提取覆盖创建变体。</summary> |

### 源文件 `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs`

该文件 482 行；下列 12 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.LevelEditor.QuickAction`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>快速操作类型。</summary>

#### `YamaEngine.Editor.LevelEditor.QuickActionButton`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>快速操作按钮。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QuickAction Action` | 49 | summary>操作类型。</summary> |
| `string Label` | 51 | summary>显示文本。</summary> |
| `string Tooltip` | 53 | summary>工具提示。</summary> |
| `string Shortcut` | 55 | summary>快捷键 (显示用)。</summary> |
| `bool IsEnabled` | 57 | summary>是否可用。</summary> |
| `bool IsVisible` | 59 | summary>是否可见。</summary> |
| `event Action OnClick` | 62 | summary>点击回调。</summary> |
| `QuickActionButton(QuickAction action, string label)` | 64 |  |
| `void Click()` | 71 | summary>触发点击。</summary> |

#### `YamaEngine.Editor.LevelEditor.QuickActionsBar`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>快速操作栏。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<QuickActionButton> Buttons = new()` | 78 | summary>所有操作按钮。</summary> |
| `event Action<QuickAction> OnActionExecuted` | 81 | summary>操作执行事件 (统一出口, 供编辑器主循环消费)。</summary> |
| `void InitializeDefaults()` | 84 | summary>初始化默认按钮。</summary> |

#### `YamaEngine.Editor.LevelEditor.AlignAxis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>对齐轴向。</summary>

#### `YamaEngine.Editor.LevelEditor.AlignTools`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>对齐工具: 对选中对象执行对齐操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void AlignX(List<Vector3> positions, AlignAxis mode)` | 124 | summary>沿 X 轴对齐 (最小/最大/中心)。</summary> |
| `static void AlignY(List<Vector3> positions, AlignAxis mode)` | 135 | summary>沿 Y 轴对齐。</summary> |
| `static void AlignZ(List<Vector3> positions, AlignAxis mode)` | 146 | summary>沿 Z 轴对齐。</summary> |

#### `YamaEngine.Editor.LevelEditor.DistributeDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>分布方向。</summary>

#### `YamaEngine.Editor.LevelEditor.DistributeTools`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>分布工具: 均匀分布选中对象。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Distribute(List<Vector3> positions, DistributeDirection direction)` | 194 | summary>均匀分布选中对象。</summary> |

#### `YamaEngine.Editor.LevelEditor.TransformAlignType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>变换对齐类型。</summary>

#### `YamaEngine.Editor.LevelEditor.TransformAlignTools`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:249`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>变换对齐工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 SnapToGround(Vector3 position, float groundY = 0f)` | 252 | summary>将对象吸附到地面。</summary> |
| `static Quaternion AlignToNormal(Vector3 normal)` | 258 | summary>对齐旋转到表面法线。</summary> |
| `static Quaternion AlignToCamera(Vector3 objectPosition, Vector3 cameraPosition)` | 275 | summary>对齐对象的 Z 轴朝向摄像机。</summary> |
| `static void AlignToTransform(` | 285 | summary>对齐到目标变换。</summary> |

#### `YamaEngine.Editor.LevelEditor.CommandEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>命令条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 316 | summary>命令 ID。</summary> |
| `string Name` | 318 | summary>命令名称。</summary> |
| `string Description` | 320 | summary>命令描述。</summary> |
| `string Shortcut` | 322 | summary>快捷键。</summary> |
| `string Category` | 324 | summary>分类标签。</summary> |
| `event Action OnExecute` | 326 | summary>命令执行回调。</summary> |
| `void Execute()` | 329 | summary>执行命令。</summary> |

#### `YamaEngine.Editor.LevelEditor.CommandPalette`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>命令面板: 快捷搜索和执行命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action OnCommandsChanged` | 339 | summary>命令注册变更事件。</summary> |
| `bool IsOpen` | 342 | summary>是否打开。</summary> |
| `string SearchQuery` | 345 | summary>搜索查询。</summary> |
| `event Action<CommandEntry> OnBeforeExecute` | 348 | summary>命令执行前事件。</summary> |
| `void RegisterCommand(CommandEntry command)` | 351 | summary>注册命令。</summary> |
| `List<CommandEntry> Search(string query)` | 358 | summary>搜索命令 (按名称/描述/快捷键/分类)。</summary> |
| `bool ExecuteCommand(string commandId)` | 378 | summary>执行命令。</summary> |
| `CommandEntry FindByShortcut(string shortcut)` | 388 | summary>按快捷键查找命令。</summary> |
| `void Open()` | 395 | summary>打开面板。</summary> |
| `void Close()` | 402 | summary>关闭面板。</summary> |

#### `YamaEngine.Editor.LevelEditor.QuickActionsBarManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/QuickActionsBar.cs:412`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 快速操作栏管理器: 聚合操作按钮/对齐/分布/变换对齐/命令面板。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QuickActionsBar ActionsBar` | 415 | summary>操作按钮栏。</summary> |
| `CommandPalette CommandPalette` | 417 | summary>命令面板。</summary> |
| `void Initialize()` | 420 | summary>初始化默认操作和命令。</summary> |
| `bool HandleShortcut(string shortcut)` | 471 | summary>处理快捷键, 返回是否被消费。</summary> |

### 源文件 `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs`

该文件 744 行；下列 20 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets`

#### `YamaEngine.Editor.LevelEditor.SceneEditor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>场景编辑器: 场景操作的上下文和入口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SceneName` | 33 | summary>场景名称。</summary> |
| `SceneBookmarkManager Bookmarks` | 36 | summary>书签管理器。</summary> |
| `SceneSnapshotManager Snapshots` | 38 | summary>快照管理器。</summary> |
| `SceneUndoStack UndoStack` | 40 | summary>撤销/重做栈。</summary> |
| `event Action OnSceneModified` | 43 | summary>场景已修改事件。</summary> |
| `void MarkModified()` | 46 | summary>通知场景已修改。</summary> |

#### `YamaEngine.Editor.LevelEditor.SceneBookmark`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>场景书签: 保存摄像机位置/朝向, 快速跳转。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 57 | summary>书签 ID。</summary> |
| `string Name` | 59 | summary>书签名称。</summary> |
| `Vector3 CameraPosition` | 61 | summary>摄像机位置。</summary> |
| `Vector3 CameraForward` | 63 | summary>摄像机朝向 (前向)。</summary> |
| `Vector3 CameraUp` | 65 | summary>摄像机上向。</summary> |
| `float FieldOfView` | 67 | summary>视场角。</summary> |
| `DateTime CreatedAt` | 69 | summary>创建时间。</summary> |
| `string ScreenshotPath` | 71 | summary>截图路径 (可选)。</summary> |
| `Matrix4x4 BuildViewMatrix()` | 74 | summary>构建视图矩阵。</summary> |

#### `YamaEngine.Editor.LevelEditor.SceneBookmarkManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>书签管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<SceneBookmark> Bookmarks = new()` | 84 | summary>所有书签。</summary> |
| `event Action OnBookmarksChanged` | 87 | summary>书签变更事件。</summary> |
| `SceneBookmark Add(string name, Vector3 position, Vector3 forward, float fov = 60f)` | 90 | summary>添加书签。</summary> |
| `bool Remove(Guid id)` | 105 | summary>删除书签。</summary> |
| `SceneBookmark FindByName(string name)` | 115 | summary>跳转到书签。</summary> |

#### `YamaEngine.Editor.LevelEditor.SceneSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>场景快照: 完整场景状态的序列化保存。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 127 | summary>快照 ID。</summary> |
| `string Name` | 129 | summary>快照名称。</summary> |
| `DateTime CreatedAt` | 131 | summary>创建时间。</summary> |
| `string SerializedData` | 133 | summary>序列化数据 (JSON)。</summary> |
| `int ObjectCount` | 135 | summary>对象数量 (快照时)。</summary> |
| `readonly List<ObjectSnapshotRecord> Records = new()` | 138 | summary>对象记录。</summary> |

#### `YamaEngine.Editor.LevelEditor.ObjectSnapshotRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>单个对象的快照记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ObjectId` | 144 |  |
| `string Name` | 145 |  |
| `float PosX, PosY, PosZ` | 146 |  |
| `float RotX, RotY, RotZ, RotW` | 147 |  |
| `float SclX, SclY, SclZ` | 148 |  |
| `int Layer` | 149 |  |
| `bool IsVisible` | 150 |  |
| `string MeshAssetPath` | 151 |  |

#### `YamaEngine.Editor.LevelEditor.SceneSnapshotManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>快照管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<SceneSnapshot> Snapshots = new()` | 158 | summary>所有快照。</summary> |
| `event Action OnSnapshotsChanged` | 161 | summary>快照变更事件。</summary> |
| `SceneSnapshot Create(string name, string serializedData, int objectCount)` | 164 | summary>创建快照。</summary> |
| `bool Remove(Guid id)` | 178 | summary>删除快照。</summary> |
| `static SceneDiff Compare(SceneSnapshot before, SceneSnapshot after)` | 188 | summary>比较两个快照的差异。</summary> |

#### `YamaEngine.Editor.LevelEditor.ChangeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>变更类型。</summary>

#### `YamaEngine.Editor.LevelEditor.ChangeRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>单个变更记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChangeType Type` | 214 | summary>变更类型。</summary> |
| `string ObjectName` | 216 | summary>对象名称。</summary> |
| `Guid ObjectId` | 218 | summary>对象 ID。</summary> |
| `string Description` | 220 | summary>变更描述。</summary> |
| `string PropertyPath` | 222 | summary>属性路径 (仅 PropertyChanged)。</summary> |
| `string OldValue` | 224 | summary>旧值 (序列化)。</summary> |
| `string NewValue` | 226 | summary>新值 (序列化)。</summary> |

#### `YamaEngine.Editor.LevelEditor.SceneDiff`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>场景差异: 两个快照间的变更列表。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<ChangeRecord> Changes = new()` | 233 | summary>变更列表。</summary> |
| `SceneSnapshot SnapshotA` | 235 | summary>快照 A (之前)。</summary> |
| `SceneSnapshot SnapshotB` | 237 | summary>快照 B (之后)。</summary> |
| `bool HasChanges` | 239 | summary>是否有变更。</summary> |
| `static SceneDiff Compare(SceneSnapshot before, SceneSnapshot after)` | 248 | summary>比较两个快照。</summary> |

#### `YamaEngine.Editor.LevelEditor.ISceneUndoAction`

- 类别：`public interface`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:336`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 可撤销操作接口。 / /summary>

#### `YamaEngine.Editor.LevelEditor.SceneUndoStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:349`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>场景撤销栈: 支持多级撤销/重做和事务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxUndoSteps` | 352 | summary>最大撤销步数 (0 = 无限)。</summary> |
| `bool CanUndo` | 360 | summary>是否可以撤销。</summary> |
| `bool CanRedo` | 362 | summary>是否可以重做。</summary> |
| `int UndoCount` | 364 | summary>撤销栈大小。</summary> |
| `int RedoCount` | 366 | summary>重做栈大小。</summary> |
| `event Action OnStackChanged` | 369 | summary>栈变更事件。</summary> |
| `void Execute(ISceneUndoAction action)` | 372 | summary>执行操作并压入撤销栈。</summary> |
| `bool Undo()` | 389 | summary>撤销。</summary> |
| `bool Redo()` | 400 | summary>重做。</summary> |
| `void Clear()` | 411 | summary>清除栈。</summary> |
| `void BeginTransaction()` | 421 | summary>开始事务 (所有操作合并为一个原子撤销步)。</summary> |
| `void CommitTransaction()` | 427 | summary>提交事务。</summary> |
| `void RollbackTransaction()` | 445 | summary>回滚事务 (丢弃所有缓冲操作)。</summary> |

#### `YamaEngine.Editor.LevelEditor.CompoundUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:480`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>复合操作: 将多个操作合并为一个原子操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 484 |  |
| `CompoundUndoAction(ISceneUndoAction[] actions)` | 486 |  |
| `void Do()` | 494 |  |
| `void Undo()` | 499 |  |
| `void Redo()` | 505 |  |

#### `YamaEngine.Editor.LevelEditor.MoveUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:516`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>移动操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 521 |  |
| `MoveUndoAction(object target, Vector3 before, Vector3 after)` | 523 |  |
| `void Do()` | 530 |  |
| `void Undo()` | 531 |  |
| `void Redo()` | 532 |  |

#### `YamaEngine.Editor.LevelEditor.RotateUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:545`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>旋转操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 550 |  |
| `RotateUndoAction(object target, Quaternion before, Quaternion after)` | 552 |  |
| `void Do()` | 559 |  |
| `void Undo()` | 560 |  |
| `void Redo()` | 561 |  |

#### `YamaEngine.Editor.LevelEditor.ScaleUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:574`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>缩放操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 579 |  |
| `ScaleUndoAction(object target, Vector3 before, Vector3 after)` | 581 |  |
| `void Do()` | 588 |  |
| `void Undo()` | 589 |  |
| `void Redo()` | 590 |  |

#### `YamaEngine.Editor.LevelEditor.CreateUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:603`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>创建对象操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 608 |  |
| `CreateUndoAction(Func<Assets.SceneObject> factory, Action<Assets.SceneObject> remover)` | 610 |  |
| `void Do()` | 616 |  |
| `void Undo()` | 622 |  |
| `void Redo()` | 623 |  |

#### `YamaEngine.Editor.LevelEditor.DeleteUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:627`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>删除对象操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 632 |  |
| `DeleteUndoAction(Assets.SceneObject target, Action<Assets.SceneObject> adder, Action<Assets.SceneObject> remover)` | 634 |  |
| `void Do()` | 641 |  |
| `void Undo()` | 642 |  |
| `void Redo()` | 643 |  |

#### `YamaEngine.Editor.LevelEditor.PropertyChangeUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:647`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>属性修改操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 653 |  |
| `PropertyChangeUndoAction(object target, string propertyPath, string oldValue, string newValue)` | 655 |  |
| `void Do()` | 663 |  |
| `void Undo()` | 664 |  |
| `void Redo()` | 665 |  |

#### `YamaEngine.Editor.LevelEditor.GroupUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:669`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>分组操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 675 |  |
| `GroupUndoAction(` | 677 |  |
| `void Do()` | 687 |  |
| `void Undo()` | 693 |  |
| `void Redo()` | 699 |  |

#### `YamaEngine.Editor.LevelEditor.ReparentUndoAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs:707`
- 继承/泛型尾缀：`: ISceneUndoAction`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>场景层级拖放操作: 改变对象的父级关系。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 713 |  |
| `ReparentUndoAction(Assets.SceneObject child, Assets.SceneObject newParent)` | 715 |  |
| `void Do()` | 723 |  |
| `void Undo()` | 732 |  |
| `void Redo()` | 742 |  |

### 源文件 `YamaEngine/Editor/LevelEditor/SelectionSystem.cs`

该文件 1322 行；下列 13 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.Editor.LevelEditor.SelectionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>选择模式。</summary>

#### `YamaEngine.Editor.LevelEditor.SelectionFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>选择过滤器: 按多种条件过滤可选中对象。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<string> AllowedTypes = new()` | 59 | summary>按类型名称过滤 (白名单, 空表示不过滤)。</summary> |
| `readonly List<int> AllowedLayers = new()` | 61 | summary>按层索引过滤 (白名单, 空表示不过滤)。</summary> |
| `readonly List<string> AllowedTags = new()` | 63 | summary>按标签过滤 (白名单, 空表示不过滤)。</summary> |
| `string NamePattern` | 65 | summary>按名称模式过滤 (支持通配符 *)。</summary> |
| `bool ExcludeHidden` | 68 | summary>是否过滤隐藏对象。</summary> |
| `bool ExcludeLocked` | 70 | summary>是否过滤锁定对象。</summary> |
| `bool IsEnabled` | 72 | summary>是否启用过滤。</summary> |
| `event Action OnFilterChanged` | 75 | summary>过滤器变更事件。</summary> |
| `bool Passes<T>(T obj, Func<T, string> getTypeName, Func<T, int> getLayer,` | 78 | summary>检查对象是否通过过滤。</summary> |
| `bool PassesSceneObject(SceneObject obj, ObjectVisibilityState vis)` | 107 | summary>对 SceneObject 的快捷过滤。</summary> |
| `void AddType(string typeName)` | 124 | summary>添加类型过滤。</summary> |
| `void RemoveType(string typeName)` | 135 | summary>移除类型过滤。</summary> |
| `void AddLayer(int layerIndex)` | 142 | summary>添加层过滤。</summary> |
| `void AddTag(string tag)` | 153 | summary>添加标签过滤。</summary> |
| `void Clear()` | 164 | summary>清除所有过滤条件。</summary> |
| `static bool MatchWildcard(string input, string pattern)` | 175 | summary>通配符匹配 (支持 * 和 ?)。</summary> |

#### `YamaEngine.Editor.LevelEditor.HighlightMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>高亮渲染模式。</summary>

#### `YamaEngine.Editor.LevelEditor.OutlineTechnique`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:226`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>轮廓线渲染技术。</summary>

#### `YamaEngine.Editor.LevelEditor.SelectionHighlight`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>选中高亮渲染配置与状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HighlightMode Mode` | 242 | summary>高亮模式。</summary> |
| `OutlineTechnique Technique` | 245 | summary>轮廓线渲染技术。</summary> |
| `Vector3 OutlineColor` | 248 | summary>选中对象轮廓颜色。</summary> |
| `float OutlineWidth` | 250 | summary>轮廓线宽度 (像素)。</summary> |
| `float PulseFrequency` | 252 | summary>轮廓脉冲频率 (Hz, 0=不脉冲)。</summary> |
| `Vector3 HoverColor` | 255 | summary>悬停对象颜色。</summary> |
| `float HoverOutlineWidth` | 257 | summary>悬停对象轮廓宽度。</summary> |
| `Vector3 ActiveColor` | 260 | summary>活动对象 (最后选中) 颜色。</summary> |
| `Vector3 InactiveColor` | 262 | summary>非活动选中颜色。</summary> |
| `float OverlayOpacity` | 265 | summary>颜色覆盖透明度 (0..1)。</summary> |
| `bool ShowBounds` | 268 | summary>是否启用包围盒显示。</summary> |
| `bool ShowGizmo` | 270 | summary>是否启用 Gizmo。</summary> |
| `bool ShowWireframeOverlay` | 272 | summary>是否启用线框叠加。</summary> |
| `float GetPulseIntensity(float time)` | 275 | summary>根据时间计算脉冲强度。</summary> |
| `Vector3 GetColor(bool isActive, bool isHovered)` | 282 | summary>根据选中状态获取颜色。</summary> |

#### `YamaEngine.Editor.LevelEditor.OutlineRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:297`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 轮廓线渲染器: 在 RHI 管线中渲染选中对象的高亮轮廓。 / 支持后处理边缘检测 / Stencil 两遍绘制 / 多Pass 放大缩小。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SelectionHighlight Highlight` | 303 | summary>高亮配置。</summary> |
| `bool Enabled` | 306 | summary>是否启用。</summary> |
| `readonly List<Guid> SelectedIds = new()` | 309 | summary>当前选中的对象 ID 列表 (用于渲染)。</summary> |
| `Guid HoveredId` | 311 | summary>当前悬停的对象 ID。</summary> |
| `OutlineRenderer(RHIDevice device)` | 319 |  |
| `void Resize(int width, int height)` | 325 | summary>按视口尺寸初始化/重建渲染缓冲。</summary> |
| `void Render(RHICommandList cmd, RHITexture sceneColor, float time)` | 340 | summary> |
| `List<(Vector3 a, Vector3 b, Vector3 color)> BuildSelectionBoundsLines(` | 408 | summary>添加选中的包围盒线段 (在叠加层绘制)。</summary> |
| `void Dispose()` | 451 |  |

#### `YamaEngine.Editor.LevelEditor.SelectionHistory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:466`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 选择历史: 记录每次选择的变更, 支持前后切换选择集 (Ctrl+Shift+Z/Y)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxHistory` | 472 | summary>最大历史条数 (0=无限)。</summary> |
| `bool CanGoForward` | 475 | summary>是否可以前进到下一次选择。</summary> |
| `bool CanGoBackward` | 477 | summary>是否可以回退到上一次选择。</summary> |
| `event Action<List<Guid>> OnHistoryNavigated` | 480 | summary>选择历史变更事件 (传出历史记录的选中 ID 列表, 供外部恢复选择)。</summary> |
| `void RecordSelection(List<Guid> selectedIds)` | 483 | summary>记录当前选择。</summary> |
| `bool GoBackward()` | 498 | summary>回退到上一次选择。</summary> |
| `bool GoForward()` | 507 | summary>前进到下一次选择。</summary> |
| `List<Guid> GetCurrent()` | 516 | summary>获取当前历史条目。</summary> |
| `int Count` | 522 | summary>获取历史条数。</summary> |
| `void Clear()` | 525 | summary>清除历史。</summary> |

#### `YamaEngine.Editor.LevelEditor.ObjectVisibilityState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:548`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>对象锁定/隐藏状态管理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<Guid, bool, bool> OnStateChanged` | 554 | summary>状态变更事件 (id, locked, hidden)。</summary> |
| `event Action OnBatchStateChanged` | 556 | summary>批量状态变更事件。</summary> |
| `void Lock(Guid id)` | 559 | summary>锁定对象 (不可选中/不可变换)。</summary> |
| `void Unlock(Guid id)` | 565 | summary>解锁对象。</summary> |
| `void Hide(Guid id)` | 571 | summary>隐藏对象 (不可见/不可拾取)。</summary> |
| `void Show(Guid id)` | 577 | summary>显示对象。</summary> |
| `void ToggleLock(Guid id)` | 583 | summary>切换锁定。</summary> |
| `void ToggleHide(Guid id)` | 589 | summary>切换隐藏。</summary> |
| `void LockAllExcept(IEnumerable<Guid> exceptIds)` | 595 | summary>批量锁定 (除指定外)。</summary> |
| `void ShowAll()` | 605 | summary>显示所有。</summary> |
| `void UnlockAll()` | 612 | summary>解锁所有。</summary> |
| `bool IsLocked(Guid id)` | 619 | summary>检查是否锁定。</summary> |
| `bool IsHidden(Guid id)` | 621 | summary>检查是否隐藏。</summary> |
| `bool IsSelectable(Guid id)` | 623 | summary>检查是否可选中 (未锁定且未隐藏)。</summary> |
| `bool IsVisible(Guid id)` | 625 | summary>检查是否可见 (未隐藏)。</summary> |
| `int LockedCount` | 628 | summary>获取锁定数量。</summary> |
| `int HiddenCount` | 630 | summary>获取隐藏数量。</summary> |

#### `YamaEngine.Editor.LevelEditor.OutlinerSync`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:638`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>Outliner 选择同步器: 选择系统与层级面板双向同步。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<List<Guid>> OnOutlinerSelectionChanged` | 641 | summary>通知 Outliner 当前选择已变更 (选择系统 -> Outliner)。</summary> |
| `event Action<List<Guid>, SelectionMode> OnOutlinerSelectRequested` | 643 | summary>从 Outliner 发起选择请求 (Outliner -> 选择系统)。</summary> |
| `event Action<Guid, bool> OnExpandStateChanged` | 645 | summary>通知 Outliner 展开状态变更。</summary> |
| `void NotifySelectionChanged(List<Guid> selectedIds)` | 651 | summary>通知 Outliner 更新 UI。</summary> |
| `void RequestSelection(List<Guid> ids, SelectionMode mode)` | 660 | summary>从 Outliner 发起选择请求。</summary> |
| `void NotifyExpandChanged(Guid id, bool expanded)` | 669 | summary>通知 Outliner 节点展开状态变更。</summary> |

#### `YamaEngine.Editor.LevelEditor.InspectorRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:680`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>属性面板显示请求参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid TargetId` | 683 | summary>目标对象 ID。</summary> |
| `string? ComponentType` | 685 | summary>目标组件类型 (null=显示对象本身)。</summary> |
| `string? PropertyPath` | 687 | summary>属性路径 (支持嵌套: Transform.Position.X)。</summary> |
| `bool FocusProperty` | 689 | summary>是否请求聚焦到该属性。</summary> |

#### `YamaEngine.Editor.LevelEditor.ComponentSelectionBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:697`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 组件选择桥接: 将选择系统的选中状态与属性面板 (Inspector) 联动。 / 选择对象时自动通知 Inspector 显示该对象的属性;

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<InspectorRequest> OnInspectorRequested` | 700 | summary>属性面板显示请求事件 (选择系统 -> Inspector)。</summary> |
| `event Action<Guid, string, object> OnPropertyValueChanged` | 702 | summary>属性面板值变更事件 (Inspector -> 选择系统/命令栈)。</summary> |
| `event Action<List<Guid>> OnMultiObjectInspectRequested` | 704 | summary>多对象对比选择事件。</summary> |
| `Guid ActiveObjectId` | 707 | summary>最后选中的对象 (Inspector 主显示目标)。</summary> |
| `readonly List<Guid> SelectedIds = new()` | 709 | summary>当前多选集合。</summary> |
| `void OnSelectionChanged(List<Guid> newSelection, Guid activeId)` | 712 | summary>当选择变更时, 通知 Inspector 更新。</summary> |
| `void InspectComponent(Guid objectId, string componentType)` | 748 | summary>请求 Inspector 显示指定组件的属性。</summary> |
| `void FocusOnProperty(Guid objectId, string propertyPath)` | 760 | summary>请求 Inspector 聚焦到指定属性。</summary> |
| `void NotifyPropertyChanged(Guid objectId, string propertyPath, object newValue)` | 772 | summary>通知属性值被修改 (由 Inspector 发起)。</summary> |

#### `YamaEngine.Editor.LevelEditor.SelectionListManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:786`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 选择列表管理器: 维护选中对象的有序列表, 支持快速查找/索引/枚举。 / 负责将 Guid 映射回 SceneObject 引用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<Guid> SelectedIds = new()` | 791 | summary>选中对象 ID 列表 (有序, 最后一个为 Active)。</summary> |
| `Guid ActiveId` | 793 | summary>Active 对象 ID (最后选中, Inspector 主目标)。</summary> |
| `int Count` | 796 | summary>选中数量。</summary> |
| `bool HasSelection` | 798 | summary>是否有选中。</summary> |
| `event Action<IReadOnlyList<Guid>> OnSelectionChanged` | 801 | summary>选择集合变更事件。</summary> |
| `event Action<Guid> OnActiveChanged` | 803 | summary>Active 对象变更事件。</summary> |
| `SelectionListManager(AssetDatabase assets)` | 805 |  |
| `List<SceneObject> GetSelectedObjects()` | 811 | summary>获取选中 SceneObject 列表。</summary> |
| `SceneObject? GetActiveObject()` | 823 | summary>获取 Active SceneObject。</summary> |
| `void SetSelection(List<Guid> ids)` | 830 | summary>替换选择。</summary> |
| `void AddToSelection(Guid id)` | 844 | summary>追加选择。</summary> |
| `void AddToSelection(IEnumerable<Guid> ids)` | 855 | summary>追加多个。</summary> |
| `void RemoveFromSelection(Guid id)` | 868 | summary>移除指定对象。</summary> |
| `void ToggleSelection(Guid id)` | 879 | summary>切换选择 (已选中则移除, 未选中则添加)。</summary> |
| `void Clear()` | 888 | summary>清空选择。</summary> |
| `bool Contains(Guid id)` | 896 | summary>检查是否包含。</summary> |
| `bool CanSelect(Guid id, ObjectVisibilityState vis)` | 899 | summary>检查对象是否可被选中 (非锁定/非隐藏)。</summary> |

#### `YamaEngine.Editor.LevelEditor.EnhancedSelectionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/SelectionSystem.cs:936`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 增强选择系统: 完整的选择管理器, 聚合: / 选择列表管理器 / 过滤器 / 高亮渲染 / 历史 / 锁定隐藏 / Outliner同步 / 组件联动

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly SelectionListManager ListManager` | 943 |  |
| `readonly SelectionFilter Filter = new()` | 944 |  |
| `readonly SelectionHighlight Highlight = new()` | 945 |  |
| `readonly OutlineRenderer? OutlineRenderer` | 946 |  |
| `readonly SelectionHistory History = new()` | 947 |  |
| `readonly ObjectVisibilityState Visibility = new()` | 948 |  |
| `readonly OutlinerSync OutlinerSync = new()` | 949 |  |
| `readonly ComponentSelectionBridge ComponentBridge = new()` | 950 |  |
| `event Action<List<Guid>> OnSelectionChanged` | 954 | summary>选择变更事件。</summary> |
| `event Action<Guid> OnHoverChanged` | 956 | summary>悬停对象变更事件。</summary> |
| `Guid HoveredId` | 962 | summary>当前悬停对象。</summary> |
| `int SelectionCount` | 976 | summary>选中数量。</summary> |
| `bool HasSelection` | 978 | summary>是否有选中。</summary> |
| `Guid ActiveId` | 980 | summary>Activity 对象 ID。</summary> |
| `IReadOnlyList<Guid> SelectedIds` | 982 | summary>选中 ID 列表 (只读)。</summary> |
| `EnhancedSelectionSystem(AssetDatabase assets, RHIDevice? device = null)` | 984 |  |
| `void Select(SelectionMode mode, List<Guid> candidateIds)` | 1014 | summary>执行选择操作。</summary> |
| `void SelectSingle(Guid id)` | 1059 | summary>单选 (替换当前)。</summary> |
| `void SelectAdd(Guid id)` | 1066 | summary>多选追加。</summary> |
| `void SelectToggle(Guid id)` | 1073 | summary>切换选择。</summary> |
| `void Clear()` | 1079 | summary>清空选择。</summary> |
| `void SelectAll()` | 1085 | summary>全选。</summary> |
| `void Invert()` | 1097 | summary>反选。</summary> |
| `void SelectByType(string typeName)` | 1109 | summary>按类型选择。</summary> |
| `void SelectByLayer(int layerIndex)` | 1121 | summary>按层选择。</summary> |
| `void SelectByNamePattern(string pattern)` | 1133 | summary>按名称模式选择 (通配符)。</summary> |
| `void UpdateHover(Guid hoveredId)` | 1150 | summary>更新悬停对象 (由射线拾取每帧调用)。</summary> |
| `void ClearHover()` | 1163 | summary>清除悬停。</summary> |
| `bool HistoryBack()` | 1175 | summary>选择历史回退 (Ctrl+Shift+Z)。</summary> |
| `bool HistoryForward()` | 1184 | summary>选择历史前进 (Ctrl+Shift+Y)。</summary> |
| `void RenderHighlights(RHICommandList cmd, RHITexture sceneColor, float time)` | 1197 | summary>渲染选中高亮 (在场景渲染后调用)。</summary> |
| `List<(Vector3 a, Vector3 b, Vector3 color)> GetSelectionBoundsLines(float time)` | 1210 | summary>获取选中包围盒线段 (叠加层绘制)。</summary> |
| `void Resize(int width, int height)` | 1218 | summary>按视口尺寸调整渲染缓冲。</summary> |
| `List<Guid> ComputeBoxSelection(` | 1230 | summary> |
| `List<Guid> ComputeBrushSelection(Vector2 center, float radius, List<Vector2> brushStroke)` | 1254 | summary> |
| `List<Guid> ComputeLassoSelection(` | 1279 | summary> |
| `static bool PointInPolygon(Vector2 point, List<Vector2> polygon)` | 1298 | summary>点在多边形内检测 (射线法)。</summary> |
| `void Dispose()` | 1315 |  |

### 源文件 `YamaEngine/Editor/LevelEditor/TerrainEditor.cs`

该文件 896 行；下列 15 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.LevelEditor.TerrainData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形数据容器: 高度图 + 权重图 + 法线图 + 孔洞掩码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 29 | summary>高度图宽度 (像素)。</summary> |
| `int Height` | 31 | summary>高度图高度 (像素)。</summary> |
| `float[] Heightmap` | 34 | summary>高度图 (16bit float, 归一化 0..1)。</summary> |
| `readonly List<byte[]> WeightMaps = new()` | 36 | summary>权重图列表 (每图层一张, R8 值 0..255)。</summary> |
| `Vector3[] NormalMap` | 38 | summary>法线图 (R8G8B8, 每顶点一个法线)。</summary> |
| `bool[] Holes` | 40 | summary>孔洞掩码 (true = 有孔/不渲染)。</summary> |
| `float WorldSizeX` | 43 | summary>世界空间 XZ 尺寸。</summary> |
| `float WorldSizeZ` | 45 | summary>世界空间 Z 尺寸。</summary> |
| `float HeightRange` | 47 | summary>高度范围 (高度图 0..1 映射到 -HeightRange..+HeightRange)。</summary> |
| `bool IsDirty` | 50 | summary>是否被修改 (脏标记)。</summary> |
| `event Action OnDataChanged` | 53 | summary>数据变更事件。</summary> |
| `TerrainData(int width, int height)` | 55 |  |
| `float GetHeight(int x, int y)` | 66 | summary>获取指定像素的高度 (归一化 0..1)。</summary> |
| `void SetHeight(int x, int y, float value)` | 69 | summary>设置指定像素的高度 (归一化 0..1)。</summary> |
| `float GetWorldHeight(int x, int y)` | 76 | summary>获取世界空间高度 (米)。</summary> |
| `Vector3 GetNormal(int x, int y)` | 82 | summary>获取法线。</summary> |
| `bool IsHole(int x, int y)` | 85 | summary>是否有孔。</summary> |
| `void SetHole(int x, int y, bool isHole)` | 88 | summary>设置孔洞。</summary> |
| `(int X, int Y) WorldToHeightmap(float worldX, float worldZ)` | 95 | summary>从世界坐标获取高度图索引。</summary> |
| `(float X, float Z) HeightmapToWorld(int hx, int hy)` | 103 | summary>从高度图索引获取世界坐标。</summary> |
| `void RecalculateNormals()` | 111 | summary>重新计算所有法线 (有限差分法)。</summary> |
| `void ClearDirty()` | 136 | summary>清除脏标记。</summary> |

#### `YamaEngine.Editor.LevelEditor.TerrainComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形组件: 管理 LOD、物理碰撞、渲染网格。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainData Data` | 154 | summary>关联的地形数据。</summary> |
| `Vector3 Position` | 156 | summary>世界位置。</summary> |
| `Quaternion Rotation` | 158 | summary>世界旋转。</summary> |
| `int LodCount` | 161 | summary>LOD 数量。</summary> |
| `int Lod0Resolution` | 163 | summary>LOD 0 的像素密度 (每 quad)。</summary> |
| `int LayerCount` | 166 | summary>图层数。</summary> |
| `readonly List<TerrainLayer> Layers = new()` | 168 | summary>图层列表。</summary> |
| `float[] LodDistances` | 171 | summary>LOD 切换距离 (每 LOD 一条)。</summary> |
| `bool PhysicsEnabled` | 174 | summary>是否启用碰撞体。</summary> |
| `int PhysicsDownsample` | 176 | summary>碰撞体降采样倍率。</summary> |
| `bool IsVisible` | 179 | summary>是否可见。</summary> |
| `TerrainComponent(TerrainData data)` | 181 |  |
| `TerrainLayer AddLayer(string name)` | 188 | summary>添加图层。</summary> |
| `bool RemoveLayer(int index)` | 200 | summary>移除图层。</summary> |
| `int CalculateLod(float distance)` | 214 | summary>根据到摄像机距离确定当前 LOD。</summary> |

#### `YamaEngine.Editor.LevelEditor.TerrainLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形图层: 管理单层材质/纹理参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 242 | summary>图层名称。</summary> |
| `int LayerIndex` | 244 | summary>图层索引。</summary> |
| `string DiffuseTexturePath` | 247 | summary>漫射纹理路径。</summary> |
| `string NormalTexturePath` | 249 | summary>法线纹理路径。</summary> |
| `string RoughnessTexturePath` | 251 | summary>粗糙度纹理路径。</summary> |
| `float TilingX` | 254 | summary>纹理平铺 X。</summary> |
| `float TilingY` | 256 | summary>纹理平铺 Y。</summary> |
| `float HeightScale` | 259 | summary>高度缩放 (用于 height-blend)。</summary> |
| `float HeightOffset` | 261 | summary>高度偏移。</summary> |
| `float Metallic` | 264 | summary>材质参数。</summary> |
| `float Roughness` | 265 |  |
| `Vector3 BaseColor` | 266 |  |
| `bool IsEnabled` | 269 | summary>是否启用。</summary> |
| `TerrainLayer(string name, int index)` | 271 |  |

#### `YamaEngine.Editor.LevelEditor.TerrainBrush`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:283`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形笔刷: 定义笔刷形状与强度分布。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BrushShape Shape` | 286 | summary>笔刷形状。</summary> |
| `float Radius` | 289 | summary>笔刷半径 (世界单位)。</summary> |
| `float Strength` | 291 | summary>笔刷强度。</summary> |
| `float Falloff` | 293 | summary>笔刷衰减系数。</summary> |
| `string MaskTexturePath` | 296 | summary>纹理遮罩路径 (可选)。</summary> |
| `bool Inverted` | 299 | summary>是否反转笔刷。</summary> |
| `float CalculateWeight(float distance)` | 302 | summary>计算指定距离处的笔刷权重 (0..1)。</summary> |
| `List<(int X, int Y, float Weight)> GetAffectedPixels(` | 322 | summary>获取笔刷影响半径内的像素坐标列表。</summary> |

#### `YamaEngine.Editor.LevelEditor.TerrainBrushMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形笔刷模式: 雕刻/绘制/噪声。</summary>

#### `YamaEngine.Editor.LevelEditor.SculptSubOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:367`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>雕刻子操作。</summary>

#### `YamaEngine.Editor.LevelEditor.TerrainNoiseType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>噪声类型。</summary>

#### `YamaEngine.Editor.LevelEditor.TerrainBrushModeBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:387`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 笔刷模式基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract TerrainBrushMode Mode` | 390 | summary>模式类型。</summary> |
| `abstract void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | 392 | summary>应用笔刷。</summary> |

#### `YamaEngine.Editor.LevelEditor.SculptBrushMode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:396`
- 继承/泛型尾缀：`: TerrainBrushModeBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>雕刻模式: 升高/降低/平滑/平坦。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TerrainBrushMode Mode` | 398 |  |
| `SculptSubOp SubOp` | 400 | summary>当前雕刻子操作。</summary> |
| `float FlattenTargetHeight` | 402 | summary>平坦化目标高度 (仅 Flatten)。</summary> |
| `override void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | 404 |  |

#### `YamaEngine.Editor.LevelEditor.PaintBrushMode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:444`
- 继承/泛型尾缀：`: TerrainBrushModeBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>图层绘制模式: 修改指定图层的权重。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TerrainBrushMode Mode` | 446 |  |
| `int TargetLayerIndex` | 448 | summary>目标图层索引。</summary> |
| `byte PaintValue` | 450 | summary>绘制值 (0..255)。</summary> |
| `override void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | 452 |  |

#### `YamaEngine.Editor.LevelEditor.NoiseBrushMode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:470`
- 继承/泛型尾缀：`: TerrainBrushModeBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>噪声生成模式: 程序化噪声地形生成。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override TerrainBrushMode Mode` | 472 |  |
| `TerrainNoiseType NoiseType` | 474 | summary>噪声类型。</summary> |
| `float Frequency` | 476 | summary>噪声频率 (尺度)。</summary> |
| `float Amplitude` | 478 | summary>噪声振幅。</summary> |
| `int Octaves` | 480 | summary>fBm 八度数。</summary> |
| `float Persistence` | 482 | summary>fBm 持久度。</summary> |
| `float Lacunarity` | 484 | summary>fBm 间隙度。</summary> |
| `override void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | 489 |  |

#### `YamaEngine.Editor.LevelEditor.TerrainBrushPreview`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:643`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 笔刷预览: 在视口中实时渲染笔刷轮廓和影响范围。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Visible` | 646 | summary>是否显示预览。</summary> |
| `Vector3 WorldPosition` | 649 | summary>预览世界位置。</summary> |
| `bool IsValid` | 651 | summary>是否在地面以下 (不显示)。</summary> |
| `List<(Vector3 A, Vector3 B)> BuildPreviewLines(float terrainHeight)` | 657 | summary>预览线段 (用于渲染叠加层)。</summary> |
| `TerrainBrushPreview(TerrainBrush brush)` | 686 |  |
| `void UpdatePosition(Vector3 worldPos, bool isValid)` | 692 | summary>更新预览位置。</summary> |

#### `YamaEngine.Editor.LevelEditor.TerrainLodNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:704`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形 LOD 节点 (四叉树)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 707 | summary>节点层级 (0 = 最高精度)。</summary> |
| `(int X, int Z) TileIndex` | 709 | summary>XZ 索引。</summary> |
| `(Vector3 Min, Vector3 Max) Bounds` | 711 | summary>包围盒 (世界空间)。</summary> |
| `int CurrentLod` | 713 | summary>当前 LOD 等级。</summary> |
| `TerrainLodNode[] Children` | 715 | summary>子节点 (Level+1)。</summary> |
| `TerrainLodNode(int level, (int, int) index)` | 717 |  |
| `void Subdivide()` | 724 | summary>细分节点 (创建 4 个子节点)。</summary> |
| `void Merge()` | 738 | summary>合并子节点。</summary> |
| `bool IsLeaf` | 744 | summary>是否为叶节点。</summary> |

#### `YamaEngine.Editor.LevelEditor.TerrainExportFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>地形导出格式。</summary>

#### `YamaEngine.Editor.LevelEditor.TerrainExporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Editor/LevelEditor/TerrainEditor.cs:767`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 地形导出器: 将地形数据导出为各种格式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool Export(TerrainData data, TerrainExportFormat format, string filePath)` | 770 | summary>导出地形数据到文件。</summary> |

### 源文件 `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs`

该文件 554 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.World`

#### `YamaEngine.Editor.LevelEditor.WorldStreamingGridEditorConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>世界分区编辑器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize` | 29 | summary>网格单元大小 (世界单位)。</summary> |
| `int LoadRadius` | 31 | summary>加载半径 (网格数)。</summary> |
| `int UnloadRadius` | 33 | summary>卸载半径 (网格数)。</summary> |
| `int MaxConcurrentLoads` | 35 | summary>最大同时加载数。</summary> |
| `int MaxActiveCells` | 37 | summary>最大活跃单元数。</summary> |
| `bool AsyncLoading` | 39 | summary>是否启用异步加载。</summary> |
| `float LodDistanceFactor` | 41 | summary>LOD 距离因子。</summary> |
| `HlodConfig Hlod` | 44 | summary>HLOD 配置。</summary> |
| `StreamingOptions ToStreamingOptions()` | 47 | summary>应用到 WorldStreamingGridSystem.StreamingOptions。</summary> |

#### `YamaEngine.Editor.LevelEditor.HlodConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>HLOD (Hierarchical Level of Detail) 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Lod0Distance` | 70 | summary>LOD 0 距离。</summary> |
| `float Lod1Distance` | 72 | summary>LOD 1 距离。</summary> |
| `float Lod2Distance` | 74 | summary>LOD 2 距离。</summary> |
| `float Lod3Distance` | 76 | summary>LOD 3 距离。</summary> |
| `bool EnableActorMerging` | 79 | summary>是否启用 Actor 自动合并。</summary> |
| `int MaxActorsPerCluster` | 81 | summary>每个 HLOD 集群最大 Actor 数。</summary> |
| `float SimplificationRatio` | 83 | summary>简化比例 (0..1, 0=不简化)。</summary> |
| `bool AutoGenerate` | 86 | summary>是否自动生成。</summary> |
| `event Action OnGenerateRequested` | 89 | summary>生成回调。</summary> |
| `void RequestGenerate()` | 92 | summary>请求 HLOD 生成。</summary> |
| `int GetLodLevel(float distance)` | 95 | summary>根据距离获取 LOD 等级。</summary> |

#### `YamaEngine.Editor.LevelEditor.PartitionCellVisualization`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>分区单元格可视化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ShowGridLines` | 112 | summary>是否显示网格线。</summary> |
| `bool ShowLoadStateColors` | 114 | summary>是否显示加载状态颜色。</summary> |
| `bool ShowContentStats` | 116 | summary>是否显示内容统计。</summary> |
| `Vector3 GridLineColor` | 118 | summary>网格线颜色。</summary> |
| `static readonly Dictionary<CellState, Vector3> StateColors = new()` | 121 | summary>加载状态颜色映射。</summary> |
| `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildCellGridLines(` | 131 | summary>构建单元格网格线段。</summary> |

#### `YamaEngine.Editor.LevelEditor.StreamingVolumeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>流式体积操作模式。</summary>

#### `YamaEngine.Editor.LevelEditor.StreamingVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 流式体积: 定义一个空间范围, 控制进入/离开时单元的加载/卸载行为。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 181 | summary>体积 ID。</summary> |
| `string Name` | 183 | summary>名称。</summary> |
| `Vector3 Position` | 185 | summary>世界位置。</summary> |
| `Vector3 BoxSize` | 187 | summary>盒体尺寸。</summary> |
| `float Priority` | 189 | summary>优先级。</summary> |
| `StreamingVolumeMode Mode` | 191 | summary>操作模式。</summary> |
| `bool IsEnabled` | 193 | summary>是否启用。</summary> |
| `float OverrideLoadRadius` | 195 | summary>加载半径覆盖 (0 = 使用全局设置)。</summary> |
| `bool Contains(Vector3 point)` | 198 | summary>判断一个世界坐标是否在体积内。</summary> |
| `List<(Vector3 A, Vector3 B)> BuildWireframe()` | 207 | summary>构建体积线框。</summary> |

#### `YamaEngine.Editor.LevelEditor.StreamingVolumeEditor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary>流式体积编辑器: 管理所有流式体积的创建/编辑/删除。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<StreamingVolume> Volumes = new()` | 234 | summary>所有流式体积。</summary> |
| `event Action OnVolumesChanged` | 237 | summary>体积变更事件。</summary> |
| `StreamingVolume Create(Vector3 position, Vector3 size)` | 240 | summary>创建新的流式体积。</summary> |
| `bool Remove(Guid id)` | 253 | summary>删除流式体积。</summary> |
| `List<StreamingVolume> GetActiveVolumesAt(Vector3 position)` | 263 | summary>获取指定位置的活跃体积列表。</summary> |

#### `YamaEngine.Editor.LevelEditor.LoadRangeDebugVisualizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:282`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 加载范围调试可视化: 在视口中显示加载/卸载范围球体和距离标注。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Visible` | 285 | summary>是否显示。</summary> |
| `Vector3 Viewpoint` | 288 | summary>视点位置。</summary> |
| `float LoadRadiusWorld` | 291 | summary>加载半径 (世界单位)。</summary> |
| `float UnloadRadiusWorld` | 293 | summary>卸载半径 (世界单位)。</summary> |
| `Vector3 LoadColor` | 296 | summary>加载区域颜色。</summary> |
| `Vector3 UnloadColor` | 298 | summary>卸载区域颜色。</summary> |
| `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildRangeCircles(float yPlane)` | 301 | summary>构建范围圈线段。</summary> |

#### `YamaEngine.Editor.LevelEditor.DataLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:345`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 数据层: 一组可独立加载/卸载的 Actor 集合, 支持分层世界构建。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 348 | summary>层 ID。</summary> |
| `string Name` | 350 | summary>层名称。</summary> |
| `bool IsLoaded` | 352 | summary>是否在编辑器中加载。</summary> |
| `bool IsVisible` | 354 | summary>是否在编辑器中可见。</summary> |
| `bool IsEditable` | 356 | summary>是否可编辑。</summary> |
| `readonly List<int> ActorIds = new()` | 358 | summary>层数据: Actor ID 列表。</summary> |
| `string LayerGroup` | 360 | summary>所属数据层组。</summary> |
| `DataLayer(string name)` | 362 |  |

#### `YamaEngine.Editor.LevelEditor.DataLayerEditor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:371`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 数据层编辑器: 管理所有数据层的创建/加载/可见性/编辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<DataLayer> Layers = new()` | 374 | summary>所有数据层。</summary> |
| `event Action OnLayersChanged` | 377 | summary>层数变更事件。</summary> |
| `DataLayer CreateLayer(string name)` | 380 | summary>创建新数据层。</summary> |
| `bool RemoveLayer(Guid id)` | 389 | summary>删除数据层。</summary> |
| `void SetLayerLoaded(Guid id, bool loaded)` | 399 | summary>设置层的加载状态。</summary> |
| `void ToggleLayerVisibility(Guid id)` | 410 | summary>切换层的可见性。</summary> |
| `void AddActorToLayer(Guid layerId, int actorId)` | 421 | summary>添加 Actor 到指定层。</summary> |
| `void RemoveActorFromLayer(Guid layerId, int actorId)` | 432 | summary>从层移除 Actor。</summary> |
| `List<DataLayer> GetLayersForActor(int actorId)` | 443 | summary>获取 Actor 所属的所有层。</summary> |

#### `YamaEngine.Editor.LevelEditor.WorldBoundary`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:460`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 世界边界: 定义关卡世界的有效范围, 对象超出边界时警告或约束。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 463 | summary>边界最小点。</summary> |
| `Vector3 Max` | 465 | summary>边界最大点。</summary> |
| `bool SoftClamp` | 467 | summary>是否启用软约束 (警告但不阻止)。</summary> |
| `bool HardClamp` | 469 | summary>是否启用硬约束 (阻止超出)。</summary> |
| `Vector3 Size` | 472 | summary>世界尺寸。</summary> |
| `Vector3 Center` | 474 | summary>世界中心。</summary> |
| `Vector3 ClampPosition(Vector3 position)` | 477 | summary>约束位置到边界内。</summary> |
| `bool IsInside(Vector3 position)` | 484 | summary>检查位置是否在边界内。</summary> |
| `bool IsOutside(Vector3 position, float tolerance = 0f)` | 492 | summary>检查位置是否超出边界 (带容差)。</summary> |
| `List<(Vector3 A, Vector3 B)> BuildWireframe()` | 500 | summary>构建边界线框。</summary> |

#### `YamaEngine.Editor.LevelEditor.WorldStreamingGridEditor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs:525`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.LevelEditor`
- 源码注释摘要：summary> / 世界分区编辑器: 聚合配置/可视化/体积/数据层/边界管理, / 供编辑器主循环调用更新和渲染。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorldStreamingGridEditorConfig Config` | 528 | summary>配置。</summary> |
| `PartitionCellVisualization CellVisualization` | 530 | summary>单元格可视化。</summary> |
| `StreamingVolumeEditor StreamingVolumeEditor` | 532 | summary>流式体积编辑器。</summary> |
| `LoadRangeDebugVisualizer LoadRangeDebug` | 534 | summary>加载范围调试可视化。</summary> |
| `DataLayerEditor DataLayerEditor` | 536 | summary>数据层编辑器。</summary> |
| `WorldBoundary Boundary` | 538 | summary>世界边界。</summary> |
| `event Action OnConfigChanged` | 541 | summary>配置变更事件。</summary> |
| `void ApplyConfig(World.WorldStreamingGridSystem partitionSystem)` | 544 | summary>应用配置到 WorldStreamingGridSystem。</summary> |
| `void Update(float dt)` | 552 | summary>每帧更新。</summary> |

### 源文件 `YamaEngine/Editor/MainEditorWindow.cs`

该文件 1315 行；下列 1 个类型声明。
文件级 using（14）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.Config`, `YamaEngine.ECS`, `YamaEngine.Editor.Panels`, `YamaEngine.Input`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.Editor.MainEditorWindow`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/MainEditorWindow.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>编辑器主窗口: 管理所有面板的布局、生命周期与通信。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorViewport Viewport` | 52 |  |
| `OutlinerPanel Outliner` | 59 |  |
| `InspectorPanel Inspector` | 60 |  |
| `ContentBrowserPanel ContentBrowser` | 61 |  |
| `ToolbarPanel Toolbar` | 62 |  |
| `ConsolePanel Console` | 63 |  |
| `StatsPanel Stats` | 64 |  |
| `CodeEditorPanel CodeEditor` | 65 |  |
| `TerrainEditorPanel TerrainEditor` | 66 |  |
| `ModelingPanel ModelingTool` | 67 |  |
| `AudioSettingsPanel AudioSettings` | 68 |  |
| `BlueprintEditorPanel BlueprintEditor` | 69 |  |
| `AnimGraphEditorPanel AnimGraphEditor` | 70 |  |
| `EditorAudioBridge? AudioBridge` | 73 | summary>编辑器音频桥（可注入，由宿主在创建窗口后设置；未设置时音频面板显示提示）。</summary> |
| `UnifiedEditorModeSystem ModeSystem` | 76 |  |
| `CommandRegistry Commands` | 81 |  |
| `EditorShortcutManager Shortcuts` | 82 |  |
| `EditorGizmo GizmoManager` | 83 |  |
| `DockSpace DockSpace` | 84 |  |
| `MainEditorWindow(EditorWorld world, InputSystem input)` | 113 |  |
| `void Initialize()` | 177 | summary>初始化: 注册命令 / 快捷键 / 创建 SRV / 应用主题。</summary> |
| `void Render(float dt)` | 216 | summary>每帧渲染编辑器 UI (由宿主程序调用)。</summary> |
| `void SaveLayout()` | 1026 |  |
| `void LoadLayout()` | 1040 |  |
| `void Dispose()` | 1310 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs`

该文件 262 行；下列 1 个类型声明。
文件级 using（5）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation`

#### `YamaEngine.Editor.Panels.AnimGraphEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs:26`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>动画蓝图编辑器面板: 状态图 + 参数面板 + 运行时预览。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationBlueprintAsset? CurrentAsset` | 29 | summary>当前打开的动画蓝图资产（null = 未打开）。</summary> |
| `Animator? PreviewAnimator` | 32 | summary>预览用 Animator（挂 Controller）。</summary> |
| `AnimatorController? PreviewController` | 35 | summary>预览用 AnimatorController（由资产构建）。</summary> |
| `AnimGraphEditorPanel(Skeleton? skeleton = null)` | 47 |  |
| `void SetSkeleton(Skeleton skeleton)` | 59 | summary>设置预览骨架。</summary> |
| `void RegisterClip(Guid id, AnimationClip clip)` | 62 | summary>注册剪辑（供 Build 的 resolveClip 解析）。</summary> |
| `void OpenAsset(AnimationBlueprintAsset asset)` | 68 | summary>打开动画蓝图资产。</summary> |
| `AnimationBlueprintAsset NewBlueprint(string name)` | 77 | summary>新建动画蓝图资产并打开。</summary> |
| `void BuildPreview()` | 87 | summary>从当前资产构建预览运行时（Animator + AnimatorController）。</summary> |
| `void SetFloat(string name, float value)` | 100 |  |
| `void SetBool(string name, bool value)` | 101 |  |
| `void SetInt(string name, int value)` | 102 |  |
| `void SetTrigger(string name)` | 103 |  |
| `void TickPreview(float deltaTime)` | 106 | summary>推进预览一帧。</summary> |
| `string PreviewState` | 114 | summary>当前预览状态名。</summary> |
| `int StateCount` | 117 | summary>状态数。</summary> |
| `int TransitionCount` | 120 | summary>转移数。</summary> |
| `int ParameterCount` | 123 | summary>参数数。</summary> |
| `override void OnDraw(EditorContext ctx)` | 127 |  |

### 源文件 `YamaEngine/Editor/Panels/AudioSettingsPanel.cs`

该文件 174 行；下列 1 个类型声明。
文件级 using（3）：`ImGuiNET`, `System.Numerics`, `YamaEngine.Audio`

#### `YamaEngine.Editor.Panels.AudioSettingsPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/AudioSettingsPanel.cs:22`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>音频设置面板: 后端选择器 + 音量 + SoundClass + 统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioSettingsPanel() : base("音频设置", "AudioSettings")` | 31 |  |
| `override void OnDraw(EditorContext ctx)` | 37 |  |

### 源文件 `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs`

该文件 207 行；下列 1 个类型声明。
文件级 using（4）：`ImGuiNET`, `System`, `System.Numerics`, `YamaEngine.VisualScript`

#### `YamaEngine.Editor.Panels.BlueprintEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/BlueprintEditorPanel.cs:23`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>蓝图编辑器面板: 节点画布 + 事件图表 + 蓝图类互操作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VisualScriptEditor Editor` | 26 | summary>蓝图编辑器核心（节点画布/连线/菜单/搜索/撤销/布局）。</summary> |
| `BlueprintAsset? CurrentAsset` | 29 | summary>当前打开的蓝图资产（null = 未打开）。</summary> |
| `string? LastCompileOutput` | 32 | summary>最近一次编译输出。</summary> |
| `bool LastCompileSuccess` | 35 | summary>最近一次编译是否成功。</summary> |
| `BlueprintEditorPanel() : base("蓝图编辑器", "BlueprintEditor")` | 43 |  |
| `void OpenAsset(BlueprintAsset asset)` | 52 | summary>打开蓝图资产（将事件图绑定到编辑器核心）。</summary> |
| `BlueprintAsset NewBlueprint(string name)` | 61 | summary>新建蓝图资产并打开。</summary> |
| `GraphNode? AddNode(string nodeType, Vector2 canvasPosition)` | 69 | summary>在当前图中添加节点（经 VisualScriptEditor，支持撤销）。</summary> |
| `void Compile()` | 75 | summary>触发编译预览。</summary> |
| `BlueprintInstance? InstantiateAndBeginPlay()` | 90 | summary>实例化当前蓝图并触发 BeginPlay（蓝图类互操作验证）。</summary> |
| `override void OnDraw(EditorContext ctx)` | 100 |  |

### 源文件 `YamaEngine/Editor/Panels/CodeEditorPanel.cs`

该文件 1577 行；下列 1 个类型声明。
文件级 using（7）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.CodeEditing`

#### `YamaEngine.Editor.Panels.CodeEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/CodeEditorPanel.cs:44`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 引擎内置代码编辑器面板。提供多文档编辑、语法高亮、智能补全、 / 编译反馈、搜索替换等完整代码编辑能力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath = string.Empty` | 51 |  |
| `string Content = string.Empty` | 52 |  |
| `string SavedContent = string.Empty` | 53 |  |
| `CodeLanguage Language = CodeLanguage.CSharp` | 54 |  |
| `bool ScrollPending` | 55 |  |
| `string Title` | 56 |  |
| `bool Modified` | 60 |  |
| `CodeEditorPanel() : base("代码编辑器", "CodeEditor")` | 161 |  |
| `override void OnDraw(EditorContext ctx)` | 172 |  |

### 源文件 `YamaEngine/Editor/Panels/ConsolePanel.cs`

该文件 231 行；下列 1 个类型声明。
文件级 using（8）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Editor`

#### `YamaEngine.Editor.Panels.ConsolePanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ConsolePanel.cs:25`
- 继承/泛型尾缀：`: EditorPanel, IEditorConsole`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConsolePanel() : base("控制台", "Console")` | 58 |  |
| `int Count` | 64 |  |
| `void AddLog(LogLevel level, string message, string category = "", string source = "")` | 71 |  |
| `void Clear()` | 89 |  |
| `override void OnDraw(EditorContext ctx)` | 96 |  |

### 源文件 `YamaEngine/Editor/Panels/ContentBrowserPanel.cs`

该文件 483 行；下列 2 个类型声明。
文件级 using（9）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Editor`

#### `YamaEngine.Editor.Panels.ContentBrowserPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ContentBrowserPanel.cs:27`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DraggingAssetPath` | 42 |  |
| `ContentBrowserPanel() : base("内容浏览器", "ContentBrowser")` | 60 |  |
| `override void Initialize(EditorContext ctx)` | 66 |  |
| `override void OnDraw(EditorContext ctx)` | 74 |  |

#### `YamaEngine.Editor.Panels.ThumbnailCache`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Editor/Panels/ContentBrowserPanel.cs:447`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector4 GetColor(AssetType type)` | 449 |  |
| `static string GetTag(AssetType type)` | 464 |  |

### 源文件 `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs`

该文件 653 行；下列 1 个类型声明。
文件级 using（6）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Editor.Panels.EcsHierarchyPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ECSHierarchyPanel.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / ECS 层级面板。以树形结构显示和编辑 ECS 中的所有实体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int>? OnEntityCreated` | 52 | summary>实体被创建后触发（参数为实体 ID）。</summary> |
| `event Action<int>? OnEntityDeleted` | 55 | summary>实体被删除后触发。</summary> |
| `event Action? OnSceneModified` | 58 | summary>场景被修改（需要标记 Dirty）。</summary> |
| `string Title` | 63 | summary>窗口标题。</summary> |
| `bool IsVisible` | 66 | summary>是否可见。</summary> |
| `EcsHierarchyPanel(EntityComponentSystem ecs, EcsSelectionState selection)` | 72 |  |
| `void Render()` | 83 | summary>渲染面板（由编辑器主循环每帧调用）。</summary> |
| `void HandleKeyboardShortcuts()` | 627 | summary>处理 Del 键删除选中实体。</summary> |

### 源文件 `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs`

该文件 225 行；下列 1 个类型声明。
文件级 using（5）：`ImGuiNET`, `System`, `System.IO`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Editor.Panels.EcsAssetDropHandler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsAssetDropHandler.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / ECS 资产拖放处理器。将 ContentBrowser 的资产拖放转换为 ECS 实体创建。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int>? OnEntityCreated` | 36 |  |
| `event Action? OnSceneModified` | 37 |  |
| `event Action<string>? OnRequestLoadScene` | 40 | summary>当需要加载场景文件时触发。上层应调用 SceneManager.LoadScene。</summary> |
| `EcsAssetDropHandler(` | 42 |  |
| `bool AcceptDrop()` | 56 | summary> |
| `int HandleAssetDrop(string path)` | 82 | summary> |

### 源文件 `YamaEngine/Editor/Panels/EcsCommands.cs`

该文件 597 行；下列 11 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Editor.Panels.EcsEntitySnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>ECS 实体完整快照，用于撤销/重做时恢复实体状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 37 | summary>实体名称。</summary> |
| `TransformComponent? Transform` | 40 | summary>变换组件。</summary> |
| `MeshComponent? Mesh` | 43 | summary>网格组件。</summary> |
| `LightComponent? Light` | 46 | summary>灯光组件。</summary> |
| `CameraComponent? Camera` | 49 | summary>相机组件。</summary> |
| `TagComponent? Tag` | 52 | summary>标签组件。</summary> |
| `RelationshipComponent? Relationship` | 55 | summary>父子关系组件。</summary> |
| `static EcsEntitySnapshot Capture(EntityComponentSystem ecs, int entityId)` | 58 | summary>从 ECS 捕获实体快照。</summary> |
| `void RestoreTo(EntityComponentSystem ecs, int entityId)` | 82 | summary>将快照恢复到指定实体（实体必须已存在）。</summary> |
| `int CreateAndRestore(EntityComponentSystem ecs)` | 95 | summary>创建新实体并应用快照。返回新实体 ID。</summary> |

#### `YamaEngine.Editor.Panels.EcsCreateEntityCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:117`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>创建 ECS 实体命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 124 |  |
| `int EntityId` | 126 |  |
| `EcsCreateEntityCommand(EntityComponentSystem ecs, EcsEntitySnapshot snapshot)` | 128 |  |
| `void Execute()` | 134 |  |
| `void Undo()` | 146 |  |
| `string Name` | 154 |  |
| `bool CanMergeWith(IEditorCommand next)` | 155 |  |
| `void Execute(EditorWorkspace workspace)` | 156 |  |
| `void Undo(EditorWorkspace workspace)` | 157 |  |

#### `YamaEngine.Editor.Panels.EcsDeleteEntityCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:165`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>删除 ECS 实体命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 172 |  |
| `EcsDeleteEntityCommand(EntityComponentSystem ecs, int entityId)` | 174 |  |
| `void Execute()` | 185 |  |
| `void Undo()` | 196 |  |
| `string Name` | 203 |  |
| `bool CanMergeWith(IEditorCommand next)` | 204 |  |
| `void Execute(EditorWorkspace workspace)` | 205 |  |
| `void Undo(EditorWorkspace workspace)` | 206 |  |

#### `YamaEngine.Editor.Panels.EcsSetComponentCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:216`
- 继承/泛型尾缀：`<T> : IEditorCommand where T : struct, IComponent`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 设置 ECS 组件值命令。记录修改前后的完整组件值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 224 |  |
| `EcsSetComponentCommand(EntityComponentSystem ecs, int entityId, T after, string fieldName = "")` | 226 |  |
| `void Execute()` | 235 |  |
| `void Undo()` | 246 |  |
| `string Name` | 257 |  |
| `bool CanMergeWith(IEditorCommand next)` | 258 |  |
| `void Execute(EditorWorkspace workspace)` | 259 |  |
| `void Undo(EditorWorkspace workspace)` | 260 |  |

#### `YamaEngine.Editor.Panels.EcsSetEntityNameCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:268`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>重命名 ECS 实体命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 275 |  |
| `EcsSetEntityNameCommand(EntityComponentSystem ecs, int entityId, string newName)` | 277 |  |
| `void Execute()` | 285 |  |
| `void Undo()` | 286 |  |
| `string Name` | 288 |  |
| `bool CanMergeWith(IEditorCommand next)` | 289 |  |
| `void Execute(EditorWorkspace workspace)` | 290 |  |
| `void Undo(EditorWorkspace workspace)` | 291 |  |

#### `YamaEngine.Editor.Panels.EcsSetTransformCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:299`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>修改 ECS 实体 Transform 命令（支持部分修改）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 306 |  |
| `EcsSetTransformCommand(EntityComponentSystem ecs, int entityId,` | 308 |  |
| `void Execute()` | 323 |  |
| `void Undo()` | 334 |  |
| `string Name` | 345 |  |
| `bool CanMergeWith(IEditorCommand next)` | 346 |  |
| `void Execute(EditorWorkspace workspace)` | 347 |  |
| `void Undo(EditorWorkspace workspace)` | 348 |  |

#### `YamaEngine.Editor.Panels.EcsSetParentCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:356`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>修改 ECS 实体父子关系命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 364 |  |
| `EcsSetParentCommand(EntityComponentSystem ecs, int childId, int newParentId)` | 366 |  |
| `void Execute()` | 382 |  |
| `void Undo()` | 383 |  |
| `string Name` | 418 |  |
| `bool CanMergeWith(IEditorCommand next)` | 419 |  |
| `void Execute(EditorWorkspace workspace)` | 420 |  |
| `void Undo(EditorWorkspace workspace)` | 421 |  |

#### `YamaEngine.Editor.Panels.EcsAddComponentCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:429`
- 继承/泛型尾缀：`<T> : IEditorCommand where T : struct, IComponent`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>添加 ECS 组件命令（Undo=移除组件）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 435 |  |
| `EcsAddComponentCommand(EntityComponentSystem ecs, int entityId, T component)` | 437 |  |
| `void Execute()` | 444 |  |
| `void Undo()` | 450 |  |
| `string Name` | 456 |  |
| `bool CanMergeWith(IEditorCommand next)` | 457 |  |
| `void Execute(EditorWorkspace workspace)` | 458 |  |
| `void Undo(EditorWorkspace workspace)` | 459 |  |

#### `YamaEngine.Editor.Panels.EcsRemoveComponentCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:467`
- 继承/泛型尾缀：`<T> : IEditorCommand where T : struct, IComponent`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>移除 ECS 组件命令（Undo=恢复组件）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 473 |  |
| `EcsRemoveComponentCommand(EntityComponentSystem ecs, int entityId)` | 475 |  |
| `void Execute()` | 482 |  |
| `void Undo()` | 488 |  |
| `string Name` | 494 |  |
| `bool CanMergeWith(IEditorCommand next)` | 495 |  |
| `void Execute(EditorWorkspace workspace)` | 496 |  |
| `void Undo(EditorWorkspace workspace)` | 497 |  |

#### `YamaEngine.Editor.Panels.EcsBatchCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:507`
- 继承/泛型尾缀：`: IEditorCommand`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 批量 ECS 命令。将多个命令打包为一个原子操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 511 |  |
| `EcsBatchCommand(string description, params IEditorCommand[] commands)` | 513 |  |
| `void Add(IEditorCommand command)` | 519 |  |
| `void Execute()` | 524 |  |
| `void Undo()` | 530 |  |
| `string Name` | 537 |  |
| `bool CanMergeWith(IEditorCommand next)` | 538 |  |
| `void Execute(EditorWorkspace workspace)` | 539 |  |
| `void Undo(EditorWorkspace workspace)` | 540 |  |

#### `YamaEngine.Editor.Panels.EcsCommandStackAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsCommands.cs:550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / ECS 命令栈适配器。为编辑器面板提供便捷的 Undo/Redo 调用接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool CanUndo` | 555 |  |
| `bool CanRedo` | 556 |  |
| `string UndoDescription` | 557 |  |
| `string RedoDescription` | 558 |  |
| `EcsCommandStackAdapter(EntityComponentSystem ecs, EditorCommandStack stack)` | 560 |  |
| `bool Undo()` | 566 |  |
| `bool Redo()` | 567 |  |
| `void Clear()` | 568 |  |
| `void Execute(IEditorCommand command)` | 570 |  |
| `void RecordNameChange(int entityId, string newName)` | 574 |  |
| `void RecordTransformChange(int entityId, TransformComponent newTransform)` | 577 |  |
| `void RecordComponentChange<T>(int entityId, T newValue, string fieldName = "") where T : struct, IComponent` | 581 |  |
| `void RecordDelete(int entityId)` | 584 |  |
| `int RecordCreate(EcsEntitySnapshot snapshot)` | 587 |  |
| `void RecordParentChange(int childId, int newParentId)` | 594 |  |

### 源文件 `YamaEngine/Editor/Panels/EcsInspectorPanel.cs`

该文件 888 行；下列 1 个类型声明。
文件级 using（9）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text.Json`, `YamaEngine.ECS`, `YamaEngine.Particles`

#### `YamaEngine.Editor.Panels.EcsInspectorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsInspectorPanel.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / ECS 属性检查器面板。通过反射自动为 ECS 组件生成可视化编辑 UI。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action? OnSceneModified` | 67 | summary>场景被修改（需要标记 Dirty）。</summary> |
| `string Title` | 72 | summary>窗口标题。</summary> |
| `bool IsVisible` | 75 | summary>是否可见。</summary> |
| `EcsInspectorPanel(EntityComponentSystem ecs, EcsSelectionState selection)` | 81 |  |
| `void Render()` | 92 | summary>渲染面板（由编辑器主循环每帧调用）。</summary> |

### 源文件 `YamaEngine/Editor/Panels/EcsSelectionState.cs`

该文件 111 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Editor.Panels.EcsSelectionState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/EcsSelectionState.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / ECS 实体选择状态。跟踪当前选中的实体 ID 列表， / 并在选择变化时通知订阅者。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<int> Selected` | 28 | summary>当前选中的实体 ID 列表（只读）。</summary> |
| `int Active` | 31 | summary>活跃实体 ID（最后选中的，Inspector 显示此实体）。</summary> |
| `int Count` | 38 | summary>选中数量。</summary> |
| `bool HasSelection` | 41 | summary>是否有选中。</summary> |
| `event Action<IReadOnlyList<int>>? OnSelectionChanged` | 44 | summary>选择变化事件。</summary> |
| `event Action<int>? OnActiveChanged` | 47 | summary>活跃实体变化事件。</summary> |
| `void Select(int entityId)` | 50 | summary>选中指定实体（替换当前选择）。</summary> |
| `void SelectAdd(int entityId)` | 59 | summary>追加选中。</summary> |
| `void SelectToggle(int entityId)` | 68 | summary>切换选中状态。</summary> |
| `void Clear()` | 85 | summary>清除所有选择。</summary> |
| `bool IsSelected(int entityId)` | 94 | summary>是否选中了指定实体。</summary> |
| `void SetActive(int entityId)` | 97 | summary>设置活跃实体（必须在已选中列表中）。</summary> |

### 源文件 `YamaEngine/Editor/Panels/InspectorPanel.cs`

该文件 416 行；下列 1 个类型声明。
文件级 using（10）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Reflection`, `YamaEngine.Assets`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Editor`, `YamaEngine.Input`

#### `YamaEngine.Editor.Panels.InspectorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/InspectorPanel.cs:26`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InspectorPanel() : base("检查器", "Inspector")` | 42 |  |
| `void SetTarget(SceneObject obj)` | 49 | summary>显式设置检查目标 (供选择系统同步调用)。</summary> |
| `override unsafe void OnDraw(EditorContext ctx)` | 51 |  |

### 源文件 `YamaEngine/Editor/Panels/ModelingPanel.cs`

该文件 414 行；下列 4 个类型声明。
文件级 using（4）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.Panels.ModelingPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ModelingPanel.cs:29`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 建模工具面板。提供基础体生成、网格编辑、变换工具和网格验证功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModelingPanel() : base("建模工具", "Modeling")` | 72 |  |
| `override void OnDraw(EditorContext ctx)` | 80 |  |
| `event Action<PrimitiveType> OnCreatePrimitive` | 349 | summary>请求创建基础体事件。</summary> |
| `MeshEditMode EditMode` | 352 | summary>当前编辑模式。</summary> |
| `ModelingTool ActiveTool` | 355 | summary>当前活动工具。</summary> |
| `void UpdateStats(int verts, int edges, int faces, int selVerts)` | 358 | summary>更新网格统计。</summary> |

#### `YamaEngine.Editor.Panels.MeshEditMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/Panels/ModelingPanel.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>网格编辑模式。</summary>

#### `YamaEngine.Editor.Panels.PrimitiveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/Panels/ModelingPanel.cs:381`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>基础体类型。</summary>

#### `YamaEngine.Editor.Panels.ModelingTool`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/Panels/ModelingPanel.cs:393`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>建模工具操作类型。</summary>

### 源文件 `YamaEngine/Editor/Panels/OutlinerPanel.cs`

该文件 364 行；下列 1 个类型声明。
文件级 using（9）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Editor`, `YamaEngine.Input`

#### `YamaEngine.Editor.Panels.OutlinerPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/OutlinerPanel.cs:26`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OutlinerPanel() : base("大纲", "Outliner")` | 40 |  |
| `override unsafe void OnDraw(EditorContext ctx)` | 46 |  |

### 源文件 `YamaEngine/Editor/Panels/ParticleEditorPanel.cs`

该文件 366 行；下列 1 个类型声明。
文件级 using（5）：`ImGuiNET`, `System`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Particles`

#### `YamaEngine.Editor.Panels.ParticleEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ParticleEditorPanel.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 粒子系统编辑器面板。提供粒子发射器属性的可视化编辑和播放控制。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action? OnSceneModified` | 42 |  |
| `string Title` | 46 |  |
| `bool IsVisible` | 47 |  |
| `ParticleEditorPanel(EntityComponentSystem ecs, EcsSelectionState selection, EcsParticleBridge bridge)` | 53 |  |
| `void Render()` | 64 |  |

### 源文件 `YamaEngine/Editor/Panels/StatsPanel.cs`

该文件 373 行；下列 4 个类型声明。
文件级 using（7）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.ECS`

#### `YamaEngine.Editor.Panels.FrameTimeBreakdown`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/Panels/StatsPanel.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>帧时间分解 (毫秒)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float UpdateMs` | 27 |  |
| `float RenderMs` | 28 |  |
| `float PhysicsMs` | 29 |  |
| `float AudioMs` | 30 |  |
| `float GcMs` | 31 |  |
| `float TotalMs` | 33 |  |

#### `YamaEngine.Editor.Panels.MemoryStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/Panels/StatsPanel.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>内存使用统计 (字节)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long ManagedBytes` | 39 |  |
| `long GpuBytes` | 40 |  |
| `long TextureBytes` | 41 |  |
| `long MeshBytes` | 42 |  |
| `long TotalBytes` | 44 |  |

#### `YamaEngine.Editor.Panels.DrawCallStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Editor/Panels/StatsPanel.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>DrawCall 统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Total` | 50 |  |
| `int Shadow` | 51 |  |
| `int Transparent` | 52 |  |
| `int Opaque` | 53 |  |
| `int Triangles` | 54 |  |

#### `YamaEngine.Editor.Panels.StatsPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/StatsPanel.cs:58`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary>统计面板: 实时性能分析仪表盘。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentFps` | 68 |  |
| `float CurrentFrameTimeMs` | 69 |  |
| `FrameTimeBreakdown FrameTime` | 70 |  |
| `MemoryStats Memory` | 71 |  |
| `DrawCallStats DrawCalls` | 72 |  |
| `StatsPanel() : base("统计", "Stats")` | 98 |  |
| `void UpdateStats(float fps, float frameMs, FrameTimeBreakdown frame, MemoryStats mem, DrawCallStats dc)` | 105 | summary>每帧推送统计数据 (由 MainEditorWindow 调用)。</summary> |
| `override void OnDraw(EditorContext ctx)` | 123 |  |

### 源文件 `YamaEngine/Editor/Panels/TerrainEditorPanel.cs`

该文件 539 行；下列 1 个类型声明。
文件级 using（5）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Editor.LevelEditor`

#### `YamaEngine.Editor.Panels.TerrainEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/TerrainEditorPanel.cs:29`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 地形编辑器面板。提供地形雕刻、绘制、噪声生成、图层管理和导出功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainEditorPanel() : base("地形编辑器", "TerrainEditor")` | 80 |  |
| `void BindTerrain(TerrainComponent component)` | 87 | summary>绑定地形数据。</summary> |
| `override void OnDraw(EditorContext ctx)` | 96 |  |

### 源文件 `YamaEngine/Editor/Panels/TimelineEditorPanel.cs`

该文件 267 行；下列 1 个类型声明。
文件级 using（6）：`ImGuiNET`, `System`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.ECS`, `YamaEngine.ECS.AnimatorComponent = AnimatorComponent`

#### `YamaEngine.Editor.Panels.TimelineEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/TimelineEditorPanel.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / 时间轴编辑器面板。用于预览和编辑 ECS 实体的动画时间轴。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int, float>? OnPreviewTimeChanged` | 51 | summary>预览时间变化事件。</summary> |
| `event Action? OnSceneModified` | 54 | summary>场景被修改。</summary> |
| `string Title` | 58 |  |
| `bool IsVisible` | 59 |  |
| `TimelineEditorPanel(EntityComponentSystem ecs,` | 65 |  |
| `void Render()` | 78 |  |
| `void Reset()` | 260 | summary>重置面板状态。</summary> |

### 源文件 `YamaEngine/Editor/Panels/ToolbarPanel.cs`

该文件 216 行；下列 3 个类型声明。
文件级 using（4）：`ImGuiNET`, `System.Numerics`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Editor`

#### `YamaEngine.Editor.Panels.ViewportRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/Panels/ToolbarPanel.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor.Panels`

#### `YamaEngine.Editor.Panels.SnapSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ToolbarPanel.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool PositionSnap = true` | 29 |  |
| `float Position = 0.25f` | 30 |  |
| `bool RotationSnap = true` | 32 |  |
| `float Rotation = 15.0f` | 33 |  |
| `bool ScaleSnap = false` | 35 |  |
| `float Scale = 0.25f` | 36 |  |

#### `YamaEngine.Editor.Panels.ToolbarPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/ToolbarPanel.cs:39`
- 继承/泛型尾缀：`: EditorPanel`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Editor.Panels`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SnapSettings Snap` | 48 |  |
| `ViewportRenderMode RenderMode` | 49 |  |
| `bool ShowGrid` | 50 |  |
| `float GridSize` | 51 |  |
| `bool ShowStatsOverlay` | 52 |  |
| `ToolbarPanel() : base("工具栏", "Toolbar")` | 54 |  |
| `override void OnDraw(EditorContext ctx)` | 60 |  |

### 源文件 `YamaEngine/Editor/Panels/UIEditorPanel.cs`

该文件 505 行；下列 1 个类型声明。
文件级 using（5）：`ImGuiNET`, `System`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.UI`

#### `YamaEngine.Editor.Panels.UIEditorPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/Panels/UIEditorPanel.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Editor.Panels`
- 源码注释摘要：summary> / UI 系统编辑器面板。提供 Canvas 和 UI 元素的可视化编辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action? OnSceneModified` | 40 |  |
| `string Title` | 44 |  |
| `bool IsVisible` | 45 |  |
| `UIEditorPanel(EntityComponentSystem ecs, EcsSelectionState selection)` | 51 |  |
| `void Render()` | 61 |  |

### 源文件 `YamaEngine/Editor/PieIntegration.cs`

该文件 584 行；下列 4 个类型声明。
文件级 using（14）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.Core`, `YamaEngine.ECS`, `YamaEngine.Editor`, `YamaEngine.Editor.LevelEditor`, `YamaEngine.Physics`, `YamaEngine.Rendering`, `YamaEngine.Runtime`, `YamaEngine.Runtime.Physics`, `YamaEngine.Scripting`

#### `YamaEngine.Editor.PieIntegration`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/PieIntegration.cs:43`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / PIE 集成管理器。连接编辑器 UI、脚本引擎、物理桥接、场景状态管理。 / 这是让 "F5 播放" 真正工作的核心枢纽。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<PlayModeState, PlayModeState>? OnPieStateChanged` | 68 | summary>PIE 状态变化事件。参数：旧状态, 新状态。</summary> |
| `event Action<string, LogLevel>? OnPieLog` | 71 | summary>PIE 日志事件。参数：消息, 级别。</summary> |
| `event Action<ScriptStateSnapshot>? OnHotReloadRequested` | 74 | summary>热重载请求事件。参数：脚本状态快照。</summary> |
| `event Action? OnHotReloadCompleted` | 77 | summary>热重载完成事件。</summary> |
| `PlayModeState State` | 82 | summary>当前 PIE 状态。</summary> |
| `bool IsInPlayMode` | 85 | summary>是否在播放模式（包含暂停）。</summary> |
| `bool IsPlaying` | 88 | summary>是否正在播放（未暂停）。</summary> |
| `bool IsPaused` | 91 | summary>是否暂停。</summary> |
| `float PlayTimeSeconds` | 94 | summary>累计运行时间（秒）。</summary> |
| `int PlayFrameIndex` | 97 | summary>当前帧号。</summary> |
| `ScriptEngine ScriptEngine` | 100 | summary>脚本引擎实例（供外部访问编译/热重载）。</summary> |
| `PhysicsBridge PhysicsBridge` | 103 | summary>物理桥接实例。</summary> |
| `EditorWorld EditorWorld` | 106 | summary>编辑器世界实例。</summary> |
| `PieIntegration(EngineSystems engineSystems, EntityComponentSystem ecs, AssetDatabase assetDatabase)` | 118 | summary> |
| `void Initialize()` | 150 | summary> |
| `void Play()` | 240 | summary>进入播放模式 (F5)。</summary> |
| `void Stop()` | 251 | summary>停止播放模式 (Shift+F5)。</summary> |
| `void Pause()` | 257 | summary>暂停播放。</summary> |
| `void Resume()` | 263 | summary>从暂停恢复。</summary> |
| `void TogglePause()` | 269 | summary>切换暂停/播放。</summary> |
| `void StepSingleFrame(float deltaTime = 1f / 60f)` | 275 | summary>单步推进一帧（仅暂停模式）。</summary> |
| `void RequestHotReload()` | 281 | summary>请求热重载（编译脚本并替换，保留状态）。</summary> |
| `void CompleteHotReload(ScriptStateSnapshot? previousState = null)` | 287 | summary>完成热重载（编译器调用此方法恢复状态）。</summary> |
| `void Tick(float deltaTime)` | 300 | summary> |
| `CompileResult? HotReloadScriptsFromDisk()` | 426 | summary> |
| `CompileResult CompileScriptFiles(IEnumerable<string> filePaths, string assemblyName = "YamaScripts")` | 434 | summary> |
| `RuntimeGameLoop CreateRuntimeGameLoop(IRenderDevice renderDevice, RuntimeLoopOptions? options = null)` | 446 | summary> |
| `void Dispose()` | 536 |  |

#### `YamaEngine.Editor.RuntimeWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/PieIntegration.cs:556`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SceneName` | 558 |  |
| `List<RuntimeObject> Objects` | 559 |  |

#### `YamaEngine.Editor.RuntimeObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/PieIntegration.cs:562`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 564 |  |
| `Vector3 Position` | 565 |  |
| `Quaternion Rotation` | 566 |  |
| `Vector3 Scale` | 567 |  |
| `string? MeshPath` | 568 |  |
| `string? MaterialPath` | 569 |  |
| `bool IsVisible` | 570 |  |
| `bool CastShadow` | 571 |  |
| `bool ReceiveShadow` | 572 |  |

#### `YamaEngine.Editor.ScriptComponentRef`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/PieIntegration.cs:579`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Editor`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ScriptTypeName` | 581 |  |
| `Dictionary<string, object?> FieldValues` | 582 |  |

### 源文件 `YamaEngine/Editor/UnifiedEditorModeSystem.cs`

该文件 293 行；下列 4 个类型声明。
文件级 using（4）：`ImGuiNET`, `System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Editor.EditorMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Editor/UnifiedEditorModeSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>编辑器工作模式。</summary>

#### `YamaEngine.Editor.ModeContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/UnifiedEditorModeSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>模式切换时保存的上下文快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorMode Mode` | 50 |  |
| `GizmoMode SavedGizmoMode` | 51 |  |
| `string SavedRenderMode` | 52 |  |
| `bool SavedGridVisible` | 53 |  |
| `Vector3 SavedCameraPosition` | 54 |  |
| `Vector3 SavedCameraRotation` | 55 |  |
| `float SavedCameraFov` | 56 |  |
| `DateTime EnterTime` | 57 |  |
| `string Description = string.Empty` | 58 |  |

#### `YamaEngine.Editor.UnifiedEditorModeSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/UnifiedEditorModeSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary> / 统一编辑器模式管理器。 / 管理场景编辑/地形/建模/代码/测试五种模式之间的切换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<EditorMode, EditorMode> OnModeChanged` | 81 | summary>模式切换事件 (旧模式, 新模式)。</summary> |
| `event Func<EditorMode, EditorMode, bool> OnModeChanging` | 84 | summary>模式切换前事件 (可以取消)。</summary> |
| `EditorMode CurrentMode` | 89 | summary>当前编辑器模式。</summary> |
| `EditorMode PreviousMode` | 92 | summary>前一个模式 (用于切换回来)。</summary> |
| `int HistoryCount` | 95 | summary>模式历史记录数。</summary> |
| `bool SwitchTo(EditorMode mode, string description = "")` | 154 | summary>切换到指定模式。</summary> |
| `bool SwitchBack()` | 186 | summary>切换回上一个模式。</summary> |
| `static ModeInfo GetModeInfo(EditorMode mode)` | 195 | summary>获取模式信息。</summary> |
| `ModeInfo CurrentModeInfo` | 199 | summary>获取当前模式信息。</summary> |
| `void DrawModeToolbar()` | 204 | summary>绘制模式切换工具栏 (水平按钮组)。</summary> |
| `void DrawModeStatusBar()` | 245 | summary>绘制模式状态条 (显示当前模式信息)。</summary> |
| `void HandleShortcuts(` | 261 | summary>处理数字键快捷切换模式。</summary> |

#### `YamaEngine.Editor.ModeInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Editor/UnifiedEditorModeSystem.cs:278`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Editor`
- 源码注释摘要：summary>编辑器模式的显示信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 281 | summary>模式名称 (中文)。</summary> |
| `string ShortName = string.Empty` | 283 | summary>短名称 (英文)。</summary> |
| `string Icon = string.Empty` | 285 | summary>图标 (Emoji)。</summary> |
| `string Shortcut = string.Empty` | 287 | summary>快捷键。</summary> |
| `Vector4 Color = new(0.5f, 0.5f, 0.5f, 1f)` | 289 | summary>主题色。</summary> |
| `string Description = string.Empty` | 291 | summary>描述。</summary> |

