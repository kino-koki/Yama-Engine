# API 参考 · Networking

> 源码目录 `Networking` 下 3 个 C# 文件、98 个类型声明、820 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 98 |
| 公开/受保护成员 | 820 |
| 带 XML/行注释的类型 | 96 |
| 源码行数（含注释与空行） | 6976 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Networking` — 98 个类型

## 类型与成员

### 源文件 `YamaEngine/Networking/NetworkReplication.cs`

该文件 2490 行；下列 30 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Reflection`, `System.Text`, `YamaEngine.Core`

#### `YamaEngine.Networking.NetRPCAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:35`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Networking`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RPCType Type` | 37 |  |
| `bool Reliable = true` | 38 |  |

#### `YamaEngine.Networking.RPCType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>RPC 调用方向。</summary>

#### `YamaEngine.Networking.DeliveryMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>传输可靠性等级, 用于底层通道选择。</summary>

#### `YamaEngine.Networking.BitWriter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 位级写入器: 将布尔、整数、量化浮点等以紧凑位流写入字节缓冲。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BitWriter(int capacityBytes = 1024)` | 79 |  |
| `int BitLength` | 86 | summary>当前已写入的位数。</summary> |
| `int ByteLength` | 88 | summary>当前已写入的字节数 (向上取整)。</summary> |
| `void WriteBit(bool value)` | 91 | summary>写入单个布尔位。</summary> |
| `void WriteBits(uint value, int bitCount)` | 104 | summary>写入指定位数的整数 (高位在前)。</summary> |
| `void WriteInt(int value)` | 113 | summary>写入 32 位整数。</summary> |
| `void WriteUInt(uint value)` | 116 | summary>写入 32 位无符号整数。</summary> |
| `void WriteShort(short value)` | 119 | summary>写入 16 位整数。</summary> |
| `void WriteFloatQuantized(float value, float min, float max, int bitCount = 16)` | 122 | summary>写入单精度浮点 (量化到指定位数)。</summary> |
| `void WriteVector3(Vector3 v, float min, float max, int bits = 16)` | 133 | summary>写入三维向量 (各分量分别量化)。</summary> |
| `void WriteQuaternion(Quaternion q)` | 141 | summary>写入四元数 (最小三分量编码, 节省带宽)。</summary> |
| `void WriteBytes(byte[] data, int length)` | 160 | summary>写入字节序列 (按字节对齐)。</summary> |
| `void WriteString(string value)` | 169 | summary>写入 UTF8 字符串 (长度前缀 + 字节)。</summary> |
| `void AlignToByte()` | 177 | summary>将位位置对齐到字节边界。</summary> |
| `byte[] ToArray()` | 183 | summary>获取写入结果的字节副本。</summary> |

#### `YamaEngine.Networking.BitReader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 位级读取器: 与 BitWriter 配对, 从紧凑位流中读出数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BitReader(byte[] buffer, int length)` | 207 |  |
| `int BitsRemaining` | 214 | summary>剩余可读位数。</summary> |
| `bool ReadBit()` | 217 | summary>读取单个布尔位。</summary> |
| `uint ReadBits(int bitCount)` | 227 | summary>读取指定位数的无符号整数。</summary> |
| `int ReadInt()` | 236 | summary>读取 32 位整数。</summary> |
| `uint ReadUInt()` | 239 | summary>读取 32 位无符号整数。</summary> |
| `short ReadShort()` | 242 | summary>读取 16 位整数。</summary> |
| `float ReadFloatQuantized(float min, float max, int bitCount = 16)` | 245 | summary>读取量化浮点 (反量化到原始范围)。</summary> |
| `Vector3 ReadVector3(float min, float max, int bits = 16)` | 255 | summary>读取三维向量。</summary> |
| `Quaternion ReadQuaternion()` | 264 | summary>读取四元数 (最小三分量解码)。</summary> |
| `byte[] ReadBytes(int length)` | 282 | summary>读取字节序列。</summary> |
| `string ReadString()` | 292 | summary>读取 UTF8 字符串。</summary> |
| `void AlignToByte()` | 300 | summary>对齐到字节边界。</summary> |

#### `YamaEngine.Networking.ReplicatedProperty`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:310`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>单个被复制属性的运行时元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 313 | summary>属性名。</summary> |
| `MemberInfo? Member` | 315 | summary>反射成员信息 (Field 或 Property)。</summary> |
| `Type? ValueType` | 317 | summary>值类型。</summary> |
| `bool Reliable` | 319 | summary>是否可靠传输。</summary> |
| `float Priority` | 321 | summary>复制优先级 (0~1)。</summary> |
| `float MaxUpdateRate` | 323 | summary>每秒最大同步次数。</summary> |
| `string Condition = string.Empty` | 325 | summary>条件组名。</summary> |
| `int QuantizationBits` | 327 | summary>量化位宽 (0=不压缩)。</summary> |
| `object? LastSentValue` | 329 | summary>上次发送的值。</summary> |
| `float TimeSinceLastSent` | 331 | summary>上次发送后的经过时间。</summary> |
| `int SendCounter` | 333 | summary>发送计数。</summary> |
| `bool IsDirty` | 335 | summary>属性是否在上次同步后发生变化 (Delta 判定)。</summary> |
| `ulong LastSentHash` | 337 | summary>上次发送时的属性值哈希 (用于哈希对比检测变化)。</summary> |

#### `YamaEngine.Networking.ReplicatedObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>复制对象的运行时状态, 聚合所有复制属性。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NetworkId` | 344 | summary>网络 ID。</summary> |
| `object? Target` | 346 | summary>目标对象实例。</summary> |
| `Type? ObjectType` | 348 | summary>对象类型。</summary> |
| `List<ReplicatedProperty> Properties = new()` | 350 | summary>复制属性列表。</summary> |
| `ReplicationFlags DirtyFlags` | 352 | summary>脏标记位掩码。</summary> |
| `float UpdatePriority` | 354 | summary>更新优先级 (0~1)。</summary> |
| `float LastRelevance = 1f` | 356 | summary>上次相关性分数。</summary> |
| `DateTime LastUpdateTime` | 358 | summary>上次更新时间。</summary> |
| `float TimeSinceLastUpdate` | 360 | summary>距上次更新的时间。</summary> |

#### `YamaEngine.Networking.PropertyHasher`

- 类别：`public static class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 属性哈希计算器: 为各种类型的属性值计算 64 位哈希。 / 用于 Delta 压缩时检测属性是否真正发生变化, 避免不必要的同步。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ulong ComputeHash(object? value)` | 376 | summary>计算属性值的哈希。</summary> |
| `delegate void RPCCallback(ReplicatedObject? obj, BitReader args, Guid senderConnection)` | 428 | summary>RPC 调用委托。</summary> |

#### `YamaEngine.Networking.RPCRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / RPC 注册表: 维护方法名到委托的映射, 并按类型分组, / 在收到 RPC 包时分发到对应处理器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(string name, RPCCallback callback, bool reliable = true, RPCType type = RPCType.Server)` | 440 | summary>注册一个 RPC 处理器。</summary> |
| `void RegisterType(Type type)` | 447 | summary>通过反射自动注册某类型上所有 [NetRPC] 标记的方法。</summary> |
| `bool TryGetHandler(string name, out RPCCallback handler)` | 462 | summary>尝试获取 RPC 处理器。</summary> |
| `bool TryGetMeta(string name, out NetRPCAttribute attr)` | 465 | summary>尝试获取 RPC 元数据。</summary> |
| `IEnumerable<string> RegisteredNames` | 468 | summary>已注册的 RPC 名称。</summary> |
| `int Count` | 471 | summary>已注册的 RPC 数量。</summary> |
| `void Clear()` | 474 | summary>清空所有已注册的 RPC 处理器与元数据。</summary> |

#### `YamaEngine.Networking.RelevanceQuery`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>相关性计算参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 ViewerPosition` | 489 | summary>观察者位置。</summary> |
| `float MaxRelevanceDistance = 2000f` | 491 | summary>最大相关距离 (超出则不同步)。</summary> |
| `bool FrustumCulling` | 493 | summary>是否启用视锥剔除。</summary> |
| `Vector3 FrustumMin` | 495 | summary>视锥最小角。</summary> |
| `Vector3 FrustumMax` | 497 | summary>视锥最大角。</summary> |
| `RelevanceQuery()` | 499 |  |

#### `YamaEngine.Networking.RelevanceCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:506`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 相关性与优先级计算器: 根据距离、视野、变化频率估算 / 每个复制对象的同步优先级 (0~1)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Compute(ReplicatedObject obj, RelevanceQuery query)` | 509 | summary>计算单个对象相对于观察者的相关性 (0~1)。</summary> |
| `static List<ReplicatedObject> SelectForReplication(` | 545 | summary>根据相关性与时间预算, 对对象排序并挑选本帧需同步的集合。</summary> |

#### `YamaEngine.Networking.NetworkClock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:572`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络时钟: 管理 RTT 估算、服务器时间同步与插值延迟。 / 客户端通过周期性发送时间同步请求, 估算本地与服务器的时间偏移。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LocalTime` | 588 | summary>本地时间 (秒)。</summary> |
| `float ServerTime` | 591 | summary>估算的服务器时间 (秒) = 本地时间 + 偏移。</summary> |
| `float SmoothedRtt` | 594 | summary>平滑后的往返时延 (毫秒)。</summary> |
| `float RttVariation` | 597 | summary>RTT 方差 (毫秒), 用于估算抖动。</summary> |
| `float Jitter` | 600 | summary>网络抖动 (毫秒)。</summary> |
| `float InterpolationDelay` | 603 | summary>插值延迟 (秒), 客户端渲染时延迟此值以平滑远程实体。</summary> |
| `float MinInterpolationDelay` | 610 | summary>最小插值延迟。</summary> |
| `float MaxInterpolationDelay` | 617 | summary>最大插值延迟。</summary> |
| `float SyncInterval` | 624 | summary>时间同步间隔 (秒)。</summary> |
| `int SyncCount` | 631 | summary>已完成的时间同步次数。</summary> |
| `bool IsSynchronized` | 634 | summary>是否已初始化 (至少完成一次同步)。</summary> |
| `void Update(float dt)` | 637 | summary>更新本地时钟。</summary> |
| `uint CreateSyncRequest(out float requestTime)` | 657 | summary> |
| `void ProcessSyncResponse(uint syncId, float serverTime)` | 669 | summary> |
| `float HandleSyncRequest(uint syncId)` | 713 | summary> |
| `bool ShouldSendSyncRequest()` | 719 | summary>是否需要发送时间同步请求。</summary> |
| `void Reset()` | 730 | summary>重置时钟状态。</summary> |

#### `YamaEngine.Networking.EntitySnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:750`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>单个实体的单帧状态快照, 用于插值与回滚。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NetworkId` | 753 | summary>实体网络 ID。</summary> |
| `float Timestamp` | 755 | summary>快照时间戳 (服务器时间, 秒)。</summary> |
| `Vector3 Position` | 757 | summary>位置。</summary> |
| `Quaternion Rotation` | 759 | summary>旋转。</summary> |
| `Vector3 Velocity` | 761 | summary>速度。</summary> |
| `float Health` | 763 | summary>生命值。</summary> |
| `int State` | 765 | summary>状态码。</summary> |

