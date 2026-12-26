# API 参考 · Network

> 源码目录 `Network` 下 26 个 C# 文件、209 个类型声明、1998 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 26 |
| 类型声明 | 209 |
| 公开/受保护成员 | 1998 |
| 带 XML/行注释的类型 | 192 |
| 源码行数（含注释与空行） | 26874 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Network` — 209 个类型

## 类型与成员

### 源文件 `YamaEngine/Network/NetworkCoreSystem.cs`

该文件 1889 行；下列 19 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Net`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `System.Threading`

#### `YamaEngine.Network.ConnectionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络连接状态。</summary>

#### `YamaEngine.Network.TransportProtocol`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>传输协议类型。</summary>

#### `YamaEngine.Network.MessagePriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>消息优先级。</summary>

#### `YamaEngine.Network.MessageChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>消息通道类型。</summary>

#### `YamaEngine.Network.ConnectionQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>连接质量评估。</summary>

#### `YamaEngine.Network.EncryptionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>加密方式。</summary>

#### `YamaEngine.Network.NetworkConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络系统全局配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxConnections` | 130 | summary>最大连接数 (服务器模式)。</summary> |
| `int Port` | 133 | summary>服务器监听端口。</summary> |
| `string ServerId` | 136 | summary>服务器唯一标识。</summary> |
| `float HeartbeatInterval` | 141 | summary>心跳间隔 (秒)。</summary> |
| `float ConnectionTimeout` | 144 | summary>连接超时 (秒), 超过此时间未收到心跳则断开。</summary> |
| `float ReconnectTimeout` | 147 | summary>重连超时 (秒)。</summary> |
| `int MaxReconnectAttempts` | 150 | summary>最大重连次数。</summary> |
| `TransportProtocol Protocol` | 155 | summary>默认传输协议。</summary> |
| `int MaxPacketSize` | 158 | summary>最大包大小 (字节)。</summary> |
| `int MaxMessageSize` | 161 | summary>最大消息大小 (字节), 超过则分片。</summary> |
| `int SendBufferSize` | 164 | summary>发送缓冲区大小。</summary> |
| `int ReceiveBufferSize` | 167 | summary>接收缓冲区大小。</summary> |
| `int ReceiveThreadCount` | 172 | summary>网络接收线程数。</summary> |
| `bool UseAsyncIO` | 175 | summary>是否使用异步 IO。</summary> |
| `EncryptionMode Encryption` | 180 | summary>加密模式。</summary> |
| `byte[]? EncryptionKey` | 183 | summary>加密密钥 (仅调试用, 正式环境应从安全存储获取)。</summary> |
| `int SendRateLimit` | 188 | summary>上行带宽限制 (字节/秒), 0 = 无限制。</summary> |
| `int ReceiveRateLimit` | 191 | summary>下行带宽限制 (字节/秒), 0 = 无限制。</summary> |
| `float ReconnectDelay` | 194 | summary>重连延迟 (秒), 每次重连之间的等待。</summary> |

#### `YamaEngine.Network.NetworkConnection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络连接实例。封装单个远端连接的全部信息: / 连接ID、状态、远端地址、RTT、质量评估、加密状态、心跳等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConnectionId` | 208 | summary>连接唯一标识。</summary> |
| `ConnectionState State` | 211 | summary>当前连接状态。</summary> |
| `IPEndPoint RemoteEndPoint` | 214 | summary>远端地址。</summary> |
| `DateTime ConnectedTime` | 217 | summary>连接创建时间 (UTC)。</summary> |
| `float RTT` | 220 | summary>当前往返时延 (毫秒)。</summary> |
| `float SmoothRTT` | 223 | summary>平滑 RTT (指数移动平均)。</summary> |
| `float Jitter` | 226 | summary>RTT 抖动 (毫秒)。</summary> |
| `float PacketLoss` | 229 | summary>丢包率 (0.0 ~ 1.0)。</summary> |
| `ConnectionQuality Quality` | 232 | summary>连接质量评估。</summary> |
| `bool IsEncrypted` | 245 | summary>是否启用加密。</summary> |
| `EncryptionMode EncryptionMode` | 248 | summary>加密模式。</summary> |
| `DateTime LastHeartbeatTime` | 251 | summary>上次心跳时间。</summary> |
| `float LastHeartbeatRTT` | 254 | summary>上次心跳 RTT (毫秒)。</summary> |
| `long BytesSent` | 257 | summary>发送的字节总数。</summary> |
| `long BytesReceived` | 260 | summary>接收的字节总数。</summary> |
| `long PacketsSent` | 263 | summary>发送的包总数。</summary> |
| `long PacketsReceived` | 266 | summary>接收的包总数。</summary> |
| `Dictionary<string, object> UserData` | 269 | summary>用户自定义数据 (可存储玩家ID、令牌等)。</summary> |
| `string PlayerName` | 272 | summary>关联的远端玩家名称。</summary> |
| `HashSet<string> Tags` | 275 | summary>连接标签 (用于筛选/分组)。</summary> |
| `NetworkConnection(IPEndPoint remoteEndPoint)` | 285 | summary>创建一个新的网络连接。</summary> |
| `NetworkConnection()` | 292 | summary>创建本地回环连接 (Host 模式)。</summary> |
| `void SetState(ConnectionState newState)` | 301 | summary>更新连接状态。</summary> |
| `void RecordHeartbeat(float rttMs)` | 309 | summary>记录一次心跳 RTT。</summary> |
| `void UpdatePacketLoss(int lostPackets, int totalPackets)` | 327 | summary>更新丢包率。</summary> |
| `void RecordSent(int bytes)` | 336 | summary>记录发送数据。</summary> |
| `void RecordReceived(int bytes)` | 343 | summary>记录接收数据。</summary> |
| `void EnableEncryption(EncryptionMode mode)` | 350 | summary>启用加密。</summary> |
| `int GetNextHeartbeatSequence()` | 357 | summary>获取下一次心跳序号。</summary> |
| `bool IsTimedOut(float timeoutSeconds)` | 360 | summary>检查连接是否已超时。</summary> |
| `event Action<NetworkConnection, ConnectionState, ConnectionState>? OnStateChanged` | 366 | summary>连接状态变更事件。</summary> |

#### `YamaEngine.Network.ITransportLayer`

- 类别：`public interface`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:374`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>传输层抽象接口。所有传输协议 (UDP/TCP/WebSocket/Steam) 实现此接口。</summary>

#### `YamaEngine.Network.TransportReceivedPacket`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:411`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>传输层接收到的数据包。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IPEndPoint From` | 414 | summary>发送方地址。</summary> |
| `byte[] Data` | 416 | summary>数据缓冲区。</summary> |
| `int Length` | 418 | summary>数据长度。</summary> |
| `DateTime Timestamp` | 420 | summary>接收时间。</summary> |

#### `YamaEngine.Network.UDPTransport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:431`
- 继承/泛型尾缀：`: ITransportLayer`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / UDP 传输层实现。使用 System.Net.Sockets.UdpClient。 / 提供低延迟、可丢包的不可靠传输, 适用于实时游戏。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransportProtocol Protocol` | 433 |  |
| `bool IsRunning` | 434 |  |
| `int MaxPacketSize` | 435 |  |
| `int LocalPort` | 436 |  |
| `bool Start(int port)` | 441 |  |
| `void Stop()` | 459 |  |
| `bool Send(IPEndPoint endPoint, byte[] data, int length)` | 470 |  |
| `void Broadcast(byte[] data, int length)` | 485 |  |
| `List<TransportReceivedPacket> Receive()` | 498 |  |
| `bool Connect(IPEndPoint remoteEndPoint)` | 527 |  |
| `void Disconnect(IPEndPoint remoteEndPoint)` | 542 |  |

#### `YamaEngine.Network.TCPTransport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:561`
- 继承/泛型尾缀：`: ITransportLayer`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / TCP 传输层实现。使用 System.Net.Sockets.TcpListener / TcpClient。 / 提供可靠有序传输, 适用于对可靠性要求高的场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransportProtocol Protocol` | 563 |  |
| `bool IsRunning` | 564 |  |
| `int MaxPacketSize` | 565 |  |
| `int LocalPort` | 566 |  |
| `bool Start(int port)` | 575 |  |
| `void Stop()` | 593 |  |
| `bool Send(IPEndPoint endPoint, byte[] data, int length)` | 609 |  |
| `void Broadcast(byte[] data, int length)` | 634 |  |
| `List<TransportReceivedPacket> Receive()` | 659 |  |
| `bool Connect(IPEndPoint remoteEndPoint)` | 731 |  |
| `void Disconnect(IPEndPoint remoteEndPoint)` | 749 |  |

#### `YamaEngine.Network.WebSocketTransport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:789`
- 继承/泛型尾缀：`: ITransportLayer`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / WebSocket 传输层实现。基于 HTTP 升级协议的可靠双向通信。 / 支持浏览器客户端直接连接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransportProtocol Protocol` | 791 |  |
| `bool IsRunning` | 792 |  |
| `int MaxPacketSize` | 793 |  |
| `int LocalPort` | 794 |  |
| `bool HandshakeComplete` | 815 |  |
| `bool IsServerSide = true` | 816 |  |
| `byte[]? MaskKey` | 817 |  |
| `bool Start(int port)` | 820 |  |
| `void Stop()` | 827 |  |
| `bool Send(IPEndPoint endPoint, byte[] data, int length)` | 838 |  |
| `void Broadcast(byte[] data, int length)` | 851 |  |
| `List<TransportReceivedPacket> Receive()` | 864 |  |
| `bool Connect(IPEndPoint remoteEndPoint)` | 914 |  |
| `void Disconnect(IPEndPoint remoteEndPoint)` | 942 |  |

#### `YamaEngine.Network.SteamTransport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:1131`
- 继承/泛型尾缀：`: ITransportLayer`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / Steam 网络传输层预留接口：当前未对接 Steamworks SDK， / Send/Connect 明确返回 false，Receive 恒为空（不谎报成功）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransportProtocol Protocol` | 1133 |  |
| `bool IsRunning` | 1134 |  |
| `int MaxPacketSize` | 1135 |  |
| `int LocalPort` | 1136 |  |
| `bool Start(int port)` | 1141 |  |
| `void Stop()` | 1142 |  |
| `bool Send(IPEndPoint endPoint, byte[] data, int length)` | 1144 |  |
| `void Broadcast(byte[] data, int length)` | 1156 |  |
| `List<TransportReceivedPacket> Receive()` | 1164 |  |
| `bool Connect(IPEndPoint remoteEndPoint)` | 1170 |  |
| `void Disconnect(IPEndPoint remoteEndPoint)` | 1171 |  |
| `void RegisterSteamId(IPEndPoint endPoint, ulong steamId)` | 1174 | summary>注册远端地址到 SteamID 的映射。</summary> |

#### `YamaEngine.Network.NetworkMessage`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:1187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络消息基类。所有通过网络发送的消息均继承此类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MessageId` | 1192 | summary>消息唯一 ID。</summary> |
| `abstract ushort MessageType` | 1195 | summary>消息类型标识 (用于反序列化路由)。</summary> |
| `MessagePriority Priority` | 1198 | summary>消息优先级。</summary> |
| `MessageChannel Channel` | 1201 | summary>消息通道类型。</summary> |
| `abstract int Size` | 1204 | summary>消息大小 (字节)。</summary> |
| `abstract void Serialize(NetworkWriter writer)` | 1207 | summary>序列化消息到写入器。</summary> |
| `abstract void Deserialize(NetworkReader reader)` | 1210 | summary>从读取器反序列化消息。</summary> |
| `virtual string GetDescription()` | 1213 | summary>获取消息描述 (用于调试)。</summary> |

#### `YamaEngine.Network.NetMessageQueue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:1223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络消息队列。按优先级排序出队, 支持可靠/不可靠/有序通道。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalCount` | 1235 | summary>队列中消息总数。</summary> |
| `void Enqueue(NetworkMessage message, int connectionId)` | 1245 | summary>入队一条消息。</summary> |
| `bool TryDequeue(out NetworkMessage message, out int connectionId)` | 1268 | summary> |
| `void Clear()` | 1281 | summary>清空所有队列。</summary> |
| `void ClearForConnection(int connectionId)` | 1290 | summary>按连接 ID 清空指定连接的所有消息。</summary> |

#### `YamaEngine.Network.NetworkDriver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:1320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络驱动。封装传输层抽象, 提供 Send/Receive/Broadcast 接口。 / 类似 UE 的 NetDriver, 管理底层 Socket 和消息收发。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ITransportLayer? Transport` | 1330 | summary>底层传输层。</summary> |
| `bool IsRunning` | 1333 | summary>是否正在运行。</summary> |
| `NetworkConfig Config` | 1336 | summary>驱动配置。</summary> |
| `event Action<TransportReceivedPacket>? OnPacketReceived` | 1339 | summary>接收到的原始数据包事件。</summary> |
| `NetworkDriver(NetworkConfig config)` | 1341 |  |
| `bool Initialize()` | 1347 | summary>初始化传输层。</summary> |
| `bool Start()` | 1360 | summary>启动驱动 (服务器模式, 监听端口)。</summary> |
| `void Stop()` | 1368 | summary>停止驱动。</summary> |
| `bool Send(IPEndPoint endPoint, byte[] data, int length)` | 1375 | summary>发送数据到指定端点。</summary> |
| `void Broadcast(byte[] data, int length)` | 1390 | summary>广播数据到所有连接。</summary> |
| `void PollReceive()` | 1396 | summary>轮询接收数据包。</summary> |
| `List<TransportReceivedPacket> GetReceivedPackets()` | 1411 | summary>获取并清空已接收的数据包。</summary> |
| `bool Connect(IPEndPoint remoteEndPoint)` | 1422 | summary>客户端连接到远端。</summary> |
| `void Disconnect(IPEndPoint remoteEndPoint)` | 1428 | summary>断开指定连接。</summary> |

#### `YamaEngine.Network.NumericTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:1446`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 简化的 Transform 结构 (不依赖引擎 Transform 组件)。 / 仅用于网络序列化/反序列化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1448 |  |
| `Quaternion Rotation` | 1449 |  |
| `Vector3 Scale` | 1450 |  |
| `NumericTransform(Vector3 pos, Quaternion rot, Vector3 scale)` | 1452 |  |

#### `YamaEngine.Network.NetworkManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkCoreSystem.cs:1468`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络管理器单例。全局网络系统入口。 / 支持服务器/客户端/主机三种模式, 管理连接、消息收发、全局 Update。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NetworkManager Instance` | 1474 | summary>网络管理器单例。</summary> |
| `NetworkDriver Driver` | 1479 | summary>网络驱动。</summary> |
| `NetworkConfig Config` | 1482 | summary>网络配置。</summary> |
| `NetworkRole Role` | 1485 | summary>当前网络角色。</summary> |
| `bool IsRunning` | 1488 | summary>是否在运行。</summary> |
| `event Action<NetworkConnection>? OnClientConnected` | 1509 | summary>新连接建立事件。</summary> |
| `event Action<NetworkConnection>? OnClientDisconnected` | 1511 | summary>连接断开事件。</summary> |
| `event Action<NetworkConnection>? OnClientTimeout` | 1513 | summary>连接超时事件。</summary> |
| `event Action? OnServerStarted` | 1515 | summary>服务器已启动事件。</summary> |
| `event Action? OnServerStopped` | 1517 | summary>服务器已停止事件。</summary> |
| `event Action? OnConnectedToServer` | 1519 | summary>已连接到服务器事件 (客户端模式)。</summary> |
| `event Action? OnDisconnectedFromServer` | 1521 | summary>从服务器断开事件 (客户端模式)。</summary> |
| `event Action<NetworkConnection, byte[], int>? OnMessageReceived` | 1523 | summary>收到消息事件。</summary> |
| `bool StartServer(int? port = null)` | 1530 | summary>以服务器模式启动。</summary> |
| `bool ConnectToServer(string host, int port)` | 1547 | summary>以客户端模式连接到服务器。</summary> |
| `bool ConnectToServer(IPAddress address, int port)` | 1568 | summary>连接到服务器。</summary> |
| `bool StartHost(int? port = null)` | 1574 | summary>以主机模式启动 (既是服务器又是客户端)。</summary> |
| `void StopServer()` | 1588 | summary>停止网络服务 (服务器/主机)。</summary> |
| `void DisconnectFromServer()` | 1605 | summary>断开与服务器的连接 (客户端模式)。</summary> |
| `void Shutdown()` | 1617 | summary>停止所有网络活动。</summary> |
| `void DisconnectClient(int connectionId, string reason = "Disconnected")` | 1644 | summary>断开指定客户端连接。</summary> |
| `void KickClient(int connectionId, string reason = "Kicked")` | 1667 | summary>踢出指定连接。</summary> |
| `void BanIP(string ipAddress)` | 1673 | summary>封禁 IP 地址。</summary> |
| `void UnbanIP(string ipAddress)` | 1690 | summary>解除 IP 封禁。</summary> |
| `bool IsIPBanned(string ipAddress)` | 1693 | summary>检查 IP 是否被封禁。</summary> |
| `List<NetworkConnection> GetConnections()` | 1696 | summary>获取当前连接列表。</summary> |
| `int ConnectionCount` | 1705 | summary>获取连接数。</summary> |
| `NetworkConnection? GetConnection(int connectionId)` | 1714 | summary>根据连接 ID 查找连接。</summary> |
| `NetworkConnection? GetConnectionByEndpoint(IPEndPoint endPoint)` | 1723 | summary>根据端点查找连接。</summary> |
| `NetworkConnection? ServerConnection` | 1732 | summary>获取服务器连接 (客户端模式)。</summary> |
| `NetworkConnection? LocalConnection` | 1735 | summary>获取本地连接 (Host 模式)。</summary> |
| `IReadOnlyCollection<string> BannedIPs` | 1738 | summary>获取封禁列表。</summary> |
| `bool SendTo(int connectionId, byte[] data, int length)` | 1743 | summary>发送消息到指定连接。</summary> |
| `void BroadcastToAll(byte[] data, int length)` | 1756 | summary>广播消息到所有客户端 (服务器/Host 模式)。</summary> |
| `void BroadcastToAllExcept(int excludeConnectionId, byte[] data, int length)` | 1768 | summary>发送到所有客户端 (排除指定连接)。</summary> |
| `void Update(float deltaTime)` | 1785 | summary>每帧更新 (由引擎主循环调用)。</summary> |
| `override string ToString()` | 1887 | summary>获取当前模式描述字符串。</summary> |

### 源文件 `YamaEngine/Network/NetworkDebugSystem.cs`

该文件 929 行；下列 8 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Threading`, `YamaEngine.Config.LogLevel = LogLevel`

#### `YamaEngine.Network.NetworkStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络实时统计数据。追踪发送/接收字节、包数、带宽、延迟、抖动、丢包率等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long BytesSent` | 39 | summary>发送字节总数。</summary> |
| `long BytesReceived` | 41 | summary>接收字节总数。</summary> |
| `long PacketsSent` | 43 | summary>发送包总数。</summary> |
| `long PacketsReceived` | 45 | summary>接收包总数。</summary> |
| `double SendBandwidthBps` | 47 | summary>上行带宽 (字节/秒)。</summary> |
| `double ReceiveBandwidthBps` | 49 | summary>下行带宽 (字节/秒)。</summary> |
| `float RTT` | 54 | summary>当前 RTT (毫秒)。</summary> |
| `float AverageRTT` | 56 | summary>平均 RTT (毫秒)。</summary> |
| `float MinRTT` | 58 | summary>最小 RTT (毫秒)。</summary> |
| `float MaxRTT` | 60 | summary>最大 RTT (毫秒)。</summary> |
| `float Jitter` | 62 | summary>RTT 抖动 (毫秒)。</summary> |
| `long PacketsLostSent` | 67 | summary>发送丢包数。</summary> |
| `long PacketsLostReceived` | 69 | summary>接收丢包数。</summary> |
| `float PacketLossRate` | 71 | summary>丢包率 (0~1)。</summary> |
| `long RPCCallCount` | 76 | summary>RPC 调用总数。</summary> |
| `long PropertySyncCount` | 78 | summary>属性同步总数。</summary> |
| `void RecordSent(int bytes)` | 92 | summary>记录发送数据。</summary> |
| `void RecordReceived(int bytes)` | 99 | summary>记录接收数据。</summary> |
| `void RecordRTT(float rttMs)` | 106 | summary>记录 RTT。</summary> |
| `void RecordPacketLoss(int sentCount, int receivedCount)` | 121 | summary>记录丢包。</summary> |
| `void RecordRPC()` | 129 | summary>记录 RPC 调用。</summary> |
| `void RecordPropertySync()` | 132 | summary>记录属性同步。</summary> |
| `void UpdateBandwidthSample()` | 135 | summary>更新带宽采样 (每秒调用一次)。</summary> |
| `string GetFormattedStats()` | 151 | summary>获取格式化统计字符串。</summary> |
| `void Reset()` | 167 | summary>重置所有统计。</summary> |

#### `YamaEngine.Network.NetworkLogger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络日志系统。记录所有 RPC 调用、属性变更、连接事件等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NetworkLogger Instance` | 193 | summary>单例。</summary> |

#### `YamaEngine.Network.LogEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>日志条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime Timestamp` | 204 |  |
| `LogLevel Level` | 205 |  |
| `string Category` | 206 |  |
| `string Message` | 207 |  |
| `int ConnectionId` | 208 |  |
| `LogEntry(LogLevel level, string category, string message, int connId = 0)` | 210 |  |
| `override string ToString()` | 219 |  |
| `void Debug(string category, string message, int connId = 0)` | 226 | summary>记录调试日志。</summary> |
| `void Info(string category, string message, int connId = 0)` | 230 | summary>记录信息日志。</summary> |
| `void Warning(string category, string message, int connId = 0)` | 234 | summary>记录警告日志。</summary> |
| `void Error(string category, string message, int connId = 0)` | 238 | summary>记录错误日志。</summary> |
| `void LogRPC(string methodName, int connId, string direction)` | 255 | summary>记录 RPC 调用。</summary> |
| `void LogPropertySync(string propName, object? oldValue, object? newValue, int networkId)` | 261 | summary>记录属性同步。</summary> |
| `void LogConnectionEvent(string evt, int connId, string detail = "")` | 268 | summary>记录连接事件。</summary> |
| `List<LogEntry> GetRecentLogs(int count = 100)` | 274 | summary>获取最近日志。</summary> |
| `List<LogEntry> GetLogsByCategory(string category)` | 284 | summary>按类别过滤日志。</summary> |
| `List<LogEntry> GetLogsByLevel(LogLevel level)` | 293 | summary>按级别过滤日志。</summary> |
| `void ProcessPending()` | 302 | summary>处理待处理的日志队列。</summary> |
| `void Clear()` | 308 | summary>清空日志。</summary> |

#### `YamaEngine.Network.NetworkConditionSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:323`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络条件模拟器。用于开发调试, 注入延迟、丢包、带宽限制和抖动, / 模拟不同网络环境。

#### `YamaEngine.Network.SimulationConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>模拟配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LatencyMs` | 329 | summary>注入延迟 (毫秒)。</summary> |
| `float JitterMs` | 332 | summary>延迟抖动 (毫秒)。</summary> |
| `float PacketLossRate` | 335 | summary>丢包率 (0~1)。</summary> |
| `float BandwidthLimitBps` | 338 | summary>上行带宽限制 (字节/秒), 0=无限制。</summary> |
| `bool IsEnabled` | 341 | summary>是否启用模拟。</summary> |
| `SimulationConfig Config` | 350 | summary>当前模拟配置。</summary> |
| `bool IsEnabled` | 353 | summary>是否启用模拟。</summary> |
| `static readonly SimulationConfig Perfect = new SimulationConfig` | 356 | summary>预设条件。</summary> |
| `static readonly SimulationConfig Good3G = new SimulationConfig` | 359 |  |
| `static readonly SimulationConfig Poor3G = new SimulationConfig` | 362 |  |
| `static readonly SimulationConfig EdgeCase = new SimulationConfig` | 365 |  |
| `void SetConfig(SimulationConfig config)` | 369 | summary>设置模拟配置。</summary> |
| `void SetEnabled(bool enabled)` | 375 | summary>启用/禁用模拟。</summary> |
| `void ApplyPreset(SimulationConfig preset)` | 378 | summary>使用预设配置。</summary> |
| `float SimulateSendDelay()` | 390 | summary> |
| `bool ShouldDrop()` | 406 | summary>检查是否应该丢弃包。</summary> |
| `void ResetBandwidthWindow()` | 426 | summary>重置带宽窗口。</summary> |
| `string GetDescription()` | 433 | summary>获取模拟条件描述。</summary> |

#### `YamaEngine.Network.NetworkConsole`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:458`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络控制台命令处理器。支持以下命令: / netstat    - 显示网络统计

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NetworkConsole Instance` | 464 | summary>单例。</summary> |
| `NetworkStats Stats` | 471 | summary>网络统计。</summary> |
| `NetworkConditionSimulator Simulator` | 474 | summary>网络模拟器。</summary> |
| `bool IsTraceEnabled` | 477 | summary>是否启用追踪。</summary> |
| `event Action<string, string>? OnCommandExecuted` | 480 | summary>命令执行事件。</summary> |
| `string ExecuteCommand(string command)` | 485 | summary>执行控制台命令。</summary> |
| `void Update(float deltaTime)` | 691 | summary>每帧更新统计。</summary> |

#### `YamaEngine.Network.NetworkVisualizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:704`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络可视化数据。生成连接状态、数据流图、延迟图和带宽图的描述数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<float> RTTHistory` | 713 | summary>RTT 历史数据。</summary> |
| `IReadOnlyList<float> SendBandwidthHistory` | 716 | summary>上行带宽历史。</summary> |
| `IReadOnlyList<float> RecvBandwidthHistory` | 719 | summary>下行带宽历史。</summary> |
| `IReadOnlyList<float> LossHistory` | 722 | summary>丢包率历史。</summary> |
| `int MaxHistorySize` | 725 | summary>最大历史数据点数。</summary> |
| `void Sample(float rttMs, float sendBw, float recvBw, float lossRate)` | 732 | summary>采样当前数据。</summary> |
| `string GenerateRTTChart(int width = 60, int height = 10)` | 751 | summary>生成 ASCII 延迟图。</summary> |
| `string GenerateBandwidthChart(int width = 60, int height = 10)` | 784 | summary>生成 ASCII 带宽图。</summary> |
| `string GenerateConnectionSummary()` | 821 | summary>生成连接状态摘要。</summary> |
| `void ClearHistory()` | 848 | summary>清空历史数据。</summary> |

