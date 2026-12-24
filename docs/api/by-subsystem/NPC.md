# API 参考 · NPC

> 源码目录 `NPC` 下 25 个 C# 文件、118 个类型声明、701 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 25 |
| 类型声明 | 118 |
| 公开/受保护成员 | 701 |
| 带 XML/行注释的类型 | 73 |
| 源码行数（含注释与空行） | 6339 |
| 涉及命名空间 | 3 |

---

## 本组命名空间

- `YamaEngine.NPC.Runtime` — 50 个类型
- `YamaEngine.NPC` — 38 个类型
- `YamaEngine.NPC.AiNpc` — 30 个类型

## 类型与成员

### 源文件 `YamaEngine/NPC/AiNpc/AiNpcAgent.cs`

该文件 700 行；下列 3 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Animation`, `YamaEngine.Animation.Skeleton = Skeleton`, `YamaEngine.Assets`

#### `YamaEngine.NPC.AiNpc.AiNpcState`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcAgent.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`

#### `YamaEngine.NPC.AiNpc.AiNpcAudioChunk`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcAgent.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `required byte[] Pcm16` | 25 |  |
| `int SampleRate` | 26 |  |
| `int Channels` | 27 |  |
| `int Sequence` | 28 |  |
| `double ReceiveTimeSeconds` | 29 |  |