#### `YamaEngine.Networking.SnapshotInterpolator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 客户端插值缓冲: 使用环形缓冲区保存近期服务器快照, / 按延迟时间在两个快照间线性插值, 使远程实体运动平滑, 抵消网络抖动。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InterpolationDelay` | 783 | summary>插值延迟 (秒), 通常略大于平均往返时延的一半。</summary> |
| `float MaxExtrapolationTime` | 790 | summary>最大外插时间 (秒)。</summary> |
| `bool ExtrapolationEnabled` | 797 | summary>是否启用外插 (速度预测)。</summary> |
| `void PushSnapshot(EntitySnapshot snap)` | 804 | summary>推入一帧服务器快照。</summary> |
| `bool TryGetInterpolated(int networkId, float renderTime, out EntitySnapshot result)` | 815 | summary>取插值后的当前状态。</summary> |
| `bool TryGetLatest(int networkId, out EntitySnapshot snapshot)` | 905 | summary>获取指定实体的最新快照。</summary> |
| `void RemoveEntity(int networkId)` | 915 | summary>移除指定实体的快照缓冲。</summary> |
| `void Clear()` | 918 | summary>清空所有快照缓冲。</summary> |
| `int TrackedCount` | 921 | summary>当前追踪的实体数量。</summary> |

#### `YamaEngine.Networking.PredictedMove`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:931`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>客户端预测的一个输入帧记录, 用于与服务器结果比对。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint InputSequence` | 934 | summary>输入序列号。</summary> |
| `float Timestamp` | 936 | summary>时间戳。</summary> |
| `Vector3 InputDirection` | 938 | summary>输入方向。</summary> |
| `float DeltaTime` | 940 | summary>帧间隔。</summary> |
| `Vector3 PredictedPosition` | 942 | summary>预测位置。</summary> |
| `Quaternion PredictedRotation` | 944 | summary>预测旋转。</summary> |

#### `YamaEngine.Networking.ClientPredictionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:951`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 客户端预测系统: 本地玩家输入立即模拟, 同时记录历史预测; / 收到服务器权威状态后比对, 若有偏差则回滚到服务器状态并重放未确认输入。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint LastAckedSequence` | 964 | summary>已确认的最新序列号。</summary> |
| `int PendingMoveCount` | 966 | summary>待确认的预测帧数量。</summary> |
| `int CorrectionCount` | 968 | summary>累计纠正次数。</summary> |
| `uint RecordMove(Vector3 input, float dt, Vector3 predictedPos, Quaternion predictedRot)` | 971 | summary>记录一次本地预测移动。</summary> |
| `bool ReceiveServerState(uint ackedSequence, Vector3 serverPos, Quaternion serverRot,` | 994 | summary> |
| `void ReplayPendingInputs(Action<PredictedMove> applyInput)` | 1023 | summary>重放所有未确认的输入帧。</summary> |
| `void SetErrorTolerance(float tolerance)` | 1036 | summary>设置误差容差。</summary> |
| `void Reset()` | 1039 | summary>重置预测状态。</summary> |

#### `YamaEngine.Networking.HitboxSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1055`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>用于延迟补偿的角色碰撞体快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NetworkId` | 1058 | summary>实体网络 ID。</summary> |
| `float Timestamp` | 1060 | summary>时间戳。</summary> |
| `Vector3 Position` | 1062 | summary>位置。</summary> |
| `Vector3 HalfExtents` | 1064 | summary>半尺寸 (AABB)。</summary> |
| `float Health` | 1066 | summary>生命值。</summary> |

#### `YamaEngine.Networking.LagCompensator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1073`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 延迟补偿管理器: 维护每个实体最近 1 秒的位置历史, / 服务器收到射击请求时按客户端延迟回放历史, 进行射线命中判定。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 1081 | summary>是否启用延迟补偿。</summary> |
| `void RecordSnapshot(int networkId, float time, Vector3 pos, Vector3 halfExtents, float health)` | 1088 | summary>每帧记录实体碰撞体快照。</summary> |
| `List<int> RaycastAtTime(Vector3 rayOrigin, Vector3 rayDir, float targetTime, float maxDist)` | 1113 | summary> |
| `void Clear()` | 1167 | summary>清空所有历史记录。</summary> |

#### `YamaEngine.Networking.DeltaCompressor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / Delta 压缩器: 对比属性新旧值 (脏标记 + 哈希对比), / 生成包含变化位掩码的紧凑数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool SerializeDelta(ReplicatedObject obj, BitWriter writer)` | 1186 | summary> |
| `static void MarkDirty(ReplicatedObject obj, string propertyName)` | 1288 | summary>标记某属性为脏 (发生变化, 待同步)。</summary> |

#### `YamaEngine.Networking.ConnectionManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 连接管理器: 封装心跳发送、超时检测、可靠包重传与滑动窗口 ACK。 / 配合 NetworkSystem.NetworkConnection 使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<NetworkConnection>? OnConnectionTimeout` | 1312 | summary>连接超时事件。</summary> |
| `event Action<NetworkConnection>? OnConnectionKicked` | 1314 | summary>连接被踢出事件。</summary> |
| `void AddConnection(NetworkConnection conn)` | 1317 | summary>注册一条连接进入管理。</summary> |
| `void RemoveConnection(Guid id)` | 1320 | summary>移除连接。</summary> |
| `void Update(float dt)` | 1323 | summary>每帧更新: 心跳与超时检测。</summary> |
| `void ProcessAck(NetworkConnection conn, int ack, uint ackBits)` | 1364 | summary>处理收到的 ACK, 滑动窗口确认。</summary> |
| `int ActiveCount` | 1398 | summary>活跃连接数。</summary> |
| `IReadOnlyList<NetworkConnection> Connections` | 1409 | summary>获取所有已注册连接的只读快照。</summary> |
| `void Clear()` | 1412 | summary>移除所有连接 (不触发超时事件)。</summary> |

#### `YamaEngine.Networking.RoomState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1420`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>房间状态。</summary>

#### `YamaEngine.Networking.NetworkRoom`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1423`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>网络房间, 聚合一组连接, 维护房间内共享状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid RoomId = Guid.NewGuid()` | 1426 | summary>房间 ID。</summary> |
| `string Name = "Room"` | 1428 | summary>房间名称。</summary> |
| `string MapName = "Default"` | 1430 | summary>地图名称。</summary> |
| `int MaxPlayers = 16` | 1432 | summary>最大玩家数。</summary> |
| `RoomState State = RoomState.Lobby` | 1434 | summary>房间状态。</summary> |
| `readonly Dictionary<Guid, NetworkConnection> Members = new()` | 1436 | summary>房间成员。</summary> |
| `readonly Dictionary<string, string> Properties = new()` | 1438 | summary>房间自定义属性。</summary> |
| `DateTime CreatedAt = DateTime.Now` | 1440 | summary>创建时间。</summary> |
| `Guid HostConnectionId` | 1442 | summary>主机连接 ID。</summary> |
| `int PlayerCount` | 1445 | summary>当前玩家数。</summary> |
| `bool IsFull` | 1447 | summary>房间是否已满。</summary> |
| `bool HasMember(Guid connId)` | 1449 | summary>是否包含指定成员。</summary> |
| `bool Join(NetworkConnection conn)` | 1452 | summary>加入房间。</summary> |
| `void Leave(Guid connId)` | 1460 | summary>离开房间。</summary> |
| `void Broadcast(NetworkPacket packet, Guid? except = null)` | 1463 | summary>广播房间内消息给所有成员 (除发送者)。</summary> |

#### `YamaEngine.Networking.LobbySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1476`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 大厅系统: 管理多个房间的创建、查询、匹配与销毁。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<NetworkRoom>? OnRoomCreated` | 1483 | summary>房间创建事件。</summary> |
| `event Action<NetworkRoom>? OnRoomDestroyed` | 1485 | summary>房间销毁事件。</summary> |
| `NetworkRoom CreateRoom(string name, string map, int maxPlayers, Guid hostConnId)` | 1488 | summary>创建一个新房间。</summary> |
| `NetworkRoom Matchmake(NetworkConnection conn, string map, int maxPlayers)` | 1503 | summary>按匹配规则寻找一个可加入的房间, 找不到则创建。</summary> |
| `void DestroyRoom(Guid roomId)` | 1523 | summary>销毁房间。</summary> |
| `NetworkRoom? GetRoomOfConnection(Guid connId)` | 1535 | summary>获取连接所在房间。</summary> |
| `List<NetworkRoom> ListRooms()` | 1543 | summary>列出所有房间。</summary> |
| `int RoomCount` | 1546 | summary>房间数量。</summary> |
| `void ClearRooms()` | 1549 | summary>销毁所有房间, 触发 OnRoomDestroyed 事件。</summary> |

#### `YamaEngine.Networking.TransportStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1564`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>传输层统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong BytesSent` | 1567 | summary>已发送字节数。</summary> |
| `ulong BytesReceived` | 1569 | summary>已接收字节数。</summary> |
| `ulong PacketsSent` | 1571 | summary>已发送包数。</summary> |
| `ulong PacketsReceived` | 1573 | summary>已接收包数。</summary> |
| `ulong PacketsLost` | 1575 | summary>丢包数。</summary> |

#### `YamaEngine.Networking.INetworkTransport`

- 类别：`public interface`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1586`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络传输层抽象接口。 / 实现方需对接具体库 (如 ENet / LiteNetLib), 提供:

#### `YamaEngine.Networking.TransportEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1614`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>传输层事件类型。</summary>

#### `YamaEngine.Networking.TransportEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1617`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>传输层事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransportEventType Type` | 1620 | summary>事件类型。</summary> |
| `Guid ConnectionId` | 1622 | summary>连接 ID。</summary> |
| `byte[] Data` | 1624 | summary>负载数据。</summary> |
| `int DataLength` | 1626 | summary>负载长度。</summary> |
| `string Message` | 1628 | summary>附加消息。</summary> |

#### `YamaEngine.Networking.EnetTransportStub`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1638`
- 继承/泛型尾缀：`: INetworkTransport`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 基于 ENet 风格的内存环回传输层实现。 / 不依赖原生库: 在单进程内模拟服务器/客户端数据收发, Send/Broadcast 会将数据

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 1642 |  |
| `bool IsConnected` | 1643 |  |
| `uint SendSeq` | 1644 |  |
| `uint RecvSeq` | 1645 |  |
| `bool Loopback` | 1656 | summary>是否将发送数据环回到本地接收队列 (单进程端到端测试)。默认开启。</summary> |
| `float SimulatedLoss` | 1658 | summary>模拟丢包率 [0,1], 0 表示不丢包。仅作用于不可靠数据包。</summary> |
| `float SimulatedLatency` | 1660 | summary>模拟延迟 (毫秒), 0 表示无延迟。</summary> |
| `bool IsServer` | 1663 | summary>是否为服务器。</summary> |
| `bool IsRunning` | 1665 | summary>是否正在运行。</summary> |
| `bool StartServer(int port, int maxConnections)` | 1668 | summary>启动服务器。</summary> |
| `bool Connect(string host, int port)` | 1676 | summary>作为客户端连接。</summary> |
| `void Disconnect(Guid connectionId)` | 1687 | summary>断开指定连接。</summary> |
| `void Stop()` | 1694 | summary>停止传输层。</summary> |
| `void Send(Guid connectionId, byte[] data, int length, DeliveryMode mode)` | 1703 | summary>发送数据。</summary> |
| `void Broadcast(byte[] data, int length, DeliveryMode mode)` | 1743 | summary>广播数据。</summary> |
| `bool Poll(out TransportEvent evt)` | 1751 | summary>轮询事件。</summary> |
| `TransportStats GetStats()` | 1759 | summary>获取统计。</summary> |

