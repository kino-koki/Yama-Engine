# 深度说明 · Network

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 26 |
| 类型声明 | 209 |
| 公开/受保护成员 | 1998 |
| 源码行数 | 26873 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 17 |
| 平均成员/类型 | 9.56 |

---

## 结构画像

本组共 209 个类型声明，类型形态分布：`class` 144、`enum` 39、`struct` 22、`interface` 4。
公开/受保护成员 1998 个，平均每个类型 9.56 个。
命名空间分布：`YamaEngine.Network` 209。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Network/NetworkTransportLayer.cs` | 2355 | 10 | 108 |
| `YamaEngine/Network/NetworkReplicationSystem.cs` | 1951 | 13 | 130 |
| `YamaEngine/Network/NetworkCoreSystem.cs` | 1889 | 19 | 170 |
| `YamaEngine/Network/NetworkTransportReal.cs` | 1584 | 5 | 80 |
| `YamaEngine/Network/NetworkFramingReal.cs` | 1510 | 13 | 84 |
| `YamaEngine/Network/NetworkSynchronizer.cs` | 1287 | 7 | 59 |
| `YamaEngine/Network/NetworkSerializationReal.cs` | 1271 | 6 | 104 |
| `YamaEngine/Network/PropertyReplicationSystem.cs` | 1120 | 14 | 127 |
| `YamaEngine/Network/NetworkReplicationReal.cs` | 1100 | 10 | 57 |
| `YamaEngine/Network/RPCSystem.cs` | 1066 | 11 | 91 |
| `YamaEngine/Network/NetworkInterpolator.cs` | 994 | 8 | 59 |
| `YamaEngine/Network/NetworkRPCReal.cs` | 944 | 5 | 52 |
| `YamaEngine/Network/NetworkDebugSystem.cs` | 928 | 8 | 88 |
| `YamaEngine/Network/NetworkLobbySystem.cs` | 909 | 11 | 72 |
| `YamaEngine/Network/NetworkLagCompensationReal.cs` | 894 | 4 | 47 |
| `YamaEngine/Network/NetworkPredictionReal.cs` | 860 | 3 | 56 |
| `YamaEngine/Network/NetworkObjectSystem.cs` | 843 | 5 | 70 |
| `YamaEngine/Network/NetworkReplaySystem.cs` | 839 | 10 | 103 |
| `YamaEngine/Network/NetworkSerializationSystem.cs` | 831 | 8 | 66 |
| `YamaEngine/Network/NetworkPredictionSystem.cs` | 816 | 13 | 90 |
| `YamaEngine/Network/RoomSystem.cs` | 776 | 8 | 93 |
| `YamaEngine/Network/NetworkWriterReal.cs` | 732 | 1 | 54 |
| `YamaEngine/Network/NetworkReaderReal.cs` | 645 | 1 | 48 |
| `YamaEngine/Network/NetworkSessionManager.cs` | 278 | 2 | 22 |
| `YamaEngine/Network/ReplicationGraphReal.cs` | 234 | 3 | 29 |
| `YamaEngine/Network/NetworkMatchmaking.cs` | 217 | 11 | 39 |

## 行数最高的十个文件

- `YamaEngine/Network/NetworkTransportLayer.cs` — 2355 行
- `YamaEngine/Network/NetworkReplicationSystem.cs` — 1951 行
- `YamaEngine/Network/NetworkCoreSystem.cs` — 1889 行
- `YamaEngine/Network/NetworkTransportReal.cs` — 1584 行
- `YamaEngine/Network/NetworkFramingReal.cs` — 1510 行
- `YamaEngine/Network/NetworkSynchronizer.cs` — 1287 行
- `YamaEngine/Network/NetworkSerializationReal.cs` — 1271 行
- `YamaEngine/Network/PropertyReplicationSystem.cs` — 1120 行
- `YamaEngine/Network/NetworkReplicationReal.cs` — 1100 行
- `YamaEngine/Network/RPCSystem.cs` — 1066 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 192 |
| `System.Numerics` | 124 |
| `System.Text` | 124 |
| `System.Threading` | 124 |
| `System.Collections.Concurrent` | 110 |
| `System.Runtime.CompilerServices` | 70 |
| `System.Net` | 59 |
| `System.Runtime.InteropServices` | 58 |
| `System.Linq` | 58 |
| `System.IO` | 58 |
| `System.Diagnostics` | 46 |
| `System.Reflection` | 39 |
| `System.Net.Sockets` | 15 |
| `System.Threading.Tasks` | 15 |
| `System.Buffers.Binary` | 8 |
| `System.Buffers` | 7 |
| `System.IO.Compression` | 7 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Network.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ConnectionState` | `enum` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 33 |
| `TransportProtocol` | `enum` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 52 |
| `MessagePriority` | `enum` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 69 |
| `MessageChannel` | `enum` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 82 |
| `ConnectionQuality` | `enum` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 95 |
| `EncryptionMode` | `enum` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 110 |
| `NetworkConfig` | `class` | 19 | `YamaEngine/Network/NetworkCoreSystem.cs` | 125 |
| `NetworkConnection` | `class` | 31 | `YamaEngine/Network/NetworkCoreSystem.cs` | 205 |
| `ITransportLayer` | `interface` | 0 | `YamaEngine/Network/NetworkCoreSystem.cs` | 374 |
| `TransportReceivedPacket` | `struct` | 4 | `YamaEngine/Network/NetworkCoreSystem.cs` | 411 |
| `UDPTransport` | `class` | 11 | `YamaEngine/Network/NetworkCoreSystem.cs` | 431 |
| `TCPTransport` | `class` | 11 | `YamaEngine/Network/NetworkCoreSystem.cs` | 561 |
| `WebSocketTransport` | `class` | 14 | `YamaEngine/Network/NetworkCoreSystem.cs` | 789 |
| `SteamTransport` | `class` | 12 | `YamaEngine/Network/NetworkCoreSystem.cs` | 1131 |
| `NetworkMessage` | `class` | 8 | `YamaEngine/Network/NetworkCoreSystem.cs` | 1187 |
| `NetMessageQueue` | `class` | 5 | `YamaEngine/Network/NetworkCoreSystem.cs` | 1223 |
| `NetworkDriver` | `class` | 14 | `YamaEngine/Network/NetworkCoreSystem.cs` | 1320 |
| `NumericTransform` | `struct` | 4 | `YamaEngine/Network/NetworkCoreSystem.cs` | 1446 |
| `NetworkManager` | `class` | 37 | `YamaEngine/Network/NetworkCoreSystem.cs` | 1468 |
| `NetworkStats` | `class` | 25 | `YamaEngine/Network/NetworkDebugSystem.cs` | 34 |
| `NetworkLogger` | `class` | 1 | `YamaEngine/Network/NetworkDebugSystem.cs` | 186 |
| `LogEntry` | `class` | 19 | `YamaEngine/Network/NetworkDebugSystem.cs` | 201 |
| `NetworkConditionSimulator` | `class` | 0 | `YamaEngine/Network/NetworkDebugSystem.cs` | 322 |
| `SimulationConfig` | `class` | 18 | `YamaEngine/Network/NetworkDebugSystem.cs` | 325 |
| `NetworkConsole` | `class` | 7 | `YamaEngine/Network/NetworkDebugSystem.cs` | 457 |
| `NetworkVisualizer` | `class` | 10 | `YamaEngine/Network/NetworkDebugSystem.cs` | 703 |
| `NetworkProfilerBridge` | `class` | 8 | `YamaEngine/Network/NetworkDebugSystem.cs` | 863 |
| `NetworkFrameType` | `enum` | 0 | `YamaEngine/Network/NetworkFramingReal.cs` | 30 |
| `ChannelId` | `enum` | 0 | `YamaEngine/Network/NetworkFramingReal.cs` | 51 |
| `NetworkFrameHeader` | `struct` | 13 | `YamaEngine/Network/NetworkFramingReal.cs` | 79 |
| `NetworkFrame` | `class` | 5 | `YamaEngine/Network/NetworkFramingReal.cs` | 139 |
| `FrameCodec` | `class` | 2 | `YamaEngine/Network/NetworkFramingReal.cs` | 173 |
| `SentPacketInfo` | `struct` | 6 | `YamaEngine/Network/NetworkFramingReal.cs` | 346 |
| `ReceivedPacketInfo` | `struct` | 2 | `YamaEngine/Network/NetworkFramingReal.cs` | 370 |
| `ReliableChannel` | `class` | 18 | `YamaEngine/Network/NetworkFramingReal.cs` | 388 |
| `UnreliableChannel` | `class` | 7 | `YamaEngine/Network/NetworkFramingReal.cs` | 904 |
| `SequencedChannel` | `class` | 8 | `YamaEngine/Network/NetworkFramingReal.cs` | 984 |
| `FragmentSendInfo` | `struct` | 6 | `YamaEngine/Network/NetworkFramingReal.cs` | 1088 |
| `ReassemblyBuffer` | `struct` | 6 | `YamaEngine/Network/NetworkFramingReal.cs` | 1112 |
| `FragmentationManager` | `class` | 11 | `YamaEngine/Network/NetworkFramingReal.cs` | 1141 |
| `InterpolationMethod` | `enum` | 0 | `YamaEngine/Network/NetworkInterpolator.cs` | 20 |
| `ExtrapolationMethod` | `enum` | 0 | `YamaEngine/Network/NetworkInterpolator.cs` | 39 |
| `InterpolationState` | `enum` | 0 | `YamaEngine/Network/NetworkInterpolator.cs` | 54 |
| `TimedSample` | `struct` | 9 | `YamaEngine/Network/NetworkInterpolator.cs` | 71 |
| `InterpolationConfig` | `class` | 17 | `YamaEngine/Network/NetworkInterpolator.cs` | 117 |
| `InterpolationResult` | `struct` | 7 | `YamaEngine/Network/NetworkInterpolator.cs` | 188 |
| `ObjectInterpolator` | `class` | 12 | `YamaEngine/Network/NetworkInterpolator.cs` | 215 |
| `NetworkInterpolator` | `class` | 14 | `YamaEngine/Network/NetworkInterpolator.cs` | 811 |
| `PlayerSnapshot` | `struct` | 7 | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 36 |
| `HitResult` | `struct` | 6 | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 67 |
| `LagCompensatorReal` | `class` | 22 | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 96 |
| `InterpolationBuffer` | `class` | 12 | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 666 |
| `LobbyState` | `enum` | 0 | `YamaEngine/Network/NetworkLobbySystem.cs` | 40 |
| `LobbyPlayerRole` | `enum` | 0 | `YamaEngine/Network/NetworkLobbySystem.cs` | 51 |
| `LobbyPlayerState` | `enum` | 0 | `YamaEngine/Network/NetworkLobbySystem.cs` | 60 |
| `LobbyResult` | `enum` | 0 | `YamaEngine/Network/NetworkLobbySystem.cs` | 77 |
| `LobbyPlayer` | `class` | 13 | `YamaEngine/Network/NetworkLobbySystem.cs` | 108 |
| `LobbyRoom` | `class` | 17 | `YamaEngine/Network/NetworkLobbySystem.cs` | 179 |
| `LobbyRoomInfo` | `class` | 7 | `YamaEngine/Network/NetworkLobbySystem.cs` | 279 |
| `LobbyEventArgs` | `class` | 4 | `YamaEngine/Network/NetworkLobbySystem.cs` | 295 |
| `LeaveReason` | `enum` | 0 | `YamaEngine/Network/NetworkLobbySystem.cs` | 315 |
| `PlayerLeftEventArgs` | `class` | 5 | `YamaEngine/Network/NetworkLobbySystem.cs` | 328 |
| `NetworkLobbySystem` | `class` | 26 | `YamaEngine/Network/NetworkLobbySystem.cs` | 353 |
| `MatchmakingRegion` | `enum` | 0 | `YamaEngine/Network/NetworkMatchmaking.cs` | 3 |
| `MatchmakingMode` | `enum` | 0 | `YamaEngine/Network/NetworkMatchmaking.cs` | 4 |
| `GameMode` | `enum` | 0 | `YamaEngine/Network/NetworkMatchmaking.cs` | 5 |
| `SkillBucket` | `enum` | 0 | `YamaEngine/Network/NetworkMatchmaking.cs` | 6 |
| `PlayerMatchData` | `struct` | 5 | `YamaEngine/Network/NetworkMatchmaking.cs` | 8 |
| `MatchConfig` | `struct` | 7 | `YamaEngine/Network/NetworkMatchmaking.cs` | 17 |
| `MatchResult` | `struct` | 4 | `YamaEngine/Network/NetworkMatchmaking.cs` | 28 |
| `LeaderboardEntry` | `struct` | 5 | `YamaEngine/Network/NetworkMatchmaking.cs` | 36 |
| `MatchmakingQueue` | `class` | 7 | `YamaEngine/Network/NetworkMatchmaking.cs` | 45 |
| `SkillRatingSystem` | `class` | 6 | `YamaEngine/Network/NetworkMatchmaking.cs` | 104 |
| `Leaderboard` | `class` | 5 | `YamaEngine/Network/NetworkMatchmaking.cs` | 149 |
| `NetworkRole` | `enum` | 0 | `YamaEngine/Network/NetworkObjectSystem.cs` | 31 |
| `DestroyReason` | `enum` | 0 | `YamaEngine/Network/NetworkObjectSystem.cs` | 52 |
| `NetworkObject` | `class` | 37 | `YamaEngine/Network/NetworkObjectSystem.cs` | 74 |
| `NetworkObjectManager` | `class` | 17 | `YamaEngine/Network/NetworkObjectSystem.cs` | 415 |
| `NetworkSpawner` | `class` | 16 | `YamaEngine/Network/NetworkObjectSystem.cs` | 620 |
| `TickBuffer` | `class` | 18 | `YamaEngine/Network/NetworkPredictionReal.cs` | 32 |
| `ClientPredictorReal` | `class` | 17 | `YamaEngine/Network/NetworkPredictionReal.cs` | 173 |
| `RollbackNetcodeReal` | `class` | 21 | `YamaEngine/Network/NetworkPredictionReal.cs` | 476 |
| `NetworkTick` | `struct` | 6 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 34 |
| `InputState` | `struct` | 12 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 75 |
| `InputHistoryBuffer` | `class` | 8 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 148 |
| `StateSnapshot` | `struct` | 6 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 208 |
| `StateHistoryBuffer` | `class` | 7 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 239 |
| `ClientPrediction` | `class` | 11 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 282 |
| `ServerReconciliation` | `class` | 4 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 389 |
| `RollbackNetcode` | `class` | 6 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 422 |
| `LagCompensation` | `class` | 3 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 488 |
| `NetworkSmoothing` | `class` | 0 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 534 |
| `SmoothingMode` | `enum` | 9 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 537 |
| `JitterBuffer` | `class` | 7 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 655 |
| `NetworkSimulatedTime` | `class` | 11 | `YamaEngine/Network/NetworkPredictionSystem.cs` | 745 |
| `RpcPacketType` | `enum` | 0 | `YamaEngine/Network/NetworkRPCReal.cs` | 31 |
| `RPCMethodEntry` | `class` | 9 | `YamaEngine/Network/NetworkRPCReal.cs` | 48 |
| `RPCRegistryReal` | `class` | 10 | `YamaEngine/Network/NetworkRPCReal.cs` | 86 |
| `RPCDispatcherReal` | `class` | 15 | `YamaEngine/Network/NetworkRPCReal.cs` | 276 |
| `RPCStats` | `class` | 18 | `YamaEngine/Network/NetworkRPCReal.cs` | 689 |
| `NetworkReaderReal` | `class` | 48 | `YamaEngine/Network/NetworkReaderReal.cs` | 30 |
| `ReplayFrameData` | `class` | 11 | `YamaEngine/Network/NetworkReplaySystem.cs` | 31 |
| `ObjectSnapshot` | `class` | 8 | `YamaEngine/Network/NetworkReplaySystem.cs` | 80 |
| `ReplayEvent` | `class` | 6 | `YamaEngine/Network/NetworkReplaySystem.cs` | 115 |
| `ReplayCheckpoint` | `class` | 8 | `YamaEngine/Network/NetworkReplaySystem.cs` | 149 |
| `ReplayStream` | `class` | 0 | `YamaEngine/Network/NetworkReplaySystem.cs` | 189 |
| `ReplayHeader` | `class` | 20 | `YamaEngine/Network/NetworkReplaySystem.cs` | 192 |
| `ReplayRecorder` | `class` | 14 | `YamaEngine/Network/NetworkReplaySystem.cs` | 452 |
| `ReplayPlayer` | `class` | 23 | `YamaEngine/Network/NetworkReplaySystem.cs` | 553 |
| `ReplayViewer` | `class` | 10 | `YamaEngine/Network/NetworkReplaySystem.cs` | 722 |
| `ReplayExport` | `class` | 3 | `YamaEngine/Network/NetworkReplaySystem.cs` | 780 |
| `ReplicationCondition` | `enum` | 0 | `YamaEngine/Network/NetworkReplicationReal.cs` | 35 |
| `INetworkSerializableReal` | `interface` | 0 | `YamaEngine/Network/NetworkReplicationReal.cs` | 51 |
| `NetworkValueSerializer` | `class` | 4 | `YamaEngine/Network/NetworkReplicationReal.cs` | 65 |
| `ReplicatedPropertyReal` | `class` | 13 | `YamaEngine/Network/NetworkReplicationReal.cs` | 219 |
| `ReplicationSerializer` | `class` | 0 | `YamaEngine/Network/NetworkReplicationReal.cs` | 351 |
| `PropertyMetadata` | `class` | 7 | `YamaEngine/Network/NetworkReplicationReal.cs` | 358 |
| `DeltaSerializer` | `class` | 5 | `YamaEngine/Network/NetworkReplicationReal.cs` | 481 |
| `ReplicationEntry` | `struct` | 5 | `YamaEngine/Network/NetworkReplicationReal.cs` | 599 |
| `ReplicationPriorityQueue` | `class` | 8 | `YamaEngine/Network/NetworkReplicationReal.cs` | 612 |
| `NetworkObjectReplicator` | `class` | 15 | `YamaEngine/Network/NetworkReplicationReal.cs` | 754 |
| `ReplicationPriority` | `enum` | 0 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 26 |
| `NetworkPropertyAttribute` | `class` | 6 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 49 |
| `NetworkObjectAttribute` | `class` | 4 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 75 |
| `INetworkObject` | `interface` | 0 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 94 |
| `NetworkObjectBase` | `class` | 9 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 128 |
| `PropertyMetadata` | `class` | 6 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 147 |
| `NetworkObjectMetadata` | `class` | 7 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 172 |
| `NetworkObjectInstance` | `class` | 8 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 199 |
| `NetworkWriter` | `class` | 33 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 229 |
| `NetworkReader` | `class` | 27 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 424 |
| `ReplicationMessageType` | `enum` | 0 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 588 |
| `NetworkReplicationSystem` | `class` | 26 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 610 |
| `PropertyUpdate` | `struct` | 4 | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1944 |
| `NetworkSerializationWriter` | `class` | 48 | `YamaEngine/Network/NetworkSerializationReal.cs` | 36 |
| `VarIntUtility` | `class` | 11 | `YamaEngine/Network/NetworkSerializationReal.cs` | 544 |
| `FloatQuantizationUtility` | `class` | 10 | `YamaEngine/Network/NetworkSerializationReal.cs` | 694 |
| `CRC32Utility` | `class` | 8 | `YamaEngine/Network/NetworkSerializationReal.cs` | 882 |
| `BitWriter` | `class` | 14 | `YamaEngine/Network/NetworkSerializationReal.cs` | 1016 |
| `BitReader` | `class` | 13 | `YamaEngine/Network/NetworkSerializationReal.cs` | 1156 |
| `INetworkSerializable` | `interface` | 0 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 32 |
| `BitPacker` | `class` | 15 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 49 |
| `BitUnpacker` | `class` | 12 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 177 |
| `VarInt` | `class` | 6 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 295 |
| `FloatQuantizer` | `class` | 8 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 376 |
| `NetworkCRC32` | `class` | 4 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 486 |
| `MessageFragmenter` | `class` | 12 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 550 |
| `NetworkByteOrder` | `class` | 9 | `YamaEngine/Network/NetworkSerializationSystem.cs` | 748 |
| `SessionState` | `enum` | 0 | `YamaEngine/Network/NetworkSessionManager.cs` | 22 |
| `NetworkSessionManager` | `class` | 22 | `YamaEngine/Network/NetworkSessionManager.cs` | 40 |
| `SyncMode` | `enum` | 0 | `YamaEngine/Network/NetworkSynchronizer.cs` | 25 |
| `StateFlags` | `enum` | 0 | `YamaEngine/Network/NetworkSynchronizer.cs` | 41 |
| `ObjectState` | `class` | 13 | `YamaEngine/Network/NetworkSynchronizer.cs` | 69 |
| `DeltaResult` | `struct` | 3 | `YamaEngine/Network/NetworkSynchronizer.cs` | 114 |
| `SyncStatistics` | `class` | 10 | `YamaEngine/Network/NetworkSynchronizer.cs` | 129 |
| `SyncStateSnapshot` | `class` | 5 | `YamaEngine/Network/NetworkSynchronizer.cs` | 165 |
| `NetworkSynchronizer` | `class` | 28 | `YamaEngine/Network/NetworkSynchronizer.cs` | 187 |
| `PacketPriority` | `enum` | 0 | `YamaEngine/Network/NetworkTransportLayer.cs` | 31 |
| `NetworkPacket` | `struct` | 10 | `YamaEngine/Network/NetworkTransportLayer.cs` | 46 |
| `PacketType` | `enum` | 0 | `YamaEngine/Network/NetworkTransportLayer.cs` | 89 |
| `TransportConfig` | `class` | 20 | `YamaEngine/Network/NetworkTransportLayer.cs` | 120 |
| `ConnectionInfo` | `class` | 28 | `YamaEngine/Network/NetworkTransportLayer.cs` | 186 |
| `PendingPacket` | `class` | 8 | `YamaEngine/Network/NetworkTransportLayer.cs` | 284 |
| `ConnectionEventArgs` | `class` | 3 | `YamaEngine/Network/NetworkTransportLayer.cs` | 314 |
| `PacketReceivedEventArgs` | `class` | 2 | `YamaEngine/Network/NetworkTransportLayer.cs` | 324 |
| `NetworkTransportLayer` | `class` | 33 | `YamaEngine/Network/NetworkTransportLayer.cs` | 334 |
| `FragmentAssembler` | `class` | 4 | `YamaEngine/Network/NetworkTransportLayer.cs` | 2298 |
| `TransportChannel` | `enum` | 0 | `YamaEngine/Network/NetworkTransportReal.cs` | 34 |
| `UDPTransportReal` | `class` | 43 | `YamaEngine/Network/NetworkTransportReal.cs` | 64 |
| `TCPTransportReal` | `class` | 21 | `YamaEngine/Network/NetworkTransportReal.cs` | 992 |
| `PacketLossSimulator` | `class` | 8 | `YamaEngine/Network/NetworkTransportReal.cs` | 1410 |
| `BandwidthThrottler` | `class` | 8 | `YamaEngine/Network/NetworkTransportReal.cs` | 1474 |
| `NetworkWriterReal` | `class` | 54 | `YamaEngine/Network/NetworkWriterReal.cs` | 30 |
| `ReplicationMode` | `enum` | 0 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 33 |
| `ReplicatedAttribute` | `class` | 11 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 64 |
| `ReplicatedProperty` | `class` | 24 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 119 |
| `ReplicationConditions` | `class` | 4 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 290 |
| `NetworkVariable` | `class` | 17 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 327 |
| `NetworkVarFloat` | `class` | 9 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 449 |
| `NetworkVarInt` | `class` | 8 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 518 |
| `NetworkVarBool` | `class` | 8 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 554 |
| `NetworkVarString` | `class` | 7 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 590 |
| `NetworkVarVector3` | `class` | 8 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 625 |
| `NetworkVarQuaternion` | `class` | 8 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 696 |
| `DeltaPropertyReplicator` | `class` | 13 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 819 |
| `BandwidthOptimizer` | `class` | 6 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 970 |
| `ReplicationFrequencyController` | `class` | 4 | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1049 |
| `RpcTarget` | `enum` | 0 | `YamaEngine/Network/RPCSystem.cs` | 37 |
| `RpcDelivery` | `enum` | 0 | `YamaEngine/Network/RPCSystem.cs` | 52 |
| `RpcAttribute` | `class` | 9 | `YamaEngine/Network/RPCSystem.cs` | 73 |
| `RpcMethodInfo` | `class` | 11 | `YamaEngine/Network/RPCSystem.cs` | 129 |
| `RpcParameterSerializer` | `class` | 6 | `YamaEngine/Network/RPCSystem.cs` | 208 |
| `RpcConditionRegistry` | `class` | 4 | `YamaEngine/Network/RPCSystem.cs` | 427 |
| `RpcCall` | `class` | 13 | `YamaEngine/Network/RPCSystem.cs` | 464 |
| `RpcRegistry` | `class` | 11 | `YamaEngine/Network/RPCSystem.cs` | 518 |
| `RpcDispatcher` | `class` | 18 | `YamaEngine/Network/RPCSystem.cs` | 643 |
| `RpcCallStats` | `class` | 7 | `YamaEngine/Network/RPCSystem.cs` | 924 |
| `NetworkRPC` | `class` | 12 | `YamaEngine/Network/RPCSystem.cs` | 972 |
| `ReplicationConnectionView` | `class` | 5 | `YamaEngine/Network/ReplicationGraphReal.cs` | 27 |
| `ReplicationInterestObject` | `class` | 6 | `YamaEngine/Network/ReplicationGraphReal.cs` | 50 |
| `ReplicationGraphReal` | `class` | 18 | `YamaEngine/Network/ReplicationGraphReal.cs` | 74 |
| `RoomState` | `enum` | 0 | `YamaEngine/Network/RoomSystem.cs` | 34 |
| `RoomVisibility` | `enum` | 0 | `YamaEngine/Network/RoomSystem.cs` | 53 |
| `ChatMessageType` | `enum` | 0 | `YamaEngine/Network/RoomSystem.cs` | 68 |
| `RoomSettings` | `class` | 14 | `YamaEngine/Network/RoomSystem.cs` | 89 |
| `RoomPlayer` | `class` | 13 | `YamaEngine/Network/RoomSystem.cs` | 187 |
| `ChatMessage` | `class` | 7 | `YamaEngine/Network/RoomSystem.cs` | 237 |
| `Room` | `class` | 38 | `YamaEngine/Network/RoomSystem.cs` | 275 |
| `RoomManager` | `class` | 21 | `YamaEngine/Network/RoomSystem.cs` | 535 |