#### `YamaEngine.NPC.AiNpc.AiNpcAgent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcAgent.cs:41`
- 继承/泛型尾缀：`: IAsyncDisposable`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / MOSS-Live 对话/感知 + Kimodo 动作生成 的融合体。 / 融合闭环：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AiNpcAgent(` | 70 |  |
| `NpcCharacter Character` | 92 |  |
| `NpcBrain? Brain` | 100 | summary> |
| `AiNpcState State` | 101 |  |
| `string Emotion` | 102 |  |
| `string PartialResponse` | 103 |  |
| `string LastResponse` | 104 |  |
| `string? LastError` | 105 |  |
| `string CurrentActionName` | 106 |  |
| `IReadOnlyList<(string Speaker, string Text)> Transcript` | 107 |  |
| `event Action<AiNpcState>? StateChanged` | 109 |  |
| `event Action<AiNpcAudioChunk>? AudioChunkReceived` | 110 |  |
| `event Action<string, float>? VisemeReceived` | 111 |  |
| `event Action<KimodoConvertedMotion>? MotionPlayed` | 112 |  |
| `event Action<string, Exception?>? ActionFailed` | 113 |  |
| `async Task StartAsync(CancellationToken ct = default)` | 116 | summary>连接 MOSS-Live 并建立会话。未配置时降级为纯本地动作/文本接口。</summary> |
| `void Update(float deltaSeconds)` | 142 | summary>每帧调用（建议在 AnimationRuntime.Update 之后，以便口型覆盖生效）。</summary> |
| `void SetLookAtTarget(Vector3? worldPosition)` | 165 | summary> |
| `Task SendTextAsync(string text, CancellationToken ct = default)` | 169 |  |
| `Task SendAudioAsync(ReadOnlyMemory<byte> pcm16, CancellationToken ct = default)` | 175 |  |
| `async Task InterruptAsync(CancellationToken ct = default)` | 182 | summary>玩家打断 NPC（例如抢话/攻击），立即停止语音与动作。</summary> |
| `void RequestAction(string name, string prompt, float durationSeconds = 3f,` | 189 | summary>直接请求一段 Kimodo 动作（不走 MOSS 语义事件），可用于脚本/任务系统。</summary> |
| `bool TryDequeueAudio(out AiNpcAudioChunk chunk)` | 205 |  |
| `async ValueTask DisposeAsync()` | 670 |  |
| `string Name` | 684 |  |
| `float Weight` | 685 |  |
| `float Remaining` | 686 |  |
| `required string Name` | 691 |  |
| `required MossServerEvent Source` | 692 |  |
| `required KimodoConvertedMotion Motion` | 693 |  |
| `required float Duration` | 694 |  |
| `required Vector3 StartPosition` | 695 |  |
| `required Quaternion StartRotation` | 696 |  |
| `bool ApplyRootMotion` | 697 |  |
| `float Elapsed` | 698 |  |

### 源文件 `YamaEngine/NPC/AiNpc/AiNpcConfig.cs`

该文件 158 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.IO`, `System.Text.Json`

#### `YamaEngine.NPC.AiNpc.AiNpcConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcConfig.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / AI NPC 正式接入配置：Kimodo 动作生成服务 + MOSS-Live 全双工交互服务。 / 默认指向本机 sidecar（integrations/ 目录），可通过 JSON 覆盖。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `KimodoConfig Kimodo` | 13 |  |
| `MossLiveConfig MossLive` | 14 |  |
| `LipSyncConfig LipSync` | 15 |  |
| `AiNpcRigConfig Rig` | 17 | summary>Unity5 Mecanim 深度：足部 IK / 头部注视 / 上半身手势层。</summary> |
| `static AiNpcConfig CreateDefault()` | 25 |  |
| `static AiNpcConfig Load(string path)` | 27 |  |
| `void Save(string path)` | 40 |  |
| `void Validate()` | 48 | summary>校验并规范化端点/数值，尽早暴露配置错误。</summary> |

#### `YamaEngine.NPC.AiNpc.KimodoConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcConfig.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 82 |  |
| `string Endpoint` | 84 | summary>Kimodo sidecar 基地址（由 integrations/kimodo_service 提供）。</summary> |
| `string Model` | 86 | summary>Kimodo 模型变体，例如 kimodo-soma-rp / kimodo-g1。</summary> |
| `string Skeleton` | 88 | summary>输出骨架，SOMA 用 somaskel77。</summary> |
| `float Fps` | 89 |  |
| `int TimeoutSeconds` | 90 |  |
| `float ScaleToEngine` | 92 | summary>Kimodo 米制坐标到引擎单位的缩放（引擎若以 1 单位 = 1 米则保持 1）。</summary> |
| `bool UseRootMotion` | 94 | summary>是否把根位移写入 Hips 轨道（关闭后只播放原地动作）。</summary> |
| `int Seed` | 95 |  |
| `bool SaveGeneratedClips` | 96 |  |
| `string ClipOutputDirectory` | 97 |  |

#### `YamaEngine.NPC.AiNpc.MossLiveConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcConfig.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 102 |  |
| `string Endpoint` | 104 | summary>MOSS-Live 全双工 WebSocket 端点（官方端点或本地 gateway）。</summary> |
| `string Voice` | 105 |  |
| `int SampleRate` | 106 |  |
| `int Channels` | 107 |  |
| `int ConnectTimeoutMs` | 108 |  |
| `bool AutoReconnect` | 109 |  |
| `int ReconnectDelayMs` | 110 |  |
| `int MaxQueuedAudioChunks` | 111 |  |

#### `YamaEngine.NPC.AiNpc.LipSyncConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcConfig.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string JawBone` | 117 | summary>驱动 viseme 的下颌骨名；留空则由调用方接管口型。</summary> |
| `float MaxJawAngleDegrees` | 118 |  |

#### `YamaEngine.NPC.AiNpc.AiNpcRigConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcConfig.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / Unity5 Mecanim 级别的姿态后处理配置。 / 与 Unity 的 Animator.IKGoal / OnAnimatorIK / AvatarMask 层权重一一对应。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableFootIk` | 128 |  |
| `float FootIkWeight` | 130 | summary>全局足部 IK 权重 [0,1]。</summary> |
| `float FootOffset` | 132 | summary>脚底离地偏移（米），避免脚面插入地面。</summary> |
| `string LeftFootBone` | 134 | summary>左脚骨骼名（脚踝）。</summary> |
| `string RightFootBone` | 136 | summary>右脚骨骼名（脚踝）。</summary> |
| `bool EnableHipAdjustment` | 138 | summary>是否启用髋部下沉补偿（两条腿都伸不到地面时）。</summary> |
| `bool EnableLookAt` | 141 |  |
| `float LookAtWeight` | 143 | summary>全局注视权重 [0,1]。</summary> |
| `string HeadBone` | 145 | summary>头骨名（注视链末端）。</summary> |
| `string[] LookAtChainBones` | 147 | summary>注视链中间骨（颈/胸），从下到上。</summary> |
| `float LookAtMaxAngleDegrees` | 149 | summary>单骨最大注视旋转角（度）。</summary> |
| `float LookAtFovDegrees` | 151 | summary>注视目标超出该角度（水平 FOV 半角，度）时减弱权重。</summary> |
| `float GestureLayerWeight` | 155 | summary>全局手势层权重 [0,1]；0 时说话不做手势。</summary> |
| `string PelvisBone` | 157 | summary>骨盆骨名，用于构建上半身 AvatarMask。</summary> |

### 源文件 `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs`

该文件 305 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Animation.FootIK`, `YamaEngine.Animation.Skeleton = Skeleton`

#### `YamaEngine.NPC.AiNpc.AiNpcMotionPostProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / Unity5 Mecanim 级别的 NPC 姿态后处理器。 / 在 AnimationRuntime 的 <c>PosePostProcess</c> 阶段执行（动画采样后、ComputeBoneMatrices 前），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AiNpcMotionPostProcessor(AiNpcRigConfig config, Skeleton? skeleton)` | 45 |  |
| `FootIKSolver FootSolver` | 58 | summary>足部 IK 求解器（暴露以便外部接入真实物理地面探测）。</summary> |
| `void Process(` | 69 | summary> |
| `static (float Left, float Right) ExtractFootContacts(KimodoConvertedMotion? motion, float elapsed, float fps)` | 153 | summary>从 Kimodo 已转换动作提取左右脚接触权重。</summary> |

### 源文件 `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs`

该文件 87 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Animation`, `YamaEngine.Assets`

#### `YamaEngine.NPC.AiNpc.AiNpcRuntime`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/AiNpcRuntime.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / AI NPC 运行时：统一持有 Kimodo 动作源与各 NPC Agent，并在引擎主循环中 Tick。 / 由 <see cref="YamaEngine.Core.EngineSystems"/> 承载，也支持独立使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AiNpcRuntime(AiNpcConfig? config = null,` | 20 |  |
| `AiNpcConfig Config` | 40 |  |
| `AnimationRuntime? Animation` | 41 |  |
| `IKimodoMotionSource? MotionSource` | 42 |  |
| `IReadOnlyList<AiNpcAgent> Agents` | 43 |  |
| `int AgentCount` | 44 |  |
| `AiNpcAgent CreateAgent(NpcCharacter character, SceneObject? avatar = null, bool autoStart = true,` | 48 | summary>为角色创建 Agent；avatar 为空时仍可对话/请求动作（动作仅进事件流，不驱动场景）。 |
| `void Update(float deltaSeconds)` | 63 |  |
| `async Task StartAllAsync(CancellationToken ct = default)` | 70 |  |
| `async Task ShutdownAsync()` | 76 |  |

### 源文件 `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs`

该文件 123 行；下列 3 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Net.Http`, `System.Net.Http.Json`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.NPC.AiNpc.IKimodoMotionSource`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionClient.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>动作生成源抽象，便于替换 sidecar / 本地推理 / 测试桩。</summary>

#### `YamaEngine.NPC.AiNpc.KimodoIntegrationException`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionClient.cs:19`
- 继承/泛型尾缀：`: Exception`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? StatusCode` | 21 |  |
| `string? ResponseBody` | 22 |  |
| `KimodoIntegrationException(string message, int? statusCode = null, string? body = null, Exception? inner = null)` | 24 |  |

#### `YamaEngine.NPC.AiNpc.KimodoMotionClient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionClient.cs:37`
- 继承/泛型尾缀：`: IKimodoMotionSource, IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / Kimodo sidecar HTTP 客户端。协议见 integrations/kimodo_service/README.md： / POST /v1/motion/generate  {prompt, duration_seconds, fps, model, skeleton, constraints...}

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `KimodoMotionClient(KimodoConfig config, HttpClient? httpClient = null)` | 43 |  |
| `string BaseEndpoint` | 51 |  |
| `async Task<KimodoHealthResponse> HealthAsync(CancellationToken ct = default)` | 53 |  |
| `async Task<KimodoMotionResponse> GenerateAsync(KimodoGenerateRequest request, CancellationToken ct = default)` | 62 |  |
| `Task<KimodoMotionResponse> GenerateAsync(` | 87 | summary>便捷入口：文本 + 可选约束 → 动作。</summary> |
| `void Dispose()` | 119 |  |

### 源文件 `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs`

该文件 237 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Animation.Skeleton = Skeleton`

#### `YamaEngine.NPC.AiNpc.KimodoConvertedMotion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>Kimodo 动作转换结果：可直接播放的引擎动画片段 + 根轨迹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `required Skeleton Skeleton` | 12 |  |
| `required AnimationClip Clip` | 13 |  |
| `float Fps` | 14 |  |
| `int FrameCount` | 15 |  |
| `Vector3[] RootPositions` | 17 | summary>逐帧根位置（引擎单位，Y-up）。</summary> |
| `float[][]? FootContacts` | 19 | summary>逐帧足部接触（左跟/左掌/右跟/右掌）。</summary> |
| `IReadOnlyDictionary<int, int> BoneMapping` | 20 |  |
| `float DurationSeconds` | 22 |  |

#### `YamaEngine.NPC.AiNpc.KimodoMotionConverter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / Kimodo(somaskel77 / SMPL-X / G1) → 引擎 Skeleton + AnimationClip。 / 坐标约定：Kimodo 为 Y-up、米制；引擎同为 Y-up，按 <see cref="KimodoConfig.ScaleToEngine"/> 缩放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `KimodoMotionConverter(KimodoConfig config, IReadOnlyDictionary<string, string>? boneMap = null)` | 37 |  |
| `KimodoConvertedMotion Convert(KimodoMotionResponse motion, Skeleton? targetSkeleton = null, string? clipName = null, bool? embedRootMotion = null)` | 47 | summary> |
| `static Skeleton BuildSkeleton(KimodoSkeletonDef def, IReadOnlyDictionary<string, string>? nameMap = null)` | 154 | summary>由 Kimodo 骨架定义构建引擎骨架（父索引已拓扑排序保证前驱）。</summary> |

### 源文件 `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs`

该文件 101 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.NPC.AiNpc.KimodoGenerateRequest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / Kimodo 动作生成请求。字段与 nv-tlabs/kimodo 的 CLI 语义一致： / text prompt + 运动学约束（root2d / fullbody / end-effector 等）。

#### `YamaEngine.NPC.AiNpc.KimodoConstraint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / 单条 Kimodo 约束。坐标统一为 Kimodo 规范：Y 轴向上、XZ 为地面、单位米， / 且相对第 0 帧的规范原点。

#### `YamaEngine.NPC.AiNpc.KimodoHealthResponse`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`

#### `YamaEngine.NPC.AiNpc.KimodoMotionResponse`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / Kimodo sidecar 返回的已解码动作。为避免在 C# 侧解析 NPZ，sidecar 负责 / 把 posed_joints / global_rot_mats / local_rot_mats 转成 JSON：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsUsable` | 76 |  |

#### `YamaEngine.NPC.AiNpc.KimodoSkeletonDef`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`

#### `YamaEngine.NPC.AiNpc.KimodoJointDef`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`

#### `YamaEngine.NPC.AiNpc.KimodoJson`

- 类别：`internal static class`
- 声明位置：`YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly JsonSerializerOptions Options = new()` | 96 |  |

### 源文件 `YamaEngine/NPC/AiNpc/MossLiveClient.cs`

该文件 296 行；下列 3 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Net.WebSockets`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.NPC.AiNpc.IMossLiveTransport`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveClient.cs:13`
- 继承/泛型尾缀：`: IAsyncDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>MOSS-Live 传输抽象（默认 WebSocket，可替换为内存管道用于测试）。</summary>

#### `YamaEngine.NPC.AiNpc.WebSocketMossTransport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveClient.cs:23`
- 继承/泛型尾缀：`: IMossLiveTransport`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC.AiNpc`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsConnected` | 27 |  |
| `async Task ConnectAsync(Uri uri, CancellationToken ct)` | 29 |  |
| `async Task SendAsync(string text, CancellationToken ct)` | 38 |  |
| `async Task<string?> ReceiveAsync(CancellationToken ct)` | 45 |  |
| `async Task CloseAsync(CancellationToken ct)` | 61 |  |
| `async ValueTask DisposeAsync()` | 81 |  |

#### `YamaEngine.NPC.AiNpc.MossLiveClient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveClient.cs:88`
- 继承/泛型尾缀：`: IAsyncDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>MOSS-Live 全双工客户端：连接、会话、音频/文本上行、事件下行、自动重连。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<MossServerEvent>? EventReceived` | 105 |  |
| `event Action<string>? ErrorReceived` | 106 |  |
| `MossLiveClient(MossLiveConfig config, IMossLiveTransport? transport = null)` | 108 |  |
| `MossConnectionState State` | 115 |  |
| `string? LastError` | 116 |  |
| `bool IsConnected` | 117 |  |
| `async Task StartAsync(MossSessionInfo session, CancellationToken ct = default)` | 120 | summary>连接并发送 session_start，随后启动接收循环（不阻塞）。</summary> |
| `async Task SendSessionStartAsync(MossSessionInfo session, CancellationToken ct = default)` | 146 |  |
| `Task SendAudioAsync(ReadOnlyMemory<byte> pcm16, CancellationToken ct = default)` | 164 | summary>上行麦克风 PCM16 帧（小端、单声道）。</summary> |
| `Task SendTextAsync(string text, CancellationToken ct = default)` | 178 |  |
| `Task SendInterruptAsync(CancellationToken ct = default)` | 181 |  |
| `Task SendActionResultAsync(string action, string status, float durationSeconds, string? message = null, CancellationToken ct = default)` | 184 |  |
| `Task SendContextAsync(string key, string value, CancellationToken ct = default)` | 195 | summary>同步 NPC 世界状态（位置/情绪），供 MOSS-Live 场景理解。</summary> |
| `bool TryDequeueEvent(out MossServerEvent evt)` | 198 |  |
| `async Task StopAsync()` | 274 |  |
| `async ValueTask DisposeAsync()` | 291 |  |

### 源文件 `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs`

该文件 98 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Text.Json.Serialization`

#### `YamaEngine.NPC.AiNpc.MossLiveProtocol`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary> / MOSS-Live 全双工会话协议（引擎侧定义，gateway 负责转译到官方端点）。 / 传输为 WebSocket 文本帧，每帧一个 JSON 对象。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0"` | 13 |  |

#### `YamaEngine.NPC.AiNpc.MossServerEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>服务端 → 引擎事件。未知字段忽略，未知 type 由上层记录后丢弃。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsSpeechEvent` | 52 |  |

#### `YamaEngine.NPC.AiNpc.MossClientMessage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>引擎 → 服务端消息。</summary>

#### `YamaEngine.NPC.AiNpc.MossSessionInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC.AiNpc`
- 源码注释摘要：summary>会话建立信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NpcId` | 79 |  |
| `string Name` | 80 |  |
| `string Persona` | 81 |  |
| `string Voice` | 82 |  |
| `int SampleRate` | 83 |  |
| `int Channels` | 84 |  |
| `static readonly string[] DefaultCapabilities =` | 86 |  |

#### `YamaEngine.NPC.AiNpc.MossConnectionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.AiNpc`

### 源文件 `YamaEngine/NPC/NpcBrain.cs`

该文件 895 行；下列 15 个类型声明。
文件级 using（5）：`System.Numerics`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.AI`

#### `YamaEngine.NPC.NpcIntentKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`

#### `YamaEngine.NPC.NpcIntent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>LLM 引导的结构化行为意图。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ToString()` | 54 |  |

#### `YamaEngine.NPC.NpcNeedType`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 内在需求类型。</summary>

#### `YamaEngine.NPC.NpcNeeds`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 效用型需求系统：每个 NPC 持有一组 [0,1] 内在需求（饥饿/精力/社交/安全/目标）， / 随时间演化并受性格/活动调节。需求分值决定效用以选择自主行为目标，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Get(NpcNeedType t)` | 82 | summary>各需求当前值 [0,1]（0=满足，1=极度匮乏）。</summary> |
| `void Set(NpcNeedType t, float v)` | 83 |  |
| `void Add(NpcNeedType t, float delta)` | 84 |  |
| `void Tick(NpcPersonality personality, NpcActivityKind currentActivity, float deltaHours)` | 90 | summary> |
| `(NpcNeedType Need, float Urgency) MostUrgent(NpcPersonality personality)` | 131 | summary> |
| `void Satisfy(NpcNeedType t, float amount)` | 153 | summary>需求满足事件（进食/休息/社交后调用，降低对应需求）。</summary> |
| `string Describe()` | 156 | summary>把需求聚合成 LLM 提示词可读片段。</summary> |

#### `YamaEngine.NPC.NpcBrain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 大脑：把 LLM 生成的意图解析并驱动行为执行。 / 每个 NPC 一个，持有当前意图与执行状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcIntent? CurrentIntent` | 186 |  |
| `Vector3 Goal` | 187 |  |
| `bool IsExecuting` | 188 |  |
| `string LastDecisionReason` | 189 |  |
| `bool FallbackToHeuristic` | 191 | summary>LLM 决策失败时的本地回退（保证行为不中断）。</summary> |
| `NpcBrain(NpcCharacter npc, float moveSpeed = 3f)` | 193 |  |
| `string BuildIntentPrompt(string context)` | 200 | summary>构建 LLM 决策提示词（情境 + 心智注入 → 行为决策）。</summary> |
| `NpcIntent? SelectNeedDrivenIntent(NpcPerception? perception = null)` | 221 | summary> |
| `static NpcIntent? ParseIntent(string? raw)` | 278 | summary>解析 LLM 输出为意图（容错：剥去代码块、截取首个 JSON）。</summary> |
| `async Task<NpcIntent?> DecideAsync(string context, LLMClient client, CancellationToken ct = default)` | 304 | summary>LLM 驱动决策：获取意图并应用。</summary> |
| `NpcIntent ApplyHeuristic(string context)` | 325 | summary>本地启发式回退：按日程/关系生成行为（保证 LLM 故障时 NPC 仍行动）。</summary> |
| `NpcIntent ApplyHeuristicWithPerception(string context, NpcPerception perception)` | 345 | summary> |
| `void ApplyIntent(NpcIntent intent)` | 383 | summary>把意图应用到执行状态（设置目标/执行标志）。</summary> |
| `void Tick(float deltaSeconds, Vector3? threatPosition = null)` | 392 | summary>逐帧执行当前意图（简单行为模型：GoTo 移动 / Flee 远离 / TalkTo 保持）。</summary> |
| `void Stop()` | 413 | summary>停止当前行为。</summary> |

#### `YamaEngine.NPC.NpcQuestKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:438`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`

#### `YamaEngine.NPC.NpcQuestState`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:439`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`

#### `YamaEngine.NPC.NpcQuest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:442`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>单个 NPC 任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 444 |  |
| `string Title` | 445 |  |
| `string Description` | 446 |  |
| `NpcQuestKind Kind` | 447 |  |
| `string Target` | 448 |  |
| `int Required` | 449 |  |
| `int Progress` | 450 |  |
| `string Reward` | 451 |  |
| `NpcQuestState State` | 452 |  |
| `bool IsComplete` | 454 |  |
| `float ProgressRatio` | 455 |  |
| `void Activate()` | 458 | summary>激活任务（从 Available 进入 Active）。</summary> |
| `void Advance(int amount = 1)` | 464 | summary>推进任务进度，达到要求则完成。</summary> |
| `void Fail()` | 471 |  |

#### `YamaEngine.NPC.NpcQuestSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:475`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>任务系统：管理 NPC 的任务生命周期。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<NpcQuest> Quests` | 478 |  |
| `event Action<NpcQuest>? OnQuestCompleted` | 479 |  |
| `NpcQuest Add(NpcQuest quest)` | 481 |  |
| `NpcQuest? Find(string id)` | 487 |  |
| `IEnumerable<NpcQuest> Active` | 489 |  |
| `void ReportProgress(NpcQuestKind kind, string target, int amount = 1)` | 492 | summary>推进指定类型/目标的任务进度，并触发完成事件。</summary> |

#### `YamaEngine.NPC.NpcSocialEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:509`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>一条社交事件（可驱动对话/关系变化）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly NpcCharacter From` | 511 |  |
| `readonly NpcCharacter To` | 512 |  |
| `readonly NpcActivityKind Activity` | 513 |  |
| `readonly float Hour` | 514 |  |
| `NpcSocialEvent(NpcCharacter from, NpcCharacter to, NpcActivityKind activity, float hour)` | 515 |  |

#### `YamaEngine.NPC.NpcSocialSimulation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:525`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 群体社交模拟：基于邻近 NPC 对、当前日程活动与关系值生成社交事件。 / 复用既有群体/人群思想（MassCrowd），此处为社交层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InteractionRadius` | 527 |  |
| `float EventCooldownSeconds` | 528 |  |
| `IReadOnlyList<NpcSocialEvent> PendingEvents` | 532 |  |
| `void Update(NpcWorld world, float deltaSeconds, float hour)` | 535 | summary>扫描 NPC 群体生成社交事件（每帧调用）。</summary> |
| `IReadOnlyList<NpcSocialEvent> Drain()` | 564 | summary>取出本帧社交事件并清空。</summary> |
| `async Task UpdateWithConversationAsync(` | 577 | summary> |

#### `YamaEngine.NPC.NpcDialogueResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:628`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 间对话结果：每轮发言 + 最终关系变化。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(string Speaker, string Line)> Lines` | 630 |  |
| `float RelationshipDelta` | 631 |  |
| `bool Success` | 632 |  |

#### `YamaEngine.NPC.NpcToNpcConversation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:640`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 间 LLM 对话引擎：把社交事件变成真实多轮对话。 / 每个 NPC 用自己的心智模型（OCEAN/情感/记忆/关系）生成回应，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxTurns` | 643 |  |
| `float RelationshipSensitivity` | 644 |  |
| `NpcToNpcConversation(LLMClient client)` | 646 |  |
| `async Task<NpcDialogueResult> ConverseAsync(` | 652 | summary>两个 NPC 就某话题展开对话（多轮，LLM 驱动）。</summary> |

#### `YamaEngine.NPC.NpcActivityKindExtension`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:758`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>扩展方法：获取 NPC 活动类型的英文名（供提示词/日志使用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string NameOf(NpcActivityKind kind)` | 760 |  |

#### `YamaEngine.NPC.NpcRoutineGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrain.cs:780`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / LLM 个性化日程生成器：根据 NPC 的职业/个性/阵营生成专属一日作息。 / 让 NPC 不再是千人一面的固定作息，而是有职业特色与个性烙印的生活节奏。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRoutineGenerator(LLMClient client)` | 784 |  |
| `async Task<NpcSchedule> GenerateAsync(NpcCharacter npc, CancellationToken ct = default)` | 790 | summary>生成个性化日程：LLM 返回 JSON 时段序列，失败则启发式回退。</summary> |

### 源文件 `YamaEngine/NPC/NpcBrainWiring.cs`

该文件 114 行；下列 5 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.AI`

#### `YamaEngine.NPC.NpcBrainKeys`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/NpcBrainWiring.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>黑板键名约定（NpcBrain 与行为树/状态树共享数据协议）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Brain = "NpcBrain";           // 黑板动态键：NpcBrain 引用` | 24 |  |
| `const string IntentKind = "NpcIntentKind"; // 意图类型字符串 (GoTo/Flee/...)` | 25 |  |
| `const string GoalX = "NpcGoalX"` | 26 |  |
| `const string GoalZ = "NpcGoalZ"` | 27 |  |
| `const string Priority = "NpcPriority"` | 28 |  |
| `const string Reason = "NpcDecisionReason"` | 29 |  |
| `const string Threat = "NpcThreat";         // Flee 威胁位置 (Vector3)` | 30 |  |

#### `YamaEngine.NPC.NpcBrainResolver`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/NpcBrainWiring.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>从上下文解析 NpcBrain（UserData 优先，其次黑板动态键）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NpcBrain? FromContext(object? userData, Blackboard? blackboard)` | 36 |  |

#### `YamaEngine.NPC.BTService_NpcBrain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrainWiring.cs:44`
- 继承/泛型尾缀：`: BTService`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / 行为树服务：把 NpcBrain 当前意图同步到黑板，供 BT 条件分支判断。 / 这是"LLM 心智 → 行为树黑板"的桥接层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTService_NpcBrain()` | 46 |  |
| `override void PerformService(BTNodeContext ctx)` | 48 |  |

#### `YamaEngine.NPC.BTTask_NpcIntent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrainWiring.cs:67`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / 行为树任务：执行 NpcBrain 当前 LLM 意图。 / GoTo/Flee 逐帧推进（Running→Success），TalkTo 直接成功（对话由上层处理），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTTask_NpcIntent()` | 69 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 71 |  |

#### `YamaEngine.NPC.StateTreeTask_NpcIntent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcBrainWiring.cs:94`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / 状态树任务：执行 NpcBrain 当前 LLM 意图（对齐 UE5 StateTreeTask TickState）。 / NpcBrain 从黑板动态键 "NpcBrain" 注入（StateTreeContext 无 UserData）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateTreeTask_NpcIntent()` | 96 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 98 |  |

### 源文件 `YamaEngine/NPC/NpcDecisionSystem.cs`

该文件 192 行；下列 1 个类型声明。
文件级 using（6）：`System`, `System.Collections.Concurrent`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.AI`, `YamaEngine.ECS`

#### `YamaEngine.NPC.NpcDecisionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcDecisionSystem.cs:30`
- 继承/泛型尾缀：`: SystemBaseReal`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 决策 ECS 系统：将 NpcWorld 的行为驱动接入 ECS 帧循环。 / 注册到 SimulationSystemGroup 后每帧自动执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DecisionCooldown` | 45 | summary>NPC 决策冷却时间（秒）。</summary> |
| `bool EnableLLMDecision` | 48 | summary>是否启用 LLM 决策（false 时仅用启发式）。</summary> |
| `bool EnableSocialConversation` | 51 | summary>是否启用社交对话（需 _socialSim 非空）。</summary> |
| `float WorldHour` | 54 | summary>世界小时（0-24），供日程/环境判断。可由外部时间系统驱动。</summary> |
| `int NpcCount` | 57 | summary>已注册的 NPC 数量。</summary> |
| `NpcDecisionSystem()` | 59 |  |
| `void Configure(NpcWorld world, LLMClient? llm = null, NpcSocialSimulation? socialSim = null)` | 62 | summary>绑定 NpcWorld 与可选 LLM 客户端（在 OnCreate 前调用）。</summary> |
| `override void OnCreate()` | 69 |  |
| `override void OnDestroy()` | 75 |  |
| `override void OnUpdate(float dt)` | 81 |  |
| `NpcBrain? GetBrain(string name)` | 176 | summary>获取 NPC 的 NpcBrain（若已注册）。</summary> |
| `NpcPerception? GetPerception(string name)` | 180 | summary>获取 NPC 的感知系统（若已注册）。</summary> |
| `NpcCharacter RegisterNpc(NpcCharacter npc)` | 184 | summary>注册 NPC 到世界并创建对应 Brain。</summary> |

### 源文件 `YamaEngine/NPC/NpcSystem.cs`

该文件 567 行；下列 15 个类型声明。
文件级 using（3）：`System.Numerics`, `System.Text`, `YamaEngine.AI`

#### `YamaEngine.NPC.NpcPersonality`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>OCEAN 五因子个性模型（各因子 0..1，中位数 0.5）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Openness;          // 开放性` | 31 |  |
| `readonly float Conscientiousness; // 尽责性` | 32 |  |
| `readonly float Extraversion;      // 外向性` | 33 |  |
| `readonly float Agreeableness;     // 宜人性` | 34 |  |
| `readonly float Neuroticism;       // 神经质` | 35 |  |
| `NpcPersonality(float openness, float conscientiousness, float extraversion,` | 37 |  |
| `static NpcPersonality Balanced` | 47 |  |
| `static NpcPersonality Random(Random rng)` | 50 | summary>生成随机个性（用给定种子保证确定性）。</summary> |
| `string Describe()` | 55 | summary>把个性映射为简短中文人格描述（供 LLM 角色卡注入）。</summary> |

#### `YamaEngine.NPC.NpcEmotionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>基础情感类别（Plutchik 基础 8 情感 + 中性）。</summary>

#### `YamaEngine.NPC.NpcEmotionState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 情感状态：各情感强度 0..1，随时间指数衰减，可叠加触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DecayRate` | 86 |  |
| `float Get(NpcEmotionType e)` | 88 |  |
| `void Trigger(NpcEmotionType e, float intensity)` | 91 | summary>触发一个情感（叠加，上限 1）。</summary> |
| `void Tick(float deltaSeconds)` | 98 | summary>每帧衰减（指数衰减到 0）。</summary> |
| `NpcEmotionType Dominant` | 106 | summary>当前主导情感（最高强度，中性除外）。</summary> |
| `float DominantIntensity` | 118 | summary>主导情感强度（0..1）。</summary> |
| `static string NameOf(NpcEmotionType e)` | 121 | summary>中文情感名（供 LLM 注入）。</summary> |

#### `YamaEngine.NPC.NpcMemoryKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`

#### `YamaEngine.NPC.NpcMemoryEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>单条 NPC 记忆。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcMemoryKind Kind` | 140 |  |
| `string Subject = "";      // 关联主体（实体/事件）` | 141 |  |
| `string Content = "";      // 内容` | 142 |  |
| `float Strength = 1f;      // 0..1` | 143 |  |
| `float Importance = 1f;    // 0..1（重要记忆衰减更慢）` | 144 |  |
| `DateTime TimeUtc = DateTime.UtcNow` | 145 |  |
| `bool IsForgotten` | 147 |  |

#### `YamaEngine.NPC.NpcMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 记忆库：添加、衰减、遗忘、摘要（供 LLM 注入）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 154 |  |
| `IReadOnlyList<NpcMemoryEntry> Entries` | 155 |  |
| `void Remember(NpcMemoryKind kind, string subject, string content,` | 157 |  |
| `void Tick(float deltaSeconds)` | 180 | summary>每帧衰减：强度按重要性缩放，低于阈值被遗忘移除。</summary> |
| `IEnumerable<NpcMemoryEntry> Recall(string subject)` | 194 | summary>检索给定主体的记忆条目。</summary> |
| `string Summarize(int maxEntries = 5)` | 198 | summary>生成记忆摘要（按强度排序，供 LLM 上下文注入）。</summary> |

#### `YamaEngine.NPC.NpcRelationship`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 与其他实体的双向关系（-100 敌意 .. +100 亲密）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Value` | 214 |  |
| `float DecayPerHour` | 215 |  |
| `NpcRelationship(float initial = 0f)` | 217 |  |
| `void Change(float delta)` | 219 |  |
| `void Tick(float deltaSeconds)` | 224 |  |
| `bool IsFriendly` | 231 |  |
| `bool IsHostile` | 232 |  |
| `string Describe()` | 233 |  |

#### `YamaEngine.NPC.NpcActivityKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC`

#### `YamaEngine.NPC.NpcScheduleActivity`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>一段日程活动（按小时）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly NpcActivityKind Kind` | 248 |  |
| `readonly float StartHour, EndHour` | 249 |  |
| `NpcScheduleActivity(NpcActivityKind kind, float start, float end)` | 250 |  |
| `bool Contains(float hour)` | 254 |  |

#### `YamaEngine.NPC.NpcSchedule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 一日日程（默认作息：睡眠/工作/餐饮/社交/休闲）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<NpcScheduleActivity> Activities` | 264 |  |
| `static NpcSchedule Default()` | 266 |  |
| `NpcActivityKind GetActivity(float hour)` | 282 | summary>返回当前小时对应的活动（无匹配则为 Idle）。</summary> |
| `static string NameOf(NpcActivityKind k)` | 290 |  |

#### `YamaEngine.NPC.NpcDialogue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 对话：构建 LLM 对话（角色卡 + 个性/情感/关系/记忆注入），并驱动真实 LLM 生成回复。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<LLMMessage> History` | 307 |  |
| `int MaxHistory` | 308 |  |
| `string Persona` | 309 |  |
| `LLMConversation BuildConversation(NpcCharacter npc, string playerName)` | 312 | summary>构建 LLM 会话：系统角色卡 + 注入 NPC 心智（个性/情感/关系/记忆）+ 对话历史。</summary> |
| `string BuildSystemPrompt(NpcCharacter npc, string playerName)` | 322 | summary>构建系统提示词（角色卡 + 心智注入）。</summary> |
| `void Push(string playerInput)` | 335 | summary>把玩家的输入接入对话（记录历史，截断超限）。</summary> |
| `void PushAssistant(string reply)` | 342 | summary>记录 NPC 回复（历史）。</summary> |
| `async Task<LLMResponse> RespondAsync(NpcCharacter npc, string playerName,` | 355 | summary>LLM 驱动对话：注入玩家输入 → 调用 LLMClient → 记录历史并返回回复。</summary> |

#### `YamaEngine.NPC.NpcCharacter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>AI 驱动的 NPC 角色：个性/情感/记忆/关系/日程/对话的统一载体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 375 |  |
| `string Occupation` | 376 |  |
| `string Faction` | 377 |  |
| `Vector3 Position` | 378 |  |
| `float Health` | 379 |  |
| `NpcPersonality Personality` | 381 |  |
| `NpcEmotionState Emotion` | 382 |  |
| `NpcMemory Memory` | 383 |  |
| `NpcSchedule Schedule` | 384 |  |
| `NpcDialogue Dialogue` | 385 |  |
| `NpcNeeds Needs` | 390 | summary> |
| `NpcRelationship GetRelationship(string otherName)` | 394 |  |
| `NpcActivityKind CurrentActivity(float hour)` | 405 | summary>当前日程活动（按游戏内小时）。</summary> |
| `void Interact(NpcCharacter other, float delta = 5f, NpcEmotionType mood = NpcEmotionType.Joy)` | 408 | summary>与其他 NPC 社交互动：双向关系变化 + 触发情感 + 记录记忆。</summary> |
| `void Tick(float deltaSeconds)` | 418 | summary>NPC 每帧更新：情感衰减 + 记忆衰减 + 关系冷却。</summary> |

#### `YamaEngine.NPC.NpcWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:435`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 世界：管理所有 NPC 的注册与逐帧 Tick。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float DefaultHour = 8f` | 438 | summary>默认起始游戏内小时（决策/日程用）。</summary> |
| `IReadOnlyList<NpcCharacter> Characters` | 441 |  |
| `float TimeHours` | 442 |  |
| `NpcCharacter Register(NpcCharacter npc)` | 444 |  |
| `bool Remove(NpcCharacter npc)` | 451 |  |
| `NpcCharacter? Find(string name)` | 453 |  |
| `void Tick(float deltaSeconds, float timeScale = 1f)` | 457 | summary>推进世界时间与全部 NPC 的 Tick。</summary> |

#### `YamaEngine.NPC.NpcPerceivedEntity`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:470`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary>NPC 感知到的周围实体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 472 |  |
| `string Faction` | 473 |  |
| `NpcRelationship Relation` | 474 |  |
| `float Distance` | 475 |  |
| `bool IsHostile` | 476 |  |
| `bool IsFriendly` | 477 |  |
| `override string ToString()` | 479 |  |

#### `YamaEngine.NPC.NpcPerception`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/NpcSystem.cs:488`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / NPC 感知系统：把周围可见实体聚合成结构化感知描述， / 供 LLM 决策提示词使用（"看见谁/敌友/威胁"）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SightRange` | 491 | summary>视觉范围（米）。超出此距离的实体不可见。</summary> |
| `float FieldOfViewHalfAngle` | 493 | summary>视野半角（度）。0=全向感知。</summary> |
| `IReadOnlyList<NpcPerceivedEntity> Visible` | 495 | summary>当前感知到的实体（最近一次 Scan 的结果）。</summary> |
| `IReadOnlyList<NpcPerceivedEntity> Scan(NpcCharacter self, IReadOnlyList<NpcCharacter> others)` | 502 | summary> |
| `NpcPerceivedEntity? NearestThreat` | 527 | summary>最近的敌对实体（无则 null）。</summary> |
| `NpcPerceivedEntity? NearestInteractable` | 531 | summary>最近的可交互实体（友好/中立，非敌对）。</summary> |
| `string Describe()` | 535 | summary>把当前感知聚合成 LLM 可读的情境片段。</summary> |
| `bool TriggerThreatResponse(NpcCharacter self, float threatDist = 6f)` | 556 | summary> |

### 源文件 `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs`

该文件 131 行；下列 2 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.NPC`, `YamaEngine.Physics.Real`, `YamaEngine.Rendering`

#### `YamaEngine.NPC.ExplosionEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / 一次爆炸事件的世界坐标记录（供跨域分发）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Center` | 27 |  |
| `readonly float Radius` | 28 |  |
| `readonly float Force` | 29 |  |
| `ExplosionEvent(Vector3 center, float radius, float force)` | 31 |  |

#### `YamaEngine.NPC.PhysicsEmotionCrowdBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.NPC`
- 源码注释摘要：summary> / 跨域桥接器：把物理爆炸事件分发到 NPC 情绪系统与人群渲染系统。 / 设计原则：物理是事实源，NPC 情绪与人群反应是派生结果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FearScale` | 51 | summary>NPC 恐惧强度系数（距离爆炸中心越近，恐惧越高）。</summary> |
| `float CrowdPushScale` | 53 | summary>人群代理位移倍数（0 = 不动，1 = 完全沿径向方向被推离）。</summary> |
| `float CrowdArousalBoost` | 55 | summary>人群代理唤醒度提升系数（恐惧→唤醒，高唤醒保持高细节 LOD）。</summary> |
| `void BindPhysics(RealPhysicsEngine physics)` | 58 | summary>注册物理引擎（用于 ApplyExplosion）。</summary> |
| `void BindCrowd(CrowdRenderingSystem crowd)` | 60 | summary>注册人群渲染系统。</summary> |
| `void AddNpc(NpcCharacter npc)` | 63 | summary>添加一个 NPC（受爆炸影响触发恐惧）。</summary> |
| `void RemoveNpc(NpcCharacter npc)` | 65 | summary>移除一个 NPC。</summary> |
| `void AddAgent(MassEntityHandle handle)` | 68 | summary>注册一个人群代理（爆炸时被推离 + 唤醒度提升）。</summary> |
| `int NpcCount` | 71 | summary>已知 NPC 数量（诊断）。</summary> |
| `int AgentCount` | 73 | summary>已注册代理数量（诊断）。</summary> |
| `int Detonate(in ExplosionEvent evt)` | 79 | summary> |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs`

该文件 142 行；下列 4 个类型声明。
文件级 using（3）：`System.Numerics`, `YamaEngine.AI`, `YamaEngine.NPC`

#### `YamaEngine.NPC.Runtime.NpcCharacterHost`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:13`
- 继承/泛型尾缀：`: INpcRtHost`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>把运行时的 actorId 映射到既有 NpcCharacter。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Hour` | 17 |  |
| `NpcCharacterHost(NpcWorld world)` | 19 |  |
| `void Bind(string actorId, NpcCharacter npc)` | 20 |  |
| `string DescribePersona(string actorId)` | 25 |  |
| `float ReadValence(string actorId)` | 34 |  |
| `float ReadRelationship(string actorId, string otherId)` | 44 |  |
| `string RecallSummary(string actorId, int maxEntries)` | 47 |  |
| `void OnReflect(string actorId, string kind, string reason, float valenceDelta)` | 50 |  |

#### `YamaEngine.NPC.Runtime.NpcBrainExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:64`
- 继承/泛型尾缀：`: INpcRtExecutor`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>把仲裁出的命令交给既有 NpcBrain 执行（GoTo / Flee / TalkTo 等）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<string, Vector3>? OnPositionChanged` | 68 |  |
| `void Bind(string actorId, NpcCharacter npc, float moveSpeed = 3f)` | 70 |  |
| `bool Apply(NpcRtCommand command)` | 76 |  |
| `void Tick(string actorId, float deltaSeconds)` | 91 |  |
| `void Stop(string actorId)` | 98 |  |

#### `YamaEngine.NPC.Runtime.NpcRuntimeLlmAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:105`
- 继承/泛型尾缀：`: INpcRtLlmPort`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>把既有 LLMClient 适配成运行时端口；不接网络时留空即走确定性启发式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRuntimeLlmAdapter(LLMClient client)` | 108 |  |
| `async Task<string> CompleteAsync(string prompt, CancellationToken ct)` | 110 |  |

#### `YamaEngine.NPC.Runtime.NpcRuntimeBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>三行接入的装配工厂。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NpcRuntimeWorld Create(NpcWorld world, IEnumerable<NpcCharacter> characters,` | 120 |  |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs`

该文件 165 行；下列 2 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.NPC.Runtime.NpcRtBelief`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>一条持续信念（关于某个主体的当前认知）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Subject = ""` | 13 |  |
| `string Kind = "";             // threat / ally / resource / rumor / chem` | 14 |  |
| `Vector3 LastKnownPosition` | 15 |  |
| `float Confidence;            // 0..1` | 16 |  |
| `float Valence;               // -1..1` | 17 |  |
| `int EvidenceCount` | 18 |  |
| `double LastSeen` | 19 |  |
| `double FirstSeen` | 20 |  |
| `bool IsStale(double now, double ttl)` | 21 |  |
| `override string ToString()` | 22 |  |

#### `YamaEngine.NPC.Runtime.NpcRtBeliefStore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs:30`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary> / 信念库：同一主体的多次感知按「新证据置信度 vs 旧信念」做加权融合， / 而不是简单覆盖；矛盾效价互相削弱；过期信念自动降级而非瞬间删除。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double DefaultTtlSeconds` | 35 |  |
| `float MinConfidence` | 36 |  |
| `float DecayPerSecond` | 37 |  |
| `int CapacityPerActor` | 38 |  |
| `long TotalObservations` | 39 |  |
| `long TotalEvictions` | 40 |  |
| `NpcRtBelief Observe(string actorId, NpcRtPercept p, double now)` | 52 | summary>吸收一条感知；返回融合后的信念。</summary> |
| `NpcRtBelief Assert(string actorId, string subject, string kind,` | 82 | summary>显式断言一条信念（如从记忆召回、传闻）。</summary> |
| `void Tick(double deltaSeconds, double now)` | 87 | summary>逐帧衰减；陈旧信念降级，低于阈值移除。</summary> |
| `IReadOnlyList<NpcRtBelief> Query(string actorId, string? kind = null)` | 105 | summary>按置信度排序的当前信念；可按 kind 过滤。</summary> |
| `NpcRtBelief? TopThreat(string actorId)` | 115 | summary>最强威胁信念（供逃跑/战术决策）。</summary> |
| `void Capture(NpcRtStateBag bag, string p)` | 128 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 146 |  |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs`

该文件 140 行；下列 3 个类型声明。
文件级 using（2）：`System.Globalization`, `System.Numerics`

#### `YamaEngine.NPC.Runtime.NpcRtScope`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`

#### `YamaEngine.NPC.Runtime.NpcRtFact`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Value` | 15 |  |
| `readonly double Expiry;      // <=0 表示永不过期` | 16 |  |
| `readonly long Version` | 17 |  |
| `readonly string Writer` | 18 |  |
| `NpcRtFact(string value, double expiry, long version, string writer)` | 19 |  |

#### `YamaEngine.NPC.Runtime.NpcRuntimeBlackboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs:23`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRuntimeBlackboard(int maxLog = 512)` | 31 |  |
| `event Action<string, string, string>? OnChanged;   // key, oldValue, newValue` | 32 |  |
| `IReadOnlyList<string> ChangeLog` | 33 |  |
| `long Version` | 34 |  |
| `int Count` | 35 |  |
| `void Advance(double now)` | 40 |  |
| `void Set(NpcRtScope scope, string owner, string key, string value,` | 42 |  |
| `string? Get(string actorId, string squadId, string key)` | 54 | summary>按 个体 → 小队 → 世界 的顺序解析，个体作用域优先遮蔽。</summary> |
| `string GetString(string actorId, string squadId, string key, string d = "")` | 63 |  |
| `float GetFloat(string actorId, string squadId, string key, float d = 0)` | 65 |  |
| `bool GetBool(string actorId, string squadId, string key, bool d = false)` | 68 |  |
| `Vector3 GetVector3(string actorId, string squadId, string key, Vector3 d = default)` | 73 |  |
| `void SetVector3(NpcRtScope scope, string owner, string key, Vector3 v)` | 83 |  |
| `bool Remove(NpcRtScope scope, string owner, string key)` | 89 |  |
| `int Sweep()` | 97 | summary>清理过期事实，返回清理条数。</summary> |
| `void Capture(NpcRtStateBag bag, string prefix)` | 112 |  |
| `void Restore(NpcRtStateBag bag, string prefix)` | 125 |  |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs`

该文件 375 行；下列 6 个类型声明。

#### `YamaEngine.NPC.Runtime.NpcRtMemoryRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id = Guid.NewGuid().ToString("N")` | 11 |  |
| `string OwnerId = ""` | 12 |  |
| `NpcRtMemoryKind Kind` | 13 |  |
| `string Subject = ""` | 14 |  |
| `string Predicate = ""` | 15 |  |
| `string Content = ""` | 16 |  |
| `float Strength = 1f` | 17 |  |
| `float Importance = 0.5f` | 18 |  |
| `float Valence` | 19 |  |
| `float Confidence = 1f;       // 观察=1，转述逐跳衰减` | 20 |  |
| `string Source = "observed";  // observed / told / inferred` | 21 |  |
| `double CreatedAt` | 22 |  |
| `double LastRecalledAt` | 23 |  |
| `int RecallCount` | 24 |  |
| `int Hops` | 25 |  |
| `bool IsForgotten` | 26 |  |

#### `YamaEngine.NPC.Runtime.NpcRtMemoryStore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:29`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 33 |  |
| `IReadOnlyList<NpcRtMemoryRecord> Records` | 34 |  |
| `NpcRtMemoryRecord Remember(string owner, NpcRtMemoryKind kind, string subject,` | 36 |  |
| `IReadOnlyList<NpcRtMemoryRecord> Recall(string owner, string query,` | 54 | summary>多线索检索：词面重合 + 强度 + 重要度 + 近因 + 情绪一致性 + 置信度。</summary> |
| `void Consolidate(double deltaSeconds, double now)` | 95 | summary>巩固：反复回忆的条目加固，其余按重要度衰减；超容量淘汰最低价值。</summary> |
| `NpcRtMemoryRecord? Spread(string fromOwner, string toOwner, NpcRtMemoryRecord src,` | 124 | summary>谣言传播：置信度与强度逐跳衰减，来源强制标为 told。</summary> |
| `string Summarize(string owner, int max = 4)` | 133 |  |
| `void Capture(NpcRtStateBag bag, string p)` | 142 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 159 |  |

#### `YamaEngine.NPC.Runtime.NpcRtSocialEdge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Affinity;      // -100..100` | 187 |  |
| `float Trust;         // 0..1` | 188 |  |
| `float Familiarity;   // 0..1` | 189 |  |
| `double LastInteraction` | 190 |  |

#### `YamaEngine.NPC.Runtime.NpcRtSocialGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:193`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, NpcRtSocialEdge> Edges` | 197 |  |
| `void SetSquad(string actorId, string squadId)` | 201 |  |
| `string SquadOf(string actorId)` | 202 |  |
| `NpcRtSocialEdge Edge(string a, string b)` | 204 |  |
| `void Interact(string a, string b, float affinityDelta, double now)` | 210 |  |
| `Dictionary<string, float> Tension(IEnumerable<string> actors)` | 220 | summary>平衡三角：敌友关系不一致产生张力，返回每个 actor 的张力值。</summary> |
| `Dictionary<string, float> Contagion(string source, float sourceValence,` | 239 | summary>情绪传染：按信任 × 熟悉度扩散，返回本次收到的效价增量。</summary> |
| `IReadOnlyList<string> Allies(string actor, IEnumerable<string> actors)` | 253 |  |
| `IReadOnlyList<string> Rivals(string actor, IEnumerable<string> actors)` | 255 |  |
| `void Capture(NpcRtStateBag bag, string p)` | 258 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 273 |  |

#### `YamaEngine.NPC.Runtime.NpcRtCandidate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:291`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Kind = NpcRtIntentNames.Idle` | 293 |  |
| `NpcRtNeed Need = NpcRtNeed.Growth` | 294 |  |
| `float BaseUtility = 0.4f` | 295 |  |
| `string RequiredFact = "";      // 黑板键，为空表示无前置` | 296 |  |
| `float MinHealth = 0f` | 297 |  |

#### `YamaEngine.NPC.Runtime.NpcRtMotivationArbiter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:300`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HysteresisBonus = 0.15f;   // 当前行为惯性，防抖` | 302 |  |
| `float SwitchMargin = 0.08f;      // 切换所需超出量` | 303 |  |
| `List<NpcRtCandidate> Candidates` | 304 |  |
| `static List<NpcRtCandidate> DefaultCandidates()` | 306 |  |
| `IReadOnlyList<NpcRtArbitration> Evaluate(NpcRtActor actor,` | 319 | summary>需求缺口 × 个性 × 情感 × 关系 × 感知 → 排序后的候选。</summary> |
| `void TickNeeds(NpcRtActor actor, float deltaSeconds)` | 364 | summary>需求随时间回升（未满足则越来越强），并返回饥饿式衰减量。</summary> |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs`

该文件 236 行；下列 16 个类型声明。
文件级 using（2）：`System.Globalization`, `System.Numerics`

#### `YamaEngine.NPC.Runtime.NpcRtPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`

#### `YamaEngine.NPC.Runtime.NpcRtLod`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`

#### `YamaEngine.NPC.Runtime.NpcRtNeed`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`

#### `YamaEngine.NPC.Runtime.NpcRtMemoryKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`

#### `YamaEngine.NPC.Runtime.NpcRtIntentNames`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>行为意图白名单：所有外部（含 LLM）输入必须先过这里。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Idle = "Idle"` | 19 |  |
| `const string TalkTo = "TalkTo"` | 20 |  |
| `const string GoTo = "GoTo"` | 21 |  |
| `const string Flee = "Flee"` | 22 |  |
| `const string Work = "Work"` | 23 |  |
| `const string Socialize = "Socialize"` | 24 |  |
| `const string Quest = "Quest"` | 25 |  |
| `const string Wander = "Wander"` | 26 |  |
| `static readonly string[] All =` | 27 |  |
| `static bool IsKnown(string? kind)` | 29 |  |
| `static string Normalize(string? kind)` | 30 |  |

#### `YamaEngine.NPC.Runtime.NpcRtRandom`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>xorshift64：同种子必得同序列，用于回放与一致性校验。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRtRandom(ulong seed)` | 37 |  |
| `ulong State` | 38 |  |
| `void SetState(ulong s)` | 39 |  |
| `ulong NextUInt64()` | 40 |  |
| `double NextDouble()` | 47 |  |
| `float NextFloat()` | 48 |  |
| `int NextInt(int minInclusive, int maxExclusive)` | 49 |  |
| `float Range(float a, float b)` | 51 |  |

#### `YamaEngine.NPC.Runtime.NpcRtStateBag`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>纯文本状态袋：零序列化依赖、顺序稳定、可直接 diff。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, string> Raw` | 58 |  |
| `void Put(string k, string v)` | 59 |  |
| `void Put(string k, int v)` | 60 |  |
| `void Put(string k, long v)` | 61 |  |
| `void Put(string k, double v)` | 62 |  |
| `void Put(string k, float v)` | 63 |  |
| `void Put(string k, bool v)` | 64 |  |
| `void Put(string k, Vector3 v)` | 66 |  |
| `string? Get(string k)` | 68 |  |
| `string GetString(string k, string d = "")` | 69 |  |
| `int GetInt(string k, int d = 0)` | 70 |  |
| `long GetLong(string k, long d = 0)` | 72 |  |
| `double GetDouble(string k, double d = 0)` | 74 |  |
| `float GetFloat(string k, float d = 0)` | 76 |  |
| `bool GetBool(string k, bool d = false)` | 78 |  |
| `Vector3 GetVector3(string k, Vector3 d = default)` | 79 |  |
| `string Dump()` | 89 |  |
| `static NpcRtStateBag Parse(string? text)` | 91 |  |

#### `YamaEngine.NPC.Runtime.INpcRtStateful`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`

#### `YamaEngine.NPC.Runtime.NpcRtActor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:111`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>运行时 actor：与既有 NpcCharacter 解耦，由适配层双向同步。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 113 |  |
| `string DisplayName` | 114 |  |
| `Vector3 Position` | 115 |  |
| `Vector3 Velocity` | 116 |  |
| `float Health = 100f` | 117 |  |
| `float Valence;                 // 情绪效价 -1..1` | 118 |  |
| `float Arousal;                 // 唤醒度 0..1` | 119 |  |
| `NpcRtLod Lod = NpcRtLod.Full` | 120 |  |
| `long LastDecisionTick` | 121 |  |
| `string CurrentIntent = NpcRtIntentNames.Idle` | 122 |  |
| `readonly Dictionary<string, float> Needs = new(StringComparer.OrdinalIgnoreCase)` | 123 |  |
| `readonly Dictionary<string, float> Traits = new(StringComparer.OrdinalIgnoreCase)` | 124 |  |
| `NpcRtActor(string id, string displayName)` | 130 |  |
| `float Need(NpcRtNeed n)` | 136 |  |
| `void SetNeed(NpcRtNeed n, float v)` | 137 |  |
| `float Trait(string k)` | 138 |  |
| `void SetTrait(string k, float v)` | 139 |  |
| `void Capture(NpcRtStateBag bag, string p)` | 141 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 151 |  |

#### `YamaEngine.NPC.Runtime.NpcRtPercept`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Kind;       // sight / sound / damage / social / chem / threat` | 166 |  |
| `readonly string Subject` | 167 |  |
| `readonly Vector3 Position` | 168 |  |
| `readonly float Intensity;   // 0..1` | 169 |  |
| `readonly float Valence;     // -1..1` | 170 |  |
| `readonly double Time` | 171 |  |
| `NpcRtPercept(string kind, string subject, Vector3 position,` | 172 |  |

#### `YamaEngine.NPC.Runtime.NpcRtCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long Sequence` | 180 |  |
| `string ActorId = ""` | 181 |  |
| `string Kind = NpcRtIntentNames.Idle` | 182 |  |
| `string Target = ""` | 183 |  |
| `Vector3 TargetPosition` | 184 |  |
| `float Priority` | 185 |  |
| `string Reason = ""` | 186 |  |
| `string Source = "heuristic";   // llm \| heuristic \| reflex \| scripted` | 187 |  |
| `override string ToString()` | 188 |  |

#### `YamaEngine.NPC.Runtime.NpcRtArbitration`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Kind` | 194 |  |
| `readonly string Need` | 195 |  |
| `readonly float Score` | 196 |  |
| `readonly string Reason` | 197 |  |
| `NpcRtArbitration(string kind, string need, float score, string reason)` | 198 |  |

#### `YamaEngine.NPC.Runtime.NpcRtBudget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxFullDecisionsPerTick = 8` | 204 |  |
| `int ReducedPeriodTicks = 4` | 205 |  |
| `int DormantPeriodTicks = 16` | 206 |  |
| `int MaxLlmCallsPerWindow = 30` | 207 |  |
| `double LlmWindowSeconds = 60.0` | 208 |  |
| `int MaxPromptChars = 4000` | 209 |  |
| `int MaxReplyChars = 2000` | 210 |  |
| `int MaxRumorHops = 3` | 211 |  |

#### `YamaEngine.NPC.Runtime.INpcRtHost`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>宿主适配：把运行时状态读写映射到既有 NPC 实体。</summary>

#### `YamaEngine.NPC.Runtime.INpcRtExecutor`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:225`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>执行器适配：把仲裁结果交给行为树 / StateTree / NpcBrain。</summary>

#### `YamaEngine.NPC.Runtime.INpcRtLlmPort`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:233`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>LLM 端口：由适配层注入，运行时自身不触网。</summary>

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs`

该文件 75 行；下列 2 个类型声明。

#### `YamaEngine.NPC.Runtime.NpcRtStarvationReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Candidates` | 11 |  |
| `int Selected` | 12 |  |
| `long MaxWaitTicks` | 13 |  |
| `long MinWaitTicks` | 14 |  |
| `double MeanWaitTicks` | 15 |  |
| `int ZeroWaitSelected` | 16 |  |
| `override string ToString()` | 17 |  |

#### `YamaEngine.NPC.Runtime.NpcRtFairScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>纯函数式公平选择器：不持有状态，排序只依赖 actor 的 LastDecisionTick 与当前 TickIndex。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long Selections` | 25 |  |
| `IReadOnlyList<NpcRtActor> Select(IEnumerable<NpcRtActor> candidates,` | 27 |  |
| `NpcRtStarvationReport Diagnose(IEnumerable<NpcRtActor> candidates,` | 44 |  |
| `static bool VerifyNoStarvation(IReadOnlyList<NpcRtActor> actors,` | 61 | summary>回归判据：连续跑若干帧后，每个可决策 actor 都应至少被选中一次。</summary> |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs`

该文件 194 行；下列 2 个类型声明。
文件级 using（4）：`System.Globalization`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.NPC.Runtime.NpcRtGuardResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Kind = NpcRtIntentNames.Idle` | 15 |  |
| `string Target = ""` | 16 |  |
| `Vector3 TargetPosition` | 17 |  |
| `float Priority` | 18 |  |
| `string Reason = ""` | 19 |  |
| `string Source = "heuristic"` | 20 |  |
| `string Audit = ""` | 21 |  |
| `bool Accepted` | 22 |  |

#### `YamaEngine.NPC.Runtime.NpcRuntimeGuard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs:25`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRuntimeGuard(NpcRtBudget budget)` | 34 |  |
| `IReadOnlyList<string> AuditLog` | 35 |  |
| `long TotalCalls` | 36 |  |
| `long TotalRejects` | 37 |  |
| `string BuildPrompt(NpcRtActor actor, INpcRtHost? host,` | 43 |  |
| `static string? ExtractJsonObject(string raw)` | 64 | summary>从任意文本中抽取首个平衡 JSON 对象（抗 markdown / 前后噪声）。</summary> |
| `NpcRtGuardResult Validate(string? raw, string fallbackSource = "llm")` | 94 | summary>严格 schema 校验：未知意图、越界数值、超长字段一律拒绝。</summary> |
| `bool TryConsumeBudget(double now)` | 147 | summary>返回 false 表示预算耗尽，调用方必须走启发式。</summary> |
| `static NpcRtGuardResult Heuristic(NpcRtActor actor,` | 157 | summary>确定性启发式：与 LLM 无关，回放必一致。</summary> |
| `void Capture(NpcRtStateBag bag, string p)` | 184 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 189 |  |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs`

该文件 176 行；下列 4 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.NPC.Runtime.INpcRtPathSource`

- 类别：`public interface`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>寻路接缝：由宿主把既有 NavMesh / A* / ZoneGraph 查询结果喂进来。</summary>

#### `YamaEngine.NPC.Runtime.NpcRtStraightPathSource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:17`
- 继承/泛型尾缀：`: INpcRtPathSource`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>直线兜底：无寻路器时按等分插值给路径点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxPoints = 16` | 19 |  |
| `IReadOnlyList<Vector3> FindPath(Vector3 from, Vector3 to)` | 20 |  |

#### `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:29`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ArriveRadius` | 36 |  |
| `float StuckSpeedThreshold` | 37 |  |
| `float StuckSeconds` | 38 |  |
| `int MaxReplans` | 39 |  |
| `long TotalReplans` | 40 |  |
| `long TotalArrivals` | 41 |  |
| `INpcRtPathSource PathSource` | 42 |  |
| `int WaypointCount(string actorId)` | 44 |  |
| `int ReplanCount(string actorId)` | 46 |  |
| `Vector3? CurrentWaypoint(string actorId)` | 48 |  |
| `void SetDestination(string actorId, Vector3 from, Vector3 to)` | 51 |  |
| `Vector3? Tick(string actorId, Vector3 current, float dt)` | 64 | summary>每帧推进：返回当前应前往的点；空表示已到达或放弃。</summary> |
| `void Cancel(string actorId)` | 96 |  |
| `void Capture(NpcRtStateBag bag, string p)` | 101 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 118 |  |

#### `YamaEngine.NPC.Runtime.NpcRtWaypointExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:139`
- 继承/泛型尾缀：`: INpcRtExecutor`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>包装任意执行器：GoTo/Flee 命令自动转成路径点队列再交给底层执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRtWaypointPlanner Planner` | 142 |  |
| `NpcRtWaypointExecutor(INpcRtExecutor inner)` | 145 |  |
| `void SyncPosition(string actorId, Vector3 position)` | 147 |  |
| `bool Apply(NpcRtCommand command)` | 149 |  |
| `void Tick(string actorId, float deltaSeconds)` | 161 |  |
| `void Stop(string actorId)` | 171 |  |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs`

该文件 167 行；下列 4 个类型声明。
文件级 using（1）：`System.Diagnostics`

#### `YamaEngine.NPC.Runtime.NpcRtRingLog`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:11`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>固定容量环形命令日志：长时运行内存恒定，可快照恢复。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NpcRtRingLog(int capacity = 1024)` | 17 |  |
| `int Capacity` | 20 |  |
| `int Count` | 21 |  |
| `long TotalAdded` | 22 |  |
| `long Dropped` | 23 |  |
| `void Add(NpcRtCommand c)` | 28 |  |
| `IReadOnlyList<NpcRtCommand> Latest(int n = 16)` | 37 | summary>最近 n 条（新→旧）。</summary> |
| `IReadOnlyList<NpcRtCommand> ByActor(string actorId)` | 46 |  |
| `void Capture(NpcRtStateBag bag, string p)` | 54 |  |
| `void Restore(NpcRtStateBag bag, string p)` | 69 |  |

#### `YamaEngine.NPC.Runtime.NpcRtConflictResolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>多观察者命令仲裁：来源可信度 → 优先级 → 序号（早者稳定），防 LLM 覆盖反射行为。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ResolvedCount` | 92 |  |
| `static int SourceRank(string source)` | 94 |  |
| `NpcRtCommand Resolve(NpcRtCommand? incumbent, NpcRtCommand incoming)` | 103 |  |
| `IReadOnlyList<NpcRtCommand> MergeBatch(IEnumerable<NpcRtCommand> batch)` | 115 | summary>每个 actor 只保留一个胜出命令，输出按 actorId 排序（确定性）。</summary> |

#### `YamaEngine.NPC.Runtime.NpcRtScaleReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Actors` | 126 |  |
| `int Ticks` | 127 |  |
| `long Commands` | 128 |  |
| `int MaxCommandsPerTick` | 129 |  |
| `int BudgetViolations` | 130 |  |
| `double WallMilliseconds` | 131 |  |
| `override string ToString()` | 132 |  |

#### `YamaEngine.NPC.Runtime.NpcRtScaleProbe`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>纯计数规模探针：1000+ actor 也不依赖墙钟断言，回放必一致。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NpcRtScaleReport Run(NpcRuntimeWorld world, int ticks, float dt,` | 143 |  |

### 源文件 `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs`

该文件 363 行；下列 1 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.NPC.Runtime.NpcRuntimeWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs:10`
- 继承/泛型尾缀：`: INpcRtStateful`
- 公开/受保护成员：34
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly NpcRtBudget Budget` | 19 |  |
| `readonly NpcRuntimeBlackboard Board = new()` | 20 |  |
| `readonly NpcRtMemoryStore Memory = new()` | 21 |  |
| `readonly NpcRtSocialGraph Social = new()` | 22 |  |
| `readonly NpcRtMotivationArbiter Arbiter = new()` | 23 |  |
| `readonly NpcRuntimeGuard Guard` | 24 |  |
| `readonly NpcRtRandom Random` | 25 |  |
| `readonly NpcRtFairScheduler Fairness = new()` | 26 |  |
| `readonly NpcRtBeliefStore Beliefs = new()` | 27 |  |
| `INpcRtHost? Host` | 29 |  |
| `INpcRtExecutor? Executor` | 30 |  |
| `INpcRtLlmPort? Llm` | 31 |  |
| `Vector3 FocusPosition` | 32 |  |
| `float LodNearDistance` | 33 |  |
| `float LodFarDistance` | 34 |  |
| `double TimeSeconds` | 35 |  |
| `long TickIndex` | 36 |  |
| `float CurrentHour` | 37 |  |
| `IReadOnlyDictionary<string, NpcRtActor> Actors` | 39 |  |
| `IReadOnlyList<NpcRtCommand> Commands` | 40 |  |
| `IReadOnlyList<string> Events` | 41 |  |
| `int PendingLlmResults` | 42 |  |
| `NpcRuntimeWorld(ulong seed = 20261123UL, NpcRtBudget? budget = null)` | 44 |  |
| `NpcRtActor Register(string id, string displayName)` | 51 |  |
| `bool Remove(string id)` | 58 |  |
| `NpcRtActor? Find(string id)` | 59 |  |
| `void PushPercept(NpcRtPercept percept)` | 61 |  |
| `async Task<int> PumpLlmAsync(CancellationToken ct = default)` | 64 | summary>由外部异步驱动：把 LLM 回复灌入队列，绝不破坏 Tick 的确定性。</summary> |
| `void Tick(float deltaSeconds)` | 112 | summary>固定步推进。同种子 + 同快照 + 同 dt 序列 ⇒ 完全一致的日志与状态。</summary> |
| `static bool VerifyDeterminism(string snapshot, float dt, int ticks)` | 262 | summary>确定性自检：从同一快照跑两次，比对状态指纹。</summary> |
| `string Snapshot()` | 274 |  |
| `void Restore(string snapshot)` | 307 |  |
| `void Capture(NpcRtStateBag bag, string prefix)` | 347 |  |
| `void Restore(NpcRtStateBag bag, string prefix)` | 355 |  |

### 源文件 `YamaEngine/NPC/Runtime/SimulationCoordinator.cs`

该文件 302 行；下列 6 个类型声明。
文件级 using（3）：`System.Numerics`, `System.Text`, `YamaEngine.Physics.Reality`

#### `YamaEngine.NPC.Runtime.NpcHeatRequest`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/NPC/Runtime/SimulationCoordinator.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Cell` | 17 |  |
| `readonly double Joules` | 18 |  |
| `readonly string ActorId` | 19 |  |
| `NpcHeatRequest(int cell, double joules, string actorId)` | 20 |  |

#### `YamaEngine.NPC.Runtime.SimulationBridgeStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/SimulationCoordinator.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long PhysicsEventsSeen` | 26 |  |
| `long PerceptsEmitted` | 27 |  |
| `long HeatRequestsApplied` | 28 |  |
| `long NonFiniteRejected` | 29 |  |
| `long OutOfRangeRejected` | 30 |  |
| `long EventsDeferred;      // 因单步限流推迟到后续步的事件数` | 31 |  |
| `int PeakEventBacklog;     // 历史最大积压` | 32 |  |
| `override string ToString()` | 33 |  |

#### `YamaEngine.NPC.Runtime.ConservationGate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/SimulationCoordinator.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>守恒回归门禁：把"可接受误差"变成可断言的常量，防止后续改动悄悄破坏守恒。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double EnergyTolerance = 1e-6` | 42 |  |
| `double MassTolerance = 1e-9` | 43 |  |
| `double ElementTolerance = 1e-9` | 44 |  |
| `double MaxFluxRatio = 0.25` | 45 |  |
| `bool Pass(ConservationReport r)` | 47 |  |
| `void Assert(ConservationReport r)` | 53 |  |

#### `YamaEngine.NPC.Runtime.SimulationCoordinator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/SimulationCoordinator.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly NpcRuntimeWorld Npc` | 62 |  |
| `readonly RealityWorld Phys` | 63 |  |
| `readonly SimulationBridgeStats Stats = new()` | 64 |  |
| `readonly ConservationGate Gate = new()` | 65 |  |
| `readonly Queue<NpcHeatRequest> HeatRequests = new()` | 66 |  |
| `float FixedStep` | 68 |  |
| `float PhysicsToNpcRadius` | 69 |  |
| `int MaxActorsPerEvent` | 70 |  |
| `int MaxEventsPerStep` | 71 |  |
| `float ChemPerceptValence` | 72 |  |
| `bool EmitThreatPercepts` | 73 |  |
| `bool EnforceGateEachStep` | 74 |  |
| `double TimeSeconds` | 76 |  |
| `long StepIndex` | 77 |  |
| `SimulationCoordinator(ulong npcSeed = 20261123UL, ulong physSeed = 20261124UL,` | 80 |  |
| `void PushHeat(int cell, double joules, string actorId = "")` | 87 |  |
| `void Step(float deltaSeconds)` | 91 | summary>固定步推进：先物理 → 再桥接 → 再 NPC，顺序永远一致。</summary> |
| `void StepOnce(float dt)` | 98 |  |
| `Vector3 CellToWorld(int cell)` | 166 |  |
| `string Snapshot()` | 176 |  |
| `void Restore(string snapshot)` | 202 |  |
| `static bool VerifyDeterminism(string snapshot, float dt, int steps)` | 235 |  |
| `static bool VerifyDeterminism(string snapshot, float dt, int steps,` | 238 |  |

#### `YamaEngine.NPC.Runtime.SimulationChaos`

- 类别：`public static class`
- 声明位置：`YamaEngine/NPC/Runtime/SimulationCoordinator.cs:253`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.NPC.Runtime`
- 源码注释摘要：summary>确定性故障注入：用来验证护栏/守恒在异常输入下不崩，不含墙钟断言。</summary>

#### `YamaEngine.NPC.Runtime.ChaosReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/NPC/Runtime/SimulationCoordinator.cs:255`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.NPC.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Steps` | 257 |  |
| `int NonFiniteRejected` | 258 |  |
| `int OutOfRangeRejected` | 259 |  |
| `bool AllFinite = true` | 260 |  |
| `bool GatePassed = true` | 261 |  |
| `override string ToString()` | 262 |  |
| `static ChaosReport Run(ulong seed, int steps)` | 267 |  |

