# 签名倒排索引 · `YamaEngine.Audio.Middleware`

> 340 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 340 |
| 不同成员名 | 260 |
| 涉及类型 | 34 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AcquireDecodeBuffer` | `TripleStreamBuffer` | `float[] AcquireDecodeBuffer(out int index)` | `YamaEngine/Audio/AudioEngineCore.cs` | 222 |
| `AcquireReadBuffer` | `TripleStreamBuffer` | `float[]? AcquireReadBuffer(out int index)` | `YamaEngine/Audio/AudioEngineCore.cs` | 243 |
| `Add` | `MWPreloadPool` | `void Add(MWAudioSound sound, MWPreloadStrategy strategy = MWPreloadStrategy.Immediate, int priority = 100)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 456 |
| `AddChild` | `MWAudioBus` | `MWAudioBus AddChild(string name, MWAudioBusType type = MWAudioBusType.Custom)` | `YamaEngine/Audio/AudioBusSystem.cs` | 276 |
| `AddDucker` | `MWAudioMixer` | `MWAudioDucker AddDucker(string sourceBus, string targetBus, float duckAmount = 0.2f)` | `YamaEngine/Audio/AudioBusSystem.cs` | 792 |
| `AddEffect` | `MWAudioBus` | `MWAudioEffectSlot AddEffect(MWEffectSlotType type)` | `YamaEngine/Audio/AudioBusSystem.cs` | 305 |
| `AddPoint` | `MWDistanceCurve` | `void AddPoint(float distance, float volume)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 121 |
| `AddRef` | `MWAudioSound` | `void AddRef()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 297 |
| `AddSend` | `MWAudioBus` | `MWAudioSend AddSend(string targetBusName, float level = 1.0f)` | `YamaEngine/Audio/AudioBusSystem.cs` | 319 |
| `AdvanceWrite` | `DoubleStreamBuffer` | `void AdvanceWrite(int samplesWritten)` | `YamaEngine/Audio/AudioEngineCore.cs` | 163 |
| `AirAbsorptionFactor` | `MWAudio3DProperties` | `float AirAbsorptionFactor` | `YamaEngine/Audio/AudioSoundSystem.cs` | 205 |
| `ApplySnapshot` | `MWAudioMixer` | `void ApplySnapshot(string name)` | `YamaEngine/Audio/AudioBusSystem.cs` | 737 |
| `AreaCenter` | `MWAudio3DSource` | `Vector3 AreaCenter` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 160 |
| `AreaDepth` | `MWAudio3DSource` | `float AreaDepth` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 164 |
| `AreaWidth` | `MWAudio3DSource` | `float AreaWidth` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 162 |
| `AttackTime` | `MWAudioDucker` | `float AttackTime` | `YamaEngine/Audio/AudioBusSystem.cs` | 185 |
| `AttenuationCurve` | `MWAudio3DProperties` | `MWDistanceCurve AttenuationCurve` | `YamaEngine/Audio/AudioSoundSystem.cs` | 193 |
| `Audibility` | `MWVoiceVirtualization` | `float Audibility` | `YamaEngine/Audio/AudioBusSystem.cs` | 572 |
| `AvailableRead` | `RingStreamBuffer` | `int AvailableRead` | `YamaEngine/Audio/AudioEngineCore.cs` | 276 |
| `AvailableWrite` | `RingStreamBuffer` | `int AvailableWrite` | `YamaEngine/Audio/AudioEngineCore.cs` | 277 |
| `Azimuth` | `MWSpatialResult` | `float Azimuth` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 385 |
| `BitRate` | `AudioDecodeInfo` | `int BitRate` | `YamaEngine/Audio/AudioEngineCore.cs` | 372 |
| `BufferSize` | `AudioDevice` | `int BufferSize` | `YamaEngine/Audio/AudioEngineCore.cs` | 98 |
| `BufferSize` | `DoubleStreamBuffer` | `int BufferSize` | `YamaEngine/Audio/AudioEngineCore.cs` | 142 |
| `BufferSize` | `TripleStreamBuffer` | `int BufferSize` | `YamaEngine/Audio/AudioEngineCore.cs` | 259 |
| `BusName` | `MWBusSnapshotEntry` | `string BusName` | `YamaEngine/Audio/AudioBusSystem.cs` | 362 |
| `BusType` | `MWAudioBus` | `MWAudioBusType BusType` | `YamaEngine/Audio/AudioBusSystem.cs` | 237 |
| `CalculateConeFactor` | `MWAudio3DSource` | `float CalculateConeFactor(MWAudioListener listener)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 186 |
| `CalculateConeFactor` | `MWConeSettings` | `float CalculateConeFactor(float angleDegrees)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 174 |
| `CalculateDistanceAttenuation` | `Audio3DSettings` | `float CalculateDistanceAttenuation(float distance, float minDist, float maxDist)` | `YamaEngine/Audio/AudioEngineCore.cs` | 578 |
| `CalculateDopplerPitch` | `Audio3DSettings` | `float CalculateDopplerPitch(` | `YamaEngine/Audio/AudioEngineCore.cs` | 556 |
| `CalculateEffectiveDistance` | `MWAudio3DSource` | `float CalculateEffectiveDistance(MWAudioListener listener)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 173 |
| `CalculatePropagationDelay` | `Audio3DSettings` | `float CalculatePropagationDelay(float distance)` | `YamaEngine/Audio/AudioEngineCore.cs` | 601 |
| `CalculateVolume` | `MWAudio3DProperties` | `float CalculateVolume(float distance)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 208 |
| `Capacity` | `RingStreamBuffer` | `int Capacity` | `YamaEngine/Audio/AudioEngineCore.cs` | 275 |
| `CaptureSnapshot` | `MWAudioMixer` | `MWAudioBusSnapshot CaptureSnapshot(string name)` | `YamaEngine/Audio/AudioBusSystem.cs` | 728 |
| `Channels` | `AudioDecodeInfo` | `int Channels` | `YamaEngine/Audio/AudioEngineCore.cs` | 368 |
| `Channels` | `AudioDevice` | `int Channels` | `YamaEngine/Audio/AudioEngineCore.cs` | 96 |
| `Channels` | `MWAudioSound` | `int Channels` | `YamaEngine/Audio/AudioSoundSystem.cs` | 272 |
| `Children` | `MWAudioBus` | `List<MWAudioBus> Children` | `YamaEngine/Audio/AudioBusSystem.cs` | 254 |
| `Clear` | `MWPreloadPool` | `void Clear()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 521 |
| `Clear` | `RingStreamBuffer` | `void Clear()` | `YamaEngine/Audio/AudioEngineCore.cs` | 318 |
| `Close` | `Mp3Decoder` | `void Close()` | `YamaEngine/Audio/AudioEngineCore.cs` | 527 |
| `Close` | `VorbisDecoder` | `void Close()` | `YamaEngine/Audio/AudioEngineCore.cs` | 481 |
| `Close` | `WavDecoder` | `void Close()` | `YamaEngine/Audio/AudioEngineCore.cs` | 434 |
| `ConeSettings` | `MWAudio3DProperties` | `MWConeSettings ConeSettings` | `YamaEngine/Audio/AudioSoundSystem.cs` | 195 |
| `Config` | `AudioEngineCore` | `AudioEngineConfig Config` | `YamaEngine/Audio/AudioEngineCore.cs` | 692 |
| `ControlPoints` | `MWDistanceCurve` | `List<(float Distance, float Volume)> ControlPoints` | `YamaEngine/Audio/AudioSoundSystem.cs` | 82 |
| `Count` | `MWAudioSoundRegistry` | `int Count` | `YamaEngine/Audio/AudioSoundSystem.cs` | 334 |
| `CreateBus` | `MWAudioMixer` | `MWAudioBus? CreateBus(string parentName, string name, MWAudioBusType type = MWAudioBusType.Custom)` | `YamaEngine/Audio/AudioBusSystem.cs` | 679 |
| `CreateSnapshot` | `MWAudioMixer` | `MWAudioBusSnapshot CreateSnapshot(string name)` | `YamaEngine/Audio/AudioBusSystem.cs` | 720 |
| `CurrentDevice` | `AudioEngineCore` | `AudioDevice? CurrentDevice` | `YamaEngine/Audio/AudioEngineCore.cs` | 694 |
| `CurrentDuckLevel` | `MWAudioDucker` | `float CurrentDuckLevel` | `YamaEngine/Audio/AudioBusSystem.cs` | 196 |
| `CurrentRealVoices` | `MWVoiceVirtualization` | `int CurrentRealVoices` | `YamaEngine/Audio/AudioBusSystem.cs` | 560 |
| `CurrentVirtualVoices` | `MWVoiceVirtualization` | `int CurrentVirtualVoices` | `YamaEngine/Audio/AudioBusSystem.cs` | 562 |
| `Curve` | `MWBusSnapshotTransition` | `MWTransitionCurve Curve` | `YamaEngine/Audio/AudioBusSystem.cs` | 458 |
| `CurveType` | `MWDistanceCurve` | `MWCurveType CurveType` | `YamaEngine/Audio/AudioSoundSystem.cs` | 79 |
| `Decode` | `Mp3Decoder` | `int Decode(float[] output, int maxFrames)` | `YamaEngine/Audio/AudioEngineCore.cs` | 515 |
| `Decode` | `VorbisDecoder` | `int Decode(float[] output, int maxFrames)` | `YamaEngine/Audio/AudioEngineCore.cs` | 468 |
| `Decode` | `WavDecoder` | `int Decode(float[] output, int maxFrames)` | `YamaEngine/Audio/AudioEngineCore.cs` | 414 |
| `DecodeThreadCount` | `AudioEngineConfig` | `int DecodeThreadCount` | `YamaEngine/Audio/AudioEngineCore.cs` | 630 |
| `DefaultPitch` | `MWAudioSound` | `float DefaultPitch` | `YamaEngine/Audio/AudioSoundSystem.cs` | 255 |
| `DefaultPriority` | `MWAudioSound` | `int DefaultPriority` | `YamaEngine/Audio/AudioSoundSystem.cs` | 257 |
| `DefaultRolloffModel` | `Audio3DSettings` | `RolloffModel DefaultRolloffModel` | `YamaEngine/Audio/AudioEngineCore.cs` | 547 |
| `DefaultVolume` | `MWAudioSound` | `float DefaultVolume` | `YamaEngine/Audio/AudioSoundSystem.cs` | 253 |
| `DeviceId` | `AudioDevice` | `string DeviceId` | `YamaEngine/Audio/AudioEngineCore.cs` | 90 |
| `Devices` | `AudioEngineCore` | `IReadOnlyList<AudioDevice> Devices` | `YamaEngine/Audio/AudioEngineCore.cs` | 695 |
| `DiffractionFactor` | `MWAudio3DSource` | `float DiffractionFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 147 |
| `DiffractionFactor` | `MWOcclusionResult` | `float DiffractionFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 269 |
| `Direction` | `MWAudio3DSource` | `Vector3 Direction` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 109 |
| `Directionality` | `MWAudio3DProperties` | `float Directionality` | `YamaEngine/Audio/AudioSoundSystem.cs` | 199 |
| `Directionality` | `MWAudio3DSource` | `float Directionality` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 135 |
| `Dispose` | `AudioEngineCore` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 915 |
| `Dispose` | `DoubleStreamBuffer` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 192 |
| `Dispose` | `MWAudioMixer` | `void Dispose()` | `YamaEngine/Audio/AudioBusSystem.cs` | 871 |
| `Dispose` | `MWBusSnapshotTransition` | `void Dispose()` | `YamaEngine/Audio/AudioBusSystem.cs` | 522 |
| `Dispose` | `Mp3Decoder` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 528 |
| `Dispose` | `RingStreamBuffer` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 328 |
| `Dispose` | `TripleStreamBuffer` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 260 |
| `Dispose` | `VorbisDecoder` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 482 |
| `Dispose` | `WavDecoder` | `void Dispose()` | `YamaEngine/Audio/AudioEngineCore.cs` | 435 |
| `Distance` | `MWSpatialResult` | `float Distance` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 389 |
| `Distance` | `MWVoiceVirtualization` | `float Distance` | `YamaEngine/Audio/AudioBusSystem.cs` | 574 |
| `DistanceFactor` | `Audio3DSettings` | `float DistanceFactor` | `YamaEngine/Audio/AudioEngineCore.cs` | 545 |
| `DistanceFactor` | `MWAudio3DSpatializer` | `float DistanceFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 401 |
| `DopplerFactor` | `Audio3DSettings` | `float DopplerFactor` | `YamaEngine/Audio/AudioEngineCore.cs` | 541 |
| `DopplerFactor` | `MWAudio3DProperties` | `float DopplerFactor` | `YamaEngine/Audio/AudioSoundSystem.cs` | 197 |
| `DopplerFactor` | `MWAudio3DSource` | `float DopplerFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 132 |
| `DopplerPitch` | `MWSpatialResult` | `float DopplerPitch` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 377 |
| `DoubleStreamBuffer` | `DoubleStreamBuffer` | `DoubleStreamBuffer(int bufferSize)` | `YamaEngine/Audio/AudioEngineCore.cs` | 145 |
| `DriverVersion` | `AudioDevice` | `string DriverVersion` | `YamaEngine/Audio/AudioEngineCore.cs` | 110 |
| `DuckAmount` | `MWAudioDucker` | `float DuckAmount` | `YamaEngine/Audio/AudioBusSystem.cs` | 183 |
| `Duration` | `AudioDecodeInfo` | `float Duration` | `YamaEngine/Audio/AudioEngineCore.cs` | 374 |
| `Duration` | `MWAudioSound` | `float Duration` | `YamaEngine/Audio/AudioSoundSystem.cs` | 276 |
| `Duration` | `MWBusSnapshotTransition` | `float Duration` | `YamaEngine/Audio/AudioBusSystem.cs` | 456 |
| `EffectEntries` | `MWAudioBusSnapshot` | `Dictionary<string, Dictionary<int, Dictionary<string, float>>> EffectEntries` | `YamaEngine/Audio/AudioBusSystem.cs` | 383 |
| `EffectSlots` | `MWAudioBus` | `List<MWAudioEffectSlot> EffectSlots` | `YamaEngine/Audio/AudioBusSystem.cs` | 256 |
| `ElapsedTime` | `MWVoiceVirtualization` | `float ElapsedTime` | `YamaEngine/Audio/AudioBusSystem.cs` | 575 |
| `Elevation` | `MWSpatialResult` | `float Elevation` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 387 |
| `EnableAirAbsorption` | `MWAudio3DProperties` | `bool EnableAirAbsorption` | `YamaEngine/Audio/AudioSoundSystem.cs` | 203 |
| `EnableDiffraction` | `MWAudio3DSource` | `bool EnableDiffraction` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 145 |
| `EnableHRTF` | `Audio3DSettings` | `bool EnableHRTF` | `YamaEngine/Audio/AudioEngineCore.cs` | 549 |
| `EnableHRTF` | `MWAudio3DSpatializer` | `bool EnableHRTF` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 405 |
| `EnableOcclusion` | `MWAudio3DSource` | `bool EnableOcclusion` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 138 |
| `EnablePropagationDelay` | `Audio3DSettings` | `bool EnablePropagationDelay` | `YamaEngine/Audio/AudioEngineCore.cs` | 551 |
| `EnablePropagationDelay` | `MWAudio3DSpatializer` | `bool EnablePropagationDelay` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 403 |
| `EnableStats` | `AudioEngineConfig` | `bool EnableStats` | `YamaEngine/Audio/AudioEngineCore.cs` | 646 |
| `EnableVirtualization` | `AudioEngineConfig` | `bool EnableVirtualization` | `YamaEngine/Audio/AudioEngineCore.cs` | 644 |
| `Enabled` | `MWAudioDucker` | `bool Enabled` | `YamaEngine/Audio/AudioBusSystem.cs` | 189 |
| `Enabled` | `MWAudioEffectSlot` | `bool Enabled` | `YamaEngine/Audio/AudioBusSystem.cs` | 96 |
| `Enabled` | `MWAudioSend` | `bool Enabled` | `YamaEngine/Audio/AudioBusSystem.cs` | 161 |
| `EntityId` | `MWAudioListener` | `int EntityId` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 45 |
| `Entries` | `MWAudioBusSnapshot` | `List<MWBusSnapshotEntry> Entries` | `YamaEngine/Audio/AudioBusSystem.cs` | 381 |
| `EnumerateDevices` | `AudioEngineCore` | `IReadOnlyList<AudioDevice> EnumerateDevices()` | `YamaEngine/Audio/AudioEngineCore.cs` | 846 |
| `EstimateMemoryUsage` | `MWAudioSound` | `long EstimateMemoryUsage()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 309 |
| `EstimatedMemory` | `MWPreloadEntry` | `long EstimatedMemory` | `YamaEngine/Audio/AudioSoundSystem.cs` | 429 |
| `Evaluate` | `MWDistanceCurve` | `float Evaluate(float distance)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 128 |
| `EvictToBudget` | `MWPreloadPool` | `long EvictToBudget()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 532 |
| `FilePath` | `MWAudioSound` | `string FilePath` | `YamaEngine/Audio/AudioSoundSystem.cs` | 241 |
| `FileSize` | `MWAudioSound` | `long FileSize` | `YamaEngine/Audio/AudioSoundSystem.cs` | 278 |
| `FinalVolume` | `MWSpatialResult` | `float FinalVolume` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 375 |
| `FindChild` | `MWAudioBus` | `MWAudioBus? FindChild(string name)` | `YamaEngine/Audio/AudioBusSystem.cs` | 291 |
| `Format` | `AudioDecodeInfo` | `AudioFormat Format` | `YamaEngine/Audio/AudioEngineCore.cs` | 376 |
| `Format` | `AudioDevice` | `AudioFormat Format` | `YamaEngine/Audio/AudioEngineCore.cs` | 100 |
| `Format` | `MWAudioSound` | `AudioFormat Format` | `YamaEngine/Audio/AudioSoundSystem.cs` | 243 |
| `Forward` | `MWAudioListener` | `Vector3 Forward` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 35 |
| `FromSnapshot` | `MWBusSnapshotTransition` | `MWAudioBusSnapshot? FromSnapshot` | `YamaEngine/Audio/AudioBusSystem.cs` | 452 |
| `GetActiveVoiceCount` | `MWAudioBus` | `int GetActiveVoiceCount()` | `YamaEngine/Audio/AudioBusSystem.cs` | 346 |
| `GetAll` | `MWAudioSoundRegistry` | `List<MWAudioSound> GetAll()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 391 |
| `GetAzimuth` | `MWAudioListener` | `float GetAzimuth(Vector3 sourcePosition)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 53 |
| `GetBus` | `MWAudioMixer` | `MWAudioBus? GetBus(string name)` | `YamaEngine/Audio/AudioBusSystem.cs` | 675 |
| `GetByBus` | `MWAudioSoundRegistry` | `List<MWAudioSound> GetByBus(string busName)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 369 |
| `GetById` | `MWAudioSoundRegistry` | `MWAudioSound? GetById(Guid id)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 362 |
| `GetByName` | `MWAudioSoundRegistry` | `MWAudioSound? GetByName(string name)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 355 |
| `GetElevation` | `MWAudioListener` | `float GetElevation(Vector3 sourcePosition)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 66 |
| `GetEntry` | `MWAudioBusSnapshot` | `MWBusSnapshotEntry? GetEntry(string busName)` | `YamaEngine/Audio/AudioBusSystem.cs` | 423 |
| `GetFinalVolume` | `MWAudioBus` | `float GetFinalVolume()` | `YamaEngine/Audio/AudioBusSystem.cs` | 333 |
| `GetInfo` | `Mp3Decoder` | `AudioDecodeInfo GetInfo()` | `YamaEngine/Audio/AudioEngineCore.cs` | 504 |
| `GetInfo` | `VorbisDecoder` | `AudioDecodeInfo GetInfo()` | `YamaEngine/Audio/AudioEngineCore.cs` | 457 |
| `GetInfo` | `WavDecoder` | `AudioDecodeInfo GetInfo()` | `YamaEngine/Audio/AudioEngineCore.cs` | 403 |
| `GetInterpolatedPitch` | `MWBusSnapshotTransition` | `float GetInterpolatedPitch(string busName)` | `YamaEngine/Audio/AudioBusSystem.cs` | 501 |
| `GetInterpolatedVolume` | `MWBusSnapshotTransition` | `float GetInterpolatedVolume(string busName)` | `YamaEngine/Audio/AudioBusSystem.cs` | 492 |
| `GetParameter` | `MWAudioEffectSlot` | `float GetParameter(string name, float defaultValue = 0f)` | `YamaEngine/Audio/AudioBusSystem.cs` | 107 |
| `GetReadBuffer` | `DoubleStreamBuffer` | `float[] GetReadBuffer()` | `YamaEngine/Audio/AudioEngineCore.cs` | 189 |
| `GetWriteBuffer` | `DoubleStreamBuffer` | `float[] GetWriteBuffer(out int writeOffset)` | `YamaEngine/Audio/AudioEngineCore.cs` | 153 |
| `HasDiffractionPath` | `MWOcclusionResult` | `bool HasDiffractionPath` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 267 |
| `HasMemoryFor` | `MWPreloadPool` | `bool HasMemoryFor(long bytes)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 492 |
| `Id` | `MWAudioSound` | `Guid Id` | `YamaEngine/Audio/AudioSoundSystem.cs` | 237 |
| `Id` | `MWVoiceVirtualization` | `int Id` | `YamaEngine/Audio/AudioBusSystem.cs` | 571 |
| `Initialize` | `AudioEngineCore` | `bool Initialize()` | `YamaEngine/Audio/AudioEngineCore.cs` | 712 |
| `Initialize` | `AudioEngineCore` | `bool Initialize(AudioEngineConfig config)` | `YamaEngine/Audio/AudioEngineCore.cs` | 718 |
| `InnerAngle` | `MWConeSettings` | `float InnerAngle` | `YamaEngine/Audio/AudioSoundSystem.cs` | 167 |
| `InnerConeAngle` | `MWAudio3DSource` | `float InnerConeAngle` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 120 |
| `Instance` | `AudioEngineCore` | `static AudioEngineCore Instance` | `YamaEngine/Audio/AudioEngineCore.cs` | 663 |
| `Is3D` | `MWAudio3DProperties` | `bool Is3D` | `YamaEngine/Audio/AudioSoundSystem.cs` | 201 |
| `IsActive` | `MWAudioListener` | `bool IsActive` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 43 |
| `IsActive` | `MWBusSnapshotTransition` | `bool IsActive` | `YamaEngine/Audio/AudioBusSystem.cs` | 464 |
| `IsCompleted` | `MWBusSnapshotTransition` | `bool IsCompleted` | `YamaEngine/Audio/AudioBusSystem.cs` | 462 |
| `IsDefault` | `AudioDevice` | `bool IsDefault` | `YamaEngine/Audio/AudioEngineCore.cs` | 102 |
| `IsLoaded` | `MWAudioSound` | `bool IsLoaded` | `YamaEngine/Audio/AudioSoundSystem.cs` | 283 |
| `IsLoaded` | `MWPreloadEntry` | `bool IsLoaded` | `YamaEngine/Audio/AudioSoundSystem.cs` | 427 |
| `IsLoading` | `MWAudioSound` | `bool IsLoading` | `YamaEngine/Audio/AudioSoundSystem.cs` | 285 |
| `IsOccluded` | `MWOcclusionResult` | `bool IsOccluded` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 261 |
| `IsWriteBufferFull` | `DoubleStreamBuffer` | `bool IsWriteBufferFull` | `YamaEngine/Audio/AudioEngineCore.cs` | 143 |
| `LeftGain` | `MWSpatialResult` | `float LeftGain` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 381 |
| `LineEnd` | `MWAudio3DSource` | `Vector3 LineEnd` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 156 |
| `LineStart` | `MWAudio3DSource` | `Vector3 LineStart` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 154 |
| `LoadMode` | `MWAudioSound` | `MWAudioSoundMode LoadMode` | `YamaEngine/Audio/AudioSoundSystem.cs` | 247 |
| `Looping` | `MWAudioSound` | `bool Looping` | `YamaEngine/Audio/AudioSoundSystem.cs` | 259 |
| `MWAudioBus` | `MWAudioBus` | `MWAudioBus(string name, MWAudioBusType type = MWAudioBusType.Custom)` | `YamaEngine/Audio/AudioBusSystem.cs` | 267 |
| `MWAudioMixer` | `MWAudioMixer` | `MWAudioMixer()` | `YamaEngine/Audio/AudioBusSystem.cs` | 640 |
| `MWDistanceCurve` | `MWDistanceCurve` | `MWDistanceCurve(MWCurveType type = MWCurveType.Logarithmic)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 85 |
| `MasterBus` | `MWAudioMixer` | `MWAudioBus MasterBus` | `YamaEngine/Audio/AudioBusSystem.cs` | 621 |
| `MasterVolume` | `AudioEngineConfig` | `float MasterVolume` | `YamaEngine/Audio/AudioEngineCore.cs` | 618 |
| `MasterVolume` | `AudioEngineCore` | `float MasterVolume` | `YamaEngine/Audio/AudioEngineCore.cs` | 697 |
| `Material` | `MWOcclusionResult` | `MWOcclusionMaterial Material` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 265 |
| `MaxConcurrentStreams` | `AudioEngineConfig` | `int MaxConcurrentStreams` | `YamaEngine/Audio/AudioEngineCore.cs` | 642 |
| `MaxDistance` | `MWAudio3DProperties` | `float MaxDistance` | `YamaEngine/Audio/AudioSoundSystem.cs` | 191 |
| `MaxDistance` | `MWAudio3DSource` | `float MaxDistance` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 114 |
| `MaxHardwareChannels` | `AudioDevice` | `int MaxHardwareChannels` | `YamaEngine/Audio/AudioEngineCore.cs` | 108 |
| `MaxLoopCount` | `MWAudioSound` | `int MaxLoopCount` | `YamaEngine/Audio/AudioSoundSystem.cs` | 262 |
| `MaxRealVoices` | `AudioEngineConfig` | `int MaxRealVoices` | `YamaEngine/Audio/AudioEngineCore.cs` | 624 |
| `MaxRealVoices` | `MWVoiceVirtualization` | `int MaxRealVoices` | `YamaEngine/Audio/AudioBusSystem.cs` | 557 |
| `MaxVirtualVoices` | `AudioEngineConfig` | `int MaxVirtualVoices` | `YamaEngine/Audio/AudioEngineCore.cs` | 622 |
| `MemoryBudget` | `MWPreloadPool` | `long MemoryBudget` | `YamaEngine/Audio/AudioSoundSystem.cs` | 444 |
| `MemoryPoolSize` | `AudioEngineConfig` | `long MemoryPoolSize` | `YamaEngine/Audio/AudioEngineCore.cs` | 640 |
| `MemoryUsed` | `MWPreloadPool` | `long MemoryUsed` | `YamaEngine/Audio/AudioSoundSystem.cs` | 451 |
| `MemoryUtilization` | `MWPreloadPool` | `float MemoryUtilization` | `YamaEngine/Audio/AudioSoundSystem.cs` | 453 |
| `MinDistance` | `MWAudio3DProperties` | `float MinDistance` | `YamaEngine/Audio/AudioSoundSystem.cs` | 189 |
| `MinDistance` | `MWAudio3DSource` | `float MinDistance` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 112 |
| `MinLoopCount` | `MWAudioSound` | `int MinLoopCount` | `YamaEngine/Audio/AudioSoundSystem.cs` | 261 |
| `MixBufferCount` | `AudioEngineConfig` | `int MixBufferCount` | `YamaEngine/Audio/AudioEngineCore.cs` | 638 |
| `MixBufferSize` | `AudioEngineConfig` | `int MixBufferSize` | `YamaEngine/Audio/AudioEngineCore.cs` | 636 |
| `Muted` | `MWAudioBus` | `bool Muted` | `YamaEngine/Audio/AudioBusSystem.cs` | 245 |
| `Muted` | `MWAudioSend` | `bool Muted` | `YamaEngine/Audio/AudioBusSystem.cs` | 163 |
| `Muted` | `MWBusSnapshotEntry` | `bool Muted` | `YamaEngine/Audio/AudioBusSystem.cs` | 368 |
| `Name` | `AudioDevice` | `string Name` | `YamaEngine/Audio/AudioEngineCore.cs` | 92 |
| `Name` | `MWAudioBus` | `string Name` | `YamaEngine/Audio/AudioBusSystem.cs` | 235 |
| `Name` | `MWAudioBusSnapshot` | `string Name` | `YamaEngine/Audio/AudioBusSystem.cs` | 377 |
| `Name` | `MWAudioSound` | `string Name` | `YamaEngine/Audio/AudioSoundSystem.cs` | 239 |
| `OcclusionFactor` | `MWAudio3DSource` | `float OcclusionFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 140 |
| `OcclusionFactor` | `MWOcclusionResult` | `float OcclusionFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 263 |
| `OnBufferUnderrun` | `AudioEngineCore` | `event Action<string>? OnBufferUnderrun` | `YamaEngine/Audio/AudioEngineCore.cs` | 688 |
| `OnBusVolumeChanged` | `MWAudioMixer` | `event Action<string, float>? OnBusVolumeChanged` | `YamaEngine/Audio/AudioBusSystem.cs` | 637 |
| `OnCompleted` | `MWBusSnapshotTransition` | `event Action? OnCompleted` | `YamaEngine/Audio/AudioBusSystem.cs` | 467 |
| `OnDeviceListChanged` | `AudioEngineCore` | `event Action? OnDeviceListChanged` | `YamaEngine/Audio/AudioEngineCore.cs` | 686 |
| `OnLoaded` | `MWAudioSound` | `event Action<MWAudioSound>? OnLoaded` | `YamaEngine/Audio/AudioSoundSystem.cs` | 290 |
| `OnStateChanged` | `AudioEngineCore` | `event Action<AudioEngineState, AudioEngineState>? OnStateChanged` | `YamaEngine/Audio/AudioEngineCore.cs` | 684 |
| `OnUnloaded` | `MWAudioSound` | `event Action<MWAudioSound>? OnUnloaded` | `YamaEngine/Audio/AudioSoundSystem.cs` | 292 |
| `Open` | `Mp3Decoder` | `bool Open(string filePath)` | `YamaEngine/Audio/AudioEngineCore.cs` | 497 |
| `Open` | `VorbisDecoder` | `bool Open(string filePath)` | `YamaEngine/Audio/AudioEngineCore.cs` | 450 |
| `Open` | `WavDecoder` | `bool Open(string filePath)` | `YamaEngine/Audio/AudioEngineCore.cs` | 392 |
| `OuterAngle` | `MWConeSettings` | `float OuterAngle` | `YamaEngine/Audio/AudioSoundSystem.cs` | 169 |
| `OuterConeAngle` | `MWAudio3DSource` | `float OuterConeAngle` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 122 |
| `OuterConeVolume` | `MWAudio3DSource` | `float OuterConeVolume` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 124 |
| `OutputChannels` | `AudioEngineConfig` | `int OutputChannels` | `YamaEngine/Audio/AudioEngineCore.cs` | 634 |
| `OutsideVolume` | `MWConeSettings` | `float OutsideVolume` | `YamaEngine/Audio/AudioSoundSystem.cs` | 171 |
| `Parameters` | `MWAudioEffectSlot` | `Dictionary<string, float> Parameters` | `YamaEngine/Audio/AudioBusSystem.cs` | 100 |
| `Parent` | `MWAudioBus` | `MWAudioBus? Parent` | `YamaEngine/Audio/AudioBusSystem.cs` | 252 |
| `Pause` | `AudioEngineCore` | `void Pause()` | `YamaEngine/Audio/AudioEngineCore.cs` | 793 |
| `Paused` | `MWAudioBus` | `bool Paused` | `YamaEngine/Audio/AudioBusSystem.cs` | 249 |
| `PeakLevel` | `MWAudioBus` | `float PeakLevel` | `YamaEngine/Audio/AudioBusSystem.cs` | 261 |
| `PerformRaycast` | `MWAudioOcclusion` | `MWOcclusionResult PerformRaycast(` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 315 |
| `Pitch` | `MWAudioBus` | `float Pitch` | `YamaEngine/Audio/AudioBusSystem.cs` | 241 |
| `Pitch` | `MWBusSnapshotEntry` | `float Pitch` | `YamaEngine/Audio/AudioBusSystem.cs` | 366 |
| `Policy` | `MWVoiceVirtualization` | `MWVirtualizationPolicy Policy` | `YamaEngine/Audio/AudioBusSystem.cs` | 551 |
| `Position` | `MWAudio3DSource` | `Vector3 Position` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 105 |
| `Position` | `MWAudioListener` | `Vector3 Position` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 33 |
| `Priority` | `MWAudioBus` | `int Priority` | `YamaEngine/Audio/AudioBusSystem.cs` | 243 |
| `Priority` | `MWAudioBusSnapshot` | `int Priority` | `YamaEngine/Audio/AudioBusSystem.cs` | 379 |
| `Priority` | `MWPreloadEntry` | `int Priority` | `YamaEngine/Audio/AudioSoundSystem.cs` | 425 |
| `Priority` | `MWVoiceVirtualization` | `int Priority` | `YamaEngine/Audio/AudioBusSystem.cs` | 573 |
| `Process` | `MWAudio3DSpatializer` | `MWSpatialResult Process(MWAudio3DSource source, MWAudioListener listener, float dt)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 410 |
| `Process` | `MWAudioEffectSlot` | `void Process(float[] samples, int channelCount, int sampleRate)` | `YamaEngine/Audio/AudioBusSystem.cs` | 111 |
| `ProcessPreloads` | `MWPreloadPool` | `void ProcessPreloads()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 498 |
| `Progress` | `MWBusSnapshotTransition` | `float Progress` | `YamaEngine/Audio/AudioBusSystem.cs` | 460 |
| `PropagationDelay` | `MWSpatialResult` | `float PropagationDelay` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 379 |
| `Properties3D` | `MWAudioSound` | `MWAudio3DProperties Properties3D` | `YamaEngine/Audio/AudioSoundSystem.cs` | 250 |
| `RMSLevel` | `MWAudioBus` | `float RMSLevel` | `YamaEngine/Audio/AudioBusSystem.cs` | 263 |
| `RaycastFrequency` | `MWAudioOcclusion` | `int RaycastFrequency` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 307 |
| `Read` | `RingStreamBuffer` | `int Read(float[] dest, int offset, int count)` | `YamaEngine/Audio/AudioEngineCore.cs` | 302 |
| `RecoverThreshold` | `MWVoiceVirtualization` | `float RecoverThreshold` | `YamaEngine/Audio/AudioBusSystem.cs` | 555 |
| `RefCount` | `MWAudioSound` | `int RefCount` | `YamaEngine/Audio/AudioSoundSystem.cs` | 287 |
| `Register` | `MWAudioSoundRegistry` | `void Register(MWAudioSound sound)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 337 |
| `Release` | `MWAudioSound` | `bool Release()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 300 |
| `ReleaseDecodeBuffer` | `TripleStreamBuffer` | `void ReleaseDecodeBuffer(int index)` | `YamaEngine/Audio/AudioEngineCore.cs` | 233 |
| `ReleaseTime` | `MWAudioDucker` | `float ReleaseTime` | `YamaEngine/Audio/AudioBusSystem.cs` | 187 |
| `Remove` | `MWPreloadPool` | `bool Remove(string soundName)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 478 |
| `RemoveEffect` | `MWAudioBus` | `bool RemoveEffect(MWAudioEffectSlot slot)` | `YamaEngine/Audio/AudioBusSystem.cs` | 313 |
| `RemoveFromParent` | `MWAudioBus` | `void RemoveFromParent()` | `YamaEngine/Audio/AudioBusSystem.cs` | 284 |
| `Resume` | `AudioEngineCore` | `void Resume()` | `YamaEngine/Audio/AudioEngineCore.cs` | 802 |
| `Right` | `MWAudioListener` | `Vector3 Right` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 50 |
| `RightGain` | `MWSpatialResult` | `float RightGain` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 383 |
| `RingStreamBuffer` | `RingStreamBuffer` | `RingStreamBuffer(int capacity)` | `YamaEngine/Audio/AudioEngineCore.cs` | 279 |
| `Rolloff` | `MWAudio3DSource` | `RolloffModel Rolloff` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 127 |
| `RolloffCurve` | `MWAudio3DSource` | `List<(float Distance, float Volume)> RolloffCurve` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 129 |
| `SampleRate` | `AudioDecodeInfo` | `int SampleRate` | `YamaEngine/Audio/AudioEngineCore.cs` | 366 |
| `SampleRate` | `AudioDevice` | `int SampleRate` | `YamaEngine/Audio/AudioEngineCore.cs` | 94 |
| `SampleRate` | `AudioEngineConfig` | `int SampleRate` | `YamaEngine/Audio/AudioEngineCore.cs` | 632 |
| `SampleRate` | `MWAudioSound` | `int SampleRate` | `YamaEngine/Audio/AudioSoundSystem.cs` | 270 |
| `Seek` | `Mp3Decoder` | `bool Seek(int frame)` | `YamaEngine/Audio/AudioEngineCore.cs` | 520 |
| `Seek` | `VorbisDecoder` | `bool Seek(int frame)` | `YamaEngine/Audio/AudioEngineCore.cs` | 474 |
| `Seek` | `WavDecoder` | `bool Seek(int frame)` | `YamaEngine/Audio/AudioEngineCore.cs` | 427 |
| `SendLevel` | `MWAudioSend` | `float SendLevel` | `YamaEngine/Audio/AudioBusSystem.cs` | 159 |
| `Sends` | `MWAudioBus` | `List<MWAudioSend> Sends` | `YamaEngine/Audio/AudioBusSystem.cs` | 258 |
| `Set3DSettings` | `AudioEngineCore` | `void Set3DSettings(float dopplerFactor, float speedOfSound, float distanceFactor)` | `YamaEngine/Audio/AudioEngineCore.cs` | 891 |
| `SetBusMuted` | `MWAudioBusSnapshot` | `void SetBusMuted(string busName, bool muted)` | `YamaEngine/Audio/AudioBusSystem.cs` | 400 |
| `SetBusMuted` | `MWAudioMixer` | `bool SetBusMuted(string busName, bool muted)` | `YamaEngine/Audio/AudioBusSystem.cs` | 700 |
| `SetBusPaused` | `MWAudioMixer` | `bool SetBusPaused(string busName, bool paused)` | `YamaEngine/Audio/AudioBusSystem.cs` | 709 |
| `SetBusPitch` | `MWAudioBusSnapshot` | `void SetBusPitch(string busName, float pitch)` | `YamaEngine/Audio/AudioBusSystem.cs` | 393 |
| `SetBusVolume` | `MWAudioBusSnapshot` | `void SetBusVolume(string busName, float volume)` | `YamaEngine/Audio/AudioBusSystem.cs` | 386 |
| `SetBusVolume` | `MWAudioMixer` | `bool SetBusVolume(string busName, float volume)` | `YamaEngine/Audio/AudioBusSystem.cs` | 690 |
| `SetEffectParameter` | `MWAudioBusSnapshot` | `void SetEffectParameter(string busName, int effectIndex, string paramName, float value)` | `YamaEngine/Audio/AudioBusSystem.cs` | 407 |
| `SetParameter` | `MWAudioEffectSlot` | `void SetParameter(string name, float value)` | `YamaEngine/Audio/AudioBusSystem.cs` | 103 |
| `SetRolloffModel` | `AudioEngineCore` | `void SetRolloffModel(RolloffModel model)` | `YamaEngine/Audio/AudioEngineCore.cs` | 899 |
| `Settings3D` | `AudioEngineConfig` | `Audio3DSettings Settings3D` | `YamaEngine/Audio/AudioEngineCore.cs` | 620 |
| `Settings3D` | `AudioEngineCore` | `Audio3DSettings Settings3D` | `YamaEngine/Audio/AudioEngineCore.cs` | 693 |
| `ShouldPerformRaycast` | `MWAudioOcclusion` | `bool ShouldPerformRaycast()` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 346 |
| `Shutdown` | `AudioEngineCore` | `void Shutdown()` | `YamaEngine/Audio/AudioEngineCore.cs` | 749 |
| `SmoothOcclusion` | `MWAudioOcclusion` | `static float SmoothOcclusion(float current, float target, float dt, float transitionTime)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 358 |
| `Solo` | `MWAudioBus` | `bool Solo` | `YamaEngine/Audio/AudioBusSystem.cs` | 247 |
| `Sound` | `MWPreloadEntry` | `MWAudioSound Sound` | `YamaEngine/Audio/AudioSoundSystem.cs` | 421 |
| `SoundType` | `MWAudioSound` | `MWAudioSoundType SoundType` | `YamaEngine/Audio/AudioSoundSystem.cs` | 245 |
| `SourceBus` | `MWAudioDucker` | `MWAudioBus? SourceBus` | `YamaEngine/Audio/AudioBusSystem.cs` | 199 |
| `SourceBusName` | `MWAudioDucker` | `string SourceBusName` | `YamaEngine/Audio/AudioBusSystem.cs` | 179 |
| `SourceType` | `MWAudio3DSource` | `MWSourceType SourceType` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 117 |
| `SpatialFactor` | `MWAudioListener` | `float SpatialFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 41 |
| `SpeedOfSound` | `Audio3DSettings` | `float SpeedOfSound` | `YamaEngine/Audio/AudioEngineCore.cs` | 543 |
| `SpeedOfSound` | `MWAudio3DSpatializer` | `float SpeedOfSound` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 399 |
| `Start` | `AudioEngineCore` | `void Start()` | `YamaEngine/Audio/AudioEngineCore.cs` | 775 |
| `Start` | `MWBusSnapshotTransition` | `void Start(MWAudioBusSnapshot from, MWAudioBusSnapshot to, float duration = 1.0f)` | `YamaEngine/Audio/AudioBusSystem.cs` | 470 |
| `State` | `AudioEngineCore` | `AudioEngineState State` | `YamaEngine/Audio/AudioEngineCore.cs` | 691 |
| `Strategy` | `MWPreloadEntry` | `MWPreloadStrategy Strategy` | `YamaEngine/Audio/AudioSoundSystem.cs` | 423 |
| `StreamingBufferSize` | `AudioEngineConfig` | `int StreamingBufferSize` | `YamaEngine/Audio/AudioEngineCore.cs` | 626 |
| `StreamingStrategy` | `AudioEngineConfig` | `StreamingBufferStrategy StreamingStrategy` | `YamaEngine/Audio/AudioEngineCore.cs` | 628 |
| `SupportedFormat` | `Mp3Decoder` | `AudioFormat SupportedFormat` | `YamaEngine/Audio/AudioEngineCore.cs` | 490 |
| `SupportedFormat` | `VorbisDecoder` | `AudioFormat SupportedFormat` | `YamaEngine/Audio/AudioEngineCore.cs` | 443 |
| `SupportedFormat` | `WavDecoder` | `AudioFormat SupportedFormat` | `YamaEngine/Audio/AudioEngineCore.cs` | 384 |
| `Supports3D` | `AudioDevice` | `bool Supports3D` | `YamaEngine/Audio/AudioEngineCore.cs` | 104 |
| `SupportsHRTF` | `AudioDevice` | `bool SupportsHRTF` | `YamaEngine/Audio/AudioEngineCore.cs` | 106 |
| `SwitchDevice` | `AudioEngineCore` | `bool SwitchDevice(string deviceId)` | `YamaEngine/Audio/AudioEngineCore.cs` | 870 |
| `TargetBus` | `MWAudioDucker` | `MWAudioBus? TargetBus` | `YamaEngine/Audio/AudioBusSystem.cs` | 201 |
| `TargetBus` | `MWAudioSend` | `MWAudioBus? TargetBus` | `YamaEngine/Audio/AudioBusSystem.cs` | 166 |
| `TargetBusName` | `MWAudioDucker` | `string TargetBusName` | `YamaEngine/Audio/AudioBusSystem.cs` | 181 |
| `TargetBusName` | `MWAudioSend` | `string TargetBusName` | `YamaEngine/Audio/AudioBusSystem.cs` | 157 |
| `TargetBusName` | `MWAudioSound` | `string TargetBusName` | `YamaEngine/Audio/AudioSoundSystem.cs` | 265 |
| `TargetOcclusionFactor` | `MWAudio3DSource` | `float TargetOcclusionFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 142 |
| `ToSnapshot` | `MWBusSnapshotTransition` | `MWAudioBusSnapshot? ToSnapshot` | `YamaEngine/Audio/AudioBusSystem.cs` | 454 |
| `ToString` | `AudioDevice` | `override string ToString()` | `YamaEngine/Audio/AudioEngineCore.cs` | 112 |
| `ToString` | `MWAudioSound` | `override string ToString()` | `YamaEngine/Audio/AudioSoundSystem.cs` | 314 |
| `TotalFrames` | `AudioDecodeInfo` | `int TotalFrames` | `YamaEngine/Audio/AudioEngineCore.cs` | 370 |
| `TotalFrames` | `MWAudioSound` | `int TotalFrames` | `YamaEngine/Audio/AudioSoundSystem.cs` | 274 |
| `TransitionTime` | `MWAudioOcclusion` | `float TransitionTime` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 305 |
| `TransitionToSnapshot` | `MWAudioMixer` | `MWBusSnapshotTransition TransitionToSnapshot(` | `YamaEngine/Audio/AudioBusSystem.cs` | 744 |
| `TransmissionFactor` | `MWOcclusionResult` | `float TransmissionFactor` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 271 |
| `TripleStreamBuffer` | `TripleStreamBuffer` | `TripleStreamBuffer(int bufferSize)` | `YamaEngine/Audio/AudioEngineCore.cs` | 212 |
| `TrySwap` | `DoubleStreamBuffer` | `bool TrySwap()` | `YamaEngine/Audio/AudioEngineCore.cs` | 174 |
| `Type` | `MWAudioEffectSlot` | `MWEffectSlotType Type` | `YamaEngine/Audio/AudioBusSystem.cs` | 94 |
| `Unregister` | `MWAudioSoundRegistry` | `bool Unregister(string name)` | `YamaEngine/Audio/AudioSoundSystem.cs` | 376 |
| `Up` | `MWAudioListener` | `Vector3 Up` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 37 |
| `Update` | `AudioEngineCore` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioEngineCore.cs` | 882 |
| `Update` | `MWAudioDucker` | `void Update(float dt, float sourceRmsLevel)` | `YamaEngine/Audio/AudioBusSystem.cs` | 204 |
| `Update` | `MWAudioMixer` | `void Update(float dt)` | `YamaEngine/Audio/AudioBusSystem.cs` | 809 |
| `Update` | `MWBusSnapshotTransition` | `void Update(float dt)` | `YamaEngine/Audio/AudioBusSystem.cs` | 479 |
| `Update` | `MWVoiceVirtualization` | `void Update(Dictionary<int, float> voiceAudibilities)` | `YamaEngine/Audio/AudioBusSystem.cs` | 579 |
| `Velocity` | `MWAudio3DSource` | `Vector3 Velocity` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 107 |
| `Velocity` | `MWAudioListener` | `Vector3 Velocity` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 39 |
| `Virtualization` | `MWAudioMixer` | `MWVoiceVirtualization Virtualization` | `YamaEngine/Audio/AudioBusSystem.cs` | 631 |
| `VirtualizeThreshold` | `MWVoiceVirtualization` | `float VirtualizeThreshold` | `YamaEngine/Audio/AudioBusSystem.cs` | 553 |
| `Volume` | `MWAudio3DSource` | `float Volume` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 150 |
| `Volume` | `MWAudioBus` | `float Volume` | `YamaEngine/Audio/AudioBusSystem.cs` | 239 |
| `Volume` | `MWBusSnapshotEntry` | `float Volume` | `YamaEngine/Audio/AudioBusSystem.cs` | 364 |
| `VolumeCenter` | `MWAudio3DSource` | `Vector3 VolumeCenter` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 168 |
| `VolumeExtents` | `MWAudio3DSource` | `Vector3 VolumeExtents` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 170 |
| `Weight` | `MWAudioListener` | `float Weight` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 47 |
| `WetLevel` | `MWAudioEffectSlot` | `float WetLevel` | `YamaEngine/Audio/AudioBusSystem.cs` | 98 |
| `Write` | `RingStreamBuffer` | `int Write(float[] source, int offset, int count)` | `YamaEngine/Audio/AudioEngineCore.cs` | 286 |
| `isVirtual` | `MWVoiceVirtualization` | `event Action<int, bool>? OnVoiceVirtualized; // (voiceId, isVirtual)` | `YamaEngine/Audio/AudioBusSystem.cs` | 565 |
| `snapshotTo` | `MWAudioMixer` | `event Action<string, string>? OnSnapshotTransitionStarted; // (snapshotFrom, snapshotTo)` | `YamaEngine/Audio/AudioBusSystem.cs` | 638 |
| `static` | `MWOcclusionMaterialFactors` | `static (float High, float Mid, float Low) GetFactors(MWOcclusionMaterial material)` | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 280 |