#### `YamaEngine.Networking.ServerInputQueue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1771`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 服务器权威输入队列: 收集来自客户端的输入帧, / 按序列号排序后顺序处理, 保证服务器权威状态的一致性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Sequence` | 1775 |  |
| `Guid SenderConnection` | 1776 |  |
| `float Timestamp` | 1777 |  |
| `Vector3 InputDirection` | 1778 |  |
| `float DeltaTime` | 1779 |  |
| `byte[]? ExtraData` | 1780 |  |
| `void PushInput(Guid connectionId, uint sequence, Vector3 inputDir, float dt, byte[]? extraData = null)` | 1788 | summary>推入一个客户端输入。</summary> |
| `bool TryDequeue(Guid connectionId, out uint sequence, out Vector3 inputDir, out float dt, out byte[]? extraData)` | 1819 | summary>尝试取出下一个待处理的输入 (按序列号顺序)。</summary> |
| `uint GetLastProcessedSequence(Guid connectionId)` | 1841 | summary>获取指定连接最后处理的输入序列号。</summary> |
| `void ClearConnection(Guid connectionId)` | 1847 | summary>清空指定连接的输入队列。</summary> |
| `void Clear()` | 1854 | summary>清空所有输入队列。</summary> |

#### `YamaEngine.Networking.NetworkReplicationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkReplication.cs:1874`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络复制系统主类。 / 负责调度属性复制、RPC 调度、相关性筛选、Delta 压缩、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RPCRegistry RPCs` | 1905 | summary>RPC 注册表。</summary> |
| `SnapshotInterpolator Interpolator` | 1907 | summary>插值器 (客户端用于平滑远程实体)。</summary> |
| `ClientPredictionSystem Prediction` | 1909 | summary>客户端预测系统。</summary> |
| `LagCompensator LagCompensation` | 1911 | summary>延迟补偿器。</summary> |
| `ConnectionManager Connections` | 1913 | summary>连接管理器。</summary> |
| `LobbySystem Lobby` | 1915 | summary>大厅系统。</summary> |
| `NetworkClock Clock` | 1917 | summary>网络时钟。</summary> |
| `ServerInputQueue ServerInputs` | 1919 | summary>服务器输入队列 (仅服务器使用)。</summary> |
| `bool IsServer` | 1922 | summary>是否为服务器。</summary> |
| `bool IsClient` | 1924 | summary>是否为客户端。</summary> |
| `int ObjectCount` | 1926 | summary>复制对象数量。</summary> |
| `float ReplicationRate` | 1928 | summary>复制速率 (Hz)。</summary> |
| `NetworkReplicationSystem()` | 1935 | summary>构造网络复制系统。</summary> |
| `void Initialize(YamaEngine.Core.NetworkConfig config)` | 1944 | summary> |
| `void Update(float dt)` | 1967 | summary>以秒为步长驱动复制管线。</summary> |
| `void Dispose()` | 1978 | summary>释放复制系统资源。</summary> |
| `void SetTransport(INetworkTransport transport)` | 1990 | summary>注入自定义传输层实现。</summary> |
| `void StartServer(int port, int maxPlayers)` | 1993 | summary>作为服务器启动复制系统。</summary> |
| `void StartClient(string host, int port)` | 2000 | summary>作为客户端启动并连接服务器。</summary> |
| `void Stop()` | 2007 | summary>停止复制系统。</summary> |
| `int RegisterObject(object target)` | 2021 | summary>注册一个可复制对象, 通过反射收集其 [Replicated] 字段。</summary> |
| `void UnregisterObject(int networkId)` | 2037 | summary>注销可复制对象。</summary> |
| `ReplicatedObject? GetObject(int networkId)` | 2044 | summary>获取可复制对象。</summary> |
| `void MarkDirty(int networkId, string propertyName)` | 2102 | summary>标记某对象的某属性为脏。</summary> |
| `void CallServerRPC(string name, Action<BitWriter>? writeArgs = null, DeliveryMode mode = DeliveryMode.ReliableOrdered)` | 2111 | summary>调用一个 Server RPC (客户端 -> 服务器)。</summary> |
| `void CallClientRPC(Guid targetConn, string name, Action<BitWriter>? writeArgs = null, DeliveryMode mode = DeliveryMode.ReliableOrdered)` | 2122 | summary>调用一个 Client RPC (服务器 -> 拥有者客户端)。</summary> |
| `void CallMulticastRPC(string name, Action<BitWriter>? writeArgs = null, DeliveryMode mode = DeliveryMode.ReliableOrdered)` | 2133 | summary>调用一个 Multicast RPC (服务器 -> 所有客户端)。</summary> |
| `void SendPlayerInput(uint inputSequence, Vector3 inputDir, float dt, byte[]? extraData = null)` | 2150 | summary> |
| `void SendTimeSyncRequest()` | 2179 | summary>客户端发送时间同步请求。</summary> |
| `void Update(EngineTime time)` | 2195 | summary>每帧驱动复制管线。</summary> |
| `void SetRelevanceQuery(RelevanceQuery query)` | 2460 | summary>设置相关性查询参数。</summary> |
| `void SetInterpolationDelay(float delay)` | 2463 | summary>设置插值延迟。</summary> |
| `string GetStatsSummary()` | 2470 | summary>获取统计摘要字符串。</summary> |

### 源文件 `YamaEngine/Networking/NetworkSystem.cs`

该文件 2323 行；下列 17 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text`, `System.Threading`, `YamaEngine.Core`, `YamaEngine.Network`

#### `YamaEngine.Networking.PacketType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>网络包类型标识。</summary>

#### `YamaEngine.Networking.ReplicationFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`

#### `YamaEngine.Networking.NetMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>网络运行模式。</summary>

#### `YamaEngine.Networking.ChannelType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:87`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>通道类型, 决定可靠性与有序性。</summary>

#### `YamaEngine.Networking.RingBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:110`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 泛型环形缓冲区: 固定容量, 满时覆盖最旧元素。 / 适用于网络快照、历史状态回放等需要固定窗口的场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 117 | summary>缓冲区容量。</summary> |
| `int Count` | 120 | summary>当前元素数量。</summary> |
| `bool IsFull` | 123 | summary>缓冲区是否已满 (下一次写入将覆盖最旧元素)。</summary> |
| `RingBuffer(int capacity)` | 126 | param name="capacity">缓冲区容量 (必须大于 0)。</param> |
| `void Push(T item)` | 135 | summary>推入一个元素; 若缓冲区已满则覆盖最旧元素。</summary> |
| `T this[int index]` | 143 | summary>按索引访问元素 (0 = 最旧, Count-1 = 最新)。</summary> |
| `T Latest` | 155 | summary>获取最新元素 (若缓冲区为空返回 default)。</summary> |
| `T Oldest` | 158 | summary>获取最旧元素 (若缓冲区为空返回 default)。</summary> |
| `void Clear()` | 161 | summary>清空缓冲区。</summary> |
| `List<T> ToList()` | 170 | summary>将所有元素按时间顺序 (旧 -> 新) 拷贝到列表。</summary> |

#### `YamaEngine.Networking.NetworkPacket`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络数据包: 封装一次传输的完整数据单元。 / 包含序列号、ACK 信息、分片元数据与通道标识。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PacketType Type` | 190 | summary>包类型。</summary> |
| `int SequenceNumber` | 192 | summary>包序列号 (用于可靠通道排序与 ACK)。</summary> |
| `int AckNumber` | 194 | summary>确认号: 已收到的最新连续序列号。</summary> |
| `uint AckBits` | 196 | summary>ACK 位掩码: AckNumber 之前 32 个包的接收状态。</summary> |
| `DateTime Timestamp` | 198 | summary>发送时间戳。</summary> |
| `float LatencyMs` | 200 | summary>估算延迟 (毫秒)。</summary> |
| `byte[] Data = Array.Empty<byte>()` | 202 | summary>负载数据。</summary> |
| `int DataLength` | 204 | summary>负载有效长度。</summary> |
| `bool IsReliable` | 206 | summary>是否可靠传输 (需要 ACK 确认)。</summary> |
| `bool IsOrdered` | 208 | summary>是否有序传输。</summary> |
| `int RetryCount` | 210 | summary>重传次数。</summary> |
| `DateTime LastSendTime` | 212 | summary>上次发送时间 (用于重传计时)。</summary> |
| `ChannelType Channel = ChannelType.UnreliableUnordered` | 214 | summary>所属通道。</summary> |
| `int MessageId` | 216 | summary>分片所属消息 ID (0 = 非分片)。</summary> |
| `int FragmentIndex` | 218 | summary>分片索引 (从 0 开始)。</summary> |
| `int FragmentCount` | 220 | summary>分片总数。</summary> |
| `bool IsFragment` | 223 | summary>是否为分片包。</summary> |
| `override string ToString()` | 225 |  |

#### `YamaEngine.Networking.NetworkConnection`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:242`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络连接: 表示一个远端端点的完整连接状态。 / 包含传输统计、可靠/不可靠通道实例与分片重组器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 245 | summary>连接唯一 ID。</summary> |
| `string Address = string.Empty` | 247 | summary>远端地址。</summary> |
| `int Port` | 249 | summary>远端端口。</summary> |
| `ConnectionState State` | 251 | summary>连接状态。</summary> |
| `int PlayerId` | 253 | summary>玩家 ID (服务器为 0)。</summary> |
| `string PlayerName = string.Empty` | 255 | summary>玩家名称。</summary> |
| `DateTime ConnectedAt` | 257 | summary>连接建立时间。</summary> |
| `TimeSpan ConnectionTime` | 259 | summary>连接持续时间。</summary> |
| `float RoundTripTime` | 261 | summary>往返时延 (毫秒)。</summary> |
| `float SmoothedRtt` | 263 | summary>平滑后的 RTT (EWMA)。</summary> |
| `float RttVariation` | 265 | summary>RTT 方差 (用于抖动估算)。</summary> |
| `float Jitter` | 267 | summary>网络抖动 (毫秒)。</summary> |
| `float PacketLossPercent` | 269 | summary>丢包率百分比。</summary> |
| `int PacketsSent` | 271 | summary>已发包数。</summary> |
| `int PacketsReceived` | 273 | summary>已收包数。</summary> |
| `int BytesSent` | 275 | summary>已发送字节数。</summary> |
| `int BytesReceived` | 277 | summary>已接收字节数。</summary> |
| `uint LastAcked` | 279 | summary>已确认的最新连续序列号。</summary> |
| `int LastSequenceNumber` | 281 | summary>本地发送序列号 (下一个可用)。</summary> |
| `float TimeSinceLastPacket` | 283 | summary>距上次收到包的时间 (秒)。</summary> |
| `float TimeoutThreshold = 30f` | 285 | summary>超时阈值 (秒)。</summary> |
| `int Priority` | 287 | summary>连接优先级 (影响带宽分配)。</summary> |
| `Dictionary<string, object> Tags = new()` | 289 | summary>自定义标签。</summary> |
| `readonly ReliableChannel Reliable = new()` | 292 | summary>可靠通道 (保证到达 + 有序/无序)。</summary> |
| `readonly UnreliableChannel Unreliable = new()` | 294 | summary>不可靠通道 (最低延迟 + 可选有序)。</summary> |
| `readonly FragmentReassembler Reassembler = new()` | 296 | summary>分片重组器。</summary> |
| `readonly Queue<NetworkPacket> SendQueue = new()` | 299 | summary>发送队列 (待发出的包)。</summary> |
| `readonly Queue<NetworkPacket> ReceiveQueue = new()` | 301 | summary>接收队列 (已收到待处理的包)。</summary> |
| `readonly Dictionary<int, NetworkPacket> UnackedPackets = new()` | 303 | summary>未确认的可靠包 (序列号 -> 包)。</summary> |
| `bool IsConnected` | 306 | summary>是否已连接。</summary> |
| `bool IsServer` | 308 | summary>是否为服务器连接。</summary> |
| `float OneWayLatency` | 311 | summary>估算的延迟 (单向, 毫秒)。</summary> |