#### `YamaEngine.Network.NetworkProfilerBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkDebugSystem.cs:864`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络分析器集成。将网络调试数据对接到引擎的诊断系统。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NetworkProfilerBridge Instance` | 870 | summary>单例。</summary> |
| `NetworkStats Stats` | 877 | summary>网络统计。</summary> |
| `NetworkVisualizer Visualizer` | 880 | summary>可视化器。</summary> |
| `bool IsProfiling` | 883 | summary>是否正在分析。</summary> |
| `void StartProfiling()` | 888 | summary>开始分析。</summary> |
| `void StopProfiling()` | 896 | summary>停止分析。</summary> |
| `void Sample(float rtt, float sendBw, float recvBw, float lossRate)` | 902 | summary>每帧采样。</summary> |
| `string GenerateReport()` | 910 | summary>生成完整报告。</summary> |

### 源文件 `YamaEngine/Network/NetworkFramingReal.cs`

该文件 1510 行；下列 13 个类型声明。
文件级 using（5）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.Network.NetworkFrameType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:30`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络帧类型。</summary>

#### `YamaEngine.Network.ChannelId`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:51`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>通道类型。</summary>

#### `YamaEngine.Network.NetworkFrameHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络帧头。固定约 30 字节, 包含帧的所有元信息。 / 格式:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint ProtocolMagic = 0x575F5953u; // 'S','Y','N','W' little-endian` | 82 | summary>协议魔数 ("SYNW")。</summary> |
| `const int HeaderSize = 34` | 85 | summary>帧头固定大小 (34字节)。</summary> |
| `uint ProtocolId` | 88 | summary>协议标识 (4字节)。</summary> |
| `NetworkFrameType FrameType` | 91 | summary>帧类型 (1字节)。</summary> |
| `uint FrameId` | 94 | summary>帧编号 (4字节, 递增)。</summary> |
| `long Timestamp` | 97 | summary>发送时间戳 (8字节, DateTime.UtcNow.Ticks)。</summary> |
| `int PayloadSize` | 100 | summary>负载数据大小 (4字节)。</summary> |
| `ChannelId Channel` | 103 | summary>通道标识 (1字节)。</summary> |
| `ushort SequenceNumber` | 106 | summary>序列号 (2字节)。</summary> |
| `ushort AckSequence` | 109 | summary>已确认的最高序列号 (2字节)。</summary> |
| `uint AckBitfield` | 112 | summary>ACK 位掩码 (4字节, 标记 AckSequence+1 ~ AckSequence+32 的接收状态)。</summary> |
| `uint CRC32` | 115 | summary>CRC32 校验值 (4字节, 覆盖帧头[0:30] + 负载)。</summary> |
| `static NetworkFrameHeader CreateDefault()` | 118 | summary>创建默认帧头。</summary> |

#### `YamaEngine.Network.NetworkFrame`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络帧。帧头 + 负载数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NetworkFrameHeader Header` | 142 | summary>帧头。</summary> |
| `byte[] Payload` | 145 | summary>负载数据。</summary> |
| `int TotalSize` | 148 | summary>帧总大小 (帧头 + 负载)。</summary> |
| `NetworkFrame()` | 150 |  |
| `NetworkFrame(NetworkFrameType frameType, ChannelId channel, byte[] payload)` | 156 |  |

#### `YamaEngine.Network.FrameCodec`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:173`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 帧编解码器。负责帧的序列化/反序列化及 CRC 校验。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] WriteFrame(NetworkFrame frame)` | 176 | summary>将帧序列化为字节数组。</summary> |
| `static NetworkFrame? ReadFrame(byte[] data, int length)` | 207 | summary>从字节数组解析帧。失败返回 null。</summary> |

#### `YamaEngine.Network.SentPacketInfo`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 已发送但未确认的包信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort SequenceNumber` | 349 | summary>序列号。</summary> |
| `byte[] FrameData` | 352 | summary>序列化的帧数据。</summary> |
| `long SendTimeTicks` | 355 | summary>发送时间 (Ticks)。</summary> |
| `long LastRetransmitTicks` | 358 | summary>最后一次重传时间 (Ticks)。</summary> |
| `int RetransmitCount` | 361 | summary>重传次数。</summary> |
| `bool UsedForRTTSample` | 364 | summary>是否用于 RTT 采样 (Karn 算法)。</summary> |

#### `YamaEngine.Network.ReceivedPacketInfo`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:370`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 已接收包的信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Received` | 373 | summary>是否已接收。</summary> |
| `long ReceiveTimeTicks` | 376 | summary>接收时间 (Ticks)。</summary> |

#### `YamaEngine.Network.ReliableChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:388`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 可靠有序传输通道。实现: / - 发送缓冲区 + 接收缓冲区

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentRTO` | 439 | summary>当前 RTO (ms)。</summary> |
| `float CurrentRTT` | 442 | summary>当前 RTT (ms)。</summary> |
| `float SmoothRTT` | 445 | summary>平滑 RTT (ms)。</summary> |
| `float RTTVariance` | 448 | summary>RTT 方差 (ms)。</summary> |
| `float MinRTT` | 451 | summary>最小 RTT (ms)。</summary> |
| `float MaxRTT` | 454 | summary>最大 RTT (ms)。</summary> |
| `int RTTSampleCount` | 457 | summary>RTT 采样数。</summary> |
| `int CongestionWindow` | 460 | summary>拥塞窗口大小。</summary> |
| `int SlowStartThreshold` | 463 | summary>慢启动阈值。</summary> |
| `int PendingPacketCount` | 466 | summary>发送缓冲区中的未确认包数。</summary> |
| `int QueuedMessageCount` | 469 | summary>待发送队列中的消息数。</summary> |
| `ReliableChannel()` | 471 |  |
| `void Send(byte[] data)` | 480 | summary>将消息加入发送队列。</summary> |
| `List<NetworkFrame> UpdateSend(long currentTicks)` | 493 | summary> |
| `List<byte[]> ProcessReceivedFrame(NetworkFrame frame, long currentTicks)` | 538 | summary> |
| `void GetAckInfo(out ushort ackSequence, out uint ackBitfield)` | 852 | summary>获取当前 ACK 信息 (用于填充帧头)。</summary> |
| `(int sentCount, int receivedCount, int retransmitCount) GetStats()` | 861 | summary>获取通道统计信息。</summary> |
| `void Reset()` | 872 | summary>重置通道状态。</summary> |

#### `YamaEngine.Network.UnreliableChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:904`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 不可靠通道。直接发送, 不保证到达, 不保证顺序。 / 适用于: 非关键的位置更新、视觉效果同步等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort CurrentSequence` | 911 | summary>当前序列号。</summary> |
| `int PendingCount` | 914 | summary>待发送消息数。</summary> |
| `int MaxQueueSize` | 917 | summary>最大队列大小。</summary> |
| `void Send(byte[] data)` | 924 | summary>将消息加入发送队列。</summary> |
| `List<NetworkFrame> UpdateSend(long currentTicks)` | 941 | summary> |
| `byte[]? ProcessReceivedFrame(NetworkFrame frame)` | 963 | summary> |
| `void Reset()` | 969 | summary>重置。</summary> |

#### `YamaEngine.Network.SequencedChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 有序不可靠通道。只交付最新帧, 丢弃旧帧。 / 适用于: 最新位置/姿态/动画状态同步, 旧数据无意义。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort CurrentSequence` | 993 | summary>当前发送序列号。</summary> |
| `ushort LastDeliveredSequence` | 996 | summary>最后交付的序列号。</summary> |
| `int PendingCount` | 999 | summary>待发送消息数。</summary> |
| `int MaxQueueSize` | 1002 | summary>最大队列大小。</summary> |
| `void Send(byte[] data)` | 1009 | summary>将消息加入发送队列 (只保留最新消息)。</summary> |
| `List<NetworkFrame> UpdateSend(long currentTicks)` | 1021 | summary>更新发送。发送最新消息。</summary> |
| `byte[]? ProcessReceivedFrame(NetworkFrame frame)` | 1043 | summary> |
| `void Reset()` | 1072 | summary>重置。</summary> |

#### `YamaEngine.Network.FragmentSendInfo`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:1088`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 分片信息。用于发送端跟踪分片状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort MessageId` | 1091 | summary>分片消息 ID。</summary> |
| `ushort TotalFragments` | 1094 | summary>总分片数。</summary> |
| `uint[] AckBitmap` | 1097 | summary>已确认收到的分片位图。</summary> |
| `byte[][] FragmentData` | 1100 | summary>分片数据。</summary> |
| `long CreateTicks` | 1103 | summary>创建时间。</summary> |
| `long LastRetransmitTicks` | 1106 | summary>最后重传时间。</summary> |

#### `YamaEngine.Network.ReassemblyBuffer`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:1112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 重组缓冲区。用于接收端跟踪分片重组进度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort MessageId` | 1115 | summary>消息 ID。</summary> |
| `int TotalFragments` | 1118 | summary>总分片数。</summary> |
| `byte[][] FragmentData` | 1121 | summary>已接收分片的数据。</summary> |
| `bool[] ReceivedBitmap` | 1124 | summary>已接收分片位图。</summary> |
| `long CreateTicks` | 1127 | summary>创建时间。</summary> |
| `int TotalMessageSize` | 1130 | summary>完整消息大小。</summary> |

#### `YamaEngine.Network.FragmentationManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkFramingReal.cs:1141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 消息分片管理器。将大于 MTU 的消息自动拆分为多个小片段发送, / 接收端重组。支持:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MTU` | 1162 | summary>MTU 大小。</summary> |
| `int TimeoutMs` | 1169 | summary>重组超时 (ms)。</summary> |
| `int PendingReassemblyCount` | 1176 | summary>待重组消息数。</summary> |
| `int ActiveSendFragments` | 1179 | summary>发送端分片数。</summary> |
| `int MaxFragmentPayload` | 1182 | summary>每片最大数据大小。</summary> |
| `List<NetworkFrame> FragmentMessage(byte[] message, ChannelId channel)` | 1188 | summary> |
| `byte[]? ProcessFragment(NetworkFrame frame, long currentTicks)` | 1245 | summary> |
| `List<NetworkFrame> GetMissingFragmentRequests(long currentTicks)` | 1336 | summary>获取缺失分片的重传请求 (FragmentAck 帧)。</summary> |
| `List<NetworkFrame> ProcessFragmentAck(NetworkFrame frame, long currentTicks)` | 1364 | summary>处理 FragmentAck, 标记分片已确认并返回需要重传的分片。</summary> |
| `void CleanupTimeouts(long currentTicks)` | 1408 | summary>清理超时的重组缓冲区。</summary> |
| `void Reset()` | 1441 | summary>重置。</summary> |

### 源文件 `YamaEngine/Network/NetworkInterpolator.cs`

该文件 994 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.Network.InterpolationMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 插值方法 / /summary>

#### `YamaEngine.Network.ExtrapolationMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 外推方法 / /summary>

#### `YamaEngine.Network.InterpolationState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 插值状态 / /summary>

#### `YamaEngine.Network.TimedSample`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 时间戳状态样本 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long RemoteTimestamp` | 74 | summary>远程时间戳(毫秒)</summary> |
| `long LocalReceiveTime` | 77 | summary>本地接收时间(毫秒)</summary> |
| `System.Numerics.Vector3 Position` | 80 | summary>位置</summary> |
| `System.Numerics.Quaternion Rotation` | 83 | summary>旋转</summary> |
| `System.Numerics.Vector3 Scale` | 86 | summary>缩放</summary> |
| `System.Numerics.Vector3 Velocity` | 89 | summary>速度(如果有)</summary> |
| `System.Numerics.Vector3 AngularVelocity` | 92 | summary>角速度(如果有)</summary> |
| `float CustomFloat` | 95 | summary>自定义浮点值</summary> |
| `static TimedSample Create(long timestamp, System.Numerics.Vector3 position,` | 99 | summary>创建样本 |

#### `YamaEngine.Network.InterpolationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 插值配置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterpolationMethod Method` | 120 | summary>插值方法</summary> |
| `ExtrapolationMethod Extrapolation` | 123 | summary>外推方法</summary> |
| `int InterpolationDelay` | 126 | summary>插值延迟(毫秒) - NOTE: 100ms比较稳</summary> |
| `int MaxInterpolationTime` | 129 | summary>最大插值时间(毫秒)</summary> |
| `int MaxExtrapolationTime` | 132 | summary>最大外推时间(毫秒)</summary> |
| `int BufferSize` | 135 | summary>样本缓冲区大小</summary> |
| `float ExponentialDecayRate` | 138 | summary>指数衰减速率</summary> |
| `float ExtrapolationVelocityDamping` | 141 | summary>外推速度衰减</summary> |
| `float PositionCorrectionThreshold` | 144 | summary>位置修正阈值</summary> |
| `float PositionCorrectionRate` | 147 | summary>位置修正速率</summary> |
| `float RotationCorrectionThreshold` | 150 | summary>旋转修正阈值(弧度)</summary> |
| `bool EnableQuantizationSmoothing` | 153 | summary>是否启用量化平滑(过滤微小抖动)</summary> |
| `float QuantizationPrecision` | 156 | summary>量化精度(米)</summary> |
| `long TimeOffset` | 159 | summary>时间偏移补偿(服务端-客户端的时钟差)</summary> |
| `static InterpolationConfig Default` | 162 | summary>默认配置</summary> |
| `static InterpolationConfig Fast` | 165 | summary>快速配置(低延迟)</summary> |
| `static InterpolationConfig Smooth` | 174 | summary>平滑配置(高延迟)</summary> |

#### `YamaEngine.Network.InterpolationResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:188`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 插值结果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `System.Numerics.Vector3 Position` | 191 | summary>插值位置</summary> |
| `System.Numerics.Quaternion Rotation` | 194 | summary>插值旋转</summary> |
| `System.Numerics.Vector3 Scale` | 197 | summary>插值缩放</summary> |
| `InterpolationState State` | 200 | summary>当前状态</summary> |
| `float Progress` | 203 | summary>插值进度(0-1)</summary> |
| `float ExtrapolationDuration` | 206 | summary>外推时长(毫秒)</summary> |
| `bool PositionCorrected` | 209 | summary>是否位置被修正了</summary> |

#### `YamaEngine.Network.ObjectInterpolator`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:215`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 单个对象的插值器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ObjectId` | 218 | summary>对象ID</summary> |
| `InterpolationConfig Config` | 221 | summary>配置</summary> |
| `InterpolationState State` | 224 | summary>当前状态</summary> |
| `InterpolationResult CurrentResult` | 227 | summary>当前插值结果</summary> |
| `ObjectInterpolator(uint objectId, InterpolationConfig config = null)` | 263 |  |
| `void AddSample(TimedSample sample)` | 274 | summary> |
| `InterpolationResult GetInterpolatedValue(long currentTime)` | 326 | summary> |
| `void TriggerCorrection(System.Numerics.Vector3 targetPos, System.Numerics.Quaternion targetRot)` | 576 | summary> |
| `int SampleCount` | 770 | summary> |
| `void Clear()` | 775 | summary> |
| `string GetStatistics()` | 785 | summary> |
| `void Dispose()` | 799 |  |

