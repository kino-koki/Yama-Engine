# 深度说明 · Networking

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 98 |
| 公开/受保护成员 | 820 |
| 源码行数 | 6976 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 10 |
| 平均成员/类型 | 8.37 |

---

## 结构画像

本组共 98 个类型声明，类型形态分布：`class` 69、`enum` 18、`struct` 9、`interface` 2。
公开/受保护成员 820 个，平均每个类型 8.37 个。
命名空间分布：`YamaEngine.Networking` 98。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Networking/NetworkReplication.cs` | 2490 | 30 | 231 |
| `YamaEngine/Networking/NetworkSystem.cs` | 2323 | 17 | 215 |
| `YamaEngine/Networking/OnlineSubsystem.cs` | 2163 | 51 | 374 |

## 行数最高的十个文件

- `YamaEngine/Networking/NetworkReplication.cs` — 2490 行
- `YamaEngine/Networking/NetworkSystem.cs` — 2323 行
- `YamaEngine/Networking/OnlineSubsystem.cs` — 2163 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 98 |
| `System.Text` | 98 |
| `YamaEngine.Core` | 98 |
| `System.Threading` | 68 |
| `System.Linq` | 51 |
| `System.Threading.Tasks` | 51 |
| `System.Numerics` | 47 |
| `System.Reflection` | 30 |
| `System.Runtime.CompilerServices` | 17 |
| `YamaEngine.Network` | 17 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Networking.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `NetRPCAttribute` | `class` | 2 | `YamaEngine/Networking/NetworkReplication.cs` | 35 |
| `RPCType` | `enum` | 0 | `YamaEngine/Networking/NetworkReplication.cs` | 42 |
| `DeliveryMode` | `enum` | 0 | `YamaEngine/Networking/NetworkReplication.cs` | 53 |
| `BitWriter` | `class` | 15 | `YamaEngine/Networking/NetworkReplication.cs` | 74 |
| `BitReader` | `class` | 13 | `YamaEngine/Networking/NetworkReplication.cs` | 202 |
| `ReplicatedProperty` | `class` | 13 | `YamaEngine/Networking/NetworkReplication.cs` | 310 |
| `ReplicatedObject` | `class` | 9 | `YamaEngine/Networking/NetworkReplication.cs` | 341 |
| `PropertyHasher` | `class` | 2 | `YamaEngine/Networking/NetworkReplication.cs` | 373 |
| `RPCRegistry` | `class` | 7 | `YamaEngine/Networking/NetworkReplication.cs` | 434 |
| `RelevanceQuery` | `struct` | 6 | `YamaEngine/Networking/NetworkReplication.cs` | 486 |
| `RelevanceCalculator` | `class` | 2 | `YamaEngine/Networking/NetworkReplication.cs` | 506 |
| `NetworkClock` | `class` | 17 | `YamaEngine/Networking/NetworkReplication.cs` | 572 |
| `EntitySnapshot` | `struct` | 7 | `YamaEngine/Networking/NetworkReplication.cs` | 750 |
| `SnapshotInterpolator` | `class` | 9 | `YamaEngine/Networking/NetworkReplication.cs` | 773 |
| `PredictedMove` | `struct` | 6 | `YamaEngine/Networking/NetworkReplication.cs` | 931 |
| `ClientPredictionSystem` | `class` | 8 | `YamaEngine/Networking/NetworkReplication.cs` | 951 |
| `HitboxSnapshot` | `struct` | 5 | `YamaEngine/Networking/NetworkReplication.cs` | 1055 |
| `LagCompensator` | `class` | 4 | `YamaEngine/Networking/NetworkReplication.cs` | 1073 |
| `DeltaCompressor` | `class` | 2 | `YamaEngine/Networking/NetworkReplication.cs` | 1180 |
| `ConnectionManager` | `class` | 9 | `YamaEngine/Networking/NetworkReplication.cs` | 1303 |
| `RoomState` | `enum` | 0 | `YamaEngine/Networking/NetworkReplication.cs` | 1420 |
| `NetworkRoom` | `class` | 15 | `YamaEngine/Networking/NetworkReplication.cs` | 1423 |
| `LobbySystem` | `class` | 9 | `YamaEngine/Networking/NetworkReplication.cs` | 1476 |
| `TransportStats` | `struct` | 5 | `YamaEngine/Networking/NetworkReplication.cs` | 1564 |
| `INetworkTransport` | `interface` | 0 | `YamaEngine/Networking/NetworkReplication.cs` | 1586 |
| `TransportEventType` | `enum` | 0 | `YamaEngine/Networking/NetworkReplication.cs` | 1614 |
| `TransportEvent` | `struct` | 5 | `YamaEngine/Networking/NetworkReplication.cs` | 1617 |
| `EnetTransportStub` | `class` | 17 | `YamaEngine/Networking/NetworkReplication.cs` | 1638 |
| `ServerInputQueue` | `class` | 11 | `YamaEngine/Networking/NetworkReplication.cs` | 1771 |
| `NetworkReplicationSystem` | `class` | 33 | `YamaEngine/Networking/NetworkReplication.cs` | 1874 |
| `PacketType` | `enum` | 0 | `YamaEngine/Networking/NetworkSystem.cs` | 32 |
| `ReplicationFlags` | `enum` | 0 | `YamaEngine/Networking/NetworkSystem.cs` | 57 |
| `NetMode` | `enum` | 0 | `YamaEngine/Networking/NetworkSystem.cs` | 74 |
| `ChannelType` | `enum` | 0 | `YamaEngine/Networking/NetworkSystem.cs` | 87 |
| `RingBuffer` | `class` | 10 | `YamaEngine/Networking/NetworkSystem.cs` | 110 |
| `NetworkPacket` | `class` | 18 | `YamaEngine/Networking/NetworkSystem.cs` | 187 |
| `NetworkConnection` | `class` | 32 | `YamaEngine/Networking/NetworkSystem.cs` | 242 |
| `NetworkEntity` | `class` | 24 | `YamaEngine/Networking/NetworkSystem.cs` | 322 |
| `NetworkRPC` | `struct` | 11 | `YamaEngine/Networking/NetworkSystem.cs` | 381 |
| `FragmentReassembler` | `class` | 15 | `YamaEngine/Networking/NetworkSystem.cs` | 415 |
| `ReliableChannel` | `class` | 8 | `YamaEngine/Networking/NetworkSystem.cs` | 606 |
| `UnreliableChannel` | `class` | 5 | `YamaEngine/Networking/NetworkSystem.cs` | 773 |
| `ClientInputFrame` | `struct` | 8 | `YamaEngine/Networking/NetworkSystem.cs` | 844 |
| `ClientPredictionEngine` | `class` | 10 | `YamaEngine/Networking/NetworkSystem.cs` | 868 |
| `InterpolationSnapshot` | `struct` | 5 | `YamaEngine/Networking/NetworkSystem.cs` | 1000 |
| `EntityInterpolationEngine` | `class` | 8 | `YamaEngine/Networking/NetworkSystem.cs` | 1019 |
| `NetworkSystem` | `class` | 61 | `YamaEngine/Networking/NetworkSystem.cs` | 1166 |
| `OnlinePlatform` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 48 |
| `OnlineLoginStatus` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 69 |
| `OnlinePresenceStatus` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 84 |
| `OnlineSessionVisibility` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 99 |
| `OnlineAccount` | `class` | 12 | `YamaEngine/Networking/OnlineSubsystem.cs` | 119 |
| `AuthToken` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 158 |
| `IOnlineSubsystem` | `interface` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 187 |
| `OnlineIdentity` | `class` | 15 | `YamaEngine/Networking/OnlineSubsystem.cs` | 241 |
| `OnlineSessionSettings` | `class` | 12 | `YamaEngine/Networking/OnlineSubsystem.cs` | 368 |
| `OnlineSessionSearchResult` | `class` | 10 | `YamaEngine/Networking/OnlineSubsystem.cs` | 410 |
| `SessionSearchFilter` | `class` | 7 | `YamaEngine/Networking/OnlineSubsystem.cs` | 444 |
| `OnlineSessionEventType` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 469 |
| `OnlineSessionEventArgs` | `class` | 5 | `YamaEngine/Networking/OnlineSubsystem.cs` | 481 |
| `OnlineActiveSession` | `class` | 8 | `YamaEngine/Networking/OnlineSubsystem.cs` | 493 |
| `OnlineSession` | `class` | 19 | `YamaEngine/Networking/OnlineSubsystem.cs` | 510 |
| `OnlinePresenceInfo` | `class` | 5 | `YamaEngine/Networking/OnlineSubsystem.cs` | 744 |
| `OnlinePresence` | `class` | 11 | `YamaEngine/Networking/OnlineSubsystem.cs` | 757 |
| `FriendState` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 817 |
| `OnlineFriend` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 820 |
| `OnlineFriends` | `class` | 21 | `YamaEngine/Networking/OnlineSubsystem.cs` | 834 |
| `LeaderboardEntry` | `class` | 5 | `YamaEngine/Networking/OnlineSubsystem.cs` | 943 |
| `LeaderboardSortMethod` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 953 |
| `OnlineLeaderboards` | `class` | 10 | `YamaEngine/Networking/OnlineSubsystem.cs` | 959 |
| `AchievementDefinition` | `class` | 7 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1060 |
| `AchievementProgress` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1072 |
| `OnlineAchievements` | `class` | 15 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1086 |
| `CloudSaveConflictResolution` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1171 |
| `CloudSaveEntry` | `class` | 5 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1186 |
| `OnlineCloudSave` | `class` | 14 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1200 |
| `MatchmakingRule` | `class` | 9 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1329 |
| `MatchmakingPlayer` | `class` | 7 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1360 |
| `MatchmakingResult` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1372 |
| `OnlineMatchmaking` | `class` | 18 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1386 |
| `VoiceCodec` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1530 |
| `VoiceParticipant` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1533 |
| `OnlineVoice` | `class` | 23 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1547 |
| `LobbyMember` | `class` | 5 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1680 |
| `OnlineLobbyData` | `class` | 10 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1690 |
| `LobbySearchResult` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1706 |
| `LobbyEventType` | `enum` | 0 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1717 |
| `OnlineLobby` | `class` | 15 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1725 |
| `OnlineSubsystemBase` | `class` | 37 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1882 |
| `SteamOnlineSubsystem` | `class` | 4 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1981 |
| `SteamIdentity` | `class` | 2 | `YamaEngine/Networking/OnlineSubsystem.cs` | 1997 |
| `EpicOnlineSubsystem` | `class` | 3 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2011 |
| `PSNOnlineSubsystem` | `class` | 3 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2024 |
| `XboxOnlineSubsystem` | `class` | 3 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2036 |
| `NullOnlineSubsystem` | `class` | 2 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2048 |
| `GuestOnlineSubsystem` | `class` | 3 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2055 |
| `OnlineSubsystemFactory` | `class` | 6 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2078 |
| `OnlineSubsystemConfig` | `class` | 7 | `YamaEngine/Networking/OnlineSubsystem.cs` | 2140 |
