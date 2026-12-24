# 签名倒排索引 · `YamaEngine.Networking`

> 820 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 820 |
| 不同成员名 | 593 |
| 涉及类型 | 78 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AcceptInvite` | `OnlineFriends` | `virtual bool AcceptInvite(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 876 |
| `AchievementId` | `AchievementProgress` | `string AchievementId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1074 |
| `AckBits` | `NetworkPacket` | `uint AckBits` | `YamaEngine/Networking/NetworkSystem.cs` | 196 |
| `AckNumber` | `NetworkPacket` | `int AckNumber` | `YamaEngine/Networking/NetworkSystem.cs` | 194 |
| `ActiveCount` | `ConnectionManager` | `int ActiveCount` | `YamaEngine/Networking/NetworkReplication.cs` | 1398 |
| `ActiveSubsystem` | `OnlineSubsystemFactory` | `static IOnlineSubsystem? ActiveSubsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2081 |
| `AddConnection` | `ConnectionManager` | `void AddConnection(NetworkConnection conn)` | `YamaEngine/Networking/NetworkReplication.cs` | 1317 |
| `AddPlayerToPool` | `OnlineMatchmaking` | `virtual void AddPlayerToPool(MatchmakingPlayer player)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1512 |
| `AddProgress` | `OnlineAchievements` | `virtual void AddProgress(string achievementId, int delta)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1141 |
| `AddedAt` | `OnlineFriend` | `DateTime AddedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 826 |
| `Address` | `NetworkConnection` | `string Address = string.Empty` | `YamaEngine/Networking/NetworkSystem.cs` | 247 |
| `Age` | `FragmentReassembler` | `float Age` | `YamaEngine/Networking/NetworkSystem.cs` | 436 |
| `AlignToByte` | `BitReader` | `void AlignToByte()` | `YamaEngine/Networking/NetworkReplication.cs` | 300 |
| `AlignToByte` | `BitWriter` | `void AlignToByte()` | `YamaEngine/Networking/NetworkReplication.cs` | 177 |
| `ApiKey` | `OnlineSubsystemConfig` | `string ApiKey = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2152 |
| `AppId` | `OnlineSubsystemConfig` | `string AppId = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2149 |
| `Attributes` | `LobbyMember` | `Dictionary<string, string> Attributes` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1685 |
| `Attributes` | `LobbySearchResult` | `Dictionary<string, string> Attributes` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1713 |
| `Attributes` | `OnlineAccount` | `Dictionary<string, string> Attributes` | `YamaEngine/Networking/OnlineSubsystem.cs` | 152 |
| `AudioLevel` | `VoiceParticipant` | `float AudioLevel` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1540 |
| `AuthToken` | `OnlineIdentity` | `AuthToken? AuthToken` | `YamaEngine/Networking/OnlineSubsystem.cs` | 256 |
| `AvatarUrl` | `OnlineAccount` | `string AvatarUrl` | `YamaEngine/Networking/OnlineSubsystem.cs` | 134 |
| `AvatarUrl` | `OnlineFriend` | `string AvatarUrl` | `YamaEngine/Networking/OnlineSubsystem.cs` | 824 |
| `AverageLatency` | `NetworkSystem` | `float AverageLatency` | `YamaEngine/Networking/NetworkSystem.cs` | 1280 |
| `BitLength` | `BitWriter` | `int BitLength` | `YamaEngine/Networking/NetworkReplication.cs` | 86 |
| `BitReader` | `BitReader` | `BitReader(byte[] buffer, int length)` | `YamaEngine/Networking/NetworkReplication.cs` | 207 |
| `BitWriter` | `BitWriter` | `BitWriter(int capacityBytes = 1024)` | `YamaEngine/Networking/NetworkReplication.cs` | 79 |
| `BitsRemaining` | `BitReader` | `int BitsRemaining` | `YamaEngine/Networking/NetworkReplication.cs` | 214 |
| `BlockUser` | `OnlineFriends` | `virtual void BlockUser(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 909 |
| `Broadcast` | `EnetTransportStub` | `void Broadcast(byte[] data, int length, DeliveryMode mode)` | `YamaEngine/Networking/NetworkReplication.cs` | 1743 |
| `Broadcast` | `NetworkRoom` | `void Broadcast(NetworkPacket packet, Guid? except = null)` | `YamaEngine/Networking/NetworkReplication.cs` | 1463 |
| `BuildVersion` | `OnlineSessionSettings` | `string BuildVersion = "1.0.0"` | `YamaEngine/Networking/OnlineSubsystem.cs` | 404 |
| `ByteLength` | `BitWriter` | `int ByteLength` | `YamaEngine/Networking/NetworkReplication.cs` | 88 |
| `BytesReceived` | `NetworkConnection` | `int BytesReceived` | `YamaEngine/Networking/NetworkSystem.cs` | 277 |
| `BytesReceived` | `TransportStats` | `ulong BytesReceived` | `YamaEngine/Networking/NetworkReplication.cs` | 1569 |
| `BytesSent` | `NetworkConnection` | `int BytesSent` | `YamaEngine/Networking/NetworkSystem.cs` | 275 |
| `BytesSent` | `TransportStats` | `ulong BytesSent` | `YamaEngine/Networking/NetworkReplication.cs` | 1567 |
| `CallClientRPC` | `NetworkReplicationSystem` | `void CallClientRPC(Guid targetConn, string name, Action<BitWriter>? writeArgs = null, DeliveryMode mode = DeliveryMode.ReliableOrdered)` | `YamaEngine/Networking/NetworkReplication.cs` | 2122 |
| `CallMulticastRPC` | `NetworkReplicationSystem` | `void CallMulticastRPC(string name, Action<BitWriter>? writeArgs = null, DeliveryMode mode = DeliveryMode.ReliableOrdered)` | `YamaEngine/Networking/NetworkReplication.cs` | 2133 |
| `CallServerRPC` | `NetworkReplicationSystem` | `void CallServerRPC(string name, Action<BitWriter>? writeArgs = null, DeliveryMode mode = DeliveryMode.ReliableOrdered)` | `YamaEngine/Networking/NetworkReplication.cs` | 2111 |
| `CancelMatchmaking` | `OnlineMatchmaking` | `virtual void CancelMatchmaking()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1433 |
| `Capacity` | `RingBuffer` | `int Capacity` | `YamaEngine/Networking/NetworkSystem.cs` | 117 |
| `Channel` | `NetworkPacket` | `ChannelType Channel = ChannelType.UnreliableUnordered` | `YamaEngine/Networking/NetworkSystem.cs` | 214 |
| `Clear` | `ConnectionManager` | `void Clear()` | `YamaEngine/Networking/NetworkReplication.cs` | 1412 |
| `Clear` | `EntityInterpolationEngine` | `void Clear()` | `YamaEngine/Networking/NetworkSystem.cs` | 1153 |
| `Clear` | `FragmentReassembler` | `void Clear()` | `YamaEngine/Networking/NetworkSystem.cs` | 590 |
| `Clear` | `LagCompensator` | `void Clear()` | `YamaEngine/Networking/NetworkReplication.cs` | 1167 |
| `Clear` | `RPCRegistry` | `void Clear()` | `YamaEngine/Networking/NetworkReplication.cs` | 474 |
| `Clear` | `RingBuffer` | `void Clear()` | `YamaEngine/Networking/NetworkSystem.cs` | 161 |
| `Clear` | `ServerInputQueue` | `void Clear()` | `YamaEngine/Networking/NetworkReplication.cs` | 1854 |
| `Clear` | `SnapshotInterpolator` | `void Clear()` | `YamaEngine/Networking/NetworkReplication.cs` | 918 |
| `ClearConnection` | `ServerInputQueue` | `void ClearConnection(Guid connectionId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1847 |
| `ClearGamePresence` | `OnlinePresence` | `virtual void ClearGamePresence()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 802 |
| `ClearRooms` | `LobbySystem` | `void ClearRooms()` | `YamaEngine/Networking/NetworkReplication.cs` | 1549 |
| `Clock` | `NetworkReplicationSystem` | `NetworkClock Clock` | `YamaEngine/Networking/NetworkReplication.cs` | 1917 |
| `Compute` | `RelevanceCalculator` | `static float Compute(ReplicatedObject obj, RelevanceQuery query)` | `YamaEngine/Networking/NetworkReplication.cs` | 509 |
| `ComputeHash` | `PropertyHasher` | `static ulong ComputeHash(object? value)` | `YamaEngine/Networking/NetworkReplication.cs` | 376 |
| `Condition` | `ReplicatedProperty` | `string Condition = string.Empty` | `YamaEngine/Networking/NetworkReplication.cs` | 325 |
| `Configure` | `OnlineVoice` | `virtual void Configure(VoiceCodec codec, int sampleRate, int bitrate)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1569 |
| `Connect` | `EnetTransportStub` | `bool Connect(string host, int port)` | `YamaEngine/Networking/NetworkReplication.cs` | 1676 |
| `Connect` | `NetworkSystem` | `bool Connect(string address, int port, string playerName)` | `YamaEngine/Networking/NetworkSystem.cs` | 1360 |
| `ConnectPeer` | `NetworkSystem` | `bool ConnectPeer(string address, int port, string peerName)` | `YamaEngine/Networking/NetworkSystem.cs` | 1422 |
| `ConnectedAt` | `NetworkConnection` | `DateTime ConnectedAt` | `YamaEngine/Networking/NetworkSystem.cs` | 257 |
| `ConnectionCount` | `NetworkSystem` | `int ConnectionCount` | `YamaEngine/Networking/NetworkSystem.cs` | 1247 |
| `ConnectionId` | `TransportEvent` | `Guid ConnectionId` | `YamaEngine/Networking/NetworkReplication.cs` | 1622 |
| `ConnectionTime` | `NetworkConnection` | `TimeSpan ConnectionTime` | `YamaEngine/Networking/NetworkSystem.cs` | 259 |
| `Connections` | `ConnectionManager` | `IReadOnlyList<NetworkConnection> Connections` | `YamaEngine/Networking/NetworkReplication.cs` | 1409 |
| `Connections` | `NetworkReplicationSystem` | `ConnectionManager Connections` | `YamaEngine/Networking/NetworkReplication.cs` | 1913 |
| `CorrectionCount` | `ClientPredictionEngine` | `int CorrectionCount` | `YamaEngine/Networking/NetworkSystem.cs` | 898 |
| `CorrectionCount` | `ClientPredictionSystem` | `int CorrectionCount` | `YamaEngine/Networking/NetworkReplication.cs` | 968 |
| `CorrectionSmoothing` | `ClientPredictionEngine` | `float CorrectionSmoothing` | `YamaEngine/Networking/NetworkSystem.cs` | 892 |
| `Count` | `RPCRegistry` | `int Count` | `YamaEngine/Networking/NetworkReplication.cs` | 471 |
| `Count` | `RingBuffer` | `int Count` | `YamaEngine/Networking/NetworkSystem.cs` | 120 |
| `CountryCode` | `OnlineAccount` | `string CountryCode` | `YamaEngine/Networking/OnlineSubsystem.cs` | 137 |
| `Create` | `OnlineSubsystemFactory` | `static IOnlineSubsystem Create(OnlinePlatform platform, NetworkReplicationSystem? networkReplication = null)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2084 |
| `CreateAchievements` | `OnlineSubsystemBase` | `virtual OnlineAchievements CreateAchievements()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1941 |
| `CreateAndActivate` | `OnlineSubsystemFactory` | `static IOnlineSubsystem CreateAndActivate(OnlinePlatform platform, NetworkReplicationSystem? networkReplication = null)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2103 |
| `CreateCloudSave` | `OnlineSubsystemBase` | `virtual OnlineCloudSave CreateCloudSave()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1942 |
| `CreateFriends` | `OnlineSubsystemBase` | `virtual OnlineFriends CreateFriends()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1939 |
| `CreateIdentity` | `OnlineSubsystemBase` | `virtual OnlineIdentity CreateIdentity()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1936 |
| `CreateIdentity` | `SteamOnlineSubsystem` | `override OnlineIdentity CreateIdentity()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1986 |
| `CreateLeaderboards` | `OnlineSubsystemBase` | `virtual OnlineLeaderboards CreateLeaderboards()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1940 |
| `CreateLobby` | `OnlineLobby` | `virtual OnlineLobbyData CreateLobby(string name, int maxMembers, OnlineSessionVisibility visibility = OnlineSessionVisibility.Public)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1739 |
| `CreateLobby` | `OnlineSubsystemBase` | `virtual OnlineLobby CreateLobby()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1945 |
| `CreateMatchmaking` | `OnlineSubsystemBase` | `virtual OnlineMatchmaking CreateMatchmaking()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1943 |
| `CreatePacket` | `ReliableChannel` | `NetworkPacket CreatePacket(byte[] data, int length, bool ordered)` | `YamaEngine/Networking/NetworkSystem.cs` | 630 |
| `CreatePacket` | `UnreliableChannel` | `NetworkPacket CreatePacket(byte[] data, int length, bool sequenced)` | `YamaEngine/Networking/NetworkSystem.cs` | 784 |
| `CreatePresence` | `OnlineSubsystemBase` | `virtual OnlinePresence CreatePresence()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1938 |
| `CreateRoom` | `LobbySystem` | `NetworkRoom CreateRoom(string name, string map, int maxPlayers, Guid hostConnId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1488 |
| `CreateSession` | `OnlineSubsystemBase` | `virtual OnlineSession CreateSession()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1937 |
| `CreateSessionAsync` | `OnlineSession` | `virtual async Task<bool> CreateSessionAsync(OnlineSessionSettings settings)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 540 |
| `CreateSyncRequest` | `NetworkClock` | `uint CreateSyncRequest(out float requestTime)` | `YamaEngine/Networking/NetworkReplication.cs` | 657 |
| `CreateVoice` | `OnlineSubsystemBase` | `virtual OnlineVoice CreateVoice()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1944 |
| `CreatedAt` | `NetworkRoom` | `DateTime CreatedAt = DateTime.Now` | `YamaEngine/Networking/NetworkReplication.cs` | 1440 |
| `CreatedAt` | `OnlineActiveSession` | `DateTime CreatedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 500 |
| `CreatedAt` | `OnlineLobbyData` | `DateTime CreatedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1699 |
| `CurrentLobby` | `OnlineLobby` | `OnlineLobbyData? CurrentLobby` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1730 |
| `CurrentPlayers` | `OnlineSessionSearchResult` | `int CurrentPlayers` | `YamaEngine/Networking/OnlineSubsystem.cs` | 422 |
| `CurrentProgress` | `AchievementProgress` | `int CurrentProgress` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1075 |
| `CurrentSession` | `OnlineSession` | `OnlineActiveSession? CurrentSession` | `YamaEngine/Networking/OnlineSubsystem.cs` | 515 |
| `CurrentUser` | `OnlineIdentity` | `OnlineAccount? CurrentUser` | `YamaEngine/Networking/OnlineSubsystem.cs` | 253 |
| `Data` | `CloudSaveEntry` | `byte[] Data` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1189 |
| `Data` | `NetworkPacket` | `byte[] Data = Array.Empty<byte>()` | `YamaEngine/Networking/NetworkSystem.cs` | 202 |
| `Data` | `NetworkRPC` | `byte[] Data = Array.Empty<byte>()` | `YamaEngine/Networking/NetworkSystem.cs` | 398 |
| `Data` | `TransportEvent` | `byte[] Data` | `YamaEngine/Networking/NetworkReplication.cs` | 1624 |
| `DataLength` | `NetworkPacket` | `int DataLength` | `YamaEngine/Networking/NetworkSystem.cs` | 204 |
| `DataLength` | `TransportEvent` | `int DataLength` | `YamaEngine/Networking/NetworkReplication.cs` | 1626 |
| `DeleteAsync` | `OnlineCloudSave` | `virtual async Task<bool> DeleteAsync(string key)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1309 |
| `DeltaTime` | `ClientInputFrame` | `float DeltaTime` | `YamaEngine/Networking/NetworkSystem.cs` | 851 |
| `DeltaTime` | `PredictedMove` | `float DeltaTime` | `YamaEngine/Networking/NetworkReplication.cs` | 940 |
| `DeltaTime` | `ServerInputQueue` | `float DeltaTime` | `YamaEngine/Networking/NetworkReplication.cs` | 1779 |
| `Description` | `AchievementDefinition` | `string Description` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1064 |
| `DestroyEntity` | `NetworkSystem` | `void DestroyEntity(int entityId)` | `YamaEngine/Networking/NetworkSystem.cs` | 2030 |
| `DestroyRoom` | `LobbySystem` | `void DestroyRoom(Guid roomId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1523 |
| `DestroySession` | `OnlineSession` | `virtual void DestroySession()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 684 |
| `DetectConflict` | `OnlineCloudSave` | `virtual bool DetectConflict(string key)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1264 |
| `DeviceId` | `CloudSaveEntry` | `string DeviceId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1192 |
| `DirtyFlags` | `NetworkEntity` | `ReplicationFlags DirtyFlags` | `YamaEngine/Networking/NetworkSystem.cs` | 337 |
| `DirtyFlags` | `ReplicatedObject` | `ReplicationFlags DirtyFlags` | `YamaEngine/Networking/NetworkReplication.cs` | 352 |
| `Disconnect` | `EnetTransportStub` | `void Disconnect(Guid connectionId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1687 |
| `DisplayName` | `AchievementDefinition` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1063 |
| `DisplayName` | `LeaderboardEntry` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 947 |
| `DisplayName` | `LobbyMember` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1683 |
| `DisplayName` | `MatchmakingPlayer` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1363 |
| `DisplayName` | `OnlineAccount` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 128 |
| `DisplayName` | `OnlineFriend` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 823 |
| `DisplayName` | `VoiceParticipant` | `string DisplayName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1536 |
| `Dispose` | `NetworkReplicationSystem` | `void Dispose()` | `YamaEngine/Networking/NetworkReplication.cs` | 1978 |
| `DownloadAsync` | `OnlineCloudSave` | `virtual async Task<CloudSaveEntry?> DownloadAsync(string key)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1241 |
| `EnableInterpolation` | `NetworkSystem` | `void EnableInterpolation(bool enabled)` | `YamaEngine/Networking/NetworkSystem.cs` | 2295 |
| `EnableLagCompensation` | `NetworkSystem` | `void EnableLagCompensation(bool enabled)` | `YamaEngine/Networking/NetworkSystem.cs` | 2288 |
| `Enabled` | `LagCompensator` | `bool Enabled` | `YamaEngine/Networking/NetworkReplication.cs` | 1081 |
| `EntityCount` | `NetworkSystem` | `int EntityCount` | `YamaEngine/Networking/NetworkSystem.cs` | 1249 |
| `EntityId` | `InterpolationSnapshot` | `int EntityId` | `YamaEngine/Networking/NetworkSystem.cs` | 1003 |
| `EntityId` | `NetworkEntity` | `int EntityId` | `YamaEngine/Networking/NetworkSystem.cs` | 325 |
| `ErrorTolerance` | `ClientPredictionEngine` | `float ErrorTolerance` | `YamaEngine/Networking/NetworkSystem.cs` | 886 |
| `EventType` | `OnlineSessionEventArgs` | `OnlineSessionEventType EventType` | `YamaEngine/Networking/OnlineSubsystem.cs` | 483 |
| `ExpiresAt` | `AuthToken` | `DateTime ExpiresAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 167 |
| `ExpiryTime` | `NetworkRPC` | `float ExpiryTime = 5f` | `YamaEngine/Networking/NetworkSystem.cs` | 402 |
| `ExtraData` | `ClientInputFrame` | `byte[]? ExtraData` | `YamaEngine/Networking/NetworkSystem.cs` | 861 |
| `ExtraData` | `ServerInputQueue` | `byte[]? ExtraData` | `YamaEngine/Networking/NetworkReplication.cs` | 1780 |
| `ExtrapolationEnabled` | `EntityInterpolationEngine` | `bool ExtrapolationEnabled` | `YamaEngine/Networking/NetworkSystem.cs` | 1042 |
| `ExtrapolationEnabled` | `SnapshotInterpolator` | `bool ExtrapolationEnabled` | `YamaEngine/Networking/NetworkReplication.cs` | 797 |
| `FindSessionsAsync` | `OnlineSession` | `virtual async Task<List<OnlineSessionSearchResult>> FindSessionsAsync(SessionSearchFilter filter, int maxResults = 50)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 576 |
| `Fragment` | `FragmentReassembler` | `List<NetworkPacket> Fragment(byte[] data, int length)` | `YamaEngine/Networking/NetworkSystem.cs` | 467 |
| `FragmentCount` | `FragmentReassembler` | `readonly int FragmentCount` | `YamaEngine/Networking/NetworkSystem.cs` | 432 |
| `FragmentCount` | `NetworkPacket` | `int FragmentCount` | `YamaEngine/Networking/NetworkSystem.cs` | 220 |
| `FragmentIndex` | `NetworkPacket` | `int FragmentIndex` | `YamaEngine/Networking/NetworkSystem.cs` | 218 |
| `FragmentSet` | `FragmentReassembler` | `FragmentSet(int messageId, int fragmentCount)` | `YamaEngine/Networking/NetworkSystem.cs` | 438 |
| `FragmentSize` | `FragmentReassembler` | `const int FragmentSize = 1024` | `YamaEngine/Networking/NetworkSystem.cs` | 418 |
| `Fragments` | `FragmentReassembler` | `readonly byte[][] Fragments` | `YamaEngine/Networking/NetworkSystem.cs` | 433 |
| `FrustumCulling` | `RelevanceQuery` | `bool FrustumCulling` | `YamaEngine/Networking/NetworkReplication.cs` | 493 |
| `FrustumMax` | `RelevanceQuery` | `Vector3 FrustumMax` | `YamaEngine/Networking/NetworkReplication.cs` | 497 |
| `FrustumMin` | `RelevanceQuery` | `Vector3 FrustumMin` | `YamaEngine/Networking/NetworkReplication.cs` | 495 |
| `GameMode` | `OnlineSessionSearchResult` | `string GameMode` | `YamaEngine/Networking/OnlineSubsystem.cs` | 434 |
| `GameMode` | `OnlineSessionSettings` | `string GameMode = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 392 |
| `GameName` | `OnlinePresenceInfo` | `string GameName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 748 |
| `GetAchievements` | `OnlineSubsystemBase` | `OnlineAchievements GetAchievements()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1954 |
| `GetActive` | `OnlineSubsystemFactory` | `static IOnlineSubsystem? GetActive()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2116 |
| `GetActivePlayerCount` | `NetworkSystem` | `int GetActivePlayerCount()` | `YamaEngine/Networking/NetworkSystem.cs` | 2252 |
| `GetAllConnections` | `NetworkSystem` | `List<NetworkConnection> GetAllConnections()` | `YamaEngine/Networking/NetworkSystem.cs` | 2245 |
| `GetAllEntities` | `NetworkSystem` | `List<NetworkEntity> GetAllEntities()` | `YamaEngine/Networking/NetworkSystem.cs` | 2106 |
| `GetAllProgress` | `OnlineAchievements` | `virtual IReadOnlyList<AchievementProgress> GetAllProgress()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1152 |
| `GetCloudSave` | `OnlineSubsystemBase` | `OnlineCloudSave GetCloudSave()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1955 |
| `GetCompletionRatio` | `OnlineAchievements` | `virtual float GetCompletionRatio()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1160 |
| `GetConnection` | `NetworkSystem` | `NetworkConnection? GetConnection(Guid id)` | `YamaEngine/Networking/NetworkSystem.cs` | 2227 |
| `GetConnectionByPlayerId` | `NetworkSystem` | `NetworkConnection? GetConnectionByPlayerId(int playerId)` | `YamaEngine/Networking/NetworkSystem.cs` | 2234 |
| `GetEntity` | `NetworkSystem` | `NetworkEntity? GetEntity(int entityId)` | `YamaEngine/Networking/NetworkSystem.cs` | 2099 |
| `GetFriendPresence` | `OnlinePresence` | `virtual OnlinePresenceInfo GetFriendPresence(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 791 |
| `GetFriends` | `OnlineSubsystemBase` | `OnlineFriends GetFriends()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1952 |
| `GetFriendsList` | `OnlineFriends` | `virtual IReadOnlyList<OnlineFriend> GetFriendsList()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 850 |
| `GetIdentity` | `OnlineSubsystemBase` | `OnlineIdentity GetIdentity()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1949 |
| `GetInterpolatedState` | `NetworkSystem` | `bool GetInterpolatedState(int entityId, float renderTime,` | `YamaEngine/Networking/NetworkSystem.cs` | 2148 |
| `GetLastProcessedSequence` | `ServerInputQueue` | `uint GetLastProcessedSequence(Guid connectionId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1841 |
| `GetLeaderboards` | `OnlineSubsystemBase` | `OnlineLeaderboards GetLeaderboards()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1953 |
| `GetLobby` | `OnlineSubsystemBase` | `OnlineLobby GetLobby()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1958 |
| `GetLocalAccounts` | `OnlineIdentity` | `IReadOnlyList<OnlineAccount> GetLocalAccounts()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 358 |
| `GetMatchmaking` | `OnlineSubsystemBase` | `OnlineMatchmaking GetMatchmaking()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1956 |
| `GetObject` | `NetworkReplicationSystem` | `ReplicatedObject? GetObject(int networkId)` | `YamaEngine/Networking/NetworkReplication.cs` | 2044 |
| `GetParticipants` | `OnlineVoice` | `virtual IReadOnlyList<VoiceParticipant> GetParticipants(string roomId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1669 |
| `GetPendingInvites` | `OnlineFriends` | `virtual IReadOnlyList<OnlineFriend> GetPendingInvites()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 854 |
| `GetPresence` | `OnlineSubsystemBase` | `OnlinePresence GetPresence()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1951 |
| `GetProgress` | `OnlineAchievements` | `virtual AchievementProgress? GetProgress(string achievementId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1148 |
| `GetRank` | `OnlineLeaderboards` | `virtual int GetRank(string leaderboardName)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1043 |
| `GetRoomOfConnection` | `LobbySystem` | `NetworkRoom? GetRoomOfConnection(Guid connId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1535 |
| `GetServerConnectionId` | `NetworkSystem` | `Guid GetServerConnectionId()` | `YamaEngine/Networking/NetworkSystem.cs` | 2264 |
| `GetSession` | `OnlineSubsystemBase` | `OnlineSession GetSession()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1950 |
| `GetStats` | `EnetTransportStub` | `TransportStats GetStats()` | `YamaEngine/Networking/NetworkReplication.cs` | 1759 |
| `GetStatsSummary` | `NetworkReplicationSystem` | `string GetStatsSummary()` | `YamaEngine/Networking/NetworkReplication.cs` | 2470 |
| `GetStatsSummary` | `NetworkSystem` | `string GetStatsSummary()` | `YamaEngine/Networking/NetworkSystem.cs` | 2304 |
| `GetUnlockedCount` | `OnlineAchievements` | `virtual int GetUnlockedCount()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1156 |
| `GetVoice` | `OnlineSubsystemBase` | `OnlineVoice GetVoice()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1957 |
| `HalfExtents` | `HitboxSnapshot` | `Vector3 HalfExtents` | `YamaEngine/Networking/NetworkReplication.cs` | 1064 |
| `HandleSyncRequest` | `NetworkClock` | `float HandleSyncRequest(uint syncId)` | `YamaEngine/Networking/NetworkReplication.cs` | 713 |
| `HasAuthority` | `NetworkEntity` | `bool HasAuthority` | `YamaEngine/Networking/NetworkSystem.cs` | 331 |
| `HasMember` | `NetworkRoom` | `bool HasMember(Guid connId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1449 |
| `HasPendingCorrection` | `ClientPredictionEngine` | `bool HasPendingCorrection` | `YamaEngine/Networking/NetworkSystem.cs` | 900 |
| `Health` | `EntitySnapshot` | `float Health` | `YamaEngine/Networking/NetworkReplication.cs` | 763 |
| `Health` | `HitboxSnapshot` | `float Health` | `YamaEngine/Networking/NetworkReplication.cs` | 1066 |
| `Health` | `NetworkEntity` | `float Health = 100f` | `YamaEngine/Networking/NetworkSystem.cs` | 347 |
| `HeartbeatInterval` | `NetworkSystem` | `float HeartbeatInterval` | `YamaEngine/Networking/NetworkSystem.cs` | 1273 |
| `HostConnectionId` | `NetworkRoom` | `Guid HostConnectionId` | `YamaEngine/Networking/NetworkReplication.cs` | 1442 |
| `HostingPlayerId` | `OnlineActiveSession` | `string HostingPlayerId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 497 |
| `IconUrl` | `AchievementDefinition` | `string IconUrl` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1065 |
| `Id` | `AchievementDefinition` | `string Id` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1062 |
| `Id` | `EnetTransportStub` | `Guid Id` | `YamaEngine/Networking/NetworkReplication.cs` | 1642 |
| `Id` | `NetworkConnection` | `Guid Id` | `YamaEngine/Networking/NetworkSystem.cs` | 245 |
| `Initialize` | `EpicOnlineSubsystem` | `override bool Initialize()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2016 |
| `Initialize` | `GuestOnlineSubsystem` | `override bool Initialize()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2060 |
| `Initialize` | `NetworkReplicationSystem` | `void Initialize(YamaEngine.Core.NetworkConfig config)` | `YamaEngine/Networking/NetworkReplication.cs` | 1944 |
| `Initialize` | `OnlineSubsystemBase` | `virtual bool Initialize()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1908 |
| `Initialize` | `PSNOnlineSubsystem` | `override bool Initialize()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2028 |
| `Initialize` | `SteamOnlineSubsystem` | `override bool Initialize()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1989 |
| `Initialize` | `XboxOnlineSubsystem` | `override bool Initialize()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2040 |
| `InputDirection` | `ClientInputFrame` | `Vector3 InputDirection` | `YamaEngine/Networking/NetworkSystem.cs` | 853 |
| `InputDirection` | `PredictedMove` | `Vector3 InputDirection` | `YamaEngine/Networking/NetworkReplication.cs` | 938 |
| `InputDirection` | `ServerInputQueue` | `Vector3 InputDirection` | `YamaEngine/Networking/NetworkReplication.cs` | 1778 |
| `InputSequence` | `PredictedMove` | `uint InputSequence` | `YamaEngine/Networking/NetworkReplication.cs` | 934 |
| `Interpolation` | `NetworkSystem` | `EntityInterpolationEngine Interpolation` | `YamaEngine/Networking/NetworkSystem.cs` | 1271 |
| `InterpolationAlpha` | `NetworkEntity` | `float InterpolationAlpha` | `YamaEngine/Networking/NetworkSystem.cs` | 373 |
| `InterpolationDelay` | `EntityInterpolationEngine` | `float InterpolationDelay` | `YamaEngine/Networking/NetworkSystem.cs` | 1028 |
| `InterpolationDelay` | `NetworkClock` | `float InterpolationDelay` | `YamaEngine/Networking/NetworkReplication.cs` | 603 |
| `InterpolationDelay` | `SnapshotInterpolator` | `float InterpolationDelay` | `YamaEngine/Networking/NetworkReplication.cs` | 783 |
| `Interpolator` | `NetworkReplicationSystem` | `SnapshotInterpolator Interpolator` | `YamaEngine/Networking/NetworkReplication.cs` | 1907 |
| `InvitedPlayers` | `OnlineActiveSession` | `List<string> InvitedPlayers` | `YamaEngine/Networking/OnlineSubsystem.cs` | 502 |
| `IsBlocked` | `OnlineFriends` | `virtual bool IsBlocked(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 929 |
| `IsClient` | `NetworkReplicationSystem` | `bool IsClient` | `YamaEngine/Networking/NetworkReplication.cs` | 1924 |
| `IsClient` | `NetworkSystem` | `bool IsClient` | `YamaEngine/Networking/NetworkSystem.cs` | 1243 |
| `IsComplete` | `FragmentReassembler` | `bool IsComplete` | `YamaEngine/Networking/NetworkSystem.cs` | 448 |
| `IsConnected` | `EnetTransportStub` | `bool IsConnected` | `YamaEngine/Networking/NetworkReplication.cs` | 1643 |
| `IsConnected` | `NetworkConnection` | `bool IsConnected` | `YamaEngine/Networking/NetworkSystem.cs` | 306 |
| `IsDirty` | `ReplicatedProperty` | `bool IsDirty` | `YamaEngine/Networking/NetworkReplication.cs` | 335 |
| `IsExpired` | `AuthToken` | `bool IsExpired` | `YamaEngine/Networking/OnlineSubsystem.cs` | 173 |
| `IsFragment` | `NetworkPacket` | `bool IsFragment` | `YamaEngine/Networking/NetworkSystem.cs` | 223 |
| `IsFriend` | `OnlineFriends` | `virtual bool IsFriend(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 932 |
| `IsFull` | `NetworkRoom` | `bool IsFull` | `YamaEngine/Networking/NetworkReplication.cs` | 1447 |
| `IsFull` | `OnlineLobbyData` | `bool IsFull` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1702 |
| `IsFull` | `RingBuffer` | `bool IsFull` | `YamaEngine/Networking/NetworkSystem.cs` | 123 |
| `IsHosting` | `OnlineActiveSession` | `bool IsHosting` | `YamaEngine/Networking/OnlineSubsystem.cs` | 498 |
| `IsInProgress` | `OnlineActiveSession` | `bool IsInProgress` | `YamaEngine/Networking/OnlineSubsystem.cs` | 499 |
| `IsInitialized` | `OnlineSubsystemBase` | `bool IsInitialized` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1891 |
| `IsInterpolating` | `NetworkEntity` | `bool IsInterpolating` | `YamaEngine/Networking/NetworkSystem.cs` | 371 |
| `IsMatchmaking` | `OnlineMatchmaking` | `bool IsMatchmaking` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1398 |
| `IsOrdered` | `NetworkPacket` | `bool IsOrdered` | `YamaEngine/Networking/NetworkSystem.cs` | 208 |
| `IsP2P` | `NetworkSystem` | `bool IsP2P` | `YamaEngine/Networking/NetworkSystem.cs` | 1245 |
| `IsPlayerControlled` | `NetworkEntity` | `bool IsPlayerControlled` | `YamaEngine/Networking/NetworkSystem.cs` | 333 |
| `IsReliable` | `NetworkPacket` | `bool IsReliable` | `YamaEngine/Networking/NetworkSystem.cs` | 206 |
| `IsRunning` | `EnetTransportStub` | `bool IsRunning` | `YamaEngine/Networking/NetworkReplication.cs` | 1665 |
| `IsServer` | `EnetTransportStub` | `bool IsServer` | `YamaEngine/Networking/NetworkReplication.cs` | 1663 |
| `IsServer` | `NetworkConnection` | `bool IsServer` | `YamaEngine/Networking/NetworkSystem.cs` | 308 |
| `IsServer` | `NetworkReplicationSystem` | `bool IsServer` | `YamaEngine/Networking/NetworkReplication.cs` | 1922 |
| `IsServer` | `NetworkSystem` | `bool IsServer` | `YamaEngine/Networking/NetworkSystem.cs` | 1241 |
| `IsSynchronized` | `NetworkClock` | `bool IsSynchronized` | `YamaEngine/Networking/NetworkReplication.cs` | 634 |
| `Jitter` | `NetworkClock` | `float Jitter` | `YamaEngine/Networking/NetworkReplication.cs` | 600 |
| `Jitter` | `NetworkConnection` | `float Jitter` | `YamaEngine/Networking/NetworkSystem.cs` | 267 |
| `Join` | `NetworkRoom` | `bool Join(NetworkConnection conn)` | `YamaEngine/Networking/NetworkReplication.cs` | 1452 |
| `JoinLobby` | `OnlineLobby` | `virtual bool JoinLobby(string lobbyId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1795 |
| `JoinSessionAsync` | `OnlineSession` | `virtual async Task<bool> JoinSessionAsync(OnlineSessionSearchResult result, string password = "")` | `YamaEngine/Networking/OnlineSubsystem.cs` | 629 |
| `JoinVoiceRoom` | `OnlineVoice` | `virtual bool JoinVoiceRoom(string roomId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1578 |
| `JoinedAt` | `LobbyMember` | `DateTime JoinedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1686 |
| `JoinedAt` | `MatchmakingPlayer` | `DateTime JoinedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1367 |
| `Jump` | `ClientInputFrame` | `bool Jump` | `YamaEngine/Networking/NetworkSystem.cs` | 855 |
| `Key` | `CloudSaveEntry` | `string Key` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1188 |
| `Keyword` | `SessionSearchFilter` | `string Keyword = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 447 |
| `LagCompensation` | `NetworkReplicationSystem` | `LagCompensator LagCompensation` | `YamaEngine/Networking/NetworkReplication.cs` | 1911 |
| `LanguageCode` | `OnlineAccount` | `string LanguageCode` | `YamaEngine/Networking/OnlineSubsystem.cs` | 140 |
| `LastAcked` | `NetworkConnection` | `uint LastAcked` | `YamaEngine/Networking/NetworkSystem.cs` | 279 |
| `LastAckedSequence` | `ClientPredictionEngine` | `uint LastAckedSequence` | `YamaEngine/Networking/NetworkSystem.cs` | 882 |
| `LastAckedSequence` | `ClientPredictionSystem` | `uint LastAckedSequence` | `YamaEngine/Networking/NetworkReplication.cs` | 964 |
| `LastModifiedUtc` | `CloudSaveEntry` | `DateTime LastModifiedUtc` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1190 |
| `LastRelevance` | `ReplicatedObject` | `float LastRelevance = 1f` | `YamaEngine/Networking/NetworkReplication.cs` | 356 |
| `LastSendTime` | `NetworkPacket` | `DateTime LastSendTime` | `YamaEngine/Networking/NetworkSystem.cs` | 212 |
| `LastSentHash` | `ReplicatedProperty` | `ulong LastSentHash` | `YamaEngine/Networking/NetworkReplication.cs` | 337 |
| `LastSentValue` | `ReplicatedProperty` | `object? LastSentValue` | `YamaEngine/Networking/NetworkReplication.cs` | 329 |
| `LastSequenceNumber` | `NetworkConnection` | `int LastSequenceNumber` | `YamaEngine/Networking/NetworkSystem.cs` | 281 |
| `LastSnapshotTime` | `NetworkEntity` | `float LastSnapshotTime` | `YamaEngine/Networking/NetworkSystem.cs` | 369 |
| `LastUpdateTime` | `NetworkEntity` | `DateTime LastUpdateTime` | `YamaEngine/Networking/NetworkSystem.cs` | 353 |
| `LastUpdateTime` | `ReplicatedObject` | `DateTime LastUpdateTime` | `YamaEngine/Networking/NetworkReplication.cs` | 358 |
| `LastUpdated` | `OnlinePresenceInfo` | `DateTime LastUpdated` | `YamaEngine/Networking/OnlineSubsystem.cs` | 750 |
| `LatencyMs` | `NetworkPacket` | `float LatencyMs` | `YamaEngine/Networking/NetworkSystem.cs` | 200 |
| `Latest` | `RingBuffer` | `T Latest` | `YamaEngine/Networking/NetworkSystem.cs` | 155 |
| `Leave` | `NetworkRoom` | `void Leave(Guid connId)` | `YamaEngine/Networking/NetworkReplication.cs` | 1460 |
| `LeaveLobby` | `OnlineLobby` | `virtual void LeaveLobby()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1814 |
| `LeaveSession` | `OnlineSession` | `virtual void LeaveSession()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 665 |
| `LeaveVoiceRoom` | `OnlineVoice` | `virtual void LeaveVoiceRoom(string roomId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1599 |
| `Level` | `OnlineAccount` | `int Level` | `YamaEngine/Networking/OnlineSubsystem.cs` | 146 |
| `ListKeys` | `OnlineCloudSave` | `virtual IReadOnlyList<string> ListKeys()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1319 |
| `ListRooms` | `LobbySystem` | `List<NetworkRoom> ListRooms()` | `YamaEngine/Networking/NetworkReplication.cs` | 1543 |
| `Lobby` | `NetworkReplicationSystem` | `LobbySystem Lobby` | `YamaEngine/Networking/NetworkReplication.cs` | 1915 |
| `LobbyAttributes` | `OnlineLobbyData` | `Dictionary<string, string> LobbyAttributes` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1697 |
| `LobbyId` | `LobbySearchResult` | `string LobbyId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1708 |
| `LobbyId` | `OnlineLobbyData` | `string LobbyId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1692 |
| `LocalConnectionId` | `NetworkSystem` | `Guid LocalConnectionId` | `YamaEngine/Networking/NetworkSystem.cs` | 1257 |
| `LocalPlayerId` | `NetworkSystem` | `int LocalPlayerId` | `YamaEngine/Networking/NetworkSystem.cs` | 1255 |
| `LocalPresence` | `OnlinePresence` | `OnlinePresenceInfo LocalPresence` | `YamaEngine/Networking/OnlineSubsystem.cs` | 762 |
| `LocalTime` | `NetworkClock` | `float LocalTime` | `YamaEngine/Networking/NetworkReplication.cs` | 588 |
| `LoginAsGuestAsync` | `OnlineIdentity` | `virtual Task<bool> LoginAsGuestAsync()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 319 |
| `LoginAsync` | `OnlineIdentity` | `virtual async Task<bool> LoginAsync(string userId, string credentials, OnlinePlatform platform)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 278 |
| `LoginAsync` | `SteamIdentity` | `override async Task<bool> LoginAsync(string userId, string credentials, OnlinePlatform platform)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2001 |
| `LoginStatus` | `OnlineIdentity` | `OnlineLoginStatus LoginStatus` | `YamaEngine/Networking/OnlineSubsystem.cs` | 247 |
| `Logout` | `OnlineIdentity` | `virtual void Logout()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 325 |
| `Loopback` | `EnetTransportStub` | `bool Loopback` | `YamaEngine/Networking/NetworkReplication.cs` | 1656 |
| `MapName` | `NetworkRoom` | `string MapName = "Default"` | `YamaEngine/Networking/NetworkReplication.cs` | 1430 |
| `MapName` | `OnlineSessionSearchResult` | `string MapName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 431 |
| `MapName` | `OnlineSessionSettings` | `string MapName = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 389 |
| `MarkDirty` | `DeltaCompressor` | `static void MarkDirty(ReplicatedObject obj, string propertyName)` | `YamaEngine/Networking/NetworkReplication.cs` | 1288 |
| `MarkDirty` | `NetworkReplicationSystem` | `void MarkDirty(int networkId, string propertyName)` | `YamaEngine/Networking/NetworkReplication.cs` | 2102 |
| `MatchId` | `MatchmakingResult` | `string MatchId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1374 |
| `MatchedAt` | `MatchmakingResult` | `DateTime MatchedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1378 |
| `Matchmake` | `LobbySystem` | `NetworkRoom Matchmake(NetworkConnection conn, string map, int maxPlayers)` | `YamaEngine/Networking/NetworkReplication.cs` | 1503 |
| `MaxExtrapolationTime` | `EntityInterpolationEngine` | `float MaxExtrapolationTime` | `YamaEngine/Networking/NetworkSystem.cs` | 1035 |
| `MaxExtrapolationTime` | `SnapshotInterpolator` | `float MaxExtrapolationTime` | `YamaEngine/Networking/NetworkReplication.cs` | 790 |
| `MaxInterpolationDelay` | `NetworkClock` | `float MaxInterpolationDelay` | `YamaEngine/Networking/NetworkReplication.cs` | 617 |
| `MaxMembers` | `LobbySearchResult` | `int MaxMembers` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1711 |
| `MaxMembers` | `OnlineLobbyData` | `int MaxMembers` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1694 |
| `MaxMessageSize` | `FragmentReassembler` | `const int MaxMessageSize = 65536` | `YamaEngine/Networking/NetworkSystem.cs` | 420 |
| `MaxPing` | `MatchmakingRule` | `int MaxPing = 150` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1353 |
| `MaxPing` | `SessionSearchFilter` | `int MaxPing = 200` | `YamaEngine/Networking/OnlineSubsystem.cs` | 450 |
| `MaxPlayers` | `NetworkRoom` | `int MaxPlayers = 16` | `YamaEngine/Networking/NetworkReplication.cs` | 1432 |
| `MaxPlayers` | `NetworkSystem` | `int MaxPlayers` | `YamaEngine/Networking/NetworkSystem.cs` | 1259 |
| `MaxPlayers` | `OnlineSessionSearchResult` | `int MaxPlayers` | `YamaEngine/Networking/OnlineSubsystem.cs` | 425 |
| `MaxPlayers` | `OnlineSessionSettings` | `int MaxPlayers = 16` | `YamaEngine/Networking/OnlineSubsystem.cs` | 371 |
| `MaxRelevanceDistance` | `RelevanceQuery` | `float MaxRelevanceDistance = 2000f` | `YamaEngine/Networking/NetworkReplication.cs` | 491 |
| `MaxUpdateRate` | `ReplicatedProperty` | `float MaxUpdateRate` | `YamaEngine/Networking/NetworkReplication.cs` | 323 |
| `MaxWaitTime` | `MatchmakingRule` | `float MaxWaitTime = 60f` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1344 |
| `Member` | `ReplicatedProperty` | `MemberInfo? Member` | `YamaEngine/Networking/NetworkReplication.cs` | 315 |
| `MemberCount` | `LobbySearchResult` | `int MemberCount` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1710 |
| `MemberCount` | `OnlineLobbyData` | `int MemberCount` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1701 |
| `Members` | `OnlineLobbyData` | `List<LobbyMember> Members` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1698 |
| `Message` | `OnlineSessionEventArgs` | `string? Message` | `YamaEngine/Networking/OnlineSubsystem.cs` | 487 |
| `Message` | `TransportEvent` | `string Message` | `YamaEngine/Networking/NetworkReplication.cs` | 1628 |
| `MessageId` | `FragmentReassembler` | `readonly int MessageId` | `YamaEngine/Networking/NetworkSystem.cs` | 431 |
| `MessageId` | `NetworkPacket` | `int MessageId` | `YamaEngine/Networking/NetworkSystem.cs` | 216 |
| `Metadata` | `LeaderboardEntry` | `Dictionary<string, string> Metadata` | `YamaEngine/Networking/OnlineSubsystem.cs` | 949 |
| `MinEmptySlots` | `SessionSearchFilter` | `int MinEmptySlots = 1` | `YamaEngine/Networking/OnlineSubsystem.cs` | 453 |
| `MinInterpolationDelay` | `NetworkClock` | `float MinInterpolationDelay` | `YamaEngine/Networking/NetworkReplication.cs` | 610 |
| `Mode` | `NetworkSystem` | `NetMode Mode` | `YamaEngine/Networking/NetworkSystem.cs` | 1237 |
| `MuteParticipant` | `OnlineVoice` | `virtual void MuteParticipant(string roomId, string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1634 |
| `Name` | `LobbySearchResult` | `string Name` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1709 |
| `Name` | `MatchmakingRule` | `string Name` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1332 |
| `Name` | `NetworkRPC` | `string Name = string.Empty` | `YamaEngine/Networking/NetworkSystem.cs` | 386 |
| `Name` | `NetworkRoom` | `string Name = "Room"` | `YamaEngine/Networking/NetworkReplication.cs` | 1428 |
| `Name` | `OnlineLobbyData` | `string Name` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1693 |
| `Name` | `ReplicatedProperty` | `string Name = string.Empty` | `YamaEngine/Networking/NetworkReplication.cs` | 313 |
| `NetworkId` | `EntitySnapshot` | `int NetworkId` | `YamaEngine/Networking/NetworkReplication.cs` | 753 |
| `NetworkId` | `HitboxSnapshot` | `int NetworkId` | `YamaEngine/Networking/NetworkReplication.cs` | 1058 |
| `NetworkId` | `ReplicatedObject` | `int NetworkId` | `YamaEngine/Networking/NetworkReplication.cs` | 344 |
| `NetworkRPC` | `NetworkRPC` | `NetworkRPC()` | `YamaEngine/Networking/NetworkSystem.cs` | 383 |
| `NetworkReplication` | `OnlineSession` | `NetworkReplicationSystem? NetworkReplication` | `YamaEngine/Networking/OnlineSubsystem.cs` | 530 |
| `NetworkReplication` | `OnlineSubsystemBase` | `NetworkReplicationSystem? NetworkReplication` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1906 |
| `NetworkReplicationSystem` | `NetworkReplicationSystem` | `NetworkReplicationSystem()` | `YamaEngine/Networking/NetworkReplication.cs` | 1935 |
| `NetworkSystem` | `NetworkSystem` | `NetworkSystem()` | `YamaEngine/Networking/NetworkSystem.cs` | 1300 |
| `NewGuid` | `NetworkRoom` | `Guid RoomId = Guid.NewGuid()` | `YamaEngine/Networking/NetworkReplication.cs` | 1426 |
| `NextSequence` | `ReliableChannel` | `int NextSequence` | `YamaEngine/Networking/NetworkSystem.cs` | 627 |
| `NextSequence` | `UnreliableChannel` | `int NextSequence` | `YamaEngine/Networking/NetworkSystem.cs` | 781 |
| `Note` | `OnlineFriend` | `string Note` | `YamaEngine/Networking/OnlineSubsystem.cs` | 827 |
| `NotifyPlayerJoined` | `OnlineSession` | `virtual void NotifyPlayerJoined(string playerId, string playerName)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 703 |
| `NotifyPlayerLeft` | `OnlineSession` | `virtual void NotifyPlayerLeft(string playerId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 714 |
| `NumPrivateSlots` | `OnlineSessionSettings` | `int NumPrivateSlots` | `YamaEngine/Networking/OnlineSubsystem.cs` | 374 |
| `ObjectCount` | `NetworkReplicationSystem` | `int ObjectCount` | `YamaEngine/Networking/NetworkReplication.cs` | 1926 |
| `ObjectType` | `ReplicatedObject` | `Type? ObjectType` | `YamaEngine/Networking/NetworkReplication.cs` | 348 |
| `Oldest` | `RingBuffer` | `T Oldest` | `YamaEngine/Networking/NetworkSystem.cs` | 158 |
| `OnAchievementProgressUpdated` | `OnlineAchievements` | `event Action<string, int>? OnAchievementProgressUpdated` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1093 |
| `OnAchievementUnlocked` | `OnlineAchievements` | `event Action<string>? OnAchievementUnlocked` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1092 |
| `OnConflictDetected` | `OnlineCloudSave` | `event Action<string, CloudSaveEntry, CloudSaveEntry>? OnConflictDetected` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1208 |
| `OnConnected` | `NetworkSystem` | `event Action<NetworkConnection>? OnConnected` | `YamaEngine/Networking/NetworkSystem.cs` | 1222 |
| `OnConnectionKicked` | `ConnectionManager` | `event Action<NetworkConnection>? OnConnectionKicked` | `YamaEngine/Networking/NetworkReplication.cs` | 1314 |
| `OnConnectionTimeout` | `ConnectionManager` | `event Action<NetworkConnection>? OnConnectionTimeout` | `YamaEngine/Networking/NetworkReplication.cs` | 1312 |
| `OnCreateSessionComplete` | `OnlineSession` | `event Action<bool, string>? OnCreateSessionComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 521 |
| `OnDisconnected` | `NetworkSystem` | `event Action<NetworkConnection>? OnDisconnected` | `YamaEngine/Networking/NetworkSystem.cs` | 1224 |
| `OnDownloadComplete` | `OnlineCloudSave` | `event Action<string, CloudSaveEntry?, bool>? OnDownloadComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1207 |
| `OnEntityDestroyed` | `NetworkSystem` | `event Action<NetworkEntity>? OnEntityDestroyed` | `YamaEngine/Networking/NetworkSystem.cs` | 1228 |
| `OnEntitySpawned` | `NetworkSystem` | `event Action<NetworkEntity>? OnEntitySpawned` | `YamaEngine/Networking/NetworkSystem.cs` | 1226 |
| `OnFindSessionComplete` | `OnlineSession` | `event Action<List<OnlineSessionSearchResult>>? OnFindSessionComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 524 |
| `OnFriendAdded` | `OnlineFriends` | `event Action<OnlineFriend>? OnFriendAdded` | `YamaEngine/Networking/OnlineSubsystem.cs` | 841 |
| `OnFriendInviteAccepted` | `OnlineFriends` | `event Action<string>? OnFriendInviteAccepted` | `YamaEngine/Networking/OnlineSubsystem.cs` | 844 |
| `OnFriendInviteReceived` | `OnlineFriends` | `event Action<string>? OnFriendInviteReceived` | `YamaEngine/Networking/OnlineSubsystem.cs` | 843 |
| `OnFriendInviteRejected` | `OnlineFriends` | `event Action<string>? OnFriendInviteRejected` | `YamaEngine/Networking/OnlineSubsystem.cs` | 845 |
| `OnFriendRemoved` | `OnlineFriends` | `event Action<OnlineFriend>? OnFriendRemoved` | `YamaEngine/Networking/OnlineSubsystem.cs` | 842 |
| `OnJoinSessionComplete` | `OnlineSession` | `event Action<bool, string>? OnJoinSessionComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 527 |
| `OnLeaderboardReadComplete` | `OnlineLeaderboards` | `event Action<string, List<LeaderboardEntry>>? OnLeaderboardReadComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 966 |
| `OnLobbyEvent` | `OnlineLobby` | `event Action<LobbyEventType, string, string?>? OnLobbyEvent` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1732 |
| `OnLobbyJoined` | `OnlineLobby` | `event Action<OnlineLobbyData>? OnLobbyJoined` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1733 |
| `OnLobbyLeft` | `OnlineLobby` | `event Action? OnLobbyLeft` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1734 |
| `OnLogMessage` | `NetworkSystem` | `event Action<string>? OnLogMessage` | `YamaEngine/Networking/NetworkSystem.cs` | 1232 |
| `OnLoginComplete` | `OnlineIdentity` | `event Action<bool, string>? OnLoginComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 261 |
| `OnLogoutComplete` | `OnlineIdentity` | `event Action? OnLogoutComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 263 |
| `OnMatchFound` | `OnlineMatchmaking` | `event Action<MatchmakingResult>? OnMatchFound` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1393 |
| `OnMatchmakingCanceled` | `OnlineMatchmaking` | `event Action<string>? OnMatchmakingCanceled` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1395 |
| `OnMatchmakingStarted` | `OnlineMatchmaking` | `event Action<string>? OnMatchmakingStarted` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1394 |
| `OnParticipantJoined` | `OnlineVoice` | `event Action<string, VoiceParticipant>? OnParticipantJoined` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1563 |
| `OnParticipantLeft` | `OnlineVoice` | `event Action<string, string>? OnParticipantLeft` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1564 |
| `OnParticipantSpeaking` | `OnlineVoice` | `event Action<string, VoiceParticipant>? OnParticipantSpeaking` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1561 |
| `OnParticipantStoppedSpeaking` | `OnlineVoice` | `event Action<string, VoiceParticipant>? OnParticipantStoppedSpeaking` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1562 |
| `OnPresenceChanged` | `OnlinePresence` | `event Action<string, OnlinePresenceInfo>? OnPresenceChanged` | `YamaEngine/Networking/OnlineSubsystem.cs` | 768 |
| `OnRPCReceived` | `NetworkSystem` | `event Action<NetworkRPC>? OnRPCReceived` | `YamaEngine/Networking/NetworkSystem.cs` | 1230 |
| `OnRoomCreated` | `LobbySystem` | `event Action<NetworkRoom>? OnRoomCreated` | `YamaEngine/Networking/NetworkReplication.cs` | 1483 |
| `OnRoomDestroyed` | `LobbySystem` | `event Action<NetworkRoom>? OnRoomDestroyed` | `YamaEngine/Networking/NetworkReplication.cs` | 1485 |
| `OnScoreSubmitted` | `OnlineLeaderboards` | `event Action<string, int>? OnScoreSubmitted` | `YamaEngine/Networking/OnlineSubsystem.cs` | 967 |
| `OnSessionEvent` | `OnlineSession` | `event EventHandler<OnlineSessionEventArgs>? OnSessionEvent` | `YamaEngine/Networking/OnlineSubsystem.cs` | 518 |
| `OnTokenRefreshed` | `OnlineIdentity` | `event Action<AuthToken>? OnTokenRefreshed` | `YamaEngine/Networking/OnlineSubsystem.cs` | 265 |
| `OnUploadComplete` | `OnlineCloudSave` | `event Action<string, bool>? OnUploadComplete` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1206 |
| `OnWaitTimeUpdate` | `OnlineMatchmaking` | `event Action<MatchmakingPlayer, int>? OnWaitTimeUpdate` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1396 |
| `OneWayLatency` | `NetworkConnection` | `float OneWayLatency` | `YamaEngine/Networking/NetworkSystem.cs` | 311 |
| `OnlineAchievements` | `OnlineAchievements` | `OnlineAchievements(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1095 |
| `OnlineCloudSave` | `OnlineCloudSave` | `OnlineCloudSave(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1210 |
| `OnlineFriends` | `OnlineFriends` | `OnlineFriends(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 847 |
| `OnlineIdentity` | `OnlineIdentity` | `OnlineIdentity(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 267 |
| `OnlineLeaderboards` | `OnlineLeaderboards` | `OnlineLeaderboards(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 969 |
| `OnlineLobby` | `OnlineLobby` | `OnlineLobby(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1736 |
| `OnlineMatchmaking` | `OnlineMatchmaking` | `OnlineMatchmaking(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1401 |
| `OnlinePresence` | `OnlinePresence` | `OnlinePresence(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 770 |
| `OnlineSession` | `OnlineSession` | `OnlineSession(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 532 |
| `OnlineVoice` | `OnlineVoice` | `OnlineVoice(IOnlineSubsystem subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1566 |
| `OwnerConnection` | `NetworkEntity` | `Guid OwnerConnection` | `YamaEngine/Networking/NetworkSystem.cs` | 327 |
| `OwnerId` | `OnlineLobbyData` | `string OwnerId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1696 |
| `OwnerPlayerId` | `NetworkEntity` | `int OwnerPlayerId` | `YamaEngine/Networking/NetworkSystem.cs` | 329 |
| `PacketLossPercent` | `NetworkConnection` | `float PacketLossPercent` | `YamaEngine/Networking/NetworkSystem.cs` | 269 |
| `PacketsLost` | `TransportStats` | `ulong PacketsLost` | `YamaEngine/Networking/NetworkReplication.cs` | 1575 |
| `PacketsReceived` | `NetworkConnection` | `int PacketsReceived` | `YamaEngine/Networking/NetworkSystem.cs` | 273 |
| `PacketsReceived` | `TransportStats` | `ulong PacketsReceived` | `YamaEngine/Networking/NetworkReplication.cs` | 1573 |
| `PacketsSent` | `NetworkConnection` | `int PacketsSent` | `YamaEngine/Networking/NetworkSystem.cs` | 271 |
| `PacketsSent` | `TransportStats` | `ulong PacketsSent` | `YamaEngine/Networking/NetworkReplication.cs` | 1571 |
| `Password` | `OnlineSessionSettings` | `string Password = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 386 |
| `PendingMoveCount` | `ClientPredictionEngine` | `int PendingMoveCount` | `YamaEngine/Networking/NetworkSystem.cs` | 884 |
| `PendingMoveCount` | `ClientPredictionSystem` | `int PendingMoveCount` | `YamaEngine/Networking/NetworkReplication.cs` | 966 |
| `PingMs` | `MatchmakingPlayer` | `int PingMs` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1365 |
| `PingMs` | `OnlineSessionSearchResult` | `int PingMs` | `YamaEngine/Networking/OnlineSubsystem.cs` | 428 |
| `Platform` | `EpicOnlineSubsystem` | `override OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2014 |
| `Platform` | `GuestOnlineSubsystem` | `override OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2058 |
| `Platform` | `NullOnlineSubsystem` | `override OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2051 |
| `Platform` | `OnlineAccount` | `OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 125 |
| `Platform` | `OnlineSubsystemBase` | `abstract OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1888 |
| `Platform` | `OnlineSubsystemConfig` | `OnlinePlatform Platform = OnlinePlatform.Null` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2143 |
| `Platform` | `PSNOnlineSubsystem` | `override OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2027 |
| `Platform` | `SteamOnlineSubsystem` | `override OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1984 |
| `Platform` | `XboxOnlineSubsystem` | `override OnlinePlatform Platform` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2039 |
| `PlatformNativeId` | `OnlineAccount` | `ulong PlatformNativeId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 143 |
| `PlayerCount` | `NetworkRoom` | `int PlayerCount` | `YamaEngine/Networking/NetworkReplication.cs` | 1445 |
| `PlayerId` | `NetworkConnection` | `int PlayerId` | `YamaEngine/Networking/NetworkSystem.cs` | 253 |
| `PlayerId` | `OnlineSessionEventArgs` | `string PlayerId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 485 |
| `PlayerName` | `NetworkConnection` | `string PlayerName = string.Empty` | `YamaEngine/Networking/NetworkSystem.cs` | 255 |
| `PlayerName` | `OnlineSessionEventArgs` | `string PlayerName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 486 |
| `PlayersPerTeam` | `MatchmakingRule` | `int PlayersPerTeam = 5` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1338 |
| `Poll` | `EnetTransportStub` | `bool Poll(out TransportEvent evt)` | `YamaEngine/Networking/NetworkReplication.cs` | 1751 |
| `PoolSize` | `OnlineMatchmaking` | `int PoolSize` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1399 |
| `Port` | `NetworkConnection` | `int Port` | `YamaEngine/Networking/NetworkSystem.cs` | 249 |
| `Port` | `NetworkSystem` | `int Port` | `YamaEngine/Networking/NetworkSystem.cs` | 1253 |
| `Position` | `EntitySnapshot` | `Vector3 Position` | `YamaEngine/Networking/NetworkReplication.cs` | 757 |
| `Position` | `HitboxSnapshot` | `Vector3 Position` | `YamaEngine/Networking/NetworkReplication.cs` | 1062 |
| `Position` | `InterpolationSnapshot` | `Vector3 Position` | `YamaEngine/Networking/NetworkSystem.cs` | 1007 |
| `Position` | `NetworkEntity` | `Vector3 Position` | `YamaEngine/Networking/NetworkSystem.cs` | 339 |
| `PredictedPosition` | `ClientInputFrame` | `Vector3 PredictedPosition` | `YamaEngine/Networking/NetworkSystem.cs` | 857 |
| `PredictedPosition` | `PredictedMove` | `Vector3 PredictedPosition` | `YamaEngine/Networking/NetworkReplication.cs` | 942 |
| `PredictedRotation` | `ClientInputFrame` | `Quaternion PredictedRotation` | `YamaEngine/Networking/NetworkSystem.cs` | 859 |
| `PredictedRotation` | `PredictedMove` | `Quaternion PredictedRotation` | `YamaEngine/Networking/NetworkReplication.cs` | 944 |
| `Prediction` | `NetworkReplicationSystem` | `ClientPredictionSystem Prediction` | `YamaEngine/Networking/NetworkReplication.cs` | 1909 |
| `Prediction` | `NetworkSystem` | `ClientPredictionEngine Prediction` | `YamaEngine/Networking/NetworkSystem.cs` | 1269 |
| `PredictionErrorCount` | `NetworkEntity` | `int PredictionErrorCount` | `YamaEngine/Networking/NetworkSystem.cs` | 359 |
| `PreviousPosition` | `NetworkEntity` | `Vector3 PreviousPosition` | `YamaEngine/Networking/NetworkSystem.cs` | 363 |
| `Priority` | `NetworkConnection` | `int Priority` | `YamaEngine/Networking/NetworkSystem.cs` | 287 |
| `Priority` | `ReplicatedProperty` | `float Priority` | `YamaEngine/Networking/NetworkReplication.cs` | 321 |
| `ProcessAck` | `ConnectionManager` | `void ProcessAck(NetworkConnection conn, int ack, uint ackBits)` | `YamaEngine/Networking/NetworkReplication.cs` | 1364 |
| `ProcessAcks` | `ReliableChannel` | `void ProcessAcks(int ack, uint ackBits)` | `YamaEngine/Networking/NetworkSystem.cs` | 692 |
| `ProcessSyncResponse` | `NetworkClock` | `void ProcessSyncResponse(uint syncId, float serverTime)` | `YamaEngine/Networking/NetworkReplication.cs` | 669 |
| `Progress` | `AchievementProgress` | `float Progress` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1077 |
| `ProgressTarget` | `AchievementDefinition` | `int ProgressTarget = 100` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1067 |
| `Push` | `RingBuffer` | `void Push(T item)` | `YamaEngine/Networking/NetworkSystem.cs` | 135 |
| `PushEntitySnapshot` | `NetworkSystem` | `void PushEntitySnapshot(int entityId, float time, Vector3 pos, Quaternion rot, Vector3 vel)` | `YamaEngine/Networking/NetworkSystem.cs` | 2155 |
| `PushInput` | `ServerInputQueue` | `void PushInput(Guid connectionId, uint sequence, Vector3 inputDir, float dt, byte[]? extraData = null)` | `YamaEngine/Networking/NetworkReplication.cs` | 1788 |
| `PushSnapshot` | `EntityInterpolationEngine` | `void PushSnapshot(InterpolationSnapshot snapshot)` | `YamaEngine/Networking/NetworkSystem.cs` | 1052 |
| `PushSnapshot` | `SnapshotInterpolator` | `void PushSnapshot(EntitySnapshot snap)` | `YamaEngine/Networking/NetworkReplication.cs` | 804 |
| `QuantizationBits` | `ReplicatedProperty` | `int QuantizationBits` | `YamaEngine/Networking/NetworkReplication.cs` | 327 |
| `QueryMembersByAttribute` | `OnlineLobby` | `virtual List<LobbyMember> QueryMembersByAttribute(string key, string value)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1862 |
| `QuickMatchAsync` | `OnlineSession` | `virtual async Task<OnlineSessionSearchResult?> QuickMatchAsync(SessionSearchFilter filter)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 618 |
| `RPCCallback` | `PropertyHasher` | `delegate void RPCCallback(ReplicatedObject? obj, BitReader args, Guid senderConnection)` | `YamaEngine/Networking/NetworkReplication.cs` | 428 |
| `RPCs` | `NetworkReplicationSystem` | `RPCRegistry RPCs` | `YamaEngine/Networking/NetworkReplication.cs` | 1905 |
| `RaiseEvent` | `OnlineSession` | `void RaiseEvent(OnlineSessionEventType type, string sessionId, string playerId = "", string playerName = "", string? msg = null)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 721 |
| `Rank` | `LeaderboardEntry` | `int Rank` | `YamaEngine/Networking/OnlineSubsystem.cs` | 945 |
| `RaycastAtTime` | `LagCompensator` | `List<int> RaycastAtTime(Vector3 rayOrigin, Vector3 rayDir, float targetTime, float maxDist)` | `YamaEngine/Networking/NetworkReplication.cs` | 1113 |
| `ReadBit` | `BitReader` | `bool ReadBit()` | `YamaEngine/Networking/NetworkReplication.cs` | 217 |
| `ReadBits` | `BitReader` | `uint ReadBits(int bitCount)` | `YamaEngine/Networking/NetworkReplication.cs` | 227 |
| `ReadBytes` | `BitReader` | `byte[] ReadBytes(int length)` | `YamaEngine/Networking/NetworkReplication.cs` | 282 |
| `ReadFloatQuantized` | `BitReader` | `float ReadFloatQuantized(float min, float max, int bitCount = 16)` | `YamaEngine/Networking/NetworkReplication.cs` | 245 |
| `ReadInt` | `BitReader` | `int ReadInt()` | `YamaEngine/Networking/NetworkReplication.cs` | 236 |
| `ReadLeaderboardAroundUserAsync` | `OnlineLeaderboards` | `virtual async Task<List<LeaderboardEntry>> ReadLeaderboardAroundUserAsync(string leaderboardName, int range = 10)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1029 |
| `ReadLeaderboardAsync` | `OnlineLeaderboards` | `virtual async Task<List<LeaderboardEntry>> ReadLeaderboardAsync(string leaderboardName, int startRank = 1, int count = 100)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1015 |
| `ReadQuaternion` | `BitReader` | `Quaternion ReadQuaternion()` | `YamaEngine/Networking/NetworkReplication.cs` | 264 |
| `ReadShort` | `BitReader` | `short ReadShort()` | `YamaEngine/Networking/NetworkReplication.cs` | 242 |
| `ReadString` | `BitReader` | `string ReadString()` | `YamaEngine/Networking/NetworkReplication.cs` | 292 |
| `ReadUInt` | `BitReader` | `uint ReadUInt()` | `YamaEngine/Networking/NetworkReplication.cs` | 239 |
| `ReadVector3` | `BitReader` | `Vector3 ReadVector3(float min, float max, int bits = 16)` | `YamaEngine/Networking/NetworkReplication.cs` | 255 |
| `Reassemble` | `FragmentReassembler` | `byte[] Reassemble()` | `YamaEngine/Networking/NetworkSystem.cs` | 450 |
| `Receive` | `ReliableChannel` | `bool Receive(NetworkPacket packet, out int ackSeq, out uint ackBits)` | `YamaEngine/Networking/NetworkSystem.cs` | 653 |
| `Receive` | `UnreliableChannel` | `bool Receive(NetworkPacket packet)` | `YamaEngine/Networking/NetworkSystem.cs` | 803 |
| `ReceiveFragment` | `FragmentReassembler` | `bool ReceiveFragment(NetworkPacket packet, out byte[]? reassembled)` | `YamaEngine/Networking/NetworkSystem.cs` | 514 |
| `ReceiveServerReconciliation` | `NetworkSystem` | `bool ReceiveServerReconciliation(uint ackedSeq, Vector3 serverPos, Quaternion serverRot,` | `YamaEngine/Networking/NetworkSystem.cs` | 2138 |
| `ReceiveServerState` | `ClientPredictionEngine` | `bool ReceiveServerState(uint ackedSequence, Vector3 serverPos, Quaternion serverRot,` | `YamaEngine/Networking/NetworkSystem.cs` | 931 |
| `ReceiveServerState` | `ClientPredictionSystem` | `bool ReceiveServerState(uint ackedSequence, Vector3 serverPos, Quaternion serverRot,` | `YamaEngine/Networking/NetworkReplication.cs` | 994 |
| `Received` | `FragmentReassembler` | `readonly bool[] Received` | `YamaEngine/Networking/NetworkSystem.cs` | 434 |
| `ReceivedCount` | `FragmentReassembler` | `int ReceivedCount` | `YamaEngine/Networking/NetworkSystem.cs` | 435 |
| `RecordMove` | `ClientPredictionEngine` | `uint RecordMove(Vector3 inputDir, float dt, Vector3 predictedPos, Quaternion predictedRot,` | `YamaEngine/Networking/NetworkSystem.cs` | 905 |
| `RecordMove` | `ClientPredictionSystem` | `uint RecordMove(Vector3 input, float dt, Vector3 predictedPos, Quaternion predictedRot)` | `YamaEngine/Networking/NetworkReplication.cs` | 971 |
| `RecordPlayerInput` | `NetworkSystem` | `uint RecordPlayerInput(Vector3 inputDir, float dt, Vector3 predictedPos,` | `YamaEngine/Networking/NetworkSystem.cs` | 2118 |
| `RecordSnapshot` | `LagCompensator` | `void RecordSnapshot(int networkId, float time, Vector3 pos, Vector3 halfExtents, float health)` | `YamaEngine/Networking/NetworkReplication.cs` | 1088 |
| `RecvSeq` | `EnetTransportStub` | `uint RecvSeq` | `YamaEngine/Networking/NetworkReplication.cs` | 1645 |
| `RefreshToken` | `AuthToken` | `string RefreshToken` | `YamaEngine/Networking/OnlineSubsystem.cs` | 170 |
| `RefreshToken` | `OnlineIdentity` | `virtual bool RefreshToken()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 339 |
| `Region` | `MatchmakingPlayer` | `string Region` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1366 |
| `Region` | `MatchmakingRule` | `string Region = string.Empty` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1356 |
| `Register` | `RPCRegistry` | `void Register(string name, RPCCallback callback, bool reliable = true, RPCType type = RPCType.Server)` | `YamaEngine/Networking/NetworkReplication.cs` | 440 |
| `RegisterAchievement` | `OnlineAchievements` | `virtual void RegisterAchievement(AchievementDefinition def)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1098 |
| `RegisterObject` | `NetworkReplicationSystem` | `int RegisterObject(object target)` | `YamaEngine/Networking/NetworkReplication.cs` | 2021 |
| `RegisterRPC` | `NetworkSystem` | `void RegisterRPC(string name, Action<NetworkRPC> handler)` | `YamaEngine/Networking/NetworkSystem.cs` | 2213 |
| `RegisterRule` | `OnlineMatchmaking` | `virtual void RegisterRule(MatchmakingRule rule)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1404 |
| `RegisterType` | `RPCRegistry` | `void RegisterType(Type type)` | `YamaEngine/Networking/NetworkReplication.cs` | 447 |
| `RegisteredNames` | `RPCRegistry` | `IEnumerable<string> RegisteredNames` | `YamaEngine/Networking/NetworkReplication.cs` | 468 |
| `RegisteredPlayers` | `OnlineActiveSession` | `List<string> RegisteredPlayers` | `YamaEngine/Networking/OnlineSubsystem.cs` | 501 |
| `RejectInvite` | `OnlineFriends` | `virtual bool RejectInvite(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 888 |
| `RelaxInterval` | `MatchmakingRule` | `float RelaxInterval = 10f` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1350 |
| `RelaxLevel` | `MatchmakingPlayer` | `int RelaxLevel` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1368 |
| `Relevance` | `NetworkEntity` | `float Relevance = 1f` | `YamaEngine/Networking/NetworkSystem.cs` | 335 |
| `RelevanceQuery` | `RelevanceQuery` | `RelevanceQuery()` | `YamaEngine/Networking/NetworkReplication.cs` | 499 |
| `Reliable` | `NetRPCAttribute` | `bool Reliable = true` | `YamaEngine/Networking/NetworkReplication.cs` | 38 |
| `Reliable` | `NetworkRPC` | `bool Reliable = true` | `YamaEngine/Networking/NetworkSystem.cs` | 404 |
| `Reliable` | `ReplicatedProperty` | `bool Reliable` | `YamaEngine/Networking/NetworkReplication.cs` | 319 |
| `Remaining` | `AuthToken` | `TimeSpan Remaining` | `YamaEngine/Networking/OnlineSubsystem.cs` | 176 |
| `RemoveConnection` | `ConnectionManager` | `void RemoveConnection(Guid id)` | `YamaEngine/Networking/NetworkReplication.cs` | 1320 |
| `RemoveEntity` | `EntityInterpolationEngine` | `void RemoveEntity(int entityId)` | `YamaEngine/Networking/NetworkSystem.cs` | 1150 |
| `RemoveEntity` | `SnapshotInterpolator` | `void RemoveEntity(int networkId)` | `YamaEngine/Networking/NetworkReplication.cs` | 915 |
| `RemoveFriend` | `OnlineFriends` | `virtual bool RemoveFriend(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 898 |
| `RemovePlayerFromPool` | `OnlineMatchmaking` | `virtual void RemovePlayerFromPool(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1519 |
| `ReplayPendingInputs` | `ClientPredictionEngine` | `void ReplayPendingInputs(Action<ClientInputFrame> applyInput)` | `YamaEngine/Networking/NetworkSystem.cs` | 965 |
| `ReplayPendingInputs` | `ClientPredictionSystem` | `void ReplayPendingInputs(Action<PredictedMove> applyInput)` | `YamaEngine/Networking/NetworkReplication.cs` | 1023 |
| `ReplicationRate` | `NetworkReplicationSystem` | `float ReplicationRate` | `YamaEngine/Networking/NetworkReplication.cs` | 1928 |
| `Reset` | `ClientPredictionEngine` | `void Reset()` | `YamaEngine/Networking/NetworkSystem.cs` | 982 |
| `Reset` | `ClientPredictionSystem` | `void Reset()` | `YamaEngine/Networking/NetworkReplication.cs` | 1039 |
| `Reset` | `NetworkClock` | `void Reset()` | `YamaEngine/Networking/NetworkReplication.cs` | 730 |
| `Reset` | `ReliableChannel` | `void Reset()` | `YamaEngine/Networking/NetworkSystem.cs` | 750 |
| `Reset` | `UnreliableChannel` | `void Reset()` | `YamaEngine/Networking/NetworkSystem.cs` | 827 |
| `ResolveConflict` | `OnlineCloudSave` | `virtual CloudSaveEntry? ResolveConflict(string key, CloudSaveConflictResolution strategy)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1278 |
| `RetryCount` | `NetworkPacket` | `int RetryCount` | `YamaEngine/Networking/NetworkSystem.cs` | 210 |
| `RingBuffer` | `RingBuffer` | `RingBuffer(int capacity)` | `YamaEngine/Networking/NetworkSystem.cs` | 126 |
| `RoomCount` | `LobbySystem` | `int RoomCount` | `YamaEngine/Networking/NetworkReplication.cs` | 1546 |
| `Rotation` | `EntitySnapshot` | `Quaternion Rotation` | `YamaEngine/Networking/NetworkReplication.cs` | 759 |
| `Rotation` | `InterpolationSnapshot` | `Quaternion Rotation` | `YamaEngine/Networking/NetworkSystem.cs` | 1009 |
| `Rotation` | `NetworkEntity` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Networking/NetworkSystem.cs` | 341 |
| `RoundTripTime` | `NetworkConnection` | `float RoundTripTime` | `YamaEngine/Networking/NetworkSystem.cs` | 261 |
| `RttVariation` | `NetworkClock` | `float RttVariation` | `YamaEngine/Networking/NetworkReplication.cs` | 597 |
| `RttVariation` | `NetworkConnection` | `float RttVariation` | `YamaEngine/Networking/NetworkSystem.cs` | 265 |
| `Scale` | `NetworkEntity` | `Vector3 Scale = Vector3.One` | `YamaEngine/Networking/NetworkSystem.cs` | 345 |
| `Score` | `LeaderboardEntry` | `long Score` | `YamaEngine/Networking/OnlineSubsystem.cs` | 948 |
| `ScoreReward` | `AchievementDefinition` | `int ScoreReward` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1068 |
| `SearchLobbiesAsync` | `OnlineLobby` | `virtual async Task<List<LobbySearchResult>> SearchLobbiesAsync(Dictionary<string, string>? attributeFilters = null, int maxResults = 50)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1766 |
| `SelectForReplication` | `RelevanceCalculator` | `static List<ReplicatedObject> SelectForReplication(` | `YamaEngine/Networking/NetworkReplication.cs` | 545 |
| `Send` | `EnetTransportStub` | `void Send(Guid connectionId, byte[] data, int length, DeliveryMode mode)` | `YamaEngine/Networking/NetworkReplication.cs` | 1703 |
| `SendCounter` | `ReplicatedProperty` | `int SendCounter` | `YamaEngine/Networking/NetworkReplication.cs` | 333 |
| `SendInvite` | `OnlineFriends` | `virtual bool SendInvite(string targetUserId, string? message = null)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 858 |
| `SendInvite` | `OnlineSession` | `virtual bool SendInvite(string targetUserId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 694 |
| `SendOnChannel` | `NetworkSystem` | `void SendOnChannel(Guid connectionId, byte[] data, int length, ChannelType channel)` | `YamaEngine/Networking/NetworkSystem.cs` | 1639 |
| `SendPlayerInput` | `NetworkReplicationSystem` | `void SendPlayerInput(uint inputSequence, Vector3 inputDir, float dt, byte[]? extraData = null)` | `YamaEngine/Networking/NetworkReplication.cs` | 2150 |
| `SendRPC` | `NetworkSystem` | `void SendRPC(string name, Guid targetConnection, byte[]? data = null, bool reliable = true)` | `YamaEngine/Networking/NetworkSystem.cs` | 2170 |
| `SendRPCToAll` | `NetworkSystem` | `void SendRPCToAll(string name, byte[]? data = null)` | `YamaEngine/Networking/NetworkSystem.cs` | 2190 |
| `SendRPCToServer` | `NetworkSystem` | `void SendRPCToServer(string name, byte[]? data = null)` | `YamaEngine/Networking/NetworkSystem.cs` | 2205 |
| `SendSeq` | `EnetTransportStub` | `uint SendSeq` | `YamaEngine/Networking/NetworkReplication.cs` | 1644 |
| `SendTimeSyncRequest` | `NetworkReplicationSystem` | `void SendTimeSyncRequest()` | `YamaEngine/Networking/NetworkReplication.cs` | 2179 |
| `SendToAll` | `NetworkRPC` | `bool SendToAll` | `YamaEngine/Networking/NetworkSystem.cs` | 392 |
| `SendToAll` | `NetworkSystem` | `void SendToAll(byte[] data, int length, ChannelType channel, Guid? except = null)` | `YamaEngine/Networking/NetworkSystem.cs` | 1691 |
| `SendToOwner` | `NetworkRPC` | `bool SendToOwner` | `YamaEngine/Networking/NetworkSystem.cs` | 396 |
| `SendToServer` | `NetworkRPC` | `bool SendToServer` | `YamaEngine/Networking/NetworkSystem.cs` | 394 |
| `SenderConnection` | `ServerInputQueue` | `Guid SenderConnection` | `YamaEngine/Networking/NetworkReplication.cs` | 1776 |
| `SentTime` | `NetworkRPC` | `DateTime SentTime` | `YamaEngine/Networking/NetworkSystem.cs` | 400 |
| `Sequence` | `ClientInputFrame` | `uint Sequence` | `YamaEngine/Networking/NetworkSystem.cs` | 847 |
| `Sequence` | `ServerInputQueue` | `uint Sequence` | `YamaEngine/Networking/NetworkReplication.cs` | 1775 |
| `SequenceNumber` | `NetworkPacket` | `int SequenceNumber` | `YamaEngine/Networking/NetworkSystem.cs` | 192 |
| `SerializeDelta` | `DeltaCompressor` | `bool SerializeDelta(ReplicatedObject obj, BitWriter writer)` | `YamaEngine/Networking/NetworkReplication.cs` | 1186 |
| `ServerAddress` | `MatchmakingResult` | `string ServerAddress` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1376 |
| `ServerAddress` | `OnlineSessionSearchResult` | `string ServerAddress` | `YamaEngine/Networking/OnlineSubsystem.cs` | 416 |
| `ServerInputs` | `NetworkReplicationSystem` | `ServerInputQueue ServerInputs` | `YamaEngine/Networking/NetworkReplication.cs` | 1919 |
| `ServerPort` | `MatchmakingResult` | `int ServerPort` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1377 |
| `ServerPort` | `OnlineSessionSearchResult` | `int ServerPort` | `YamaEngine/Networking/OnlineSubsystem.cs` | 419 |
| `ServerTime` | `NetworkClock` | `float ServerTime` | `YamaEngine/Networking/NetworkReplication.cs` | 591 |
| `SessionId` | `OnlineActiveSession` | `string SessionId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 495 |
| `SessionId` | `OnlinePresenceInfo` | `string SessionId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 749 |
| `SessionId` | `OnlineSessionEventArgs` | `string SessionId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 484 |
| `SessionId` | `OnlineSessionSearchResult` | `string SessionId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 413 |
| `SetErrorTolerance` | `ClientPredictionSystem` | `void SetErrorTolerance(float tolerance)` | `YamaEngine/Networking/NetworkReplication.cs` | 1036 |
| `SetGamePresence` | `OnlinePresence` | `virtual void SetGamePresence(string gameName, string sessionId = "")` | `YamaEngine/Networking/OnlineSubsystem.cs` | 782 |
| `SetInterpolationDelay` | `NetworkReplicationSystem` | `void SetInterpolationDelay(float delay)` | `YamaEngine/Networking/NetworkReplication.cs` | 2463 |
| `SetLobbyAttribute` | `OnlineLobby` | `virtual void SetLobbyAttribute(string key, string value)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1842 |
| `SetMemberAttribute` | `OnlineLobby` | `virtual void SetMemberAttribute(string key, string value)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1852 |
| `SetParticipantVolume` | `OnlineVoice` | `virtual void SetParticipantVolume(string roomId, string userId, float volume)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1646 |
| `SetRelevanceQuery` | `NetworkReplicationSystem` | `void SetRelevanceQuery(RelevanceQuery query)` | `YamaEngine/Networking/NetworkReplication.cs` | 2460 |
| `SetReplicationRate` | `NetworkSystem` | `void SetReplicationRate(float rate)` | `YamaEngine/Networking/NetworkSystem.cs` | 2285 |
| `SetStatus` | `OnlinePresence` | `virtual void SetStatus(OnlinePresenceStatus status, string statusText = "")` | `YamaEngine/Networking/OnlineSubsystem.cs` | 773 |
| `SetTickRate` | `NetworkSystem` | `void SetTickRate(float rate)` | `YamaEngine/Networking/NetworkSystem.cs` | 2282 |
| `SetTransport` | `NetworkReplicationSystem` | `void SetTransport(INetworkTransport transport)` | `YamaEngine/Networking/NetworkReplication.cs` | 1990 |
| `Settings` | `OnlineActiveSession` | `OnlineSessionSettings Settings` | `YamaEngine/Networking/OnlineSubsystem.cs` | 496 |
| `Settings` | `OnlineSessionSearchResult` | `OnlineSessionSettings Settings` | `YamaEngine/Networking/OnlineSubsystem.cs` | 437 |
| `ShouldSendSyncRequest` | `NetworkClock` | `bool ShouldSendSyncRequest()` | `YamaEngine/Networking/NetworkReplication.cs` | 719 |
| `Shutdown` | `OnlineSubsystemBase` | `virtual void Shutdown()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1926 |
| `ShutdownActive` | `OnlineSubsystemFactory` | `static void ShutdownActive()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2119 |
| `SimulatedLatency` | `EnetTransportStub` | `float SimulatedLatency` | `YamaEngine/Networking/NetworkReplication.cs` | 1660 |
| `SimulatedLoss` | `EnetTransportStub` | `float SimulatedLoss` | `YamaEngine/Networking/NetworkReplication.cs` | 1658 |
| `SizeBytes` | `CloudSaveEntry` | `long SizeBytes` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1191 |
| `SkillRating` | `MatchmakingPlayer` | `float SkillRating` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1364 |
| `SkillRelaxPerLevel` | `MatchmakingRule` | `float SkillRelaxPerLevel = 50f` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1347 |
| `SkillTolerance` | `MatchmakingRule` | `float SkillTolerance = 200f` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1341 |
| `SmoothedRtt` | `NetworkClock` | `float SmoothedRtt` | `YamaEngine/Networking/NetworkReplication.cs` | 594 |
| `SmoothedRtt` | `NetworkConnection` | `float SmoothedRtt` | `YamaEngine/Networking/NetworkSystem.cs` | 263 |
| `SpawnEntity` | `NetworkSystem` | `int SpawnEntity(Guid ownerConnection, Vector3 position, Quaternion rotation, bool hasAuthority = false)` | `YamaEngine/Networking/NetworkSystem.cs` | 1987 |
| `StartCapture` | `OnlineVoice` | `virtual void StartCapture()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1613 |
| `StartClient` | `NetworkReplicationSystem` | `void StartClient(string host, int port)` | `YamaEngine/Networking/NetworkReplication.cs` | 2000 |
| `StartMatchmaking` | `OnlineMatchmaking` | `virtual void StartMatchmaking(string ruleName)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1407 |
| `StartP2P` | `NetworkSystem` | `bool StartP2P(int port, int maxPlayers, string localName)` | `YamaEngine/Networking/NetworkSystem.cs` | 1389 |
| `StartServer` | `EnetTransportStub` | `bool StartServer(int port, int maxConnections)` | `YamaEngine/Networking/NetworkReplication.cs` | 1668 |
| `StartServer` | `NetworkReplicationSystem` | `void StartServer(int port, int maxPlayers)` | `YamaEngine/Networking/NetworkReplication.cs` | 1993 |
| `StartServer` | `NetworkSystem` | `void StartServer(int port, int maxPlayers)` | `YamaEngine/Networking/NetworkSystem.cs` | 1331 |
| `State` | `EntitySnapshot` | `int State` | `YamaEngine/Networking/NetworkReplication.cs` | 765 |
| `State` | `NetworkConnection` | `ConnectionState State` | `YamaEngine/Networking/NetworkSystem.cs` | 251 |
| `State` | `NetworkEntity` | `int State` | `YamaEngine/Networking/NetworkSystem.cs` | 349 |
| `State` | `NetworkRoom` | `RoomState State = RoomState.Lobby` | `YamaEngine/Networking/NetworkReplication.cs` | 1434 |
| `State` | `NetworkSystem` | `ConnectionState State` | `YamaEngine/Networking/NetworkSystem.cs` | 1239 |
| `State` | `OnlineFriend` | `FriendState State` | `YamaEngine/Networking/OnlineSubsystem.cs` | 825 |
| `Status` | `OnlinePresenceInfo` | `OnlinePresenceStatus Status` | `YamaEngine/Networking/OnlineSubsystem.cs` | 746 |
| `StatusText` | `OnlinePresenceInfo` | `string StatusText` | `YamaEngine/Networking/OnlineSubsystem.cs` | 747 |
| `SteamIdentity` | `SteamIdentity` | `SteamIdentity(IOnlineSubsystem subsystem) : base(subsystem)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1999 |
| `Stop` | `EnetTransportStub` | `void Stop()` | `YamaEngine/Networking/NetworkReplication.cs` | 1694 |
| `Stop` | `NetworkReplicationSystem` | `void Stop()` | `YamaEngine/Networking/NetworkReplication.cs` | 2007 |
| `Stop` | `NetworkSystem` | `void Stop()` | `YamaEngine/Networking/NetworkSystem.cs` | 1447 |
| `StopCapture` | `OnlineVoice` | `virtual void StopCapture()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1620 |
| `SubmitScoreAsync` | `OnlineLeaderboards` | `virtual async Task<int> SubmitScoreAsync(string leaderboardName, long score, Dictionary<string, string>? metadata = null)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 975 |
| `Subsystem` | `OnlineAchievements` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1088 |
| `Subsystem` | `OnlineCloudSave` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1202 |
| `Subsystem` | `OnlineFriends` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 836 |
| `Subsystem` | `OnlineIdentity` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 244 |
| `Subsystem` | `OnlineLeaderboards` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 961 |
| `Subsystem` | `OnlineLobby` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1727 |
| `Subsystem` | `OnlineMatchmaking` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1388 |
| `Subsystem` | `OnlinePresence` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 759 |
| `Subsystem` | `OnlineSession` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 512 |
| `Subsystem` | `OnlineVoice` | `readonly IOnlineSubsystem Subsystem` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1549 |
| `SubsystemName` | `EpicOnlineSubsystem` | `override string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2013 |
| `SubsystemName` | `GuestOnlineSubsystem` | `override string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2057 |
| `SubsystemName` | `NullOnlineSubsystem` | `override string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2050 |
| `SubsystemName` | `OnlineSubsystemBase` | `abstract string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1885 |
| `SubsystemName` | `PSNOnlineSubsystem` | `override string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2026 |
| `SubsystemName` | `SteamOnlineSubsystem` | `override string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1983 |
| `SubsystemName` | `XboxOnlineSubsystem` | `override string SubsystemName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2038 |
| `SyncCount` | `NetworkClock` | `int SyncCount` | `YamaEngine/Networking/NetworkReplication.cs` | 631 |
| `SyncInterval` | `NetworkClock` | `float SyncInterval` | `YamaEngine/Networking/NetworkReplication.cs` | 624 |
| `Target` | `ReplicatedObject` | `object? Target` | `YamaEngine/Networking/NetworkReplication.cs` | 346 |
| `TargetConnection` | `NetworkRPC` | `Guid TargetConnection` | `YamaEngine/Networking/NetworkSystem.cs` | 388 |
| `TargetPlayerId` | `NetworkRPC` | `int TargetPlayerId` | `YamaEngine/Networking/NetworkSystem.cs` | 390 |
| `TargetPosition` | `NetworkEntity` | `Vector3 TargetPosition` | `YamaEngine/Networking/NetworkSystem.cs` | 365 |
| `TargetProgress` | `AchievementProgress` | `int TargetProgress` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1076 |
| `TargetRotation` | `NetworkEntity` | `Quaternion TargetRotation = Quaternion.Identity` | `YamaEngine/Networking/NetworkSystem.cs` | 367 |
| `TeamCount` | `MatchmakingRule` | `int TeamCount = 2` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1335 |
| `Teams` | `MatchmakingResult` | `List<List<MatchmakingPlayer>> Teams` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1375 |
| `Tick` | `OnlineAchievements` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1163 |
| `Tick` | `OnlineCloudSave` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1321 |
| `Tick` | `OnlineFriends` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 935 |
| `Tick` | `OnlineIdentity` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 349 |
| `Tick` | `OnlineLeaderboards` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1052 |
| `Tick` | `OnlineLobby` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1870 |
| `Tick` | `OnlineMatchmaking` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1447 |
| `Tick` | `OnlinePresence` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 809 |
| `Tick` | `OnlineSession` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 733 |
| `Tick` | `OnlineSubsystemBase` | `virtual void Tick(float deltaTime)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1961 |
| `Tick` | `OnlineVoice` | `virtual void Tick(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1672 |
| `TickActive` | `OnlineSubsystemFactory` | `static void TickActive(float dt)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2126 |
| `TickRate` | `NetworkSystem` | `float TickRate` | `YamaEngine/Networking/NetworkSystem.cs` | 1251 |
| `TimeSinceLastPacket` | `NetworkConnection` | `float TimeSinceLastPacket` | `YamaEngine/Networking/NetworkSystem.cs` | 283 |
| `TimeSinceLastSent` | `ReplicatedProperty` | `float TimeSinceLastSent` | `YamaEngine/Networking/NetworkReplication.cs` | 331 |
| `TimeSinceLastUpdate` | `NetworkEntity` | `float TimeSinceLastUpdate` | `YamaEngine/Networking/NetworkSystem.cs` | 357 |
| `TimeSinceLastUpdate` | `ReplicatedObject` | `float TimeSinceLastUpdate` | `YamaEngine/Networking/NetworkReplication.cs` | 360 |
| `TimeoutThreshold` | `NetworkConnection` | `float TimeoutThreshold = 30f` | `YamaEngine/Networking/NetworkSystem.cs` | 285 |
| `Timestamp` | `ClientInputFrame` | `float Timestamp` | `YamaEngine/Networking/NetworkSystem.cs` | 849 |
| `Timestamp` | `EntitySnapshot` | `float Timestamp` | `YamaEngine/Networking/NetworkReplication.cs` | 755 |
| `Timestamp` | `HitboxSnapshot` | `float Timestamp` | `YamaEngine/Networking/NetworkReplication.cs` | 1060 |
| `Timestamp` | `InterpolationSnapshot` | `float Timestamp` | `YamaEngine/Networking/NetworkSystem.cs` | 1005 |
| `Timestamp` | `NetworkPacket` | `DateTime Timestamp` | `YamaEngine/Networking/NetworkSystem.cs` | 198 |
| `Timestamp` | `PredictedMove` | `float Timestamp` | `YamaEngine/Networking/NetworkReplication.cs` | 936 |
| `Timestamp` | `ServerInputQueue` | `float Timestamp` | `YamaEngine/Networking/NetworkReplication.cs` | 1777 |
| `ToArray` | `BitWriter` | `byte[] ToArray()` | `YamaEngine/Networking/NetworkReplication.cs` | 183 |
| `ToList` | `RingBuffer` | `List<T> ToList()` | `YamaEngine/Networking/NetworkSystem.cs` | 170 |
| `ToString` | `NetworkPacket` | `override string ToString()` | `YamaEngine/Networking/NetworkSystem.cs` | 225 |
| `ToString` | `OnlineAccount` | `override string ToString()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 154 |
| `ToggleMute` | `OnlineVoice` | `virtual void ToggleMute()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1627 |
| `Token` | `AuthToken` | `string Token` | `YamaEngine/Networking/OnlineSubsystem.cs` | 161 |
| `TokenType` | `AuthToken` | `string TokenType` | `YamaEngine/Networking/OnlineSubsystem.cs` | 164 |
| `TotalBytesReceived` | `NetworkSystem` | `int TotalBytesReceived` | `YamaEngine/Networking/NetworkSystem.cs` | 1267 |
| `TotalBytesSent` | `NetworkSystem` | `int TotalBytesSent` | `YamaEngine/Networking/NetworkSystem.cs` | 1265 |
| `TotalPacketsReceived` | `NetworkSystem` | `int TotalPacketsReceived` | `YamaEngine/Networking/NetworkSystem.cs` | 1263 |
| `TotalPacketsSent` | `NetworkSystem` | `int TotalPacketsSent` | `YamaEngine/Networking/NetworkSystem.cs` | 1261 |
| `TotalWaitTime` | `MatchmakingResult` | `float TotalWaitTime` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1379 |
| `TrackedCount` | `EntityInterpolationEngine` | `int TrackedCount` | `YamaEngine/Networking/NetworkSystem.cs` | 1049 |
| `TrackedCount` | `SnapshotInterpolator` | `int TrackedCount` | `YamaEngine/Networking/NetworkReplication.cs` | 921 |
| `TryDequeue` | `ReliableChannel` | `bool TryDequeue(out NetworkPacket? packet)` | `YamaEngine/Networking/NetworkSystem.cs` | 743 |
| `TryDequeue` | `ServerInputQueue` | `bool TryDequeue(Guid connectionId, out uint sequence, out Vector3 inputDir, out float dt, out byte[]? extraData)` | `YamaEngine/Networking/NetworkReplication.cs` | 1819 |
| `TryDequeue` | `UnreliableChannel` | `bool TryDequeue(out NetworkPacket? packet)` | `YamaEngine/Networking/NetworkSystem.cs` | 820 |
| `TryFormMatch` | `OnlineMatchmaking` | `virtual void TryFormMatch(MatchmakingRule rule, int requiredPlayers)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1474 |
| `TryGetHandler` | `RPCRegistry` | `bool TryGetHandler(string name, out RPCCallback handler)` | `YamaEngine/Networking/NetworkReplication.cs` | 462 |
| `TryGetInterpolated` | `SnapshotInterpolator` | `bool TryGetInterpolated(int networkId, float renderTime, out EntitySnapshot result)` | `YamaEngine/Networking/NetworkReplication.cs` | 815 |
| `TryGetLatest` | `SnapshotInterpolator` | `bool TryGetLatest(int networkId, out EntitySnapshot snapshot)` | `YamaEngine/Networking/NetworkReplication.cs` | 905 |
| `TryGetMeta` | `RPCRegistry` | `bool TryGetMeta(string name, out NetRPCAttribute attr)` | `YamaEngine/Networking/NetworkReplication.cs` | 465 |
| `TryGetState` | `EntityInterpolationEngine` | `bool TryGetState(int entityId, float renderTime,` | `YamaEngine/Networking/NetworkSystem.cs` | 1065 |
| `Type` | `NetRPCAttribute` | `RPCType Type` | `YamaEngine/Networking/NetworkReplication.cs` | 37 |
| `Type` | `NetworkPacket` | `PacketType Type` | `YamaEngine/Networking/NetworkSystem.cs` | 190 |
| `Type` | `TransportEvent` | `TransportEventType Type` | `YamaEngine/Networking/NetworkReplication.cs` | 1620 |
| `UnackedCount` | `ReliableChannel` | `int UnackedCount` | `YamaEngine/Networking/NetworkSystem.cs` | 621 |
| `UnblockUser` | `OnlineFriends` | `virtual void UnblockUser(string userId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 921 |
| `Unlock` | `OnlineAchievements` | `virtual bool Unlock(string achievementId)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1112 |
| `UnlockedAt` | `AchievementProgress` | `DateTime? UnlockedAt` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1079 |
| `UnregisterObject` | `NetworkReplicationSystem` | `void UnregisterObject(int networkId)` | `YamaEngine/Networking/NetworkReplication.cs` | 2037 |
| `UnregisterRPC` | `NetworkSystem` | `void UnregisterRPC(string name)` | `YamaEngine/Networking/NetworkSystem.cs` | 2219 |
| `Update` | `ConnectionManager` | `void Update(float dt)` | `YamaEngine/Networking/NetworkReplication.cs` | 1323 |
| `Update` | `FragmentReassembler` | `void Update(float dt)` | `YamaEngine/Networking/NetworkSystem.cs` | 557 |
| `Update` | `NetworkClock` | `void Update(float dt)` | `YamaEngine/Networking/NetworkReplication.cs` | 637 |
| `Update` | `NetworkReplicationSystem` | `void Update(float dt)` | `YamaEngine/Networking/NetworkReplication.cs` | 1967 |
| `Update` | `NetworkReplicationSystem` | `void Update(EngineTime time)` | `YamaEngine/Networking/NetworkReplication.cs` | 2195 |
| `Update` | `NetworkSystem` | `void Update(float dt)` | `YamaEngine/Networking/NetworkSystem.cs` | 1475 |
| `Update` | `ReliableChannel` | `List<NetworkPacket> Update(float dt)` | `YamaEngine/Networking/NetworkSystem.cs` | 708 |
| `UpdateEntityPosition` | `NetworkSystem` | `void UpdateEntityPosition(int entityId, Vector3 position)` | `YamaEngine/Networking/NetworkSystem.cs` | 2060 |
| `UpdateEntityRotation` | `NetworkSystem` | `void UpdateEntityRotation(int entityId, Quaternion rotation)` | `YamaEngine/Networking/NetworkSystem.cs` | 2073 |
| `UpdateEntityVelocity` | `NetworkSystem` | `void UpdateEntityVelocity(int entityId, Vector3 velocity)` | `YamaEngine/Networking/NetworkSystem.cs` | 2086 |
| `UpdateFriendPresence` | `OnlinePresence` | `virtual void UpdateFriendPresence(string userId, OnlinePresenceInfo info)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 795 |
| `UpdateInterval` | `NetworkEntity` | `float UpdateInterval = 0.033f` | `YamaEngine/Networking/NetworkSystem.cs` | 355 |
| `UpdatePriority` | `ReplicatedObject` | `float UpdatePriority` | `YamaEngine/Networking/NetworkReplication.cs` | 354 |
| `UpdateProgress` | `OnlineAchievements` | `virtual void UpdateProgress(string achievementId, int newProgress)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1128 |
| `UpdateSpeakingState` | `OnlineVoice` | `virtual void UpdateSpeakingState(string roomId, string userId, float audioLevel)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1654 |
| `UploadAsync` | `OnlineCloudSave` | `virtual async Task<bool> UploadAsync(string key, byte[] data)` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1213 |
| `UserId` | `LeaderboardEntry` | `string UserId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 946 |
| `UserId` | `LobbyMember` | `string UserId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1682 |
| `UserId` | `MatchmakingPlayer` | `string UserId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1362 |
| `UserId` | `OnlineAccount` | `string UserId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 122 |
| `UserId` | `OnlineFriend` | `string UserId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 822 |
| `UserId` | `VoiceParticipant` | `string UserId` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1535 |
| `UserName` | `OnlineAccount` | `string UserName` | `YamaEngine/Networking/OnlineSubsystem.cs` | 131 |
| `ValueType` | `ReplicatedProperty` | `Type? ValueType` | `YamaEngine/Networking/NetworkReplication.cs` | 317 |
| `Velocity` | `EntitySnapshot` | `Vector3 Velocity` | `YamaEngine/Networking/NetworkReplication.cs` | 761 |
| `Velocity` | `InterpolationSnapshot` | `Vector3 Velocity` | `YamaEngine/Networking/NetworkSystem.cs` | 1011 |
| `Velocity` | `NetworkEntity` | `Vector3 Velocity` | `YamaEngine/Networking/NetworkSystem.cs` | 343 |
| `ViewerPosition` | `RelevanceQuery` | `Vector3 ViewerPosition` | `YamaEngine/Networking/NetworkReplication.cs` | 489 |
| `Visibility` | `LobbySearchResult` | `OnlineSessionVisibility Visibility` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1712 |
| `Visibility` | `OnlineLobbyData` | `OnlineSessionVisibility Visibility` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1695 |
| `Visibility` | `OnlineSessionSettings` | `OnlineSessionVisibility Visibility = OnlineSessionVisibility.Public` | `YamaEngine/Networking/OnlineSubsystem.cs` | 377 |
| `Volume` | `VoiceParticipant` | `float Volume` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1539 |
| `WriteBit` | `BitWriter` | `void WriteBit(bool value)` | `YamaEngine/Networking/NetworkReplication.cs` | 91 |
| `WriteBits` | `BitWriter` | `void WriteBits(uint value, int bitCount)` | `YamaEngine/Networking/NetworkReplication.cs` | 104 |
| `WriteBytes` | `BitWriter` | `void WriteBytes(byte[] data, int length)` | `YamaEngine/Networking/NetworkReplication.cs` | 160 |
| `WriteFloatQuantized` | `BitWriter` | `void WriteFloatQuantized(float value, float min, float max, int bitCount = 16)` | `YamaEngine/Networking/NetworkReplication.cs` | 122 |
| `WriteInt` | `BitWriter` | `void WriteInt(int value)` | `YamaEngine/Networking/NetworkReplication.cs` | 113 |
| `WriteQuaternion` | `BitWriter` | `void WriteQuaternion(Quaternion q)` | `YamaEngine/Networking/NetworkReplication.cs` | 141 |
| `WriteShort` | `BitWriter` | `void WriteShort(short value)` | `YamaEngine/Networking/NetworkReplication.cs` | 119 |
| `WriteString` | `BitWriter` | `void WriteString(string value)` | `YamaEngine/Networking/NetworkReplication.cs` | 169 |
| `WriteUInt` | `BitWriter` | `void WriteUInt(uint value)` | `YamaEngine/Networking/NetworkReplication.cs` | 116 |
| `WriteVector3` | `BitWriter` | `void WriteVector3(Vector3 v, float min, float max, int bits = 16)` | `YamaEngine/Networking/NetworkReplication.cs` | 133 |
| `_achievements` | `OnlineSubsystemBase` | `OnlineAchievements? _achievements` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1899 |
| `_activeRule` | `OnlineMatchmaking` | `MatchmakingRule? _activeRule` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1391 |
| `_bitrate` | `OnlineVoice` | `int _bitrate = 64000` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1553 |
| `_cloudSave` | `OnlineSubsystemBase` | `OnlineCloudSave? _cloudSave` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1900 |
| `_codec` | `OnlineVoice` | `VoiceCodec _codec = VoiceCodec.Opus` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1551 |
| `_friends` | `OnlineSubsystemBase` | `OnlineFriends? _friends` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1897 |
| `_identity` | `OnlineSubsystemBase` | `OnlineIdentity? _identity` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1894 |
| `_leaderboards` | `OnlineSubsystemBase` | `OnlineLeaderboards? _leaderboards` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1898 |
| `_lobby` | `OnlineSubsystemBase` | `OnlineLobby? _lobby` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1903 |
| `_matchmaking` | `OnlineSubsystemBase` | `OnlineMatchmaking? _matchmaking` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1901 |
| `_presence` | `OnlineSubsystemBase` | `OnlinePresence? _presence` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1896 |
| `_sampleRate` | `OnlineVoice` | `int _sampleRate = 48000` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1552 |
| `_session` | `OnlineSubsystemBase` | `OnlineSession? _session` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1895 |
| `_voice` | `OnlineSubsystemBase` | `OnlineVoice? _voice` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1902 |
| `bAllowInvites` | `OnlineSessionSettings` | `bool bAllowInvites = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 383 |
| `bAllowJoinInProgress` | `OnlineSessionSettings` | `bool bAllowJoinInProgress = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 380 |
| `bAutoInitialize` | `OnlineSubsystemConfig` | `bool bAutoInitialize = false` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2146 |
| `bCaptureEnabled` | `OnlineVoice` | `bool bCaptureEnabled` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1559 |
| `bDedicatedServer` | `OnlineSessionSettings` | `bool bDedicatedServer` | `YamaEngine/Networking/OnlineSubsystem.cs` | 395 |
| `bEnableCloudSave` | `OnlineSubsystemConfig` | `bool bEnableCloudSave = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2158 |
| `bEnableMatchmaking` | `OnlineSubsystemConfig` | `bool bEnableMatchmaking = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2161 |
| `bEnableVoice` | `OnlineSubsystemConfig` | `bool bEnableVoice = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 2155 |
| `bExcludeFull` | `SessionSearchFilter` | `bool bExcludeFull = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 456 |
| `bExcludePasswordProtected` | `SessionSearchFilter` | `bool bExcludePasswordProtected` | `YamaEngine/Networking/OnlineSubsystem.cs` | 459 |
| `bFriendsOnly` | `SessionSearchFilter` | `bool bFriendsOnly` | `YamaEngine/Networking/OnlineSubsystem.cs` | 465 |
| `bHidden` | `AchievementDefinition` | `bool bHidden` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1066 |
| `bIsMuted` | `VoiceParticipant` | `bool bIsMuted` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1537 |
| `bIsOwner` | `LobbyMember` | `bool bIsOwner` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1684 |
| `bIsSpeaking` | `VoiceParticipant` | `bool bIsSpeaking` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1538 |
| `bLocalMuted` | `OnlineVoice` | `bool bLocalMuted` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1556 |
| `bRequiresPassword` | `OnlineSessionSearchResult` | `bool bRequiresPassword` | `YamaEngine/Networking/OnlineSubsystem.cs` | 440 |
| `bUnlocked` | `AchievementProgress` | `bool bUnlocked` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1078 |
| `bUsesVoice` | `OnlineSessionSettings` | `bool bUsesVoice = true` | `YamaEngine/Networking/OnlineSubsystem.cs` | 398 |
| `bVerified` | `OnlineAccount` | `bool bVerified` | `YamaEngine/Networking/OnlineSubsystem.cs` | 149 |
| `index` | `RingBuffer` | `T this[int index]` | `YamaEngine/Networking/NetworkSystem.cs` | 143 |
| `new` | `NetworkConnection` | `Dictionary<string, object> Tags = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 289 |
| `new` | `NetworkConnection` | `readonly ReliableChannel Reliable = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 292 |
| `new` | `NetworkConnection` | `readonly UnreliableChannel Unreliable = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 294 |
| `new` | `NetworkConnection` | `readonly FragmentReassembler Reassembler = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 296 |
| `new` | `NetworkConnection` | `readonly Queue<NetworkPacket> SendQueue = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 299 |
| `new` | `NetworkConnection` | `readonly Queue<NetworkPacket> ReceiveQueue = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 301 |
| `new` | `NetworkConnection` | `readonly Dictionary<int, NetworkPacket> UnackedPackets = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 303 |
| `new` | `NetworkEntity` | `Dictionary<string, object> Properties = new()` | `YamaEngine/Networking/NetworkSystem.cs` | 351 |
| `new` | `NetworkRoom` | `readonly Dictionary<Guid, NetworkConnection> Members = new()` | `YamaEngine/Networking/NetworkReplication.cs` | 1436 |
| `new` | `NetworkRoom` | `readonly Dictionary<string, string> Properties = new()` | `YamaEngine/Networking/NetworkReplication.cs` | 1438 |
| `new` | `OnlineAchievements` | `readonly Dictionary<string, AchievementDefinition> _definitions = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1089 |
| `new` | `OnlineAchievements` | `readonly Dictionary<string, AchievementProgress> _progress = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1090 |
| `new` | `OnlineCloudSave` | `readonly Dictionary<string, CloudSaveEntry> _localCache = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1203 |
| `new` | `OnlineCloudSave` | `readonly Dictionary<string, CloudSaveEntry> _cloudCache = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1204 |
| `new` | `OnlineFriends` | `readonly List<OnlineFriend> _friends = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 837 |
| `new` | `OnlineFriends` | `readonly List<string> _blockedUsers = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 838 |
| `new` | `OnlineFriends` | `readonly List<string> _blockByUsers = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 839 |
| `new` | `OnlineIdentity` | `readonly List<OnlineAccount> _localAccounts = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 250 |
| `new` | `OnlineLeaderboards` | `readonly Dictionary<string, List<LeaderboardEntry>> _cache = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 964 |
| `new` | `OnlineLobby` | `readonly Dictionary<string, OnlineLobbyData> _lobbies = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1728 |
| `new` | `OnlineMatchmaking` | `readonly List<MatchmakingPlayer> _pool = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1389 |
| `new` | `OnlineMatchmaking` | `readonly Dictionary<string, MatchmakingRule> _rules = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1390 |
| `new` | `OnlinePresence` | `readonly Dictionary<string, OnlinePresenceInfo> _friendPresence = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 765 |
| `new` | `OnlineSessionSettings` | `Dictionary<string, string> CustomData = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 401 |
| `new` | `OnlineVoice` | `readonly Dictionary<string, List<VoiceParticipant>> _rooms = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 1550 |
| `new` | `ReplicatedObject` | `List<ReplicatedProperty> Properties = new()` | `YamaEngine/Networking/NetworkReplication.cs` | 350 |
| `new` | `SessionSearchFilter` | `Dictionary<string, string> CustomDataFilters = new()` | `YamaEngine/Networking/OnlineSubsystem.cs` | 462 |
