# 签名倒排索引 · `YamaEngine.Network`

> 1998 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1998 |
| 不同成员名 | 1243 |
| 涉及类型 | 162 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AckBitfield` | `ConnectionInfo` | `uint AckBitfield` | `YamaEngine/Network/NetworkTransportLayer.cs` | 216 |
| `AckBitfield` | `NetworkFrameHeader` | `uint AckBitfield` | `YamaEngine/Network/NetworkFramingReal.cs` | 112 |
| `AckBitfield` | `NetworkPacket` | `uint AckBitfield` | `YamaEngine/Network/NetworkTransportLayer.cs` | 53 |
| `AckBitmap` | `FragmentSendInfo` | `uint[] AckBitmap` | `YamaEngine/Network/NetworkFramingReal.cs` | 1097 |
| `AckSequence` | `NetworkFrameHeader` | `ushort AckSequence` | `YamaEngine/Network/NetworkFramingReal.cs` | 109 |
| `AckSequence` | `NetworkPacket` | `uint AckSequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 51 |
| `Acked` | `PendingPacket` | `bool Acked` | `YamaEngine/Network/NetworkTransportLayer.cs` | 308 |
| `AckedSequence` | `ConnectionInfo` | `uint AckedSequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 213 |
| `ActiveSendFragments` | `FragmentationManager` | `int ActiveSendFragments` | `YamaEngine/Network/NetworkFramingReal.cs` | 1179 |
| `Add` | `TickBuffer` | `void Add(int tick, T value)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 143 |
| `AddAlwaysRelevantTo` | `ReplicationGraphReal` | `void AddAlwaysRelevantTo(ulong objectId, IPEndPoint endpoint)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 146 |
| `AddCheckpoint` | `ReplayHeader` | `void AddCheckpoint(ReplayCheckpoint checkpoint)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 282 |
| `AddCheckpoint` | `ReplayRecorder` | `void AddCheckpoint(string name, string description = "")` | `YamaEngine/Network/NetworkReplaySystem.cs` | 535 |
| `AddConnection` | `NetworkObjectReplicator` | `void AddConnection(System.Net.IPEndPoint endpoint)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 845 |
| `AddConnection` | `RPCStats` | `void AddConnection(IPEndPoint endpoint)` | `YamaEngine/Network/NetworkRPCReal.cs` | 807 |
| `AddConnection` | `ReplicationGraphReal` | `void AddConnection(IPEndPoint endpoint, Vector3 position, float viewRadius)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 89 |
| `AddEvent` | `ReplayFrameData` | `void AddEvent(ReplayEvent evt)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 76 |
| `AddEvent` | `ReplayRecorder` | `void AddEvent(ReplayEvent evt)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 528 |
| `AddFragment` | `FragmentAssembler` | `void AddFragment(int index, byte[] data)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2318 |
| `AddFrame` | `ReplayHeader` | `void AddFrame(ReplayFrameData frame)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 275 |
| `AddInput` | `InputHistoryBuffer` | `void AddInput(InputState input)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 165 |
| `AddPlayer` | `Room` | `bool AddPlayer(RoomPlayer player)` | `YamaEngine/Network/RoomSystem.cs` | 352 |
| `AddPlayerWithPassword` | `Room` | `bool AddPlayerWithPassword(RoomPlayer player, string password)` | `YamaEngine/Network/RoomSystem.cs` | 384 |
| `AddProperty` | `DeltaPropertyReplicator` | `int AddProperty(ReplicatedProperty property)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 843 |
| `AddSample` | `NetworkInterpolator` | `void AddSample(uint objectId, TimedSample sample)` | `YamaEngine/Network/NetworkInterpolator.cs` | 861 |
| `AddSample` | `ObjectInterpolator` | `void AddSample(TimedSample sample)` | `YamaEngine/Network/NetworkInterpolator.cs` | 274 |
| `AddSnapshot` | `InterpolationBuffer` | `void AddSnapshot(int tick, Vector3 position, Quaternion rotation, double time)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 727 |
| `AddSnapshot` | `ReplayFrameData` | `void AddSnapshot(ObjectSnapshot snapshot)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 73 |
| `AddSnapshot` | `StateHistoryBuffer` | `void AddSnapshot(StateSnapshot snapshot)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 255 |
| `Advance` | `NetworkSimulatedTime` | `void Advance(float deltaTime)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 771 |
| `AdvanceFrame` | `RollbackNetcodeReal` | `void AdvanceFrame(int tick, TInput[] inputs)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 630 |
| `AdvanceFrameWithLocalInput` | `RollbackNetcodeReal` | `void AdvanceFrameWithLocalInput(TInput localInput)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 659 |
| `AdvanceTick` | `ServerReconciliation` | `void AdvanceTick()` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 405 |
| `AlignToByte` | `NetworkReaderReal` | `void AlignToByte()` | `YamaEngine/Network/NetworkReaderReal.cs` | 595 |
| `AllocateBandwidthBudget` | `BandwidthOptimizer` | `static int AllocateBandwidthBudget(` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1021 |
| `Always` | `ReplicationConditions` | `static ReplicationConditionPredicate Always` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 310 |
| `AlwaysRelevant` | `NetworkObjectAttribute` | `bool AlwaysRelevant` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 87 |
| `AlwaysRelevant` | `ReplicationInterestObject` | `bool AlwaysRelevant` | `YamaEngine/Network/ReplicationGraphReal.cs` | 57 |
| `AlwaysRelevantTo` | `ReplicationInterestObject` | `HashSet<IPEndPoint> AlwaysRelevantTo` | `YamaEngine/Network/ReplicationGraphReal.cs` | 60 |
| `AngularVelocity` | `TimedSample` | `System.Numerics.Vector3 AngularVelocity` | `YamaEngine/Network/NetworkInterpolator.cs` | 92 |
| `AnimationState` | `ObjectState` | `uint AnimationState` | `YamaEngine/Network/NetworkSynchronizer.cs` | 99 |
| `AnimationTime` | `ObjectState` | `float AnimationTime` | `YamaEngine/Network/NetworkSynchronizer.cs` | 102 |
| `Append` | `NetworkCRC32` | `static uint Append(uint currentCRC, byte value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 536 |
| `AppendByte` | `CRC32Utility` | `static uint AppendByte(uint crc, byte b)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 976 |
| `ApplyMatchResult` | `SkillRatingSystem` | `void ApplyMatchResult(string playerA, string playerB, int scoreA, int scoreB)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 125 |
| `ApplyPreset` | `SimulationConfig` | `void ApplyPreset(SimulationConfig preset)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 378 |
| `AreAllPlayersReady` | `Room` | `bool AreAllPlayersReady()` | `YamaEngine/Network/RoomSystem.cs` | 440 |
| `AsMemory` | `NetworkSerializationWriter` | `ReadOnlyMemory<byte> AsMemory()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 71 |
| `AsMemory` | `NetworkWriterReal` | `ReadOnlyMemory<byte> AsMemory()` | `YamaEngine/Network/NetworkWriterReal.cs` | 74 |
| `AsSpan` | `BitWriter` | `ReadOnlySpan<byte> AsSpan()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1117 |
| `AsSpan` | `NetworkSerializationWriter` | `ReadOnlySpan<byte> AsSpan()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 68 |
| `AsSpan` | `NetworkWriterReal` | `ReadOnlySpan<byte> AsSpan()` | `YamaEngine/Network/NetworkWriterReal.cs` | 71 |
| `Assemble` | `FragmentAssembler` | `byte[]? Assemble()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2330 |
| `Attack` | `InputState` | `bool Attack` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 93 |
| `Attribute` | `NetworkObjectMetadata` | `NetworkObjectAttribute Attribute` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 181 |
| `Attribute` | `PropertyMetadata` | `NetworkPropertyAttribute Attribute` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 153 |
| `Attribute` | `PropertyMetadata` | `ReplicatedAttribute Attribute = null!` | `YamaEngine/Network/NetworkReplicationReal.cs` | 361 |
| `Attribute` | `RPCMethodEntry` | `required RpcAttribute Attribute` | `YamaEngine/Network/NetworkRPCReal.cs` | 66 |
| `AvailableTokens` | `BandwidthThrottler` | `double AvailableTokens` | `YamaEngine/Network/NetworkTransportReal.cs` | 1566 |
| `AverageBytes` | `RpcCallStats` | `double AverageBytes` | `YamaEngine/Network/RPCSystem.cs` | 940 |
| `AverageDelay` | `JitterBuffer` | `float AverageDelay` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 665 |
| `AverageDeltaSize` | `SyncStatistics` | `float AverageDeltaSize` | `YamaEngine/Network/NetworkSynchronizer.cs` | 147 |
| `AverageFullSize` | `SyncStatistics` | `float AverageFullSize` | `YamaEngine/Network/NetworkSynchronizer.cs` | 144 |
| `AverageLatencyMs` | `RPCStats` | `double AverageLatencyMs` | `YamaEngine/Network/NetworkRPCReal.cs` | 698 |
| `AverageLatencyMs` | `RpcDispatcher` | `double AverageLatencyMs` | `YamaEngine/Network/RPCSystem.cs` | 668 |
| `AverageRTT` | `NetworkStats` | `float AverageRTT` | `YamaEngine/Network/NetworkDebugSystem.cs` | 56 |
| `BanIP` | `NetworkManager` | `void BanIP(string ipAddress)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1673 |
| `BandwidthLimitBps` | `SimulationConfig` | `float BandwidthLimitBps` | `YamaEngine/Network/NetworkDebugSystem.cs` | 338 |
| `BandwidthThrottler` | `BandwidthThrottler` | `BandwidthThrottler(double maxBytesPerSecond, double maxBurstBytes)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1489 |
| `BannedIPs` | `NetworkManager` | `IReadOnlyCollection<string> BannedIPs` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1738 |
| `BitPacker` | `BitPacker` | `BitPacker(int capacityBytes = 256)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 64 |
| `BitPosition` | `BitPacker` | `int BitPosition` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 56 |
| `BitPosition` | `BitReader` | `int BitPosition` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1163 |
| `BitPosition` | `BitUnpacker` | `int BitPosition` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 184 |
| `BitPosition` | `BitWriter` | `int BitPosition` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1024 |
| `BitReader` | `BitReader` | `BitReader(byte[] data)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1171 |
| `BitReader` | `BitReader` | `BitReader(byte[] data, int bitOffset)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1178 |
| `BitUnpacker` | `BitUnpacker` | `BitUnpacker(byte[] data)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 189 |
| `BitUnpacker` | `BitUnpacker` | `BitUnpacker(byte[] data, int bitOffset)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 195 |
| `BitWriter` | `BitWriter` | `BitWriter(int initialCapacityBytes = 64)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1032 |
| `Broadcast` | `NetworkDriver` | `void Broadcast(byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1390 |
| `Broadcast` | `NetworkTransportLayer` | `void Broadcast(byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 885 |
| `Broadcast` | `SteamTransport` | `void Broadcast(byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1156 |
| `Broadcast` | `TCPTransport` | `void Broadcast(byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 634 |
| `Broadcast` | `TCPTransportReal` | `void Broadcast(byte[] data)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1248 |
| `Broadcast` | `UDPTransport` | `void Broadcast(byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 485 |
| `Broadcast` | `WebSocketTransport` | `void Broadcast(byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 851 |
| `BroadcastExcept` | `NetworkTransportLayer` | `void BroadcastExcept(int excludeConnectionId, byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 902 |
| `BroadcastRpc` | `RPCStats` | `void BroadcastRpc(uint methodId, object[]? args = null, IPEndPoint? excludeEndpoint = null)` | `YamaEngine/Network/NetworkRPCReal.cs` | 845 |
| `BroadcastToAll` | `NetworkManager` | `void BroadcastToAll(byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1756 |
| `BroadcastToAllExcept` | `NetworkManager` | `void BroadcastToAllExcept(int excludeConnectionId, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1768 |
| `BucketName` | `SkillRatingSystem` | `static string BucketName(SkillBucket b)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 140 |
| `Buffer` | `BitPacker` | `byte[] Buffer` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 79 |
| `Buffer` | `NetworkSerializationWriter` | `byte[] Buffer` | `YamaEngine/Network/NetworkSerializationReal.cs` | 65 |
| `Buffer` | `NetworkWriter` | `byte[] Buffer` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 244 |
| `Buffer` | `NetworkWriterReal` | `byte[] Buffer` | `YamaEngine/Network/NetworkWriterReal.cs` | 68 |
| `BufferSize` | `InterpolationConfig` | `int BufferSize` | `YamaEngine/Network/NetworkInterpolator.cs` | 135 |
| `BuildPayload` | `RpcDispatcher` | `byte[] BuildPayload(RpcMethodInfo methodInfo, object?[] args)` | `YamaEngine/Network/RPCSystem.cs` | 695 |
| `BytePosition` | `BitPacker` | `int BytePosition` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 59 |
| `BytePosition` | `BitWriter` | `int BytePosition` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1027 |
| `BytesReceived` | `ConnectionInfo` | `long BytesReceived` | `YamaEngine/Network/NetworkTransportLayer.cs` | 234 |
| `BytesReceived` | `NetworkConnection` | `long BytesReceived` | `YamaEngine/Network/NetworkCoreSystem.cs` | 260 |
| `BytesReceived` | `NetworkStats` | `long BytesReceived` | `YamaEngine/Network/NetworkDebugSystem.cs` | 41 |
| `BytesReceived` | `RPCStats` | `long BytesReceived` | `YamaEngine/Network/NetworkRPCReal.cs` | 694 |
| `BytesSent` | `ConnectionInfo` | `long BytesSent` | `YamaEngine/Network/NetworkTransportLayer.cs` | 231 |
| `BytesSent` | `NetworkConnection` | `long BytesSent` | `YamaEngine/Network/NetworkCoreSystem.cs` | 257 |
| `BytesSent` | `NetworkStats` | `long BytesSent` | `YamaEngine/Network/NetworkDebugSystem.cs` | 39 |
| `BytesSent` | `RPCStats` | `long BytesSent` | `YamaEngine/Network/NetworkRPCReal.cs` | 693 |
| `CRC32` | `NetworkFrameHeader` | `uint CRC32` | `YamaEngine/Network/NetworkFramingReal.cs` | 115 |
| `CalculateResult` | `SkillRatingSystem` | `(int newRatingA, int newRatingB) CalculateResult(int ratingA, int ratingB, float scoreA, float scoreB)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 114 |
| `CalculateSize` | `ReplayFrameData` | `void CalculateSize()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 62 |
| `CallCount` | `RpcCallStats` | `long CallCount` | `YamaEngine/Network/RPCSystem.cs` | 934 |
| `Callback` | `RPCDispatcherReal` | `Action<object>? Callback` | `YamaEngine/Network/NetworkRPCReal.cs` | 294 |
| `CallsReceived` | `RPCStats` | `long CallsReceived` | `YamaEngine/Network/NetworkRPCReal.cs` | 692 |
| `CallsSent` | `RPCStats` | `long CallsSent` | `YamaEngine/Network/NetworkRPCReal.cs` | 691 |
| `CameraMode` | `ReplayViewer` | `int CameraMode` | `YamaEngine/Network/NetworkReplaySystem.cs` | 731 |
| `CanRead` | `NetworkReaderReal` | `bool CanRead` | `YamaEngine/Network/NetworkReaderReal.cs` | 59 |
| `Capacity` | `InputHistoryBuffer` | `int Capacity` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 154 |
| `Capacity` | `InterpolationBuffer` | `int Capacity` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 699 |
| `Capacity` | `NetworkSerializationWriter` | `int Capacity` | `YamaEngine/Network/NetworkSerializationReal.cs` | 53 |
| `Capacity` | `NetworkWriterReal` | `int Capacity` | `YamaEngine/Network/NetworkWriterReal.cs` | 62 |
| `Capacity` | `TickBuffer` | `int Capacity` | `YamaEngine/Network/NetworkPredictionReal.cs` | 47 |
| `Category` | `LogEntry` | `string Category` | `YamaEngine/Network/NetworkDebugSystem.cs` | 206 |
| `ChangeOwnership` | `NetworkObject` | `void ChangeOwnership(int newOwnerConnectionId)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 266 |
| `ChangeOwnership` | `NetworkReplicationSystem` | `void ChangeOwnership(uint networkId, int newOwnerId)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1662 |
| `ChangePassword` | `Room` | `void ChangePassword(string newPassword)` | `YamaEngine/Network/RoomSystem.cs` | 482 |
| `ChangeSettings` | `Room` | `void ChangeSettings(RoomSettings newSettings)` | `YamaEngine/Network/RoomSystem.cs` | 464 |
| `ChangeThreshold` | `ReplicatedAttribute` | `float ChangeThreshold` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 82 |
| `ChangeThreshold` | `ReplicatedProperty` | `float ChangeThreshold` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 152 |
| `ChangedFlags` | `DeltaResult` | `StateFlags ChangedFlags` | `YamaEngine/Network/NetworkSynchronizer.cs` | 120 |
| `ChangedFlags` | `ObjectState` | `StateFlags ChangedFlags` | `YamaEngine/Network/NetworkSynchronizer.cs` | 78 |
| `ChangedFlags` | `SyncStateSnapshot` | `StateFlags ChangedFlags` | `YamaEngine/Network/NetworkSynchronizer.cs` | 180 |
| `Channel` | `NetworkFrameHeader` | `ChannelId Channel` | `YamaEngine/Network/NetworkFramingReal.cs` | 103 |
| `Channel` | `NetworkMessage` | `MessageChannel Channel` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1201 |
| `Channel` | `UDPTransportReal` | `TransportChannel Channel` | `YamaEngine/Network/NetworkTransportReal.cs` | 185 |
| `ChannelId` | `NetworkPropertyAttribute` | `int ChannelId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 67 |
| `ChatHistory` | `Room` | `List<ChatMessage> ChatHistory` | `YamaEngine/Network/RoomSystem.cs` | 313 |
| `ChatMessage` | `ChatMessage` | `ChatMessage(ChatMessageType type, int senderId, string senderName,` | `YamaEngine/Network/RoomSystem.cs` | 257 |
| `CheckBounds` | `NetworkReaderReal` | `bool CheckBounds(int requiredBytes)` | `YamaEngine/Network/NetworkReaderReal.cs` | 601 |
| `CheckTimeouts` | `RPCStats` | `void CheckTimeouts(double timeoutSeconds = 5.0)` | `YamaEngine/Network/NetworkRPCReal.cs` | 770 |
| `Checkpoints` | `ReplayHeader` | `List<ReplayCheckpoint> Checkpoints` | `YamaEngine/Network/NetworkReplaySystem.cs` | 257 |
| `CleanupExpired` | `NetworkLobbySystem` | `(int removedPlayers, int removedRooms) CleanupExpired()` | `YamaEngine/Network/NetworkLobbySystem.cs` | 784 |
| `CleanupTimeouts` | `FragmentationManager` | `void CleanupTimeouts(long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1408 |
| `CleanupTimeouts` | `MessageFragmenter` | `void CleanupTimeouts()` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 704 |
| `Clear` | `ClientPredictorReal` | `void Clear()` | `YamaEngine/Network/NetworkPredictionReal.cs` | 457 |
| `Clear` | `InterpolationBuffer` | `void Clear()` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 873 |
| `Clear` | `JitterBuffer` | `void Clear()` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 731 |
| `Clear` | `LagCompensatorReal` | `void Clear()` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 645 |
| `Clear` | `LogEntry` | `void Clear()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 308 |
| `Clear` | `NetMessageQueue` | `void Clear()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1281 |
| `Clear` | `NetworkWriterReal` | `void Clear()` | `YamaEngine/Network/NetworkWriterReal.cs` | 610 |
| `Clear` | `ObjectInterpolator` | `void Clear()` | `YamaEngine/Network/NetworkInterpolator.cs` | 775 |
| `Clear` | `RPCRegistryReal` | `void Clear()` | `YamaEngine/Network/NetworkRPCReal.cs` | 218 |
| `Clear` | `ReplicationGraphReal` | `void Clear()` | `YamaEngine/Network/ReplicationGraphReal.cs` | 228 |
| `Clear` | `ReplicationPriorityQueue` | `void Clear()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 694 |
| `Clear` | `RollbackNetcodeReal` | `void Clear()` | `YamaEngine/Network/NetworkPredictionReal.cs` | 849 |
| `Clear` | `RpcRegistry` | `void Clear()` | `YamaEngine/Network/RPCSystem.cs` | 627 |
| `Clear` | `TickBuffer` | `void Clear()` | `YamaEngine/Network/NetworkPredictionReal.cs` | 122 |
| `ClearAll` | `DeltaSerializer` | `void ClearAll()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 585 |
| `ClearAll` | `NetworkInterpolator` | `void ClearAll()` | `YamaEngine/Network/NetworkInterpolator.cs` | 953 |
| `ClearAllDirty` | `DeltaPropertyReplicator` | `void ClearAllDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 878 |
| `ClearBefore` | `TickBuffer` | `void ClearBefore(int tick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 106 |
| `ClearConnections` | `RPCStats` | `void ClearConnections()` | `YamaEngine/Network/NetworkRPCReal.cs` | 917 |
| `ClearDirty` | `DeltaPropertyReplicator` | `void ClearDirty(int propertyIndex)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 868 |
| `ClearDirty` | `NetworkVarBool` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 579 |
| `ClearDirty` | `NetworkVarFloat` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 482 |
| `ClearDirty` | `NetworkVarInt` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 543 |
| `ClearDirty` | `NetworkVarQuaternion` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 729 |
| `ClearDirty` | `NetworkVarString` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 614 |
| `ClearDirty` | `NetworkVarVector3` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 657 |
| `ClearDirty` | `NetworkVariable` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 400 |
| `ClearDirty` | `ReplicatedProperty` | `void ClearDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 221 |
| `ClearDirty` | `ReplicatedPropertyReal` | `void ClearDirty()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 281 |
| `ClearForConnection` | `NetMessageQueue` | `void ClearForConnection(int connectionId)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1290 |
| `ClearHistory` | `NetworkVisualizer` | `void ClearHistory()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 848 |
| `ClearObject` | `DeltaSerializer` | `void ClearObject(ulong objectId)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 569 |
| `ClearOlderThan` | `InputHistoryBuffer` | `void ClearOlderThan(int tickNumber)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 198 |
| `ClearOlderThan` | `StateHistoryBuffer` | `void ClearOlderThan(int tickNumber)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 271 |
| `ClearOlderThan` | `TickBuffer` | `void ClearOlderThan(int tick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 146 |
| `ClearPendingCallbacks` | `RPCStats` | `void ClearPendingCallbacks()` | `YamaEngine/Network/NetworkRPCReal.cs` | 908 |
| `ClearPools` | `NetworkSpawner` | `void ClearPools()` | `YamaEngine/Network/NetworkObjectSystem.cs` | 835 |
| `Client` | `TCPTransportReal` | `TcpClient Client = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 1029 |
| `ClientPredictorReal` | `ClientPredictorReal` | `ClientPredictorReal(` | `YamaEngine/Network/NetworkPredictionReal.cs` | 230 |
| `CloseRoom` | `NetworkLobbySystem` | `bool CloseRoom(string roomId)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 874 |
| `CloseRoom` | `RoomManager` | `void CloseRoom(int roomId)` | `YamaEngine/Network/RoomSystem.cs` | 699 |
| `CompressionRatio` | `SyncStatistics` | `float CompressionRatio` | `YamaEngine/Network/NetworkSynchronizer.cs` | 150 |
| `Compute` | `NetworkCRC32` | `static uint Compute(byte[] data, int offset = 0, int count = -1)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 509 |
| `ComputeCRC32` | `CRC32Utility` | `static uint ComputeCRC32(byte[] data, int offset = 0, int count = -1)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 917 |
| `ComputeCRC32` | `CRC32Utility` | `static uint ComputeCRC32(ReadOnlySpan<byte> data)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 937 |
| `ComputeCRC32Incremental` | `CRC32Utility` | `static uint ComputeCRC32Incremental(uint previousCRC, byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 956 |
| `ComputeCurrentChecksum` | `RollbackNetcodeReal` | `uint ComputeCurrentChecksum()` | `YamaEngine/Network/NetworkPredictionReal.cs` | 826 |
| `ComputeRelevance` | `ReplicationGraphReal` | `Dictionary<ulong, HashSet<IPEndPoint>> ComputeRelevance()` | `YamaEngine/Network/ReplicationGraphReal.cs` | 209 |
| `ComputeRelevantConnections` | `ReplicationGraphReal` | `HashSet<IPEndPoint> ComputeRelevantConnections(ulong objectId)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 197 |
| `ComputeSignedVarIntSize` | `VarIntUtility` | `static int ComputeSignedVarIntSize(int value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 665 |
| `ComputeVarInt64Size` | `VarIntUtility` | `static int ComputeVarInt64Size(ulong value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 671 |
| `ComputeVarIntSize` | `VarIntUtility` | `static int ComputeVarIntSize(uint value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 654 |
| `Condition` | `NetworkPropertyAttribute` | `ReplicationCondition Condition` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 58 |
| `Condition` | `ReplicatedAttribute` | `string Condition` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 76 |
| `Condition` | `RpcAttribute` | `string Condition` | `YamaEngine/Network/RPCSystem.cs` | 82 |
| `ConditionName` | `ReplicatedProperty` | `string ConditionName` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 149 |
| `ConditionName` | `RpcMethodInfo` | `string ConditionName` | `YamaEngine/Network/RPCSystem.cs` | 154 |
| `Config` | `NetworkDriver` | `NetworkConfig Config` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1336 |
| `Config` | `NetworkManager` | `NetworkConfig Config` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1482 |
| `Config` | `ObjectInterpolator` | `InterpolationConfig Config` | `YamaEngine/Network/NetworkInterpolator.cs` | 221 |
| `Config` | `SimulationConfig` | `SimulationConfig Config` | `YamaEngine/Network/NetworkDebugSystem.cs` | 350 |
| `CongestionWindow` | `ConnectionInfo` | `int CongestionWindow` | `YamaEngine/Network/NetworkTransportLayer.cs` | 255 |
| `CongestionWindow` | `ReliableChannel` | `int CongestionWindow` | `YamaEngine/Network/NetworkFramingReal.cs` | 460 |
| `CongestionWindow` | `UDPTransportReal` | `int CongestionWindow` | `YamaEngine/Network/NetworkTransportReal.cs` | 154 |
| `Connect` | `NetworkDriver` | `bool Connect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1422 |
| `Connect` | `NetworkTransportLayer` | `int Connect(string host, int port)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 626 |
| `Connect` | `NetworkTransportLayer` | `int Connect(IPEndPoint endpoint)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 648 |
| `Connect` | `SteamTransport` | `bool Connect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1170 |
| `Connect` | `TCPTransport` | `bool Connect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 731 |
| `Connect` | `UDPTransport` | `bool Connect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 527 |
| `Connect` | `WebSocketTransport` | `bool Connect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 914 |
| `ConnectTime` | `ConnectionInfo` | `DateTime ConnectTime` | `YamaEngine/Network/NetworkTransportLayer.cs` | 198 |
| `ConnectToServer` | `NetworkManager` | `bool ConnectToServer(string host, int port)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1547 |
| `ConnectToServer` | `NetworkManager` | `bool ConnectToServer(IPAddress address, int port)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1568 |
| `ConnectedTime` | `NetworkConnection` | `DateTime ConnectedTime` | `YamaEngine/Network/NetworkCoreSystem.cs` | 217 |
| `ConnectionCount` | `NetworkManager` | `int ConnectionCount` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1705 |
| `ConnectionCount` | `RPCStats` | `int ConnectionCount` | `YamaEngine/Network/NetworkRPCReal.cs` | 826 |
| `ConnectionCount` | `ReplicationGraphReal` | `int ConnectionCount` | `YamaEngine/Network/ReplicationGraphReal.cs` | 82 |
| `ConnectionCount` | `TCPTransportReal` | `int ConnectionCount` | `YamaEngine/Network/NetworkTransportReal.cs` | 1041 |
| `ConnectionId` | `ConnectionEventArgs` | `int ConnectionId` | `YamaEngine/Network/NetworkTransportLayer.cs` | 316 |
| `ConnectionId` | `ConnectionInfo` | `int ConnectionId` | `YamaEngine/Network/NetworkTransportLayer.cs` | 189 |
| `ConnectionId` | `LogEntry` | `int ConnectionId` | `YamaEngine/Network/NetworkDebugSystem.cs` | 208 |
| `ConnectionId` | `NetworkConnection` | `int ConnectionId` | `YamaEngine/Network/NetworkCoreSystem.cs` | 208 |
| `ConnectionId` | `PacketReceivedEventArgs` | `int ConnectionId` | `YamaEngine/Network/NetworkTransportLayer.cs` | 326 |
| `ConnectionId` | `RoomPlayer` | `int ConnectionId` | `YamaEngine/Network/RoomSystem.cs` | 196 |
| `ConnectionInfo` | `ConnectionInfo` | `ConnectionInfo(int id, IPEndPoint endpoint)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 270 |
| `ConnectionTimeout` | `NetworkConfig` | `float ConnectionTimeout` | `YamaEngine/Network/NetworkCoreSystem.cs` | 144 |
| `ConnectionTimeout` | `TransportConfig` | `int ConnectionTimeout` | `YamaEngine/Network/NetworkTransportLayer.cs` | 144 |
| `Consume` | `BandwidthThrottler` | `void Consume(int bytes)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1531 |
| `Contains` | `RoomSettings` | `bool Contains(string key)` | `YamaEngine/Network/RoomSystem.cs` | 132 |
| `Contains` | `TickBuffer` | `bool Contains(int tick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 134 |
| `Content` | `ChatMessage` | `string Content` | `YamaEngine/Network/RoomSystem.cs` | 252 |
| `CopyTo` | `NetworkSerializationWriter` | `void CopyTo(System.IO.Stream stream)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 94 |
| `CopyTo` | `NetworkWriterReal` | `void CopyTo(System.IO.Stream stream)` | `YamaEngine/Network/NetworkWriterReal.cs` | 668 |
| `CorrectionCount` | `ClientPrediction` | `int CorrectionCount` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 306 |
| `CorrectionCount` | `ClientPredictorReal` | `int CorrectionCount` | `YamaEngine/Network/NetworkPredictionReal.cs` | 207 |
| `Count` | `InterpolationBuffer` | `int Count` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 696 |
| `Count` | `JitterBuffer` | `int Count` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 662 |
| `Count` | `NetworkInterpolator` | `int Count` | `YamaEngine/Network/NetworkInterpolator.cs` | 968 |
| `Count` | `RPCRegistryReal` | `int Count` | `YamaEngine/Network/NetworkRPCReal.cs` | 93 |
| `Count` | `ReplicationPriorityQueue` | `int Count` | `YamaEngine/Network/NetworkReplicationReal.cs` | 626 |
| `Create` | `NetworkPacket` | `static NetworkPacket Create(PacketType type, byte[] payload, bool reliable = false)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 70 |
| `Create` | `TimedSample` | `static TimedSample Create(long timestamp, System.Numerics.Vector3 position,` | `YamaEngine/Network/NetworkInterpolator.cs` | 99 |
| `CreateDefault` | `NetworkFrameHeader` | `static NetworkFrameHeader CreateDefault()` | `YamaEngine/Network/NetworkFramingReal.cs` | 118 |
| `CreateRoom` | `NetworkLobbySystem` | `LobbyResult CreateRoom(string hostPlayerId, string hostName, string name,` | `YamaEngine/Network/NetworkLobbySystem.cs` | 437 |
| `CreateRoom` | `RoomManager` | `Room CreateRoom(string name, int maxPlayers = 16,` | `YamaEngine/Network/RoomSystem.cs` | 564 |
| `CreateRoom` | `RoomManager` | `Room CreateRoom(string name, RoomSettings settings,` | `YamaEngine/Network/RoomSystem.cs` | 581 |
| `CreateSession` | `NetworkSessionManager` | `LobbyResult CreateSession(int hostConnectionId, string roomName,` | `YamaEngine/Network/NetworkSessionManager.cs` | 166 |
| `CreateTicks` | `FragmentSendInfo` | `long CreateTicks` | `YamaEngine/Network/NetworkFramingReal.cs` | 1103 |
| `CreateTicks` | `ReassemblyBuffer` | `long CreateTicks` | `YamaEngine/Network/NetworkFramingReal.cs` | 1127 |
| `CreateTime` | `MessageFragmenter` | `DateTime CreateTime` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 725 |
| `CreateTime` | `NetworkObjectInstance` | `DateTime CreateTime` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 223 |
| `CreatedAt` | `MatchResult` | `DateTime CreatedAt` | `YamaEngine/Network/NetworkMatchmaking.cs` | 33 |
| `CreatedAtUtc` | `LobbyRoom` | `DateTime CreatedAtUtc` | `YamaEngine/Network/NetworkLobbySystem.cs` | 202 |
| `CreatedTime` | `ReplayCheckpoint` | `DateTime CreatedTime` | `YamaEngine/Network/NetworkReplaySystem.cs` | 167 |
| `CreatedTime` | `Room` | `DateTime CreatedTime` | `YamaEngine/Network/RoomSystem.cs` | 307 |
| `CurrentFrame` | `ReplayPlayer` | `ReplayFrameData? CurrentFrame` | `YamaEngine/Network/NetworkReplaySystem.cs` | 572 |
| `CurrentFrame` | `ReplayRecorder` | `int CurrentFrame` | `YamaEngine/Network/NetworkReplaySystem.cs` | 466 |
| `CurrentFrameIndex` | `ReplayPlayer` | `int CurrentFrameIndex` | `YamaEngine/Network/NetworkReplaySystem.cs` | 569 |
| `CurrentPlayerCount` | `Room` | `int CurrentPlayerCount` | `YamaEngine/Network/RoomSystem.cs` | 292 |
| `CurrentPosition` | `SmoothingMode` | `Vector3 CurrentPosition` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 568 |
| `CurrentRTO` | `ReliableChannel` | `float CurrentRTO` | `YamaEngine/Network/NetworkFramingReal.cs` | 439 |
| `CurrentRTT` | `ReliableChannel` | `float CurrentRTT` | `YamaEngine/Network/NetworkFramingReal.cs` | 442 |
| `CurrentResult` | `ObjectInterpolator` | `InterpolationResult CurrentResult` | `YamaEngine/Network/NetworkInterpolator.cs` | 227 |
| `CurrentRotation` | `SmoothingMode` | `Quaternion CurrentRotation` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 571 |
| `CurrentSequence` | `SequencedChannel` | `ushort CurrentSequence` | `YamaEngine/Network/NetworkFramingReal.cs` | 993 |
| `CurrentSequence` | `UnreliableChannel` | `ushort CurrentSequence` | `YamaEngine/Network/NetworkFramingReal.cs` | 911 |
| `CurrentState` | `RollbackNetcodeReal` | `TGameState CurrentState` | `YamaEngine/Network/NetworkPredictionReal.cs` | 834 |
| `CurrentTick` | `ClientPredictorReal` | `int CurrentTick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 213 |
| `CurrentTick` | `LagCompensatorReal` | `int CurrentTick` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 121 |
| `CurrentTick` | `RollbackNetcodeReal` | `int CurrentTick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 525 |
| `CurrentTick` | `ServerReconciliation` | `int CurrentTick` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 395 |
| `CurrentTime` | `NetworkSimulatedTime` | `float CurrentTime` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 748 |
| `CurrentTime` | `ReplayPlayer` | `float CurrentTime` | `YamaEngine/Network/NetworkReplaySystem.cs` | 585 |
| `CurrentValue` | `ReplicatedProperty` | `object? CurrentValue` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 134 |
| `Custom` | `ReplicationConditions` | `static ReplicationConditionPredicate Custom(Func<object?, bool> func)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 316 |
| `CustomData` | `NetworkObject` | `Dictionary<string, object> CustomData` | `YamaEngine/Network/NetworkObjectSystem.cs` | 145 |
| `CustomData` | `ObjectState` | `Dictionary<string, object> CustomData` | `YamaEngine/Network/NetworkSynchronizer.cs` | 105 |
| `CustomFloat` | `TimedSample` | `float CustomFloat` | `YamaEngine/Network/NetworkInterpolator.cs` | 95 |
| `CustomId` | `RpcAttribute` | `uint CustomId` | `YamaEngine/Network/RPCSystem.cs` | 88 |
| `CustomMatch` | `RoomManager` | `Room? CustomMatch(RoomPlayer player, Func<Room, bool> matchRule)` | `YamaEngine/Network/RoomSystem.cs` | 768 |
| `CustomProperties` | `RoomPlayer` | `Dictionary<string, object> CustomProperties` | `YamaEngine/Network/RoomSystem.cs` | 214 |
| `Data` | `NetworkWriter` | `byte[] Data` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 247 |
| `Data` | `PendingPacket` | `byte[] Data` | `YamaEngine/Network/NetworkTransportLayer.cs` | 290 |
| `Data` | `ReplayEvent` | `string Data` | `YamaEngine/Network/NetworkReplaySystem.cs` | 121 |
| `Data` | `TransportReceivedPacket` | `byte[] Data` | `YamaEngine/Network/NetworkCoreSystem.cs` | 416 |
| `Data` | `UDPTransportReal` | `byte[] Data = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 182 |
| `DataSize` | `ReplayFrameData` | `int DataSize` | `YamaEngine/Network/NetworkReplaySystem.cs` | 52 |
| `Debug` | `LogEntry` | `void Debug(string category, string message, int connId = 0)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 226 |
| `DebugInfo` | `ReplayFrameData` | `string DebugInfo` | `YamaEngine/Network/NetworkReplaySystem.cs` | 49 |
| `DeclaringType` | `RpcMethodInfo` | `Type DeclaringType` | `YamaEngine/Network/RPCSystem.cs` | 135 |
| `Default` | `InterpolationConfig` | `static InterpolationConfig Default` | `YamaEngine/Network/NetworkInterpolator.cs` | 162 |
| `Default` | `TransportConfig` | `static TransportConfig Default` | `YamaEngine/Network/NetworkTransportLayer.cs` | 180 |
| `DefaultConfig` | `NetworkInterpolator` | `InterpolationConfig DefaultConfig` | `YamaEngine/Network/NetworkInterpolator.cs` | 817 |
| `Delivery` | `RpcAttribute` | `RpcDelivery Delivery` | `YamaEngine/Network/RPCSystem.cs` | 79 |
| `Delivery` | `RpcCall` | `RpcDelivery Delivery` | `YamaEngine/Network/RPCSystem.cs` | 485 |
| `DeltaData` | `DeltaResult` | `byte[] DeltaData` | `YamaEngine/Network/NetworkSynchronizer.cs` | 117 |
| `DeltaSerializer` | `DeltaSerializer` | `DeltaSerializer()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 487 |
| `DeltaSize` | `DeltaResult` | `int DeltaSize` | `YamaEngine/Network/NetworkSynchronizer.cs` | 123 |
| `DeltaSyncBytes` | `SyncStatistics` | `long DeltaSyncBytes` | `YamaEngine/Network/NetworkSynchronizer.cs` | 141 |
| `DeltaSyncCount` | `SyncStatistics` | `int DeltaSyncCount` | `YamaEngine/Network/NetworkSynchronizer.cs` | 135 |
| `DeltaTime` | `NetworkTick` | `float DeltaTime` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 43 |
| `DeltaTime` | `ReplayFrameData` | `float DeltaTime` | `YamaEngine/Network/NetworkReplaySystem.cs` | 40 |
| `Dequantize16` | `FloatQuantizer` | `static float Dequantize16(ushort quantized, float min, float max)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 399 |
| `Dequantize8` | `FloatQuantizer` | `static float Dequantize8(byte quantized, float min, float max)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 386 |
| `DequantizeFloat` | `BandwidthOptimizer` | `static float DequantizeFloat(int quantized, float min, float max, int bits)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 982 |
| `DequantizeFloat` | `FloatQuantizationUtility` | `static float DequantizeFloat(uint quantized, float min, float max, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 724 |
| `DequantizeQuaternion` | `FloatQuantizationUtility` | `static Quaternion DequantizeQuaternion(byte largestAxis, bool isNegated, uint a, uint b, uint c, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 830 |
| `DequantizeQuaternion_Smallest3` | `FloatQuantizer` | `static Quaternion DequantizeQuaternion_Smallest3(` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 457 |
| `DequantizeVector3` | `BandwidthOptimizer` | `static Vector3 DequantizeVector3(short x, short y, short z, float range)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1000 |
| `DequantizeVector3` | `FloatQuantizationUtility` | `static Vector3 DequantizeVector3(uint qx, uint qy, uint qz, float min, float max, int bitsPerComponent)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 752 |
| `DequantizeVector3_16` | `FloatQuantizer` | `static Vector3 DequantizeVector3_16(ushort x, ushort y, ushort z, float range)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 414 |
| `Dequeue` | `MatchmakingQueue` | `bool Dequeue(string playerId)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 63 |
| `Description` | `ReplayCheckpoint` | `string Description` | `YamaEngine/Network/NetworkReplaySystem.cs` | 161 |
| `Deserialize` | `InputState` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 132 |
| `Deserialize` | `NetworkMessage` | `abstract void Deserialize(NetworkReader reader)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1210 |
| `Deserialize` | `NetworkVarBool` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 582 |
| `Deserialize` | `NetworkVarFloat` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 498 |
| `Deserialize` | `NetworkVarInt` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 546 |
| `Deserialize` | `NetworkVarQuaternion` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 760 |
| `Deserialize` | `NetworkVarString` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 617 |
| `Deserialize` | `NetworkVarVector3` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 676 |
| `Deserialize` | `NetworkVariable` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 431 |
| `Deserialize` | `ReplayHeader` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 235 |
| `Deserialize` | `ReplayHeader` | `bool Deserialize(byte[] data)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 332 |
| `Deserialize` | `ReplicatedPropertyReal` | `void Deserialize(NetworkReaderReal reader)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 329 |
| `Deserialize` | `RoomSettings` | `void Deserialize(NetworkReader reader)` | `YamaEngine/Network/RoomSystem.cs` | 160 |
| `DeserializeDelta` | `DeltaPropertyReplicator` | `void DeserializeDelta(NetworkReader reader)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 909 |
| `DeserializeDelta` | `DeltaSerializer` | `void DeserializeDelta(object obj, NetworkReaderReal reader)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 563 |
| `DeserializeObject` | `PropertyMetadata` | `void DeserializeObject(object obj, NetworkReaderReal reader)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 400 |
| `DeserializeParameter` | `RpcParameterSerializer` | `static object? DeserializeParameter(NetworkReader reader, Type type)` | `YamaEngine/Network/RPCSystem.cs` | 335 |
| `DeserializeParameters` | `RpcParameterSerializer` | `static object?[] DeserializeParameters(NetworkReader reader, Type[] paramTypes)` | `YamaEngine/Network/RPCSystem.cs` | 403 |
| `DeserializeState` | `NetworkObject` | `virtual void DeserializeState(NetworkReader reader)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 381 |
| `DeserializeValue` | `NetworkValueSerializer` | `static object? DeserializeValue(NetworkReaderReal reader, Type type)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 109 |
| `Despawn` | `NetworkReplicationSystem` | `void Despawn(uint networkId)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 867 |
| `Destroy` | `NetworkSpawner` | `void Destroy(NetworkObject obj, DestroyReason reason = DestroyReason.ServerDestroy)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 759 |
| `DestroyById` | `NetworkSpawner` | `void DestroyById(int networkId, DestroyReason reason = DestroyReason.ServerDestroy)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 788 |
| `DestroyObjectsForConnection` | `NetworkObjectManager` | `void DestroyObjectsForConnection(int connectionId, DestroyReason reason)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 589 |
| `Difference` | `NetworkTick` | `int Difference(NetworkTick other)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 53 |
| `DirtyMask` | `DeltaPropertyReplicator` | `ulong DirtyMask` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 828 |
| `Disconnect` | `NetworkDriver` | `void Disconnect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1428 |
| `Disconnect` | `NetworkTransportLayer` | `void Disconnect(int connectionId, string reason = "")` | `YamaEngine/Network/NetworkTransportLayer.cs` | 736 |
| `Disconnect` | `SteamTransport` | `void Disconnect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1171 |
| `Disconnect` | `TCPTransport` | `void Disconnect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 749 |
| `Disconnect` | `UDPTransport` | `void Disconnect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 542 |
| `Disconnect` | `WebSocketTransport` | `void Disconnect(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 942 |
| `DisconnectClient` | `NetworkManager` | `void DisconnectClient(int connectionId, string reason = "Disconnected")` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1644 |
| `DisconnectClient` | `TCPTransportReal` | `void DisconnectClient()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1140 |
| `DisconnectFromServer` | `NetworkManager` | `void DisconnectFromServer()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1605 |
| `Dispatcher` | `NetworkRPC` | `static RpcDispatcher Dispatcher` | `YamaEngine/Network/RPCSystem.cs` | 981 |
| `DisplayName` | `LeaderboardEntry` | `int Rank; public string PlayerId, DisplayName` | `YamaEngine/Network/NetworkMatchmaking.cs` | 38 |
| `DisplayName` | `RoomPlayer` | `string DisplayName` | `YamaEngine/Network/RoomSystem.cs` | 193 |
| `Dispose` | `BitWriter` | `void Dispose()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1144 |
| `Dispose` | `NetworkInterpolator` | `void Dispose()` | `YamaEngine/Network/NetworkInterpolator.cs` | 973 |
| `Dispose` | `NetworkInterpolator` | `virtual void Dispose(bool disposing)` | `YamaEngine/Network/NetworkInterpolator.cs` | 979 |
| `Dispose` | `NetworkLobbySystem` | `void Dispose()` | `YamaEngine/Network/NetworkLobbySystem.cs` | 895 |
| `Dispose` | `NetworkReplicationSystem` | `void Dispose()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1902 |
| `Dispose` | `NetworkReplicationSystem` | `virtual void Dispose(bool disposing)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1908 |
| `Dispose` | `NetworkSerializationWriter` | `void Dispose()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 512 |
| `Dispose` | `NetworkSessionManager` | `void Dispose()` | `YamaEngine/Network/NetworkSessionManager.cs` | 266 |
| `Dispose` | `NetworkSynchronizer` | `void Dispose()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1256 |
| `Dispose` | `NetworkSynchronizer` | `virtual void Dispose(bool disposing)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1262 |
| `Dispose` | `NetworkTransportLayer` | `void Dispose()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2271 |
| `Dispose` | `NetworkTransportLayer` | `virtual void Dispose(bool disposing)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2277 |
| `Dispose` | `NetworkWriterReal` | `void Dispose()` | `YamaEngine/Network/NetworkWriterReal.cs` | 675 |
| `Dispose` | `ObjectInterpolator` | `void Dispose()` | `YamaEngine/Network/NetworkInterpolator.cs` | 799 |
| `Dispose` | `TCPTransportReal` | `void Dispose()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1396 |
| `Dispose` | `UDPTransportReal` | `void Dispose()` | `YamaEngine/Network/NetworkTransportReal.cs` | 976 |
| `DistanceBasedImportance` | `BandwidthOptimizer` | `static float DistanceBasedImportance(Vector3 viewerPos, Vector3 objectPos,` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1011 |
| `Draws` | `LeaderboardEntry` | `int Rating; public int Wins, Losses, Draws` | `YamaEngine/Network/NetworkMatchmaking.cs` | 39 |
| `Driver` | `NetworkManager` | `NetworkDriver Driver` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1479 |
| `DuplicateAckCount` | `ConnectionInfo` | `int DuplicateAckCount` | `YamaEngine/Network/NetworkTransportLayer.cs` | 264 |
| `Duration` | `ReplayHeader` | `float Duration` | `YamaEngine/Network/NetworkReplaySystem.cs` | 209 |
| `EdgeCase` | `SimulationConfig` | `static readonly SimulationConfig EdgeCase = new SimulationConfig` | `YamaEngine/Network/NetworkDebugSystem.cs` | 365 |
| `EnableCongestionControl` | `TransportConfig` | `bool EnableCongestionControl` | `YamaEngine/Network/NetworkTransportLayer.cs` | 159 |
| `EnableEncryption` | `NetworkConnection` | `void EnableEncryption(EncryptionMode mode)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 350 |
| `EnableIPv6` | `TransportConfig` | `bool EnableIPv6` | `YamaEngine/Network/NetworkTransportLayer.cs` | 168 |
| `EnableNagle` | `TransportConfig` | `bool EnableNagle` | `YamaEngine/Network/NetworkTransportLayer.cs` | 156 |
| `EnableQoS` | `TransportConfig` | `bool EnableQoS` | `YamaEngine/Network/NetworkTransportLayer.cs` | 171 |
| `EnableQuantizationSmoothing` | `InterpolationConfig` | `bool EnableQuantizationSmoothing` | `YamaEngine/Network/NetworkInterpolator.cs` | 153 |
| `Encryption` | `NetworkConfig` | `EncryptionMode Encryption` | `YamaEngine/Network/NetworkCoreSystem.cs` | 180 |
| `EncryptionKey` | `NetworkConfig` | `byte[]? EncryptionKey` | `YamaEngine/Network/NetworkCoreSystem.cs` | 183 |
| `EncryptionMode` | `NetworkConnection` | `EncryptionMode EncryptionMode` | `YamaEngine/Network/NetworkCoreSystem.cs` | 248 |
| `EndGame` | `NetworkLobbySystem` | `LobbyResult EndGame(string hostId)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 666 |
| `EndGame` | `NetworkSessionManager` | `LobbyResult EndGame(int hostConnectionId)` | `YamaEngine/Network/NetworkSessionManager.cs` | 228 |
| `EndGame` | `Room` | `void EndGame()` | `YamaEngine/Network/RoomSystem.cs` | 498 |
| `EndPoint` | `TCPTransportReal` | `IPEndPoint EndPoint = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 1031 |
| `EndPoint` | `UDPTransportReal` | `IPEndPoint? EndPoint` | `YamaEngine/Network/NetworkTransportReal.cs` | 166 |
| `Endpoint` | `ReplicationConnectionView` | `IPEndPoint Endpoint` | `YamaEngine/Network/ReplicationGraphReal.cs` | 29 |
| `Enqueue` | `JitterBuffer` | `void Enqueue(T data, float receiveTime)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 682 |
| `Enqueue` | `MatchmakingQueue` | `void Enqueue(PlayerMatchData player)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 58 |
| `Enqueue` | `NetMessageQueue` | `void Enqueue(NetworkMessage message, int connectionId)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1245 |
| `Enqueue` | `ReplicationPriorityQueue` | `void Enqueue(ReplicationEntry entry)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 635 |
| `EnsureCapacity` | `NetworkWriter` | `void EnsureCapacity(int needed)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 256 |
| `EnsureCapacity` | `NetworkWriterReal` | `void EnsureCapacity(int additionalBytes)` | `YamaEngine/Network/NetworkWriterReal.cs` | 636 |
| `Enum` | `BitPacker` | `void WriteEnum<T>(T value) where T : Enum` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 118 |
| `Enum` | `BitUnpacker` | `T ReadEnum<T>(int maxValues) where T : Enum` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 235 |
| `Error` | `LogEntry` | `void Error(string category, string message, int connId = 0)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 238 |
| `ErrorCallback` | `RPCDispatcherReal` | `Action<Exception>? ErrorCallback` | `YamaEngine/Network/NetworkRPCReal.cs` | 295 |
| `ErrorCount` | `RpcCallStats` | `long ErrorCount` | `YamaEngine/Network/RPCSystem.cs` | 938 |
| `EstimateObjectSize` | `PropertyMetadata` | `int EstimateObjectSize(object obj)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 462 |
| `EstimateSize` | `NetworkValueSerializer` | `static int EstimateSize(Type type)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 196 |
| `EstimateSize` | `ObjectSnapshot` | `int EstimateSize()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 111 |
| `EstimateSize` | `ReplayEvent` | `int EstimateSize()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 138 |
| `EstimateSize` | `ReplayHeader` | `long EstimateSize()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 266 |
| `EstimateTypeSize` | `RpcParameterSerializer` | `static int EstimateTypeSize(Type type)` | `YamaEngine/Network/RPCSystem.cs` | 211 |
| `EstimatedSize` | `ReplicatedProperty` | `int EstimatedSize` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 164 |
| `EstimatedSize` | `RpcMethodInfo` | `int EstimatedSize` | `YamaEngine/Network/RPCSystem.cs` | 160 |
| `EstimatedWaitTime` | `MatchResult` | `MatchConfig Config; public int EstimatedWaitTime` | `YamaEngine/Network/NetworkMatchmaking.cs` | 32 |
| `Evaluate` | `RpcConditionRegistry` | `static bool Evaluate(string name, object context)` | `YamaEngine/Network/RPCSystem.cs` | 445 |
| `EventType` | `ReplayEvent` | `string EventType` | `YamaEngine/Network/NetworkReplaySystem.cs` | 118 |
| `Events` | `ReplayFrameData` | `List<ReplayEvent> Events` | `YamaEngine/Network/NetworkReplaySystem.cs` | 46 |
| `ExecuteCommand` | `NetworkConsole` | `string ExecuteCommand(string command)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 485 |
| `ExpectedReturnType` | `RPCDispatcherReal` | `Type? ExpectedReturnType` | `YamaEngine/Network/NetworkRPCReal.cs` | 293 |
| `ExponentialDecayRate` | `InterpolationConfig` | `float ExponentialDecayRate` | `YamaEngine/Network/NetworkInterpolator.cs` | 138 |
| `ExportFrameList` | `ReplayExport` | `static List<(int frame, float time, int objectCount)> ExportFrameList(ReplayStream stream)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 834 |
| `ExportSnapshot` | `NetworkSynchronizer` | `byte[] ExportSnapshot(SyncStateSnapshot snapshot)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1070 |
| `ExportToBytes` | `ReplayExport` | `static byte[] ExportToBytes(ReplayStream stream)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 828 |
| `ExportToJson` | `ReplayExport` | `static string ExportToJson(ReplayStream stream)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 783 |
| `Extrapolation` | `InterpolationConfig` | `ExtrapolationMethod Extrapolation` | `YamaEngine/Network/NetworkInterpolator.cs` | 123 |
| `ExtrapolationDuration` | `InterpolationResult` | `float ExtrapolationDuration` | `YamaEngine/Network/NetworkInterpolator.cs` | 206 |
| `ExtrapolationFactor` | `SmoothingMode` | `float ExtrapolationFactor` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 565 |
| `ExtrapolationVelocityDamping` | `InterpolationConfig` | `float ExtrapolationVelocityDamping` | `YamaEngine/Network/NetworkInterpolator.cs` | 141 |
| `Factory` | `NetworkObjectMetadata` | `Func<INetworkObject> Factory` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 187 |
| `Fast` | `InterpolationConfig` | `static InterpolationConfig Fast` | `YamaEngine/Network/NetworkInterpolator.cs` | 165 |
| `FastForward` | `ReplayPlayer` | `void FastForward(float speed)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 677 |
| `Finalize` | `CRC32Utility` | `static uint Finalize(uint intermediateCRC)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 983 |
| `FindByFullName` | `RpcRegistry` | `RpcMethodInfo? FindByFullName(string fullName)` | `YamaEngine/Network/RPCSystem.cs` | 612 |
| `FindById` | `NetworkObjectManager` | `NetworkObject? FindById(int networkId)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 506 |
| `FindById` | `RpcRegistry` | `RpcMethodInfo? FindById(uint methodId)` | `YamaEngine/Network/RPCSystem.cs` | 606 |
| `FindByName` | `NetworkObjectManager` | `List<NetworkObject> FindByName(string name)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 512 |
| `FindByOwner` | `NetworkObjectManager` | `List<NetworkObject> FindByOwner(int connectionId)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 549 |
| `FindByTag` | `NetworkObjectManager` | `List<NetworkObject> FindByTag(string tag)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 567 |
| `FindMatches` | `MatchmakingQueue` | `List<PlayerMatchData[]> FindMatches()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 68 |
| `FirstReceivedTime` | `UDPTransportReal` | `double FirstReceivedTime` | `YamaEngine/Network/NetworkTransportReal.cs` | 194 |
| `FirstSendTime` | `PendingPacket` | `long FirstSendTime` | `YamaEngine/Network/NetworkTransportLayer.cs` | 293 |
| `FixedDt` | `LagCompensatorReal` | `float FixedDt` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 127 |
| `Flush` | `JitterBuffer` | `List<T> Flush()` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 722 |
| `FlushBits` | `NetworkReaderReal` | `void FlushBits()` | `YamaEngine/Network/NetworkReaderReal.cs` | 402 |
| `FlushBits` | `NetworkSerializationWriter` | `void FlushBits()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 390 |
| `FlushBits` | `NetworkWriterReal` | `void FlushBits()` | `YamaEngine/Network/NetworkWriterReal.cs` | 393 |
| `FollowTargetId` | `ReplayViewer` | `int FollowTargetId` | `YamaEngine/Network/NetworkReplaySystem.cs` | 738 |
| `Fragment` | `MessageFragmenter` | `List<byte[]> Fragment(byte[] message, int length)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 584 |
| `FragmentAssembler` | `FragmentAssembler` | `FragmentAssembler(int totalFragments)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2305 |
| `FragmentData` | `FragmentSendInfo` | `byte[][] FragmentData` | `YamaEngine/Network/NetworkFramingReal.cs` | 1100 |
| `FragmentData` | `ReassemblyBuffer` | `byte[][] FragmentData` | `YamaEngine/Network/NetworkFramingReal.cs` | 1121 |
| `FragmentMessage` | `FragmentationManager` | `List<NetworkFrame> FragmentMessage(byte[] message, ChannelId channel)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1188 |
| `FragmentTimeoutMs` | `MessageFragmenter` | `int FragmentTimeoutMs` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 556 |
| `Fragments` | `UDPTransportReal` | `byte[][] Fragments = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 192 |
| `FrameData` | `SentPacketInfo` | `byte[] FrameData` | `YamaEngine/Network/NetworkFramingReal.cs` | 352 |
| `FrameId` | `NetworkFrameHeader` | `uint FrameId` | `YamaEngine/Network/NetworkFramingReal.cs` | 94 |
| `FrameNumber` | `ReplayCheckpoint` | `int FrameNumber` | `YamaEngine/Network/NetworkReplaySystem.cs` | 155 |
| `FrameNumber` | `ReplayFrameData` | `int FrameNumber` | `YamaEngine/Network/NetworkReplaySystem.cs` | 34 |
| `FrameType` | `NetworkFrameHeader` | `NetworkFrameType FrameType` | `YamaEngine/Network/NetworkFramingReal.cs` | 91 |
| `Frames` | `ReplayHeader` | `List<ReplayFrameData> Frames` | `YamaEngine/Network/NetworkReplaySystem.cs` | 254 |
| `FramesSimulated` | `RollbackNetcodeReal` | `int FramesSimulated` | `YamaEngine/Network/NetworkPredictionReal.cs` | 519 |
| `FreeCameraPosition` | `ReplayViewer` | `Vector3 FreeCameraPosition` | `YamaEngine/Network/NetworkReplaySystem.cs` | 741 |
| `FreeCameraRotation` | `ReplayViewer` | `Quaternion FreeCameraRotation` | `YamaEngine/Network/NetworkReplaySystem.cs` | 744 |
| `FriendlyFire` | `RoomSettings` | `bool FriendlyFire` | `YamaEngine/Network/RoomSystem.cs` | 112 |
| `From` | `TransportReceivedPacket` | `IPEndPoint From` | `YamaEngine/Network/NetworkCoreSystem.cs` | 414 |
| `FullName` | `RpcMethodInfo` | `string FullName` | `YamaEngine/Network/RPCSystem.cs` | 141 |
| `FullSyncBytes` | `SyncStatistics` | `long FullSyncBytes` | `YamaEngine/Network/NetworkSynchronizer.cs` | 138 |
| `FullSyncCount` | `SyncStatistics` | `int FullSyncCount` | `YamaEngine/Network/NetworkSynchronizer.cs` | 132 |
| `GameMode` | `ReplayHeader` | `string GameMode` | `YamaEngine/Network/NetworkReplaySystem.cs` | 206 |
| `GameMode` | `RoomSettings` | `string GameMode` | `YamaEngine/Network/RoomSystem.cs` | 94 |
| `GameStarted` | `NetworkLobbySystem` | `event EventHandler<LobbyEventArgs>? GameStarted` | `YamaEngine/Network/NetworkLobbySystem.cs` | 399 |
| `GenerateBandwidthChart` | `NetworkVisualizer` | `string GenerateBandwidthChart(int width = 60, int height = 10)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 784 |
| `GenerateConnectionSummary` | `NetworkVisualizer` | `string GenerateConnectionSummary()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 821 |
| `GenerateMethodId` | `RPCRegistryReal` | `static uint GenerateMethodId(string methodName, Type[] paramTypes)` | `YamaEngine/Network/NetworkRPCReal.cs` | 233 |
| `GenerateRTTChart` | `NetworkVisualizer` | `string GenerateRTTChart(int width = 60, int height = 10)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 751 |
| `GenerateReport` | `NetworkProfilerBridge` | `string GenerateReport()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 910 |
| `Get` | `TickBuffer` | `T Get(int tick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 99 |
| `GetAckInfo` | `ReliableChannel` | `void GetAckInfo(out ushort ackSequence, out uint ackBitfield)` | `YamaEngine/Network/NetworkFramingReal.cs` | 852 |
| `GetAll` | `NetworkObjectManager` | `IEnumerable<NetworkObject> GetAll()` | `YamaEngine/Network/NetworkObjectSystem.cs` | 573 |
| `GetAllCallStats` | `RpcDispatcher` | `IEnumerable<KeyValuePair<string, RpcCallStats>> GetAllCallStats()` | `YamaEngine/Network/RPCSystem.cs` | 905 |
| `GetAllConnections` | `NetworkTransportLayer` | `List<ConnectionInfo> GetAllConnections()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2123 |
| `GetAllKeys` | `RoomSettings` | `IEnumerable<string> GetAllKeys()` | `YamaEngine/Network/RoomSystem.cs` | 135 |
| `GetAllMethods` | `RpcRegistry` | `IEnumerable<RpcMethodInfo> GetAllMethods()` | `YamaEngine/Network/RPCSystem.cs` | 624 |
| `GetAllObjects` | `NetworkReplicationSystem` | `List<INetworkObject> GetAllObjects()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 915 |
| `GetAllRooms` | `RoomManager` | `IEnumerable<Room> GetAllRooms()` | `YamaEngine/Network/RoomSystem.cs` | 774 |
| `GetAllStats` | `NetworkRPC` | `static IEnumerable<KeyValuePair<string, RpcCallStats>> GetAllStats()` | `YamaEngine/Network/RPCSystem.cs` | 1058 |
| `GetAllStats` | `RPCStats` | `Dictionary<uint, RPCStats> GetAllStats()` | `YamaEngine/Network/NetworkRPCReal.cs` | 715 |
| `GetAroundPlayer` | `Leaderboard` | `LeaderboardEntry[] GetAroundPlayer(string playerId, int range = 10)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 195 |
| `GetAverageRelevantConnections` | `ReplicationGraphReal` | `float GetAverageRelevantConnections()` | `YamaEngine/Network/ReplicationGraphReal.cs` | 218 |
| `GetBucket` | `SkillRatingSystem` | `SkillBucket GetBucket(int rating)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 133 |
| `GetBuffer` | `BitPacker` | `byte[] GetBuffer(int outByteCount)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 71 |
| `GetCallStats` | `RpcDispatcher` | `RpcCallStats? GetCallStats(string methodName)` | `YamaEngine/Network/RPCSystem.cs` | 899 |
| `GetCheckpoints` | `ReplayViewer` | `List<ReplayCheckpoint> GetCheckpoints()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 764 |
| `GetClientAckTick` | `ServerReconciliation` | `int GetClientAckTick(int connectionId)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 408 |
| `GetConnection` | `NetworkManager` | `NetworkConnection? GetConnection(int connectionId)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1714 |
| `GetConnection` | `NetworkTransportLayer` | `ConnectionInfo? GetConnection(int connectionId)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2108 |
| `GetConnection` | `ReplicationGraphReal` | `ReplicationConnectionView GetConnection(IPEndPoint endpoint)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 118 |
| `GetConnectionByEndpoint` | `NetworkManager` | `NetworkConnection? GetConnectionByEndpoint(IPEndPoint endPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1723 |
| `GetConnectionId` | `NetworkSessionManager` | `int GetConnectionId(string playerId)` | `YamaEngine/Network/NetworkSessionManager.cs` | 260 |
| `GetConnectionRTT` | `LagCompensatorReal` | `double GetConnectionRTT(IPEndPoint connection)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 188 |
| `GetConnections` | `NetworkManager` | `List<NetworkConnection> GetConnections()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1696 |
| `GetCurrentState` | `NetworkSynchronizer` | `Dictionary<uint, ObjectState> GetCurrentState()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 399 |
| `GetDelayMs` | `PacketLossSimulator` | `double GetDelayMs()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1440 |
| `GetDescription` | `NetworkMessage` | `virtual string GetDescription()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1213 |
| `GetDescription` | `SimulationConfig` | `string GetDescription()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 433 |
| `GetDirtyProperties` | `DeltaPropertyReplicator` | `List<ReplicatedProperty> GetDirtyProperties()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 936 |
| `GetDirtyPropertiesSortedByPriority` | `DeltaPropertyReplicator` | `List<ReplicatedProperty> GetDirtyPropertiesSortedByPriority()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 948 |
| `GetEstimatedWaitTime` | `MatchmakingQueue` | `int GetEstimatedWaitTime(int skillRating)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 94 |
| `GetFormattedStats` | `NetworkStats` | `string GetFormattedStats()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 151 |
| `GetHistoricalState` | `LagCompensation` | `StateSnapshot GetHistoricalState(int connectionId, float rttSeconds)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 501 |
| `GetImportanceScore` | `ReplicatedProperty` | `float GetImportanceScore()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 263 |
| `GetInput` | `InputHistoryBuffer` | `InputState GetInput(int tickNumber)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 172 |
| `GetInterestGraph` | `NetworkObjectReplicator` | `ReplicationGraphReal GetInterestGraph()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 887 |
| `GetInterpolatedState` | `InterpolationBuffer` | `bool GetInterpolatedState(double currentTime, out Vector3 position, out Quaternion rotation)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 755 |
| `GetInterpolatedValue` | `NetworkInterpolator` | `InterpolationResult GetInterpolatedValue(uint objectId)` | `YamaEngine/Network/NetworkInterpolator.cs` | 877 |
| `GetInterpolatedValue` | `NetworkInterpolator` | `InterpolationResult GetInterpolatedValue(uint objectId, long currentTime)` | `YamaEngine/Network/NetworkInterpolator.cs` | 886 |
| `GetInterpolatedValue` | `ObjectInterpolator` | `InterpolationResult GetInterpolatedValue(long currentTime)` | `YamaEngine/Network/NetworkInterpolator.cs` | 326 |
| `GetLatestSnapshot` | `NetworkSynchronizer` | `SyncStateSnapshot GetLatestSnapshot()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 986 |
| `GetLogsByCategory` | `LogEntry` | `List<LogEntry> GetLogsByCategory(string category)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 284 |
| `GetLogsByLevel` | `LogEntry` | `List<LogEntry> GetLogsByLevel(LogLevel level)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 293 |
| `GetMetadata` | `PropertyMetadata` | `PropertyMetadata[] GetMetadata(Type type)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 419 |
| `GetMethod` | `RPCRegistryReal` | `RPCMethodEntry? GetMethod(uint methodId)` | `YamaEngine/Network/NetworkRPCReal.cs` | 189 |
| `GetMethod` | `RPCRegistryReal` | `RPCMethodEntry? GetMethod(string methodName)` | `YamaEngine/Network/NetworkRPCReal.cs` | 199 |
| `GetMethodsForType` | `RpcRegistry` | `List<RpcMethodInfo> GetMethodsForType(Type type)` | `YamaEngine/Network/RPCSystem.cs` | 618 |
| `GetMissingFragmentRequests` | `FragmentationManager` | `List<NetworkFrame> GetMissingFragmentRequests(long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1336 |
| `GetNextHeartbeatSequence` | `NetworkConnection` | `int GetNextHeartbeatSequence()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 357 |
| `GetObject` | `NetworkReplicationSystem` | `INetworkObject? GetObject(uint networkId)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 900 |
| `GetObject` | `ReplicationGraphReal` | `ReplicationInterestObject GetObject(ulong objectId)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 166 |
| `GetObjectState` | `NetworkSynchronizer` | `ObjectState GetObjectState(uint objectId)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 410 |
| `GetPlayer` | `Room` | `RoomPlayer? GetPlayer(int playerId)` | `YamaEngine/Network/RoomSystem.cs` | 434 |
| `GetPlayerId` | `NetworkSessionManager` | `string? GetPlayerId(int connectionId)` | `YamaEngine/Network/NetworkSessionManager.cs` | 256 |
| `GetPlayerRoom` | `RoomManager` | `Room? GetPlayerRoom(int playerId)` | `YamaEngine/Network/RoomSystem.cs` | 683 |
| `GetPlayers` | `Room` | `List<RoomPlayer> GetPlayers()` | `YamaEngine/Network/RoomSystem.cs` | 428 |
| `GetPosition` | `NetworkReaderReal` | `int GetPosition()` | `YamaEngine/Network/NetworkReaderReal.cs` | 577 |
| `GetPosition` | `NetworkWriterReal` | `int GetPosition()` | `YamaEngine/Network/NetworkWriterReal.cs` | 619 |
| `GetProperty` | `DeltaPropertyReplicator` | `ReplicatedProperty? GetProperty(int index)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 957 |
| `GetPublicRooms` | `RoomManager` | `List<Room> GetPublicRooms()` | `YamaEngine/Network/RoomSystem.cs` | 677 |
| `GetRange` | `StateHistoryBuffer` | `List<StateSnapshot> GetRange(int fromTick, int toTick)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 261 |
| `GetRange` | `TickBuffer` | `List<(int Tick, T Value)> GetRange(int fromTick, int toTick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 149 |
| `GetRating` | `SkillRatingSystem` | `int GetRating(string playerId)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 110 |
| `GetReceivedPackets` | `NetworkDriver` | `List<TransportReceivedPacket> GetReceivedPackets()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1411 |
| `GetRecentInputs` | `InputHistoryBuffer` | `List<InputState> GetRecentInputs(int count)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 175 |
| `GetRecentLogs` | `LogEntry` | `List<LogEntry> GetRecentLogs(int count = 100)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 274 |
| `GetRecentSnapshots` | `NetworkSynchronizer` | `List<SyncStateSnapshot> GetRecentSnapshots(int count = 10)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1049 |
| `GetRegisteredNames` | `RpcConditionRegistry` | `static IEnumerable<string> GetRegisteredNames()` | `YamaEngine/Network/RPCSystem.cs` | 454 |
| `GetRegisteredPlayers` | `LagCompensatorReal` | `List<ulong> GetRegisteredPlayers()` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 636 |
| `GetRemainingBytes` | `NetworkReaderReal` | `int GetRemainingBytes()` | `YamaEngine/Network/NetworkReaderReal.cs` | 586 |
| `GetRemainingBytes` | `NetworkWriterReal` | `int GetRemainingBytes()` | `YamaEngine/Network/NetworkWriterReal.cs` | 65 |
| `GetRewindState` | `LagCompensatorReal` | `Dictionary<ulong, PlayerSnapshot> GetRewindState()` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 305 |
| `GetRoom` | `RoomManager` | `Room? GetRoom(int roomId)` | `YamaEngine/Network/RoomSystem.cs` | 691 |
| `GetRoomList` | `NetworkLobbySystem` | `List<LobbyRoomInfo> GetRoomList(bool includeLocked = false)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 700 |
| `GetRooms` | `NetworkLobbySystem` | `IReadOnlyList<LobbyRoom> GetRooms()` | `YamaEngine/Network/NetworkLobbySystem.cs` | 714 |
| `GetSnapshot` | `StateHistoryBuffer` | `StateSnapshot GetSnapshot(int tickNumber)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 258 |
| `GetSnapshotBySequence` | `NetworkSynchronizer` | `SyncStateSnapshot GetSnapshotBySequence(uint sequence)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1000 |
| `GetStatistics` | `NetworkObjectManager` | `string GetStatistics()` | `YamaEngine/Network/NetworkObjectSystem.cs` | 600 |
| `GetStatistics` | `NetworkSynchronizer` | `SyncStatistics GetStatistics()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1220 |
| `GetStatistics` | `ObjectInterpolator` | `string GetStatistics()` | `YamaEngine/Network/NetworkInterpolator.cs` | 785 |
| `GetStatisticsReport` | `NetworkInterpolator` | `string GetStatisticsReport()` | `YamaEngine/Network/NetworkInterpolator.cs` | 932 |
| `GetStatisticsReport` | `NetworkReplicationSystem` | `string GetStatisticsReport()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1879 |
| `GetStatisticsReport` | `NetworkSynchronizer` | `string GetStatisticsReport()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1239 |
| `GetStatisticsReport` | `NetworkTransportLayer` | `string GetStatisticsReport()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2237 |
| `GetStats` | `NetworkRPC` | `static RpcCallStats? GetStats(string methodName)` | `YamaEngine/Network/RPCSystem.cs` | 1052 |
| `GetStats` | `RPCStats` | `RPCStats GetStats(uint methodId)` | `YamaEngine/Network/NetworkRPCReal.cs` | 704 |
| `GetStats` | `ReliableChannel` | `(int sentCount, int receivedCount, int retransmitCount) GetStats()` | `YamaEngine/Network/NetworkFramingReal.cs` | 861 |
| `GetTimelineInfo` | `ReplayViewer` | `string GetTimelineInfo()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 755 |
| `GetTop` | `Leaderboard` | `LeaderboardEntry[] GetTop(int count = 100)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 190 |
| `GetUnacknowledgedInputs` | `InputHistoryBuffer` | `List<InputState> GetUnacknowledgedInputs(int serverAckTick)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 186 |
| `GetWaitTimeSeconds` | `BandwidthThrottler` | `double GetWaitTimeSeconds(int bytes)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1519 |
| `GlobalTimeOffset` | `NetworkInterpolator` | `long GlobalTimeOffset` | `YamaEngine/Network/NetworkInterpolator.cs` | 820 |
| `Good3G` | `SimulationConfig` | `static readonly SimulationConfig Good3G = new SimulationConfig` | `YamaEngine/Network/NetworkDebugSystem.cs` | 359 |
| `HandleConnectionConnected` | `NetworkSessionManager` | `string HandleConnectionConnected(int connectionId, IPEndPoint? endpoint = null, string? playerName = null)` | `YamaEngine/Network/NetworkSessionManager.cs` | 113 |
| `HandleConnectionDisconnected` | `NetworkSessionManager` | `void HandleConnectionDisconnected(int connectionId)` | `YamaEngine/Network/NetworkSessionManager.cs` | 137 |
| `HandshakeComplete` | `WebSocketTransport` | `bool HandshakeComplete` | `YamaEngine/Network/NetworkCoreSystem.cs` | 815 |
| `HasConnection` | `NetworkSessionManager` | `bool HasConnection(int connectionId)` | `YamaEngine/Network/NetworkSessionManager.cs` | 264 |
| `HasData` | `TickBuffer` | `bool HasData` | `YamaEngine/Network/NetworkPredictionReal.cs` | 56 |
| `HasMore` | `BitReader` | `bool HasMore` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1166 |
| `HasMore` | `BitUnpacker` | `bool HasMore` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 187 |
| `HasMore` | `NetworkReaderReal` | `bool HasMore` | `YamaEngine/Network/NetworkReaderReal.cs` | 56 |
| `HasNewTarget` | `SmoothingMode` | `bool HasNewTarget` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 574 |
| `HasPassword` | `LobbyRoom` | `bool HasPassword` | `YamaEngine/Network/NetworkLobbySystem.cs` | 214 |
| `HasPassword` | `LobbyRoomInfo` | `bool HasPassword` | `YamaEngine/Network/NetworkLobbySystem.cs` | 283 |
| `HasReturnValue` | `RPCMethodEntry` | `bool HasReturnValue` | `YamaEngine/Network/NetworkRPCReal.cs` | 75 |
| `HasServerConfirmation` | `ClientPrediction` | `bool HasServerConfirmation` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 300 |
| `Header` | `NetworkFrame` | `NetworkFrameHeader Header` | `YamaEngine/Network/NetworkFramingReal.cs` | 142 |
| `Header` | `ReplayHeader` | `ReplayHeader Header` | `YamaEngine/Network/NetworkReplaySystem.cs` | 251 |
| `HeaderSize` | `NetworkFrameHeader` | `const int HeaderSize = 34` | `YamaEngine/Network/NetworkFramingReal.cs` | 85 |
| `Health` | `ObjectState` | `float Health` | `YamaEngine/Network/NetworkSynchronizer.cs` | 93 |
| `Heartbeat` | `NetworkLobbySystem` | `LobbyResult Heartbeat(string playerId, float latencyMs = 0f)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 743 |
| `Heartbeat` | `NetworkSessionManager` | `void Heartbeat(int connectionId, float latencyMs = 0f)` | `YamaEngine/Network/NetworkSessionManager.cs` | 243 |
| `HeartbeatBatch` | `NetworkLobbySystem` | `void HeartbeatBatch(IEnumerable<KeyValuePair<string, float>> heartbeats)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 764 |
| `HeartbeatInterval` | `NetworkConfig` | `float HeartbeatInterval` | `YamaEngine/Network/NetworkCoreSystem.cs` | 141 |
| `HeartbeatInterval` | `TransportConfig` | `int HeartbeatInterval` | `YamaEngine/Network/NetworkTransportLayer.cs` | 141 |
| `HeartbeatTimeout` | `NetworkLobbySystem` | `TimeSpan HeartbeatTimeout` | `YamaEngine/Network/NetworkLobbySystem.cs` | 380 |
| `Hit` | `HitResult` | `bool Hit` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 70 |
| `HitDistance` | `HitResult` | `float HitDistance` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 79 |
| `HitPlayerId` | `HitResult` | `ulong HitPlayerId` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 73 |
| `HitPoint` | `HitResult` | `Vector3 HitPoint` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 76 |
| `HostId` | `LobbyRoom` | `string HostId` | `YamaEngine/Network/NetworkLobbySystem.cs` | 199 |
| `HostId` | `LobbyRoomInfo` | `string HostId` | `YamaEngine/Network/NetworkLobbySystem.cs` | 287 |
| `HostPlayerId` | `Room` | `int HostPlayerId` | `YamaEngine/Network/RoomSystem.cs` | 310 |
| `HostToNetwork` | `NetworkByteOrder` | `static short HostToNetwork(short value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 754 |
| `HostToNetwork` | `NetworkByteOrder` | `static ushort HostToNetwork(ushort value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 768 |
| `HostToNetwork` | `NetworkByteOrder` | `static int HostToNetwork(int value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 782 |
| `HostToNetwork` | `NetworkByteOrder` | `static long HostToNetwork(long value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 796 |
| `INetworkObject` | `NetworkReplicationSystem` | `List<T> GetObjectsOfType<T>() where T : INetworkObject` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 934 |
| `Id` | `LobbyPlayer` | `string Id` | `YamaEngine/Network/NetworkLobbySystem.cs` | 111 |
| `Id` | `LobbyRoom` | `string Id` | `YamaEngine/Network/NetworkLobbySystem.cs` | 184 |
| `Id` | `LobbyRoomInfo` | `string Id` | `YamaEngine/Network/NetworkLobbySystem.cs` | 281 |
| `ImportSnapshot` | `NetworkSynchronizer` | `SyncStateSnapshot ImportSnapshot(byte[] data)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1092 |
| `InFlightCount` | `UDPTransportReal` | `int InFlightCount` | `YamaEngine/Network/NetworkTransportReal.cs` | 151 |
| `InSlowStart` | `ConnectionInfo` | `bool InSlowStart` | `YamaEngine/Network/NetworkTransportLayer.cs` | 261 |
| `Index` | `PropertyMetadata` | `int Index` | `YamaEngine/Network/NetworkReplicationReal.cs` | 362 |
| `Info` | `LogEntry` | `void Info(string category, string message, int connId = 0)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 230 |
| `Info` | `PropertyMetadata` | `PropertyInfo Info = null!` | `YamaEngine/Network/NetworkReplicationReal.cs` | 360 |
| `InitialCongestionWindow` | `TransportConfig` | `int InitialCongestionWindow` | `YamaEngine/Network/NetworkTransportLayer.cs` | 162 |
| `Initialize` | `NetworkDriver` | `bool Initialize()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1347 |
| `Initialize` | `RollbackNetcodeReal` | `void Initialize(TGameState initialState, int startTick = 0)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 568 |
| `InitializePool` | `NetworkSpawner` | `void InitializePool(string typeName, int initialCount, int maxCount)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 797 |
| `InputDelay` | `RollbackNetcodeReal` | `int InputDelay` | `YamaEngine/Network/NetworkPredictionReal.cs` | 528 |
| `InputHistory` | `ClientPrediction` | `InputHistoryBuffer InputHistory` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 285 |
| `InputHistoryBuffer` | `InputHistoryBuffer` | `InputHistoryBuffer(int capacity = 120)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 159 |
| `InputState` | `InputState` | `InputState(int tickNumber)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 104 |
| `Instance` | `NetworkConsole` | `static NetworkConsole Instance` | `YamaEngine/Network/NetworkDebugSystem.cs` | 464 |
| `Instance` | `NetworkLogger` | `static NetworkLogger Instance` | `YamaEngine/Network/NetworkDebugSystem.cs` | 193 |
| `Instance` | `NetworkManager` | `static NetworkManager Instance` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1474 |
| `Instance` | `NetworkObjectManager` | `static NetworkObjectManager Instance` | `YamaEngine/Network/NetworkObjectSystem.cs` | 421 |
| `Instance` | `NetworkProfilerBridge` | `static NetworkProfilerBridge Instance` | `YamaEngine/Network/NetworkDebugSystem.cs` | 870 |
| `Instance` | `NetworkSpawner` | `static NetworkSpawner Instance` | `YamaEngine/Network/NetworkObjectSystem.cs` | 626 |
| `Instance` | `RoomManager` | `static RoomManager Instance` | `YamaEngine/Network/RoomSystem.cs` | 541 |
| `Interact` | `InputState` | `bool Interact` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 96 |
| `InterpolationBuffer` | `InterpolationBuffer` | `InterpolationBuffer(int capacity = 16, double interpolationDelay = 0.1)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 708 |
| `InterpolationDelay` | `InterpolationBuffer` | `double InterpolationDelay` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 689 |
| `InterpolationDelay` | `InterpolationConfig` | `int InterpolationDelay` | `YamaEngine/Network/NetworkInterpolator.cs` | 126 |
| `InterpolationSpeed` | `SmoothingMode` | `float InterpolationSpeed` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 562 |
| `IsAutoGenerated` | `ReplayCheckpoint` | `bool IsAutoGenerated` | `YamaEngine/Network/NetworkReplaySystem.cs` | 164 |
| `IsComplete` | `FragmentAssembler` | `bool IsComplete` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2328 |
| `IsCompleted` | `RpcCall` | `bool IsCompleted` | `YamaEngine/Network/RPCSystem.cs` | 497 |
| `IsConnected` | `TCPTransportReal` | `bool IsConnected` | `YamaEngine/Network/NetworkTransportReal.cs` | 1035 |
| `IsConnected` | `UDPTransportReal` | `bool IsConnected` | `YamaEngine/Network/NetworkTransportReal.cs` | 172 |
| `IsDestroyed` | `NetworkObject` | `bool IsDestroyed` | `YamaEngine/Network/NetworkObjectSystem.cs` | 133 |
| `IsDestroyed` | `NetworkObjectInstance` | `bool IsDestroyed` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 220 |
| `IsDestroying` | `NetworkObject` | `bool IsDestroying` | `YamaEngine/Network/NetworkObjectSystem.cs` | 130 |
| `IsDirty` | `NetworkVarBool` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 574 |
| `IsDirty` | `NetworkVarFloat` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 470 |
| `IsDirty` | `NetworkVarInt` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 538 |
| `IsDirty` | `NetworkVarQuaternion` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 718 |
| `IsDirty` | `NetworkVarString` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 610 |
| `IsDirty` | `NetworkVarVector3` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 646 |
| `IsDirty` | `NetworkVariable` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 356 |
| `IsDirty` | `ReplicatedProperty` | `bool IsDirty` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 140 |
| `IsDirty` | `ReplicatedPropertyReal` | `bool IsDirty` | `YamaEngine/Network/NetworkReplicationReal.cs` | 236 |
| `IsEnabled` | `SimulationConfig` | `bool IsEnabled` | `YamaEngine/Network/NetworkDebugSystem.cs` | 341 |
| `IsEnabled` | `SimulationConfig` | `bool IsEnabled` | `YamaEngine/Network/NetworkDebugSystem.cs` | 353 |
| `IsEncrypted` | `NetworkConnection` | `bool IsEncrypted` | `YamaEngine/Network/NetworkCoreSystem.cs` | 245 |
| `IsHost` | `RoomPlayer` | `bool IsHost` | `YamaEngine/Network/RoomSystem.cs` | 208 |
| `IsIPBanned` | `NetworkManager` | `bool IsIPBanned(string ipAddress)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1693 |
| `IsInRange` | `NetworkTick` | `bool IsInRange(int minTick, int maxTick)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 56 |
| `IsInitialSync` | `PropertyMetadata` | `bool IsInitialSync` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 162 |
| `IsInitialized` | `NetworkObjectBase` | `bool IsInitialized` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 134 |
| `IsLittleEndian` | `NetworkByteOrder` | `static readonly bool IsLittleEndian = BitConverter.IsLittleEndian` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 751 |
| `IsLocked` | `LobbyRoom` | `bool IsLocked` | `YamaEngine/Network/NetworkLobbySystem.cs` | 211 |
| `IsLocked` | `Room` | `bool IsLocked` | `YamaEngine/Network/RoomSystem.cs` | 301 |
| `IsOnline` | `LobbyPlayer` | `bool IsOnline` | `YamaEngine/Network/NetworkLobbySystem.cs` | 145 |
| `IsOwnedByClient` | `NetworkObject` | `bool IsOwnedByClient` | `YamaEngine/Network/NetworkObjectSystem.cs` | 98 |
| `IsOwnedByServer` | `NetworkObject` | `bool IsOwnedByServer` | `YamaEngine/Network/NetworkObjectSystem.cs` | 95 |
| `IsPersistent` | `NetworkObject` | `bool IsPersistent` | `YamaEngine/Network/NetworkObjectSystem.cs` | 136 |
| `IsPlaying` | `ReplayPlayer` | `bool IsPlaying` | `YamaEngine/Network/NetworkReplaySystem.cs` | 566 |
| `IsProfiling` | `NetworkProfilerBridge` | `bool IsProfiling` | `YamaEngine/Network/NetworkDebugSystem.cs` | 883 |
| `IsReady` | `LobbyPlayer` | `bool IsReady` | `YamaEngine/Network/NetworkLobbySystem.cs` | 138 |
| `IsReady` | `PlayerMatchData` | `int TeamIndex; public bool IsPartyLeader, IsReady` | `YamaEngine/Network/NetworkMatchmaking.cs` | 13 |
| `IsReady` | `RoomPlayer` | `bool IsReady` | `YamaEngine/Network/RoomSystem.cs` | 202 |
| `IsRecording` | `ReplayRecorder` | `bool IsRecording` | `YamaEngine/Network/NetworkReplaySystem.cs` | 463 |
| `IsRelevant` | `ReplicationGraphReal` | `bool IsRelevant(ulong objectId, IPEndPoint endpoint)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 177 |
| `IsRewound` | `LagCompensatorReal` | `bool IsRewound` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 124 |
| `IsRunning` | `NetworkDriver` | `bool IsRunning` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1333 |
| `IsRunning` | `NetworkManager` | `bool IsRunning` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1488 |
| `IsRunning` | `NetworkTransportLayer` | `bool IsRunning` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2222 |
| `IsRunning` | `SteamTransport` | `bool IsRunning` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1134 |
| `IsRunning` | `TCPTransport` | `bool IsRunning` | `YamaEngine/Network/NetworkCoreSystem.cs` | 564 |
| `IsRunning` | `TCPTransportReal` | `bool IsRunning` | `YamaEngine/Network/NetworkTransportReal.cs` | 1040 |
| `IsRunning` | `UDPTransport` | `bool IsRunning` | `YamaEngine/Network/NetworkCoreSystem.cs` | 434 |
| `IsRunning` | `UDPTransportReal` | `bool IsRunning` | `YamaEngine/Network/NetworkTransportReal.cs` | 148 |
| `IsRunning` | `WebSocketTransport` | `bool IsRunning` | `YamaEngine/Network/NetworkCoreSystem.cs` | 792 |
| `IsSent` | `RpcCall` | `bool IsSent` | `YamaEngine/Network/RPCSystem.cs` | 494 |
| `IsServer` | `NetworkObjectBase` | `bool IsServer` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 132 |
| `IsServer` | `NetworkSessionManager` | `bool IsServer` | `YamaEngine/Network/NetworkSessionManager.cs` | 58 |
| `IsServer` | `NetworkTransportLayer` | `bool IsServer` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2227 |
| `IsServerSide` | `WebSocketTransport` | `bool IsServerSide = true` | `YamaEngine/Network/NetworkCoreSystem.cs` | 816 |
| `IsSpawned` | `NetworkObject` | `bool IsSpawned` | `YamaEngine/Network/NetworkObjectSystem.cs` | 127 |
| `IsStatic` | `RPCMethodEntry` | `bool IsStatic` | `YamaEngine/Network/NetworkRPCReal.cs` | 72 |
| `IsSynchronized` | `NetworkSimulatedTime` | `bool IsSynchronized` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 763 |
| `IsTableReady` | `CRC32Utility` | `static bool IsTableReady` | `YamaEngine/Network/NetworkSerializationReal.cs` | 891 |
| `IsTimedOut` | `NetworkConnection` | `bool IsTimedOut(float timeoutSeconds)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 360 |
| `IsTraceEnabled` | `NetworkConsole` | `bool IsTraceEnabled` | `YamaEngine/Network/NetworkDebugSystem.cs` | 477 |
| `IsValid` | `PlayerSnapshot` | `bool IsValid` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 42 |
| `IsValid` | `TickBuffer` | `bool IsValid` | `YamaEngine/Network/NetworkPredictionReal.cs` | 38 |
| `Jitter` | `NetworkConnection` | `float Jitter` | `YamaEngine/Network/NetworkCoreSystem.cs` | 226 |
| `Jitter` | `NetworkStats` | `float Jitter` | `YamaEngine/Network/NetworkDebugSystem.cs` | 62 |
| `JitterBuffer` | `JitterBuffer` | `JitterBuffer(float bufferDelay = 0.05f, int maxSize = 64)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 675 |
| `JitterMs` | `PacketLossSimulator` | `double JitterMs` | `YamaEngine/Network/NetworkTransportReal.cs` | 1419 |
| `JitterMs` | `SimulationConfig` | `float JitterMs` | `YamaEngine/Network/NetworkDebugSystem.cs` | 332 |
| `JoinRoom` | `NetworkLobbySystem` | `LobbyResult JoinRoom(string playerId, string playerName, string roomId,` | `YamaEngine/Network/NetworkLobbySystem.cs` | 483 |
| `JoinRoom` | `RoomManager` | `bool JoinRoom(int roomId, RoomPlayer player, string? password = null)` | `YamaEngine/Network/RoomSystem.cs` | 593 |
| `JoinSession` | `NetworkSessionManager` | `LobbyResult JoinSession(int clientConnectionId, string roomId,` | `YamaEngine/Network/NetworkSessionManager.cs` | 182 |
| `JoinTime` | `RoomPlayer` | `DateTime JoinTime` | `YamaEngine/Network/RoomSystem.cs` | 211 |
| `JoinedAtUtc` | `LobbyPlayer` | `DateTime JoinedAtUtc` | `YamaEngine/Network/NetworkLobbySystem.cs` | 132 |
| `Jump` | `InputState` | `bool Jump` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 87 |
| `JumpToCheckpoint` | `ReplayPlayer` | `void JumpToCheckpoint(string checkpointName)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 669 |
| `JumpToFrame` | `ReplayPlayer` | `void JumpToFrame(int frameIndex)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 644 |
| `JumpToTime` | `ReplayPlayer` | `void JumpToTime(float time)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 654 |
| `KickClient` | `NetworkManager` | `void KickClient(int connectionId, string reason = "Kicked")` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1667 |
| `KickPlayer` | `NetworkLobbySystem` | `LobbyResult KickPlayer(string hostId, string targetId)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 595 |
| `KickPlayer` | `Room` | `bool KickPlayer(int requesterId, int targetPlayerId)` | `YamaEngine/Network/RoomSystem.cs` | 418 |
| `KickPlayer` | `RoomManager` | `bool KickPlayer(int roomId, int requesterId, int targetPlayerId)` | `YamaEngine/Network/RoomSystem.cs` | 635 |
| `LagCompensatorReal` | `LagCompensatorReal` | `LagCompensatorReal(float fixedDt = 1f / 60f, float maxRewindSeconds = 1.0f)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 151 |
| `LastAckSequence` | `ConnectionInfo` | `uint LastAckSequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 267 |
| `LastAckedSequence` | `UDPTransportReal` | `uint LastAckedSequence` | `YamaEngine/Network/NetworkTransportReal.cs` | 169 |
| `LastActivity` | `TCPTransportReal` | `double LastActivity` | `YamaEngine/Network/NetworkTransportReal.cs` | 1034 |
| `LastActivityUtc` | `LobbyRoom` | `DateTime LastActivityUtc` | `YamaEngine/Network/NetworkLobbySystem.cs` | 205 |
| `LastConfirmedTick` | `ClientPredictorReal` | `int LastConfirmedTick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 216 |
| `LastDeliveredSequence` | `SequencedChannel` | `ushort LastDeliveredSequence` | `YamaEngine/Network/NetworkFramingReal.cs` | 996 |
| `LastFullSyncTime` | `NetworkObjectInstance` | `long LastFullSyncTime` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 211 |
| `LastHeartbeatRTT` | `NetworkConnection` | `float LastHeartbeatRTT` | `YamaEngine/Network/NetworkCoreSystem.cs` | 254 |
| `LastHeartbeatSent` | `UDPTransportReal` | `double LastHeartbeatSent` | `YamaEngine/Network/NetworkTransportReal.cs` | 171 |
| `LastHeartbeatTime` | `NetworkConnection` | `DateTime LastHeartbeatTime` | `YamaEngine/Network/NetworkCoreSystem.cs` | 251 |
| `LastHeartbeatUtc` | `LobbyPlayer` | `DateTime LastHeartbeatUtc` | `YamaEngine/Network/NetworkLobbySystem.cs` | 129 |
| `LastReceiveTime` | `ConnectionInfo` | `DateTime LastReceiveTime` | `YamaEngine/Network/NetworkTransportLayer.cs` | 201 |
| `LastReceiveTime` | `UDPTransportReal` | `double LastReceiveTime` | `YamaEngine/Network/NetworkTransportReal.cs` | 170 |
| `LastReceivedSequence` | `UDPTransportReal` | `readonly Dictionary<TransportChannel, uint> LastReceivedSequence = new Dictionary<TransportChannel, uint>()` | `YamaEngine/Network/NetworkTransportReal.cs` | 173 |
| `LastRetransmitTicks` | `FragmentSendInfo` | `long LastRetransmitTicks` | `YamaEngine/Network/NetworkFramingReal.cs` | 1106 |
| `LastRetransmitTicks` | `SentPacketInfo` | `long LastRetransmitTicks` | `YamaEngine/Network/NetworkFramingReal.cs` | 358 |
| `LastSendTime` | `ConnectionInfo` | `DateTime LastSendTime` | `YamaEngine/Network/NetworkTransportLayer.cs` | 204 |
| `LastSendTime` | `PendingPacket` | `long LastSendTime` | `YamaEngine/Network/NetworkTransportLayer.cs` | 296 |
| `LastServerAckTick` | `ClientPrediction` | `int LastServerAckTick` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 303 |
| `LastSyncTime` | `PropertyMetadata` | `long LastSyncTime` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 159 |
| `LastSyncTime` | `ReplicatedProperty` | `DateTime LastSyncTime` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 146 |
| `LastSyncedValue` | `PropertyMetadata` | `object? LastSyncedValue` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 156 |
| `LastSyncedValue` | `ReplicatedPropertyReal` | `T LastSyncedValue` | `YamaEngine/Network/NetworkReplicationReal.cs` | 233 |
| `Latency` | `RoomPlayer` | `float Latency` | `YamaEngine/Network/RoomSystem.cs` | 220 |
| `LatencyMs` | `LobbyPlayer` | `float LatencyMs` | `YamaEngine/Network/NetworkLobbySystem.cs` | 123 |
| `LatencyMs` | `PacketLossSimulator` | `double LatencyMs` | `YamaEngine/Network/NetworkTransportReal.cs` | 1416 |
| `LatencyMs` | `SimulationConfig` | `float LatencyMs` | `YamaEngine/Network/NetworkDebugSystem.cs` | 329 |
| `LatencySamples` | `RPCStats` | `int LatencySamples` | `YamaEngine/Network/NetworkRPCReal.cs` | 696 |
| `LatestTick` | `InputHistoryBuffer` | `int LatestTick` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 157 |
| `LatestTick` | `StateHistoryBuffer` | `int LatestTick` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 244 |
| `LatestTick` | `TickBuffer` | `int LatestTick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 140 |
| `LeaderboardEntry` | `LeaderboardEntry` | `LeaderboardEntry()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 42 |
| `LeaveRoom` | `NetworkLobbySystem` | `LobbyResult LeaveRoom(string playerId)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 531 |
| `LeaveRoom` | `NetworkSessionManager` | `LobbyResult LeaveRoom(int connectionId)` | `YamaEngine/Network/NetworkSessionManager.cs` | 198 |
| `LeaveRoom` | `RoomManager` | `bool LeaveRoom(int playerId, string reason = "Left")` | `YamaEngine/Network/RoomSystem.cs` | 612 |
| `Length` | `NetworkReaderReal` | `int Length` | `YamaEngine/Network/NetworkReaderReal.cs` | 50 |
| `Length` | `NetworkSerializationWriter` | `int Length` | `YamaEngine/Network/NetworkSerializationReal.cs` | 50 |
| `Length` | `NetworkWriter` | `int Length` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 243 |
| `Length` | `NetworkWriterReal` | `int Length` | `YamaEngine/Network/NetworkWriterReal.cs` | 59 |
| `Length` | `TransportReceivedPacket` | `int Length` | `YamaEngine/Network/NetworkCoreSystem.cs` | 418 |
| `LengthBuffer` | `TCPTransportReal` | `byte[] LengthBuffer = new byte[LengthPrefixSize]` | `YamaEngine/Network/NetworkTransportReal.cs` | 1032 |
| `Level` | `LogEntry` | `LogLevel Level` | `YamaEngine/Network/NetworkDebugSystem.cs` | 205 |
| `Load` | `ReplayPlayer` | `bool Load(ReplayStream stream)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 601 |
| `LoadFromBytes` | `ReplayPlayer` | `bool LoadFromBytes(byte[] data)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 612 |
| `LoadState` | `RollbackNetcodeReal` | `void LoadState(int tick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 610 |
| `LobbyEventArgs` | `LobbyEventArgs` | `LobbyEventArgs(LobbyRoom room, LobbyPlayer? player = null)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 306 |
| `LobbyPlayer` | `LobbyPlayer` | `LobbyPlayer(string id, string name, LobbyPlayerRole role = LobbyPlayerRole.Client)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 147 |
| `LobbyRoom` | `LobbyRoom` | `LobbyRoom(string id, string name, string? password, int maxPlayers, string hostId)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 222 |
| `LocalConnection` | `NetworkManager` | `NetworkConnection? LocalConnection` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1735 |
| `LocalEndpoint` | `NetworkTransportLayer` | `IPEndPoint LocalEndpoint` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2232 |
| `LocalPort` | `SteamTransport` | `int LocalPort` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1136 |
| `LocalPort` | `TCPTransport` | `int LocalPort` | `YamaEngine/Network/NetworkCoreSystem.cs` | 566 |
| `LocalPort` | `UDPTransport` | `int LocalPort` | `YamaEngine/Network/NetworkCoreSystem.cs` | 436 |
| `LocalPort` | `WebSocketTransport` | `int LocalPort` | `YamaEngine/Network/NetworkCoreSystem.cs` | 794 |
| `LocalReceiveTime` | `TimedSample` | `long LocalReceiveTime` | `YamaEngine/Network/NetworkInterpolator.cs` | 77 |
| `LocalSequence` | `ConnectionInfo` | `uint LocalSequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 207 |
| `LocalSequence` | `UDPTransportReal` | `uint LocalSequence` | `YamaEngine/Network/NetworkTransportReal.cs` | 167 |
| `Lock` | `Room` | `void Lock()` | `YamaEngine/Network/RoomSystem.cs` | 477 |
| `LogConnectionEvent` | `LogEntry` | `void LogConnectionEvent(string evt, int connId, string detail = "")` | `YamaEngine/Network/NetworkDebugSystem.cs` | 268 |
| `LogEntry` | `LogEntry` | `LogEntry(LogLevel level, string category, string message, int connId = 0)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 210 |
| `LogPropertySync` | `LogEntry` | `void LogPropertySync(string propName, object? oldValue, object? newValue, int networkId)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 261 |
| `LogRPC` | `LogEntry` | `void LogRPC(string methodName, int connId, string direction)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 255 |
| `LookDelta` | `InputState` | `Vector2 LookDelta` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 84 |
| `LossHistory` | `NetworkVisualizer` | `IReadOnlyList<float> LossHistory` | `YamaEngine/Network/NetworkDebugSystem.cs` | 722 |
| `LossRate` | `PacketLossSimulator` | `double LossRate` | `YamaEngine/Network/NetworkTransportReal.cs` | 1413 |
| `MTU` | `FragmentationManager` | `int MTU` | `YamaEngine/Network/NetworkFramingReal.cs` | 1162 |
| `MTU` | `TransportConfig` | `int MTU` | `YamaEngine/Network/NetworkTransportLayer.cs` | 165 |
| `MTU` | `UDPTransportReal` | `int MTU` | `YamaEngine/Network/NetworkTransportReal.cs` | 145 |
| `Magic` | `ReplayHeader` | `const uint Magic = 0x53524C42; // "SRLB" - Yama Replay Binary` | `YamaEngine/Network/NetworkReplaySystem.cs` | 195 |
| `MapName` | `ReplayHeader` | `string MapName` | `YamaEngine/Network/NetworkReplaySystem.cs` | 203 |
| `MapName` | `RoomSettings` | `string MapName` | `YamaEngine/Network/RoomSystem.cs` | 97 |
| `MapPool` | `MatchConfig` | `string MapPool = "default"; public string[] EnabledMaps` | `YamaEngine/Network/NetworkMatchmaking.cs` | 24 |
| `MarkAllDirty` | `NetworkReplicationSystem` | `void MarkAllDirty(uint networkId)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 999 |
| `MarkDirty` | `DeltaPropertyReplicator` | `void MarkDirty(int propertyIndex)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 858 |
| `MarkDirty` | `NetworkReplicationSystem` | `void MarkDirty(uint networkId, int propertyIndex)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 967 |
| `MarkDirty` | `NetworkVarBool` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 578 |
| `MarkDirty` | `NetworkVarFloat` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 481 |
| `MarkDirty` | `NetworkVarInt` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 542 |
| `MarkDirty` | `NetworkVarQuaternion` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 728 |
| `MarkDirty` | `NetworkVarString` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 613 |
| `MarkDirty` | `NetworkVarVector3` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 656 |
| `MarkDirty` | `NetworkVariable` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 397 |
| `MarkDirty` | `ReplicatedProperty` | `void MarkDirty()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 228 |
| `MarkDirty` | `ReplicatedPropertyReal` | `void MarkDirty()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 278 |
| `MaskKey` | `WebSocketTransport` | `byte[]? MaskKey` | `YamaEngine/Network/NetworkCoreSystem.cs` | 817 |
| `MatchConfig` | `MatchConfig` | `MatchConfig()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 25 |
| `MaxBurstBytes` | `BandwidthThrottler` | `double MaxBurstBytes` | `YamaEngine/Network/NetworkTransportReal.cs` | 1480 |
| `MaxBytesPerSecond` | `BandwidthThrottler` | `double MaxBytesPerSecond` | `YamaEngine/Network/NetworkTransportReal.cs` | 1477 |
| `MaxCompensationDelay` | `LagCompensation` | `float MaxCompensationDelay` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 493 |
| `MaxConnections` | `NetworkConfig` | `int MaxConnections` | `YamaEngine/Network/NetworkCoreSystem.cs` | 130 |
| `MaxConnections` | `TransportConfig` | `int MaxConnections` | `YamaEngine/Network/NetworkTransportLayer.cs` | 129 |
| `MaxEntries` | `Leaderboard` | `int MaxEntries = 1000` | `YamaEngine/Network/NetworkMatchmaking.cs` | 153 |
| `MaxExtrapolationTime` | `InterpolationConfig` | `int MaxExtrapolationTime` | `YamaEngine/Network/NetworkInterpolator.cs` | 132 |
| `MaxFragmentPayload` | `FragmentationManager` | `int MaxFragmentPayload` | `YamaEngine/Network/NetworkFramingReal.cs` | 1182 |
| `MaxFragmentSize` | `MessageFragmenter` | `int MaxFragmentSize` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 553 |
| `MaxHealth` | `ObjectState` | `float MaxHealth` | `YamaEngine/Network/NetworkSynchronizer.cs` | 96 |
| `MaxHistorySize` | `NetworkVisualizer` | `int MaxHistorySize` | `YamaEngine/Network/NetworkDebugSystem.cs` | 725 |
| `MaxInterpolationTime` | `InterpolationConfig` | `int MaxInterpolationTime` | `YamaEngine/Network/NetworkInterpolator.cs` | 129 |
| `MaxMessageSize` | `NetworkConfig` | `int MaxMessageSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 161 |
| `MaxPacketSize` | `NetworkConfig` | `int MaxPacketSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 158 |
| `MaxPacketSize` | `SteamTransport` | `int MaxPacketSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1135 |
| `MaxPacketSize` | `TCPTransport` | `int MaxPacketSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 565 |
| `MaxPacketSize` | `TransportConfig` | `int MaxPacketSize` | `YamaEngine/Network/NetworkTransportLayer.cs` | 138 |
| `MaxPacketSize` | `UDPTransport` | `int MaxPacketSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 435 |
| `MaxPacketSize` | `WebSocketTransport` | `int MaxPacketSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 793 |
| `MaxPendingMessages` | `MessageFragmenter` | `int MaxPendingMessages` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 559 |
| `MaxPlayers` | `LobbyRoom` | `int MaxPlayers` | `YamaEngine/Network/NetworkLobbySystem.cs` | 193 |
| `MaxPlayers` | `LobbyRoomInfo` | `int MaxPlayers` | `YamaEngine/Network/NetworkLobbySystem.cs` | 284 |
| `MaxPlayers` | `MatchConfig` | `int MaxPlayers = 10, MinPlayers = 2` | `YamaEngine/Network/NetworkMatchmaking.cs` | 20 |
| `MaxPlayers` | `Room` | `int MaxPlayers` | `YamaEngine/Network/RoomSystem.cs` | 289 |
| `MaxQueueSize` | `SequencedChannel` | `int MaxQueueSize` | `YamaEngine/Network/NetworkFramingReal.cs` | 1002 |
| `MaxQueueSize` | `UnreliableChannel` | `int MaxQueueSize` | `YamaEngine/Network/NetworkFramingReal.cs` | 917 |
| `MaxRTT` | `NetworkStats` | `float MaxRTT` | `YamaEngine/Network/NetworkDebugSystem.cs` | 60 |
| `MaxRTT` | `ReliableChannel` | `float MaxRTT` | `YamaEngine/Network/NetworkFramingReal.cs` | 454 |
| `MaxReconnectAttempts` | `NetworkConfig` | `int MaxReconnectAttempts` | `YamaEngine/Network/NetworkCoreSystem.cs` | 150 |
| `MaxResendCount` | `TransportConfig` | `int MaxResendCount` | `YamaEngine/Network/NetworkTransportLayer.cs` | 150 |
| `MaxRewindSeconds` | `LagCompensatorReal` | `float MaxRewindSeconds` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 134 |
| `MaxRollbackFrames` | `RollbackNetcode` | `int MaxRollbackFrames` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 428 |
| `MaxRounds` | `RoomSettings` | `int MaxRounds` | `YamaEngine/Network/RoomSystem.cs` | 100 |
| `MaxSkill` | `MatchConfig` | `SkillBucket MinSkill, MaxSkill` | `YamaEngine/Network/NetworkMatchmaking.cs` | 22 |
| `MaxTeamSize` | `RoomSettings` | `int MaxTeamSize` | `YamaEngine/Network/RoomSystem.cs` | 109 |
| `MaxUpdateRate` | `ReplicatedAttribute` | `float MaxUpdateRate` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 99 |
| `Message` | `LogEntry` | `string Message` | `YamaEngine/Network/NetworkDebugSystem.cs` | 207 |
| `MessageId` | `FragmentSendInfo` | `ushort MessageId` | `YamaEngine/Network/NetworkFramingReal.cs` | 1091 |
| `MessageId` | `MessageFragmenter` | `ushort MessageId` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 721 |
| `MessageId` | `NetworkMessage` | `int MessageId` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1192 |
| `MessageId` | `ReassemblyBuffer` | `ushort MessageId` | `YamaEngine/Network/NetworkFramingReal.cs` | 1115 |
| `MessageId` | `UDPTransportReal` | `ulong MessageId` | `YamaEngine/Network/NetworkTransportReal.cs` | 190 |
| `MessageType` | `NetworkMessage` | `abstract ushort MessageType` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1195 |
| `Metadata` | `LobbyRoom` | `ConcurrentDictionary<string, string> Metadata` | `YamaEngine/Network/NetworkLobbySystem.cs` | 220 |
| `Metadata` | `NetworkObjectInstance` | `NetworkObjectMetadata Metadata` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 205 |
| `Method` | `InterpolationConfig` | `InterpolationMethod Method` | `YamaEngine/Network/NetworkInterpolator.cs` | 120 |
| `Method` | `RPCMethodEntry` | `required MethodInfo Method` | `YamaEngine/Network/NetworkRPCReal.cs` | 57 |
| `MethodId` | `RPCDispatcherReal` | `uint MethodId` | `YamaEngine/Network/NetworkRPCReal.cs` | 292 |
| `MethodId` | `RPCMethodEntry` | `uint MethodId` | `YamaEngine/Network/NetworkRPCReal.cs` | 51 |
| `MethodId` | `RpcCall` | `uint MethodId` | `YamaEngine/Network/RPCSystem.cs` | 467 |
| `MethodId` | `RpcMethodInfo` | `uint MethodId` | `YamaEngine/Network/RPCSystem.cs` | 132 |
| `MethodInfo` | `RpcMethodInfo` | `MethodInfo MethodInfo` | `YamaEngine/Network/RPCSystem.cs` | 144 |
| `MethodName` | `RPCMethodEntry` | `required string MethodName` | `YamaEngine/Network/NetworkRPCReal.cs` | 54 |
| `MethodName` | `RpcMethodInfo` | `string MethodName` | `YamaEngine/Network/RPCSystem.cs` | 138 |
| `MinChangeThreshold` | `ReplicatedAttribute` | `float MinChangeThreshold` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 85 |
| `MinChangeThreshold` | `ReplicatedPropertyReal` | `float MinChangeThreshold` | `YamaEngine/Network/NetworkReplicationReal.cs` | 246 |
| `MinRTT` | `NetworkStats` | `float MinRTT` | `YamaEngine/Network/NetworkDebugSystem.cs` | 58 |
| `MinRTT` | `ReliableChannel` | `float MinRTT` | `YamaEngine/Network/NetworkFramingReal.cs` | 451 |
| `MinSyncInterval` | `ReplicatedAttribute` | `float MinSyncInterval` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 106 |
| `MinSyncInterval` | `ReplicatedProperty` | `float MinSyncInterval` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 158 |
| `Mispredictions` | `RollbackNetcodeReal` | `int Mispredictions` | `YamaEngine/Network/NetworkPredictionReal.cs` | 522 |
| `Miss` | `HitResult` | `static HitResult Miss` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 85 |
| `Mode` | `MatchConfig` | `GameMode Mode = GameMode.TeamDeathmatch` | `YamaEngine/Network/NetworkMatchmaking.cs` | 19 |
| `Mode` | `NetworkPropertyAttribute` | `ReplicationMode Mode` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 52 |
| `Mode` | `ReplicatedAttribute` | `ReplicationMode Mode` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 67 |
| `Mode` | `ReplicatedProperty` | `ReplicationMode Mode` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 128 |
| `Mode` | `SmoothingMode` | `SmoothingMode Mode` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 559 |
| `MoveDirection` | `InputState` | `Vector2 MoveDirection` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 81 |
| `Name` | `LobbyPlayer` | `string Name` | `YamaEngine/Network/NetworkLobbySystem.cs` | 114 |
| `Name` | `LobbyRoom` | `string Name` | `YamaEngine/Network/NetworkLobbySystem.cs` | 187 |
| `Name` | `LobbyRoomInfo` | `string Name` | `YamaEngine/Network/NetworkLobbySystem.cs` | 282 |
| `Name` | `NetworkObject` | `string Name` | `YamaEngine/Network/NetworkObjectSystem.cs` | 84 |
| `Name` | `ReplayCheckpoint` | `string Name` | `YamaEngine/Network/NetworkReplaySystem.cs` | 152 |
| `Name` | `ReplicatedProperty` | `string Name` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 122 |
| `Name` | `Room` | `string Name` | `YamaEngine/Network/RoomSystem.cs` | 283 |
| `NetworkConnection` | `NetworkConnection` | `NetworkConnection(IPEndPoint remoteEndPoint)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 285 |
| `NetworkConnection` | `NetworkConnection` | `NetworkConnection()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 292 |
| `NetworkDeserialize` | `NetworkObjectBase` | `virtual void NetworkDeserialize(NetworkReader reader)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 140 |
| `NetworkDestroy` | `NetworkObject` | `void NetworkDestroy(float delay = 0f)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 306 |
| `NetworkDriver` | `NetworkDriver` | `NetworkDriver(NetworkConfig config)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1341 |
| `NetworkFrame` | `NetworkFrame` | `NetworkFrame()` | `YamaEngine/Network/NetworkFramingReal.cs` | 150 |
| `NetworkFrame` | `NetworkFrame` | `NetworkFrame(NetworkFrameType frameType, ChannelId channel, byte[] payload)` | `YamaEngine/Network/NetworkFramingReal.cs` | 156 |
| `NetworkId` | `NetworkObject` | `int NetworkId` | `YamaEngine/Network/NetworkObjectSystem.cs` | 81 |
| `NetworkId` | `NetworkObjectBase` | `uint NetworkId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 130 |
| `NetworkId` | `ObjectSnapshot` | `int NetworkId` | `YamaEngine/Network/NetworkReplaySystem.cs` | 83 |
| `NetworkId` | `PropertyUpdate` | `uint NetworkId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1946 |
| `NetworkId` | `ReplayEvent` | `int NetworkId` | `YamaEngine/Network/NetworkReplaySystem.cs` | 124 |
| `NetworkLobbySystem` | `NetworkLobbySystem` | `NetworkLobbySystem(` | `YamaEngine/Network/NetworkLobbySystem.cs` | 411 |
| `NetworkObject` | `NetworkObject` | `NetworkObject()` | `YamaEngine/Network/NetworkObjectSystem.cs` | 177 |
| `NetworkObject` | `NetworkObject` | `NetworkObject(int networkId)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 182 |
| `NetworkObject` | `NetworkObjectManager` | `List<T> FindByType<T>() where T : NetworkObject` | `YamaEngine/Network/NetworkObjectSystem.cs` | 530 |
| `NetworkObjectReplicator` | `NetworkObjectReplicator` | `NetworkObjectReplicator(UDPTransportReal? transport = null)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 795 |
| `NetworkReader` | `NetworkReader` | `NetworkReader(byte[] data, int offset = 0, int length = -1)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 430 |
| `NetworkReaderReal` | `NetworkReaderReal` | `NetworkReaderReal(byte[] buffer, int offset = 0, int length = -1)` | `YamaEngine/Network/NetworkReaderReal.cs` | 64 |
| `NetworkReaderReal` | `NetworkReaderReal` | `NetworkReaderReal(ReadOnlySpan<byte> data)` | `YamaEngine/Network/NetworkReaderReal.cs` | 72 |
| `NetworkReplicationSystem` | `NetworkReplicationSystem` | `NetworkReplicationSystem(NetworkTransportLayer transport)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 677 |
| `NetworkSerializationWriter` | `NetworkSerializationWriter` | `NetworkSerializationWriter(int capacity = DefaultInitialCapacity)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 74 |
| `NetworkSerializationWriter` | `NetworkSerializationWriter` | `NetworkSerializationWriter(byte[] buffer, int offset = 0)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 84 |
| `NetworkSerialize` | `NetworkObjectBase` | `virtual void NetworkSerialize(NetworkWriter writer)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 139 |
| `NetworkSessionManager` | `NetworkSessionManager` | `NetworkSessionManager(NetworkTransportLayer? transport = null,` | `YamaEngine/Network/NetworkSessionManager.cs` | 86 |
| `NetworkSynchronizer` | `NetworkSynchronizer` | `NetworkSynchronizer(NetworkTransportLayer transport)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 259 |
| `NetworkTick` | `NetworkTick` | `NetworkTick(int tickNumber, float timestamp, float deltaTime)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 45 |
| `NetworkToHost` | `NetworkByteOrder` | `static short NetworkToHost(short value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 761 |
| `NetworkToHost` | `NetworkByteOrder` | `static ushort NetworkToHost(ushort value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 775 |
| `NetworkToHost` | `NetworkByteOrder` | `static int NetworkToHost(int value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 789 |
| `NetworkToHost` | `NetworkByteOrder` | `static long NetworkToHost(long value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 803 |
| `NetworkTransportLayer` | `NetworkTransportLayer` | `NetworkTransportLayer(TransportConfig? config = null)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 445 |
| `NetworkVarBool` | `NetworkVarBool` | `NetworkVarBool(bool defaultValue = false)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 577 |
| `NetworkVarFloat` | `NetworkVarFloat` | `NetworkVarFloat(float defaultValue = 0f, int precisionBits = 0)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 474 |
| `NetworkVarInt` | `NetworkVarInt` | `NetworkVarInt(int defaultValue = 0)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 541 |
| `NetworkVarQuaternion` | `NetworkVarQuaternion` | `NetworkVarQuaternion(Quaternion defaultValue = default, bool useSmallestThree = true)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 721 |
| `NetworkVarVector3` | `NetworkVarVector3` | `NetworkVarVector3(Vector3 defaultValue = default, int precisionBits = 0)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 649 |
| `NetworkVariable` | `NetworkVariable` | `NetworkVariable() : this(default!)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 381 |
| `NetworkVariable` | `NetworkVariable` | `NetworkVariable(T defaultValue)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 383 |
| `NetworkVariable` | `NetworkVariable` | `NetworkVariable(T defaultValue, float syncInterval) : this(defaultValue)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 391 |
| `NetworkWriter` | `NetworkWriter` | `NetworkWriter(int initialCapacity = 1024)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 235 |
| `NetworkWriterReal` | `NetworkWriterReal` | `NetworkWriterReal(int capacity = DefaultInitialCapacity)` | `YamaEngine/Network/NetworkWriterReal.cs` | 79 |
| `NetworkWriterReal` | `NetworkWriterReal` | `NetworkWriterReal(byte[] buffer, int offset = 0)` | `YamaEngine/Network/NetworkWriterReal.cs` | 89 |
| `Never` | `ReplicationConditions` | `static ReplicationConditionPredicate Never` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 313 |
| `NewestTick` | `TickBuffer` | `int NewestTick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 53 |
| `NumericTransform` | `NumericTransform` | `NumericTransform(Vector3 pos, Quaternion rot, Vector3 scale)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1452 |
| `Object` | `NetworkObjectInstance` | `INetworkObject Object` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 202 |
| `Object` | `ReplicationEntry` | `object? Object` | `YamaEngine/Network/NetworkReplicationReal.cs` | 602 |
| `ObjectCount` | `NetworkObjectManager` | `int ObjectCount` | `YamaEngine/Network/NetworkObjectSystem.cs` | 438 |
| `ObjectCount` | `ReplicationGraphReal` | `int ObjectCount` | `YamaEngine/Network/ReplicationGraphReal.cs` | 84 |
| `ObjectId` | `ObjectInterpolator` | `uint ObjectId` | `YamaEngine/Network/NetworkInterpolator.cs` | 218 |
| `ObjectId` | `ObjectState` | `uint ObjectId` | `YamaEngine/Network/NetworkSynchronizer.cs` | 72 |
| `ObjectId` | `ReplicationEntry` | `ulong ObjectId` | `YamaEngine/Network/NetworkReplicationReal.cs` | 601 |
| `ObjectId` | `ReplicationInterestObject` | `ulong ObjectId` | `YamaEngine/Network/ReplicationGraphReal.cs` | 52 |
| `ObjectInterpolator` | `ObjectInterpolator` | `ObjectInterpolator(uint objectId, InterpolationConfig config = null)` | `YamaEngine/Network/NetworkInterpolator.cs` | 263 |
| `ObjectSnapshot` | `ObjectSnapshot` | `ObjectSnapshot(int networkId, string typeName,` | `YamaEngine/Network/NetworkReplaySystem.cs` | 100 |
| `ObjectSnapshots` | `ReplayFrameData` | `List<ObjectSnapshot> ObjectSnapshots` | `YamaEngine/Network/NetworkReplaySystem.cs` | 43 |
| `OldestTick` | `StateHistoryBuffer` | `int OldestTick` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 247 |
| `OldestTick` | `TickBuffer` | `int OldestTick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 50 |
| `OnChanged` | `NetworkVarBool` | `event Action<bool, bool>? OnChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 575 |
| `OnChanged` | `NetworkVarFloat` | `event Action<float, float>? OnChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 472 |
| `OnChanged` | `NetworkVarInt` | `event Action<int, int>? OnChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 539 |
| `OnChanged` | `NetworkVarQuaternion` | `event Action<Quaternion, Quaternion>? OnChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 719 |
| `OnChanged` | `NetworkVarString` | `event Action<string, string>? OnChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 611 |
| `OnChanged` | `NetworkVarVector3` | `event Action<Vector3, Vector3>? OnChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 647 |
| `OnChatMessage` | `Room` | `event Action<Room, ChatMessage>? OnChatMessage` | `YamaEngine/Network/RoomSystem.cs` | 335 |
| `OnClientConnected` | `NetworkManager` | `event Action<NetworkConnection>? OnClientConnected` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1509 |
| `OnClientDisconnected` | `NetworkManager` | `event Action<NetworkConnection>? OnClientDisconnected` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1511 |
| `OnClientOwnershipGained` | `NetworkObject` | `event Action<NetworkObject>? OnClientOwnershipGained` | `YamaEngine/Network/NetworkObjectSystem.cs` | 170 |
| `OnClientOwnershipLost` | `NetworkObject` | `event Action<NetworkObject>? OnClientOwnershipLost` | `YamaEngine/Network/NetworkObjectSystem.cs` | 173 |
| `OnClientTimeout` | `NetworkManager` | `event Action<NetworkConnection>? OnClientTimeout` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1513 |
| `OnCommandExecuted` | `NetworkConsole` | `event Action<string, string>? OnCommandExecuted` | `YamaEngine/Network/NetworkDebugSystem.cs` | 480 |
| `OnComplete` | `RpcCall` | `Action<bool>? OnComplete` | `YamaEngine/Network/RPCSystem.cs` | 491 |
| `OnConnect` | `TCPTransportReal` | `void OnConnect(Action<IPEndPoint> callback)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1369 |
| `OnConnect` | `UDPTransportReal` | `void OnConnect(Action<IPEndPoint> callback)` | `YamaEngine/Network/NetworkTransportReal.cs` | 259 |
| `OnConnected` | `NetworkTransportLayer` | `event EventHandler<ConnectionEventArgs>? OnConnected` | `YamaEngine/Network/NetworkTransportLayer.cs` | 428 |
| `OnConnectedToServer` | `NetworkManager` | `event Action? OnConnectedToServer` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1519 |
| `OnConnectionTimedOut` | `NetworkTransportLayer` | `event EventHandler<ConnectionEventArgs>? OnConnectionTimedOut` | `YamaEngine/Network/NetworkTransportLayer.cs` | 437 |
| `OnCorrection` | `ClientPrediction` | `event Action<int, Vector3, Vector3, Vector3>? OnCorrection` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 309 |
| `OnDestroyed` | `NetworkObject` | `event Action<NetworkObject, DestroyReason>? OnDestroyed` | `YamaEngine/Network/NetworkObjectSystem.cs` | 158 |
| `OnDestroyed` | `NetworkSpawner` | `event Action<NetworkObject, DestroyReason>? OnDestroyed` | `YamaEngine/Network/NetworkObjectSystem.cs` | 656 |
| `OnDisconnect` | `TCPTransportReal` | `void OnDisconnect(Action<IPEndPoint> callback)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1370 |
| `OnDisconnect` | `UDPTransportReal` | `void OnDisconnect(Action<IPEndPoint> callback)` | `YamaEngine/Network/NetworkTransportReal.cs` | 262 |
| `OnDisconnected` | `NetworkTransportLayer` | `event EventHandler<ConnectionEventArgs>? OnDisconnected` | `YamaEngine/Network/NetworkTransportLayer.cs` | 431 |
| `OnDisconnectedFromServer` | `NetworkManager` | `event Action? OnDisconnectedFromServer` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1521 |
| `OnFramePlayed` | `ReplayPlayer` | `event Action<ReplayFrameData>? OnFramePlayed` | `YamaEngine/Network/NetworkReplaySystem.cs` | 594 |
| `OnGameEnded` | `NetworkSessionManager` | `event Action<string>? OnGameEnded` | `YamaEngine/Network/NetworkSessionManager.cs` | 75 |
| `OnGameStarted` | `NetworkSessionManager` | `event Action<string>? OnGameStarted` | `YamaEngine/Network/NetworkSessionManager.cs` | 72 |
| `OnGameStarted` | `Room` | `event Action<Room>? OnGameStarted` | `YamaEngine/Network/RoomSystem.cs` | 331 |
| `OnMessageReceived` | `NetworkManager` | `event Action<NetworkConnection, byte[], int>? OnMessageReceived` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1523 |
| `OnNetworkDespawn` | `NetworkObjectBase` | `virtual void OnNetworkDespawn()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 137 |
| `OnNetworkSpawn` | `NetworkObjectBase` | `virtual void OnNetworkSpawn()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 136 |
| `OnObjectDespawned` | `NetworkReplicationSystem` | `event Action<INetworkObject>? OnObjectDespawned` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 670 |
| `OnObjectRegistered` | `NetworkObjectManager` | `event Action<NetworkObject>? OnObjectRegistered` | `YamaEngine/Network/NetworkObjectSystem.cs` | 445 |
| `OnObjectSpawned` | `NetworkReplicationSystem` | `event Action<INetworkObject>? OnObjectSpawned` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 667 |
| `OnObjectUnregistered` | `NetworkObjectManager` | `event Action<NetworkObject>? OnObjectUnregistered` | `YamaEngine/Network/NetworkObjectSystem.cs` | 447 |
| `OnOwnershipChanged` | `NetworkObject` | `event Action<NetworkObject, int, int>? OnOwnershipChanged` | `YamaEngine/Network/NetworkObjectSystem.cs` | 161 |
| `OnPacketReceived` | `NetworkDriver` | `event Action<TransportReceivedPacket>? OnPacketReceived` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1339 |
| `OnPacketReceived` | `NetworkTransportLayer` | `event EventHandler<PacketReceivedEventArgs>? OnPacketReceived` | `YamaEngine/Network/NetworkTransportLayer.cs` | 434 |
| `OnPlaybackComplete` | `ReplayPlayer` | `event Action? OnPlaybackComplete` | `YamaEngine/Network/NetworkReplaySystem.cs` | 595 |
| `OnPlaybackStarted` | `ReplayPlayer` | `event Action? OnPlaybackStarted` | `YamaEngine/Network/NetworkReplaySystem.cs` | 596 |
| `OnPlayerJoined` | `Room` | `event Action<Room, RoomPlayer>? OnPlayerJoined` | `YamaEngine/Network/RoomSystem.cs` | 325 |
| `OnPlayerJoinedRoom` | `RoomManager` | `event Action<Room, RoomPlayer>? OnPlayerJoinedRoom` | `YamaEngine/Network/RoomSystem.cs` | 556 |
| `OnPlayerJoinedSession` | `NetworkSessionManager` | `event Action<int, string>? OnPlayerJoinedSession` | `YamaEngine/Network/NetworkSessionManager.cs` | 66 |
| `OnPlayerLeft` | `Room` | `event Action<Room, RoomPlayer>? OnPlayerLeft` | `YamaEngine/Network/RoomSystem.cs` | 327 |
| `OnPlayerLeftRoom` | `RoomManager` | `event Action<Room, RoomPlayer>? OnPlayerLeftRoom` | `YamaEngine/Network/RoomSystem.cs` | 557 |
| `OnPlayerLeftSession` | `NetworkSessionManager` | `event Action<int, string>? OnPlayerLeftSession` | `YamaEngine/Network/NetworkSessionManager.cs` | 69 |
| `OnPlayerReadyChanged` | `Room` | `event Action<Room, RoomPlayer>? OnPlayerReadyChanged` | `YamaEngine/Network/RoomSystem.cs` | 333 |
| `OnPropertyChanged` | `NetworkReplicationSystem` | `event Action<uint, int, object?>? OnPropertyChanged` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 673 |
| `OnRecordingStarted` | `ReplayRecorder` | `event Action? OnRecordingStarted` | `YamaEngine/Network/NetworkReplaySystem.cs` | 478 |
| `OnRecordingStopped` | `ReplayRecorder` | `event Action<ReplayStream>? OnRecordingStopped` | `YamaEngine/Network/NetworkReplaySystem.cs` | 479 |
| `OnRemoteInput` | `RollbackNetcodeReal` | `bool OnRemoteInput(int tick, TInput remoteInput, int playerId)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 720 |
| `OnRoleChanged` | `NetworkObject` | `event Action<NetworkObject, NetworkRole, NetworkRole>? OnRoleChanged` | `YamaEngine/Network/NetworkObjectSystem.cs` | 164 |
| `OnRollback` | `RollbackNetcode` | `event Action<int, int>? OnRollback` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 431 |
| `OnRoomCreated` | `RoomManager` | `event Action<Room>? OnRoomCreated` | `YamaEngine/Network/RoomSystem.cs` | 554 |
| `OnRoomDestroyed` | `RoomManager` | `event Action<Room>? OnRoomDestroyed` | `YamaEngine/Network/RoomSystem.cs` | 555 |
| `OnRpcError` | `RpcDispatcher` | `event Action<string, string, Exception>? OnRpcError` | `YamaEngine/Network/RPCSystem.cs` | 674 |
| `OnRpcInvoked` | `RpcDispatcher` | `event Action<string, RpcMethodInfo, object?[]>? OnRpcInvoked` | `YamaEngine/Network/RPCSystem.cs` | 672 |
| `OnRpcReceived` | `RpcDispatcher` | `event Action<string, uint, int>? OnRpcReceived` | `YamaEngine/Network/RPCSystem.cs` | 673 |
| `OnServerSet` | `NetworkVariable` | `event Action<T>? OnServerSet` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 376 |
| `OnServerStarted` | `NetworkManager` | `event Action? OnServerStarted` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1515 |
| `OnServerState` | `ClientPredictorReal` | `bool OnServerState(int tick, TState serverState)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 323 |
| `OnServerStateReceived` | `ClientPrediction` | `void OnServerStateReceived(int serverTick, Vector3 serverPosition,` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 327 |
| `OnServerStopped` | `NetworkManager` | `event Action? OnServerStopped` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1517 |
| `OnSettingsChanged` | `Room` | `event Action<Room>? OnSettingsChanged` | `YamaEngine/Network/RoomSystem.cs` | 329 |
| `OnSnapshotRestored` | `NetworkSynchronizer` | `event Action<SyncStateSnapshot> OnSnapshotRestored` | `YamaEngine/Network/NetworkSynchronizer.cs` | 255 |
| `OnSnapshotSaved` | `NetworkSynchronizer` | `event Action<SyncStateSnapshot> OnSnapshotSaved` | `YamaEngine/Network/NetworkSynchronizer.cs` | 252 |
| `OnSpawned` | `NetworkObject` | `event Action<NetworkObject>? OnSpawned` | `YamaEngine/Network/NetworkObjectSystem.cs` | 155 |
| `OnSpawned` | `NetworkSpawner` | `event Action<NetworkObject>? OnSpawned` | `YamaEngine/Network/NetworkObjectSystem.cs` | 654 |
| `OnStateChanged` | `NetworkConnection` | `event Action<NetworkConnection, ConnectionState, ConnectionState>? OnStateChanged` | `YamaEngine/Network/NetworkCoreSystem.cs` | 366 |
| `OnStateChanged` | `NetworkObject` | `event Action<NetworkObject>? OnStateChanged` | `YamaEngine/Network/NetworkObjectSystem.cs` | 167 |
| `OnStateUpdated` | `NetworkSynchronizer` | `event Action<uint, ObjectState> OnStateUpdated` | `YamaEngine/Network/NetworkSynchronizer.cs` | 249 |
| `OnSynced` | `NetworkVariable` | `event Action? OnSynced` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 379 |
| `OnTimeSynced` | `NetworkSimulatedTime` | `event Action<float, float>? OnTimeSynced` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 766 |
| `OnUIUpdated` | `ReplayViewer` | `event Action? OnUIUpdated` | `YamaEngine/Network/NetworkReplaySystem.cs` | 747 |
| `OnValueChanged` | `NetworkVariable` | `event Action<T, T>? OnValueChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 373 |
| `OnValueChanged` | `ReplicatedProperty` | `event Action<object?, object?>? OnValueChanged` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 167 |
| `OneWayLatency` | `NetworkSimulatedTime` | `float OneWayLatency` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 754 |
| `OnlinePlayerCount` | `NetworkSessionManager` | `int OnlinePlayerCount` | `YamaEngine/Network/NetworkSessionManager.cs` | 61 |
| `OnlyOwnerChange` | `ReplicatedAttribute` | `bool OnlyOwnerChange` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 109 |
| `OwnerConnectionId` | `NetworkObject` | `int OwnerConnectionId` | `YamaEngine/Network/NetworkObjectSystem.cs` | 102 |
| `OwnerConnectionId` | `NetworkObjectBase` | `int OwnerConnectionId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 133 |
| `Packet` | `PacketReceivedEventArgs` | `NetworkPacket Packet` | `YamaEngine/Network/NetworkTransportLayer.cs` | 327 |
| `PacketLoss` | `ConnectionInfo` | `float PacketLoss` | `YamaEngine/Network/NetworkTransportLayer.cs` | 228 |
| `PacketLoss` | `NetworkConnection` | `float PacketLoss` | `YamaEngine/Network/NetworkCoreSystem.cs` | 229 |
| `PacketLossRate` | `NetworkStats` | `float PacketLossRate` | `YamaEngine/Network/NetworkDebugSystem.cs` | 71 |
| `PacketLossRate` | `SimulationConfig` | `float PacketLossRate` | `YamaEngine/Network/NetworkDebugSystem.cs` | 335 |
| `PacketsLost` | `ConnectionInfo` | `long PacketsLost` | `YamaEngine/Network/NetworkTransportLayer.cs` | 243 |
| `PacketsLostReceived` | `NetworkStats` | `long PacketsLostReceived` | `YamaEngine/Network/NetworkDebugSystem.cs` | 69 |
| `PacketsLostSent` | `NetworkStats` | `long PacketsLostSent` | `YamaEngine/Network/NetworkDebugSystem.cs` | 67 |
| `PacketsReceived` | `ConnectionInfo` | `long PacketsReceived` | `YamaEngine/Network/NetworkTransportLayer.cs` | 240 |
| `PacketsReceived` | `NetworkConnection` | `long PacketsReceived` | `YamaEngine/Network/NetworkCoreSystem.cs` | 266 |
| `PacketsReceived` | `NetworkStats` | `long PacketsReceived` | `YamaEngine/Network/NetworkDebugSystem.cs` | 45 |
| `PacketsSent` | `ConnectionInfo` | `long PacketsSent` | `YamaEngine/Network/NetworkTransportLayer.cs` | 237 |
| `PacketsSent` | `NetworkConnection` | `long PacketsSent` | `YamaEngine/Network/NetworkCoreSystem.cs` | 263 |
| `PacketsSent` | `NetworkStats` | `long PacketsSent` | `YamaEngine/Network/NetworkDebugSystem.cs` | 43 |
| `PadToByte` | `BitReader` | `void PadToByte()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1241 |
| `PadToByte` | `BitUnpacker` | `void PadToByte()` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 259 |
| `PadToByte` | `BitWriter` | `void PadToByte()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1083 |
| `ParameterData` | `RpcCall` | `byte[] ParameterData` | `YamaEngine/Network/RPCSystem.cs` | 470 |
| `ParameterDataLength` | `RpcCall` | `int ParameterDataLength` | `YamaEngine/Network/RPCSystem.cs` | 473 |
| `ParameterTypes` | `RPCMethodEntry` | `required Type[] ParameterTypes` | `YamaEngine/Network/NetworkRPCReal.cs` | 60 |
| `ParameterTypes` | `RpcMethodInfo` | `Type[] ParameterTypes` | `YamaEngine/Network/RPCSystem.cs` | 147 |
| `Password` | `LobbyRoom` | `string? Password` | `YamaEngine/Network/NetworkLobbySystem.cs` | 190 |
| `Password` | `Room` | `string Password` | `YamaEngine/Network/RoomSystem.cs` | 286 |
| `Pause` | `ReplayPlayer` | `void Pause()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 632 |
| `PauseGame` | `Room` | `void PauseGame()` | `YamaEngine/Network/RoomSystem.cs` | 501 |
| `Payload` | `NetworkFrame` | `byte[] Payload` | `YamaEngine/Network/NetworkFramingReal.cs` | 145 |
| `Payload` | `NetworkPacket` | `byte[] Payload` | `YamaEngine/Network/NetworkTransportLayer.cs` | 61 |
| `PayloadSize` | `NetworkFrameHeader` | `int PayloadSize` | `YamaEngine/Network/NetworkFramingReal.cs` | 100 |
| `PeekByte` | `NetworkReaderReal` | `byte PeekByte()` | `YamaEngine/Network/NetworkReaderReal.cs` | 93 |
| `PendingAcks` | `ConnectionInfo` | `Queue<uint> PendingAcks` | `YamaEngine/Network/NetworkTransportLayer.cs` | 246 |
| `PendingCount` | `MessageFragmenter` | `int PendingCount` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 717 |
| `PendingCount` | `SequencedChannel` | `int PendingCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 999 |
| `PendingCount` | `UnreliableChannel` | `int PendingCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 914 |
| `PendingInputCount` | `ClientPredictorReal` | `int PendingInputCount` | `YamaEngine/Network/NetworkPredictionReal.cs` | 219 |
| `PendingPacketCount` | `ReliableChannel` | `int PendingPacketCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 466 |
| `PendingReassemblyCount` | `FragmentationManager` | `int PendingReassemblyCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 1176 |
| `PendingRequestCount` | `RPCStats` | `int PendingRequestCount` | `YamaEngine/Network/NetworkRPCReal.cs` | 794 |
| `PendingSendCount` | `NetworkTransportLayer` | `int PendingSendCount` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2147 |
| `Perfect` | `SimulationConfig` | `static readonly SimulationConfig Perfect = new SimulationConfig` | `YamaEngine/Network/NetworkDebugSystem.cs` | 356 |
| `Play` | `ReplayPlayer` | `void Play()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 623 |
| `PlaybackSpeed` | `ReplayPlayer` | `float PlaybackSpeed` | `YamaEngine/Network/NetworkReplaySystem.cs` | 578 |
| `Player` | `LobbyEventArgs` | `LobbyPlayer? Player` | `YamaEngine/Network/NetworkLobbySystem.cs` | 301 |
| `Player` | `PlayerLeftEventArgs` | `LobbyPlayer Player` | `YamaEngine/Network/NetworkLobbySystem.cs` | 331 |
| `Player` | `ReplayViewer` | `ReplayPlayer Player` | `YamaEngine/Network/NetworkReplaySystem.cs` | 728 |
| `PlayerCount` | `LobbyRoom` | `int PlayerCount` | `YamaEngine/Network/NetworkLobbySystem.cs` | 208 |
| `PlayerCount` | `LobbyRoomInfo` | `int PlayerCount` | `YamaEngine/Network/NetworkLobbySystem.cs` | 285 |
| `PlayerCount` | `NetworkLobbySystem` | `int PlayerCount` | `YamaEngine/Network/NetworkLobbySystem.cs` | 377 |
| `PlayerCount` | `ReplayHeader` | `int PlayerCount` | `YamaEngine/Network/NetworkReplaySystem.cs` | 215 |
| `PlayerId` | `RoomPlayer` | `int PlayerId` | `YamaEngine/Network/RoomSystem.cs` | 190 |
| `PlayerJoined` | `NetworkLobbySystem` | `event EventHandler<LobbyEventArgs>? PlayerJoined` | `YamaEngine/Network/NetworkLobbySystem.cs` | 393 |
| `PlayerLeft` | `NetworkLobbySystem` | `event EventHandler<PlayerLeftEventArgs>? PlayerLeft` | `YamaEngine/Network/NetworkLobbySystem.cs` | 396 |
| `PlayerLeftEventArgs` | `PlayerLeftEventArgs` | `PlayerLeftEventArgs(LobbyRoom room, LobbyPlayer player, LeaveReason reason)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 335 |
| `PlayerMatchData` | `PlayerMatchData` | `PlayerMatchData()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 14 |
| `PlayerName` | `NetworkConnection` | `string PlayerName` | `YamaEngine/Network/NetworkCoreSystem.cs` | 272 |
| `PlayerSnapshot` | `PlayerSnapshot` | `PlayerSnapshot(Vector3 position, Quaternion rotation, Vector3 velocity, float radius = 0.5f)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 45 |
| `Players` | `LobbyRoom` | `IReadOnlyCollection<LobbyPlayer> Players` | `YamaEngine/Network/NetworkLobbySystem.cs` | 217 |
| `Players` | `MatchResult` | `string ConnectionToken; public PlayerMatchData[] Players` | `YamaEngine/Network/NetworkMatchmaking.cs` | 31 |
| `PollReceive` | `NetworkDriver` | `void PollReceive()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1396 |
| `Poor3G` | `SimulationConfig` | `static readonly SimulationConfig Poor3G = new SimulationConfig` | `YamaEngine/Network/NetworkDebugSystem.cs` | 362 |
| `Port` | `NetworkConfig` | `int Port` | `YamaEngine/Network/NetworkCoreSystem.cs` | 133 |
| `Port` | `TransportConfig` | `int Port` | `YamaEngine/Network/NetworkTransportLayer.cs` | 126 |
| `Position` | `InterpolationBuffer` | `Vector3 Position` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 674 |
| `Position` | `InterpolationResult` | `System.Numerics.Vector3 Position` | `YamaEngine/Network/NetworkInterpolator.cs` | 191 |
| `Position` | `NetworkObject` | `Vector3 Position` | `YamaEngine/Network/NetworkObjectSystem.cs` | 110 |
| `Position` | `NetworkObjectInstance` | `System.Numerics.Vector3 Position` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 217 |
| `Position` | `NetworkReader` | `int Position` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 437 |
| `Position` | `NetworkReaderReal` | `int Position` | `YamaEngine/Network/NetworkReaderReal.cs` | 47 |
| `Position` | `NetworkSerializationWriter` | `int Position` | `YamaEngine/Network/NetworkSerializationReal.cs` | 47 |
| `Position` | `NetworkWriter` | `int Position` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 242 |
| `Position` | `NetworkWriterReal` | `int Position` | `YamaEngine/Network/NetworkWriterReal.cs` | 56 |
| `Position` | `NumericTransform` | `Vector3 Position` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1448 |
| `Position` | `ObjectSnapshot` | `Vector3 Position` | `YamaEngine/Network/NetworkReplaySystem.cs` | 89 |
| `Position` | `ObjectState` | `System.Numerics.Vector3 Position` | `YamaEngine/Network/NetworkSynchronizer.cs` | 81 |
| `Position` | `PlayerSnapshot` | `Vector3 Position` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 38 |
| `Position` | `ReplicationConnectionView` | `Vector3 Position` | `YamaEngine/Network/ReplicationGraphReal.cs` | 30 |
| `Position` | `ReplicationInterestObject` | `Vector3 Position` | `YamaEngine/Network/ReplicationGraphReal.cs` | 53 |
| `Position` | `StateSnapshot` | `Vector3 Position` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 214 |
| `Position` | `TimedSample` | `System.Numerics.Vector3 Position` | `YamaEngine/Network/NetworkInterpolator.cs` | 80 |
| `PositionCorrected` | `InterpolationResult` | `bool PositionCorrected` | `YamaEngine/Network/NetworkInterpolator.cs` | 209 |
| `PositionCorrectionRate` | `InterpolationConfig` | `float PositionCorrectionRate` | `YamaEngine/Network/NetworkInterpolator.cs` | 147 |
| `PositionCorrectionThreshold` | `InterpolationConfig` | `float PositionCorrectionThreshold` | `YamaEngine/Network/NetworkInterpolator.cs` | 144 |
| `Predict` | `ClientPredictorReal` | `TState Predict(int tick, float dt, TState currentState)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 278 |
| `PredictedPosition` | `ClientPrediction` | `Vector3 PredictedPosition` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 291 |
| `PredictedRotation` | `ClientPrediction` | `Vector3 PredictedRotation` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 294 |
| `PredictionCount` | `ClientPredictorReal` | `int PredictionCount` | `YamaEngine/Network/NetworkPredictionReal.cs` | 204 |
| `PreviousOwnerConnectionId` | `NetworkObject` | `int PreviousOwnerConnectionId` | `YamaEngine/Network/NetworkObjectSystem.cs` | 105 |
| `PreviousPosition` | `NetworkObject` | `Vector3 PreviousPosition` | `YamaEngine/Network/NetworkObjectSystem.cs` | 119 |
| `PreviousRotation` | `NetworkObject` | `Quaternion PreviousRotation` | `YamaEngine/Network/NetworkObjectSystem.cs` | 122 |
| `PreviousValue` | `NetworkVarFloat` | `float PreviousValue` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 471 |
| `PreviousValue` | `NetworkVariable` | `T PreviousValue` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 353 |
| `PreviousValue` | `ReplicatedProperty` | `object? PreviousValue` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 137 |
| `Priority` | `NetworkMessage` | `MessagePriority Priority` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1198 |
| `Priority` | `NetworkPacket` | `PacketPriority Priority` | `YamaEngine/Network/NetworkTransportLayer.cs` | 57 |
| `Priority` | `NetworkPropertyAttribute` | `ReplicationPriority Priority` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 55 |
| `Priority` | `PendingPacket` | `PacketPriority Priority` | `YamaEngine/Network/NetworkTransportLayer.cs` | 305 |
| `Priority` | `ReplicatedAttribute` | `ReplicationPriority Priority` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 70 |
| `Priority` | `ReplicatedProperty` | `ReplicationPriority Priority` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 131 |
| `ProcessAcks` | `UDPTransportReal` | `void ProcessAcks()` | `YamaEngine/Network/NetworkTransportReal.cs` | 749 |
| `ProcessFragment` | `FragmentationManager` | `byte[]? ProcessFragment(NetworkFrame frame, long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1245 |
| `ProcessFragment` | `MessageFragmenter` | `byte[]? ProcessFragment(byte[] packet, int length)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 628 |
| `ProcessFragmentAck` | `FragmentationManager` | `List<NetworkFrame> ProcessFragmentAck(NetworkFrame frame, long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1364 |
| `ProcessHitRequest` | `LagCompensatorReal` | `HitResult ProcessHitRequest(` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 329 |
| `ProcessIncomingAck` | `UDPTransportReal` | `void ProcessIncomingAck(IPEndPoint remote, uint sequence)` | `YamaEngine/Network/NetworkTransportReal.cs` | 674 |
| `ProcessInput` | `ServerReconciliation` | `void ProcessInput(int connectionId, InputState input)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 398 |
| `ProcessPending` | `LogEntry` | `void ProcessPending()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 302 |
| `ProcessReceivedFrame` | `ReliableChannel` | `List<byte[]> ProcessReceivedFrame(NetworkFrame frame, long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 538 |
| `ProcessReceivedFrame` | `SequencedChannel` | `byte[]? ProcessReceivedFrame(NetworkFrame frame)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1043 |
| `ProcessReceivedFrame` | `UnreliableChannel` | `byte[]? ProcessReceivedFrame(NetworkFrame frame)` | `YamaEngine/Network/NetworkFramingReal.cs` | 963 |
| `Progress` | `InterpolationResult` | `float Progress` | `YamaEngine/Network/NetworkInterpolator.cs` | 203 |
| `Properties` | `NetworkObjectMetadata` | `List<PropertyMetadata> Properties` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 184 |
| `Properties` | `ObjectSnapshot` | `Dictionary<string, object> Properties` | `YamaEngine/Network/NetworkReplaySystem.cs` | 98 |
| `PropertyCount` | `DeltaPropertyReplicator` | `int PropertyCount` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 825 |
| `PropertyIndex` | `PropertyMetadata` | `int PropertyIndex` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 165 |
| `PropertyIndex` | `PropertyUpdate` | `int PropertyIndex` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1947 |
| `PropertyIndex` | `ReplicatedProperty` | `int PropertyIndex` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 161 |
| `PropertyInfo` | `PropertyMetadata` | `PropertyInfo PropertyInfo` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 150 |
| `PropertySyncCount` | `NetworkStats` | `long PropertySyncCount` | `YamaEngine/Network/NetworkDebugSystem.cs` | 78 |
| `PropertyType` | `ReplicatedProperty` | `Type PropertyType` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 125 |
| `PropertyValueCache` | `NetworkObjectInstance` | `Dictionary<int, object?> PropertyValueCache` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 208 |
| `Protocol` | `NetworkConfig` | `TransportProtocol Protocol` | `YamaEngine/Network/NetworkCoreSystem.cs` | 155 |
| `Protocol` | `SteamTransport` | `TransportProtocol Protocol` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1133 |
| `Protocol` | `TCPTransport` | `TransportProtocol Protocol` | `YamaEngine/Network/NetworkCoreSystem.cs` | 563 |
| `Protocol` | `TransportConfig` | `TransportProtocol Protocol` | `YamaEngine/Network/NetworkTransportLayer.cs` | 123 |
| `Protocol` | `UDPTransport` | `TransportProtocol Protocol` | `YamaEngine/Network/NetworkCoreSystem.cs` | 433 |
| `Protocol` | `WebSocketTransport` | `TransportProtocol Protocol` | `YamaEngine/Network/NetworkCoreSystem.cs` | 791 |
| `ProtocolId` | `NetworkFrameHeader` | `uint ProtocolId` | `YamaEngine/Network/NetworkFramingReal.cs` | 88 |
| `ProtocolMagic` | `NetworkFrameHeader` | `const uint ProtocolMagic = 0x575F5953u; // 'S','Y','N','W' little-endian` | `YamaEngine/Network/NetworkFramingReal.cs` | 82 |
| `Quality` | `NetworkConnection` | `ConnectionQuality Quality` | `YamaEngine/Network/NetworkCoreSystem.cs` | 232 |
| `QuantizationBits` | `NetworkVariable` | `int QuantizationBits` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 366 |
| `QuantizationBits` | `ReplicatedAttribute` | `int QuantizationBits` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 79 |
| `QuantizationBits` | `ReplicatedProperty` | `int QuantizationBits` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 155 |
| `QuantizationPrecision` | `InterpolationConfig` | `float QuantizationPrecision` | `YamaEngine/Network/NetworkInterpolator.cs` | 156 |
| `Quantize16` | `FloatQuantizer` | `static ushort Quantize16(float value, float min, float max)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 392 |
| `Quantize8` | `FloatQuantizer` | `static byte Quantize8(float value, float min, float max)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 379 |
| `QuantizeFloat` | `BandwidthOptimizer` | `static int QuantizeFloat(float value, float min, float max, int bits)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 973 |
| `QuantizeFloat` | `FloatQuantizationUtility` | `static uint QuantizeFloat(float value, float min, float max, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 702 |
| `QuantizeQuaternion_Smallest3` | `FloatQuantizer` | `static void QuantizeQuaternion_Smallest3(Quaternion q,` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 426 |
| `QuantizeVector3` | `BandwidthOptimizer` | `static void QuantizeVector3(Vector3 v, float range, out short x, out short y, out short z)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 991 |
| `QuantizeVector3_16` | `FloatQuantizer` | `static void QuantizeVector3_16(Vector3 v, float range,` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 405 |
| `QueueSize` | `MatchmakingQueue` | `int QueueSize` | `YamaEngine/Network/NetworkMatchmaking.cs` | 53 |
| `QueuedMessageCount` | `ReliableChannel` | `int QueuedMessageCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 469 |
| `QuickMatch` | `RoomManager` | `Room? QuickMatch(RoomPlayer player, string? gameMode = null)` | `YamaEngine/Network/RoomSystem.cs` | 715 |
| `RPCCallCount` | `NetworkStats` | `long RPCCallCount` | `YamaEngine/Network/NetworkDebugSystem.cs` | 76 |
| `RPCDispatcherReal` | `RPCDispatcherReal` | `RPCDispatcherReal(RPCRegistryReal registry, UDPTransportReal? transport = null)` | `YamaEngine/Network/NetworkRPCReal.cs` | 328 |
| `RTOMs` | `UDPTransportReal` | `double RTOMs` | `YamaEngine/Network/NetworkTransportReal.cs` | 157 |
| `RTT` | `ConnectionInfo` | `float RTT` | `YamaEngine/Network/NetworkTransportLayer.cs` | 219 |
| `RTT` | `NetworkConnection` | `float RTT` | `YamaEngine/Network/NetworkCoreSystem.cs` | 220 |
| `RTT` | `NetworkStats` | `float RTT` | `YamaEngine/Network/NetworkDebugSystem.cs` | 54 |
| `RTTHistory` | `NetworkVisualizer` | `IReadOnlyList<float> RTTHistory` | `YamaEngine/Network/NetworkDebugSystem.cs` | 713 |
| `RTTSampleCount` | `ReliableChannel` | `int RTTSampleCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 457 |
| `RTTVar` | `ConnectionInfo` | `float RTTVar` | `YamaEngine/Network/NetworkTransportLayer.cs` | 225 |
| `RTTVariance` | `ReliableChannel` | `float RTTVariance` | `YamaEngine/Network/NetworkFramingReal.cs` | 448 |
| `RawData` | `InputState` | `byte[]? RawData` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 102 |
| `RawData` | `ObjectState` | `byte[] RawData` | `YamaEngine/Network/NetworkSynchronizer.cs` | 108 |
| `RayAABBIntersect` | `LagCompensatorReal` | `static bool RayAABBIntersect(` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 469 |
| `RayCapsuleIntersect` | `LagCompensatorReal` | `static bool RayCapsuleIntersect(` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 542 |
| `RaySphereIntersect` | `LagCompensatorReal` | `static bool RaySphereIntersect(` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 415 |
| `ReadBit` | `NetworkReaderReal` | `bool ReadBit()` | `YamaEngine/Network/NetworkReaderReal.cs` | 311 |
| `ReadBits` | `NetworkReaderReal` | `uint ReadBits(int bitCount)` | `YamaEngine/Network/NetworkReaderReal.cs` | 330 |
| `ReadBitsPacked` | `NetworkReaderReal` | `uint ReadBitsPacked()` | `YamaEngine/Network/NetworkReaderReal.cs` | 360 |
| `ReadBitsPackedSigned` | `NetworkReaderReal` | `int ReadBitsPackedSigned()` | `YamaEngine/Network/NetworkReaderReal.cs` | 394 |
| `ReadBool` | `BitReader` | `bool ReadBool()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1187 |
| `ReadBool` | `BitUnpacker` | `bool ReadBool()` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 205 |
| `ReadBool` | `NetworkReader` | `bool ReadBool()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 509 |
| `ReadBool` | `NetworkReaderReal` | `bool ReadBool()` | `YamaEngine/Network/NetworkReaderReal.cs` | 109 |
| `ReadByte` | `NetworkReader` | `byte ReadByte()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 440 |
| `ReadByte` | `NetworkReaderReal` | `byte ReadByte()` | `YamaEngine/Network/NetworkReaderReal.cs` | 85 |
| `ReadByteArray` | `NetworkReader` | `byte[]? ReadByteArray()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 556 |
| `ReadBytes` | `BitUnpacker` | `byte[] ReadBytes(int count)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 267 |
| `ReadBytes` | `NetworkReader` | `byte[] ReadBytes(int count)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 446 |
| `ReadBytes` | `NetworkReaderReal` | `byte[] ReadBytes()` | `YamaEngine/Network/NetworkReaderReal.cs` | 209 |
| `ReadBytesRaw` | `NetworkReaderReal` | `byte[] ReadBytesRaw(int count)` | `YamaEngine/Network/NetworkReaderReal.cs` | 223 |
| `ReadColor` | `NetworkReaderReal` | `Vector4 ReadColor()` | `YamaEngine/Network/NetworkReaderReal.cs` | 300 |
| `ReadCompressedQuaternion` | `NetworkReaderReal` | `Quaternion ReadCompressedQuaternion()` | `YamaEngine/Network/NetworkReaderReal.cs` | 450 |
| `ReadCompressedRotation` | `NetworkReaderReal` | `Quaternion ReadCompressedRotation()` | `YamaEngine/Network/NetworkReaderReal.cs` | 488 |
| `ReadDouble` | `NetworkReader` | `double ReadDouble()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 501 |
| `ReadDouble` | `NetworkReaderReal` | `double ReadDouble()` | `YamaEngine/Network/NetworkReaderReal.cs` | 187 |
| `ReadFloat` | `BitReader` | `float ReadFloat()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1234 |
| `ReadFloat` | `BitUnpacker` | `float ReadFloat()` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 252 |
| `ReadFloat` | `NetworkReader` | `float ReadFloat()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 568 |
| `ReadFloat` | `NetworkReaderReal` | `float ReadFloat()` | `YamaEngine/Network/NetworkReaderReal.cs` | 177 |
| `ReadFrame` | `FrameCodec` | `static NetworkFrame? ReadFrame(byte[] data, int length)` | `YamaEngine/Network/NetworkFramingReal.cs` | 207 |
| `ReadInt` | `BitReader` | `int ReadInt(int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1213 |
| `ReadInt` | `BitUnpacker` | `int ReadInt(int bits)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 229 |
| `ReadInt` | `NetworkReader` | `int ReadInt()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 564 |
| `ReadInt` | `VarInt` | `static int ReadInt(NetworkReader reader)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 333 |
| `ReadInt16` | `NetworkReader` | `short ReadInt16()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 477 |
| `ReadInt16` | `NetworkReaderReal` | `short ReadInt16()` | `YamaEngine/Network/NetworkReaderReal.cs` | 117 |
| `ReadInt32` | `NetworkReader` | `int ReadInt32()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 459 |
| `ReadInt32` | `NetworkReaderReal` | `int ReadInt32()` | `YamaEngine/Network/NetworkReaderReal.cs` | 137 |
| `ReadInt64` | `NetworkReaderReal` | `long ReadInt64()` | `YamaEngine/Network/NetworkReaderReal.cs` | 157 |
| `ReadLong` | `NetworkReader` | `long ReadLong()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 569 |
| `ReadMatrix4x4` | `NetworkReaderReal` | `Matrix4x4 ReadMatrix4x4()` | `YamaEngine/Network/NetworkReaderReal.cs` | 289 |
| `ReadQuantizedFloat` | `BitReader` | `float ReadQuantizedFloat(float min, float max, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1227 |
| `ReadQuantizedFloat` | `BitUnpacker` | `float ReadQuantizedFloat(float min, float max, int bits)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 243 |
| `ReadQuantizedFloat` | `NetworkReaderReal` | `float ReadQuantizedFloat(float min, float max, int bitCount)` | `YamaEngine/Network/NetworkReaderReal.cs` | 417 |
| `ReadQuantizedQuaternion` | `FloatQuantizationUtility` | `static Quaternion ReadQuantizedQuaternion(NetworkReaderReal reader, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 863 |
| `ReadQuantizedVector3` | `FloatQuantizationUtility` | `static Vector3 ReadQuantizedVector3(NetworkReaderReal reader, float min, float max, int bitsPerComponent)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 769 |
| `ReadQuantizedVector3` | `NetworkReaderReal` | `Vector3 ReadQuantizedVector3(Vector3 min, Vector3 max, int bitsPerComponent)` | `YamaEngine/Network/NetworkReaderReal.cs` | 432 |
| `ReadQuaternion` | `NetworkReader` | `System.Numerics.Quaternion ReadQuaternion()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 551 |
| `ReadQuaternion` | `NetworkReaderReal` | `Quaternion ReadQuaternion()` | `YamaEngine/Network/NetworkReaderReal.cs` | 282 |
| `ReadRawBytes` | `BitReader` | `byte[] ReadRawBytes(int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1249 |
| `ReadRawBytes` | `NetworkReaderReal` | `int ReadRawBytes(byte[] destination, int offset, int count)` | `YamaEngine/Network/NetworkReaderReal.cs` | 238 |
| `ReadSByte` | `NetworkReader` | `sbyte ReadSByte()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 523 |
| `ReadSByte` | `NetworkReaderReal` | `sbyte ReadSByte()` | `YamaEngine/Network/NetworkReaderReal.cs` | 101 |
| `ReadShort` | `NetworkReader` | `short ReadShort()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 566 |
| `ReadSignedVarInt` | `VarIntUtility` | `static int ReadSignedVarInt(NetworkReaderReal reader)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 595 |
| `ReadSignedVarInt64` | `VarIntUtility` | `static long ReadSignedVarInt64(NetworkReaderReal reader)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 646 |
| `ReadSingle` | `NetworkReader` | `float ReadSingle()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 493 |
| `ReadString` | `NetworkReader` | `string ReadString()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 514 |
| `ReadString` | `NetworkReaderReal` | `string ReadString()` | `YamaEngine/Network/NetworkReaderReal.cs` | 196 |
| `ReadTask` | `TCPTransportReal` | `Task? ReadTask` | `YamaEngine/Network/NetworkTransportReal.cs` | 1033 |
| `ReadTransform` | `NetworkReader` | `NumericTransform ReadTransform()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 533 |
| `ReadUInt` | `BitReader` | `uint ReadUInt(int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1196 |
| `ReadUInt` | `BitUnpacker` | `uint ReadUInt(int bits)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 213 |
| `ReadUInt` | `NetworkReader` | `uint ReadUInt()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 565 |
| `ReadUInt` | `VarInt` | `static uint ReadUInt(NetworkReader reader)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 311 |
| `ReadUInt16` | `NetworkReader` | `ushort ReadUInt16()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 485 |
| `ReadUInt16` | `NetworkReaderReal` | `ushort ReadUInt16()` | `YamaEngine/Network/NetworkReaderReal.cs` | 127 |
| `ReadUInt32` | `NetworkReader` | `uint ReadUInt32()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 469 |
| `ReadUInt32` | `NetworkReaderReal` | `uint ReadUInt32()` | `YamaEngine/Network/NetworkReaderReal.cs` | 147 |
| `ReadUInt64` | `NetworkReaderReal` | `ulong ReadUInt64()` | `YamaEngine/Network/NetworkReaderReal.cs` | 167 |
| `ReadULong` | `NetworkReader` | `ulong ReadULong()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 576 |
| `ReadULong` | `VarInt` | `static ulong ReadULong(NetworkReader reader)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 353 |
| `ReadUShort` | `NetworkReader` | `ushort ReadUShort()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 567 |
| `ReadVarInt` | `VarIntUtility` | `static uint ReadVarInt(NetworkReaderReal reader)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 567 |
| `ReadVarInt64` | `VarIntUtility` | `static ulong ReadVarInt64(NetworkReaderReal reader)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 621 |
| `ReadVector2` | `NetworkReader` | `System.Numerics.Vector2 ReadVector2()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 546 |
| `ReadVector2` | `NetworkReaderReal` | `Vector2 ReadVector2()` | `YamaEngine/Network/NetworkReaderReal.cs` | 261 |
| `ReadVector3` | `NetworkReader` | `System.Numerics.Vector3 ReadVector3()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 541 |
| `ReadVector3` | `NetworkReaderReal` | `Vector3 ReadVector3()` | `YamaEngine/Network/NetworkReaderReal.cs` | 268 |
| `ReadVector4` | `NetworkReader` | `System.Numerics.Vector4 ReadVector4()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 527 |
| `ReadVector4` | `NetworkReaderReal` | `Vector4 ReadVector4()` | `YamaEngine/Network/NetworkReaderReal.cs` | 275 |
| `Reason` | `ConnectionEventArgs` | `string Reason` | `YamaEngine/Network/NetworkTransportLayer.cs` | 318 |
| `Reason` | `PlayerLeftEventArgs` | `LeaveReason Reason` | `YamaEngine/Network/NetworkLobbySystem.cs` | 332 |
| `Receive` | `SteamTransport` | `List<TransportReceivedPacket> Receive()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1164 |
| `Receive` | `TCPTransport` | `List<TransportReceivedPacket> Receive()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 659 |
| `Receive` | `TCPTransportReal` | `void Receive(Action<IPEndPoint, byte[]> callback)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1368 |
| `Receive` | `UDPTransport` | `List<TransportReceivedPacket> Receive()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 498 |
| `Receive` | `UDPTransportReal` | `void Receive(Action<IPEndPoint, byte[]> callback)` | `YamaEngine/Network/NetworkTransportReal.cs` | 253 |
| `Receive` | `WebSocketTransport` | `List<TransportReceivedPacket> Receive()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 864 |
| `ReceiveAndExecute` | `RpcDispatcher` | `void ReceiveAndExecute(NetworkConnection sender, byte[] data, int length)` | `YamaEngine/Network/RPCSystem.cs` | 817 |
| `ReceiveBandwidthBps` | `NetworkStats` | `double ReceiveBandwidthBps` | `YamaEngine/Network/NetworkDebugSystem.cs` | 49 |
| `ReceiveBuffer` | `UDPTransportReal` | `readonly Dictionary<TransportChannel, SortedDictionary<uint, byte[]>> ReceiveBuffer = new Dictionary<TransportChannel, SortedDictionary<uint, byte[]>>()` | `YamaEngine/Network/NetworkTransportReal.cs` | 175 |
| `ReceiveBufferSize` | `NetworkConfig` | `int ReceiveBufferSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 167 |
| `ReceiveBufferSize` | `TransportConfig` | `int ReceiveBufferSize` | `YamaEngine/Network/NetworkTransportLayer.cs` | 135 |
| `ReceiveQueueCount` | `NetworkTransportLayer` | `int ReceiveQueueCount` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2142 |
| `ReceiveRateLimit` | `NetworkConfig` | `int ReceiveRateLimit` | `YamaEngine/Network/NetworkCoreSystem.cs` | 191 |
| `ReceiveRateLimit` | `TransportConfig` | `int ReceiveRateLimit` | `YamaEngine/Network/NetworkTransportLayer.cs` | 177 |
| `ReceiveReplication` | `NetworkObjectReplicator` | `void ReceiveReplication(NetworkReaderReal reader, System.Net.IPEndPoint connection)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 1053 |
| `ReceiveRpc` | `RPCDispatcherReal` | `void ReceiveRpc(NetworkReaderReal reader, IPEndPoint senderConnection)` | `YamaEngine/Network/NetworkRPCReal.cs` | 501 |
| `ReceiveServerTime` | `NetworkSimulatedTime` | `void ReceiveServerTime(float serverTime, float rttSeconds)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 781 |
| `ReceiveTarget` | `SmoothingMode` | `void ReceiveTarget(Vector3 position, Quaternion rotation, float deltaTime)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 577 |
| `ReceiveThreadCount` | `NetworkConfig` | `int ReceiveThreadCount` | `YamaEngine/Network/NetworkCoreSystem.cs` | 172 |
| `ReceiveTimeTicks` | `ReceivedPacketInfo` | `long ReceiveTimeTicks` | `YamaEngine/Network/NetworkFramingReal.cs` | 376 |
| `Received` | `ReceivedPacketInfo` | `bool Received` | `YamaEngine/Network/NetworkFramingReal.cs` | 373 |
| `ReceivedAcks` | `UDPTransportReal` | `readonly Dictionary<TransportChannel, HashSet<uint>> ReceivedAcks = new Dictionary<TransportChannel, HashSet<uint>>()` | `YamaEngine/Network/NetworkTransportReal.cs` | 174 |
| `ReceivedBitmap` | `MessageFragmenter` | `bool[] ReceivedBitmap = null!` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 724 |
| `ReceivedBitmap` | `ReassemblyBuffer` | `bool[] ReceivedBitmap` | `YamaEngine/Network/NetworkFramingReal.cs` | 1124 |
| `ReceivedCount` | `UDPTransportReal` | `int ReceivedCount` | `YamaEngine/Network/NetworkTransportReal.cs` | 193 |
| `ReceivedFragments` | `MessageFragmenter` | `byte[][] ReceivedFragments = null!` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 723 |
| `ReceivedSequences` | `ConnectionInfo` | `HashSet<uint> ReceivedSequences` | `YamaEngine/Network/NetworkTransportLayer.cs` | 252 |
| `ReceiverId` | `ChatMessage` | `int ReceiverId` | `YamaEngine/Network/RoomSystem.cs` | 249 |
| `Reconcile` | `ClientPredictorReal` | `void Reconcile(int tick, TState serverState)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 368 |
| `Reconcile` | `ClientPredictorReal` | `void Reconcile(int tick, TInput[] inputs, TState serverState)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 411 |
| `ReconnectAsync` | `TCPTransportReal` | `async Task ReconnectAsync(string host, int port)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1150 |
| `ReconnectDelay` | `NetworkConfig` | `float ReconnectDelay` | `YamaEngine/Network/NetworkCoreSystem.cs` | 194 |
| `ReconnectTimeout` | `NetworkConfig` | `float ReconnectTimeout` | `YamaEngine/Network/NetworkCoreSystem.cs` | 147 |
| `RecordAllPlayers` | `LagCompensatorReal` | `void RecordAllPlayers(int tick, Dictionary<ulong, PlayerSnapshot> players)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 223 |
| `RecordCall` | `RpcCallStats` | `void RecordCall(int bytes)` | `YamaEngine/Network/RPCSystem.cs` | 942 |
| `RecordError` | `RpcCallStats` | `void RecordError()` | `YamaEngine/Network/RPCSystem.cs` | 948 |
| `RecordFrame` | `ReplayRecorder` | `void RecordFrame(float timestamp, float deltaTime,` | `YamaEngine/Network/NetworkReplaySystem.cs` | 509 |
| `RecordFrequency` | `ReplayRecorder` | `int RecordFrequency` | `YamaEngine/Network/NetworkReplaySystem.cs` | 475 |
| `RecordHeartbeat` | `NetworkConnection` | `void RecordHeartbeat(float rttMs)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 309 |
| `RecordInput` | `ClientPredictorReal` | `void RecordInput(int tick, TInput input)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 258 |
| `RecordLatency` | `RpcCallStats` | `void RecordLatency(double ms)` | `YamaEngine/Network/RPCSystem.cs` | 953 |
| `RecordMatch` | `Leaderboard` | `void RecordMatch(string playerId, bool won)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 177 |
| `RecordPacketLoss` | `NetworkStats` | `void RecordPacketLoss(int sentCount, int receivedCount)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 121 |
| `RecordPlayerState` | `LagCompensatorReal` | `void RecordPlayerState(int tick, ulong playerId, PlayerSnapshot snapshot)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 202 |
| `RecordPrediction` | `ClientPrediction` | `void RecordPrediction(int tickNumber, Vector3 position, Vector3 rotation,` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 312 |
| `RecordPropertySync` | `NetworkStats` | `void RecordPropertySync()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 132 |
| `RecordRPC` | `NetworkStats` | `void RecordRPC()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 129 |
| `RecordRTT` | `NetworkStats` | `void RecordRTT(float rttMs)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 106 |
| `RecordReceived` | `NetworkConnection` | `void RecordReceived(int bytes)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 343 |
| `RecordReceived` | `NetworkStats` | `void RecordReceived(int bytes)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 99 |
| `RecordSent` | `NetworkConnection` | `void RecordSent(int bytes)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 336 |
| `RecordSent` | `NetworkStats` | `void RecordSent(int bytes)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 92 |
| `RecordState` | `LagCompensation` | `void RecordState(StateSnapshot snapshot)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 496 |
| `RecordedAt` | `ReplayHeader` | `DateTime RecordedAt` | `YamaEngine/Network/NetworkReplaySystem.cs` | 218 |
| `RecordedTime` | `ReplayRecorder` | `float RecordedTime` | `YamaEngine/Network/NetworkReplaySystem.cs` | 469 |
| `RecvBandwidthHistory` | `NetworkVisualizer` | `IReadOnlyList<float> RecvBandwidthHistory` | `YamaEngine/Network/NetworkDebugSystem.cs` | 719 |
| `Region` | `PlayerMatchData` | `float Latency; public string Region = "auto"` | `YamaEngine/Network/NetworkMatchmaking.cs` | 12 |
| `Region` | `RoomPlayer` | `string Region` | `YamaEngine/Network/RoomSystem.cs` | 223 |
| `RegionMatch` | `RoomManager` | `Room? RegionMatch(RoomPlayer player, string? gameMode = null)` | `YamaEngine/Network/RoomSystem.cs` | 751 |
| `Register` | `NetworkInterpolator` | `ObjectInterpolator Register(uint objectId, InterpolationConfig config = null)` | `YamaEngine/Network/NetworkInterpolator.cs` | 828 |
| `Register` | `NetworkObjectManager` | `void Register(NetworkObject obj)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 452 |
| `Register` | `RpcConditionRegistry` | `static void Register(string name, RpcCondition condition)` | `YamaEngine/Network/RPCSystem.cs` | 433 |
| `Register` | `RpcRegistry` | `void Register(RpcMethodInfo methodInfo)` | `YamaEngine/Network/RPCSystem.cs` | 561 |
| `RegisterFactory` | `NetworkSpawner` | `void RegisterFactory(string typeName, Func<NetworkObject> factory)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 669 |
| `RegisterMethod` | `RPCRegistryReal` | `uint RegisterMethod(MethodInfo method, object? target = null)` | `YamaEngine/Network/NetworkRPCReal.cs` | 112 |
| `RegisterObject` | `NetworkObjectReplicator` | `void RegisterObject(ulong objectId, object obj)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 804 |
| `RegisterObject` | `ReplicationGraphReal` | `void RegisterObject(ulong objectId, Vector3 position, float relevanceRadius = 100f)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 126 |
| `RegisterPlayer` | `LagCompensatorReal` | `void RegisterPlayer(ulong playerId)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 161 |
| `RegisterPropertyCallback` | `NetworkReplicationSystem` | `void RegisterPropertyCallback(uint networkId, int propertyIndex, Action<object?> callback)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1019 |
| `RegisterSteamId` | `SteamTransport` | `void RegisterSteamId(IPEndPoint endPoint, ulong steamId)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1174 |
| `RegisterTarget` | `RPCRegistryReal` | `int RegisterTarget(object target)` | `YamaEngine/Network/NetworkRPCReal.cs` | 182 |
| `RegisteredCount` | `RpcRegistry` | `int RegisteredCount` | `YamaEngine/Network/RPCSystem.cs` | 530 |
| `Registry` | `NetworkRPC` | `static RpcRegistry Registry` | `YamaEngine/Network/RPCSystem.cs` | 978 |
| `RelevanceByDistance` | `NetworkObjectAttribute` | `bool RelevanceByDistance` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 81 |
| `RelevanceByDistance` | `NetworkObjectMetadata` | `bool RelevanceByDistance` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 190 |
| `RelevanceDistance` | `NetworkObjectAttribute` | `float RelevanceDistance` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 84 |
| `RelevanceDistance` | `NetworkObjectMetadata` | `float RelevanceDistance` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 193 |
| `RelevanceRadius` | `ReplicationInterestObject` | `float RelevanceRadius` | `YamaEngine/Network/ReplicationGraphReal.cs` | 54 |
| `RelevantConnections` | `NetworkObjectInstance` | `HashSet<int> RelevantConnections` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 214 |
| `Reliable` | `NetworkPacket` | `bool Reliable` | `YamaEngine/Network/NetworkTransportLayer.cs` | 59 |
| `Reliable` | `NetworkPropertyAttribute` | `bool Reliable` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 64 |
| `Reliable` | `ReplicatedAttribute` | `bool Reliable` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 92 |
| `Reliable` | `RpcAttribute` | `bool Reliable` | `YamaEngine/Network/RPCSystem.cs` | 91 |
| `ReliableChannel` | `ReliableChannel` | `ReliableChannel()` | `YamaEngine/Network/NetworkFramingReal.cs` | 471 |
| `Remaining` | `NetworkReader` | `int Remaining` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 438 |
| `Remaining` | `NetworkReaderReal` | `int Remaining` | `YamaEngine/Network/NetworkReaderReal.cs` | 53 |
| `RemainingBandwidth` | `ReplicationPriorityQueue` | `int RemainingBandwidth` | `YamaEngine/Network/NetworkReplicationReal.cs` | 632 |
| `RemainingBits` | `BitReader` | `int RemainingBits` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1169 |
| `RemainingSpan` | `NetworkReaderReal` | `ReadOnlySpan<byte> RemainingSpan()` | `YamaEngine/Network/NetworkReaderReal.cs` | 607 |
| `Remote` | `UDPTransportReal` | `IPEndPoint Remote = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 181 |
| `Remote` | `UDPTransportReal` | `IPEndPoint Remote = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 195 |
| `RemoteEndPoint` | `LobbyPlayer` | `IPEndPoint? RemoteEndPoint` | `YamaEngine/Network/NetworkLobbySystem.cs` | 135 |
| `RemoteEndPoint` | `NetworkConnection` | `IPEndPoint RemoteEndPoint` | `YamaEngine/Network/NetworkCoreSystem.cs` | 214 |
| `RemoteEndpoint` | `ConnectionEventArgs` | `IPEndPoint? RemoteEndpoint` | `YamaEngine/Network/NetworkTransportLayer.cs` | 317 |
| `RemoteEndpoint` | `ConnectionInfo` | `IPEndPoint RemoteEndpoint` | `YamaEngine/Network/NetworkTransportLayer.cs` | 192 |
| `RemoteEndpoint` | `NetworkPacket` | `IPEndPoint RemoteEndpoint` | `YamaEngine/Network/NetworkTransportLayer.cs` | 65 |
| `RemoteSequence` | `ConnectionInfo` | `uint RemoteSequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 210 |
| `RemoteSequence` | `UDPTransportReal` | `uint RemoteSequence` | `YamaEngine/Network/NetworkTransportReal.cs` | 168 |
| `RemoteTimestamp` | `TimedSample` | `long RemoteTimestamp` | `YamaEngine/Network/NetworkInterpolator.cs` | 74 |
| `Remove` | `RoomSettings` | `bool Remove(string key)` | `YamaEngine/Network/RoomSystem.cs` | 129 |
| `RemoveAlwaysRelevantTo` | `ReplicationGraphReal` | `void RemoveAlwaysRelevantTo(ulong objectId, IPEndPoint endpoint)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 153 |
| `RemoveConnection` | `NetworkObjectReplicator` | `void RemoveConnection(System.Net.IPEndPoint endpoint)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 857 |
| `RemoveConnection` | `RPCStats` | `void RemoveConnection(IPEndPoint endpoint)` | `YamaEngine/Network/NetworkRPCReal.cs` | 817 |
| `RemoveConnection` | `ReplicationGraphReal` | `void RemoveConnection(IPEndPoint endpoint)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 111 |
| `RemoveObject` | `ReplicationGraphReal` | `void RemoveObject(ulong objectId)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 160 |
| `RemoveObjectState` | `NetworkSynchronizer` | `void RemoveObjectState(uint objectId)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 387 |
| `RemovePlayer` | `Room` | `bool RemovePlayer(int playerId, string reason = "Left")` | `YamaEngine/Network/RoomSystem.cs` | 391 |
| `ReorderProbability` | `PacketLossSimulator` | `double ReorderProbability` | `YamaEngine/Network/NetworkTransportReal.cs` | 1422 |
| `ReplayCheckpoint` | `ReplayCheckpoint` | `ReplayCheckpoint(string name, int frameNumber, float timestamp,` | `YamaEngine/Network/NetworkReplaySystem.cs` | 172 |
| `ReplayEvent` | `ReplayEvent` | `ReplayEvent(string eventType, string data, float timestamp, int networkId = 0)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 129 |
| `ReplayFrameData` | `ReplayFrameData` | `ReplayFrameData(int frameNumber, float timestamp, float deltaTime)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 54 |
| `ReplayName` | `ReplayHeader` | `string ReplayName` | `YamaEngine/Network/NetworkReplaySystem.cs` | 200 |
| `ReplayPlayer` | `ReplayPlayer` | `ReplayPlayer()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 598 |
| `ReplayRecorder` | `ReplayRecorder` | `ReplayRecorder()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 481 |
| `ReplayViewer` | `ReplayViewer` | `ReplayViewer(ReplayPlayer player)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 749 |
| `ReplicatedProperty` | `ReplicatedProperty` | `ReplicatedProperty(string name, Type type, int index,` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 171 |
| `ReplicatedPropertyReal` | `ReplicatedPropertyReal` | `ReplicatedPropertyReal(T initialValue = default!, float replicationRateHz = 0f)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 255 |
| `ReplicationConditionPredicate` | `ReplicatedProperty` | `delegate bool ReplicationConditionPredicate(object? context)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 285 |
| `ReplicationConnectionView` | `ReplicationConnectionView` | `ReplicationConnectionView(IPEndPoint endpoint, Vector3 position, float viewRadius)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 33 |
| `ReplicationInterestObject` | `ReplicationInterestObject` | `ReplicationInterestObject(ulong objectId, Vector3 position, float relevanceRadius = 100f)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 62 |
| `ReplicationRateHz` | `ReplicatedPropertyReal` | `float ReplicationRateHz` | `YamaEngine/Network/NetworkReplicationReal.cs` | 239 |
| `RequestId` | `RPCDispatcherReal` | `uint RequestId` | `YamaEngine/Network/NetworkRPCReal.cs` | 291 |
| `ResendCount` | `PendingPacket` | `int ResendCount` | `YamaEngine/Network/NetworkTransportLayer.cs` | 299 |
| `ResendInterval` | `TransportConfig` | `int ResendInterval` | `YamaEngine/Network/NetworkTransportLayer.cs` | 147 |
| `Reserve` | `NetworkSerializationWriter` | `void Reserve(int additionalBytes)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 459 |
| `Reserve` | `NetworkWriterReal` | `void Reserve(int additionalBytes)` | `YamaEngine/Network/NetworkWriterReal.cs` | 665 |
| `Reset` | `BandwidthThrottler` | `void Reset()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1556 |
| `Reset` | `BitPacker` | `void Reset()` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 171 |
| `Reset` | `BitWriter` | `void Reset()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1139 |
| `Reset` | `FragmentationManager` | `void Reset()` | `YamaEngine/Network/NetworkFramingReal.cs` | 1441 |
| `Reset` | `NetworkSerializationWriter` | `void Reset()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 504 |
| `Reset` | `NetworkSimulatedTime` | `void Reset()` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 807 |
| `Reset` | `NetworkStats` | `void Reset()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 167 |
| `Reset` | `NetworkWriter` | `void Reset()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 414 |
| `Reset` | `NetworkWriterReal` | `void Reset()` | `YamaEngine/Network/NetworkWriterReal.cs` | 602 |
| `Reset` | `PacketLossSimulator` | `void Reset()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1456 |
| `Reset` | `ReliableChannel` | `void Reset()` | `YamaEngine/Network/NetworkFramingReal.cs` | 872 |
| `Reset` | `ReplicationFrequencyController` | `void Reset()` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1115 |
| `Reset` | `SequencedChannel` | `void Reset()` | `YamaEngine/Network/NetworkFramingReal.cs` | 1072 |
| `Reset` | `SmoothingMode` | `void Reset(Vector3 position, Quaternion rotation)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 632 |
| `Reset` | `UnreliableChannel` | `void Reset()` | `YamaEngine/Network/NetworkFramingReal.cs` | 969 |
| `ResetBandwidth` | `ReplicationPriorityQueue` | `void ResetBandwidth()` | `YamaEngine/Network/NetworkReplicationReal.cs` | 688 |
| `ResetBandwidthWindow` | `SimulationConfig` | `void ResetBandwidthWindow()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 426 |
| `ResetStats` | `NetworkRPC` | `static void ResetStats()` | `YamaEngine/Network/RPCSystem.cs` | 1064 |
| `ResetStats` | `RPCStats` | `void ResetStats()` | `YamaEngine/Network/NetworkRPCReal.cs` | 926 |
| `ResetStats` | `RpcDispatcher` | `void ResetStats()` | `YamaEngine/Network/RPCSystem.cs` | 911 |
| `RestoreCurrent` | `LagCompensatorReal` | `void RestoreCurrent()` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 286 |
| `RestoreSnapshot` | `NetworkSynchronizer` | `bool RestoreSnapshot(uint sequence)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 1020 |
| `ResumeGame` | `Room` | `void ResumeGame()` | `YamaEngine/Network/RoomSystem.cs` | 504 |
| `RetransmitCount` | `SentPacketInfo` | `int RetransmitCount` | `YamaEngine/Network/NetworkFramingReal.cs` | 361 |
| `RetryCount` | `UDPTransportReal` | `int RetryCount` | `YamaEngine/Network/NetworkTransportReal.cs` | 184 |
| `ReturnType` | `RPCMethodEntry` | `required Type ReturnType` | `YamaEngine/Network/NetworkRPCReal.cs` | 63 |
| `RewindTick` | `HitResult` | `int RewindTick` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 82 |
| `RewindTo` | `LagCompensatorReal` | `void RewindTo(int tick)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 252 |
| `Role` | `LobbyPlayer` | `LobbyPlayerRole Role` | `YamaEngine/Network/NetworkLobbySystem.cs` | 117 |
| `Role` | `NetworkManager` | `NetworkRole Role` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1485 |
| `Role` | `NetworkObject` | `NetworkRole Role` | `YamaEngine/Network/NetworkObjectSystem.cs` | 92 |
| `Role` | `RoomPlayer` | `string Role` | `YamaEngine/Network/RoomSystem.cs` | 205 |
| `RollbackCount` | `ClientPredictorReal` | `int RollbackCount` | `YamaEngine/Network/NetworkPredictionReal.cs` | 210 |
| `RollbackCount` | `RollbackNetcode` | `int RollbackCount` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 434 |
| `RollbackCount` | `RollbackNetcodeReal` | `int RollbackCount` | `YamaEngine/Network/NetworkPredictionReal.cs` | 516 |
| `RollbackNetcodeReal` | `RollbackNetcodeReal` | `RollbackNetcodeReal(` | `YamaEngine/Network/NetworkPredictionReal.cs` | 542 |
| `RollbackTo` | `RollbackNetcode` | `StateSnapshot RollbackTo(int targetTick, int currentTick,` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 451 |
| `Room` | `LobbyEventArgs` | `LobbyRoom Room` | `YamaEngine/Network/NetworkLobbySystem.cs` | 298 |
| `Room` | `PlayerLeftEventArgs` | `LobbyRoom Room` | `YamaEngine/Network/NetworkLobbySystem.cs` | 330 |
| `Room` | `Room` | `Room()` | `YamaEngine/Network/RoomSystem.cs` | 337 |
| `Room` | `Room` | `Room(int roomId)` | `YamaEngine/Network/RoomSystem.cs` | 342 |
| `RoomCount` | `NetworkLobbySystem` | `int RoomCount` | `YamaEngine/Network/NetworkLobbySystem.cs` | 374 |
| `RoomCount` | `RoomManager` | `int RoomCount` | `YamaEngine/Network/RoomSystem.cs` | 551 |
| `RoomCreated` | `NetworkLobbySystem` | `event EventHandler<LobbyEventArgs>? RoomCreated` | `YamaEngine/Network/NetworkLobbySystem.cs` | 390 |
| `RoomId` | `LobbyPlayer` | `string? RoomId` | `YamaEngine/Network/NetworkLobbySystem.cs` | 126 |
| `RoomId` | `NetworkSessionManager` | `string? RoomId` | `YamaEngine/Network/NetworkSessionManager.cs` | 55 |
| `RoomId` | `Room` | `int RoomId` | `YamaEngine/Network/RoomSystem.cs` | 280 |
| `RoomIdleTimeout` | `NetworkLobbySystem` | `TimeSpan RoomIdleTimeout` | `YamaEngine/Network/NetworkLobbySystem.cs` | 383 |
| `RoomPlayer` | `RoomPlayer` | `RoomPlayer(int playerId, int connectionId)` | `YamaEngine/Network/RoomSystem.cs` | 225 |
| `Rotation` | `InterpolationBuffer` | `Quaternion Rotation` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 675 |
| `Rotation` | `InterpolationResult` | `System.Numerics.Quaternion Rotation` | `YamaEngine/Network/NetworkInterpolator.cs` | 194 |
| `Rotation` | `NetworkObject` | `Quaternion Rotation` | `YamaEngine/Network/NetworkObjectSystem.cs` | 113 |
| `Rotation` | `NumericTransform` | `Quaternion Rotation` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1449 |
| `Rotation` | `ObjectSnapshot` | `Quaternion Rotation` | `YamaEngine/Network/NetworkReplaySystem.cs` | 92 |
| `Rotation` | `ObjectState` | `System.Numerics.Quaternion Rotation` | `YamaEngine/Network/NetworkSynchronizer.cs` | 84 |
| `Rotation` | `PlayerSnapshot` | `Quaternion Rotation` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 39 |
| `Rotation` | `TimedSample` | `System.Numerics.Quaternion Rotation` | `YamaEngine/Network/NetworkInterpolator.cs` | 83 |
| `RotationCorrectionThreshold` | `InterpolationConfig` | `float RotationCorrectionThreshold` | `YamaEngine/Network/NetworkInterpolator.cs` | 150 |
| `RoundTimeLimit` | `RoomSettings` | `int RoundTimeLimit` | `YamaEngine/Network/RoomSystem.cs` | 103 |
| `RpcAttribute` | `RpcAttribute` | `RpcAttribute()` | `YamaEngine/Network/RPCSystem.cs` | 94 |
| `RpcAttribute` | `RpcAttribute` | `RpcAttribute(RpcTarget target)` | `YamaEngine/Network/RPCSystem.cs` | 97 |
| `RpcAttribute` | `RpcAttribute` | `RpcAttribute(string targetName)` | `YamaEngine/Network/RPCSystem.cs` | 103 |
| `RpcCall` | `RpcCall` | `RpcCall(uint methodId, byte[] paramData, int paramLength)` | `YamaEngine/Network/RPCSystem.cs` | 502 |
| `RpcCondition` | `RpcParameterSerializer` | `delegate bool RpcCondition(object context)` | `YamaEngine/Network/RPCSystem.cs` | 422 |
| `RpcDispatcher` | `RpcDispatcher` | `RpcDispatcher(RpcRegistry registry)` | `YamaEngine/Network/RPCSystem.cs` | 686 |
| `RpcMethodInfo` | `RpcMethodInfo` | `RpcMethodInfo(MethodInfo methodInfo, RpcAttribute attr)` | `YamaEngine/Network/RPCSystem.cs` | 162 |
| `SRTTMs` | `UDPTransportReal` | `double SRTTMs` | `YamaEngine/Network/NetworkTransportReal.cs` | 160 |
| `Sample` | `NetworkProfilerBridge` | `void Sample(float rtt, float sendBw, float recvBw, float lossRate)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 902 |
| `Sample` | `NetworkVisualizer` | `void Sample(float rttMs, float sendBw, float recvBw, float lossRate)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 732 |
| `SampleCount` | `ObjectInterpolator` | `int SampleCount` | `YamaEngine/Network/NetworkInterpolator.cs` | 770 |
| `SaveInput` | `RollbackNetcode` | `void SaveInput(InputState input)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 443 |
| `SaveState` | `RollbackNetcode` | `void SaveState(StateSnapshot snapshot)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 437 |
| `SaveState` | `RollbackNetcodeReal` | `void SaveState(int tick)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 593 |
| `Scale` | `InterpolationResult` | `System.Numerics.Vector3 Scale` | `YamaEngine/Network/NetworkInterpolator.cs` | 197 |
| `Scale` | `NetworkObject` | `Vector3 Scale` | `YamaEngine/Network/NetworkObjectSystem.cs` | 116 |
| `Scale` | `NumericTransform` | `Vector3 Scale` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1450 |
| `Scale` | `ObjectSnapshot` | `Vector3 Scale` | `YamaEngine/Network/NetworkReplaySystem.cs` | 95 |
| `Scale` | `ObjectState` | `System.Numerics.Vector3 Scale` | `YamaEngine/Network/NetworkSynchronizer.cs` | 87 |
| `Scale` | `TimedSample` | `System.Numerics.Vector3 Scale` | `YamaEngine/Network/NetworkInterpolator.cs` | 86 |
| `ScanAssembly` | `NetworkRPC` | `static void ScanAssembly(Assembly assembly)` | `YamaEngine/Network/RPCSystem.cs` | 986 |
| `ScanAssembly` | `RpcRegistry` | `void ScanAssembly(Assembly assembly)` | `YamaEngine/Network/RPCSystem.cs` | 533 |
| `ScanType` | `RPCRegistryReal` | `int ScanType(Type type, object? target = null)` | `YamaEngine/Network/NetworkRPCReal.cs` | 156 |
| `ScanType` | `RpcRegistry` | `void ScanType(Type type)` | `YamaEngine/Network/RPCSystem.cs` | 546 |
| `SearchRooms` | `RoomManager` | `List<Room> SearchRooms(` | `YamaEngine/Network/RoomSystem.cs` | 646 |
| `Seek` | `BitReader` | `void Seek(int bitPosition)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1266 |
| `Sees` | `ReplicationConnectionView` | `bool Sees(Vector3 objectPosition, float objectRadius)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 41 |
| `Send` | `NetworkDriver` | `bool Send(IPEndPoint endPoint, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1375 |
| `Send` | `NetworkTransportLayer` | `void Send(int connectionId, byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 840 |
| `Send` | `ReliableChannel` | `void Send(byte[] data)` | `YamaEngine/Network/NetworkFramingReal.cs` | 480 |
| `Send` | `SequencedChannel` | `void Send(byte[] data)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1009 |
| `Send` | `SteamTransport` | `bool Send(IPEndPoint endPoint, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1144 |
| `Send` | `TCPTransport` | `bool Send(IPEndPoint endPoint, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 609 |
| `Send` | `TCPTransportReal` | `void Send(IPEndPoint target, byte[] data)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1230 |
| `Send` | `UDPTransport` | `bool Send(IPEndPoint endPoint, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 470 |
| `Send` | `UDPTransportReal` | `void Send(IPEndPoint remote, byte[] data)` | `YamaEngine/Network/NetworkTransportReal.cs` | 526 |
| `Send` | `UnreliableChannel` | `void Send(byte[] data)` | `YamaEngine/Network/NetworkFramingReal.cs` | 924 |
| `Send` | `WebSocketTransport` | `bool Send(IPEndPoint endPoint, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 838 |
| `SendAck` | `UDPTransportReal` | `void SendAck(IPEndPoint remote, uint sequence)` | `YamaEngine/Network/NetworkTransportReal.cs` | 652 |
| `SendBandwidthBps` | `NetworkStats` | `double SendBandwidthBps` | `YamaEngine/Network/NetworkDebugSystem.cs` | 47 |
| `SendBandwidthHistory` | `NetworkVisualizer` | `IReadOnlyList<float> SendBandwidthHistory` | `YamaEngine/Network/NetworkDebugSystem.cs` | 716 |
| `SendBufferSize` | `NetworkConfig` | `int SendBufferSize` | `YamaEngine/Network/NetworkCoreSystem.cs` | 164 |
| `SendBufferSize` | `TransportConfig` | `int SendBufferSize` | `YamaEngine/Network/NetworkTransportLayer.cs` | 132 |
| `SendChatMessage` | `Room` | `void SendChatMessage(int senderId, string senderName, string content,` | `YamaEngine/Network/RoomSystem.cs` | 509 |
| `SendRate` | `NetworkTransportLayer` | `float SendRate` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2206 |
| `SendRateLimit` | `NetworkConfig` | `int SendRateLimit` | `YamaEngine/Network/NetworkCoreSystem.cs` | 188 |
| `SendRateLimit` | `TransportConfig` | `int SendRateLimit` | `YamaEngine/Network/NetworkTransportLayer.cs` | 174 |
| `SendReliable` | `UDPTransportReal` | `void SendReliable(IPEndPoint remote, byte[] data)` | `YamaEngine/Network/NetworkTransportReal.cs` | 550 |
| `SendRpc` | `RPCDispatcherReal` | `void SendRpc(IPEndPoint target, uint methodId, params object[] args)` | `YamaEngine/Network/NetworkRPCReal.cs` | 350 |
| `SendRpc` | `RPCDispatcherReal` | `void SendRpc(IPEndPoint target, string methodName, params object[] args)` | `YamaEngine/Network/NetworkRPCReal.cs` | 358 |
| `SendRpc` | `RpcDispatcher` | `bool SendRpc(` | `YamaEngine/Network/RPCSystem.cs` | 708 |
| `SendRpc` | `RpcDispatcher` | `bool SendRpc(` | `YamaEngine/Network/RPCSystem.cs` | 729 |
| `SendSequenced` | `UDPTransportReal` | `void SendSequenced(IPEndPoint remote, byte[] data)` | `YamaEngine/Network/NetworkTransportReal.cs` | 588 |
| `SendTime` | `RPCDispatcherReal` | `double SendTime` | `YamaEngine/Network/NetworkRPCReal.cs` | 296 |
| `SendTime` | `RpcCall` | `DateTime SendTime` | `YamaEngine/Network/RPCSystem.cs` | 488 |
| `SendTime` | `UDPTransportReal` | `double SendTime` | `YamaEngine/Network/NetworkTransportReal.cs` | 183 |
| `SendTimeTicks` | `SentPacketInfo` | `long SendTimeTicks` | `YamaEngine/Network/NetworkFramingReal.cs` | 355 |
| `SendTo` | `NetworkManager` | `bool SendTo(int connectionId, byte[] data, int length)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1743 |
| `SendTo` | `NetworkTransportLayer` | `void SendTo(IPEndPoint endpoint, byte[] data, bool reliable = false, PacketPriority priority = PacketPriority.Medium)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 874 |
| `SenderConnectionId` | `RpcCall` | `int SenderConnectionId` | `YamaEngine/Network/RPCSystem.cs` | 479 |
| `SenderId` | `ChatMessage` | `int SenderId` | `YamaEngine/Network/RoomSystem.cs` | 243 |
| `SenderName` | `ChatMessage` | `string SenderName` | `YamaEngine/Network/RoomSystem.cs` | 246 |
| `Sequence` | `NetworkPacket` | `uint Sequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 49 |
| `Sequence` | `PendingPacket` | `uint Sequence` | `YamaEngine/Network/NetworkTransportLayer.cs` | 287 |
| `Sequence` | `SyncStateSnapshot` | `uint Sequence` | `YamaEngine/Network/NetworkSynchronizer.cs` | 168 |
| `Sequence` | `UDPTransportReal` | `uint Sequence` | `YamaEngine/Network/NetworkTransportReal.cs` | 180 |
| `SequenceNumber` | `NetworkFrameHeader` | `ushort SequenceNumber` | `YamaEngine/Network/NetworkFramingReal.cs` | 106 |
| `SequenceNumber` | `RpcCall` | `ulong SequenceNumber` | `YamaEngine/Network/RPCSystem.cs` | 500 |
| `SequenceNumber` | `SentPacketInfo` | `ushort SequenceNumber` | `YamaEngine/Network/NetworkFramingReal.cs` | 349 |
| `Serialize` | `InputState` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 118 |
| `Serialize` | `NetworkMessage` | `abstract void Serialize(NetworkWriter writer)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1207 |
| `Serialize` | `NetworkVarBool` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 581 |
| `Serialize` | `NetworkVarFloat` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 484 |
| `Serialize` | `NetworkVarInt` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 545 |
| `Serialize` | `NetworkVarQuaternion` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 731 |
| `Serialize` | `NetworkVarString` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 616 |
| `Serialize` | `NetworkVarVector3` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 659 |
| `Serialize` | `NetworkVariable` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 425 |
| `Serialize` | `ReplayHeader` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 221 |
| `Serialize` | `ReplayHeader` | `byte[] Serialize()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 290 |
| `Serialize` | `ReplicatedPropertyReal` | `void Serialize(NetworkWriterReal writer)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 318 |
| `Serialize` | `RoomSettings` | `void Serialize(NetworkWriter writer)` | `YamaEngine/Network/RoomSystem.cs` | 138 |
| `SerializeDelta` | `DeltaPropertyReplicator` | `void SerializeDelta(NetworkWriter writer, float currentTime)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 888 |
| `SerializeDelta` | `DeltaSerializer` | `bool SerializeDelta(object obj, ulong objectId, NetworkWriterReal writer)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 505 |
| `SerializeFull` | `DeltaPropertyReplicator` | `void SerializeFull(NetworkWriter writer)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 925 |
| `SerializeObject` | `PropertyMetadata` | `void SerializeObject(object obj, NetworkWriterReal writer)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 369 |
| `SerializeParameter` | `RpcParameterSerializer` | `static void SerializeParameter(NetworkWriter writer, Type type, object value)` | `YamaEngine/Network/RPCSystem.cs` | 231 |
| `SerializeParameters` | `RpcParameterSerializer` | `static void SerializeParameters(NetworkWriter writer, Type[] paramTypes, object?[] args)` | `YamaEngine/Network/RPCSystem.cs` | 393 |
| `SerializeState` | `NetworkObject` | `virtual void SerializeState(NetworkWriter writer)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 367 |
| `SerializeValue` | `NetworkValueSerializer` | `static void SerializeValue(NetworkWriterReal writer, object? value, Type type)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 68 |
| `ServerConnection` | `NetworkManager` | `NetworkConnection? ServerConnection` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1732 |
| `ServerId` | `NetworkConfig` | `string ServerId` | `YamaEngine/Network/NetworkCoreSystem.cs` | 136 |
| `ServerPort` | `MatchResult` | `string MatchId, ServerAddress; public int ServerPort` | `YamaEngine/Network/NetworkMatchmaking.cs` | 30 |
| `ServerTime` | `NetworkSimulatedTime` | `float ServerTime` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 751 |
| `Set` | `TickBuffer` | `void Set(int tick, T value)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 69 |
| `SetAlwaysRelevant` | `ReplicationGraphReal` | `void SetAlwaysRelevant(ulong objectId, bool always)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 139 |
| `SetApplyStateCallback` | `ClientPredictorReal` | `void SetApplyStateCallback(Action<TState> callback)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 246 |
| `SetBandwidthBudget` | `NetworkObjectReplicator` | `void SetBandwidthBudget(int bytesPerFrame)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 874 |
| `SetBandwidthBudget` | `ReplicationPriorityQueue` | `void SetBandwidthBudget(int bytesPerFrame)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 620 |
| `SetCondition` | `ReplicatedProperty` | `void SetCondition(Func<object?, bool> condition)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 188 |
| `SetCondition` | `ReplicatedPropertyReal` | `void SetCondition(Func<object, bool> condition)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 309 |
| `SetConfig` | `SimulationConfig` | `void SetConfig(SimulationConfig config)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 369 |
| `SetConnectionRTT` | `LagCompensatorReal` | `void SetConnectionRTT(IPEndPoint connection, double rttSeconds)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 182 |
| `SetEnabled` | `SimulationConfig` | `void SetEnabled(bool enabled)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 375 |
| `SetFixedStep` | `ClientPredictorReal` | `void SetFixedStep(float dt)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 437 |
| `SetFixedStep` | `RollbackNetcodeReal` | `void SetFixedStep(float dt)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 582 |
| `SetFullSyncInterval` | `NetworkSynchronizer` | `void SetFullSyncInterval(int intervalMs)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 290 |
| `SetGlobalBudget` | `ReplicationFrequencyController` | `void SetGlobalBudget(float budgetSeconds)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1062 |
| `SetInputDelay` | `RollbackNetcodeReal` | `void SetInputDelay(int frames)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 576 |
| `SetInterestGraph` | `NetworkObjectReplicator` | `void SetInterestGraph(ReplicationGraphReal graph)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 881 |
| `SetInterval` | `ReplicationFrequencyController` | `void SetInterval(int propertyIndex, float intervalSeconds)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1056 |
| `SetLocalConnectionId` | `NetworkReplicationSystem` | `void SetLocalConnectionId(int connectionId)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 754 |
| `SetOwner` | `NetworkObject` | `void SetOwner(int connectionId)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 222 |
| `SetPlayerReady` | `Room` | `void SetPlayerReady(int playerId, bool ready)` | `YamaEngine/Network/RoomSystem.cs` | 449 |
| `SetPosition` | `NetworkReaderReal` | `void SetPosition(int position)` | `YamaEngine/Network/NetworkReaderReal.cs` | 580 |
| `SetPosition` | `NetworkWriterReal` | `void SetPosition(int position)` | `YamaEngine/Network/NetworkWriterReal.cs` | 622 |
| `SetQuantization` | `NetworkSynchronizer` | `void SetQuantization(float position, float rotation, float velocity)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 298 |
| `SetRating` | `SkillRatingSystem` | `void SetRating(string playerId, int rating)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 112 |
| `SetReady` | `NetworkLobbySystem` | `LobbyResult SetReady(string playerId, bool ready)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 858 |
| `SetRole` | `NetworkObject` | `void SetRole(NetworkRole newRole)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 212 |
| `SetServerMode` | `NetworkReplicationSystem` | `void SetServerMode(bool isServer)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 746 |
| `SetServerMode` | `NetworkSynchronizer` | `void SetServerMode(bool isServer)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 324 |
| `SetServerValue` | `NetworkVariable` | `void SetServerValue(T value)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 408 |
| `SetSimulateLatency` | `NetworkTransportLayer` | `void SetSimulateLatency(int latencyMs, int jitterMs = 0)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2174 |
| `SetSimulateLossRate` | `NetworkTransportLayer` | `void SetSimulateLossRate(float rate)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2165 |
| `SetSpawnFactory` | `NetworkObjectReplicator` | `void SetSpawnFactory(Func<ulong, string, object> factory)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 839 |
| `SetState` | `NetworkConnection` | `void SetState(ConnectionState newState)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 301 |
| `SetStateConsumer` | `NetworkSynchronizer` | `void SetStateConsumer(Action<Dictionary<uint, ObjectState>> consumer)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 316 |
| `SetStateProvider` | `NetworkSynchronizer` | `void SetStateProvider(Func<Dictionary<uint, ObjectState>> provider)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 308 |
| `SetSyncInterval` | `NetworkSynchronizer` | `void SetSyncInterval(int intervalMs)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 282 |
| `SetSyncMode` | `NetworkSynchronizer` | `void SetSyncMode(SyncMode mode)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 273 |
| `SetValue` | `ReplicatedProperty` | `void SetValue(object? newValue)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 194 |
| `SetValue` | `ReplicatedPropertyReal` | `void SetValue(T value)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 268 |
| `SetViewerPosition` | `NetworkObjectReplicator` | `void SetViewerPosition(Vector3 position)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 868 |
| `Settings` | `Room` | `RoomSettings Settings` | `YamaEngine/Network/RoomSystem.cs` | 304 |
| `ShouldDrop` | `PacketLossSimulator` | `bool ShouldDrop()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1431 |
| `ShouldDrop` | `SimulationConfig` | `bool ShouldDrop()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 406 |
| `ShouldReorder` | `PacketLossSimulator` | `bool ShouldReorder()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1450 |
| `ShouldReplicate` | `ReplicatedPropertyReal` | `bool ShouldReplicate(object connection)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 288 |
| `ShouldSync` | `NetworkVariable` | `bool ShouldSync(float currentTimeSeconds)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 417 |
| `ShouldSync` | `ReplicatedProperty` | `bool ShouldSync(float currentTimeSeconds, object? context)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 231 |
| `ShouldSyncThisFrame` | `ReplicationFrequencyController` | `bool ShouldSyncThisFrame(` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 1071 |
| `Shutdown` | `NetworkManager` | `void Shutdown()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1617 |
| `Shutdown` | `TCPTransportReal` | `void Shutdown()` | `YamaEngine/Network/NetworkTransportReal.cs` | 1375 |
| `Shutdown` | `UDPTransportReal` | `void Shutdown()` | `YamaEngine/Network/NetworkTransportReal.cs` | 957 |
| `SimulateSendDelay` | `SimulationConfig` | `float SimulateSendDelay()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 390 |
| `Simulator` | `NetworkConsole` | `NetworkConditionSimulator Simulator` | `YamaEngine/Network/NetworkDebugSystem.cs` | 474 |
| `Size` | `NetworkMessage` | `abstract int Size` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1204 |
| `SkillMatch` | `RoomManager` | `Room? SkillMatch(RoomPlayer player, string? gameMode = null,` | `YamaEngine/Network/RoomSystem.cs` | 727 |
| `SkillRating` | `PlayerMatchData` | `string PlayerId, DisplayName; public int Rank, Level, SkillRating` | `YamaEngine/Network/NetworkMatchmaking.cs` | 10 |
| `SkillRating` | `RoomPlayer` | `float SkillRating` | `YamaEngine/Network/RoomSystem.cs` | 217 |
| `Skip` | `NetworkReaderReal` | `void Skip(int count)` | `YamaEngine/Network/NetworkReaderReal.cs` | 589 |
| `Skip` | `NetworkSerializationWriter` | `void Skip(int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 488 |
| `SkipOwner` | `RpcAttribute` | `bool SkipOwner` | `YamaEngine/Network/RPCSystem.cs` | 85 |
| `SkipOwner` | `RpcMethodInfo` | `bool SkipOwner` | `YamaEngine/Network/RPCSystem.cs` | 157 |
| `SlidingWindowSize` | `TransportConfig` | `int SlidingWindowSize` | `YamaEngine/Network/NetworkTransportLayer.cs` | 153 |
| `SlowMotion` | `ReplayPlayer` | `void SlowMotion(float speed)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 680 |
| `SlowStartThreshold` | `ConnectionInfo` | `int SlowStartThreshold` | `YamaEngine/Network/NetworkTransportLayer.cs` | 258 |
| `SlowStartThreshold` | `ReliableChannel` | `int SlowStartThreshold` | `YamaEngine/Network/NetworkFramingReal.cs` | 463 |
| `Smooth` | `InterpolationConfig` | `static InterpolationConfig Smooth` | `YamaEngine/Network/NetworkInterpolator.cs` | 174 |
| `SmoothRTT` | `NetworkConnection` | `float SmoothRTT` | `YamaEngine/Network/NetworkCoreSystem.cs` | 223 |
| `SmoothRTT` | `ReliableChannel` | `float SmoothRTT` | `YamaEngine/Network/NetworkFramingReal.cs` | 445 |
| `SmoothedRTT` | `ConnectionInfo` | `float SmoothedRTT` | `YamaEngine/Network/NetworkTransportLayer.cs` | 222 |
| `SnapshotRestoreCount` | `SyncStatistics` | `int SnapshotRestoreCount` | `YamaEngine/Network/NetworkSynchronizer.cs` | 156 |
| `SnapshotSaveCount` | `SyncStatistics` | `int SnapshotSaveCount` | `YamaEngine/Network/NetworkSynchronizer.cs` | 153 |
| `SnapshotTotalBytes` | `SyncStatistics` | `long SnapshotTotalBytes` | `YamaEngine/Network/NetworkSynchronizer.cs` | 159 |
| `Spawn` | `NetworkSpawner` | `NetworkObject Spawn(string typeName, int ownerConnectionId = 0,` | `YamaEngine/Network/NetworkObjectSystem.cs` | 691 |
| `SpawnWithOwnership` | `NetworkObject` | `bool SpawnWithOwnership` | `YamaEngine/Network/NetworkObjectSystem.cs` | 139 |
| `Sprint` | `InputState` | `bool Sprint` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 90 |
| `Start` | `MatchmakingQueue` | `void Start()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 55 |
| `Start` | `NetworkDriver` | `bool Start()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1360 |
| `Start` | `NetworkReplicationSystem` | `void Start()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 764 |
| `Start` | `NetworkSynchronizer` | `void Start()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 334 |
| `Start` | `SteamTransport` | `bool Start(int port)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1141 |
| `Start` | `TCPTransport` | `bool Start(int port)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 575 |
| `Start` | `UDPTransport` | `bool Start(int port)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 441 |
| `Start` | `WebSocketTransport` | `bool Start(int port)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 820 |
| `StartClient` | `NetworkTransportLayer` | `void StartClient()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 503 |
| `StartClient` | `UDPTransportReal` | `void StartClient(string remoteHost, int remotePort)` | `YamaEngine/Network/NetworkTransportReal.cs` | 228 |
| `StartClientAsync` | `TCPTransportReal` | `async Task StartClientAsync(string host, int port)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1115 |
| `StartGame` | `NetworkLobbySystem` | `LobbyResult StartGame(string hostId, bool requireAllReady = false)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 627 |
| `StartGame` | `NetworkSessionManager` | `LobbyResult StartGame(int hostConnectionId, bool requireAllReady = false)` | `YamaEngine/Network/NetworkSessionManager.cs` | 213 |
| `StartGame` | `Room` | `void StartGame()` | `YamaEngine/Network/RoomSystem.cs` | 490 |
| `StartHost` | `NetworkManager` | `bool StartHost(int? port = null)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1574 |
| `StartProfiling` | `NetworkProfilerBridge` | `void StartProfiling()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 888 |
| `StartRecording` | `ReplayRecorder` | `void StartRecording(string replayName = "Replay")` | `YamaEngine/Network/NetworkReplaySystem.cs` | 487 |
| `StartServer` | `NetworkManager` | `bool StartServer(int? port = null)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1530 |
| `StartServer` | `NetworkTransportLayer` | `void StartServer()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 461 |
| `StartServer` | `TCPTransportReal` | `void StartServer(int port)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1054 |
| `StartServer` | `UDPTransportReal` | `void StartServer(int port)` | `YamaEngine/Network/NetworkTransportReal.cs` | 213 |
| `StartTime` | `ReplayRecorder` | `DateTime StartTime` | `YamaEngine/Network/NetworkReplaySystem.cs` | 472 |
| `State` | `ConnectionInfo` | `ConnectionState State` | `YamaEngine/Network/NetworkTransportLayer.cs` | 195 |
| `State` | `InterpolationResult` | `InterpolationState State` | `YamaEngine/Network/NetworkInterpolator.cs` | 200 |
| `State` | `LobbyPlayer` | `LobbyPlayerState State` | `YamaEngine/Network/NetworkLobbySystem.cs` | 120 |
| `State` | `LobbyRoom` | `LobbyState State` | `YamaEngine/Network/NetworkLobbySystem.cs` | 196 |
| `State` | `LobbyRoomInfo` | `LobbyState State` | `YamaEngine/Network/NetworkLobbySystem.cs` | 286 |
| `State` | `NetworkConnection` | `ConnectionState State` | `YamaEngine/Network/NetworkCoreSystem.cs` | 211 |
| `State` | `NetworkSessionManager` | `SessionState State` | `YamaEngine/Network/NetworkSessionManager.cs` | 52 |
| `State` | `ObjectInterpolator` | `InterpolationState State` | `YamaEngine/Network/NetworkInterpolator.cs` | 224 |
| `State` | `Room` | `RoomState State` | `YamaEngine/Network/RoomSystem.cs` | 295 |
| `StateHistory` | `ClientPrediction` | `StateHistoryBuffer StateHistory` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 288 |
| `StateHistoryBuffer` | `StateHistoryBuffer` | `StateHistoryBuffer(int capacity = 300)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 249 |
| `StateSnapshot` | `StateSnapshot` | `StateSnapshot(int tickNumber, Vector3 position, Vector3 rotation,` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 225 |
| `Stats` | `NetworkConsole` | `NetworkStats Stats` | `YamaEngine/Network/NetworkDebugSystem.cs` | 471 |
| `Stats` | `NetworkProfilerBridge` | `NetworkStats Stats` | `YamaEngine/Network/NetworkDebugSystem.cs` | 877 |
| `Stop` | `MatchmakingQueue` | `void Stop()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 56 |
| `Stop` | `NetworkDriver` | `void Stop()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1368 |
| `Stop` | `NetworkReplicationSystem` | `void Stop()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 779 |
| `Stop` | `NetworkSynchronizer` | `void Stop()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 350 |
| `Stop` | `NetworkTransportLayer` | `void Stop()` | `YamaEngine/Network/NetworkTransportLayer.cs` | 540 |
| `Stop` | `ReplayPlayer` | `void Stop()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 635 |
| `Stop` | `SteamTransport` | `void Stop()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1142 |
| `Stop` | `TCPTransport` | `void Stop()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 593 |
| `Stop` | `UDPTransport` | `void Stop()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 459 |
| `Stop` | `WebSocketTransport` | `void Stop()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 827 |
| `StopProfiling` | `NetworkProfilerBridge` | `void StopProfiling()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 896 |
| `StopRecording` | `ReplayRecorder` | `ReplayStream StopRecording()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 500 |
| `StopServer` | `NetworkManager` | `void StopServer()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1588 |
| `Stream` | `ReplayPlayer` | `ReplayStream? Stream` | `YamaEngine/Network/NetworkReplaySystem.cs` | 563 |
| `Stream` | `ReplayRecorder` | `ReplayStream Stream` | `YamaEngine/Network/NetworkReplaySystem.cs` | 460 |
| `Stream` | `TCPTransportReal` | `NetworkStream Stream = null!` | `YamaEngine/Network/NetworkTransportReal.cs` | 1030 |
| `SubmitScore` | `Leaderboard` | `void SubmitScore(string playerId, string displayName, int rating, Dictionary<string, int>? stats = null)` | `YamaEngine/Network/NetworkMatchmaking.cs` | 155 |
| `SyncFrequency` | `ReplicatedAttribute` | `float SyncFrequency` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 73 |
| `SyncFrequency` | `ReplicatedProperty` | `float SyncFrequency` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 143 |
| `SyncInterval` | `NetworkVariable` | `float SyncInterval` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 359 |
| `T` | `RPCDispatcherReal` | `void SendRpc<T>(` | `YamaEngine/Network/NetworkRPCReal.cs` | 376 |
| `Tags` | `NetworkConnection` | `HashSet<string> Tags` | `YamaEngine/Network/NetworkCoreSystem.cs` | 275 |
| `Tags` | `NetworkObject` | `HashSet<string> Tags` | `YamaEngine/Network/NetworkObjectSystem.cs` | 142 |
| `Tags` | `ReplayCheckpoint` | `Dictionary<string, object> Tags` | `YamaEngine/Network/NetworkReplaySystem.cs` | 170 |
| `Target` | `RPCMethodEntry` | `object? Target` | `YamaEngine/Network/NetworkRPCReal.cs` | 69 |
| `Target` | `ReplicationEntry` | `System.Net.IPEndPoint? Target` | `YamaEngine/Network/NetworkReplicationReal.cs` | 605 |
| `Target` | `RpcAttribute` | `RpcTarget Target` | `YamaEngine/Network/RPCSystem.cs` | 76 |
| `Target` | `RpcCall` | `RpcTarget Target` | `YamaEngine/Network/RPCSystem.cs` | 482 |
| `Target` | `RpcMethodInfo` | `RpcTarget Target` | `YamaEngine/Network/RPCSystem.cs` | 150 |
| `TargetConnectionId` | `RpcCall` | `int TargetConnectionId` | `YamaEngine/Network/RPCSystem.cs` | 476 |
| `TargetResolver` | `RpcDispatcher` | `Func<uint, object?>? TargetResolver` | `YamaEngine/Network/RPCSystem.cs` | 680 |
| `TeamCount` | `RoomSettings` | `int TeamCount` | `YamaEngine/Network/RoomSystem.cs` | 106 |
| `TeamId` | `RoomPlayer` | `int TeamId` | `YamaEngine/Network/RoomSystem.cs` | 199 |
| `TeamSize` | `MatchConfig` | `int TeamSize = 0; public bool HasBots, AllowLateJoin` | `YamaEngine/Network/NetworkMatchmaking.cs` | 21 |
| `Threshold` | `NetworkPropertyAttribute` | `float Threshold` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 61 |
| `Threshold` | `ReplicationConditions` | `static ReplicationConditionPredicate Threshold(float threshold)` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 293 |
| `Tick` | `TickBuffer` | `int Tick` | `YamaEngine/Network/NetworkPredictionReal.cs` | 36 |
| `TickBuffer` | `TickBuffer` | `TickBuffer(int capacity = 256)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 59 |
| `TickNumber` | `InputState` | `int TickNumber` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 78 |
| `TickNumber` | `NetworkTick` | `int TickNumber` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 37 |
| `TickNumber` | `StateSnapshot` | `int TickNumber` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 211 |
| `TickReplication` | `NetworkObjectReplicator` | `void TickReplication(double dt)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 901 |
| `TimeLimit` | `MatchConfig` | `int TimeLimit = 600, ScoreLimit = 100` | `YamaEngine/Network/NetworkMatchmaking.cs` | 23 |
| `TimeOffset` | `InterpolationConfig` | `long TimeOffset` | `YamaEngine/Network/NetworkInterpolator.cs` | 159 |
| `TimeOffset` | `NetworkSimulatedTime` | `float TimeOffset` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 757 |
| `TimeWindow` | `NetworkSimulatedTime` | `float TimeWindow` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 760 |
| `TimeoutMs` | `FragmentationManager` | `int TimeoutMs` | `YamaEngine/Network/NetworkFramingReal.cs` | 1169 |
| `Timestamp` | `ChatMessage` | `DateTime Timestamp` | `YamaEngine/Network/RoomSystem.cs` | 255 |
| `Timestamp` | `InputState` | `float Timestamp` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 99 |
| `Timestamp` | `LogEntry` | `DateTime Timestamp` | `YamaEngine/Network/NetworkDebugSystem.cs` | 204 |
| `Timestamp` | `NetworkFrameHeader` | `long Timestamp` | `YamaEngine/Network/NetworkFramingReal.cs` | 97 |
| `Timestamp` | `NetworkPacket` | `long Timestamp` | `YamaEngine/Network/NetworkTransportLayer.cs` | 63 |
| `Timestamp` | `NetworkTick` | `float Timestamp` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 40 |
| `Timestamp` | `PropertyUpdate` | `long Timestamp` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1949 |
| `Timestamp` | `ReplayCheckpoint` | `float Timestamp` | `YamaEngine/Network/NetworkReplaySystem.cs` | 158 |
| `Timestamp` | `ReplayEvent` | `float Timestamp` | `YamaEngine/Network/NetworkReplaySystem.cs` | 127 |
| `Timestamp` | `ReplayFrameData` | `float Timestamp` | `YamaEngine/Network/NetworkReplaySystem.cs` | 37 |
| `Timestamp` | `StateSnapshot` | `float Timestamp` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 223 |
| `Timestamp` | `SyncStateSnapshot` | `long Timestamp` | `YamaEngine/Network/NetworkSynchronizer.cs` | 171 |
| `Timestamp` | `TransportReceivedPacket` | `DateTime Timestamp` | `YamaEngine/Network/NetworkCoreSystem.cs` | 420 |
| `TimestampUtc` | `LobbyEventArgs` | `DateTime TimestampUtc` | `YamaEngine/Network/NetworkLobbySystem.cs` | 304 |
| `TimestampUtc` | `PlayerLeftEventArgs` | `DateTime TimestampUtc` | `YamaEngine/Network/NetworkLobbySystem.cs` | 333 |
| `Title` | `LeaderboardEntry` | `float WinRate; public string Title` | `YamaEngine/Network/NetworkMatchmaking.cs` | 40 |
| `ToArray` | `BitWriter` | `byte[] ToArray()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1108 |
| `ToArray` | `NetworkSerializationWriter` | `byte[] ToArray()` | `YamaEngine/Network/NetworkSerializationReal.cs` | 56 |
| `ToArray` | `NetworkWriter` | `byte[] ToArray()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 407 |
| `ToArray` | `NetworkWriterReal` | `byte[] ToArray()` | `YamaEngine/Network/NetworkWriterReal.cs` | 593 |
| `ToInfo` | `LobbyRoom` | `LobbyRoomInfo ToInfo()` | `YamaEngine/Network/NetworkLobbySystem.cs` | 259 |
| `ToString` | `LobbyPlayer` | `override string ToString()` | `YamaEngine/Network/NetworkLobbySystem.cs` | 168 |
| `ToString` | `LobbyRoom` | `override string ToString()` | `YamaEngine/Network/NetworkLobbySystem.cs` | 274 |
| `ToString` | `LogEntry` | `override string ToString()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 219 |
| `ToString` | `NetworkManager` | `override string ToString()` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1887 |
| `ToString` | `NetworkObject` | `override string ToString()` | `YamaEngine/Network/NetworkObjectSystem.cs` | 403 |
| `ToString` | `Room` | `override string ToString()` | `YamaEngine/Network/RoomSystem.cs` | 524 |
| `ToggleCameraMode` | `ReplayViewer` | `void ToggleCameraMode()` | `YamaEngine/Network/NetworkReplaySystem.cs` | 770 |
| `TotalBits` | `BitPacker` | `int TotalBits` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 62 |
| `TotalBits` | `BitWriter` | `int TotalBits` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1030 |
| `TotalBytes` | `RpcCallStats` | `long TotalBytes` | `YamaEngine/Network/RPCSystem.cs` | 936 |
| `TotalBytesReceived` | `NetworkTransportLayer` | `long TotalBytesReceived` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2191 |
| `TotalBytesReceived` | `RPCDispatcherReal` | `long TotalBytesReceived` | `YamaEngine/Network/NetworkRPCReal.cs` | 324 |
| `TotalBytesReceived` | `RpcDispatcher` | `long TotalBytesReceived` | `YamaEngine/Network/RPCSystem.cs` | 664 |
| `TotalBytesSent` | `NetworkObjectReplicator` | `long TotalBytesSent` | `YamaEngine/Network/NetworkReplicationReal.cs` | 790 |
| `TotalBytesSent` | `NetworkTransportLayer` | `long TotalBytesSent` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2186 |
| `TotalBytesSent` | `RPCDispatcherReal` | `long TotalBytesSent` | `YamaEngine/Network/NetworkRPCReal.cs` | 321 |
| `TotalBytesSent` | `RpcDispatcher` | `long TotalBytesSent` | `YamaEngine/Network/RPCSystem.cs` | 662 |
| `TotalBytesSynced` | `NetworkReplicationSystem` | `long TotalBytesSynced` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1874 |
| `TotalCallsReceived` | `RPCDispatcherReal` | `long TotalCallsReceived` | `YamaEngine/Network/NetworkRPCReal.cs` | 318 |
| `TotalCallsReceived` | `RpcDispatcher` | `long TotalCallsReceived` | `YamaEngine/Network/RPCSystem.cs` | 660 |
| `TotalCallsSent` | `RPCDispatcherReal` | `long TotalCallsSent` | `YamaEngine/Network/NetworkRPCReal.cs` | 315 |
| `TotalCallsSent` | `RpcDispatcher` | `long TotalCallsSent` | `YamaEngine/Network/RPCSystem.cs` | 658 |
| `TotalCount` | `NetMessageQueue` | `int TotalCount` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1235 |
| `TotalDataSize` | `ReplayHeader` | `long TotalDataSize` | `YamaEngine/Network/NetworkReplaySystem.cs` | 263 |
| `TotalDestroyed` | `NetworkObjectManager` | `long TotalDestroyed` | `YamaEngine/Network/NetworkObjectSystem.cs` | 442 |
| `TotalDuration` | `ReplayPlayer` | `float TotalDuration` | `YamaEngine/Network/NetworkReplaySystem.cs` | 588 |
| `TotalErrors` | `RpcDispatcher` | `long TotalErrors` | `YamaEngine/Network/RPCSystem.cs` | 666 |
| `TotalEstimatedSize` | `DeltaPropertyReplicator` | `int TotalEstimatedSize` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 831 |
| `TotalFragments` | `FragmentSendInfo` | `ushort TotalFragments` | `YamaEngine/Network/NetworkFramingReal.cs` | 1094 |
| `TotalFragments` | `MessageFragmenter` | `int TotalFragments` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 722 |
| `TotalFragments` | `ReassemblyBuffer` | `int TotalFragments` | `YamaEngine/Network/NetworkFramingReal.cs` | 1118 |
| `TotalFragments` | `UDPTransportReal` | `int TotalFragments` | `YamaEngine/Network/NetworkTransportReal.cs` | 191 |
| `TotalFrames` | `ReplayHeader` | `int TotalFrames` | `YamaEngine/Network/NetworkReplaySystem.cs` | 212 |
| `TotalFrames` | `ReplayPlayer` | `int TotalFrames` | `YamaEngine/Network/NetworkReplaySystem.cs` | 591 |
| `TotalLatencyMs` | `RPCStats` | `double TotalLatencyMs` | `YamaEngine/Network/NetworkRPCReal.cs` | 695 |
| `TotalMessageSize` | `ReassemblyBuffer` | `int TotalMessageSize` | `YamaEngine/Network/NetworkFramingReal.cs` | 1130 |
| `TotalObjectsDespawned` | `NetworkReplicationSystem` | `long TotalObjectsDespawned` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1872 |
| `TotalObjectsSpawned` | `NetworkReplicationSystem` | `long TotalObjectsSpawned` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1871 |
| `TotalObjectsSynced` | `NetworkObjectReplicator` | `long TotalObjectsSynced` | `YamaEngine/Network/NetworkReplicationReal.cs` | 791 |
| `TotalPacketsReceived` | `NetworkTransportLayer` | `long TotalPacketsReceived` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2201 |
| `TotalPacketsSent` | `NetworkTransportLayer` | `long TotalPacketsSent` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2196 |
| `TotalPooled` | `NetworkSpawner` | `long TotalPooled` | `YamaEngine/Network/NetworkObjectSystem.cs` | 649 |
| `TotalPropertyUpdates` | `NetworkReplicationSystem` | `long TotalPropertyUpdates` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1873 |
| `TotalRecycled` | `NetworkSpawner` | `long TotalRecycled` | `YamaEngine/Network/NetworkObjectSystem.cs` | 651 |
| `TotalSize` | `NetworkFrame` | `int TotalSize` | `YamaEngine/Network/NetworkFramingReal.cs` | 148 |
| `TotalSpawned` | `NetworkObjectManager` | `long TotalSpawned` | `YamaEngine/Network/NetworkObjectSystem.cs` | 440 |
| `TotalSpawned` | `NetworkSpawner` | `long TotalSpawned` | `YamaEngine/Network/NetworkObjectSystem.cs` | 647 |
| `Transport` | `NetworkDriver` | `ITransportLayer? Transport` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1330 |
| `TriggerCorrection` | `NetworkInterpolator` | `void TriggerCorrection(uint objectId, System.Numerics.Vector3 targetPos,` | `YamaEngine/Network/NetworkInterpolator.cs` | 917 |
| `TriggerCorrection` | `ObjectInterpolator` | `void TriggerCorrection(System.Numerics.Vector3 targetPos, System.Numerics.Quaternion targetRot)` | `YamaEngine/Network/NetworkInterpolator.cs` | 576 |
| `TryConsume` | `BandwidthThrottler` | `bool TryConsume(int bytes)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1501 |
| `TryDequeue` | `JitterBuffer` | `bool TryDequeue(float currentTime, out T data)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 693 |
| `TryDequeue` | `NetMessageQueue` | `bool TryDequeue(out NetworkMessage message, out int connectionId)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1268 |
| `TryDequeue` | `ReplicationPriorityQueue` | `bool TryDequeue(out ReplicationEntry entry)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 654 |
| `TryGet` | `TickBuffer` | `bool TryGet(int tick, out T value)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 84 |
| `TryGetChecksum` | `RollbackNetcodeReal` | `bool TryGetChecksum(int tick, out uint checksum)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 808 |
| `TryGetInput` | `ClientPredictorReal` | `bool TryGetInput(int tick, out TInput input)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 451 |
| `TryGetInputs` | `RollbackNetcodeReal` | `bool TryGetInputs(int tick, out TInput[] inputs)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 843 |
| `TryGetLatest` | `InterpolationBuffer` | `bool TryGetLatest(out Vector3 position, out Quaternion rotation)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 881 |
| `TryGetMethod` | `RPCRegistryReal` | `bool TryGetMethod(uint methodId, out RPCMethodEntry? entry)` | `YamaEngine/Network/NetworkRPCReal.cs` | 209 |
| `TryGetObject` | `NetworkObjectReplicator` | `bool TryGetObject(ulong objectId, out object? obj)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 830 |
| `TryGetPlayer` | `LobbyRoom` | `bool TryGetPlayer(string playerId, out LobbyPlayer? player)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 236 |
| `TryGetPlayer` | `NetworkLobbySystem` | `bool TryGetPlayer(string playerId, out LobbyPlayer? player)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 730 |
| `TryGetPlayerRoom` | `NetworkLobbySystem` | `bool TryGetPlayerRoom(string playerId, out LobbyRoom? room)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 721 |
| `TryGetPlayerState` | `LagCompensatorReal` | `bool TryGetPlayerState(ulong playerId, int tick, out PlayerSnapshot snapshot)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 624 |
| `TryGetPredictedState` | `ClientPredictorReal` | `bool TryGetPredictedState(int tick, out TState state)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 445 |
| `TryGetRewindState` | `LagCompensatorReal` | `bool TryGetRewindState(ulong playerId, out PlayerSnapshot snapshot)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 294 |
| `TryGetRoom` | `NetworkLobbySystem` | `bool TryGetRoom(string roomId, out LobbyRoom? room)` | `YamaEngine/Network/NetworkLobbySystem.cs` | 717 |
| `TryGetState` | `RollbackNetcodeReal` | `bool TryGetState(int tick, out TGameState state)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 837 |
| `TryReceive` | `NetworkTransportLayer` | `bool TryReceive(out NetworkPacket packet)` | `YamaEngine/Network/NetworkTransportLayer.cs` | 2134 |
| `TrySetTime` | `NetworkSimulatedTime` | `bool TrySetTime(float newTime)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 798 |
| `Type` | `ChatMessage` | `ChatMessageType Type` | `YamaEngine/Network/RoomSystem.cs` | 240 |
| `Type` | `NetworkObjectMetadata` | `Type Type` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 175 |
| `Type` | `NetworkPacket` | `PacketType Type` | `YamaEngine/Network/NetworkTransportLayer.cs` | 55 |
| `Type` | `PendingPacket` | `PacketType Type` | `YamaEngine/Network/NetworkTransportLayer.cs` | 302 |
| `TypeId` | `NetworkObjectAttribute` | `ushort TypeId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 78 |
| `TypeId` | `NetworkObjectBase` | `abstract ushort TypeId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 131 |
| `TypeId` | `NetworkObjectMetadata` | `ushort TypeId` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 178 |
| `TypeId` | `ObjectState` | `ushort TypeId` | `YamaEngine/Network/NetworkSynchronizer.cs` | 75 |
| `TypeName` | `NetworkObject` | `virtual string TypeName` | `YamaEngine/Network/NetworkObjectSystem.cs` | 87 |
| `TypeName` | `ObjectSnapshot` | `string TypeName` | `YamaEngine/Network/NetworkReplaySystem.cs` | 86 |
| `UDPTransportReal` | `UDPTransportReal` | `UDPTransportReal(bool useLossSimulation = false)` | `YamaEngine/Network/NetworkTransportReal.cs` | 202 |
| `UnackedPackets` | `ConnectionInfo` | `Dictionary<uint, PendingPacket> UnackedPackets` | `YamaEngine/Network/NetworkTransportLayer.cs` | 249 |
| `UnbanIP` | `NetworkManager` | `void UnbanIP(string ipAddress)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1690 |
| `Unlock` | `Room` | `void Unlock()` | `YamaEngine/Network/RoomSystem.cs` | 479 |
| `Unregister` | `NetworkInterpolator` | `void Unregister(uint objectId)` | `YamaEngine/Network/NetworkInterpolator.cs` | 846 |
| `Unregister` | `NetworkObjectManager` | `void Unregister(NetworkObject obj)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 486 |
| `Unregister` | `RpcConditionRegistry` | `static void Unregister(string name)` | `YamaEngine/Network/RPCSystem.cs` | 439 |
| `UnregisterFactory` | `NetworkSpawner` | `void UnregisterFactory(string typeName)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 675 |
| `UnregisterMethod` | `RpcRegistry` | `void UnregisterMethod(string fullName)` | `YamaEngine/Network/RPCSystem.cs` | 593 |
| `UnregisterObject` | `NetworkObjectReplicator` | `void UnregisterObject(ulong objectId)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 817 |
| `UnregisterPlayer` | `LagCompensatorReal` | `void UnregisterPlayer(ulong playerId)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 171 |
| `UnregisterType` | `RpcRegistry` | `void UnregisterType(Type type)` | `YamaEngine/Network/RPCSystem.cs` | 580 |
| `Update` | `NetworkConsole` | `void Update(float deltaTime)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 691 |
| `Update` | `NetworkManager` | `void Update(float deltaTime)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 1785 |
| `Update` | `NetworkObject` | `virtual void Update(float deltaTime)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 351 |
| `Update` | `NetworkSessionManager` | `void Update(float deltaTime)` | `YamaEngine/Network/NetworkSessionManager.cs` | 250 |
| `Update` | `ReplayPlayer` | `void Update(float deltaTime)` | `YamaEngine/Network/NetworkReplaySystem.cs` | 683 |
| `Update` | `SmoothingMode` | `void Update(float deltaTime)` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 594 |
| `Update` | `TCPTransportReal` | `void Update(double dt)` | `YamaEngine/Network/NetworkTransportReal.cs` | 1283 |
| `Update` | `UDPTransportReal` | `void Update(double dt)` | `YamaEngine/Network/NetworkTransportReal.cs` | 818 |
| `UpdateAll` | `NetworkInterpolator` | `void UpdateAll()` | `YamaEngine/Network/NetworkInterpolator.cs` | 901 |
| `UpdateAll` | `NetworkObjectManager` | `void UpdateAll(float deltaTime)` | `YamaEngine/Network/NetworkObjectSystem.cs` | 579 |
| `UpdateBandwidthSample` | `NetworkStats` | `void UpdateBandwidthSample()` | `YamaEngine/Network/NetworkDebugSystem.cs` | 135 |
| `UpdateConnection` | `ReplicationGraphReal` | `void UpdateConnection(IPEndPoint endpoint, Vector3 position, float viewRadius)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 96 |
| `UpdateObjectPosition` | `ReplicationGraphReal` | `void UpdateObjectPosition(ulong objectId, Vector3 position)` | `YamaEngine/Network/ReplicationGraphReal.cs` | 132 |
| `UpdateObjectState` | `NetworkSynchronizer` | `void UpdateObjectState(uint objectId, ObjectState state)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 361 |
| `UpdateObjectStates` | `NetworkSynchronizer` | `void UpdateObjectStates(Dictionary<uint, ObjectState> states)` | `YamaEngine/Network/NetworkSynchronizer.cs` | 373 |
| `UpdatePacketLoss` | `NetworkConnection` | `void UpdatePacketLoss(int lostPackets, int totalPackets)` | `YamaEngine/Network/NetworkCoreSystem.cs` | 327 |
| `UpdateSend` | `ReliableChannel` | `List<NetworkFrame> UpdateSend(long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 493 |
| `UpdateSend` | `SequencedChannel` | `List<NetworkFrame> UpdateSend(long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 1021 |
| `UpdateSend` | `UnreliableChannel` | `List<NetworkFrame> UpdateSend(long currentTicks)` | `YamaEngine/Network/NetworkFramingReal.cs` | 941 |
| `UseAsyncIO` | `NetworkConfig` | `bool UseAsyncIO` | `YamaEngine/Network/NetworkCoreSystem.cs` | 175 |
| `UsedBandwidth` | `ReplicationPriorityQueue` | `int UsedBandwidth` | `YamaEngine/Network/NetworkReplicationReal.cs` | 629 |
| `UsedForRTTSample` | `SentPacketInfo` | `bool UsedForRTTSample` | `YamaEngine/Network/NetworkFramingReal.cs` | 364 |
| `UserData` | `NetworkConnection` | `Dictionary<string, object> UserData` | `YamaEngine/Network/NetworkCoreSystem.cs` | 269 |
| `Value` | `NetworkVarBool` | `bool Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 560 |
| `Value` | `NetworkVarFloat` | `float Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 456 |
| `Value` | `NetworkVarInt` | `int Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 524 |
| `Value` | `NetworkVarQuaternion` | `Quaternion Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 703 |
| `Value` | `NetworkVarString` | `string Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 596 |
| `Value` | `NetworkVarVector3` | `Vector3 Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 632 |
| `Value` | `NetworkVariable` | `T Value` | `YamaEngine/Network/PropertyReplicationSystem.cs` | 337 |
| `Value` | `PropertyUpdate` | `object? Value` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 1948 |
| `Value` | `ReplicatedPropertyReal` | `T Value` | `YamaEngine/Network/NetworkReplicationReal.cs` | 230 |
| `Value` | `TickBuffer` | `T Value` | `YamaEngine/Network/NetworkPredictionReal.cs` | 37 |
| `ValuesEqual` | `NetworkValueSerializer` | `static bool ValuesEqual(object? a, object? b, Type type, float threshold = 0f)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 156 |
| `Velocity` | `ClientPrediction` | `Vector3 Velocity` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 297 |
| `Velocity` | `ObjectState` | `System.Numerics.Vector3 Velocity` | `YamaEngine/Network/NetworkSynchronizer.cs` | 90 |
| `Velocity` | `PlayerSnapshot` | `Vector3 Velocity` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 40 |
| `Velocity` | `StateSnapshot` | `Vector3 Velocity` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 220 |
| `Velocity` | `TimedSample` | `System.Numerics.Vector3 Velocity` | `YamaEngine/Network/NetworkInterpolator.cs` | 89 |
| `Verify` | `NetworkCRC32` | `static bool Verify(NetworkReader reader, byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 528 |
| `VerifyCRC32` | `CRC32Utility` | `static bool VerifyCRC32(byte[] data, int offset, int count, uint expectedCRC)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 995 |
| `VerifyCRC32` | `CRC32Utility` | `static bool VerifyCRC32(ReadOnlySpan<byte> data, uint expectedCRC)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1002 |
| `VerifyChecksums` | `RollbackNetcodeReal` | `bool VerifyChecksums(int tickA, int tickB)` | `YamaEngine/Network/NetworkPredictionReal.cs` | 816 |
| `VerifyMethodId` | `RPCRegistryReal` | `static bool VerifyMethodId(string methodName, Type[] paramTypes, uint expectedId)` | `YamaEngine/Network/NetworkRPCReal.cs` | 262 |
| `Version` | `ReplayHeader` | `const int Version = 1` | `YamaEngine/Network/NetworkReplaySystem.cs` | 197 |
| `ViewRadius` | `ReplicationConnectionView` | `float ViewRadius` | `YamaEngine/Network/ReplicationGraphReal.cs` | 31 |
| `Visibility` | `Room` | `RoomVisibility Visibility` | `YamaEngine/Network/RoomSystem.cs` | 298 |
| `Visualizer` | `NetworkProfilerBridge` | `NetworkVisualizer Visualizer` | `YamaEngine/Network/NetworkDebugSystem.cs` | 880 |
| `Warning` | `LogEntry` | `void Warning(string category, string message, int connId = 0)` | `YamaEngine/Network/NetworkDebugSystem.cs` | 234 |
| `WorldTime` | `SyncStateSnapshot` | `double WorldTime` | `YamaEngine/Network/NetworkSynchronizer.cs` | 174 |
| `Write` | `VarInt` | `static void Write(NetworkWriter writer, uint value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 298 |
| `WriteBit` | `NetworkSerializationWriter` | `void WriteBit(bool value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 375 |
| `WriteBit` | `NetworkWriterReal` | `void WriteBit(bool value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 323 |
| `WriteBits` | `NetworkSerializationWriter` | `void WriteBits(uint value, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 354 |
| `WriteBits` | `NetworkWriterReal` | `void WriteBits(uint value, int bitCount)` | `YamaEngine/Network/NetworkWriterReal.cs` | 339 |
| `WriteBitsPacked` | `NetworkWriterReal` | `void WriteBitsPacked(uint value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 364 |
| `WriteBitsPackedSigned` | `NetworkWriterReal` | `void WriteBitsPackedSigned(int value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 385 |
| `WriteBool` | `BitPacker` | `void WriteBool(bool value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 84 |
| `WriteBool` | `BitWriter` | `void WriteBool(bool value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1042 |
| `WriteBool` | `NetworkSerializationWriter` | `void WriteBool(bool value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 194 |
| `WriteBool` | `NetworkWriter` | `void WriteBool(bool value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 332 |
| `WriteBool` | `NetworkWriterReal` | `void WriteBool(bool value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 120 |
| `WriteByte` | `NetworkSerializationWriter` | `void WriteByte(byte value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 106 |
| `WriteByte` | `NetworkWriter` | `void WriteByte(byte value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 269 |
| `WriteByte` | `NetworkWriterReal` | `void WriteByte(byte value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 104 |
| `WriteByteArray` | `NetworkWriter` | `void WriteByteArray(byte[] data)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 396 |
| `WriteBytes` | `BitPacker` | `void WriteBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 152 |
| `WriteBytes` | `NetworkSerializationWriter` | `void WriteBytes(byte[] data)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 296 |
| `WriteBytes` | `NetworkSerializationWriter` | `void WriteBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 308 |
| `WriteBytes` | `NetworkWriter` | `void WriteBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 276 |
| `WriteBytes` | `NetworkWriter` | `void WriteBytes(byte[] data)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 351 |
| `WriteBytes` | `NetworkWriterReal` | `void WriteBytes(byte[] data)` | `YamaEngine/Network/NetworkWriterReal.cs` | 209 |
| `WriteBytes` | `NetworkWriterReal` | `void WriteBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkWriterReal.cs` | 221 |
| `WriteBytesRaw` | `NetworkWriterReal` | `void WriteBytesRaw(byte[] data)` | `YamaEngine/Network/NetworkWriterReal.cs` | 229 |
| `WriteColor` | `NetworkSerializationWriter` | `void WriteColor(byte r, byte g, byte b, byte a)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 274 |
| `WriteColor` | `NetworkSerializationWriter` | `void WriteColor(Vector4 color)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 284 |
| `WriteColor` | `NetworkWriterReal` | `void WriteColor(Vector4 color)` | `YamaEngine/Network/NetworkWriterReal.cs` | 309 |
| `WriteCompressedQuaternion` | `NetworkWriterReal` | `void WriteCompressedQuaternion(Quaternion q)` | `YamaEngine/Network/NetworkWriterReal.cs` | 458 |
| `WriteCompressedRotation` | `NetworkWriterReal` | `void WriteCompressedRotation(Quaternion q)` | `YamaEngine/Network/NetworkWriterReal.cs` | 507 |
| `WriteDouble` | `NetworkSerializationWriter` | `void WriteDouble(double value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 185 |
| `WriteDouble` | `NetworkWriter` | `void WriteDouble(double value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 324 |
| `WriteDouble` | `NetworkWriterReal` | `void WriteDouble(double value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 191 |
| `WriteFixedBytes` | `NetworkSerializationWriter` | `void WriteFixedBytes(byte[] data, int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 315 |
| `WriteFixedString` | `NetworkSerializationWriter` | `void WriteFixedString(string value, int fixedByteLength)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 215 |
| `WriteFloat` | `BitPacker` | `void WriteFloat(float value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 138 |
| `WriteFloat` | `NetworkSerializationWriter` | `void WriteFloat(float value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 176 |
| `WriteFloat` | `NetworkWriter` | `void WriteFloat(float value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 252 |
| `WriteFloat` | `NetworkWriterReal` | `void WriteFloat(float value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 182 |
| `WriteFrame` | `FrameCodec` | `static byte[] WriteFrame(NetworkFrame frame)` | `YamaEngine/Network/NetworkFramingReal.cs` | 176 |
| `WriteInt` | `BitPacker` | `void WriteInt(int value, int bits)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 112 |
| `WriteInt` | `BitWriter` | `void WriteInt(int value, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1070 |
| `WriteInt` | `NetworkWriter` | `void WriteInt(int value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 248 |
| `WriteInt16` | `NetworkSerializationWriter` | `void WriteInt16(short value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 131 |
| `WriteInt16` | `NetworkWriter` | `void WriteInt16(short value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 300 |
| `WriteInt16` | `NetworkWriterReal` | `void WriteInt16(short value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 128 |
| `WriteInt16BE` | `NetworkSerializationWriter` | `void WriteInt16BE(short value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 413 |
| `WriteInt32` | `NetworkSerializationWriter` | `void WriteInt32(int value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 149 |
| `WriteInt32` | `NetworkWriter` | `void WriteInt32(int value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 284 |
| `WriteInt32` | `NetworkWriterReal` | `void WriteInt32(int value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 146 |
| `WriteInt32At` | `NetworkSerializationWriter` | `void WriteInt32At(int offset, int value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 496 |
| `WriteInt32At` | `NetworkWriterReal` | `void WriteInt32At(int offset, int value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 628 |
| `WriteInt32BE` | `NetworkSerializationWriter` | `void WriteInt32BE(int value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 431 |
| `WriteInt64` | `NetworkSerializationWriter` | `void WriteInt64(long value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 167 |
| `WriteInt64` | `NetworkWriterReal` | `void WriteInt64(long value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 164 |
| `WriteInt64BE` | `NetworkSerializationWriter` | `void WriteInt64BE(long value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 449 |
| `WriteLong` | `NetworkWriter` | `void WriteLong(long value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 253 |
| `WriteLong` | `VarInt` | `static void WriteLong(NetworkWriter writer, ulong value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 340 |
| `WriteMatrix4x4` | `NetworkWriterReal` | `void WriteMatrix4x4(Matrix4x4 m)` | `YamaEngine/Network/NetworkWriterReal.cs` | 299 |
| `WritePadToByte` | `BitPacker` | `void WritePadToByte()` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 144 |
| `WriteQuantizedFloat` | `BitPacker` | `void WriteQuantizedFloat(float value, float min, float max, int bits)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 128 |
| `WriteQuantizedFloat` | `BitWriter` | `void WriteQuantizedFloat(float value, float min, float max, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1076 |
| `WriteQuantizedFloat` | `NetworkWriterReal` | `void WriteQuantizedFloat(float value, float min, float max, int bitCount)` | `YamaEngine/Network/NetworkWriterReal.cs` | 415 |
| `WriteQuantizedQuaternion` | `FloatQuantizationUtility` | `static void WriteQuantizedQuaternion(NetworkSerializationWriter writer, Quaternion q, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 852 |
| `WriteQuantizedVector3` | `FloatQuantizationUtility` | `static void WriteQuantizedVector3(NetworkSerializationWriter writer, Vector3 v, float min, float max, int bitsPerComponent)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 761 |
| `WriteQuantizedVector3` | `NetworkWriterReal` | `void WriteQuantizedVector3(Vector3 value, Vector3 min, Vector3 max, int bitsPerComponent)` | `YamaEngine/Network/NetworkWriterReal.cs` | 442 |
| `WriteQuaternion` | `NetworkSerializationWriter` | `void WriteQuaternion(Quaternion q)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 264 |
| `WriteQuaternion` | `NetworkWriter` | `void WriteQuaternion(System.Numerics.Quaternion value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 388 |
| `WriteQuaternion` | `NetworkWriterReal` | `void WriteQuaternion(Quaternion q)` | `YamaEngine/Network/NetworkWriterReal.cs` | 289 |
| `WriteRawBytes` | `BitWriter` | `void WriteRawBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1091 |
| `WriteRawBytes` | `NetworkSerializationWriter` | `void WriteRawBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 330 |
| `WriteRawBytes` | `NetworkSerializationWriter` | `void WriteRawBytes(ReadOnlySpan<byte> data)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 340 |
| `WriteRawBytes` | `NetworkWriterReal` | `void WriteRawBytes(ReadOnlySpan<byte> data)` | `YamaEngine/Network/NetworkWriterReal.cs` | 237 |
| `WriteRawBytes` | `NetworkWriterReal` | `void WriteRawBytes(byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkWriterReal.cs` | 247 |
| `WriteSByte` | `NetworkSerializationWriter` | `void WriteSByte(sbyte value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 114 |
| `WriteSByte` | `NetworkWriter` | `void WriteSByte(sbyte value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 355 |
| `WriteSByte` | `NetworkWriterReal` | `void WriteSByte(sbyte value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 112 |
| `WriteShort` | `NetworkWriter` | `void WriteShort(short value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 250 |
| `WriteSigned` | `VarInt` | `static void WriteSigned(NetworkWriter writer, int value)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 327 |
| `WriteSignedVarInt` | `VarIntUtility` | `static void WriteSignedVarInt(NetworkSerializationWriter writer, int value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 586 |
| `WriteSignedVarInt64` | `VarIntUtility` | `static void WriteSignedVarInt64(NetworkSerializationWriter writer, long value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 639 |
| `WriteSingle` | `NetworkWriter` | `void WriteSingle(float value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 316 |
| `WriteString` | `NetworkSerializationWriter` | `void WriteString(string value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 203 |
| `WriteString` | `NetworkWriter` | `void WriteString(string value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 337 |
| `WriteString` | `NetworkWriterReal` | `void WriteString(string value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 199 |
| `WriteToWriter` | `NetworkCRC32` | `static void WriteToWriter(NetworkWriter writer, byte[] data, int offset, int count)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 521 |
| `WriteTransform` | `NetworkWriter` | `void WriteTransform(NumericTransform value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 368 |
| `WriteUInt` | `BitPacker` | `void WriteUInt(uint value, int bits)` | `YamaEngine/Network/NetworkSerializationSystem.cs` | 95 |
| `WriteUInt` | `BitWriter` | `void WriteUInt(uint value, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 1053 |
| `WriteUInt` | `NetworkWriter` | `void WriteUInt(uint value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 249 |
| `WriteUInt16` | `NetworkSerializationWriter` | `void WriteUInt16(ushort value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 122 |
| `WriteUInt16` | `NetworkWriter` | `void WriteUInt16(ushort value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 308 |
| `WriteUInt16` | `NetworkWriterReal` | `void WriteUInt16(ushort value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 137 |
| `WriteUInt16BE` | `NetworkSerializationWriter` | `void WriteUInt16BE(ushort value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 404 |
| `WriteUInt32` | `NetworkSerializationWriter` | `void WriteUInt32(uint value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 140 |
| `WriteUInt32` | `NetworkWriter` | `void WriteUInt32(uint value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 292 |
| `WriteUInt32` | `NetworkWriterReal` | `void WriteUInt32(uint value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 155 |
| `WriteUInt32BE` | `NetworkSerializationWriter` | `void WriteUInt32BE(uint value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 422 |
| `WriteUInt64` | `NetworkSerializationWriter` | `void WriteUInt64(ulong value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 158 |
| `WriteUInt64` | `NetworkWriterReal` | `void WriteUInt64(ulong value)` | `YamaEngine/Network/NetworkWriterReal.cs` | 173 |
| `WriteUInt64BE` | `NetworkSerializationWriter` | `void WriteUInt64BE(ulong value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 440 |
| `WriteULong` | `NetworkWriter` | `void WriteULong(ulong value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 254 |
| `WriteUShort` | `NetworkWriter` | `void WriteUShort(ushort value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 251 |
| `WriteVarInt` | `VarIntUtility` | `static void WriteVarInt(NetworkSerializationWriter writer, uint value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 548 |
| `WriteVarInt64` | `VarIntUtility` | `static void WriteVarInt64(NetworkSerializationWriter writer, ulong value)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 603 |
| `WriteVector2` | `NetworkSerializationWriter` | `void WriteVector2(Vector2 v)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 237 |
| `WriteVector2` | `NetworkWriter` | `void WriteVector2(System.Numerics.Vector2 value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 382 |
| `WriteVector2` | `NetworkWriterReal` | `void WriteVector2(Vector2 v)` | `YamaEngine/Network/NetworkWriterReal.cs` | 262 |
| `WriteVector3` | `NetworkSerializationWriter` | `void WriteVector3(Vector3 v)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 245 |
| `WriteVector3` | `NetworkWriter` | `void WriteVector3(System.Numerics.Vector3 value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 375 |
| `WriteVector3` | `NetworkWriterReal` | `void WriteVector3(Vector3 v)` | `YamaEngine/Network/NetworkWriterReal.cs` | 270 |
| `WriteVector4` | `NetworkSerializationWriter` | `void WriteVector4(Vector4 v)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 254 |
| `WriteVector4` | `NetworkWriter` | `void WriteVector4(System.Numerics.Vector4 value)` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 359 |
| `WriteVector4` | `NetworkWriterReal` | `void WriteVector4(Vector4 v)` | `YamaEngine/Network/NetworkWriterReal.cs` | 279 |
| `args` | `NetworkRPC` | `static void Send<T>(T target, string methodName, params object?[] args)` | `YamaEngine/Network/RPCSystem.cs` | 998 |
| `args` | `NetworkRPC` | `static void ServerRpc<T>(T target, string methodName, params object?[] args)` | `YamaEngine/Network/RPCSystem.cs` | 1015 |
| `args` | `NetworkRPC` | `static void MulticastRpc<T>(T target, string methodName, params object?[] args)` | `YamaEngine/Network/RPCSystem.cs` | 1038 |
| `args` | `NetworkRPC` | `static void UnreliableRpc<T>(T target, string methodName, params object?[] args)` | `YamaEngine/Network/RPCSystem.cs` | 1046 |
| `client` | `NetworkRPC` | `static void ClientRpc<T>(T target, string methodName, NetworkConnection client,` | `YamaEngine/Network/RPCSystem.cs` | 1023 |
| `delivery` | `NetworkRPC` | `static void Send<T>(T target, string methodName, RpcDelivery delivery,` | `YamaEngine/Network/RPCSystem.cs` | 1006 |
| `key` | `RoomSettings` | `T? Get<T>(string key)` | `YamaEngine/Network/RoomSystem.cs` | 115 |
| `new` | `LeaderboardEntry` | `Dictionary<string, int> Stats = new()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 41 |
| `new` | `NetworkReplicationSystem` | `void RegisterType<T>() where T : INetworkObject, new()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 698 |
| `new` | `NetworkReplicationSystem` | `T Spawn<T>() where T : INetworkObject, new()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 792 |
| `new` | `NetworkReplicationSystem` | `T Spawn<T>(int ownerConnectionId) where T : INetworkObject, new()` | `YamaEngine/Network/NetworkReplicationSystem.cs` | 802 |
| `new` | `NetworkSpawner` | `void RegisterFactory<T>(string typeName) where T : NetworkObject, new()` | `YamaEngine/Network/NetworkObjectSystem.cs` | 663 |
| `new` | `PlayerMatchData` | `GameMode PreferredMode; public Dictionary<string, int> Stats = new()` | `YamaEngine/Network/NetworkMatchmaking.cs` | 11 |
| `new` | `SyncStateSnapshot` | `Dictionary<uint, ObjectState> ObjectStates = new()` | `YamaEngine/Network/NetworkSynchronizer.cs` | 177 |
| `ownerConnectionId` | `NetworkSpawner` | `T Spawn<T>(int ownerConnectionId = 0,` | `YamaEngine/Network/NetworkObjectSystem.cs` | 683 |
| `playerConnectionId` | `NetworkSpawner` | `T SpawnForPlayer<T>(int playerConnectionId,` | `YamaEngine/Network/NetworkObjectSystem.cs` | 709 |
| `readFunc` | `NetworkReaderReal` | `T[] ReadArray<T>(Func<T> readFunc)` | `YamaEngine/Network/NetworkReaderReal.cs` | 534 |
| `readFunc` | `NetworkReaderReal` | `List<T> ReadList<T>(Func<T> readFunc)` | `YamaEngine/Network/NetworkReaderReal.cs` | 546 |
| `readValue` | `NetworkReaderReal` | `Dictionary<K, V> ReadDictionary<K, V>(Func<K> readKey, Func<V> readValue)` | `YamaEngine/Network/NetworkReaderReal.cs` | 557 |
| `readonly` | `PlayerSnapshot` | `readonly (Vector3 Min, Vector3 Max) GetAABB()` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 55 |
| `static` | `FloatQuantizationUtility` | `static (uint x, uint y, uint z) QuantizeVector3(Vector3 v, float min, float max, int bitsPerComponent)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 743 |
| `static` | `FloatQuantizationUtility` | `static (byte largestAxis, bool isNegated, uint a, uint b, uint c) QuantizeQuaternion(Quaternion q, int bits)` | `YamaEngine/Network/NetworkSerializationReal.cs` | 785 |
| `value` | `RoomSettings` | `void Set<T>(string key, T value)` | `YamaEngine/Network/RoomSystem.cs` | 123 |
| `writeFunc` | `NetworkWriterReal` | `void WriteArray<T>(T[] array, Action<T> writeFunc)` | `YamaEngine/Network/NetworkWriterReal.cs` | 546 |
| `writeFunc` | `NetworkWriterReal` | `void WriteList<T>(List<T> list, Action<T> writeFunc)` | `YamaEngine/Network/NetworkWriterReal.cs` | 559 |
| `writeValue` | `NetworkWriterReal` | `void WriteDictionary<K, V>(Dictionary<K, V> dict, Action<K> writeKey, Action<V> writeValue)` | `YamaEngine/Network/NetworkWriterReal.cs` | 572 |
| `优先级分数` | `ReplicationEntry` | `double Score;          // 优先级分数 (越高越优先)` | `YamaEngine/Network/NetworkReplicationReal.cs` | 603 |
| `估计序列化大小` | `ReplicationEntry` | `int EstimatedSize;     // 估计序列化大小` | `YamaEngine/Network/NetworkReplicationReal.cs` | 604 |
| `号` | `InterpolationBuffer` | `int Tick;        // tick 号` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 673 |
| `时间戳` | `InterpolationBuffer` | `double Time;     // 时间戳 (秒)` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 672 |
| `碰撞球体半径` | `PlayerSnapshot` | `float Radius;      // 碰撞球体半径` | `YamaEngine/Network/NetworkLagCompensationReal.cs` | 41 |
| `简化为欧拉角` | `StateSnapshot` | `Vector3 Rotation; // 简化为欧拉角` | `YamaEngine/Network/NetworkPredictionSystem.cs` | 217 |
