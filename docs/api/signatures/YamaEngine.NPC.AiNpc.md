# 签名倒排索引 · `YamaEngine.NPC.AiNpc`

> 151 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 151 |
| 不同成员名 | 130 |
| 涉及类型 | 20 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActionFailed` | `AiNpcAgent` | `event Action<string, Exception?>? ActionFailed` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 113 |
| `AgentCount` | `AiNpcRuntime` | `int AgentCount` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 44 |
| `Agents` | `AiNpcRuntime` | `IReadOnlyList<AiNpcAgent> Agents` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 43 |
| `AiNpcAgent` | `AiNpcAgent` | `AiNpcAgent(` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 70 |
| `AiNpcMotionPostProcessor` | `AiNpcMotionPostProcessor` | `AiNpcMotionPostProcessor(AiNpcRigConfig config, Skeleton? skeleton)` | `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` | 45 |
| `AiNpcRuntime` | `AiNpcRuntime` | `AiNpcRuntime(AiNpcConfig? config = null,` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 20 |
| `Animation` | `AiNpcRuntime` | `AnimationRuntime? Animation` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 41 |
| `ApplyRootMotion` | `AiNpcAgent` | `bool ApplyRootMotion` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 697 |
| `AudioChunkReceived` | `AiNpcAgent` | `event Action<AiNpcAudioChunk>? AudioChunkReceived` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 110 |
| `AutoReconnect` | `MossLiveConfig` | `bool AutoReconnect` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 109 |
| `BaseEndpoint` | `KimodoMotionClient` | `string BaseEndpoint` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 51 |
| `BoneMapping` | `KimodoConvertedMotion` | `IReadOnlyDictionary<int, int> BoneMapping` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 20 |
| `Brain` | `AiNpcAgent` | `NpcBrain? Brain` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 100 |
| `BuildSkeleton` | `KimodoMotionConverter` | `static Skeleton BuildSkeleton(KimodoSkeletonDef def, IReadOnlyDictionary<string, string>? nameMap = null)` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 154 |
| `Channels` | `AiNpcAudioChunk` | `int Channels` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 27 |
| `Channels` | `MossLiveConfig` | `int Channels` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 107 |
| `Channels` | `MossSessionInfo` | `int Channels` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 84 |
| `Character` | `AiNpcAgent` | `NpcCharacter Character` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 92 |
| `Clip` | `KimodoConvertedMotion` | `required AnimationClip Clip` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 13 |
| `ClipOutputDirectory` | `KimodoConfig` | `string ClipOutputDirectory` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 97 |
| `CloseAsync` | `WebSocketMossTransport` | `async Task CloseAsync(CancellationToken ct)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 61 |
| `Config` | `AiNpcRuntime` | `AiNpcConfig Config` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 40 |
| `ConnectAsync` | `WebSocketMossTransport` | `async Task ConnectAsync(Uri uri, CancellationToken ct)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 29 |
| `ConnectTimeoutMs` | `MossLiveConfig` | `int ConnectTimeoutMs` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 108 |
| `Convert` | `KimodoMotionConverter` | `KimodoConvertedMotion Convert(KimodoMotionResponse motion, Skeleton? targetSkeleton = null, string? clipName = null, bool? embedRootMotion = null)` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 47 |
| `CreateAgent` | `AiNpcRuntime` | `AiNpcAgent CreateAgent(NpcCharacter character, SceneObject? avatar = null, bool autoStart = true,` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 48 |
| `CreateDefault` | `AiNpcConfig` | `static AiNpcConfig CreateDefault()` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 25 |
| `CurrentActionName` | `AiNpcAgent` | `string CurrentActionName` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 106 |
| `DefaultCapabilities` | `MossSessionInfo` | `static readonly string[] DefaultCapabilities =` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 86 |
| `Dispose` | `KimodoMotionClient` | `void Dispose()` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 119 |
| `DisposeAsync` | `AiNpcAgent` | `async ValueTask DisposeAsync()` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 670 |
| `DisposeAsync` | `MossLiveClient` | `async ValueTask DisposeAsync()` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 291 |
| `DisposeAsync` | `WebSocketMossTransport` | `async ValueTask DisposeAsync()` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 81 |
| `Duration` | `AiNpcAgent` | `required float Duration` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 694 |
| `DurationSeconds` | `KimodoConvertedMotion` | `float DurationSeconds` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 22 |
| `Elapsed` | `AiNpcAgent` | `float Elapsed` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 698 |
| `Emotion` | `AiNpcAgent` | `string Emotion` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 102 |
| `EnableFootIk` | `AiNpcRigConfig` | `bool EnableFootIk` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 128 |
| `EnableHipAdjustment` | `AiNpcRigConfig` | `bool EnableHipAdjustment` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 138 |
| `EnableLookAt` | `AiNpcRigConfig` | `bool EnableLookAt` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 141 |
| `Enabled` | `KimodoConfig` | `bool Enabled` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 82 |
| `Enabled` | `MossLiveConfig` | `bool Enabled` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 102 |
| `Endpoint` | `KimodoConfig` | `string Endpoint` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 84 |
| `Endpoint` | `MossLiveConfig` | `string Endpoint` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 104 |
| `ErrorReceived` | `MossLiveClient` | `event Action<string>? ErrorReceived` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 106 |
| `EventReceived` | `MossLiveClient` | `event Action<MossServerEvent>? EventReceived` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 105 |
| `FootContacts` | `KimodoConvertedMotion` | `float[][]? FootContacts` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 19 |
| `FootIkWeight` | `AiNpcRigConfig` | `float FootIkWeight` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 130 |
| `FootOffset` | `AiNpcRigConfig` | `float FootOffset` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 132 |
| `FootSolver` | `AiNpcMotionPostProcessor` | `FootIKSolver FootSolver` | `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` | 58 |
| `Fps` | `KimodoConfig` | `float Fps` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 89 |
| `Fps` | `KimodoConvertedMotion` | `float Fps` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 14 |
| `FrameCount` | `KimodoConvertedMotion` | `int FrameCount` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 15 |
| `GenerateAsync` | `KimodoMotionClient` | `async Task<KimodoMotionResponse> GenerateAsync(KimodoGenerateRequest request, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 62 |
| `GenerateAsync` | `KimodoMotionClient` | `Task<KimodoMotionResponse> GenerateAsync(` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 87 |
| `GestureLayerWeight` | `AiNpcRigConfig` | `float GestureLayerWeight` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 155 |
| `HeadBone` | `AiNpcRigConfig` | `string HeadBone` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 145 |
| `HealthAsync` | `KimodoMotionClient` | `async Task<KimodoHealthResponse> HealthAsync(CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 53 |
| `InterruptAsync` | `AiNpcAgent` | `async Task InterruptAsync(CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 182 |
| `IsConnected` | `MossLiveClient` | `bool IsConnected` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 117 |
| `IsConnected` | `WebSocketMossTransport` | `bool IsConnected` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 27 |
| `IsSpeechEvent` | `MossServerEvent` | `bool IsSpeechEvent` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 52 |
| `IsUsable` | `KimodoMotionResponse` | `bool IsUsable` | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 76 |
| `JawBone` | `LipSyncConfig` | `string JawBone` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 117 |
| `Kimodo` | `AiNpcConfig` | `KimodoConfig Kimodo` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 13 |
| `KimodoIntegrationException` | `KimodoIntegrationException` | `KimodoIntegrationException(string message, int? statusCode = null, string? body = null, Exception? inner = null)` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 24 |
| `KimodoMotionClient` | `KimodoMotionClient` | `KimodoMotionClient(KimodoConfig config, HttpClient? httpClient = null)` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 43 |
| `KimodoMotionConverter` | `KimodoMotionConverter` | `KimodoMotionConverter(KimodoConfig config, IReadOnlyDictionary<string, string>? boneMap = null)` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 37 |
| `LastError` | `AiNpcAgent` | `string? LastError` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 105 |
| `LastError` | `MossLiveClient` | `string? LastError` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 116 |
| `LastResponse` | `AiNpcAgent` | `string LastResponse` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 104 |
| `LeftFootBone` | `AiNpcRigConfig` | `string LeftFootBone` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 134 |
| `LipSync` | `AiNpcConfig` | `LipSyncConfig LipSync` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 15 |
| `Load` | `AiNpcConfig` | `static AiNpcConfig Load(string path)` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 27 |
| `LookAtChainBones` | `AiNpcRigConfig` | `string[] LookAtChainBones` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 147 |
| `LookAtFovDegrees` | `AiNpcRigConfig` | `float LookAtFovDegrees` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 151 |
| `LookAtMaxAngleDegrees` | `AiNpcRigConfig` | `float LookAtMaxAngleDegrees` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 149 |
| `LookAtWeight` | `AiNpcRigConfig` | `float LookAtWeight` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 143 |
| `MaxJawAngleDegrees` | `LipSyncConfig` | `float MaxJawAngleDegrees` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 118 |
| `MaxQueuedAudioChunks` | `MossLiveConfig` | `int MaxQueuedAudioChunks` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 111 |
| `Model` | `KimodoConfig` | `string Model` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 86 |
| `MossLive` | `AiNpcConfig` | `MossLiveConfig MossLive` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 14 |
| `MossLiveClient` | `MossLiveClient` | `MossLiveClient(MossLiveConfig config, IMossLiveTransport? transport = null)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 108 |
| `Motion` | `AiNpcAgent` | `required KimodoConvertedMotion Motion` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 693 |
| `MotionPlayed` | `AiNpcAgent` | `event Action<KimodoConvertedMotion>? MotionPlayed` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 112 |
| `MotionSource` | `AiNpcRuntime` | `IKimodoMotionSource? MotionSource` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 42 |
| `Name` | `AiNpcAgent` | `string Name` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 684 |
| `Name` | `AiNpcAgent` | `required string Name` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 691 |
| `Name` | `MossSessionInfo` | `string Name` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 80 |
| `NpcId` | `MossSessionInfo` | `string NpcId` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 79 |
| `PartialResponse` | `AiNpcAgent` | `string PartialResponse` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 103 |
| `Pcm16` | `AiNpcAudioChunk` | `required byte[] Pcm16` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 25 |
| `PelvisBone` | `AiNpcRigConfig` | `string PelvisBone` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 157 |
| `Persona` | `MossSessionInfo` | `string Persona` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 81 |
| `Process` | `AiNpcMotionPostProcessor` | `void Process(` | `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` | 69 |
| `ReceiveAsync` | `WebSocketMossTransport` | `async Task<string?> ReceiveAsync(CancellationToken ct)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 45 |
| `ReceiveTimeSeconds` | `AiNpcAudioChunk` | `double ReceiveTimeSeconds` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 29 |
| `ReconnectDelayMs` | `MossLiveConfig` | `int ReconnectDelayMs` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 110 |
| `Remaining` | `AiNpcAgent` | `float Remaining` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 686 |
| `RequestAction` | `AiNpcAgent` | `void RequestAction(string name, string prompt, float durationSeconds = 3f,` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 189 |
| `ResponseBody` | `KimodoIntegrationException` | `string? ResponseBody` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 22 |
| `Rig` | `AiNpcConfig` | `AiNpcRigConfig Rig` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 17 |
| `RightFootBone` | `AiNpcRigConfig` | `string RightFootBone` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 136 |
| `RootPositions` | `KimodoConvertedMotion` | `Vector3[] RootPositions` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 17 |
| `SampleRate` | `AiNpcAudioChunk` | `int SampleRate` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 26 |
| `SampleRate` | `MossLiveConfig` | `int SampleRate` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 106 |
| `SampleRate` | `MossSessionInfo` | `int SampleRate` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 83 |
| `Save` | `AiNpcConfig` | `void Save(string path)` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 40 |
| `SaveGeneratedClips` | `KimodoConfig` | `bool SaveGeneratedClips` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 96 |
| `ScaleToEngine` | `KimodoConfig` | `float ScaleToEngine` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 92 |
| `Seed` | `KimodoConfig` | `int Seed` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 95 |
| `SendActionResultAsync` | `MossLiveClient` | `Task SendActionResultAsync(string action, string status, float durationSeconds, string? message = null, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 184 |
| `SendAsync` | `WebSocketMossTransport` | `async Task SendAsync(string text, CancellationToken ct)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 38 |
| `SendAudioAsync` | `AiNpcAgent` | `Task SendAudioAsync(ReadOnlyMemory<byte> pcm16, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 175 |
| `SendAudioAsync` | `MossLiveClient` | `Task SendAudioAsync(ReadOnlyMemory<byte> pcm16, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 164 |
| `SendContextAsync` | `MossLiveClient` | `Task SendContextAsync(string key, string value, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 195 |
| `SendInterruptAsync` | `MossLiveClient` | `Task SendInterruptAsync(CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 181 |
| `SendSessionStartAsync` | `MossLiveClient` | `async Task SendSessionStartAsync(MossSessionInfo session, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 146 |
| `SendTextAsync` | `AiNpcAgent` | `Task SendTextAsync(string text, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 169 |
| `SendTextAsync` | `MossLiveClient` | `Task SendTextAsync(string text, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 178 |
| `Sequence` | `AiNpcAudioChunk` | `int Sequence` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 28 |
| `SetLookAtTarget` | `AiNpcAgent` | `void SetLookAtTarget(Vector3? worldPosition)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 165 |
| `ShutdownAsync` | `AiNpcRuntime` | `async Task ShutdownAsync()` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 76 |
| `Skeleton` | `KimodoConfig` | `string Skeleton` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 88 |
| `Skeleton` | `KimodoConvertedMotion` | `required Skeleton Skeleton` | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 12 |
| `Source` | `AiNpcAgent` | `required MossServerEvent Source` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 692 |
| `StartAllAsync` | `AiNpcRuntime` | `async Task StartAllAsync(CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 70 |
| `StartAsync` | `AiNpcAgent` | `async Task StartAsync(CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 116 |
| `StartAsync` | `MossLiveClient` | `async Task StartAsync(MossSessionInfo session, CancellationToken ct = default)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 120 |
| `StartPosition` | `AiNpcAgent` | `required Vector3 StartPosition` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 695 |
| `StartRotation` | `AiNpcAgent` | `required Quaternion StartRotation` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 696 |
| `State` | `AiNpcAgent` | `AiNpcState State` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 101 |
| `State` | `MossLiveClient` | `MossConnectionState State` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 115 |
| `StateChanged` | `AiNpcAgent` | `event Action<AiNpcState>? StateChanged` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 109 |
| `StatusCode` | `KimodoIntegrationException` | `int? StatusCode` | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 21 |
| `StopAsync` | `MossLiveClient` | `async Task StopAsync()` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 274 |
| `TimeoutSeconds` | `KimodoConfig` | `int TimeoutSeconds` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 90 |
| `Transcript` | `AiNpcAgent` | `IReadOnlyList<(string Speaker, string Text)> Transcript` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 107 |
| `TryDequeueAudio` | `AiNpcAgent` | `bool TryDequeueAudio(out AiNpcAudioChunk chunk)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 205 |
| `TryDequeueEvent` | `MossLiveClient` | `bool TryDequeueEvent(out MossServerEvent evt)` | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 198 |
| `Update` | `AiNpcAgent` | `void Update(float deltaSeconds)` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 142 |
| `Update` | `AiNpcRuntime` | `void Update(float deltaSeconds)` | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 63 |
| `UseRootMotion` | `KimodoConfig` | `bool UseRootMotion` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 94 |
| `Validate` | `AiNpcConfig` | `void Validate()` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 48 |
| `Version` | `MossLiveProtocol` | `const string Version = "1.0"` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 13 |
| `VisemeReceived` | `AiNpcAgent` | `event Action<string, float>? VisemeReceived` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 111 |
| `Voice` | `MossLiveConfig` | `string Voice` | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 105 |
| `Voice` | `MossSessionInfo` | `string Voice` | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 82 |
| `Weight` | `AiNpcAgent` | `float Weight` | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 685 |
| `new` | `KimodoJson` | `static readonly JsonSerializerOptions Options = new()` | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 96 |
| `static` | `AiNpcMotionPostProcessor` | `static (float Left, float Right) ExtractFootContacts(KimodoConvertedMotion? motion, float elapsed, float fps)` | `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` | 153 |