#### `YamaEngine.Network.NetworkInterpolator`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkInterpolator.cs:811`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络插值器管理器 / 管理所有对象的插值器

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterpolationConfig DefaultConfig` | 817 | summary>默认配置</summary> |
| `long GlobalTimeOffset` | 820 | summary>全局时钟偏移</summary> |
| `ObjectInterpolator Register(uint objectId, InterpolationConfig config = null)` | 828 | summary> |
| `void Unregister(uint objectId)` | 846 | summary> |
| `void AddSample(uint objectId, TimedSample sample)` | 861 | summary> |
| `InterpolationResult GetInterpolatedValue(uint objectId)` | 877 | summary> |
| `InterpolationResult GetInterpolatedValue(uint objectId, long currentTime)` | 886 | summary> |
| `void UpdateAll()` | 901 | summary> |
| `void TriggerCorrection(uint objectId, System.Numerics.Vector3 targetPos,` | 917 | summary> |
| `string GetStatisticsReport()` | 932 | summary> |
| `void ClearAll()` | 953 | summary> |
| `int Count` | 968 | summary> |
| `void Dispose()` | 973 |  |
| `virtual void Dispose(bool disposing)` | 979 |  |

### 源文件 `YamaEngine/Network/NetworkLagCompensationReal.cs`

该文件 894 行；下列 4 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Net`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Network.PlayerSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkLagCompensationReal.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 玩家状态快照: 记录某一时刻的玩家位置/旋转/速度/碰撞半径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 38 |  |
| `Quaternion Rotation` | 39 |  |
| `Vector3 Velocity` | 40 |  |
| `float Radius;      // 碰撞球体半径` | 41 |  |
| `bool IsValid` | 42 |  |
| `PlayerSnapshot(Vector3 position, Quaternion rotation, Vector3 velocity, float radius = 0.5f)` | 45 | summary>创建有效的玩家快照。</summary> |
| `readonly (Vector3 Min, Vector3 Max) GetAABB()` | 55 | summary>获取 AABB (轴对齐包围盒)。</summary> |

#### `YamaEngine.Network.HitResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkLagCompensationReal.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 命中检测结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Hit` | 70 | summary>是否命中。</summary> |
| `ulong HitPlayerId` | 73 | summary>被命中的玩家 ID。</summary> |
| `Vector3 HitPoint` | 76 | summary>命中点 (世界坐标)。</summary> |
| `float HitDistance` | 79 | summary>命中距离 (从射线起点)。</summary> |
| `int RewindTick` | 82 | summary>回退到的 tick。</summary> |
| `static HitResult Miss` | 85 | summary>创建未命中的结果。</summary> |

#### `YamaEngine.Network.LagCompensatorReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkLagCompensationReal.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 延迟补偿器: 记录每帧每玩家的位置快照, / 处理命中请求时回退到射击时刻进行射线检测。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurrentTick` | 121 | summary>当前 tick。</summary> |
| `bool IsRewound` | 124 | summary>是否处于回退状态。</summary> |
| `float FixedDt` | 127 | summary>固定步长 (秒)。</summary> |
| `float MaxRewindSeconds` | 134 | summary>最大回退时间 (秒)。</summary> |
| `LagCompensatorReal(float fixedDt = 1f / 60f, float maxRewindSeconds = 1.0f)` | 151 | summary> |
| `void RegisterPlayer(ulong playerId)` | 161 | summary>注册需要追踪的玩家。</summary> |
| `void UnregisterPlayer(ulong playerId)` | 171 | summary>注销玩家。</summary> |
| `void SetConnectionRTT(IPEndPoint connection, double rttSeconds)` | 182 | summary>设置连接的 RTT (往返时间, 秒)。</summary> |
| `double GetConnectionRTT(IPEndPoint connection)` | 188 | summary>获取连接的 RTT。</summary> |
| `void RecordPlayerState(int tick, ulong playerId, PlayerSnapshot snapshot)` | 202 | summary> |
| `void RecordAllPlayers(int tick, Dictionary<ulong, PlayerSnapshot> players)` | 223 | summary> |
| `void RewindTo(int tick)` | 252 | summary> |
| `void RestoreCurrent()` | 286 | summary> |
| `bool TryGetRewindState(ulong playerId, out PlayerSnapshot snapshot)` | 294 | summary>获取回退状态中指定玩家的快照。</summary> |
| `Dictionary<ulong, PlayerSnapshot> GetRewindState()` | 305 | summary>获取回退状态中所有玩家的快照。</summary> |
| `HitResult ProcessHitRequest(` | 329 | summary> |
| `static bool RaySphereIntersect(` | 415 | summary> |
| `static bool RayAABBIntersect(` | 469 | summary> |
| `static bool RayCapsuleIntersect(` | 542 | summary> |
| `bool TryGetPlayerState(ulong playerId, int tick, out PlayerSnapshot snapshot)` | 624 | summary>获取指定玩家在指定 tick 的历史快照。</summary> |
| `List<ulong> GetRegisteredPlayers()` | 636 | summary>获取所有注册的玩家 ID。</summary> |
| `void Clear()` | 645 | summary>清除所有历史数据。</summary> |

#### `YamaEngine.Network.InterpolationBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkLagCompensationReal.cs:666`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 插值缓冲: 用于平滑显示其他玩家。 / 保存最近 N 帧的位置快照, 在两个帧之间插值显示。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Time;     // 时间戳 (秒)` | 672 |  |
| `int Tick;        // tick 号` | 673 |  |
| `Vector3 Position` | 674 |  |
| `Quaternion Rotation` | 675 |  |
| `double InterpolationDelay` | 689 | summary>插值延迟 (秒): 渲染时间比实际时间落后多少。</summary> |
| `int Count` | 696 | summary>缓冲区中的快照数。</summary> |
| `int Capacity` | 699 | summary>缓冲区容量。</summary> |
| `InterpolationBuffer(int capacity = 16, double interpolationDelay = 0.1)` | 708 | summary> |
| `void AddSnapshot(int tick, Vector3 position, Quaternion rotation, double time)` | 727 | summary> |
| `bool GetInterpolatedState(double currentTime, out Vector3 position, out Quaternion rotation)` | 755 | summary> |
| `void Clear()` | 873 | summary>清除所有快照。</summary> |
| `bool TryGetLatest(out Vector3 position, out Quaternion rotation)` | 881 | summary>获取最新快照。</summary> |

### 源文件 `YamaEngine/Network/NetworkLobbySystem.cs`

该文件 909 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Linq`, `System.Net`, `System.Threading`

#### `YamaEngine.Network.LobbyState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>大厅房间状态。</summary>

#### `YamaEngine.Network.LobbyPlayerRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>大厅玩家角色。</summary>

#### `YamaEngine.Network.LobbyPlayerState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>大厅玩家连接状态。</summary>

#### `YamaEngine.Network.LobbyResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>大厅操作结果。</summary>

#### `YamaEngine.Network.LobbyPlayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 大厅玩家。记录玩家身份、角色、连接状态、网络延迟与最近一次心跳时间。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 111 | summary>玩家唯一标识。</summary> |
| `string Name` | 114 | summary>玩家显示名称。</summary> |
| `LobbyPlayerRole Role` | 117 | summary>玩家角色 (房主 / 客户端)。</summary> |
| `LobbyPlayerState State` | 120 | summary>玩家连接状态。</summary> |
| `float LatencyMs` | 123 | summary>网络延迟 (毫秒)。由心跳往返计算。</summary> |
| `string? RoomId` | 126 | summary>玩家所在房间的 ID (便于反向查找)。</summary> |
| `DateTime LastHeartbeatUtc` | 129 | summary>最近一次心跳的 UTC 时间戳。</summary> |
| `DateTime JoinedAtUtc` | 132 | summary>加入房间的 UTC 时间戳。</summary> |
| `IPEndPoint? RemoteEndPoint` | 135 | summary>玩家远程终结点 (IP:Port)，可能为空。</summary> |
| `bool IsReady` | 138 | summary>是否就绪。</summary> |
| `bool IsOnline` | 145 | summary>是否在线 (心跳未超时)。</summary> |
| `LobbyPlayer(string id, string name, LobbyPlayerRole role = LobbyPlayerRole.Client)` | 147 |  |
| `override string ToString()` | 168 | inheritdoc/> |

#### `YamaEngine.Network.LobbyRoom`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 大厅房间。线程安全地管理房间元数据与玩家集合 (使用 ConcurrentDictionary)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 184 | summary>房间唯一标识。</summary> |
| `string Name` | 187 | summary>房间名称。</summary> |
| `string? Password` | 190 | summary>房间密码 (空表示无密码)。</summary> |
| `int MaxPlayers` | 193 | summary>最大玩家数。</summary> |
| `LobbyState State` | 196 | summary>房间状态。</summary> |
| `string HostId` | 199 | summary>房主玩家 ID。</summary> |
| `DateTime CreatedAtUtc` | 202 | summary>房间创建 UTC 时间。</summary> |
| `DateTime LastActivityUtc` | 205 | summary>最近一次活动 UTC 时间 (用于过期清理)。</summary> |
| `int PlayerCount` | 208 | summary>当前玩家数量。</summary> |
| `bool IsLocked` | 211 | summary>是否已锁定 (游戏进行中)。</summary> |
| `bool HasPassword` | 214 | summary>是否需要密码。</summary> |
| `IReadOnlyCollection<LobbyPlayer> Players` | 217 | summary>房间内所有玩家 (快照)。</summary> |
| `ConcurrentDictionary<string, string> Metadata` | 220 | summary>房间自定义元数据 (地图、模式等)。</summary> |
| `LobbyRoom(string id, string name, string? password, int maxPlayers, string hostId)` | 222 |  |
| `bool TryGetPlayer(string playerId, out LobbyPlayer? player)` | 236 | summary>尝试获取玩家。</summary> |
| `LobbyRoomInfo ToInfo()` | 259 | summary>获取房间公开摘要 (不含密码)。</summary> |
| `override string ToString()` | 274 | inheritdoc/> |

#### `YamaEngine.Network.LobbyRoomInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>房间公开摘要 (不含敏感信息)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 281 |  |
| `string Name` | 282 |  |
| `bool HasPassword` | 283 |  |
| `int MaxPlayers` | 284 |  |
| `int PlayerCount` | 285 |  |
| `LobbyState State` | 286 |  |
| `string HostId` | 287 |  |

#### `YamaEngine.Network.LobbyEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:295`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>大厅事件参数基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LobbyRoom Room` | 298 | summary>相关房间。</summary> |
| `LobbyPlayer? Player` | 301 | summary>相关玩家 (可能为空)。</summary> |
| `DateTime TimestampUtc` | 304 | summary>事件发生 UTC 时间。</summary> |
| `LobbyEventArgs(LobbyRoom room, LobbyPlayer? player = null)` | 306 |  |

#### `YamaEngine.Network.LeaveReason`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:315`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>玩家离开原因。</summary>

#### `YamaEngine.Network.PlayerLeftEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:328`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>玩家离开事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LobbyRoom Room` | 330 |  |
| `LobbyPlayer Player` | 331 |  |
| `LeaveReason Reason` | 332 |  |
| `DateTime TimestampUtc` | 333 |  |
| `PlayerLeftEventArgs(LobbyRoom room, LobbyPlayer player, LeaveReason reason)` | 335 |  |

#### `YamaEngine.Network.NetworkLobbySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkLobbySystem.cs:353`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / yama引擎网络大厅系统。提供房间创建 / 加入 / 离开 / 踢人 / 开始游戏 / 房间列表 / 心跳维护 / 过期清理 / 事件通知等完整大厅功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RoomCount` | 374 | summary>当前房间总数。</summary> |
| `int PlayerCount` | 377 | summary>当前在线玩家总数。</summary> |
| `TimeSpan HeartbeatTimeout` | 380 | summary>心跳超时时长 (玩家超过此时长未心跳视为掉线)。</summary> |
| `TimeSpan RoomIdleTimeout` | 383 | summary>房间空闲超时时长 (Ended 状态房间超过此时长被回收)。</summary> |
| `event EventHandler<LobbyEventArgs>? RoomCreated` | 390 | summary>房间被创建时触发。</summary> |
| `event EventHandler<LobbyEventArgs>? PlayerJoined` | 393 | summary>玩家加入房间时触发。</summary> |
| `event EventHandler<PlayerLeftEventArgs>? PlayerLeft` | 396 | summary>玩家离开房间时触发。</summary> |
| `event EventHandler<LobbyEventArgs>? GameStarted` | 399 | summary>游戏开始时触发。</summary> |
| `NetworkLobbySystem(` | 411 | summary> |
| `LobbyResult CreateRoom(string hostPlayerId, string hostName, string name,` | 437 | summary> |
| `LobbyResult JoinRoom(string playerId, string playerName, string roomId,` | 483 | summary> |
| `LobbyResult LeaveRoom(string playerId)` | 531 | summary> |
| `LobbyResult KickPlayer(string hostId, string targetId)` | 595 | summary> |
| `LobbyResult StartGame(string hostId, bool requireAllReady = false)` | 627 | summary> |
| `LobbyResult EndGame(string hostId)` | 666 | summary>结束游戏，将房间恢复为等待状态 (仅房主)。</summary> |
| `List<LobbyRoomInfo> GetRoomList(bool includeLocked = false)` | 700 | summary> |
| `IReadOnlyList<LobbyRoom> GetRooms()` | 714 | summary>获取所有房间的快照。</summary> |
| `bool TryGetRoom(string roomId, out LobbyRoom? room)` | 717 | summary>按 ID 获取房间。</summary> |
| `bool TryGetPlayerRoom(string playerId, out LobbyRoom? room)` | 721 | summary>获取玩家当前所在房间。</summary> |
| `bool TryGetPlayer(string playerId, out LobbyPlayer? player)` | 730 | summary>获取玩家对象。</summary> |
| `LobbyResult Heartbeat(string playerId, float latencyMs = 0f)` | 743 | summary> |
| `void HeartbeatBatch(IEnumerable<KeyValuePair<string, float>> heartbeats)` | 764 | summary>批量更新心跳 (用于服务端处理心跳包)。</summary> |
| `(int removedPlayers, int removedRooms) CleanupExpired()` | 784 | summary> |
| `LobbyResult SetReady(string playerId, bool ready)` | 858 | summary>设置玩家准备状态。</summary> |
| `bool CloseRoom(string roomId)` | 874 | summary>关闭并移除指定房间 (仅房主或系统调用)。</summary> |
| `void Dispose()` | 895 | summary>释放大厅系统，停止清理定时器并关闭所有房间。</summary> |

### 源文件 `YamaEngine/Network/NetworkMatchmaking.cs`

该文件 217 行；下列 11 个类型声明。

#### `YamaEngine.Network.MatchmakingRegion`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`

#### `YamaEngine.Network.MatchmakingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`

#### `YamaEngine.Network.GameMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`

#### `YamaEngine.Network.SkillBucket`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`

#### `YamaEngine.Network.PlayerMatchData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PlayerId, DisplayName; public int Rank, Level, SkillRating` | 10 |  |
| `GameMode PreferredMode; public Dictionary<string, int> Stats = new()` | 11 |  |
| `float Latency; public string Region = "auto"` | 12 |  |
| `int TeamIndex; public bool IsPartyLeader, IsReady` | 13 |  |
| `PlayerMatchData()` | 14 |  |

#### `YamaEngine.Network.MatchConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameMode Mode = GameMode.TeamDeathmatch` | 19 |  |
| `int MaxPlayers = 10, MinPlayers = 2` | 20 |  |
| `int TeamSize = 0; public bool HasBots, AllowLateJoin` | 21 |  |
| `SkillBucket MinSkill, MaxSkill` | 22 |  |
| `int TimeLimit = 600, ScoreLimit = 100` | 23 |  |
| `string MapPool = "default"; public string[] EnabledMaps` | 24 |  |
| `MatchConfig()` | 25 |  |

#### `YamaEngine.Network.MatchResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MatchId, ServerAddress; public int ServerPort` | 30 |  |
| `string ConnectionToken; public PlayerMatchData[] Players` | 31 |  |
| `MatchConfig Config; public int EstimatedWaitTime` | 32 |  |
| `DateTime CreatedAt` | 33 |  |

#### `YamaEngine.Network.LeaderboardEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Rank; public string PlayerId, DisplayName` | 38 |  |
| `int Rating; public int Wins, Losses, Draws` | 39 |  |
| `float WinRate; public string Title` | 40 |  |
| `Dictionary<string, int> Stats = new()` | 41 |  |
| `LeaderboardEntry()` | 42 |  |

#### `YamaEngine.Network.MatchmakingQueue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int QueueSize` | 53 |  |
| `void Start()` | 55 |  |
| `void Stop()` | 56 |  |
| `void Enqueue(PlayerMatchData player)` | 58 |  |
| `bool Dequeue(string playerId)` | 63 |  |
| `List<PlayerMatchData[]> FindMatches()` | 68 |  |
| `int GetEstimatedWaitTime(int skillRating)` | 94 |  |

#### `YamaEngine.Network.SkillRatingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GetRating(string playerId)` | 110 |  |
| `void SetRating(string playerId, int rating)` | 112 |  |
| `(int newRatingA, int newRatingB) CalculateResult(int ratingA, int ratingB, float scoreA, float scoreB)` | 114 |  |
| `void ApplyMatchResult(string playerA, string playerB, int scoreA, int scoreB)` | 125 |  |
| `SkillBucket GetBucket(int rating)` | 133 |  |
| `static string BucketName(SkillBucket b)` | 140 |  |

#### `YamaEngine.Network.Leaderboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkMatchmaking.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxEntries = 1000` | 153 |  |
| `void SubmitScore(string playerId, string displayName, int rating, Dictionary<string, int>? stats = null)` | 155 |  |
| `void RecordMatch(string playerId, bool won)` | 177 |  |
| `LeaderboardEntry[] GetTop(int count = 100)` | 190 |  |
| `LeaderboardEntry[] GetAroundPlayer(string playerId, int range = 10)` | 195 |  |

### 源文件 `YamaEngine/Network/NetworkObjectSystem.cs`

该文件 843 行；下列 5 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Threading`

#### `YamaEngine.Network.NetworkRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkObjectSystem.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络角色。决定对象在本机的权限。</summary>

#### `YamaEngine.Network.DestroyReason`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkObjectSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络对象销毁原因。</summary>

#### `YamaEngine.Network.NetworkObject`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkObjectSystem.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象基类。所有需要网络同步的游戏对象均继承此类。 / 提供 NetworkId、Owner、Role、生成/销毁、序列化等核心功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NetworkId` | 81 | summary>网络唯一 ID。</summary> |
| `string Name` | 84 | summary>对象名称。</summary> |
| `virtual string TypeName` | 87 | summary>对象类型名称 (用于序列化/生成)。</summary> |
| `NetworkRole Role` | 92 | summary>当前网络角色。</summary> |
| `bool IsOwnedByServer` | 95 | summary>是否被服务器拥有。</summary> |
| `bool IsOwnedByClient` | 98 | summary>是否被客户端拥有。</summary> |
| `int OwnerConnectionId` | 102 | summary>拥有者连接 ID (0 = 服务器)。</summary> |
| `int PreviousOwnerConnectionId` | 105 | summary>上一个拥有者连接 ID。</summary> |
| `Vector3 Position` | 110 | summary>网络同步位置。</summary> |
| `Quaternion Rotation` | 113 | summary>网络同步旋转。</summary> |
| `Vector3 Scale` | 116 | summary>网络同步缩放。</summary> |
| `Vector3 PreviousPosition` | 119 | summary>上一帧位置 (用于插值)。</summary> |
| `Quaternion PreviousRotation` | 122 | summary>上一帧旋转 (用于插值)。</summary> |
| `bool IsSpawned` | 127 | summary>是否已生成。</summary> |
| `bool IsDestroying` | 130 | summary>是否正在销毁。</summary> |
| `bool IsDestroyed` | 133 | summary>是否已销毁。</summary> |
| `bool IsPersistent` | 136 | summary>是否持久化 (跨越关卡切换保留)。</summary> |
| `bool SpawnWithOwnership` | 139 | summary>是否仅在拥有者客户端生成。</summary> |
| `HashSet<string> Tags` | 142 | summary>对象标签 (用于查找/分组)。</summary> |
| `Dictionary<string, object> CustomData` | 145 | summary>自定义数据 (对象关联的额外信息)。</summary> |
| `event Action<NetworkObject>? OnSpawned` | 155 | summary>对象生成事件。</summary> |
| `event Action<NetworkObject, DestroyReason>? OnDestroyed` | 158 | summary>对象销毁事件。</summary> |
| `event Action<NetworkObject, int, int>? OnOwnershipChanged` | 161 | summary>所有权变更事件。</summary> |
| `event Action<NetworkObject, NetworkRole, NetworkRole>? OnRoleChanged` | 164 | summary>角色变更事件。</summary> |
| `event Action<NetworkObject>? OnStateChanged` | 167 | summary>属性变更事件。</summary> |
| `event Action<NetworkObject>? OnClientOwnershipGained` | 170 | summary>客户端开始拥有此对象事件。</summary> |
| `event Action<NetworkObject>? OnClientOwnershipLost` | 173 | summary>客户端失去此对象拥有权事件。</summary> |
| `NetworkObject()` | 177 |  |
| `NetworkObject(int networkId)` | 182 |  |
| `void SetRole(NetworkRole newRole)` | 212 | summary>设置网络角色。</summary> |
| `void SetOwner(int connectionId)` | 222 | summary>设置拥有者连接 ID。</summary> |
| `void ChangeOwnership(int newOwnerConnectionId)` | 266 | summary>请求所有权转移 (服务器端执行)。</summary> |
| `void NetworkDestroy(float delay = 0f)` | 306 | summary>销毁此对象 (仅服务器权威)。</summary> |
| `virtual void Update(float deltaTime)` | 351 | summary>每帧更新 (由引擎主循环调用)。</summary> |
| `virtual void SerializeState(NetworkWriter writer)` | 367 | summary>序列化对象状态 (用于网络同步)。</summary> |
| `virtual void DeserializeState(NetworkReader reader)` | 381 | summary>反序列化对象状态。</summary> |
| `override string ToString()` | 403 | summary>获取对象描述。</summary> |

#### `YamaEngine.Network.NetworkObjectManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkObjectSystem.cs:415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象管理器。全局注册表, 维护 NetworkId -> NetworkObject 映射。 / 提供查找、遍历、统计等功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NetworkObjectManager Instance` | 421 | summary>单例。</summary> |
| `int ObjectCount` | 438 | summary>当前注册对象数。</summary> |
| `long TotalSpawned` | 440 | summary>总生成数。</summary> |
| `long TotalDestroyed` | 442 | summary>总销毁数。</summary> |
| `event Action<NetworkObject>? OnObjectRegistered` | 445 | summary>对象注册事件。</summary> |
| `event Action<NetworkObject>? OnObjectUnregistered` | 447 | summary>对象注销事件。</summary> |
| `void Register(NetworkObject obj)` | 452 | summary>注册网络对象。</summary> |
| `void Unregister(NetworkObject obj)` | 486 | summary>注销网络对象。</summary> |
| `NetworkObject? FindById(int networkId)` | 506 | summary>根据 NetworkId 查找对象。</summary> |
| `List<NetworkObject> FindByName(string name)` | 512 | summary>根据名称查找所有对象。</summary> |
| `List<T> FindByType<T>() where T : NetworkObject` | 530 | summary>根据类型查找所有对象。</summary> |
| `List<NetworkObject> FindByOwner(int connectionId)` | 549 | summary>根据拥有者连接 ID 查找所有对象。</summary> |
| `List<NetworkObject> FindByTag(string tag)` | 567 | summary>根据标签查找对象。</summary> |
| `IEnumerable<NetworkObject> GetAll()` | 573 | summary>遍历所有对象。</summary> |
| `void UpdateAll(float deltaTime)` | 579 | summary>更新所有对象的延迟销毁。</summary> |
| `void DestroyObjectsForConnection(int connectionId, DestroyReason reason)` | 589 | summary>销毁指定连接的所有对象。</summary> |
| `string GetStatistics()` | 600 | summary>获取所有对象的统计信息。</summary> |

#### `YamaEngine.Network.NetworkSpawner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkObjectSystem.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象生成器。管理网络对象的生成/销毁/所有权分配/预生成池。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NetworkSpawner Instance` | 626 | summary>单例。</summary> |
| `long TotalSpawned` | 647 | summary>总生成数。</summary> |
| `long TotalPooled` | 649 | summary>总入池数。</summary> |
| `long TotalRecycled` | 651 | summary>总回收数。</summary> |
| `event Action<NetworkObject>? OnSpawned` | 654 | summary>对象生成事件。</summary> |
| `event Action<NetworkObject, DestroyReason>? OnDestroyed` | 656 | summary>对象销毁事件 (生成器)。</summary> |
| `void RegisterFactory<T>(string typeName) where T : NetworkObject, new()` | 663 | summary>注册对象工厂。</summary> |
| `void RegisterFactory(string typeName, Func<NetworkObject> factory)` | 669 | summary>注册对象工厂 (自定义构造)。</summary> |
| `void UnregisterFactory(string typeName)` | 675 | summary>反注册对象工厂。</summary> |
| `T Spawn<T>(int ownerConnectionId = 0,` | 683 | summary>生成网络对象 (服务器权威)。</summary> |
| `NetworkObject Spawn(string typeName, int ownerConnectionId = 0,` | 691 | summary>生成网络对象 (指定类型名称)。</summary> |
| `T SpawnForPlayer<T>(int playerConnectionId,` | 709 | summary>生成并分配给指定玩家。</summary> |
| `void Destroy(NetworkObject obj, DestroyReason reason = DestroyReason.ServerDestroy)` | 759 | summary>销毁网络对象。</summary> |
| `void DestroyById(int networkId, DestroyReason reason = DestroyReason.ServerDestroy)` | 788 | summary>销毁指定 ID 的对象。</summary> |
| `void InitializePool(string typeName, int initialCount, int maxCount)` | 797 | summary>初始化对象池。</summary> |
| `void ClearPools()` | 835 | summary>清空所有对象池。</summary> |

### 源文件 `YamaEngine/Network/NetworkPredictionReal.cs`

该文件 860 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Network.TickBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkPredictionReal.cs:32`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 环形 tick 缓冲区: 按 tick 号索引存储和检索数据。 / 当 tick 超出容量范围时, 旧数据被覆盖。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Tick` | 36 |  |
| `T Value` | 37 |  |
| `bool IsValid` | 38 |  |
| `int Capacity` | 47 | summary>缓冲区容量 (最大存储的 tick 数)。</summary> |
| `int OldestTick` | 50 | summary>最旧的可用 tick 号。</summary> |
| `int NewestTick` | 53 | summary>最新的可用 tick 号。</summary> |
| `bool HasData` | 56 | summary>是否有任何数据。</summary> |
| `TickBuffer(int capacity = 256)` | 59 | summary>创建指定容量的 tick 缓冲区。</summary> |
| `void Set(int tick, T value)` | 69 | summary> |
| `bool TryGet(int tick, out T value)` | 84 | summary> |
| `T Get(int tick)` | 99 | summary>获取指定 tick 的值, 如果不存在返回默认值。</summary> |
| `void ClearBefore(int tick)` | 106 | summary>清除指定 tick 之前的所有数据。</summary> |
| `void Clear()` | 122 | summary>清除所有数据。</summary> |
| `bool Contains(int tick)` | 134 | summary>检查指定 tick 的数据是否存在。</summary> |
| `int LatestTick` | 140 | summary>最新可用 tick 号的别名 (等价于 NewestTick)。</summary> |
| `void Add(int tick, T value)` | 143 | summary>在指定 tick 存入数据 (等价于 Set)。</summary> |
| `void ClearOlderThan(int tick)` | 146 | summary>清除指定 tick 之前的所有数据 (等价于 ClearBefore)。</summary> |
| `List<(int Tick, T Value)> GetRange(int fromTick, int toTick)` | 149 | summary>获取 [fromTick, toTick] 闭区间内的有效数据列表。</summary> |

#### `YamaEngine.Network.ClientPredictorReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkPredictionReal.cs:173`
- 继承/泛型尾缀：`<TInput, TState>`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 客户端预测器: 在客户端本地预测游戏状态, / 收到服务端权威状态后进行差异检测和回滚重放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PredictionCount` | 204 | summary>总预测次数。</summary> |
| `int CorrectionCount` | 207 | summary>纠正次数 (服务端状态与预测不一致)。</summary> |
| `int RollbackCount` | 210 | summary>回滚次数。</summary> |
| `int CurrentTick` | 213 | summary>当前 tick。</summary> |
| `int LastConfirmedTick` | 216 | summary>最后确认的 tick。</summary> |
| `int PendingInputCount` | 219 | summary>待处理的输入数。</summary> |
| `ClientPredictorReal(` | 230 | summary> |
| `void SetApplyStateCallback(Action<TState> callback)` | 246 | summary>设置状态应用回调。</summary> |
| `void RecordInput(int tick, TInput input)` | 258 | summary> |
| `TState Predict(int tick, float dt, TState currentState)` | 278 | summary> |
| `bool OnServerState(int tick, TState serverState)` | 323 | summary> |
| `void Reconcile(int tick, TState serverState)` | 368 | summary> |
| `void Reconcile(int tick, TInput[] inputs, TState serverState)` | 411 | summary> |
| `void SetFixedStep(float dt)` | 437 | summary>设置固定步长 (秒)。</summary> |
| `bool TryGetPredictedState(int tick, out TState state)` | 445 | summary>获取指定 tick 的预测状态。</summary> |
| `bool TryGetInput(int tick, out TInput input)` | 451 | summary>获取指定 tick 的输入。</summary> |
| `void Clear()` | 457 | summary>清除所有历史数据。</summary> |

#### `YamaEngine.Network.RollbackNetcodeReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkPredictionReal.cs:476`
- 继承/泛型尾缀：`<TGameState, TInput>`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回滚网络代码 (GGPO 风格)。 / 保存完整游戏状态快照, 当远程输入迟到时回滚并重放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RollbackCount` | 516 | summary>回滚次数。</summary> |
| `int FramesSimulated` | 519 | summary>模拟帧数。</summary> |
| `int Mispredictions` | 522 | summary>预测错误次数。</summary> |
| `int CurrentTick` | 525 | summary>当前 tick。</summary> |
| `int InputDelay` | 528 | summary>输入延迟 (帧)。</summary> |
| `RollbackNetcodeReal(` | 542 | summary> |
| `void Initialize(TGameState initialState, int startTick = 0)` | 568 | summary>设置初始状态。</summary> |
| `void SetInputDelay(int frames)` | 576 | summary>设置输入延迟 (帧数)。</summary> |
| `void SetFixedStep(float dt)` | 582 | summary>设置固定步长。</summary> |
| `void SaveState(int tick)` | 593 | summary> |
| `void LoadState(int tick)` | 610 | summary> |
| `void AdvanceFrame(int tick, TInput[] inputs)` | 630 | summary> |
| `void AdvanceFrameWithLocalInput(TInput localInput)` | 659 | summary> |
| `bool OnRemoteInput(int tick, TInput remoteInput, int playerId)` | 720 | summary> |
| `bool TryGetChecksum(int tick, out uint checksum)` | 808 | summary> |
| `bool VerifyChecksums(int tickA, int tickB)` | 816 | summary> |
| `uint ComputeCurrentChecksum()` | 826 | summary>计算当前状态的校验和。</summary> |
| `TGameState CurrentState` | 834 | summary>获取当前游戏状态 (只读引用)。</summary> |
| `bool TryGetState(int tick, out TGameState state)` | 837 | summary>获取指定 tick 的状态快照。</summary> |
| `bool TryGetInputs(int tick, out TInput[] inputs)` | 843 | summary>获取指定 tick 的输入。</summary> |
| `void Clear()` | 849 | summary>清除所有历史 (重置)。</summary> |

### 源文件 `YamaEngine/Network/NetworkPredictionSystem.cs`

该文件 816 行；下列 13 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.Network.NetworkTick`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络帧。包含帧号、时间戳和 Delta 时间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TickNumber` | 37 | summary>帧号 (单调递增)。</summary> |
| `float Timestamp` | 40 | summary>帧时间戳 (秒)。</summary> |
| `float DeltaTime` | 43 | summary>帧间 Delta 时间 (秒)。</summary> |
| `NetworkTick(int tickNumber, float timestamp, float deltaTime)` | 45 |  |
| `int Difference(NetworkTick other)` | 53 | summary>计算两个帧之间的帧差。</summary> |
| `bool IsInRange(int minTick, int maxTick)` | 56 | summary>帧号是否在指定范围内。</summary> |

#### `YamaEngine.Network.InputState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 输入状态。每帧的玩家输入数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TickNumber` | 78 | summary>帧号。</summary> |
| `Vector2 MoveDirection` | 81 | summary>移动方向 (标准化向量)。</summary> |
| `Vector2 LookDelta` | 84 | summary>视角旋转增量。</summary> |
| `bool Jump` | 87 | summary>跳跃输入。</summary> |
| `bool Sprint` | 90 | summary>冲刺输入。</summary> |
| `bool Attack` | 93 | summary>攻击输入。</summary> |
| `bool Interact` | 96 | summary>交互输入。</summary> |
| `float Timestamp` | 99 | summary>输入时间戳 (秒)。</summary> |
| `byte[]? RawData` | 102 | summary>原始输入数据 (自定义扩展)。</summary> |
| `InputState(int tickNumber)` | 104 |  |
| `void Serialize(NetworkWriter writer)` | 118 | summary>序列化输入状态。</summary> |
| `void Deserialize(NetworkReader reader)` | 132 | summary>反序列化输入状态。</summary> |

#### `YamaEngine.Network.InputHistoryBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 输入历史缓冲。存储客户端发送的所有输入状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 154 | summary>缓冲区容量。</summary> |
| `int LatestTick` | 157 | summary>最新帧号。</summary> |
| `InputHistoryBuffer(int capacity = 120)` | 159 |  |
| `void AddInput(InputState input)` | 165 | summary>添加输入状态。</summary> |
| `InputState GetInput(int tickNumber)` | 172 | summary>获取指定帧号的输入。</summary> |
| `List<InputState> GetRecentInputs(int count)` | 175 | summary>获取最近 N 帧的输入。</summary> |
| `List<InputState> GetUnacknowledgedInputs(int serverAckTick)` | 186 | summary>获取需要重发的输入 (服务端未确认的)。</summary> |
| `void ClearOlderThan(int tickNumber)` | 198 | summary>清除旧于指定帧号的输入。</summary> |

#### `YamaEngine.Network.StateSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 完整游戏状态快照。用于回滚和重放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TickNumber` | 211 | summary>帧号。</summary> |
| `Vector3 Position` | 214 | summary>位置。</summary> |
| `Vector3 Rotation; // 简化为欧拉角` | 217 | summary>旋转。</summary> |
| `Vector3 Velocity` | 220 | summary>速度。</summary> |
| `float Timestamp` | 223 | summary>时间戳。</summary> |
| `StateSnapshot(int tickNumber, Vector3 position, Vector3 rotation,` | 225 |  |

#### `YamaEngine.Network.StateHistoryBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 状态历史缓冲。存储历史状态快照用于回滚。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LatestTick` | 244 | summary>最新可用帧号。</summary> |
| `int OldestTick` | 247 | summary>最旧可用帧号。</summary> |
| `StateHistoryBuffer(int capacity = 300)` | 249 |  |
| `void AddSnapshot(StateSnapshot snapshot)` | 255 | summary>添加状态快照。</summary> |
| `StateSnapshot GetSnapshot(int tickNumber)` | 258 | summary>获取指定帧的状态快照。</summary> |
| `List<StateSnapshot> GetRange(int fromTick, int toTick)` | 261 | summary>获取指定范围的状态快照。</summary> |
| `void ClearOlderThan(int tickNumber)` | 271 | summary>清除旧快照。</summary> |

#### `YamaEngine.Network.ClientPrediction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:282`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 客户端预测系统。本地立即模拟输入, 保存历史, / 收到服务端确认后校正位置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InputHistoryBuffer InputHistory` | 285 | summary>输入历史。</summary> |
| `StateHistoryBuffer StateHistory` | 288 | summary>状态历史。</summary> |
| `Vector3 PredictedPosition` | 291 | summary>当前预测位置。</summary> |
| `Vector3 PredictedRotation` | 294 | summary>当前预测旋转。</summary> |
| `Vector3 Velocity` | 297 | summary>当前速度。</summary> |
| `bool HasServerConfirmation` | 300 | summary>是否已收到服务端确认。</summary> |
| `int LastServerAckTick` | 303 | summary>最后服务端确认帧号。</summary> |
| `int CorrectionCount` | 306 | summary>记录的预测校正次数。</summary> |
| `event Action<int, Vector3, Vector3, Vector3>? OnCorrection` | 309 | summary>校正事件。</summary> |
| `void RecordPrediction(int tickNumber, Vector3 position, Vector3 rotation,` | 312 | summary>记录当前帧的预测状态。</summary> |
| `void OnServerStateReceived(int serverTick, Vector3 serverPosition,` | 327 | summary> |

#### `YamaEngine.Network.ServerReconciliation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 服务端协调系统。维护权威状态, 确认客户端输入, / 发送校正消息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurrentTick` | 395 | summary>当前服务端帧号。</summary> |
| `void ProcessInput(int connectionId, InputState input)` | 398 | summary>记录客户端输入并推进帧。</summary> |
| `void AdvanceTick()` | 405 | summary>推进服务端帧。</summary> |
| `int GetClientAckTick(int connectionId)` | 408 | summary>获取客户端最后确认的帧号。</summary> |

#### `YamaEngine.Network.RollbackNetcode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:422`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回滚网码系统。类似 GGPO, 保存完整状态快照, / 当服务端状态不一致时回滚到指定帧并重放输入。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxRollbackFrames` | 428 | summary>最大回滚帧数。</summary> |
| `event Action<int, int>? OnRollback` | 431 | summary>回滚事件。</summary> |
| `int RollbackCount` | 434 | summary>回滚次数统计。</summary> |
| `void SaveState(StateSnapshot snapshot)` | 437 | summary>保存状态快照。</summary> |
| `void SaveInput(InputState input)` | 443 | summary>保存输入。</summary> |
| `StateSnapshot RollbackTo(int targetTick, int currentTick,` | 451 | summary> |

#### `YamaEngine.Network.LagCompensation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:488`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 延迟补偿系统。服务端回退到玩家视角时刻的世界状态, / 进行碰撞检测等判定。解决"命中判定延迟"问题。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxCompensationDelay` | 493 | summary>最大补偿延迟 (秒)。</summary> |
| `void RecordState(StateSnapshot snapshot)` | 496 | summary>添加状态快照。</summary> |
| `StateSnapshot GetHistoricalState(int connectionId, float rttSeconds)` | 501 | summary> |

#### `YamaEngine.Network.NetworkSmoothing`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:534`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络平滑系统。对从网络接收的位置/旋转进行插值和外推, / 消除网络更新频率低于渲染频率导致的抖动。

#### `YamaEngine.Network.SmoothingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:537`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>插值模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmoothingMode Mode` | 559 | summary>平滑模式。</summary> |
| `float InterpolationSpeed` | 562 | summary>插值速度 (越大越快, 1.0 = 瞬间到达)。</summary> |
| `float ExtrapolationFactor` | 565 | summary>外推系数 (0~1, 越大预测越远)。</summary> |
| `Vector3 CurrentPosition` | 568 | summary>当前位置。</summary> |
| `Quaternion CurrentRotation` | 571 | summary>当前旋转。</summary> |
| `bool HasNewTarget` | 574 | summary>是否有新目标。</summary> |
| `void ReceiveTarget(Vector3 position, Quaternion rotation, float deltaTime)` | 577 | summary>接收新的网络位置。</summary> |
| `void Update(float deltaTime)` | 594 | summary>每帧更新平滑。</summary> |
| `void Reset(Vector3 position, Quaternion rotation)` | 632 | summary>重置。</summary> |

#### `YamaEngine.Network.JitterBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:655`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 抖动缓冲器。均衡网络延迟的抖动, 提供平滑的数据交付。 / 缓存接收到的数据, 延迟一段时间后再释放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 662 | summary>缓冲区大小。</summary> |
| `float AverageDelay` | 665 | summary>平均延迟 (秒)。</summary> |
| `JitterBuffer(float bufferDelay = 0.05f, int maxSize = 64)` | 675 | summary> |
| `void Enqueue(T data, float receiveTime)` | 682 | summary>添加数据到抖动缓冲。</summary> |
| `bool TryDequeue(float currentTime, out T data)` | 693 | summary> |
| `List<T> Flush()` | 722 | summary>立即释放所有数据 (用于降低延迟)。</summary> |
| `void Clear()` | 731 | summary>清空缓冲。</summary> |

#### `YamaEngine.Network.NetworkSimulatedTime`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkPredictionSystem.cs:745`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络模拟时间。将客户端模拟时间同步到服务端, / 提供时间窗口和回退保护。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentTime` | 748 | summary>当前模拟时间 (秒)。</summary> |
| `float ServerTime` | 751 | summary>服务端时间 (上次同步的)。</summary> |
| `float OneWayLatency` | 754 | summary>单程延迟估算 (秒)。</summary> |
| `float TimeOffset` | 757 | summary>模拟时间偏移 (客户端时间 - 服务端时间)。</summary> |
| `float TimeWindow` | 760 | summary>时间窗口 (允许的时间偏差)。</summary> |
| `bool IsSynchronized` | 763 | summary>是否已同步。</summary> |
| `event Action<float, float>? OnTimeSynced` | 766 | summary>时间同步事件。</summary> |
| `void Advance(float deltaTime)` | 771 | summary>推进模拟时间。</summary> |
| `void ReceiveServerTime(float serverTime, float rttSeconds)` | 781 | summary> |
| `bool TrySetTime(float newTime)` | 798 | summary>回退保护。不允许时间回退。</summary> |
| `void Reset()` | 807 | summary>重置。</summary> |

### 源文件 `YamaEngine/Network/NetworkRPCReal.cs`

该文件 944 行；下列 5 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Net`, `System.Reflection`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.Network.RpcPacketType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Network/NetworkRPCReal.cs:31`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>RPC 包类型。</summary>

#### `YamaEngine.Network.RPCMethodEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkRPCReal.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 方法元数据: 包含方法信息、ID 和参数类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint MethodId` | 51 | summary>方法 ID (FNV-1a 哈希)。</summary> |
| `required string MethodName` | 54 | summary>方法名。</summary> |
| `required MethodInfo Method` | 57 | summary>反射方法信息。</summary> |
| `required Type[] ParameterTypes` | 60 | summary>参数类型数组。</summary> |
| `required Type ReturnType` | 63 | summary>返回类型。</summary> |
| `required RpcAttribute Attribute` | 66 | summary>RPC 属性。</summary> |
| `object? Target` | 69 | summary>目标对象 (实例方法时非 null, 静态方法时 null)。</summary> |
| `bool IsStatic` | 72 | summary>是否静态方法。</summary> |
| `bool HasReturnValue` | 75 | summary>是否有返回值。</summary> |

#### `YamaEngine.Network.RPCRegistryReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkRPCReal.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 注册表: 管理所有 RPC 方法的注册和查找。 / 方法 ID 通过 FNV-1a 哈希方法名+参数类型生成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 93 | summary>已注册的方法数。</summary> |
| `uint RegisterMethod(MethodInfo method, object? target = null)` | 112 | summary> |
| `int ScanType(Type type, object? target = null)` | 156 | summary> |
| `int RegisterTarget(object target)` | 182 | summary> |
| `RPCMethodEntry? GetMethod(uint methodId)` | 189 | summary>按 ID 查找方法。</summary> |
| `RPCMethodEntry? GetMethod(string methodName)` | 199 | summary>按名称查找方法。</summary> |
| `bool TryGetMethod(uint methodId, out RPCMethodEntry? entry)` | 209 | summary>尝试按 ID 查找方法。</summary> |
| `void Clear()` | 218 | summary>清除所有注册的方法。</summary> |
| `static uint GenerateMethodId(string methodName, Type[] paramTypes)` | 233 | summary> |
| `static bool VerifyMethodId(string methodName, Type[] paramTypes, uint expectedId)` | 262 | summary>验证方法 ID 是否与签名匹配 (调试用)。</summary> |

#### `YamaEngine.Network.RPCDispatcherReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkRPCReal.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 调度器: 发送和接收 RPC 调用。 / 支持参数序列化 (按类型分派)、返回值回调、调用统计。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint RequestId` | 291 |  |
| `uint MethodId` | 292 |  |
| `Type? ExpectedReturnType` | 293 |  |
| `Action<object>? Callback` | 294 |  |
| `Action<Exception>? ErrorCallback` | 295 |  |
| `double SendTime` | 296 |  |
| `long TotalCallsSent` | 315 | summary>总发送调用数。</summary> |
| `long TotalCallsReceived` | 318 | summary>总接收调用数。</summary> |
| `long TotalBytesSent` | 321 | summary>总发送字节数。</summary> |
| `long TotalBytesReceived` | 324 | summary>总接收字节数。</summary> |
| `RPCDispatcherReal(RPCRegistryReal registry, UDPTransportReal? transport = null)` | 328 |  |
| `void SendRpc(IPEndPoint target, uint methodId, params object[] args)` | 350 | summary> |
| `void SendRpc(IPEndPoint target, string methodName, params object[] args)` | 358 | summary> |
| `void SendRpc<T>(` | 376 | summary> |
| `void ReceiveRpc(NetworkReaderReal reader, IPEndPoint senderConnection)` | 501 | summary> |

#### `YamaEngine.Network.RPCStats`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkRPCReal.cs:689`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>RPC 统计数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long CallsSent` | 691 |  |
| `long CallsReceived` | 692 |  |
| `long BytesSent` | 693 |  |
| `long BytesReceived` | 694 |  |
| `double TotalLatencyMs` | 695 |  |
| `int LatencySamples` | 696 |  |
| `double AverageLatencyMs` | 698 |  |
| `RPCStats GetStats(uint methodId)` | 704 | summary>获取指定方法的统计。</summary> |
| `Dictionary<uint, RPCStats> GetAllStats()` | 715 | summary>获取所有方法的统计快照。</summary> |
| `void CheckTimeouts(double timeoutSeconds = 5.0)` | 770 | summary> |
| `int PendingRequestCount` | 794 | summary>获取待处理的请求数。</summary> |
| `void AddConnection(IPEndPoint endpoint)` | 807 | summary> |
| `void RemoveConnection(IPEndPoint endpoint)` | 817 | summary>移除广播连接。</summary> |
| `int ConnectionCount` | 826 | summary>获取广播连接数。</summary> |
| `void BroadcastRpc(uint methodId, object[]? args = null, IPEndPoint? excludeEndpoint = null)` | 845 | summary> |
| `void ClearPendingCallbacks()` | 908 | summary>清除所有待处理的回调。</summary> |
| `void ClearConnections()` | 917 | summary>清除所有广播连接。</summary> |
| `void ResetStats()` | 926 | summary>重置所有统计。</summary> |

### 源文件 `YamaEngine/Network/NetworkReaderReal.cs`

该文件 645 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Buffers.Binary`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.Network.NetworkReaderReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReaderReal.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：48
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 高性能网络二进制读取器。与 NetworkWriterReal 配对使用, / 支持位级解包、反量化和集合反序列化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Position` | 47 | summary>当前读取位置 (字节)。</summary> |
| `int Length` | 50 | summary>缓冲区总长度。</summary> |
| `int Remaining` | 53 | summary>剩余可读字节数。</summary> |
| `bool HasMore` | 56 | summary>是否还有数据可读。</summary> |
| `bool CanRead` | 59 | summary>兼容属性: 是否可读 (与旧 VarIntUtility 兼容)。</summary> |
| `NetworkReaderReal(byte[] buffer, int offset = 0, int length = -1)` | 64 | summary>从字节数组创建读取器。</summary> |
| `NetworkReaderReal(ReadOnlySpan<byte> data)` | 72 | summary>从只读 Span 创建读取器 (复制到内部缓冲区)。</summary> |
| `byte ReadByte()` | 85 |  |
| `byte PeekByte()` | 93 |  |
| `sbyte ReadSByte()` | 101 |  |
| `bool ReadBool()` | 109 |  |
| `short ReadInt16()` | 117 |  |
| `ushort ReadUInt16()` | 127 |  |
| `int ReadInt32()` | 137 |  |
| `uint ReadUInt32()` | 147 |  |
| `long ReadInt64()` | 157 |  |
| `ulong ReadUInt64()` | 167 |  |
| `float ReadFloat()` | 177 |  |
| `double ReadDouble()` | 187 |  |
| `string ReadString()` | 196 | summary>读取字符串 (4 字节长度前缀 + UTF-8 编码)。</summary> |
| `byte[] ReadBytes()` | 209 | summary>读取字节数组 (4 字节长度前缀 + 数据)。</summary> |
| `byte[] ReadBytesRaw(int count)` | 223 | summary> |
| `int ReadRawBytes(byte[] destination, int offset, int count)` | 238 | summary>读取原始字节到目标数组 (不足时抛异常, 不静默短读)。</summary> |
| `Vector2 ReadVector2()` | 261 |  |
| `Vector3 ReadVector3()` | 268 |  |
| `Vector4 ReadVector4()` | 275 |  |
| `Quaternion ReadQuaternion()` | 282 |  |
| `Matrix4x4 ReadMatrix4x4()` | 289 |  |
| `Vector4 ReadColor()` | 300 |  |
| `bool ReadBit()` | 311 |  |
| `uint ReadBits(int bitCount)` | 330 |  |
| `uint ReadBitsPacked()` | 360 | summary> |
| `int ReadBitsPackedSigned()` | 394 | summary> |
| `void FlushBits()` | 402 | summary>刷新/对齐位缓冲区到字节边界。</summary> |
| `float ReadQuantizedFloat(float min, float max, int bitCount)` | 417 | summary> |
| `Vector3 ReadQuantizedVector3(Vector3 min, Vector3 max, int bitsPerComponent)` | 432 | summary> |
| `Quaternion ReadCompressedQuaternion()` | 450 | summary> |
| `Quaternion ReadCompressedRotation()` | 488 | summary> |
| `T[] ReadArray<T>(Func<T> readFunc)` | 534 | summary>读取数组 (4 字节长度前缀 + 逐元素反序列化)。</summary> |
| `List<T> ReadList<T>(Func<T> readFunc)` | 546 | summary>读取列表 (4 字节长度前缀 + 逐元素反序列化)。</summary> |
| `Dictionary<K, V> ReadDictionary<K, V>(Func<K> readKey, Func<V> readValue)` | 557 | summary>读取字典 (4 字节长度前缀 + 逐键值对反序列化)。</summary> |
| `int GetPosition()` | 577 | summary>获取当前读取位置。</summary> |
| `void SetPosition(int position)` | 580 | summary>设置读取位置。</summary> |
| `int GetRemainingBytes()` | 586 | summary>获取剩余字节数。</summary> |
| `void Skip(int count)` | 589 | summary>跳过指定字节数。</summary> |
| `void AlignToByte()` | 595 | summary>对齐到字节边界 (清除位缓冲区)。</summary> |
| `bool CheckBounds(int requiredBytes)` | 601 | summary>边界检查: 检查是否还有足够字节可读。</summary> |
| `ReadOnlySpan<byte> RemainingSpan()` | 607 | summary>获取剩余数据的只读 Span。</summary> |

### 源文件 `YamaEngine/Network/NetworkReplaySystem.cs`

该文件 839 行；下列 10 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Network.ReplayFrameData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 单帧回放数据。包含所有网络对象的状态快照、事件和调试信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameNumber` | 34 | summary>帧号。</summary> |
| `float Timestamp` | 37 | summary>帧时间戳 (秒)。</summary> |
| `float DeltaTime` | 40 | summary>帧间 Delta 时间 (秒)。</summary> |
| `List<ObjectSnapshot> ObjectSnapshots` | 43 | summary>网络对象状态快照列表。</summary> |
| `List<ReplayEvent> Events` | 46 | summary>帧事件列表 (如 RPC 调用、属性变更等)。</summary> |
| `string DebugInfo` | 49 | summary>调试信息。</summary> |
| `int DataSize` | 52 | summary>帧数据大小 (字节)。</summary> |
| `ReplayFrameData(int frameNumber, float timestamp, float deltaTime)` | 54 |  |
| `void CalculateSize()` | 62 | summary>计算帧数据大小。</summary> |
| `void AddSnapshot(ObjectSnapshot snapshot)` | 73 | summary>添加对象快照。</summary> |
| `void AddEvent(ReplayEvent evt)` | 76 | summary>添加事件。</summary> |

#### `YamaEngine.Network.ObjectSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>单个网络对象的状态快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NetworkId` | 83 | summary>网络对象 ID。</summary> |
| `string TypeName` | 86 | summary>对象类型。</summary> |
| `Vector3 Position` | 89 | summary>位置。</summary> |
| `Quaternion Rotation` | 92 | summary>旋转 (四元数)。</summary> |
| `Vector3 Scale` | 95 | summary>缩放。</summary> |
| `Dictionary<string, object> Properties` | 98 | summary>自定义属性数据。</summary> |
| `ObjectSnapshot(int networkId, string typeName,` | 100 |  |
| `int EstimateSize()` | 111 | summary>估算序列化大小。</summary> |

#### `YamaEngine.Network.ReplayEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>回放事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EventType` | 118 | summary>事件类型。</summary> |
| `string Data` | 121 | summary>事件数据。</summary> |
| `int NetworkId` | 124 | summary>关联对象 ID (可选)。</summary> |
| `float Timestamp` | 127 | summary>事件时间戳。</summary> |
| `ReplayEvent(string eventType, string data, float timestamp, int networkId = 0)` | 129 |  |
| `int EstimateSize()` | 138 | summary>估算大小。</summary> |

#### `YamaEngine.Network.ReplayCheckpoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回放检查点。标记特定时间点, 支持命名和自动事件标记。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 152 | summary>检查点名称。</summary> |
| `int FrameNumber` | 155 | summary>关联帧号。</summary> |
| `float Timestamp` | 158 | summary>关联时间戳。</summary> |
| `string Description` | 161 | summary>检查点描述。</summary> |
| `bool IsAutoGenerated` | 164 | summary>是否自动生成。</summary> |
| `DateTime CreatedTime` | 167 | summary>创建时间。</summary> |
| `Dictionary<string, object> Tags` | 170 | summary>自定义标记数据。</summary> |
| `ReplayCheckpoint(string name, int frameNumber, float timestamp,` | 172 |  |

#### `YamaEngine.Network.ReplayStream`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回放数据流。管理回放帧数据的存储、序列化和校验。 / /summary>

#### `YamaEngine.Network.ReplayHeader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>回放元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint Magic = 0x53524C42; // "SRLB" - Yama Replay Binary` | 195 | summary>魔数 (用于验证文件格式)。</summary> |
| `const int Version = 1` | 197 | summary>版本号。</summary> |
| `string ReplayName` | 200 | summary>回放名称。</summary> |
| `string MapName` | 203 | summary>地图名称。</summary> |
| `string GameMode` | 206 | summary>游戏模式。</summary> |
| `float Duration` | 209 | summary>录制时长 (秒)。</summary> |
| `int TotalFrames` | 212 | summary>总帧数。</summary> |
| `int PlayerCount` | 215 | summary>玩家数量。</summary> |
| `DateTime RecordedAt` | 218 | summary>录制时间。</summary> |
| `void Serialize(NetworkWriter writer)` | 221 | summary>序列化头信息。</summary> |
| `void Deserialize(NetworkReader reader)` | 235 | summary>反序列化头信息。</summary> |
| `ReplayHeader Header` | 251 | summary>回放头信息。</summary> |
| `List<ReplayFrameData> Frames` | 254 | summary>帧数据列表。</summary> |
| `List<ReplayCheckpoint> Checkpoints` | 257 | summary>检查点列表。</summary> |
| `long TotalDataSize` | 263 | summary>总数据大小 (字节)。</summary> |
| `long EstimateSize()` | 266 | summary>估算数据大小。</summary> |
| `void AddFrame(ReplayFrameData frame)` | 275 | summary>添加帧数据。</summary> |
| `void AddCheckpoint(ReplayCheckpoint checkpoint)` | 282 | summary>添加检查点。</summary> |
| `byte[] Serialize()` | 290 | summary>序列化整个回放流。</summary> |
| `bool Deserialize(byte[] data)` | 332 | summary>反序列化回放流。</summary> |

#### `YamaEngine.Network.ReplayRecorder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:452`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回放录制器。记录游戏中所有网络状态、输入和事件, 按帧打包。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplayStream Stream` | 460 | summary>回放数据流。</summary> |
| `bool IsRecording` | 463 | summary>是否正在录制。</summary> |
| `int CurrentFrame` | 466 | summary>当前帧号。</summary> |
| `float RecordedTime` | 469 | summary>已录制时长 (秒)。</summary> |
| `DateTime StartTime` | 472 | summary>录制开始时间。</summary> |
| `int RecordFrequency` | 475 | summary>录制配置。</summary> |
| `event Action? OnRecordingStarted` | 478 | summary>录制事件。</summary> |
| `event Action<ReplayStream>? OnRecordingStopped` | 479 |  |
| `ReplayRecorder()` | 481 |  |
| `void StartRecording(string replayName = "Replay")` | 487 | summary>开始录制。</summary> |
| `ReplayStream StopRecording()` | 500 | summary>停止录制。</summary> |
| `void RecordFrame(float timestamp, float deltaTime,` | 509 | summary>记录一帧数据。</summary> |
| `void AddEvent(ReplayEvent evt)` | 528 | summary>添加事件到当前帧。</summary> |
| `void AddCheckpoint(string name, string description = "")` | 535 | summary>添加检查点。</summary> |

#### `YamaEngine.Network.ReplayPlayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:553`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回放播放器。加载回放数据, 按帧回放, 支持暂停/快进/慢放/跳转。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplayStream? Stream` | 563 | summary>回放数据流。</summary> |
| `bool IsPlaying` | 566 | summary>是否正在播放。</summary> |
| `int CurrentFrameIndex` | 569 | summary>当前帧索引。</summary> |
| `ReplayFrameData? CurrentFrame` | 572 | summary>当前帧。</summary> |
| `float PlaybackSpeed` | 578 | summary>播放速度 (1.0 = 正常, 2.0 = 2倍速)。</summary> |
| `float CurrentTime` | 585 | summary>当前回放时间。</summary> |
| `float TotalDuration` | 588 | summary>总时长。</summary> |
| `int TotalFrames` | 591 | summary>总帧数。</summary> |
| `event Action<ReplayFrameData>? OnFramePlayed` | 594 | summary>播放事件。</summary> |
| `event Action? OnPlaybackComplete` | 595 |  |
| `event Action? OnPlaybackStarted` | 596 |  |
| `ReplayPlayer()` | 598 |  |
| `bool Load(ReplayStream stream)` | 601 | summary>加载回放数据。</summary> |
| `bool LoadFromBytes(byte[] data)` | 612 | summary>从字节数据加载。</summary> |
| `void Play()` | 623 | summary>开始播放。</summary> |
| `void Pause()` | 632 | summary>暂停播放。</summary> |
| `void Stop()` | 635 | summary>停止播放。</summary> |
| `void JumpToFrame(int frameIndex)` | 644 | summary>跳转到指定帧。</summary> |
| `void JumpToTime(float time)` | 654 | summary>跳转到指定时间 (秒)。</summary> |
| `void JumpToCheckpoint(string checkpointName)` | 669 | summary>跳转到指定检查点。</summary> |
| `void FastForward(float speed)` | 677 | summary>快进。</summary> |
| `void SlowMotion(float speed)` | 680 | summary>慢放。</summary> |
| `void Update(float deltaTime)` | 683 | summary>每帧更新。</summary> |

#### `YamaEngine.Network.ReplayViewer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:722`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回放查看器。提供回放播放 UI 控制, 时间轴显示, / 关键帧标记管理和摄像机切换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplayPlayer Player` | 728 | summary>关联的回放播放器。</summary> |
| `int CameraMode` | 731 | summary>摄像机模式 (0=自由/1=跟随)。</summary> |
| `int FollowTargetId` | 738 | summary>跟随的目标网络对象 ID。</summary> |
| `Vector3 FreeCameraPosition` | 741 | summary>自由摄像机位置。</summary> |
| `Quaternion FreeCameraRotation` | 744 | summary>自由摄像机旋转。</summary> |
| `event Action? OnUIUpdated` | 747 | summary>UI 更新事件。</summary> |
| `ReplayViewer(ReplayPlayer player)` | 749 |  |
| `string GetTimelineInfo()` | 755 | summary>获取时间轴信息。</summary> |
| `List<ReplayCheckpoint> GetCheckpoints()` | 764 | summary>获取检查点列表。</summary> |
| `void ToggleCameraMode()` | 770 | summary>切换摄像机模式。</summary> |

#### `YamaEngine.Network.ReplayExport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkReplaySystem.cs:780`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 回放导出工具。支持导出为截图序列、JSON 数据或视频录制。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string ExportToJson(ReplayStream stream)` | 783 | summary>导出为 JSON 数据。</summary> |
| `static byte[] ExportToBytes(ReplayStream stream)` | 828 | summary>导出回放数据到字节数组。</summary> |
| `static List<(int frame, float time, int objectCount)> ExportFrameList(ReplayStream stream)` | 834 | summary>导出帧截图信息 (元数据, 不含实际图像)。</summary> |

### 源文件 `YamaEngine/Network/NetworkReplicationReal.cs`

该文件 1100 行；下列 10 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Numerics`, `System.Reflection`, `System.Runtime.CompilerServices`

#### `YamaEngine.Network.ReplicationCondition`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 复制条件枚举。 / /summary>

#### `YamaEngine.Network.INetworkSerializableReal`

- 类别：`public interface`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 自定义网络可序列化接口。 / 实现此接口的类型可被复制系统和 RPC 系统使用。

#### `YamaEngine.Network.NetworkValueSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 按运行时类型分派的值序列化/反序列化/比较工具。 / 被复制序列化器和 RPC 系统共用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SerializeValue(NetworkWriterReal writer, object? value, Type type)` | 68 | summary>按类型将值序列化到写入器。</summary> |
| `static object? DeserializeValue(NetworkReaderReal reader, Type type)` | 109 | summary>按类型从读取器反序列化值。</summary> |
| `static bool ValuesEqual(object? a, object? b, Type type, float threshold = 0f)` | 156 | summary>比较两个值是否相等 (考虑浮点阈值)。</summary> |
| `static int EstimateSize(Type type)` | 196 | summary>估算类型的序列化大小 (字节)。</summary> |

#### `YamaEngine.Network.ReplicatedPropertyReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:219`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 泛型复制属性, 封装脏标记、复制频率和条件判断。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T Value` | 230 | summary>当前值。</summary> |
| `T LastSyncedValue` | 233 | summary>上一同步值。</summary> |
| `bool IsDirty` | 236 | summary>是否为脏 (需要同步)。</summary> |
| `float ReplicationRateHz` | 239 | summary>复制频率限制 (Hz, 0 = 无限制)。</summary> |
| `float MinChangeThreshold` | 246 | summary>最小变化阈值 (浮点类型有效)。</summary> |
| `ReplicatedPropertyReal(T initialValue = default!, float replicationRateHz = 0f)` | 255 | summary>创建复制属性。</summary> |
| `void SetValue(T value)` | 268 | summary> |
| `void MarkDirty()` | 278 | summary>强制标记为脏。</summary> |
| `void ClearDirty()` | 281 | summary>清除脏标记。</summary> |
| `bool ShouldReplicate(object connection)` | 288 | summary> |
| `void SetCondition(Func<object, bool> condition)` | 309 | summary>设置条件函数。</summary> |
| `void Serialize(NetworkWriterReal writer)` | 318 | summary> |
| `void Deserialize(NetworkReaderReal reader)` | 329 | summary> |

#### `YamaEngine.Network.ReplicationSerializer`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 反射序列化器: 扫描 [Replicated] 标记的属性, / 按优先级排序, 使用位掩码标记哪些属性被包含。

#### `YamaEngine.Network.PropertyMetadata`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PropertyInfo Info = null!` | 360 |  |
| `ReplicatedAttribute Attribute = null!` | 361 |  |
| `int Index` | 362 |  |
| `void SerializeObject(object obj, NetworkWriterReal writer)` | 369 | summary> |
| `void DeserializeObject(object obj, NetworkReaderReal reader)` | 400 | summary> |
| `PropertyMetadata[] GetMetadata(Type type)` | 419 | summary>获取对象的复制属性元数据 (带缓存, 按优先级排序)。</summary> |
| `int EstimateObjectSize(object obj)` | 462 | summary>估算对象序列化后的字节大小。</summary> |

#### `YamaEngine.Network.DeltaSerializer`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:481`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 增量序列化器: 只发送变化的属性 (基于上次同步值)。 / 支持浮点阈值和 32-bit 位掩码优化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeltaSerializer()` | 487 |  |
| `bool SerializeDelta(object obj, ulong objectId, NetworkWriterReal writer)` | 505 | summary> |
| `void DeserializeDelta(object obj, NetworkReaderReal reader)` | 563 | summary> |
| `void ClearObject(ulong objectId)` | 569 | summary>清除指定对象的所有增量记录。</summary> |
| `void ClearAll()` | 585 | summary>清除所有增量记录。</summary> |

#### `YamaEngine.Network.ReplicationEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:599`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>复制队列条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong ObjectId` | 601 |  |
| `object? Object` | 602 |  |
| `double Score;          // 优先级分数 (越高越优先)` | 603 |  |
| `int EstimatedSize;     // 估计序列化大小` | 604 |  |
| `System.Net.IPEndPoint? Target` | 605 |  |

#### `YamaEngine.Network.ReplicationPriorityQueue`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:612`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 复制优先级队列: 基于最大堆实现。 / 支持带宽预算: 每帧固定带宽, 按优先级分配, 超出预算的低优先级推迟。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetBandwidthBudget(int bytesPerFrame)` | 620 | summary>设置每帧带宽预算 (字节)。</summary> |
| `int Count` | 626 | summary>当前队列中的条目数。</summary> |
| `int UsedBandwidth` | 629 | summary>已使用的带宽 (字节)。</summary> |
| `int RemainingBandwidth` | 632 | summary>剩余带宽 (字节)。</summary> |
| `void Enqueue(ReplicationEntry entry)` | 635 | summary>入队: 添加到堆末尾, 向上冒泡。</summary> |
| `bool TryDequeue(out ReplicationEntry entry)` | 654 | summary> |
| `void ResetBandwidth()` | 688 | summary>重置带宽计数器 (每帧开始调用)。</summary> |
| `void Clear()` | 694 | summary>清空队列。</summary> |

#### `YamaEngine.Network.NetworkObjectReplicator`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationReal.cs:754`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象复制器: 每帧收集脏对象, 按优先级排序, / 在带宽预算内序列化并发送到相关连接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalBytesSent` | 790 |  |
| `long TotalObjectsSynced` | 791 |  |
| `NetworkObjectReplicator(UDPTransportReal? transport = null)` | 795 |  |
| `void RegisterObject(ulong objectId, object obj)` | 804 | summary>注册网络对象。</summary> |
| `void UnregisterObject(ulong objectId)` | 817 | summary>注销网络对象。</summary> |
| `bool TryGetObject(ulong objectId, out object? obj)` | 830 | summary>查找网络对象。</summary> |
| `void SetSpawnFactory(Func<ulong, string, object> factory)` | 839 | summary>设置对象生成工厂 (接收端用)。</summary> |
| `void AddConnection(System.Net.IPEndPoint endpoint)` | 845 | summary>添加需要同步的连接。</summary> |
| `void RemoveConnection(System.Net.IPEndPoint endpoint)` | 857 | summary>移除连接。</summary> |
| `void SetViewerPosition(Vector3 position)` | 868 | summary>设置观察者位置 (用于距离优先级计算)。</summary> |
| `void SetBandwidthBudget(int bytesPerFrame)` | 874 | summary>设置每帧带宽预算。</summary> |
| `void SetInterestGraph(ReplicationGraphReal graph)` | 881 | summary>设置兴趣管理图 (ReplicationGraph)。为 null 时回退为广播到所有连接。</summary> |
| `ReplicationGraphReal GetInterestGraph()` | 887 | summary>获取当前兴趣管理图。</summary> |
| `void TickReplication(double dt)` | 901 | summary> |
| `void ReceiveReplication(NetworkReaderReal reader, System.Net.IPEndPoint connection)` | 1053 | summary> |

### 源文件 `YamaEngine/Network/NetworkReplicationSystem.cs`

该文件 1951 行；下列 13 个类型声明。
文件级 using（6）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Reflection`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Network.ReplicationPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 复制优先级 / /summary>

#### `YamaEngine.Network.NetworkPropertyAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:49`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplicationMode Mode` | 52 | summary>复制模式</summary> |
| `ReplicationPriority Priority` | 55 | summary>优先级</summary> |
| `ReplicationCondition Condition` | 58 | summary>同步条件</summary> |
| `float Threshold` | 61 | summary>变化阈值(浮点数比较用)</summary> |
| `bool Reliable` | 64 | summary>是否在通道0(可靠)</summary> |
| `int ChannelId` | 67 | summary>通道ID</summary> |

#### `YamaEngine.Network.NetworkObjectAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:75`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort TypeId` | 78 | summary>对象类型ID(必须唯一)</summary> |
| `bool RelevanceByDistance` | 81 | summary>是否在玩家附近才同步</summary> |
| `float RelevanceDistance` | 84 | summary>相关性距离</summary> |
| `bool AlwaysRelevant` | 87 | summary>是否总是相关</summary> |

#### `YamaEngine.Network.INetworkObject`

- 类别：`public interface`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象接口 / 所有需要网络同步的对象都要实现这个接口

#### `YamaEngine.Network.NetworkObjectBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:128`
- 继承/泛型尾缀：`: INetworkObject`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象基类 / 提供默认实现

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint NetworkId` | 130 |  |
| `abstract ushort TypeId` | 131 |  |
| `bool IsServer` | 132 |  |
| `int OwnerConnectionId` | 133 |  |
| `bool IsInitialized` | 134 |  |
| `virtual void OnNetworkSpawn()` | 136 |  |
| `virtual void OnNetworkDespawn()` | 137 |  |
| `virtual void NetworkSerialize(NetworkWriter writer)` | 139 |  |
| `virtual void NetworkDeserialize(NetworkReader reader)` | 140 |  |

#### `YamaEngine.Network.PropertyMetadata`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 属性元数据 / 描述一个需要同步的属性

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PropertyInfo PropertyInfo` | 150 | summary>属性信息</summary> |
| `NetworkPropertyAttribute Attribute` | 153 | summary>网络属性配置</summary> |
| `object? LastSyncedValue` | 156 | summary>上次同步的值</summary> |
| `long LastSyncTime` | 159 | summary>上次同步的时间</summary> |
| `bool IsInitialSync` | 162 | summary>是否是初始同步</summary> |
| `int PropertyIndex` | 165 | summary>属性索引</summary> |

#### `YamaEngine.Network.NetworkObjectMetadata`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象元数据 / 描述一个网络对象类型

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type Type` | 175 | summary>类型</summary> |
| `ushort TypeId` | 178 | summary>类型ID</summary> |
| `NetworkObjectAttribute Attribute` | 181 | summary>网络对象属性</summary> |
| `List<PropertyMetadata> Properties` | 184 | summary>需要同步的属性列表</summary> |
| `Func<INetworkObject> Factory` | 187 | summary>工厂函数</summary> |
| `bool RelevanceByDistance` | 190 | summary>是否按距离相关性</summary> |
| `float RelevanceDistance` | 193 | summary>相关性距离</summary> |

#### `YamaEngine.Network.NetworkObjectInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络对象实例信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `INetworkObject Object` | 202 | summary>对象</summary> |
| `NetworkObjectMetadata Metadata` | 205 | summary>元数据</summary> |
| `Dictionary<int, object?> PropertyValueCache` | 208 | summary>属性值缓存</summary> |
| `long LastFullSyncTime` | 211 | summary>上次全量同步时间</summary> |
| `HashSet<int> RelevantConnections` | 214 | summary>相关连接集合</summary> |
| `System.Numerics.Vector3 Position` | 217 | summary>对象位置(用于相关性判断)</summary> |
| `bool IsDestroyed` | 220 | summary>是否被销毁</summary> |
| `DateTime CreateTime` | 223 | summary>创建时间</summary> |

#### `YamaEngine.Network.NetworkWriter`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络写入器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NetworkWriter(int initialCapacity = 1024)` | 235 |  |
| `int Position` | 242 |  |
| `int Length` | 243 |  |
| `byte[] Buffer` | 244 |  |
| `byte[] Data` | 247 |  |
| `void WriteInt(int value)` | 248 |  |
| `void WriteUInt(uint value)` | 249 |  |
| `void WriteShort(short value)` | 250 |  |
| `void WriteUShort(ushort value)` | 251 |  |
| `void WriteFloat(float value)` | 252 |  |
| `void WriteLong(long value)` | 253 |  |
| `void WriteULong(ulong value)` | 254 |  |
| `void EnsureCapacity(int needed)` | 256 |  |
| `void WriteByte(byte value)` | 269 |  |
| `void WriteBytes(byte[] data, int offset, int count)` | 276 |  |
| `void WriteInt32(int value)` | 284 |  |
| `void WriteUInt32(uint value)` | 292 |  |
| `void WriteInt16(short value)` | 300 |  |
| `void WriteUInt16(ushort value)` | 308 |  |
| `void WriteSingle(float value)` | 316 |  |
| `void WriteDouble(double value)` | 324 |  |
| `void WriteBool(bool value)` | 332 |  |
| `void WriteString(string value)` | 337 |  |
| `void WriteBytes(byte[] data)` | 351 | summary>写入整个字节数组 (从 0 开始)。</summary> |
| `void WriteSByte(sbyte value)` | 355 | summary>写入有符号字节。</summary> |
| `void WriteVector4(System.Numerics.Vector4 value)` | 359 | summary>写入四维向量。</summary> |
| `void WriteTransform(NumericTransform value)` | 368 | summary>写入变换 (位置 + 旋转 + 缩放)。</summary> |
| `void WriteVector3(System.Numerics.Vector3 value)` | 375 |  |
| `void WriteVector2(System.Numerics.Vector2 value)` | 382 |  |
| `void WriteQuaternion(System.Numerics.Quaternion value)` | 388 |  |
| `void WriteByteArray(byte[] data)` | 396 |  |
| `byte[] ToArray()` | 407 |  |
| `void Reset()` | 414 |  |

#### `YamaEngine.Network.NetworkReader`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络读取器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NetworkReader(byte[] data, int offset = 0, int length = -1)` | 430 |  |
| `int Position` | 437 |  |
| `int Remaining` | 438 |  |
| `byte ReadByte()` | 440 |  |
| `byte[] ReadBytes(int count)` | 446 |  |
| `int ReadInt32()` | 459 |  |
| `uint ReadUInt32()` | 469 |  |
| `short ReadInt16()` | 477 |  |
| `ushort ReadUInt16()` | 485 |  |
| `float ReadSingle()` | 493 |  |
| `double ReadDouble()` | 501 |  |
| `bool ReadBool()` | 509 |  |
| `string ReadString()` | 514 |  |
| `sbyte ReadSByte()` | 523 | summary>读取有符号字节。</summary> |
| `System.Numerics.Vector4 ReadVector4()` | 527 | summary>读取四维向量。</summary> |
| `NumericTransform ReadTransform()` | 533 | summary>读取变换 (位置 + 旋转 + 缩放)。</summary> |
| `System.Numerics.Vector3 ReadVector3()` | 541 |  |
| `System.Numerics.Vector2 ReadVector2()` | 546 |  |
| `System.Numerics.Quaternion ReadQuaternion()` | 551 |  |
| `byte[]? ReadByteArray()` | 556 |  |
| `int ReadInt()` | 564 |  |
| `uint ReadUInt()` | 565 |  |
| `short ReadShort()` | 566 |  |
| `ushort ReadUShort()` | 567 |  |
| `float ReadFloat()` | 568 |  |
| `long ReadLong()` | 569 |  |
| `ulong ReadULong()` | 576 |  |

#### `YamaEngine.Network.ReplicationMessageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:588`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 同步消息类型 / /summary>

#### `YamaEngine.Network.NetworkReplicationSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:610`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络复制系统 / 负责对象的创建/销毁同步和属性同步

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<INetworkObject>? OnObjectSpawned` | 667 | summary>对象被创建时触发</summary> |
| `event Action<INetworkObject>? OnObjectDespawned` | 670 | summary>对象被销毁时触发</summary> |
| `event Action<uint, int, object?>? OnPropertyChanged` | 673 | summary>属性更新时触发</summary> |
| `NetworkReplicationSystem(NetworkTransportLayer transport)` | 677 |  |
| `void RegisterType<T>() where T : INetworkObject, new()` | 698 | summary> |
| `void SetServerMode(bool isServer)` | 746 | summary> |
| `void SetLocalConnectionId(int connectionId)` | 754 | summary> |
| `void Start()` | 764 | summary> |
| `void Stop()` | 779 | summary> |
| `T Spawn<T>() where T : INetworkObject, new()` | 792 | summary> |
| `T Spawn<T>(int ownerConnectionId) where T : INetworkObject, new()` | 802 | summary> |
| `void Despawn(uint networkId)` | 867 | summary> |
| `INetworkObject? GetObject(uint networkId)` | 900 | summary> |
| `List<INetworkObject> GetAllObjects()` | 915 | summary> |
| `List<T> GetObjectsOfType<T>() where T : INetworkObject` | 934 | summary> |
| `void MarkDirty(uint networkId, int propertyIndex)` | 967 | summary> |
| `void MarkAllDirty(uint networkId)` | 999 | summary> |
| `void RegisterPropertyCallback(uint networkId, int propertyIndex, Action<object?> callback)` | 1019 | summary> |
| `void ChangeOwnership(uint networkId, int newOwnerId)` | 1662 | summary> |
| `long TotalObjectsSpawned` | 1871 |  |
| `long TotalObjectsDespawned` | 1872 |  |
| `long TotalPropertyUpdates` | 1873 |  |
| `long TotalBytesSynced` | 1874 |  |
| `string GetStatisticsReport()` | 1879 | summary> |
| `void Dispose()` | 1902 |  |
| `virtual void Dispose(bool disposing)` | 1908 |  |

#### `YamaEngine.Network.PropertyUpdate`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Network/NetworkReplicationSystem.cs:1944`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 属性更新信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint NetworkId` | 1946 |  |
| `int PropertyIndex` | 1947 |  |
| `object? Value` | 1948 |  |
| `long Timestamp` | 1949 |  |

### 源文件 `YamaEngine/Network/NetworkSerializationReal.cs`

该文件 1271 行；下列 6 个类型声明。
文件级 using（8）：`System`, `System.Buffers`, `System.Buffers.Binary`, `System.IO`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.Network.NetworkSerializationWriter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSerializationReal.cs:36`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：48
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 高性能网络二进制写入器。支持写入到 byte[] 缓冲区, / 具备自动扩容、预分配和 ArrayPool 租用能力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Position` | 47 | summary>当前写入位置。</summary> |
| `int Length` | 50 | summary>当前已写入的数据长度。</summary> |
| `int Capacity` | 53 | summary>缓冲区总容量。</summary> |
| `byte[] ToArray()` | 56 | summary>获取已写入的数据数组副本。</summary> |
| `byte[] Buffer` | 65 | summary>获取缓冲区引用 (注意: 长度需使用 Length)。</summary> |
| `ReadOnlySpan<byte> AsSpan()` | 68 | summary>获取已写入数据的 Span。</summary> |
| `ReadOnlyMemory<byte> AsMemory()` | 71 | summary>获取已写入数据的 Memory。</summary> |
| `NetworkSerializationWriter(int capacity = DefaultInitialCapacity)` | 74 | summary>创建指定初始容量的写入器 (从 ArrayPool 租用缓冲区)。</summary> |
| `NetworkSerializationWriter(byte[] buffer, int offset = 0)` | 84 | summary>使用外部缓冲区创建写入器 (不使用 ArrayPool)。</summary> |
| `void CopyTo(System.IO.Stream stream)` | 94 | summary>将写入器内容写入目标流。</summary> |
| `void WriteByte(byte value)` | 106 |  |
| `void WriteSByte(sbyte value)` | 114 |  |
| `void WriteUInt16(ushort value)` | 122 |  |
| `void WriteInt16(short value)` | 131 |  |
| `void WriteUInt32(uint value)` | 140 |  |
| `void WriteInt32(int value)` | 149 |  |
| `void WriteUInt64(ulong value)` | 158 |  |
| `void WriteInt64(long value)` | 167 |  |
| `void WriteFloat(float value)` | 176 |  |
| `void WriteDouble(double value)` | 185 |  |
| `void WriteBool(bool value)` | 194 |  |
| `void WriteString(string value)` | 203 | summary>写入字符串 (4 字节 Int32 长度前缀 + UTF-8 字节，与 NetworkReaderReal.ReadString 配对)。</summary> |
| `void WriteFixedString(string value, int fixedByteLength)` | 215 | summary>写入固定长度的字符串 (不足补零, 超出截断)。</summary> |
| `void WriteVector2(Vector2 v)` | 237 |  |
| `void WriteVector3(Vector3 v)` | 245 |  |
| `void WriteVector4(Vector4 v)` | 254 |  |
| `void WriteQuaternion(Quaternion q)` | 264 |  |
| `void WriteColor(byte r, byte g, byte b, byte a)` | 274 |  |
| `void WriteColor(Vector4 color)` | 284 | summary>写入 Color32 (从 Vector4, 分量 0~1 映射到 0~255)。</summary> |
| `void WriteBytes(byte[] data)` | 296 | summary>写入字节数组 (4 字节 Int32 长度前缀 + 数据，与 NetworkReaderReal.ReadBytes 配对)。</summary> |
| `void WriteBytes(byte[] data, int offset, int count)` | 308 | summary>写入字节数组片段 (VarInt长度前缀 + 数据)。</summary> |
| `void WriteFixedBytes(byte[] data, int count)` | 315 | summary>写入固定长度字节数据 (无长度前缀)。</summary> |
| `void WriteRawBytes(byte[] data, int offset, int count)` | 330 |  |
| `void WriteRawBytes(ReadOnlySpan<byte> data)` | 340 | summary>写入只读 Span 的原始字节。</summary> |
| `void WriteBits(uint value, int bits)` | 354 | summary>写入指定位数的数据 (位打包模式)。</summary> |
| `void WriteBit(bool value)` | 375 | summary>写入单个布尔位 (1位)。</summary> |
| `void FlushBits()` | 390 | summary>将位缓冲区对齐到字节边界 (丢弃剩余位)。</summary> |
| `void WriteUInt16BE(ushort value)` | 404 |  |
| `void WriteInt16BE(short value)` | 413 |  |
| `void WriteUInt32BE(uint value)` | 422 |  |
| `void WriteInt32BE(int value)` | 431 |  |
| `void WriteUInt64BE(ulong value)` | 440 |  |
| `void WriteInt64BE(long value)` | 449 |  |
| `void Reserve(int additionalBytes)` | 459 | summary>预分配空间 (提前保证容量)。</summary> |
| `void Skip(int count)` | 488 | summary>跳过指定字节数 (填充零)。</summary> |
| `void WriteInt32At(int offset, int value)` | 496 | summary>在指定偏移处写入 Int32 (不影响当前 Position)。</summary> |
| `void Reset()` | 504 | summary>重置写入器 (清零位置, 保留缓冲区)。</summary> |
| `void Dispose()` | 512 | summary>释放资源, 归还 ArrayPool。</summary> |

#### `YamaEngine.Network.VarIntUtility`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationReal.cs:544`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / VarInt 变长整数编码工具。兼容 Protocol Buffers VarInt 格式。 / 每字节使用 7 位存数据 + 1 位继续标志 (MSB)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void WriteVarInt(NetworkSerializationWriter writer, uint value)` | 548 |  |
| `static uint ReadVarInt(NetworkReaderReal reader)` | 567 |  |
| `static void WriteSignedVarInt(NetworkSerializationWriter writer, int value)` | 586 |  |
| `static int ReadSignedVarInt(NetworkReaderReal reader)` | 595 |  |
| `static void WriteVarInt64(NetworkSerializationWriter writer, ulong value)` | 603 | summary>写入64位无符号 VarInt。</summary> |
| `static ulong ReadVarInt64(NetworkReaderReal reader)` | 621 | summary>读取64位无符号 VarInt。</summary> |
| `static void WriteSignedVarInt64(NetworkSerializationWriter writer, long value)` | 639 | summary>写入64位有符号 VarInt (ZigZag + VarInt)。</summary> |
| `static long ReadSignedVarInt64(NetworkReaderReal reader)` | 646 | summary>读取64位有符号 VarInt (VarInt + ZigZag 解码)。</summary> |
| `static int ComputeVarIntSize(uint value)` | 654 |  |
| `static int ComputeSignedVarIntSize(int value)` | 665 |  |
| `static int ComputeVarInt64Size(ulong value)` | 671 | summary>计算64位 VarInt 编码所需字节数。</summary> |

#### `YamaEngine.Network.FloatQuantizationUtility`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationReal.cs:694`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 浮点量化/反量化工具。提供任意位宽的浮点压缩, / 以及 Vector3 独立分量量化和 Quaternion SmallestThree 量化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static uint QuantizeFloat(float value, float min, float max, int bits)` | 702 | summary>量化浮点值到 N 位整数。</summary> |
| `static float DequantizeFloat(uint quantized, float min, float max, int bits)` | 724 | summary>反量化 N 位整数为浮点值。</summary> |
| `static (uint x, uint y, uint z) QuantizeVector3(Vector3 v, float min, float max, int bitsPerComponent)` | 743 | summary>量化 Vector3 三个分量 (独立量化每个分量)。</summary> |
| `static Vector3 DequantizeVector3(uint qx, uint qy, uint qz, float min, float max, int bitsPerComponent)` | 752 | summary>反量化 Vector3 (独立反量化每个分量)。</summary> |
| `static void WriteQuantizedVector3(NetworkSerializationWriter writer, Vector3 v, float min, float max, int bitsPerComponent)` | 761 | summary>将量化后的 Vector3 写入写入器。</summary> |
| `static Vector3 ReadQuantizedVector3(NetworkReaderReal reader, float min, float max, int bitsPerComponent)` | 769 | summary>从读取器读取量化 Vector3。</summary> |
| `static (byte largestAxis, bool isNegated, uint a, uint b, uint c) QuantizeQuaternion(Quaternion q, int bits)` | 785 | summary> |
| `static Quaternion DequantizeQuaternion(byte largestAxis, bool isNegated, uint a, uint b, uint c, int bits)` | 830 | summary> |
| `static void WriteQuantizedQuaternion(NetworkSerializationWriter writer, Quaternion q, int bits)` | 852 | summary>将量化后的 Quaternion 写入写入器。</summary> |
| `static Quaternion ReadQuantizedQuaternion(NetworkReaderReal reader, int bits)` | 863 | summary>从读取器读取量化 Quaternion。</summary> |

#### `YamaEngine.Network.CRC32Utility`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationReal.cs:882`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / CRC32 校验工具。使用 IEEE 802.3 标准多项式 (0xEDB88320 反转形式), / 查表法实现, 支持增量和全量计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsTableReady` | 891 | summary>是否已初始化表。</summary> |
| `static uint ComputeCRC32(byte[] data, int offset = 0, int count = -1)` | 917 |  |
| `static uint ComputeCRC32(ReadOnlySpan<byte> data)` | 937 |  |
| `static uint ComputeCRC32Incremental(uint previousCRC, byte[] data, int offset, int count)` | 956 |  |
| `static uint AppendByte(uint crc, byte b)` | 976 |  |
| `static uint Finalize(uint intermediateCRC)` | 983 |  |
| `static bool VerifyCRC32(byte[] data, int offset, int count, uint expectedCRC)` | 995 |  |
| `static bool VerifyCRC32(ReadOnlySpan<byte> data, uint expectedCRC)` | 1002 |  |

#### `YamaEngine.Network.BitWriter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSerializationReal.cs:1016`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 位写入器。将数据以位为单位紧凑写入到字节数组。 / 用于网络数据极致压缩场景 (如: 布尔1位, 枚举最小位, 小整数)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BitPosition` | 1024 | summary>当前位位置。</summary> |
| `int BytePosition` | 1027 | summary>当前字节位置 (含未满字节)。</summary> |
| `int TotalBits` | 1030 | summary>总写入位数。</summary> |
| `BitWriter(int initialCapacityBytes = 64)` | 1032 |  |
| `void WriteBool(bool value)` | 1042 |  |
| `void WriteUInt(uint value, int bits)` | 1053 | summary>写入指定位数的无符号整数。</summary> |
| `void WriteInt(int value, int bits)` | 1070 | summary>写入指定位数的有符号整数。</summary> |
| `void WriteQuantizedFloat(float value, float min, float max, int bits)` | 1076 | summary>写入量化浮点。</summary> |
| `void PadToByte()` | 1083 | summary>对齐到字节边界。</summary> |
| `void WriteRawBytes(byte[] data, int offset, int count)` | 1091 | summary>写入原始字节 (必须已对齐到字节边界)。</summary> |
| `byte[] ToArray()` | 1108 | summary>获取已写入数据的字节数组副本。</summary> |
| `ReadOnlySpan<byte> AsSpan()` | 1117 | summary>获取已写入数据的 Span。</summary> |
| `void Reset()` | 1139 | summary>重置。</summary> |
| `void Dispose()` | 1144 |  |

#### `YamaEngine.Network.BitReader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSerializationReal.cs:1156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 位读取器。从位流中读取紧凑编码的数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BitPosition` | 1163 | summary>当前位位置。</summary> |
| `bool HasMore` | 1166 | summary>是否还有更多数据。</summary> |
| `int RemainingBits` | 1169 | summary>剩余位数。</summary> |
| `BitReader(byte[] data)` | 1171 |  |
| `BitReader(byte[] data, int bitOffset)` | 1178 |  |
| `bool ReadBool()` | 1187 |  |
| `uint ReadUInt(int bits)` | 1196 | summary>读取指定位数的无符号整数。</summary> |
| `int ReadInt(int bits)` | 1213 | summary>读取指定位数的有符号整数。</summary> |
| `float ReadQuantizedFloat(float min, float max, int bits)` | 1227 | summary>读取量化浮点。</summary> |
| `float ReadFloat()` | 1234 | summary>读取32位浮点 (直接读取32位)。</summary> |
| `void PadToByte()` | 1241 | summary>对齐到字节边界。</summary> |
| `byte[] ReadRawBytes(int count)` | 1249 | summary>读取原始字节。</summary> |
| `void Seek(int bitPosition)` | 1266 | summary>设置位位置。</summary> |

### 源文件 `YamaEngine/Network/NetworkSerializationSystem.cs`

该文件 831 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.Network.INetworkSerializable`

- 类别：`public interface`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络序列化接口。实现此接口的类型可自定义网络序列化/反序列化逻辑。 / /summary>

#### `YamaEngine.Network.BitPacker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 位级写入器。将数据以位为单位紧凑写入, 显著降低网络带宽占用。 / 支持: 布尔1位, 枚举最小位, 整数可变长度, 浮点量化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BitPosition` | 56 | summary>当前位位置。</summary> |
| `int BytePosition` | 59 | summary>当前字节位置。</summary> |
| `int TotalBits` | 62 | summary>总位数。</summary> |
| `BitPacker(int capacityBytes = 256)` | 64 |  |
| `byte[] GetBuffer(int outByteCount)` | 71 | summary>获取缓冲区 (包含已写入的数据)。</summary> |
| `byte[] Buffer` | 79 | summary>获取完整缓冲区引用。</summary> |
| `void WriteBool(bool value)` | 84 | summary>写入1位布尔值。</summary> |
| `void WriteUInt(uint value, int bits)` | 95 | summary>写入指定位数的无符号整数。</summary> |
| `void WriteInt(int value, int bits)` | 112 | summary>写入有符号整数。</summary> |
| `void WriteEnum<T>(T value) where T : Enum` | 118 | summary>写入枚举 (使用最小位数)。</summary> |
| `void WriteQuantizedFloat(float value, float min, float max, int bits)` | 128 | summary>写入量化浮点 (指定位宽)。</summary> |
| `void WriteFloat(float value)` | 138 | summary>写入普通浮点 (32位)。</summary> |
| `void WritePadToByte()` | 144 | summary>写入字节对齐填充 (跳到下一个字节边界)。</summary> |
| `void WriteBytes(byte[] data, int offset, int count)` | 152 | summary>写入原始字节 (必须是字节对齐的)。</summary> |
| `void Reset()` | 171 | summary>重置。</summary> |

#### `YamaEngine.Network.BitUnpacker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 位级读取器。从位流中读取紧凑编码的数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BitPosition` | 184 | summary>当前位位置。</summary> |
| `bool HasMore` | 187 | summary>是否还有更多数据。</summary> |
| `BitUnpacker(byte[] data)` | 189 |  |
| `BitUnpacker(byte[] data, int bitOffset)` | 195 |  |
| `bool ReadBool()` | 205 | summary>读取1位布尔值。</summary> |
| `uint ReadUInt(int bits)` | 213 | summary>读取指定位数的无符号整数。</summary> |
| `int ReadInt(int bits)` | 229 | summary>读取有符号整数。</summary> |
| `T ReadEnum<T>(int maxValues) where T : Enum` | 235 | summary>读取枚举。</summary> |
| `float ReadQuantizedFloat(float min, float max, int bits)` | 243 | summary>读取量化浮点。</summary> |
| `float ReadFloat()` | 252 | summary>读取32位浮点。</summary> |
| `void PadToByte()` | 259 | summary>跳到下一个字节边界。</summary> |
| `byte[] ReadBytes(int count)` | 267 | summary>读取原始字节。</summary> |

#### `YamaEngine.Network.VarInt`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:295`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 变长整数编码器/解码器。小值使用更少的字节, 节省带宽。 / 编码规则 (类似 Protocol Buffers VarInt):

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Write(NetworkWriter writer, uint value)` | 298 | summary>编码无符号整数到写入器。</summary> |
| `static uint ReadUInt(NetworkReader reader)` | 311 | summary>从读取器解码无符号整数。</summary> |
| `static void WriteSigned(NetworkWriter writer, int value)` | 327 | summary>编码有符号整数 (ZigZag 编码)。</summary> |
| `static int ReadInt(NetworkReader reader)` | 333 | summary>解码有符号整数 (ZigZag 解码)。</summary> |
| `static void WriteLong(NetworkWriter writer, ulong value)` | 340 | summary>编码64位变长整数。</summary> |
| `static ulong ReadULong(NetworkReader reader)` | 353 | summary>解码64位变长整数。</summary> |

#### `YamaEngine.Network.FloatQuantizer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 浮点量化工具集。提供各种精度级别的浮点压缩。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte Quantize8(float value, float min, float max)` | 379 | summary>量化 float 到 8 位 (低精度, 适合不重要的值)。</summary> |
| `static float Dequantize8(byte quantized, float min, float max)` | 386 | summary>反量化 8 位到 float。</summary> |
| `static ushort Quantize16(float value, float min, float max)` | 392 | summary>量化 float 到 16 位 (中等精度, 适合位置/旋转)。</summary> |
| `static float Dequantize16(ushort quantized, float min, float max)` | 399 | summary>反量化 16 位到 float。</summary> |
| `static void QuantizeVector3_16(Vector3 v, float range,` | 405 | summary>量化 Vector3 到 16 位/分量 (假设范围 -500~500)。</summary> |
| `static Vector3 DequantizeVector3_16(ushort x, ushort y, ushort z, float range)` | 414 | summary>反量化 Vector3 16位。</summary> |
| `static void QuantizeQuaternion_Smallest3(Quaternion q,` | 426 | summary> |
| `static Quaternion DequantizeQuaternion_Smallest3(` | 457 | summary>从最小旋转表示重建 Quaternion。</summary> |

#### `YamaEngine.Network.NetworkCRC32`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / CRC32 校验。用于网络消息完整性验证。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static uint Compute(byte[] data, int offset = 0, int count = -1)` | 509 | summary>计算字节序列的 CRC32 值。</summary> |
| `static void WriteToWriter(NetworkWriter writer, byte[] data, int offset, int count)` | 521 | summary>将 CRC32 写入写入器 (4字节, 小端)。</summary> |
| `static bool Verify(NetworkReader reader, byte[] data, int offset, int count)` | 528 | summary>从读取器读取 CRC32 并验证。</summary> |
| `static uint Append(uint currentCRC, byte value)` | 536 | summary>计算追加 CRC32。</summary> |

#### `YamaEngine.Network.MessageFragmenter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 消息分片器。将大消息自动拆分为多个小片段发送, / 接收端按消息 ID 重组。支持超时重传。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxFragmentSize` | 553 | summary>最大分片大小 (字节)。</summary> |
| `int FragmentTimeoutMs` | 556 | summary>分片超时 (毫秒)。</summary> |
| `int MaxPendingMessages` | 559 | summary>最大同时重组的消息数。</summary> |
| `List<byte[]> Fragment(byte[] message, int length)` | 584 | summary> |
| `byte[]? ProcessFragment(byte[] packet, int length)` | 628 | summary> |
| `void CleanupTimeouts()` | 704 | summary>清理超时的分片消息。</summary> |
| `int PendingCount` | 717 | summary>获取待重组消息数。</summary> |
| `ushort MessageId` | 721 |  |
| `int TotalFragments` | 722 |  |
| `byte[][] ReceivedFragments = null!` | 723 |  |
| `bool[] ReceivedBitmap = null!` | 724 |  |
| `DateTime CreateTime` | 725 |  |

#### `YamaEngine.Network.NetworkByteOrder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/NetworkSerializationSystem.cs:748`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络字节序工具。网络传输使用大端序 (Big-Endian), / 本机可能使用小端序 (Little-Endian)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly bool IsLittleEndian = BitConverter.IsLittleEndian` | 751 | summary>当前系统是否为小端序。</summary> |
| `static short HostToNetwork(short value)` | 754 | summary>将主机字节序转换为网络字节序 (大端)。</summary> |
| `static short NetworkToHost(short value)` | 761 | summary>将网络字节序转换为主机字节序。</summary> |
| `static ushort HostToNetwork(ushort value)` | 768 | summary>将主机字节序转换为网络字节序 (大端)。</summary> |
| `static ushort NetworkToHost(ushort value)` | 775 | summary>将网络字节序转换为主机字节序。</summary> |
| `static int HostToNetwork(int value)` | 782 | summary>32位主机序转网络序。</summary> |
| `static int NetworkToHost(int value)` | 789 | summary>32位网络序转主机序。</summary> |
| `static long HostToNetwork(long value)` | 796 | summary>64位主机序转网络序。</summary> |
| `static long NetworkToHost(long value)` | 803 | summary>64位网络序转主机序。</summary> |

### 源文件 `YamaEngine/Network/NetworkSessionManager.cs`

该文件 278 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Net`

#### `YamaEngine.Network.SessionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkSessionManager.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>会话状态。</summary>

#### `YamaEngine.Network.NetworkSessionManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSessionManager.cs:40`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络会话管理器。整合传输层连接事件、大厅/房间系统与兴趣图, / 提供端到端的会话生命周期。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SessionState State` | 52 | summary>当前会话状态。</summary> |
| `string? RoomId` | 55 | summary>当前房间 ID (未入房为空)。</summary> |
| `bool IsServer` | 58 | summary>是否服务器端会话。</summary> |
| `int OnlinePlayerCount` | 61 | summary>在线玩家数。</summary> |
| `event Action<int, string>? OnPlayerJoinedSession` | 66 | summary>玩家加入会话 (连接到达) 时触发。</summary> |
| `event Action<int, string>? OnPlayerLeftSession` | 69 | summary>玩家离开会话 (连接断开) 时触发。</summary> |
| `event Action<string>? OnGameStarted` | 72 | summary>游戏开始 (StartGame 成功) 时触发。</summary> |
| `event Action<string>? OnGameEnded` | 75 | summary>游戏结束 (EndGame) 时触发。</summary> |
| `NetworkSessionManager(NetworkTransportLayer? transport = null,` | 86 | summary> |
| `string HandleConnectionConnected(int connectionId, IPEndPoint? endpoint = null, string? playerName = null)` | 113 | summary> |
| `void HandleConnectionDisconnected(int connectionId)` | 137 | summary> |
| `LobbyResult CreateSession(int hostConnectionId, string roomName,` | 166 | summary>创建会话 (房主)。建房并自动加入。</summary> |
| `LobbyResult JoinSession(int clientConnectionId, string roomId,` | 182 | summary>加入会话 (客户端)。</summary> |
| `LobbyResult LeaveRoom(int connectionId)` | 198 | summary>离开当前房间 (保留会话连接)。</summary> |
| `LobbyResult StartGame(int hostConnectionId, bool requireAllReady = false)` | 213 | summary>开始游戏 (房主)。锁定房间并进入 InGame。</summary> |
| `LobbyResult EndGame(int hostConnectionId)` | 228 | summary>结束游戏 (房主)。返回大厅。</summary> |
| `void Heartbeat(int connectionId, float latencyMs = 0f)` | 243 | summary>心跳 (保持连接活跃, 更新延迟)。</summary> |
| `void Update(float deltaTime)` | 250 | summary>逐帧更新 (会话层可扩展: 心跳/超时检查)。</summary> |
| `string? GetPlayerId(int connectionId)` | 256 | summary>获取玩家 ID (未注册返回 null)。</summary> |
| `int GetConnectionId(string playerId)` | 260 | summary>获取连接 ID (未注册返回 -1)。</summary> |
| `bool HasConnection(int connectionId)` | 264 | summary>是否已注册某连接。</summary> |
| `void Dispose()` | 266 |  |

### 源文件 `YamaEngine/Network/NetworkSynchronizer.cs`

该文件 1287 行；下列 7 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Runtime.InteropServices`, `System.Text`, `System.Threading`

#### `YamaEngine.Network.SyncMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 同步模式 / /summary>

#### `YamaEngine.Network.StateFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:41`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`

#### `YamaEngine.Network.ObjectState`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 对象状态 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ObjectId` | 72 | summary>对象ID</summary> |
| `ushort TypeId` | 75 | summary>对象类型ID</summary> |
| `StateFlags ChangedFlags` | 78 | summary>变化标记</summary> |
| `System.Numerics.Vector3 Position` | 81 | summary>位置</summary> |
| `System.Numerics.Quaternion Rotation` | 84 | summary>旋转(四元数)</summary> |
| `System.Numerics.Vector3 Scale` | 87 | summary>缩放</summary> |
| `System.Numerics.Vector3 Velocity` | 90 | summary>速度</summary> |
| `float Health` | 93 | summary>生命值</summary> |
| `float MaxHealth` | 96 | summary>最大生命值</summary> |
| `uint AnimationState` | 99 | summary>动画状态ID</summary> |
| `float AnimationTime` | 102 | summary>动画时间</summary> |
| `Dictionary<string, object> CustomData` | 105 | summary>自定义数据</summary> |
| `byte[] RawData` | 108 | summary>原始字节数据(Delta编码用)</summary> |

#### `YamaEngine.Network.DeltaResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / Delta编码结果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] DeltaData` | 117 | summary>Delta数据</summary> |
| `StateFlags ChangedFlags` | 120 | summary>变化标记</summary> |
| `int DeltaSize` | 123 | summary>Delta大小</summary> |

#### `YamaEngine.Network.SyncStatistics`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 同步统计 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FullSyncCount` | 132 | summary>全量同步次数</summary> |
| `int DeltaSyncCount` | 135 | summary>Delta同步次数</summary> |
| `long FullSyncBytes` | 138 | summary>全量同步总字节</summary> |
| `long DeltaSyncBytes` | 141 | summary>Delta同步总字节</summary> |
| `float AverageFullSize` | 144 | summary>全量平均大小</summary> |
| `float AverageDeltaSize` | 147 | summary>Delta平均大小</summary> |
| `float CompressionRatio` | 150 | summary>压缩率(越小越好)</summary> |
| `int SnapshotSaveCount` | 153 | summary>快照保存次数</summary> |
| `int SnapshotRestoreCount` | 156 | summary>快照恢复次数</summary> |
| `long SnapshotTotalBytes` | 159 | summary>快照总大小</summary> |

#### `YamaEngine.Network.SyncStateSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 同步器状态快照。包含全局时间戳、序列号及各网络对象状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Sequence` | 168 | summary>序列号。</summary> |
| `long Timestamp` | 171 | summary>时间戳(毫秒)。</summary> |
| `double WorldTime` | 174 | summary>世界时间(秒)。</summary> |
| `Dictionary<uint, ObjectState> ObjectStates = new()` | 177 | summary>对象状态表。</summary> |
| `StateFlags ChangedFlags` | 180 | summary>变化标志。</summary> |

#### `YamaEngine.Network.NetworkSynchronizer`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkSynchronizer.cs:187`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络状态同步器 / 负责游戏状态的Delta压缩同步和快照管理

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<uint, ObjectState> OnStateUpdated` | 249 |  |
| `event Action<SyncStateSnapshot> OnSnapshotSaved` | 252 |  |
| `event Action<SyncStateSnapshot> OnSnapshotRestored` | 255 |  |
| `NetworkSynchronizer(NetworkTransportLayer transport)` | 259 |  |
| `void SetSyncMode(SyncMode mode)` | 273 | summary> |
| `void SetSyncInterval(int intervalMs)` | 282 | summary> |
| `void SetFullSyncInterval(int intervalMs)` | 290 | summary> |
| `void SetQuantization(float position, float rotation, float velocity)` | 298 | summary> |
| `void SetStateProvider(Func<Dictionary<uint, ObjectState>> provider)` | 308 | summary> |
| `void SetStateConsumer(Action<Dictionary<uint, ObjectState>> consumer)` | 316 | summary> |
| `void SetServerMode(bool isServer)` | 324 | summary> |
| `void Start()` | 334 | summary> |
| `void Stop()` | 350 | summary> |
| `void UpdateObjectState(uint objectId, ObjectState state)` | 361 | summary> |
| `void UpdateObjectStates(Dictionary<uint, ObjectState> states)` | 373 | summary> |
| `void RemoveObjectState(uint objectId)` | 387 | summary> |
| `Dictionary<uint, ObjectState> GetCurrentState()` | 399 | summary> |
| `ObjectState GetObjectState(uint objectId)` | 410 | summary> |
| `SyncStateSnapshot GetLatestSnapshot()` | 986 | summary> |
| `SyncStateSnapshot GetSnapshotBySequence(uint sequence)` | 1000 | summary> |
| `bool RestoreSnapshot(uint sequence)` | 1020 | summary> |
| `List<SyncStateSnapshot> GetRecentSnapshots(int count = 10)` | 1049 | summary> |
| `byte[] ExportSnapshot(SyncStateSnapshot snapshot)` | 1070 | summary> |
| `SyncStateSnapshot ImportSnapshot(byte[] data)` | 1092 | summary> |
| `SyncStatistics GetStatistics()` | 1220 | summary> |
| `string GetStatisticsReport()` | 1239 | summary> |
| `void Dispose()` | 1256 |  |
| `virtual void Dispose(bool disposing)` | 1262 |  |

### 源文件 `YamaEngine/Network/NetworkTransportLayer.cs`

该文件 2355 行；下列 10 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Net`, `System.Net.Sockets`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Network.PacketPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 数据包优先级 - 高优先级的包优先发送 / /summary>

#### `YamaEngine.Network.NetworkPacket`

- 类别：`public struct`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络数据包结构 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Sequence` | 49 | summary>包序号</summary> |
| `uint AckSequence` | 51 | summary>ACK序号</summary> |
| `uint AckBitfield` | 53 | summary>ACK位域 - 用来批量确认收到的包</summary> |
| `PacketType Type` | 55 | summary>包类型</summary> |
| `PacketPriority Priority` | 57 | summary>优先级</summary> |
| `bool Reliable` | 59 | summary>是否需要可靠传输</summary> |
| `byte[] Payload` | 61 | summary>数据负载</summary> |
| `long Timestamp` | 63 | summary>发送时间戳(毫秒)</summary> |
| `IPEndPoint RemoteEndpoint` | 65 | summary>目标端点</summary> |
| `static NetworkPacket Create(PacketType type, byte[] payload, bool reliable = false)` | 70 | summary> |

#### `YamaEngine.Network.PacketType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:89`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 包类型枚举 / /summary>

#### `YamaEngine.Network.TransportConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 连接配置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransportProtocol Protocol` | 123 | summary>使用的协议</summary> |
| `int Port` | 126 | summary>绑定端口</summary> |
| `int MaxConnections` | 129 | summary>最大连接数</summary> |
| `int SendBufferSize` | 132 | summary>发送缓冲区大小(字节)</summary> |
| `int ReceiveBufferSize` | 135 | summary>接收缓冲区大小(字节)</summary> |
| `int MaxPacketSize` | 138 | summary>最大包大小(字节)</summary> |
| `int HeartbeatInterval` | 141 | summary>心跳间隔(毫秒)</summary> |
| `int ConnectionTimeout` | 144 | summary>连接超时(毫秒)</summary> |
| `int ResendInterval` | 147 | summary>可靠包重发间隔(毫秒)</summary> |
| `int MaxResendCount` | 150 | summary>最大重发次数</summary> |
| `int SlidingWindowSize` | 153 | summary>滑动窗口大小</summary> |
| `bool EnableNagle` | 156 | summary>是否启用Nagle算法</summary> |
| `bool EnableCongestionControl` | 159 | summary>是否启用拥塞控制</summary> |
| `int InitialCongestionWindow` | 162 | summary>初始拥塞窗口</summary> |
| `int MTU` | 165 | summary>MTU大小</summary> |
| `bool EnableIPv6` | 168 | summary>是否启用IPv6</summary> |
| `bool EnableQoS` | 171 | summary>是否启用QoS</summary> |
| `int SendRateLimit` | 174 | summary>发送速率限制(字节/秒, 0=不限制)</summary> |
| `int ReceiveRateLimit` | 177 | summary>接收速率限制(字节/秒, 0=不限制)</summary> |
| `static TransportConfig Default` | 180 | summary>默认配置</summary> |

#### `YamaEngine.Network.ConnectionInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 连接信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConnectionId` | 189 | summary>连接ID</summary> |
| `IPEndPoint RemoteEndpoint` | 192 | summary>远程端点</summary> |
| `ConnectionState State` | 195 | summary>连接状态</summary> |
| `DateTime ConnectTime` | 198 | summary>连接建立时间</summary> |
| `DateTime LastReceiveTime` | 201 | summary>最后收到数据的时间</summary> |
| `DateTime LastSendTime` | 204 | summary>最后发送数据的时间</summary> |
| `uint LocalSequence` | 207 | summary>本地发送序号</summary> |
| `uint RemoteSequence` | 210 | summary>远程发送序号</summary> |
| `uint AckedSequence` | 213 | summary>已确认的远程序号</summary> |
| `uint AckBitfield` | 216 | summary>ACK位域</summary> |
| `float RTT` | 219 | summary>RTT(往返时间, 毫秒)</summary> |
| `float SmoothedRTT` | 222 | summary>平滑RTT</summary> |
| `float RTTVar` | 225 | summary>RTT方差</summary> |
| `float PacketLoss` | 228 | summary>丢包率(0-1)</summary> |
| `long BytesSent` | 231 | summary>发送字节总数</summary> |
| `long BytesReceived` | 234 | summary>接收字节总数</summary> |
| `long PacketsSent` | 237 | summary>发送包总数</summary> |
| `long PacketsReceived` | 240 | summary>接收包总数</summary> |
| `long PacketsLost` | 243 | summary>丢失包总数</summary> |
| `Queue<uint> PendingAcks` | 246 | summary>待确认的可靠包队列</summary> |
| `Dictionary<uint, PendingPacket> UnackedPackets` | 249 | summary>已发送但未确认的可靠包</summary> |
| `HashSet<uint> ReceivedSequences` | 252 | summary>接收到的包序号集合(用于生成ACK位域)</summary> |
| `int CongestionWindow` | 255 | summary>拥塞窗口大小</summary> |
| `int SlowStartThreshold` | 258 | summary>慢启动阈值</summary> |
| `bool InSlowStart` | 261 | summary>是否在慢启动阶段</summary> |
| `int DuplicateAckCount` | 264 | summary>重复ACK计数</summary> |
| `uint LastAckSequence` | 267 | summary>最后收到的ACK序号</summary> |
| `ConnectionInfo(int id, IPEndPoint endpoint)` | 270 | summary>创建连接信息 |

#### `YamaEngine.Network.PendingPacket`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 待确认的数据包(用于可靠传输) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Sequence` | 287 | summary>包序号</summary> |
| `byte[] Data` | 290 | summary>数据</summary> |
| `long FirstSendTime` | 293 | summary>首次发送时间</summary> |
| `long LastSendTime` | 296 | summary>最后发送时间</summary> |
| `int ResendCount` | 299 | summary>重发次数</summary> |
| `PacketType Type` | 302 | summary>包类型</summary> |
| `PacketPriority Priority` | 305 | summary>优先级</summary> |
| `bool Acked` | 308 | summary>是否已确认</summary> |

#### `YamaEngine.Network.ConnectionEventArgs`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:314`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 连接事件参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConnectionId` | 316 |  |
| `IPEndPoint? RemoteEndpoint` | 317 |  |
| `string Reason` | 318 |  |

#### `YamaEngine.Network.PacketReceivedEventArgs`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:324`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 包接收事件参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConnectionId` | 326 |  |
| `NetworkPacket Packet` | 327 |  |

#### `YamaEngine.Network.NetworkTransportLayer`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:334`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络传输层 - 核心类 / 负责底层的网络数据收发

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler<ConnectionEventArgs>? OnConnected` | 428 | summary>新连接建立时触发</summary> |
| `event EventHandler<ConnectionEventArgs>? OnDisconnected` | 431 | summary>连接断开时触发</summary> |
| `event EventHandler<PacketReceivedEventArgs>? OnPacketReceived` | 434 | summary>收到数据包时触发</summary> |
| `event EventHandler<ConnectionEventArgs>? OnConnectionTimedOut` | 437 | summary>连接超时时触发</summary> |
| `NetworkTransportLayer(TransportConfig? config = null)` | 445 | summary> |
| `void StartServer()` | 461 | summary> |
| `void StartClient()` | 503 | summary> |
| `void Stop()` | 540 | summary> |
| `int Connect(string host, int port)` | 626 | summary> |
| `int Connect(IPEndPoint endpoint)` | 648 | summary> |
| `void Disconnect(int connectionId, string reason = "")` | 736 | summary> |
| `void Send(int connectionId, byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | 840 | summary> |
| `void SendTo(IPEndPoint endpoint, byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | 874 | summary> |
| `void Broadcast(byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | 885 | summary> |
| `void BroadcastExcept(int excludeConnectionId, byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | 902 | summary> |
| `ConnectionInfo? GetConnection(int connectionId)` | 2108 | summary> |
| `List<ConnectionInfo> GetAllConnections()` | 2123 | summary> |
| `bool TryReceive(out NetworkPacket packet)` | 2134 | summary> |
| `int ReceiveQueueCount` | 2142 | summary> |
| `int PendingSendCount` | 2147 | summary> |
| `void SetSimulateLossRate(float rate)` | 2165 | summary> |
| `void SetSimulateLatency(int latencyMs, int jitterMs = 0)` | 2174 | summary> |
| `long TotalBytesSent` | 2186 | summary> |
| `long TotalBytesReceived` | 2191 | summary> |
| `long TotalPacketsSent` | 2196 | summary> |
| `long TotalPacketsReceived` | 2201 | summary> |
| `float SendRate` | 2206 | summary> |
| `bool IsRunning` | 2222 | summary> |
| `bool IsServer` | 2227 | summary> |
| `IPEndPoint LocalEndpoint` | 2232 | summary> |
| `string GetStatisticsReport()` | 2237 | summary> |
| `void Dispose()` | 2271 | summary> |
| `virtual void Dispose(bool disposing)` | 2277 |  |

#### `YamaEngine.Network.FragmentAssembler`

- 类别：`internal class`
- 声明位置：`YamaEngine/Network/NetworkTransportLayer.cs:2298`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 分片重组器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FragmentAssembler(int totalFragments)` | 2305 |  |
| `void AddFragment(int index, byte[] data)` | 2318 |  |
| `bool IsComplete` | 2328 |  |
| `byte[]? Assemble()` | 2330 |  |

### 源文件 `YamaEngine/Network/NetworkTransportReal.cs`

该文件 1584 行；下列 5 个类型声明。
文件级 using（10）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Net`, `System.Net.Sockets`, `System.Runtime.CompilerServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Network.TransportChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/NetworkTransportReal.cs:34`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 传输通道类型。每个数据包的第一个字节标识其通道。 / /summary>

#### `YamaEngine.Network.UDPTransportReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportReal.cs:64`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：43
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 真实 UDP 传输层。实现可靠发送 (序列号/ACK/超时重传)、 / 分片重组、多通道复用和简单拥塞控制 (滑动窗口/RTT估计)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MTU` | 145 | summary>当前 MTU (最大传输单元)。</summary> |
| `bool IsRunning` | 148 | summary>是否正在运行。</summary> |
| `int InFlightCount` | 151 | summary>在途包数。</summary> |
| `int CongestionWindow` | 154 | summary>当前拥塞窗口大小。</summary> |
| `double RTOMs` | 157 | summary>当前重传超时 (毫秒)。</summary> |
| `double SRTTMs` | 160 | summary>当前平滑 RTT (毫秒)。</summary> |
| `IPEndPoint? EndPoint` | 166 |  |
| `uint LocalSequence` | 167 |  |
| `uint RemoteSequence` | 168 |  |
| `uint LastAckedSequence` | 169 |  |
| `double LastReceiveTime` | 170 |  |
| `double LastHeartbeatSent` | 171 |  |
| `bool IsConnected` | 172 |  |
| `readonly Dictionary<TransportChannel, uint> LastReceivedSequence = new Dictionary<TransportChannel, uint>()` | 173 |  |
| `readonly Dictionary<TransportChannel, HashSet<uint>> ReceivedAcks = new Dictionary<TransportChannel, HashSet<uint>>()` | 174 |  |
| `readonly Dictionary<TransportChannel, SortedDictionary<uint, byte[]>> ReceiveBuffer = new Dictionary<TransportChannel, SortedDictionary<uint, byte[]>>()` | 175 |  |
| `uint Sequence` | 180 |  |
| `IPEndPoint Remote = null!` | 181 |  |
| `byte[] Data = null!` | 182 |  |
| `double SendTime` | 183 |  |
| `int RetryCount` | 184 |  |
| `TransportChannel Channel` | 185 |  |
| `ulong MessageId` | 190 |  |
| `int TotalFragments` | 191 |  |
| `byte[][] Fragments = null!` | 192 |  |
| `int ReceivedCount` | 193 |  |
| `double FirstReceivedTime` | 194 |  |
| `IPEndPoint Remote = null!` | 195 |  |
| `UDPTransportReal(bool useLossSimulation = false)` | 202 | summary>创建 UDP 传输实例。</summary> |
| `void StartServer(int port)` | 213 | summary> |
| `void StartClient(string remoteHost, int remotePort)` | 228 | summary> |
| `void Receive(Action<IPEndPoint, byte[]> callback)` | 253 | summary> |
| `void OnConnect(Action<IPEndPoint> callback)` | 259 | summary>设置连接回调。</summary> |
| `void OnDisconnect(Action<IPEndPoint> callback)` | 262 | summary>设置断开回调。</summary> |
| `void Send(IPEndPoint remote, byte[] data)` | 526 | summary>发送不可靠数据报。</summary> |
| `void SendReliable(IPEndPoint remote, byte[] data)` | 550 | summary> |
| `void SendSequenced(IPEndPoint remote, byte[] data)` | 588 | summary>发送序列通道数据 (只保留最新)。</summary> |
| `void SendAck(IPEndPoint remote, uint sequence)` | 652 | summary>发送 ACK 确认包。</summary> |
| `void ProcessIncomingAck(IPEndPoint remote, uint sequence)` | 674 | summary> |
| `void ProcessAcks()` | 749 | summary> |
| `void Update(double dt)` | 818 | summary> |
| `void Shutdown()` | 957 | summary>关闭传输, 发送断开通知。</summary> |
| `void Dispose()` | 976 |  |

#### `YamaEngine.Network.TCPTransportReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportReal.cs:992`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 真实 TCP 传输层。实现服务器/客户端模式、 / 消息帧 (4字节长度前缀)、异步收发和 KeepAlive。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TcpClient Client = null!` | 1029 |  |
| `NetworkStream Stream = null!` | 1030 |  |
| `IPEndPoint EndPoint = null!` | 1031 |  |
| `byte[] LengthBuffer = new byte[LengthPrefixSize]` | 1032 |  |
| `Task? ReadTask` | 1033 |  |
| `double LastActivity` | 1034 |  |
| `bool IsConnected` | 1035 |  |
| `bool IsRunning` | 1040 |  |
| `int ConnectionCount` | 1041 |  |
| `void StartServer(int port)` | 1054 | summary> |
| `async Task StartClientAsync(string host, int port)` | 1115 | summary> |
| `void DisconnectClient()` | 1140 | summary>断开客户端连接。</summary> |
| `async Task ReconnectAsync(string host, int port)` | 1150 | summary>重连客户端。</summary> |
| `void Send(IPEndPoint target, byte[] data)` | 1230 | summary>向指定客户端发送消息 (长度前缀帧)。</summary> |
| `void Broadcast(byte[] data)` | 1248 | summary>广播消息到所有连接的客户端 (服务器模式)。</summary> |
| `void Update(double dt)` | 1283 | summary>每帧更新: 心跳检测。</summary> |
| `void Receive(Action<IPEndPoint, byte[]> callback)` | 1368 |  |
| `void OnConnect(Action<IPEndPoint> callback)` | 1369 |  |
| `void OnDisconnect(Action<IPEndPoint> callback)` | 1370 |  |
| `void Shutdown()` | 1375 | summary>停止服务器/客户端。</summary> |
| `void Dispose()` | 1396 |  |

#### `YamaEngine.Network.PacketLossSimulator`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportReal.cs:1410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 丢包模拟器: 可配置丢包率/延迟/抖动/乱序, 用于测试网络代码的健壮性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double LossRate` | 1413 | summary>丢包率 (0~1)。</summary> |
| `double LatencyMs` | 1416 | summary>基础延迟 (毫秒)。</summary> |
| `double JitterMs` | 1419 | summary>抖动 (毫秒), 随机延迟变化范围。</summary> |
| `double ReorderProbability` | 1422 | summary>乱序概率 (0~1)。</summary> |
| `bool ShouldDrop()` | 1431 | summary> |
| `double GetDelayMs()` | 1440 | summary> |
| `bool ShouldReorder()` | 1450 | summary> |
| `void Reset()` | 1456 | summary>重置模拟器状态。</summary> |

#### `YamaEngine.Network.BandwidthThrottler`

- 类别：`public class`
- 声明位置：`YamaEngine/Network/NetworkTransportReal.cs:1474`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 带宽限流器 (令牌桶算法)。 / 算法:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double MaxBytesPerSecond` | 1477 | summary>最大带宽 (字节/秒)。</summary> |
| `double MaxBurstBytes` | 1480 | summary>最大突发量 (字节), 即桶容量。</summary> |
| `BandwidthThrottler(double maxBytesPerSecond, double maxBurstBytes)` | 1489 | summary>创建带宽限流器。</summary> |
| `bool TryConsume(int bytes)` | 1501 | summary> |
| `double GetWaitTimeSeconds(int bytes)` | 1519 | summary> |
| `void Consume(int bytes)` | 1531 | summary>消耗指定字节数 (阻塞直到有足够令牌)。</summary> |
| `void Reset()` | 1556 | summary>重置令牌桶 (填满)。</summary> |
| `double AvailableTokens` | 1566 | summary>当前可用令牌数 (字节)。</summary> |

### 源文件 `YamaEngine/Network/NetworkWriterReal.cs`

该文件 732 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Buffers`, `System.Buffers.Binary`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.Network.NetworkWriterReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/NetworkWriterReal.cs:30`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：54
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 高性能网络二进制写入器。使用 ArrayPool 内存池化, 支持位级打包、 / 量化压缩和集合序列化。默认 64KB 初始容量, 最大 16MB。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Position` | 56 | summary>当前写入位置 (字节)。</summary> |
| `int Length` | 59 | summary>已写入的数据长度 (字节)。</summary> |
| `int Capacity` | 62 | summary>缓冲区总容量。</summary> |
| `int GetRemainingBytes()` | 65 | summary>剩余可用容量 (字节)。</summary> |
| `byte[] Buffer` | 68 | summary>获取内部缓冲区引用 (注意: 有效长度需使用 Length)。</summary> |
| `ReadOnlySpan<byte> AsSpan()` | 71 | summary>获取已写入数据的只读 Span。</summary> |
| `ReadOnlyMemory<byte> AsMemory()` | 74 | summary>获取已写入数据的只读 Memory。</summary> |
| `NetworkWriterReal(int capacity = DefaultInitialCapacity)` | 79 | summary>创建指定初始容量的写入器 (从 ArrayPool 租用缓冲区)。</summary> |
| `NetworkWriterReal(byte[] buffer, int offset = 0)` | 89 | summary>使用外部缓冲区创建写入器 (不使用 ArrayPool)。</summary> |
| `void WriteByte(byte value)` | 104 |  |
| `void WriteSByte(sbyte value)` | 112 |  |
| `void WriteBool(bool value)` | 120 |  |
| `void WriteInt16(short value)` | 128 |  |
| `void WriteUInt16(ushort value)` | 137 |  |
| `void WriteInt32(int value)` | 146 |  |
| `void WriteUInt32(uint value)` | 155 |  |
| `void WriteInt64(long value)` | 164 |  |
| `void WriteUInt64(ulong value)` | 173 |  |
| `void WriteFloat(float value)` | 182 |  |
| `void WriteDouble(double value)` | 191 |  |
| `void WriteString(string value)` | 199 | summary>写入字符串 (4 字节长度前缀 + UTF-8 编码)。</summary> |
| `void WriteBytes(byte[] data)` | 209 | summary>写入字节数组 (4 字节长度前缀 + 数据)。</summary> |
| `void WriteBytes(byte[] data, int offset, int count)` | 221 | summary>写入字节数组片段 (4 字节长度前缀 + 数据)。</summary> |
| `void WriteBytesRaw(byte[] data)` | 229 |  |
| `void WriteRawBytes(ReadOnlySpan<byte> data)` | 237 |  |
| `void WriteRawBytes(byte[] data, int offset, int count)` | 247 |  |
| `void WriteVector2(Vector2 v)` | 262 |  |
| `void WriteVector3(Vector3 v)` | 270 |  |
| `void WriteVector4(Vector4 v)` | 279 |  |
| `void WriteQuaternion(Quaternion q)` | 289 |  |
| `void WriteMatrix4x4(Matrix4x4 m)` | 299 |  |
| `void WriteColor(Vector4 color)` | 309 |  |
| `void WriteBit(bool value)` | 323 |  |
| `void WriteBits(uint value, int bitCount)` | 339 |  |
| `void WriteBitsPacked(uint value)` | 364 | summary> |
| `void WriteBitsPackedSigned(int value)` | 385 | summary> |
| `void FlushBits()` | 393 | summary>刷新位缓冲区, 补 0 到整字节边界。</summary> |
| `void WriteQuantizedFloat(float value, float min, float max, int bitCount)` | 415 | summary> |
| `void WriteQuantizedVector3(Vector3 value, Vector3 min, Vector3 max, int bitsPerComponent)` | 442 | summary> |
| `void WriteCompressedQuaternion(Quaternion q)` | 458 | summary> |
| `void WriteCompressedRotation(Quaternion q)` | 507 | summary> |
| `void WriteArray<T>(T[] array, Action<T> writeFunc)` | 546 | summary>写入数组 (4 字节长度前缀 + 逐元素序列化)。</summary> |
| `void WriteList<T>(List<T> list, Action<T> writeFunc)` | 559 | summary>写入列表 (4 字节长度前缀 + 逐元素序列化)。</summary> |
| `void WriteDictionary<K, V>(Dictionary<K, V> dict, Action<K> writeKey, Action<V> writeValue)` | 572 | summary>写入字典 (4 字节长度前缀 + 逐键值对序列化)。</summary> |
| `byte[] ToArray()` | 593 | summary>获取已写入数据的副本。</summary> |
| `void Reset()` | 602 | summary>重置写入位置 (保留缓冲区)。</summary> |
| `void Clear()` | 610 | summary>清空缓冲区并重置位置。</summary> |
| `int GetPosition()` | 619 | summary>获取当前写入位置。</summary> |
| `void SetPosition(int position)` | 622 | summary>设置写入位置 (用于回写/覆盖)。</summary> |
| `void WriteInt32At(int offset, int value)` | 628 | summary>在指定偏移处写入 Int32 (不影响当前 Position, 用于回填长度)。</summary> |
| `void EnsureCapacity(int additionalBytes)` | 636 | summary>确保缓冲区有足够的剩余容量。</summary> |
| `void Reserve(int additionalBytes)` | 665 | summary>预分配空间。</summary> |
| `void CopyTo(System.IO.Stream stream)` | 668 | summary>将写入器内容写入目标流。</summary> |
| `void Dispose()` | 675 | summary>释放资源, 归还 ArrayPool。</summary> |

### 源文件 `YamaEngine/Network/PropertyReplicationSystem.cs`

该文件 1120 行；下列 14 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Text`, `System.Threading`

#### `YamaEngine.Network.ReplicationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>属性复制模式。</summary>

#### `YamaEngine.Network.ReplicatedAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:64`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplicationMode Mode` | 67 | summary>复制模式。</summary> |
| `ReplicationPriority Priority` | 70 | summary>复制优先级。</summary> |
| `float SyncFrequency` | 73 | summary>每秒最大同步次数, 0 = 不限制。</summary> |
| `string Condition` | 76 | summary>同步条件名称 (用于 OnCondition 模式)。</summary> |
| `int QuantizationBits` | 79 | summary>量化精度 (位宽), 用于浮点压缩。0 = 不压缩。</summary> |
| `float ChangeThreshold` | 82 | summary>变化阈值, 值变化超过此阈值才标记为脏。</summary> |
| `float MinChangeThreshold` | 85 | summary>最小变化阈值（等价于 <see cref="ChangeThreshold"/>，兼容别名）。</summary> |
| `bool Reliable` | 92 | summary>是否可靠传输（等价于 Mode != Manual，兼容别名）。</summary> |
| `float MaxUpdateRate` | 99 | summary>最大更新速率（次/秒），等价于 <see cref="SyncFrequency"/>。</summary> |
| `float MinSyncInterval` | 106 | summary>最小同步间隔 (秒)。</summary> |
| `bool OnlyOwnerChange` | 109 | summary>是否仅在拥有者变更时同步。</summary> |

#### `YamaEngine.Network.ReplicatedProperty`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 复制属性的完整元数据。存储名称、类型、当前值、上一值、脏标记等信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 122 | summary>属性名称。</summary> |
| `Type PropertyType` | 125 | summary>属性类型。</summary> |
| `ReplicationMode Mode` | 128 | summary>复制模式。</summary> |
| `ReplicationPriority Priority` | 131 | summary>复制优先级。</summary> |
| `object? CurrentValue` | 134 | summary>当前值 (object)。</summary> |
| `object? PreviousValue` | 137 | summary>上一帧值。</summary> |
| `bool IsDirty` | 140 | summary>是否脏 (值已变化)。</summary> |
| `float SyncFrequency` | 143 | summary>复制频率 (次/秒)。</summary> |
| `DateTime LastSyncTime` | 146 | summary>上次同步时间。</summary> |
| `string ConditionName` | 149 | summary>条件名称。</summary> |
| `float ChangeThreshold` | 152 | summary>变化阈值。</summary> |
| `int QuantizationBits` | 155 | summary>量化位宽。</summary> |
| `float MinSyncInterval` | 158 | summary>最小同步间隔 (秒)。</summary> |
| `int PropertyIndex` | 161 | summary>属性索引 (在对象内的序号)。</summary> |
| `int EstimatedSize` | 164 | summary>估算序列化大小。</summary> |
| `event Action<object?, object?>? OnValueChanged` | 167 | summary>值变更回调。</summary> |
| `ReplicatedProperty(string name, Type type, int index,` | 171 |  |
| `void SetCondition(Func<object?, bool> condition)` | 188 | summary>设置条件函数。</summary> |
| `void SetValue(object? newValue)` | 194 | summary>更新属性值。如果值发生变化, 标记为脏。</summary> |
| `void ClearDirty()` | 221 | summary>清除脏标记 (同步后调用)。</summary> |
| `void MarkDirty()` | 228 | summary>手动标记脏。</summary> |
| `bool ShouldSync(float currentTimeSeconds, object? context)` | 231 | summary>检查是否满足同步条件。</summary> |
| `float GetImportanceScore()` | 263 | summary>获取重要性评分 (0~1, 越高越重要)。</summary> |
| `delegate bool ReplicationConditionPredicate(object? context)` | 285 | summary> |

#### `YamaEngine.Network.ReplicationConditions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 内置复制条件工厂。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ReplicationConditionPredicate Threshold(float threshold)` | 293 | summary>属性值超过阈值时才同步。</summary> |
| `static ReplicationConditionPredicate Always` | 310 | summary>始终同步 (无条件)。</summary> |
| `static ReplicationConditionPredicate Never` | 313 | summary>永远不同步。</summary> |
| `static ReplicationConditionPredicate Custom(Func<object?, bool> func)` | 316 | summary>自定义条件。</summary> |

#### `YamaEngine.Network.NetworkVariable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:327`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 泛型网络变量。提供值/设置回调/同步回调/脏标记/精度控制。 / 用法: public NetworkVariable&lt;float&gt; Health = new NetworkVariable&lt;float&gt;(100f);

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T Value` | 337 | summary>当前值。</summary> |
| `T PreviousValue` | 353 | summary>上一帧值。</summary> |
| `bool IsDirty` | 356 | summary>是否脏 (值已变化)。</summary> |
| `float SyncInterval` | 359 | summary>同步间隔 (秒)。</summary> |
| `int QuantizationBits` | 366 | summary>量化位宽 (用于浮点压缩)。</summary> |
| `event Action<T, T>? OnValueChanged` | 373 | summary>值变更回调。</summary> |
| `event Action<T>? OnServerSet` | 376 | summary>服务器端设置回调 (值从网络接收时调用)。</summary> |
| `event Action? OnSynced` | 379 | summary>同步完成回调。</summary> |
| `NetworkVariable() : this(default!)` | 381 |  |
| `NetworkVariable(T defaultValue)` | 383 |  |
| `NetworkVariable(T defaultValue, float syncInterval) : this(defaultValue)` | 391 |  |
| `void MarkDirty()` | 397 | summary>手动标记脏。</summary> |
| `void ClearDirty()` | 400 | summary>清除脏标记 (同步后调用)。</summary> |
| `void SetServerValue(T value)` | 408 | summary>服务器端设置值 (不触发脏标记)。</summary> |
| `bool ShouldSync(float currentTimeSeconds)` | 417 | summary>检查是否满足同步条件。</summary> |
| `void Serialize(NetworkWriter writer)` | 425 | summary>序列化到写入器。</summary> |
| `void Deserialize(NetworkReader reader)` | 431 | summary>从读取器反序列化。</summary> |

#### `YamaEngine.Network.NetworkVarFloat`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:449`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络浮点变量。支持精度控制。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Value` | 456 |  |
| `bool IsDirty` | 470 |  |
| `float PreviousValue` | 471 |  |
| `event Action<float, float>? OnChanged` | 472 |  |
| `NetworkVarFloat(float defaultValue = 0f, int precisionBits = 0)` | 474 |  |
| `void MarkDirty()` | 481 |  |
| `void ClearDirty()` | 482 |  |
| `void Serialize(NetworkWriter writer)` | 484 |  |
| `void Deserialize(NetworkReader reader)` | 498 |  |

#### `YamaEngine.Network.NetworkVarInt`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:518`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络整数变量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Value` | 524 |  |
| `bool IsDirty` | 538 |  |
| `event Action<int, int>? OnChanged` | 539 |  |
| `NetworkVarInt(int defaultValue = 0)` | 541 |  |
| `void MarkDirty()` | 542 |  |
| `void ClearDirty()` | 543 |  |
| `void Serialize(NetworkWriter writer)` | 545 |  |
| `void Deserialize(NetworkReader reader)` | 546 |  |

#### `YamaEngine.Network.NetworkVarBool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:554`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络布尔变量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Value` | 560 |  |
| `bool IsDirty` | 574 |  |
| `event Action<bool, bool>? OnChanged` | 575 |  |
| `NetworkVarBool(bool defaultValue = false)` | 577 |  |
| `void MarkDirty()` | 578 |  |
| `void ClearDirty()` | 579 |  |
| `void Serialize(NetworkWriter writer)` | 581 |  |
| `void Deserialize(NetworkReader reader)` | 582 |  |

#### `YamaEngine.Network.NetworkVarString`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:590`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络字符串变量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Value` | 596 |  |
| `bool IsDirty` | 610 |  |
| `event Action<string, string>? OnChanged` | 611 |  |
| `void MarkDirty()` | 613 |  |
| `void ClearDirty()` | 614 |  |
| `void Serialize(NetworkWriter writer)` | 616 |  |
| `void Deserialize(NetworkReader reader)` | 617 |  |

#### `YamaEngine.Network.NetworkVarVector3`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:625`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络 Vector3 变量。支持量化压缩。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Value` | 632 |  |
| `bool IsDirty` | 646 |  |
| `event Action<Vector3, Vector3>? OnChanged` | 647 |  |
| `NetworkVarVector3(Vector3 defaultValue = default, int precisionBits = 0)` | 649 |  |
| `void MarkDirty()` | 656 |  |
| `void ClearDirty()` | 657 |  |
| `void Serialize(NetworkWriter writer)` | 659 |  |
| `void Deserialize(NetworkReader reader)` | 676 |  |

#### `YamaEngine.Network.NetworkVarQuaternion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:696`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>网络 Quaternion 变量。支持最小旋转表示压缩。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Quaternion Value` | 703 |  |
| `bool IsDirty` | 718 |  |
| `event Action<Quaternion, Quaternion>? OnChanged` | 719 |  |
| `NetworkVarQuaternion(Quaternion defaultValue = default, bool useSmallestThree = true)` | 721 |  |
| `void MarkDirty()` | 728 |  |
| `void ClearDirty()` | 729 |  |
| `void Serialize(NetworkWriter writer)` | 731 |  |
| `void Deserialize(NetworkReader reader)` | 760 |  |

#### `YamaEngine.Network.DeltaPropertyReplicator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:819`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 增量属性复制器。使用位掩码只发送变更的字段, / 显著减少网络带宽占用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PropertyCount` | 825 | summary>属性总数。</summary> |
| `ulong DirtyMask` | 828 | summary>当前脏位掩码。</summary> |
| `int TotalEstimatedSize` | 831 | summary>总估算大小 (字节)。</summary> |
| `int AddProperty(ReplicatedProperty property)` | 843 | summary>添加复制属性。</summary> |
| `void MarkDirty(int propertyIndex)` | 858 | summary>手动标记属性脏。</summary> |
| `void ClearDirty(int propertyIndex)` | 868 | summary>清除指定属性的脏标记。</summary> |
| `void ClearAllDirty()` | 878 | summary>清除所有脏标记。</summary> |
| `void SerializeDelta(NetworkWriter writer, float currentTime)` | 888 | summary> |
| `void DeserializeDelta(NetworkReader reader)` | 909 | summary> |
| `void SerializeFull(NetworkWriter writer)` | 925 | summary>序列化所有属性 (全量同步)。</summary> |
| `List<ReplicatedProperty> GetDirtyProperties()` | 936 | summary>获取脏属性列表。</summary> |
| `List<ReplicatedProperty> GetDirtyPropertiesSortedByPriority()` | 948 | summary>按优先级排序脏属性 (用于带宽预算分配)。</summary> |
| `ReplicatedProperty? GetProperty(int index)` | 957 | summary>获取指定索引的属性。</summary> |

#### `YamaEngine.Network.BandwidthOptimizer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:970`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络属性带宽优化器。提供压缩、量化、精度截断、重要性评分等功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int QuantizeFloat(float value, float min, float max, int bits)` | 973 | summary>量化浮点到指定位宽。</summary> |
| `static float DequantizeFloat(int quantized, float min, float max, int bits)` | 982 | summary>反量化整数为浮点。</summary> |
| `static void QuantizeVector3(Vector3 v, float range, out short x, out short y, out short z)` | 991 | summary>量化 Vector3 到指定位宽 (16bit per component)。</summary> |
| `static Vector3 DequantizeVector3(short x, short y, short z, float range)` | 1000 | summary>反量化 Vector3。</summary> |
| `static float DistanceBasedImportance(Vector3 viewerPos, Vector3 objectPos,` | 1011 | summary> |
| `static int AllocateBandwidthBudget(` | 1021 | summary> |

#### `YamaEngine.Network.ReplicationFrequencyController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/PropertyReplicationSystem.cs:1049`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 复制频率控制器。管理不同属性的同步频率, 基于距离和重要性动态调整。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetInterval(int propertyIndex, float intervalSeconds)` | 1056 | summary>设置属性同步间隔。</summary> |
| `void SetGlobalBudget(float budgetSeconds)` | 1062 | summary>设置全局同步预算 (秒)。</summary> |
| `bool ShouldSyncThisFrame(` | 1071 | summary> |
| `void Reset()` | 1115 | summary>重置所有计时器。</summary> |

### 源文件 `YamaEngine/Network/RPCSystem.cs`

该文件 1066 行；下列 11 个类型声明。
文件级 using（10）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text`, `System.Threading`

#### `YamaEngine.Network.RpcTarget`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>RPC 调用目标。</summary>

#### `YamaEngine.Network.RpcDelivery`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>RPC 投递方式, 决定可靠性与有序性。</summary>

#### `YamaEngine.Network.RpcAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:73`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Network`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RpcTarget Target` | 76 | summary>调用目标。</summary> |
| `RpcDelivery Delivery` | 79 | summary>投递方式。</summary> |
| `string Condition` | 82 | summary>调用条件函数名称 (可选)。</summary> |
| `bool SkipOwner` | 85 | summary>是否跳过拥有者 (仅 Multicast 有效)。</summary> |
| `uint CustomId` | 88 | summary>自定义方法 ID。为 0 时自动生成。</summary> |
| `bool Reliable` | 91 | summary>是否可靠投递。默认遵循 Delivery 设置。</summary> |
| `RpcAttribute()` | 94 | summary>创建 Server RPC 标记。</summary> |
| `RpcAttribute(RpcTarget target)` | 97 | summary>用枚举快速创建。</summary> |
| `RpcAttribute(string targetName)` | 103 | summary>用字符串快速创建。</summary> |

#### `YamaEngine.Network.RpcMethodInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 方法的反射信息。存储方法名、参数类型、目标、投递方式、条件等元数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint MethodId` | 132 | summary>方法唯一标识 (哈希值)。</summary> |
| `Type DeclaringType` | 135 | summary>声明类型。</summary> |
| `string MethodName` | 138 | summary>方法名称。</summary> |
| `string FullName` | 141 | summary>完整方法名 (类型.方法名)。</summary> |
| `MethodInfo MethodInfo` | 144 | summary>方法信息反射对象。</summary> |
| `Type[] ParameterTypes` | 147 | summary>参数类型列表。</summary> |
| `RpcTarget Target` | 150 | summary>RPC 调用目标。</summary> |
| `string ConditionName` | 154 | summary>RPC 投递方式。</summary> |
| `bool SkipOwner` | 157 | summary>是否跳过拥有者。</summary> |
| `int EstimatedSize` | 160 | summary>参数总大小 (估算)。</summary> |
| `RpcMethodInfo(MethodInfo methodInfo, RpcAttribute attr)` | 162 |  |

#### `YamaEngine.Network.RpcParameterSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 参数序列化工具。支持自动序列化所有基础类型及常用引擎类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int EstimateTypeSize(Type type)` | 211 | summary>估算类型序列化大小 (字节)。</summary> |
| `static void SerializeParameter(NetworkWriter writer, Type type, object value)` | 231 | summary>序列化单个参数到写入器。</summary> |
| `static object? DeserializeParameter(NetworkReader reader, Type type)` | 335 | summary>从读取器反序列化单个参数。</summary> |
| `static void SerializeParameters(NetworkWriter writer, Type[] paramTypes, object?[] args)` | 393 | summary>序列化参数数组。</summary> |
| `static object?[] DeserializeParameters(NetworkReader reader, Type[] paramTypes)` | 403 | summary>反序列化参数数组。</summary> |
| `delegate bool RpcCondition(object context)` | 422 | summary> |

#### `YamaEngine.Network.RpcConditionRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:427`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 条件注册器。管理所有命名的 RPC 条件函数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(string name, RpcCondition condition)` | 433 | summary>注册条件函数。</summary> |
| `static void Unregister(string name)` | 439 | summary>反注册条件函数。</summary> |
| `static bool Evaluate(string name, object context)` | 445 | summary>检查指定条件是否满足。</summary> |
| `static IEnumerable<string> GetRegisteredNames()` | 454 | summary>获取所有注册的条件名。</summary> |

#### `YamaEngine.Network.RpcCall`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:464`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 远程调用实例。包含方法 ID、参数数据、目标连接、回调等信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint MethodId` | 467 | summary>方法 ID。</summary> |
| `byte[] ParameterData` | 470 | summary>序列化后的参数数据。</summary> |
| `int ParameterDataLength` | 473 | summary>参数数据长度。</summary> |
| `int TargetConnectionId` | 476 | summary>目标连接 ID (0 = 广播)。</summary> |
| `int SenderConnectionId` | 479 | summary>发送者连接 ID。</summary> |
| `RpcTarget Target` | 482 | summary>RPC 调用目标。</summary> |
| `RpcDelivery Delivery` | 485 | summary>RCP 投递方式。</summary> |
| `DateTime SendTime` | 488 | summary>调用时间戳。</summary> |
| `Action<bool>? OnComplete` | 491 | summary>调用完成回调。</summary> |
| `bool IsSent` | 494 | summary>是否已发送。</summary> |
| `bool IsCompleted` | 497 | summary>是否已完成。</summary> |
| `ulong SequenceNumber` | 500 | summary>RPC 调用序号 (用于排序)。</summary> |
| `RpcCall(uint methodId, byte[] paramData, int paramLength)` | 502 |  |

#### `YamaEngine.Network.RpcRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:518`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 注册表。管理所有 RPC 方法的注册、查找、反注册。 / 在引擎启动时扫描程序集中所有标记了 [Rpc] 的方法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RegisteredCount` | 530 | summary>已注册的方法总数。</summary> |
| `void ScanAssembly(Assembly assembly)` | 533 | summary>扫描程序集, 注册所有标记了 [Rpc] 的方法。</summary> |
| `void ScanType(Type type)` | 546 | summary>扫描单个类型的 RPC 方法。</summary> |
| `void Register(RpcMethodInfo methodInfo)` | 561 | summary>注册一个 RPC 方法。</summary> |
| `void UnregisterType(Type type)` | 580 | summary>反注册指定类型的所有 RPC 方法。</summary> |
| `void UnregisterMethod(string fullName)` | 593 | summary>反注册指定方法。</summary> |
| `RpcMethodInfo? FindById(uint methodId)` | 606 | summary>根据方法 ID 查找 RPC 信息。</summary> |
| `RpcMethodInfo? FindByFullName(string fullName)` | 612 | summary>根据完整名称查找 RPC 信息。</summary> |
| `List<RpcMethodInfo> GetMethodsForType(Type type)` | 618 | summary>获取指定类型的所有 RPC 方法。</summary> |
| `IEnumerable<RpcMethodInfo> GetAllMethods()` | 624 | summary>获取所有已注册的 RPC 方法。</summary> |
| `void Clear()` | 627 | summary>清空所有注册。</summary> |

#### `YamaEngine.Network.RpcDispatcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:643`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / RPC 调度器。负责发送和接收 RPC 调用, 路由到正确的目标。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalCallsSent` | 658 | summary>已发送的 RPC 调用总数。</summary> |
| `long TotalCallsReceived` | 660 | summary>已接收的 RPC 调用总数。</summary> |
| `long TotalBytesSent` | 662 | summary>已发送的 RPC 字节总数。</summary> |
| `long TotalBytesReceived` | 664 | summary>已接收的 RPC 字节总数。</summary> |
| `long TotalErrors` | 666 | summary>RPC 错误总数。</summary> |
| `double AverageLatencyMs` | 668 | summary>RPC 平均延迟 (毫秒)。</summary> |
| `event Action<string, RpcMethodInfo, object?[]>? OnRpcInvoked` | 672 | summary>RPC 调用事件 (调试)。</summary> |
| `event Action<string, uint, int>? OnRpcReceived` | 673 |  |
| `event Action<string, string, Exception>? OnRpcError` | 674 |  |
| `Func<uint, object?>? TargetResolver` | 680 | summary> |
| `RpcDispatcher(RpcRegistry registry)` | 686 |  |
| `byte[] BuildPayload(RpcMethodInfo methodInfo, object?[] args)` | 695 | summary> |
| `bool SendRpc(` | 708 | summary> |
| `bool SendRpc(` | 729 | summary>发送 RPC 调用 (使用已知的 RpcMethodInfo)。</summary> |
| `void ReceiveAndExecute(NetworkConnection sender, byte[] data, int length)` | 817 | summary> |
| `RpcCallStats? GetCallStats(string methodName)` | 899 | summary>获取指定方法的调用统计。</summary> |
| `IEnumerable<KeyValuePair<string, RpcCallStats>> GetAllCallStats()` | 905 | summary>获取所有方法的调用统计。</summary> |
| `void ResetStats()` | 911 | summary>重置所有统计。</summary> |

#### `YamaEngine.Network.RpcCallStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:924`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>单个 RPC 方法的调用统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long CallCount` | 934 | summary>调用次数。</summary> |
| `long TotalBytes` | 936 | summary>总字节数。</summary> |
| `long ErrorCount` | 938 | summary>错误次数。</summary> |
| `double AverageBytes` | 940 | summary>平均字节数。</summary> |
| `void RecordCall(int bytes)` | 942 |  |
| `void RecordError()` | 948 |  |
| `void RecordLatency(double ms)` | 953 |  |

#### `YamaEngine.Network.NetworkRPC`

- 类别：`public static class`
- 声明位置：`YamaEngine/Network/RPCSystem.cs:972`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 网络 RPC 静态工具类。提供便捷的 RPC 发送接口。 / 用法: NetworkRPC.Send(target, "MethodName", arg1, arg2);

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RpcRegistry Registry` | 978 | summary>RPC 注册表 (延迟初始化)。</summary> |
| `static RpcDispatcher Dispatcher` | 981 | summary>RPC 调度器 (延迟初始化)。</summary> |
| `static void ScanAssembly(Assembly assembly)` | 986 | summary> |
| `static void Send<T>(T target, string methodName, params object?[] args)` | 998 | summary> |
| `static void Send<T>(T target, string methodName, RpcDelivery delivery,` | 1006 | summary> |
| `static void ServerRpc<T>(T target, string methodName, params object?[] args)` | 1015 | summary> |
| `static void ClientRpc<T>(T target, string methodName, NetworkConnection client,` | 1023 | summary> |
| `static void MulticastRpc<T>(T target, string methodName, params object?[] args)` | 1038 | summary> |
| `static void UnreliableRpc<T>(T target, string methodName, params object?[] args)` | 1046 | summary> |
| `static RpcCallStats? GetStats(string methodName)` | 1052 | summary>获取 RPC 调用统计。</summary> |
| `static IEnumerable<KeyValuePair<string, RpcCallStats>> GetAllStats()` | 1058 | summary>获取所有 RPC 统计。</summary> |
| `static void ResetStats()` | 1064 | summary>重置所有 RPC 统计。</summary> |

### 源文件 `YamaEngine/Network/ReplicationGraphReal.cs`

该文件 234 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Net`, `System.Numerics`

#### `YamaEngine.Network.ReplicationConnectionView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/ReplicationGraphReal.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 连接观察者视图。描述一个客户端连接的观察位置与视野半径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IPEndPoint Endpoint` | 29 |  |
| `Vector3 Position` | 30 |  |
| `float ViewRadius` | 31 |  |
| `ReplicationConnectionView(IPEndPoint endpoint, Vector3 position, float viewRadius)` | 33 |  |
| `bool Sees(Vector3 objectPosition, float objectRadius)` | 41 | summary>该连接是否"看见"给定对象位置。</summary> |

#### `YamaEngine.Network.ReplicationInterestObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/ReplicationGraphReal.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 被复制对象的兴趣状态。位置 + 相关性半径 + 常相关标记/集合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong ObjectId` | 52 |  |
| `Vector3 Position` | 53 |  |
| `float RelevanceRadius` | 54 |  |
| `bool AlwaysRelevant` | 57 | summary>恒相关: 发送给所有连接。</summary> |
| `HashSet<IPEndPoint> AlwaysRelevantTo` | 60 | summary>恒相关连接集 (如所属连接/观战者)。</summary> |
| `ReplicationInterestObject(ulong objectId, Vector3 position, float relevanceRadius = 100f)` | 62 |  |

#### `YamaEngine.Network.ReplicationGraphReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/ReplicationGraphReal.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 复制图。每帧计算每个复制对象到每个连接的相关性 (兴趣集合)。 / 输出供 <see cref="NetworkObjectReplicator"/> 按连接门控发送。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConnectionCount` | 82 | summary>连接数。</summary> |
| `int ObjectCount` | 84 | summary>对象数。</summary> |
| `void AddConnection(IPEndPoint endpoint, Vector3 position, float viewRadius)` | 89 | summary>添加/更新连接观察者。</summary> |
| `void UpdateConnection(IPEndPoint endpoint, Vector3 position, float viewRadius)` | 96 | summary>更新连接观察位置/视野。</summary> |
| `void RemoveConnection(IPEndPoint endpoint)` | 111 | summary>移除连接。</summary> |
| `ReplicationConnectionView GetConnection(IPEndPoint endpoint)` | 118 | summary>获取连接视图 (不存在返回 null)。</summary> |
| `void RegisterObject(ulong objectId, Vector3 position, float relevanceRadius = 100f)` | 126 | summary>注册复制对象。</summary> |
| `void UpdateObjectPosition(ulong objectId, Vector3 position)` | 132 | summary>更新对象位置。</summary> |
| `void SetAlwaysRelevant(ulong objectId, bool always)` | 139 | summary>设置对象恒相关 (发送给所有连接)。</summary> |
| `void AddAlwaysRelevantTo(ulong objectId, IPEndPoint endpoint)` | 146 | summary>添加对象恒相关连接 (如所属连接)。</summary> |
| `void RemoveAlwaysRelevantTo(ulong objectId, IPEndPoint endpoint)` | 153 | summary>移除对象的恒相关连接。</summary> |
| `void RemoveObject(ulong objectId)` | 160 | summary>移除复制对象。</summary> |
| `ReplicationInterestObject GetObject(ulong objectId)` | 166 | summary>获取对象兴趣状态 (不存在返回 null)。</summary> |
| `bool IsRelevant(ulong objectId, IPEndPoint endpoint)` | 177 | summary> |
| `HashSet<IPEndPoint> ComputeRelevantConnections(ulong objectId)` | 197 | summary> |
| `Dictionary<ulong, HashSet<IPEndPoint>> ComputeRelevance()` | 209 | summary>批量计算并返回 (objectId → relevant connections)。</summary> |
| `float GetAverageRelevantConnections()` | 218 | summary>统计: 平均每对象相关连接数。</summary> |
| `void Clear()` | 228 | summary>清空图。</summary> |

### 源文件 `YamaEngine/Network/RoomSystem.cs`

该文件 776 行；下列 8 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Threading`

#### `YamaEngine.Network.RoomState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>房间状态。</summary>

#### `YamaEngine.Network.RoomVisibility`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>房间可见性。</summary>

#### `YamaEngine.Network.ChatMessageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>聊天消息类型。</summary>

#### `YamaEngine.Network.RoomSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 房间设置。存储自定义键值对、模式参数、游戏规则等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GameMode` | 94 | summary>游戏模式名称。</summary> |
| `string MapName` | 97 | summary>地图名称。</summary> |
| `int MaxRounds` | 100 | summary>最大回合数。</summary> |
| `int RoundTimeLimit` | 103 | summary>每回合时间限制 (秒)。</summary> |
| `int TeamCount` | 106 | summary>团队数量。</summary> |
| `int MaxTeamSize` | 109 | summary>每队最大玩家数。</summary> |
| `bool FriendlyFire` | 112 | summary>是否启用友好伤害。</summary> |
| `T? Get<T>(string key)` | 115 | summary>获取自定义值。</summary> |
| `void Set<T>(string key, T value)` | 123 | summary>设置自定义值。</summary> |
| `bool Remove(string key)` | 129 | summary>移除自定义值。</summary> |
| `bool Contains(string key)` | 132 | summary>检查键是否存在。</summary> |
| `IEnumerable<string> GetAllKeys()` | 135 | summary>获取所有键。</summary> |
| `void Serialize(NetworkWriter writer)` | 138 | summary>序列化设置到写入器。</summary> |
| `void Deserialize(NetworkReader reader)` | 160 | summary>从读取器反序列化设置。</summary> |

#### `YamaEngine.Network.RoomPlayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 房间玩家信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PlayerId` | 190 | summary>玩家唯一 ID。</summary> |
| `string DisplayName` | 193 | summary>玩家显示名称。</summary> |
| `int ConnectionId` | 196 | summary>关联的网络连接 ID。</summary> |
| `int TeamId` | 199 | summary>所属团队 (-1 = 未分配)。</summary> |
| `bool IsReady` | 202 | summary>是否已准备。</summary> |
| `string Role` | 205 | summary>玩家角色/职业。</summary> |
| `bool IsHost` | 208 | summary>是否是房主。</summary> |
| `DateTime JoinTime` | 211 | summary>加入时间。</summary> |
| `Dictionary<string, object> CustomProperties` | 214 | summary>自定义属性。</summary> |
| `float SkillRating` | 217 | summary>技能评分 (用于匹配)。</summary> |
| `float Latency` | 220 | summary>延迟 (毫秒)。</summary> |
| `string Region` | 223 | summary>区域 (用于区域匹配)。</summary> |
| `RoomPlayer(int playerId, int connectionId)` | 225 |  |

#### `YamaEngine.Network.ChatMessage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary>房间聊天消息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChatMessageType Type` | 240 | summary>消息类型。</summary> |
| `int SenderId` | 243 | summary>发送者玩家 ID (0 = 系统)。</summary> |
| `string SenderName` | 246 | summary>发送者名称。</summary> |
| `int ReceiverId` | 249 | summary>接收者玩家 ID (0 = 全体)。</summary> |
| `string Content` | 252 | summary>消息内容。</summary> |
| `DateTime Timestamp` | 255 | summary>发送时间。</summary> |
| `ChatMessage(ChatMessageType type, int senderId, string senderName,` | 257 |  |

#### `YamaEngine.Network.Room`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 房间实例。包含 ID、名称、玩家列表、设置、状态等完整房间信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RoomId` | 280 | summary>房间唯一 ID。</summary> |
| `string Name` | 283 | summary>房间名称。</summary> |
| `string Password` | 286 | summary>房间密码 (空 = 无密码)。</summary> |
| `int MaxPlayers` | 289 | summary>最大玩家数。</summary> |
| `int CurrentPlayerCount` | 292 | summary>当前玩家数。</summary> |
| `RoomState State` | 295 | summary>当前状态。</summary> |
| `RoomVisibility Visibility` | 298 | summary>可见性。</summary> |
| `bool IsLocked` | 301 | summary>是否锁定。</summary> |
| `RoomSettings Settings` | 304 | summary>房间设置。</summary> |
| `DateTime CreatedTime` | 307 | summary>创建时间。</summary> |
| `int HostPlayerId` | 310 | summary>房主玩家 ID。</summary> |
| `List<ChatMessage> ChatHistory` | 313 | summary>聊天消息历史。</summary> |
| `event Action<Room, RoomPlayer>? OnPlayerJoined` | 325 | summary>玩家加入事件。</summary> |
| `event Action<Room, RoomPlayer>? OnPlayerLeft` | 327 | summary>玩家离开事件。</summary> |
| `event Action<Room>? OnSettingsChanged` | 329 | summary>设置变更事件。</summary> |
| `event Action<Room>? OnGameStarted` | 331 | summary>游戏开始事件。</summary> |
| `event Action<Room, RoomPlayer>? OnPlayerReadyChanged` | 333 | summary>玩家准备状态变更。</summary> |
| `event Action<Room, ChatMessage>? OnChatMessage` | 335 | summary>收到聊天消息。</summary> |
| `Room()` | 337 |  |
| `Room(int roomId)` | 342 |  |
| `bool AddPlayer(RoomPlayer player)` | 352 | summary>添加玩家到房间。</summary> |
| `bool AddPlayerWithPassword(RoomPlayer player, string password)` | 384 | summary>使用密码加入房间。</summary> |
| `bool RemovePlayer(int playerId, string reason = "Left")` | 391 | summary>移除玩家。</summary> |
| `bool KickPlayer(int requesterId, int targetPlayerId)` | 418 | summary>踢出玩家 (仅房主)。</summary> |
| `List<RoomPlayer> GetPlayers()` | 428 | summary>获取所有玩家。</summary> |
| `RoomPlayer? GetPlayer(int playerId)` | 434 | summary>获取指定玩家。</summary> |
| `bool AreAllPlayersReady()` | 440 | summary>检查是否所有玩家都已准备。</summary> |
| `void SetPlayerReady(int playerId, bool ready)` | 449 | summary>设置玩家准备状态。</summary> |
| `void ChangeSettings(RoomSettings newSettings)` | 464 | summary>变更设置。</summary> |
| `void Lock()` | 477 | summary>锁定房间。</summary> |
| `void Unlock()` | 479 | summary>解锁房间。</summary> |
| `void ChangePassword(string newPassword)` | 482 | summary>变更密码。</summary> |
| `void StartGame()` | 490 | summary>开始游戏。</summary> |
| `void EndGame()` | 498 | summary>结束游戏。</summary> |
| `void PauseGame()` | 501 | summary>暂停游戏。</summary> |
| `void ResumeGame()` | 504 | summary>恢复游戏。</summary> |
| `void SendChatMessage(int senderId, string senderName, string content,` | 509 | summary>发送文本消息。</summary> |
| `override string ToString()` | 524 | summary>获取房间描述。</summary> |

#### `YamaEngine.Network.RoomManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Network/RoomSystem.cs:535`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Network`
- 源码注释摘要：summary> / 房间管理器。全局单例, 管理所有房间的创建/加入/离开/搜索/匹配。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RoomManager Instance` | 541 | summary>单例。</summary> |
| `int RoomCount` | 551 | summary>房间总数。</summary> |
| `event Action<Room>? OnRoomCreated` | 554 | summary>事件。</summary> |
| `event Action<Room>? OnRoomDestroyed` | 555 |  |
| `event Action<Room, RoomPlayer>? OnPlayerJoinedRoom` | 556 |  |
| `event Action<Room, RoomPlayer>? OnPlayerLeftRoom` | 557 |  |
| `Room CreateRoom(string name, int maxPlayers = 16,` | 564 | summary>创建房间。</summary> |
| `Room CreateRoom(string name, RoomSettings settings,` | 581 | summary>创建带预设设置的房间。</summary> |
| `bool JoinRoom(int roomId, RoomPlayer player, string? password = null)` | 593 | summary>玩家加入房间。</summary> |
| `bool LeaveRoom(int playerId, string reason = "Left")` | 612 | summary>玩家离开房间。</summary> |
| `bool KickPlayer(int roomId, int requesterId, int targetPlayerId)` | 635 | summary>踢出玩家。</summary> |
| `List<Room> SearchRooms(` | 646 | summary>搜索房间 (按条件过滤)。</summary> |
| `List<Room> GetPublicRooms()` | 677 | summary>获取所有公开房间列表。</summary> |
| `Room? GetPlayerRoom(int playerId)` | 683 | summary>获取玩家所在房间。</summary> |
| `Room? GetRoom(int roomId)` | 691 | summary>根据 ID 获取房间。</summary> |
| `void CloseRoom(int roomId)` | 699 | summary>关闭房间。</summary> |
| `Room? QuickMatch(RoomPlayer player, string? gameMode = null)` | 715 | summary> |
| `Room? SkillMatch(RoomPlayer player, string? gameMode = null,` | 727 | summary> |
| `Room? RegionMatch(RoomPlayer player, string? gameMode = null)` | 751 | summary> |
| `Room? CustomMatch(RoomPlayer player, Func<Room, bool> matchRule)` | 768 | summary> |
| `IEnumerable<Room> GetAllRooms()` | 774 | summary>获取所有房间。</summary> |