#### `YamaEngine.Networking.NetworkEntity`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络实体: 一个可在网络间同步的游戏对象。 / 包含变换、状态、所有权与插值/预测辅助字段。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 325 | summary>实体网络 ID。</summary> |
| `Guid OwnerConnection` | 327 | summary>拥有者连接 ID。</summary> |
| `int OwnerPlayerId` | 329 | summary>拥有者玩家 ID。</summary> |
| `bool HasAuthority` | 331 | summary>本地是否拥有权威。</summary> |
| `bool IsPlayerControlled` | 333 | summary>是否由玩家控制。</summary> |
| `float Relevance = 1f` | 335 | summary>相关性分数 (0~1)。</summary> |
| `ReplicationFlags DirtyFlags` | 337 | summary>脏标记 (哪些属性需要同步)。</summary> |
| `Vector3 Position` | 339 | summary>当前位置。</summary> |
| `Quaternion Rotation = Quaternion.Identity` | 341 | summary>当前旋转。</summary> |
| `Vector3 Velocity` | 343 | summary>当前速度。</summary> |
| `Vector3 Scale = Vector3.One` | 345 | summary>缩放。</summary> |
| `float Health = 100f` | 347 | summary>生命值。</summary> |
| `int State` | 349 | summary>状态码。</summary> |
| `Dictionary<string, object> Properties = new()` | 351 | summary>自定义属性。</summary> |
| `DateTime LastUpdateTime` | 353 | summary>上次更新时间。</summary> |
| `float UpdateInterval = 0.033f` | 355 | summary>同步间隔 (秒)。</summary> |
| `float TimeSinceLastUpdate` | 357 | summary>距上次同步的时间 (秒)。</summary> |
| `int PredictionErrorCount` | 359 | summary>预测错误计数。</summary> |
| `Vector3 PreviousPosition` | 363 | summary>上一帧位置 (用于插值)。</summary> |
| `Vector3 TargetPosition` | 365 | summary>目标位置 (最新快照)。</summary> |
| `Quaternion TargetRotation = Quaternion.Identity` | 367 | summary>目标旋转 (最新快照)。</summary> |
| `float LastSnapshotTime` | 369 | summary>上次快照时间戳。</summary> |
| `bool IsInterpolating` | 371 | summary>是否正在插值中。</summary> |
| `float InterpolationAlpha` | 373 | summary>插值进度 [0, 1]。</summary> |

#### `YamaEngine.Networking.NetworkRPC`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:381`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>RPC 调用请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NetworkRPC()` | 383 |  |
| `string Name = string.Empty` | 386 | summary>RPC 方法名。</summary> |
| `Guid TargetConnection` | 388 | summary>目标连接 ID。</summary> |
| `int TargetPlayerId` | 390 | summary>目标玩家 ID。</summary> |
| `bool SendToAll` | 392 | summary>是否发送给所有人。</summary> |
| `bool SendToServer` | 394 | summary>是否发送到服务器。</summary> |
| `bool SendToOwner` | 396 | summary>是否发送给拥有者。</summary> |
| `byte[] Data = Array.Empty<byte>()` | 398 | summary>负载数据。</summary> |
| `DateTime SentTime` | 400 | summary>发送时间。</summary> |
| `float ExpiryTime = 5f` | 402 | summary>过期时间 (秒)。</summary> |
| `bool Reliable = true` | 404 | summary>是否可靠传输。</summary> |

#### `YamaEngine.Networking.FragmentReassembler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 消息分片重组器: 将大消息拆分为分片发送, 接收端按消息 ID 收集并重组。 / 每个连接拥有独立实例, 避免跨连接分片混淆。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int FragmentSize = 1024` | 418 | summary>单分片最大字节数。</summary> |
| `const int MaxMessageSize = 65536` | 420 | summary>最大消息大小 (64KB)。</summary> |
| `readonly int MessageId` | 431 |  |
| `readonly int FragmentCount` | 432 |  |
| `readonly byte[][] Fragments` | 433 |  |
| `readonly bool[] Received` | 434 |  |
| `int ReceivedCount` | 435 |  |
| `float Age` | 436 |  |
| `FragmentSet(int messageId, int fragmentCount)` | 438 |  |
| `bool IsComplete` | 448 |  |
| `byte[] Reassemble()` | 450 |  |
| `List<NetworkPacket> Fragment(byte[] data, int length)` | 467 | summary>将一条大消息拆分为分片包列表。</summary> |
| `bool ReceiveFragment(NetworkPacket packet, out byte[]? reassembled)` | 514 | summary>接收一个分片包, 返回是否已完成重组 (若完成则 out 完整数据)。</summary> |
| `void Update(float dt)` | 557 | summary>更新重组器, 清理超时的未完成分片集合。</summary> |
| `void Clear()` | 590 | summary>清空所有重组集合。</summary> |

#### `YamaEngine.Networking.ReliableChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:606`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 可靠通道: 实现滑动窗口 ACK 确认与超时重传机制。 / 支持有序 (等待前序包到达后交付) 与无序 (到达即交付) 两种模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UnackedCount` | 621 | summary>未确认的包数量。</summary> |
| `int NextSequence` | 627 | summary>下一个发送序列号。</summary> |
| `NetworkPacket CreatePacket(byte[] data, int length, bool ordered)` | 630 | summary>创建一个可靠包, 分配序列号并加入未确认队列。</summary> |
| `bool Receive(NetworkPacket packet, out int ackSeq, out uint ackBits)` | 653 | summary>接收一个可靠包, 返回是否需要发送 ACK。</summary> |
| `void ProcessAcks(int ack, uint ackBits)` | 692 | summary>处理收到的 ACK, 移除已确认的包。</summary> |
| `List<NetworkPacket> Update(float dt)` | 708 | summary>更新通道: 检查超时未确认的包并标记重传。</summary> |
| `bool TryDequeue(out NetworkPacket? packet)` | 743 | summary>尝试取出一个已按序到达的包。</summary> |
| `void Reset()` | 750 | summary>重置通道状态。</summary> |

#### `YamaEngine.Networking.UnreliableChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 不可靠通道: 无重传, 最低延迟。 / 有序模式下丢弃序列号小于已接收的包, 保证只处理最新数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NextSequence` | 781 | summary>下一个发送序列号。</summary> |
| `NetworkPacket CreatePacket(byte[] data, int length, bool sequenced)` | 784 | summary>创建一个不可靠包。</summary> |
| `bool Receive(NetworkPacket packet)` | 803 | summary>接收一个不可靠包, 有序模式下丢弃旧包。</summary> |
| `bool TryDequeue(out NetworkPacket? packet)` | 820 | summary>尝试取出一个包。</summary> |
| `void Reset()` | 827 | summary>重置通道状态。</summary> |

#### `YamaEngine.Networking.ClientInputFrame`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:844`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>客户端预测的单帧输入记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Sequence` | 847 | summary>输入序列号 (递增)。</summary> |
| `float Timestamp` | 849 | summary>时间戳 (秒)。</summary> |
| `float DeltaTime` | 851 | summary>帧间隔 (秒)。</summary> |
| `Vector3 InputDirection` | 853 | summary>输入方向 (已归一化)。</summary> |
| `bool Jump` | 855 | summary>是否跳跃。</summary> |
| `Vector3 PredictedPosition` | 857 | summary>预测得到的位置。</summary> |
| `Quaternion PredictedRotation` | 859 | summary>预测得到的旋转。</summary> |
| `byte[]? ExtraData` | 861 | summary>附加输入数据。</summary> |

#### `YamaEngine.Networking.ClientPredictionEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:868`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 客户端预测引擎: 本地玩家输入立即模拟并记录历史预测帧。 / 收到服务器权威状态后比对, 若偏差超过容差则回滚到服务器状态并重放未确认输入。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint LastAckedSequence` | 882 | summary>已确认的最新序列号。</summary> |
| `int PendingMoveCount` | 884 | summary>待确认的预测帧数量。</summary> |
| `float ErrorTolerance` | 886 | summary>预测误差容差 (单位距离)。</summary> |
| `float CorrectionSmoothing` | 892 | summary>纠正平滑系数 (0=瞬移, 1=不纠正)。</summary> |
| `int CorrectionCount` | 898 | summary>累计纠正次数。</summary> |
| `bool HasPendingCorrection` | 900 | summary>是否有待应用的纠正。</summary> |
| `uint RecordMove(Vector3 inputDir, float dt, Vector3 predictedPos, Quaternion predictedRot,` | 905 | summary> |
| `bool ReceiveServerState(uint ackedSequence, Vector3 serverPos, Quaternion serverRot,` | 931 | summary> |
| `void ReplayPendingInputs(Action<ClientInputFrame> applyInput)` | 965 | summary> |
| `void Reset()` | 982 | summary>重置预测状态。</summary> |

#### `YamaEngine.Networking.InterpolationSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:1000`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>实体单帧插值快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 1003 | summary>实体 ID。</summary> |
| `float Timestamp` | 1005 | summary>快照时间戳 (服务器时间, 秒)。</summary> |
| `Vector3 Position` | 1007 | summary>位置。</summary> |
| `Quaternion Rotation` | 1009 | summary>旋转。</summary> |
| `Vector3 Velocity` | 1011 | summary>速度。</summary> |

#### `YamaEngine.Networking.EntityInterpolationEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:1019`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 实体插值引擎: 为每个实体维护一个快照环形缓冲区, / 在两个快照间进行位置线性插值与旋转球面插值 (Slerp)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InterpolationDelay` | 1028 | summary>插值延迟 (秒), 通常略大于平均往返时延的一半。</summary> |
| `float MaxExtrapolationTime` | 1035 | summary>最大外插时间 (秒), 超出后停止预测。</summary> |
| `bool ExtrapolationEnabled` | 1042 | summary>是否启用外插 (速度预测)。</summary> |
| `int TrackedCount` | 1049 | summary>当前追踪的实体数量。</summary> |
| `void PushSnapshot(InterpolationSnapshot snapshot)` | 1052 | summary>推入一帧服务器快照。</summary> |
| `bool TryGetState(int entityId, float renderTime,` | 1065 | summary> |
| `void RemoveEntity(int entityId)` | 1150 | summary>移除指定实体的快照缓冲。</summary> |
| `void Clear()` | 1153 | summary>清空所有快照缓冲。</summary> |

#### `YamaEngine.Networking.NetworkSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/NetworkSystem.cs:1166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：61
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 网络核心系统: 管理连接生命周期、可靠/不可靠通道、消息分片重组、 / 客户端预测与服务器回滚、实体插值与外插。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<NetworkConnection>? OnConnected` | 1222 | summary>连接建立事件。</summary> |
| `event Action<NetworkConnection>? OnDisconnected` | 1224 | summary>连接断开事件。</summary> |
| `event Action<NetworkEntity>? OnEntitySpawned` | 1226 | summary>实体生成事件。</summary> |
| `event Action<NetworkEntity>? OnEntityDestroyed` | 1228 | summary>实体销毁事件。</summary> |
| `event Action<NetworkRPC>? OnRPCReceived` | 1230 | summary>RPC 接收事件。</summary> |
| `event Action<string>? OnLogMessage` | 1232 | summary>日志事件。</summary> |
| `NetMode Mode` | 1237 | summary>当前网络模式。</summary> |
| `ConnectionState State` | 1239 | summary>连接状态。</summary> |
| `bool IsServer` | 1241 | summary>是否为服务器。</summary> |
| `bool IsClient` | 1243 | summary>是否为客户端。</summary> |
| `bool IsP2P` | 1245 | summary>是否为 P2P 模式。</summary> |
| `int ConnectionCount` | 1247 | summary>当前连接数。</summary> |
| `int EntityCount` | 1249 | summary>当前实体数。</summary> |
| `float TickRate` | 1251 | summary>Tick 速率。</summary> |
| `int Port` | 1253 | summary>服务器端口。</summary> |
| `int LocalPlayerId` | 1255 | summary>本地玩家 ID。</summary> |
| `Guid LocalConnectionId` | 1257 | summary>本地连接 ID。</summary> |
| `int MaxPlayers` | 1259 | summary>最大玩家数。</summary> |
| `int TotalPacketsSent` | 1261 | summary>总发送包数。</summary> |
| `int TotalPacketsReceived` | 1263 | summary>总接收包数。</summary> |
| `int TotalBytesSent` | 1265 | summary>总发送字节数。</summary> |
| `int TotalBytesReceived` | 1267 | summary>总接收字节数。</summary> |
| `ClientPredictionEngine Prediction` | 1269 | summary>客户端预测引擎。</summary> |
| `EntityInterpolationEngine Interpolation` | 1271 | summary>实体插值引擎。</summary> |
| `float HeartbeatInterval` | 1273 | summary>心跳间隔 (秒)。</summary> |
| `float AverageLatency` | 1280 | summary>平均延迟 (毫秒)。</summary> |
| `NetworkSystem()` | 1300 | summary>构造网络系统并注册默认 RPC。</summary> |
| `void StartServer(int port, int maxPlayers)` | 1331 | summary>作为服务器启动, 监听指定端口。</summary> |
| `bool Connect(string address, int port, string playerName)` | 1360 | summary>作为客户端连接到远端服务器。</summary> |
| `bool StartP2P(int port, int maxPlayers, string localName)` | 1389 | summary>以 P2P 模式启动, 同时作为服务器和客户端。</summary> |
| `bool ConnectPeer(string address, int port, string peerName)` | 1422 | summary>P2P 模式下连接到一个对等端。</summary> |
| `void Stop()` | 1447 | summary>停止网络系统, 断开所有连接。</summary> |
| `void Update(float dt)` | 1475 | summary>每帧驱动网络系统。</summary> |
| `void SendOnChannel(Guid connectionId, byte[] data, int length, ChannelType channel)` | 1639 | summary>通过指定通道发送数据到目标连接。</summary> |
| `void SendToAll(byte[] data, int length, ChannelType channel, Guid? except = null)` | 1691 | summary>广播数据到所有连接 (可选排除某个连接)。</summary> |
| `int SpawnEntity(Guid ownerConnection, Vector3 position, Quaternion rotation, bool hasAuthority = false)` | 1987 | summary>生成一个网络实体并通知所有连接。</summary> |
| `void DestroyEntity(int entityId)` | 2030 | summary>销毁网络实体并通知所有连接。</summary> |
| `void UpdateEntityPosition(int entityId, Vector3 position)` | 2060 | summary>更新实体位置 (标记为脏)。</summary> |
| `void UpdateEntityRotation(int entityId, Quaternion rotation)` | 2073 | summary>更新实体旋转 (标记为脏)。</summary> |
| `void UpdateEntityVelocity(int entityId, Vector3 velocity)` | 2086 | summary>更新实体速度 (标记为脏)。</summary> |
| `NetworkEntity? GetEntity(int entityId)` | 2099 | summary>获取指定实体。</summary> |
| `List<NetworkEntity> GetAllEntities()` | 2106 | summary>获取所有实体的快照列表。</summary> |
| `uint RecordPlayerInput(Vector3 inputDir, float dt, Vector3 predictedPos,` | 2118 | summary> |
| `bool ReceiveServerReconciliation(uint ackedSeq, Vector3 serverPos, Quaternion serverRot,` | 2138 | summary> |
| `bool GetInterpolatedState(int entityId, float renderTime,` | 2148 | summary> |
| `void PushEntitySnapshot(int entityId, float time, Vector3 pos, Quaternion rot, Vector3 vel)` | 2155 | summary>推入实体快照到插值缓冲。</summary> |
| `void SendRPC(string name, Guid targetConnection, byte[]? data = null, bool reliable = true)` | 2170 | summary>发送 RPC 到指定连接。</summary> |
| `void SendRPCToAll(string name, byte[]? data = null)` | 2190 | summary>广播 RPC 到所有连接。</summary> |
| `void SendRPCToServer(string name, byte[]? data = null)` | 2205 | summary>发送 RPC 到服务器。</summary> |
| `void RegisterRPC(string name, Action<NetworkRPC> handler)` | 2213 | summary>注册 RPC 处理器。</summary> |
| `void UnregisterRPC(string name)` | 2219 | summary>取消注册 RPC 处理器。</summary> |
| `NetworkConnection? GetConnection(Guid id)` | 2227 | summary>获取指定连接。</summary> |
| `NetworkConnection? GetConnectionByPlayerId(int playerId)` | 2234 | summary>按玩家 ID 获取连接。</summary> |
| `List<NetworkConnection> GetAllConnections()` | 2245 | summary>获取所有连接的快照列表。</summary> |
| `int GetActivePlayerCount()` | 2252 | summary>获取活跃玩家数 (非服务器连接)。</summary> |
| `Guid GetServerConnectionId()` | 2264 | summary>获取服务器连接 ID (客户端模式)。</summary> |
| `void SetTickRate(float rate)` | 2282 | summary>设置 Tick 速率。</summary> |
| `void SetReplicationRate(float rate)` | 2285 | summary>设置复制速率。</summary> |
| `void EnableLagCompensation(bool enabled)` | 2288 | summary>启用/禁用延迟补偿。</summary> |
| `void EnableInterpolation(bool enabled)` | 2295 | summary>启用/禁用实体插值。</summary> |
| `string GetStatsSummary()` | 2304 | summary>获取统计摘要字符串。</summary> |

### 源文件 `YamaEngine/Networking/OnlineSubsystem.cs`

该文件 2163 行；下列 51 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Core`

#### `YamaEngine.Networking.OnlinePlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>在线服务目标平台。</summary>

#### `YamaEngine.Networking.OnlineLoginStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>用户登录状态。</summary>

#### `YamaEngine.Networking.OnlinePresenceStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>在线状态类型。</summary>

#### `YamaEngine.Networking.OnlineSessionVisibility`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>会话可见性。</summary>

#### `YamaEngine.Networking.OnlineAccount`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线用户账户信息。 / 平台无关的统一表示, 各平台 SDK 的用户对象均转换为此结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string UserId` | 122 | summary>平台无关用户唯一 ID（字符串形式）。</summary> |
| `OnlinePlatform Platform` | 125 | summary>所在平台。</summary> |
| `string DisplayName` | 128 | summary>显示名称（昵称）。</summary> |
| `string UserName` | 131 | summary>真实用户名（登录用）。</summary> |
| `string AvatarUrl` | 134 | summary>头像 URL。</summary> |
| `string CountryCode` | 137 | summary>国家/地区代码。</summary> |
| `string LanguageCode` | 140 | summary>语言代码。</summary> |
| `ulong PlatformNativeId` | 143 | summary>平台特定的原始 ID（如 SteamID64）。</summary> |
| `int Level` | 146 | summary>用户等级/声望。</summary> |
| `bool bVerified` | 149 | summary>是否为已验证账户。</summary> |
| `Dictionary<string, string> Attributes` | 152 | summary>自定义属性（平台特定扩展数据）。</summary> |
| `override string ToString()` | 154 |  |

#### `YamaEngine.Networking.AuthToken`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>认证令牌。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Token` | 161 | summary>令牌字符串。</summary> |
| `string TokenType` | 164 | summary>令牌类型（如 Bearer）。</summary> |
| `DateTime ExpiresAt` | 167 | summary>过期时间（UTC）。</summary> |
| `string RefreshToken` | 170 | summary>刷新令牌（用于续期）。</summary> |
| `bool IsExpired` | 173 | summary>令牌是否已过期。</summary> |
| `TimeSpan Remaining` | 176 | summary>剩余有效期。</summary> |

#### `YamaEngine.Networking.IOnlineSubsystem`

- 类别：`public interface`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线子系统统一接口。 / 上层游戏代码只通过此接口访问在线功能, 底层由各平台实现填充。

#### `YamaEngine.Networking.OnlineIdentity`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 身份认证模块。 / 负责用户登录、注销、令牌管理与多账户支持。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 244 | summary>所属子系统。</summary> |
| `OnlineLoginStatus LoginStatus` | 247 | summary>当前登录状态。</summary> |
| `readonly List<OnlineAccount> _localAccounts = new()` | 250 | summary>本地用户账户列表（支持多账户）。</summary> |
| `OnlineAccount? CurrentUser` | 253 | summary>当前活跃账户。</summary> |
| `AuthToken? AuthToken` | 256 | summary>当前认证令牌。</summary> |
| `event Action<bool, string>? OnLoginComplete` | 261 | summary>登录完成事件。</summary> |
| `event Action? OnLogoutComplete` | 263 | summary>注销完成事件。</summary> |
| `event Action<AuthToken>? OnTokenRefreshed` | 265 | summary>令牌续期事件。</summary> |
| `OnlineIdentity(IOnlineSubsystem subsystem)` | 267 |  |
| `virtual async Task<bool> LoginAsync(string userId, string credentials, OnlinePlatform platform)` | 278 | summary> |
| `virtual Task<bool> LoginAsGuestAsync()` | 319 | summary>以访客身份登录（离线模式）。</summary> |
| `virtual void Logout()` | 325 | summary>注销当前用户。</summary> |
| `virtual bool RefreshToken()` | 339 | summary>续期令牌（若即将过期）。</summary> |
| `virtual void Tick(float dt)` | 349 | summary>每帧检查令牌是否即将过期并自动续期。</summary> |
| `IReadOnlyList<OnlineAccount> GetLocalAccounts()` | 358 | summary>获取所有本地账户。</summary> |

#### `YamaEngine.Networking.OnlineSessionSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:368`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 会话设置。创建会话时指定, 控制会话的各项属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxPlayers = 16` | 371 | summary>最大玩家数。</summary> |
| `int NumPrivateSlots` | 374 | summary>当前已占用席位数（私有会话）。</summary> |
| `OnlineSessionVisibility Visibility = OnlineSessionVisibility.Public` | 377 | summary>会话可见性。</summary> |
| `bool bAllowJoinInProgress = true` | 380 | summary>是否允许加入进行中的游戏。</summary> |
| `bool bAllowInvites = true` | 383 | summary>是否允许邀请。</summary> |
| `string Password = string.Empty` | 386 | summary>加入密码（空表示无密码）。</summary> |
| `string MapName = string.Empty` | 389 | summary>地图/关卡名称。</summary> |
| `string GameMode = string.Empty` | 392 | summary>游戏模式标识。</summary> |
| `bool bDedicatedServer` | 395 | summary>是否为专用服务器托管。</summary> |
| `bool bUsesVoice = true` | 398 | summary>是否使用语音聊天。</summary> |
| `Dictionary<string, string> CustomData = new()` | 401 | summary>自定义数据（键值对, 在搜索时可被过滤）。</summary> |
| `string BuildVersion = "1.0.0"` | 404 | summary>匹配构建版本（用于版本兼容过滤）。</summary> |

#### `YamaEngine.Networking.OnlineSessionSearchResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 会话搜索结果项。描述一个可加入的会话。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SessionId` | 413 | summary>会话 ID。</summary> |
| `string ServerAddress` | 416 | summary>服务器地址。</summary> |
| `int ServerPort` | 419 | summary>服务器端口。</summary> |
| `int CurrentPlayers` | 422 | summary>当前玩家数。</summary> |
| `int MaxPlayers` | 425 | summary>最大玩家数。</summary> |
| `int PingMs` | 428 | summary>平均 ping（毫秒）。</summary> |
| `string MapName` | 431 | summary>地图名称。</summary> |
| `string GameMode` | 434 | summary>游戏模式。</summary> |
| `OnlineSessionSettings Settings` | 437 | summary>会话设置副本。</summary> |
| `bool bRequiresPassword` | 440 | summary>是否需要密码。</summary> |

#### `YamaEngine.Networking.SessionSearchFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:444`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>会话搜索过滤器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Keyword = string.Empty` | 447 | summary>关键词（匹配会话名/地图名）。</summary> |
| `int MaxPing = 200` | 450 | summary>最大可接受 ping。</summary> |
| `int MinEmptySlots = 1` | 453 | summary>要求的最小空位数。</summary> |
| `bool bExcludeFull = true` | 456 | summary>排除已满的会话。</summary> |
| `bool bExcludePasswordProtected` | 459 | summary>排除需要密码的会话。</summary> |
| `Dictionary<string, string> CustomDataFilters = new()` | 462 | summary>过滤的自定义数据条件（键 -> 要求值）。</summary> |
| `bool bFriendsOnly` | 465 | summary>是否仅显示好友所在的会话。</summary> |

#### `YamaEngine.Networking.OnlineSessionEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>会话事件类型。</summary>

#### `YamaEngine.Networking.OnlineSessionEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:481`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>会话事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnlineSessionEventType EventType` | 483 |  |
| `string SessionId` | 484 |  |
| `string PlayerId` | 485 |  |
| `string PlayerName` | 486 |  |
| `string? Message` | 487 |  |

#### `YamaEngine.Networking.OnlineActiveSession`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:493`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线会话。表示一次进行中的游戏对局/房间实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SessionId` | 495 |  |
| `OnlineSessionSettings Settings` | 496 |  |
| `string HostingPlayerId` | 497 |  |
| `bool IsHosting` | 498 |  |
| `bool IsInProgress` | 499 |  |
| `DateTime CreatedAt` | 500 |  |
| `List<string> RegisteredPlayers` | 501 |  |
| `List<string> InvitedPlayers` | 502 |  |

#### `YamaEngine.Networking.OnlineSession`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:510`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 会话管理模块。 / 负责会话的创建、查找、加入、离开与生命周期事件分发。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 512 |  |
| `OnlineActiveSession? CurrentSession` | 515 | summary>当前活动会话（客户端只有 1 个）。</summary> |
| `event EventHandler<OnlineSessionEventArgs>? OnSessionEvent` | 518 | summary>会话事件。</summary> |
| `event Action<bool, string>? OnCreateSessionComplete` | 521 | summary>会话创建完成事件。</summary> |
| `event Action<List<OnlineSessionSearchResult>>? OnFindSessionComplete` | 524 | summary>会话搜索完成事件。</summary> |
| `event Action<bool, string>? OnJoinSessionComplete` | 527 | summary>加入会话完成事件。</summary> |
| `NetworkReplicationSystem? NetworkReplication` | 530 | summary>网络复制系统引用（用于会话建立后联动连接）。</summary> |
| `OnlineSession(IOnlineSubsystem subsystem)` | 532 |  |
| `virtual async Task<bool> CreateSessionAsync(OnlineSessionSettings settings)` | 540 | summary> |
| `virtual async Task<List<OnlineSessionSearchResult>> FindSessionsAsync(SessionSearchFilter filter, int maxResults = 50)` | 576 | summary>查找会话。</summary> |
| `virtual async Task<OnlineSessionSearchResult?> QuickMatchAsync(SessionSearchFilter filter)` | 618 | summary>快速匹配（随机找一个可加入的会话）。</summary> |
| `virtual async Task<bool> JoinSessionAsync(OnlineSessionSearchResult result, string password = "")` | 629 | summary>加入指定会话。</summary> |
| `virtual void LeaveSession()` | 665 | summary>离开当前会话。</summary> |
| `virtual void DestroySession()` | 684 | summary>销毁当前会话（仅主机）。</summary> |
| `virtual bool SendInvite(string targetUserId)` | 694 | summary>发送邀请给指定用户。</summary> |
| `virtual void NotifyPlayerJoined(string playerId, string playerName)` | 703 | summary>注册玩家加入事件（收到其他玩家加入时触发）。</summary> |
| `virtual void NotifyPlayerLeft(string playerId)` | 714 | summary>注册玩家离开事件。</summary> |
| `void RaiseEvent(OnlineSessionEventType type, string sessionId, string playerId = "", string playerName = "", string? msg = null)` | 721 |  |
| `virtual void Tick(float dt)` | 733 |  |

#### `YamaEngine.Networking.OnlinePresenceInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:744`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线状态信息。 / 描述用户的当前在线状态与可读状态文本。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnlinePresenceStatus Status` | 746 |  |
| `string StatusText` | 747 |  |
| `string GameName` | 748 |  |
| `string SessionId` | 749 |  |
| `DateTime LastUpdated` | 750 |  |

#### `YamaEngine.Networking.OnlinePresence`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:757`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线状态模块。 / 管理本地用户与好友的在线状态, 支持设置/查询/订阅状态变更。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 759 |  |
| `OnlinePresenceInfo LocalPresence` | 762 | summary>本地用户当前状态。</summary> |
| `readonly Dictionary<string, OnlinePresenceInfo> _friendPresence = new()` | 765 | summary>好友状态缓存（用户 ID -> 状态）。</summary> |
| `event Action<string, OnlinePresenceInfo>? OnPresenceChanged` | 768 | summary>状态变更事件。</summary> |
| `OnlinePresence(IOnlineSubsystem subsystem)` | 770 |  |
| `virtual void SetStatus(OnlinePresenceStatus status, string statusText = "")` | 773 | summary>设置本地用户状态。</summary> |
| `virtual void SetGamePresence(string gameName, string sessionId = "")` | 782 | summary>设置当前游戏信息。</summary> |
| `virtual OnlinePresenceInfo GetFriendPresence(string userId)` | 791 | summary>查询好友在线状态。</summary> |
| `virtual void UpdateFriendPresence(string userId, OnlinePresenceInfo info)` | 795 | summary>更新好友状态（收到平台推送时调用）。</summary> |
| `virtual void ClearGamePresence()` | 802 | summary>清除当前游戏状态。</summary> |
| `virtual void Tick(float dt)` | 809 |  |

#### `YamaEngine.Networking.FriendState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:817`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>好友状态。</summary>

#### `YamaEngine.Networking.OnlineFriend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:820`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>好友条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string UserId` | 822 |  |
| `string DisplayName` | 823 |  |
| `string AvatarUrl` | 824 |  |
| `FriendState State` | 825 |  |
| `DateTime AddedAt` | 826 |  |
| `string Note` | 827 |  |

#### `YamaEngine.Networking.OnlineFriends`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:834`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 好友系统模块。 / 管理好友列表、好友邀请与阻止列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 836 |  |
| `readonly List<OnlineFriend> _friends = new()` | 837 |  |
| `readonly List<string> _blockedUsers = new()` | 838 |  |
| `readonly List<string> _blockByUsers = new()` | 839 |  |
| `event Action<OnlineFriend>? OnFriendAdded` | 841 |  |
| `event Action<OnlineFriend>? OnFriendRemoved` | 842 |  |
| `event Action<string>? OnFriendInviteReceived` | 843 |  |
| `event Action<string>? OnFriendInviteAccepted` | 844 |  |
| `event Action<string>? OnFriendInviteRejected` | 845 |  |
| `OnlineFriends(IOnlineSubsystem subsystem)` | 847 |  |
| `virtual IReadOnlyList<OnlineFriend> GetFriendsList()` | 850 | summary>获取好友列表。</summary> |
| `virtual IReadOnlyList<OnlineFriend> GetPendingInvites()` | 854 | summary>获取待处理的好友邀请。</summary> |
| `virtual bool SendInvite(string targetUserId, string? message = null)` | 858 | summary>发送好友邀请。</summary> |
| `virtual bool AcceptInvite(string userId)` | 876 | summary>接受好友邀请。</summary> |
| `virtual bool RejectInvite(string userId)` | 888 | summary>拒绝好友邀请。</summary> |
| `virtual bool RemoveFriend(string userId)` | 898 | summary>移除好友。</summary> |
| `virtual void BlockUser(string userId)` | 909 | summary>阻止用户。</summary> |
| `virtual void UnblockUser(string userId)` | 921 | summary>取消阻止。</summary> |
| `virtual bool IsBlocked(string userId)` | 929 | summary>是否被阻止。</summary> |
| `virtual bool IsFriend(string userId)` | 932 | summary>是否为好友。</summary> |
| `virtual void Tick(float dt)` | 935 |  |

#### `YamaEngine.Networking.LeaderboardEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:943`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>排行榜条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Rank` | 945 |  |
| `string UserId` | 946 |  |
| `string DisplayName` | 947 |  |
| `long Score` | 948 |  |
| `Dictionary<string, string> Metadata` | 949 |  |

#### `YamaEngine.Networking.LeaderboardSortMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:953`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>排行榜类型。</summary>

#### `YamaEngine.Networking.OnlineLeaderboards`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:959`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 排行榜模块。 / 支持提交分数、查询全局/附近排名。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 961 |  |
| `readonly Dictionary<string, List<LeaderboardEntry>> _cache = new()` | 964 | summary>排行榜缓存（排行榜名 -> 条目列表）。</summary> |
| `event Action<string, List<LeaderboardEntry>>? OnLeaderboardReadComplete` | 966 |  |
| `event Action<string, int>? OnScoreSubmitted` | 967 |  |
| `OnlineLeaderboards(IOnlineSubsystem subsystem)` | 969 |  |
| `virtual async Task<int> SubmitScoreAsync(string leaderboardName, long score, Dictionary<string, string>? metadata = null)` | 975 | summary>提交分数。</summary> |
| `virtual async Task<List<LeaderboardEntry>> ReadLeaderboardAsync(string leaderboardName, int startRank = 1, int count = 100)` | 1015 | summary>读取排行榜（从指定排名开始）。</summary> |
| `virtual async Task<List<LeaderboardEntry>> ReadLeaderboardAroundUserAsync(string leaderboardName, int range = 10)` | 1029 | summary>读取当前用户附近的排名。</summary> |
| `virtual int GetRank(string leaderboardName)` | 1043 | summary>获取当前用户在指定排行榜的排名。</summary> |
| `virtual void Tick(float dt)` | 1052 |  |

#### `YamaEngine.Networking.AchievementDefinition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1060`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>成就定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 1062 |  |
| `string DisplayName` | 1063 |  |
| `string Description` | 1064 |  |
| `string IconUrl` | 1065 |  |
| `bool bHidden` | 1066 |  |
| `int ProgressTarget = 100` | 1067 |  |
| `int ScoreReward` | 1068 |  |

#### `YamaEngine.Networking.AchievementProgress`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1072`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>成就进度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AchievementId` | 1074 |  |
| `int CurrentProgress` | 1075 |  |
| `int TargetProgress` | 1076 |  |
| `float Progress` | 1077 |  |
| `bool bUnlocked` | 1078 |  |
| `DateTime? UnlockedAt` | 1079 |  |

#### `YamaEngine.Networking.OnlineAchievements`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1086`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 成就系统模块。 / 支持成就解锁、进度更新与批量查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 1088 |  |
| `readonly Dictionary<string, AchievementDefinition> _definitions = new()` | 1089 |  |
| `readonly Dictionary<string, AchievementProgress> _progress = new()` | 1090 |  |
| `event Action<string>? OnAchievementUnlocked` | 1092 |  |
| `event Action<string, int>? OnAchievementProgressUpdated` | 1093 |  |
| `OnlineAchievements(IOnlineSubsystem subsystem)` | 1095 |  |
| `virtual void RegisterAchievement(AchievementDefinition def)` | 1098 | summary>注册成就定义。</summary> |
| `virtual bool Unlock(string achievementId)` | 1112 | summary>解锁成就。</summary> |
| `virtual void UpdateProgress(string achievementId, int newProgress)` | 1128 | summary>更新成就进度。</summary> |
| `virtual void AddProgress(string achievementId, int delta)` | 1141 | summary>增量更新进度。</summary> |
| `virtual AchievementProgress? GetProgress(string achievementId)` | 1148 | summary>查询成就进度。</summary> |
| `virtual IReadOnlyList<AchievementProgress> GetAllProgress()` | 1152 | summary>查询所有成就进度。</summary> |
| `virtual int GetUnlockedCount()` | 1156 | summary>获取已解锁成就数。</summary> |
| `virtual float GetCompletionRatio()` | 1160 | summary>获取成就完成率（0~1）。</summary> |
| `virtual void Tick(float dt)` | 1163 |  |

#### `YamaEngine.Networking.CloudSaveConflictResolution`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>云存档冲突解决策略。</summary>

#### `YamaEngine.Networking.CloudSaveEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>云存档条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 1188 |  |
| `byte[] Data` | 1189 |  |
| `DateTime LastModifiedUtc` | 1190 |  |
| `long SizeBytes` | 1191 |  |
| `string DeviceId` | 1192 |  |

#### `YamaEngine.Networking.OnlineCloudSave`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1200`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 云存档模块。 / 支持将本地存档上传到云端、从云端下载, 以及冲突检测与解决。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 1202 |  |
| `readonly Dictionary<string, CloudSaveEntry> _localCache = new()` | 1203 |  |
| `readonly Dictionary<string, CloudSaveEntry> _cloudCache = new()` | 1204 |  |
| `event Action<string, bool>? OnUploadComplete` | 1206 |  |
| `event Action<string, CloudSaveEntry?, bool>? OnDownloadComplete` | 1207 |  |
| `event Action<string, CloudSaveEntry, CloudSaveEntry>? OnConflictDetected` | 1208 |  |
| `OnlineCloudSave(IOnlineSubsystem subsystem)` | 1210 |  |
| `virtual async Task<bool> UploadAsync(string key, byte[] data)` | 1213 | summary>上传存档到云端。</summary> |
| `virtual async Task<CloudSaveEntry?> DownloadAsync(string key)` | 1241 | summary>从云端下载存档。</summary> |
| `virtual bool DetectConflict(string key)` | 1264 | summary>检测本地与云端是否冲突（同一 key 的本地修改时间晚于云端且不同）。</summary> |
| `virtual CloudSaveEntry? ResolveConflict(string key, CloudSaveConflictResolution strategy)` | 1278 | summary>按策略解决冲突。</summary> |
| `virtual async Task<bool> DeleteAsync(string key)` | 1309 | summary>删除云端存档。</summary> |
| `virtual IReadOnlyList<string> ListKeys()` | 1319 | summary>列出所有云端存档键。</summary> |
| `virtual void Tick(float dt)` | 1321 |  |

#### `YamaEngine.Networking.MatchmakingRule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1329`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>匹配规则。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1332 | summary>规则名。</summary> |
| `int TeamCount = 2` | 1335 | summary>所需队伍数。</summary> |
| `int PlayersPerTeam = 5` | 1338 | summary>每队人数。</summary> |
| `float SkillTolerance = 200f` | 1341 | summary>技能差距容忍度（MMR 差距）。</summary> |
| `float MaxWaitTime = 60f` | 1344 | summary>最大等待时间（秒）, 超过后放宽条件。</summary> |
| `float SkillRelaxPerLevel = 50f` | 1347 | summary>每级放宽降低的技能要求。</summary> |
| `float RelaxInterval = 10f` | 1350 | summary>放宽级别间隔时间（秒）。</summary> |
| `int MaxPing = 150` | 1353 | summary>最低延迟要求（毫秒）。</summary> |
| `string Region = string.Empty` | 1356 | summary>区域限制（空为不限）。</summary> |

#### `YamaEngine.Networking.MatchmakingPlayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1360`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>匹配池中的玩家。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string UserId` | 1362 |  |
| `string DisplayName` | 1363 |  |
| `float SkillRating` | 1364 |  |
| `int PingMs` | 1365 |  |
| `string Region` | 1366 |  |
| `DateTime JoinedAt` | 1367 |  |
| `int RelaxLevel` | 1368 |  |

#### `YamaEngine.Networking.MatchmakingResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>匹配结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MatchId` | 1374 |  |
| `List<List<MatchmakingPlayer>> Teams` | 1375 |  |
| `string ServerAddress` | 1376 |  |
| `int ServerPort` | 1377 |  |
| `DateTime MatchedAt` | 1378 |  |
| `float TotalWaitTime` | 1379 |  |

#### `YamaEngine.Networking.OnlineMatchmaking`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1386`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 匹配系统模块。 / 维护匹配池, 按规则匹配玩家, 平衡队伍, 匹配成功后通知上层加入会话。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 1388 |  |
| `readonly List<MatchmakingPlayer> _pool = new()` | 1389 |  |
| `readonly Dictionary<string, MatchmakingRule> _rules = new()` | 1390 |  |
| `MatchmakingRule? _activeRule` | 1391 |  |
| `event Action<MatchmakingResult>? OnMatchFound` | 1393 |  |
| `event Action<string>? OnMatchmakingStarted` | 1394 |  |
| `event Action<string>? OnMatchmakingCanceled` | 1395 |  |
| `event Action<MatchmakingPlayer, int>? OnWaitTimeUpdate` | 1396 |  |
| `bool IsMatchmaking` | 1398 |  |
| `int PoolSize` | 1399 |  |
| `OnlineMatchmaking(IOnlineSubsystem subsystem)` | 1401 |  |
| `virtual void RegisterRule(MatchmakingRule rule)` | 1404 | summary>注册匹配规则。</summary> |
| `virtual void StartMatchmaking(string ruleName)` | 1407 | summary>开始匹配。</summary> |
| `virtual void CancelMatchmaking()` | 1433 | summary>取消匹配。</summary> |
| `virtual void Tick(float dt)` | 1447 | summary> |
| `virtual void TryFormMatch(MatchmakingRule rule, int requiredPlayers)` | 1474 | summary>尝试从匹配池中组建一场对局。</summary> |
| `virtual void AddPlayerToPool(MatchmakingPlayer player)` | 1512 | summary>向匹配池添加一个玩家（服务器侧）。</summary> |
| `virtual void RemovePlayerFromPool(string userId)` | 1519 | summary>从匹配池移除玩家。</summary> |

#### `YamaEngine.Networking.VoiceCodec`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1530`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>语音编码格式。</summary>

#### `YamaEngine.Networking.VoiceParticipant`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1533`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>语音房间成员状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string UserId` | 1535 |  |
| `string DisplayName` | 1536 |  |
| `bool bIsMuted` | 1537 |  |
| `bool bIsSpeaking` | 1538 |  |
| `float Volume` | 1539 |  |
| `float AudioLevel` | 1540 |  |

#### `YamaEngine.Networking.OnlineVoice`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1547`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 语音通信模块。 / 管理语音房间、麦克风推流、静音控制与音频编码。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 1549 |  |
| `readonly Dictionary<string, List<VoiceParticipant>> _rooms = new()` | 1550 |  |
| `VoiceCodec _codec = VoiceCodec.Opus` | 1551 |  |
| `int _sampleRate = 48000` | 1552 |  |
| `int _bitrate = 64000` | 1553 |  |
| `bool bLocalMuted` | 1556 | summary>本地用户是否静音。</summary> |
| `bool bCaptureEnabled` | 1559 | summary>语音采集是否启用。</summary> |
| `event Action<string, VoiceParticipant>? OnParticipantSpeaking` | 1561 |  |
| `event Action<string, VoiceParticipant>? OnParticipantStoppedSpeaking` | 1562 |  |
| `event Action<string, VoiceParticipant>? OnParticipantJoined` | 1563 |  |
| `event Action<string, string>? OnParticipantLeft` | 1564 |  |
| `OnlineVoice(IOnlineSubsystem subsystem)` | 1566 |  |
| `virtual void Configure(VoiceCodec codec, int sampleRate, int bitrate)` | 1569 | summary>配置编码参数。</summary> |
| `virtual bool JoinVoiceRoom(string roomId)` | 1578 | summary>加入语音房间。</summary> |
| `virtual void LeaveVoiceRoom(string roomId)` | 1599 | summary>离开语音房间。</summary> |
| `virtual void StartCapture()` | 1613 | summary>开始麦克风采集与推流。</summary> |
| `virtual void StopCapture()` | 1620 | summary>停止麦克风采集。</summary> |
| `virtual void ToggleMute()` | 1627 | summary>静音/取消静音本地麦克风。</summary> |
| `virtual void MuteParticipant(string roomId, string userId)` | 1634 | summary>静音指定参与者。</summary> |
| `virtual void SetParticipantVolume(string roomId, string userId, float volume)` | 1646 | summary>设置参与者音量。</summary> |
| `virtual void UpdateSpeakingState(string roomId, string userId, float audioLevel)` | 1654 | summary>更新参与者说话状态（由音频引擎回调）。</summary> |
| `virtual IReadOnlyList<VoiceParticipant> GetParticipants(string roomId)` | 1669 | summary>获取房间参与者列表。</summary> |
| `virtual void Tick(float dt)` | 1672 |  |

#### `YamaEngine.Networking.LobbyMember`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1680`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>大厅成员。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string UserId` | 1682 |  |
| `string DisplayName` | 1683 |  |
| `bool bIsOwner` | 1684 |  |
| `Dictionary<string, string> Attributes` | 1685 |  |
| `DateTime JoinedAt` | 1686 |  |

#### `YamaEngine.Networking.OnlineLobbyData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1690`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>在线大厅。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LobbyId` | 1692 |  |
| `string Name` | 1693 |  |
| `int MaxMembers` | 1694 |  |
| `OnlineSessionVisibility Visibility` | 1695 |  |
| `string OwnerId` | 1696 |  |
| `Dictionary<string, string> LobbyAttributes` | 1697 |  |
| `List<LobbyMember> Members` | 1698 |  |
| `DateTime CreatedAt` | 1699 |  |
| `int MemberCount` | 1701 |  |
| `bool IsFull` | 1702 |  |

#### `YamaEngine.Networking.LobbySearchResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1706`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>大厅搜索结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LobbyId` | 1708 |  |
| `string Name` | 1709 |  |
| `int MemberCount` | 1710 |  |
| `int MaxMembers` | 1711 |  |
| `OnlineSessionVisibility Visibility` | 1712 |  |
| `Dictionary<string, string> Attributes` | 1713 |  |

#### `YamaEngine.Networking.LobbyEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1717`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>大厅事件类型。</summary>

#### `YamaEngine.Networking.OnlineLobby`

- 类别：`public class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1725`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 大厅系统模块。 / 大厅比会话更轻量, 适用于大厅/房间阶段（非正式对局中）,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IOnlineSubsystem Subsystem` | 1727 |  |
| `readonly Dictionary<string, OnlineLobbyData> _lobbies = new()` | 1728 |  |
| `OnlineLobbyData? CurrentLobby` | 1730 |  |
| `event Action<LobbyEventType, string, string?>? OnLobbyEvent` | 1732 |  |
| `event Action<OnlineLobbyData>? OnLobbyJoined` | 1733 |  |
| `event Action? OnLobbyLeft` | 1734 |  |
| `OnlineLobby(IOnlineSubsystem subsystem)` | 1736 |  |
| `virtual OnlineLobbyData CreateLobby(string name, int maxMembers, OnlineSessionVisibility visibility = OnlineSessionVisibility.Public)` | 1739 | summary>创建大厅。</summary> |
| `virtual async Task<List<LobbySearchResult>> SearchLobbiesAsync(Dictionary<string, string>? attributeFilters = null, int maxResults = 50)` | 1766 | summary>搜索大厅。</summary> |
| `virtual bool JoinLobby(string lobbyId)` | 1795 | summary>加入大厅。</summary> |
| `virtual void LeaveLobby()` | 1814 | summary>离开当前大厅。</summary> |
| `virtual void SetLobbyAttribute(string key, string value)` | 1842 | summary>设置大厅属性（仅房主）。</summary> |
| `virtual void SetMemberAttribute(string key, string value)` | 1852 | summary>设置成员属性。</summary> |
| `virtual List<LobbyMember> QueryMembersByAttribute(string key, string value)` | 1862 | summary>按属性查询成员。</summary> |
| `virtual void Tick(float dt)` | 1870 |  |

#### `YamaEngine.Networking.OnlineSubsystemBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1882`
- 继承/泛型尾缀：`: IOnlineSubsystem`
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线子系统基类实现。 / 子类（如 SteamOnlineSubsystem）继承此类并按需覆盖具体模块。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string SubsystemName` | 1885 | summary>子系统标识名。</summary> |
| `abstract OnlinePlatform Platform` | 1888 | summary>目标平台。</summary> |
| `bool IsInitialized` | 1891 | summary>是否已初始化。</summary> |
| `OnlineIdentity? _identity` | 1894 |  |
| `OnlineSession? _session` | 1895 |  |
| `OnlinePresence? _presence` | 1896 |  |
| `OnlineFriends? _friends` | 1897 |  |
| `OnlineLeaderboards? _leaderboards` | 1898 |  |
| `OnlineAchievements? _achievements` | 1899 |  |
| `OnlineCloudSave? _cloudSave` | 1900 |  |
| `OnlineMatchmaking? _matchmaking` | 1901 |  |
| `OnlineVoice? _voice` | 1902 |  |
| `OnlineLobby? _lobby` | 1903 |  |
| `NetworkReplicationSystem? NetworkReplication` | 1906 | summary>网络复制系统引用（用于会话联动）。</summary> |
| `virtual bool Initialize()` | 1908 |  |
| `virtual void Shutdown()` | 1926 |  |
| `virtual OnlineIdentity CreateIdentity()` | 1936 |  |
| `virtual OnlineSession CreateSession()` | 1937 |  |
| `virtual OnlinePresence CreatePresence()` | 1938 |  |
| `virtual OnlineFriends CreateFriends()` | 1939 |  |
| `virtual OnlineLeaderboards CreateLeaderboards()` | 1940 |  |
| `virtual OnlineAchievements CreateAchievements()` | 1941 |  |
| `virtual OnlineCloudSave CreateCloudSave()` | 1942 |  |
| `virtual OnlineMatchmaking CreateMatchmaking()` | 1943 |  |
| `virtual OnlineVoice CreateVoice()` | 1944 |  |
| `virtual OnlineLobby CreateLobby()` | 1945 |  |
| `OnlineIdentity GetIdentity()` | 1949 |  |
| `OnlineSession GetSession()` | 1950 |  |
| `OnlinePresence GetPresence()` | 1951 |  |
| `OnlineFriends GetFriends()` | 1952 |  |
| `OnlineLeaderboards GetLeaderboards()` | 1953 |  |
| `OnlineAchievements GetAchievements()` | 1954 |  |
| `OnlineCloudSave GetCloudSave()` | 1955 |  |
| `OnlineMatchmaking GetMatchmaking()` | 1956 |  |
| `OnlineVoice GetVoice()` | 1957 |  |
| `OnlineLobby GetLobby()` | 1958 |  |
| `virtual void Tick(float deltaTime)` | 1961 | summary>每帧更新所有子模块。</summary> |

#### `YamaEngine.Networking.SteamOnlineSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1981`
- 继承/泛型尾缀：`: OnlineSubsystemBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>Steam 平台在线子系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string SubsystemName` | 1983 |  |
| `override OnlinePlatform Platform` | 1984 |  |
| `override OnlineIdentity CreateIdentity()` | 1986 |  |
| `override bool Initialize()` | 1989 |  |

#### `YamaEngine.Networking.SteamIdentity`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:1997`
- 继承/泛型尾缀：`: OnlineIdentity`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>Steam 身份认证（使用 Steam Auth Ticket）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SteamIdentity(IOnlineSubsystem subsystem) : base(subsystem)` | 1999 |  |
| `override async Task<bool> LoginAsync(string userId, string credentials, OnlinePlatform platform)` | 2001 |  |

#### `YamaEngine.Networking.EpicOnlineSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2011`
- 继承/泛型尾缀：`: OnlineSubsystemBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>Epic Games 在线服务子系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string SubsystemName` | 2013 |  |
| `override OnlinePlatform Platform` | 2014 |  |
| `override bool Initialize()` | 2016 |  |

#### `YamaEngine.Networking.PSNOnlineSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2024`
- 继承/泛型尾缀：`: OnlineSubsystemBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>PlayStation Network 子系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string SubsystemName` | 2026 |  |
| `override OnlinePlatform Platform` | 2027 |  |
| `override bool Initialize()` | 2028 |  |

#### `YamaEngine.Networking.XboxOnlineSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2036`
- 继承/泛型尾缀：`: OnlineSubsystemBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>Xbox Live 子系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string SubsystemName` | 2038 |  |
| `override OnlinePlatform Platform` | 2039 |  |
| `override bool Initialize()` | 2040 |  |

#### `YamaEngine.Networking.NullOnlineSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2048`
- 继承/泛型尾缀：`: OnlineSubsystemBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>Null（自建服务器）子系统, 不依赖第三方平台。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string SubsystemName` | 2050 |  |
| `override OnlinePlatform Platform` | 2051 |  |

#### `YamaEngine.Networking.GuestOnlineSubsystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2055`
- 继承/泛型尾缀：`: OnlineSubsystemBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary>离线/访客子系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string SubsystemName` | 2057 |  |
| `override OnlinePlatform Platform` | 2058 |  |
| `override bool Initialize()` | 2060 |  |

#### `YamaEngine.Networking.OnlineSubsystemFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2078`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线子系统工厂。 / 根据目标平台创建对应的子系统实现。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IOnlineSubsystem? ActiveSubsystem` | 2081 | summary>当前活动的子系统实例。</summary> |
| `static IOnlineSubsystem Create(OnlinePlatform platform, NetworkReplicationSystem? networkReplication = null)` | 2084 | summary>根据平台创建在线子系统。</summary> |
| `static IOnlineSubsystem CreateAndActivate(OnlinePlatform platform, NetworkReplicationSystem? networkReplication = null)` | 2103 | summary> |
| `static IOnlineSubsystem? GetActive()` | 2116 | summary>获取当前活动子系统。</summary> |
| `static void ShutdownActive()` | 2119 | summary>关闭并清除活动子系统。</summary> |
| `static void TickActive(float dt)` | 2126 | summary>每帧更新活动子系统（由引擎主循环调用）。</summary> |

#### `YamaEngine.Networking.OnlineSubsystemConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Networking/OnlineSubsystem.cs:2140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Networking`
- 源码注释摘要：summary> / 在线子系统配置。 / 在 EngineConfig 中声明, 引擎初始化时据此创建在线子系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnlinePlatform Platform = OnlinePlatform.Null` | 2143 | summary>目标平台。</summary> |
| `bool bAutoInitialize = false` | 2146 | summary>是否在引擎启动时自动初始化。</summary> |
| `string AppId = string.Empty` | 2149 | summary>应用 ID（Steam App ID / Epic Product ID 等）。</summary> |
| `string ApiKey = string.Empty` | 2152 | summary>API Key。</summary> |
| `bool bEnableVoice = true` | 2155 | summary>是否启用语音。</summary> |
| `bool bEnableCloudSave = true` | 2158 | summary>是否启用云存档。</summary> |
| `bool bEnableMatchmaking = true` | 2161 | summary>是否启用匹配。</summary> |

