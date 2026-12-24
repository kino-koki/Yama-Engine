# 签名倒排索引 · `YamaEngine.Audio`

> 2477 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 2477 |
| 不同成员名 | 1453 |
| 涉及类型 | 238 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `ReflectionSurface` | `float Absorption; // 0=全反射, 1=全吸收` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1238 |
| `1` | `AttenuationKeyframe` | `float Time;   // 归一化 [0,1]` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 121 |
| `1` | `AttenuationKeyframe` | `float Value;  // 音量系数 [0,1]` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 122 |
| `1` | `VorbisCodebook` | `int Type; // 0 or 1` | `YamaEngine/Audio/VorbisDecoder.cs` | 735 |
| `2` | `VorbisCodebook` | `int Type; // 0,1,2` | `YamaEngine/Audio/VorbisDecoder.cs` | 1138 |
| `3` | `FrameInfo` | `int Layer;          // 1..3` | `YamaEngine/Audio/Mp3Decoder.cs` | 75 |
| `A1` | `BiquadFilter` | `double A1` | `YamaEngine/Audio/AudioDSPReal.cs` | 277 |
| `A2` | `BiquadFilter` | `double A2` | `YamaEngine/Audio/AudioDSPReal.cs` | 278 |
| `ADSR_Envelope` | `ADSR_Envelope` | `ADSR_Envelope(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 288 |
| `AK_Fail` | `WwiseNative` | `const int AK_Fail = 1` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 91 |
| `AK_InvalidParameter` | `WwiseNative` | `const int AK_InvalidParameter = 7` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 94 |
| `AK_NotInitialized` | `WwiseNative` | `const int AK_NotInitialized = 3` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 93 |
| `AK_PartialSuccess` | `WwiseNative` | `const int AK_PartialSuccess = 2` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 92 |
| `AK_Success` | `WwiseNative` | `const int AK_Success = 0` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 90 |
| `Absorption` | `AudioPropagationPath` | `float Absorption` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 535 |
| `AbsorptionCoefficient` | `AudioObstruction` | `float AbsorptionCoefficient` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 209 |
| `Accumulate` | `AudioBus` | `void Accumulate(float[] chunk, int frameCount, int channels)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 207 |
| `Acquire` | `AudioBufferPool` | `float[] Acquire(int minSize)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 556 |
| `Action` | `TimelineEvent` | `Action<double>? Action` | `YamaEngine/Audio/AudioSyncSystem.cs` | 366 |
| `ActiveFactor` | `AudioReverbZone` | `float ActiveFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 425 |
| `ActiveGrainCount` | `GranularSynth` | `int ActiveGrainCount` | `YamaEngine/Audio/AudioSynthReal.cs` | 1157 |
| `ActiveInstanceCount` | `AdvancedAudioBus` | `int ActiveInstanceCount` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 725 |
| `ActiveInstanceCount` | `AdvancedAudioEngine` | `int ActiveInstanceCount` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1596 |
| `ActiveInstanceCount` | `AudioEventManager` | `int ActiveInstanceCount` | `YamaEngine/Audio/AudioEventSystem.cs` | 857 |
| `ActiveInstanceCount` | `FMODAudioSystem` | `int ActiveInstanceCount` | `YamaEngine/Audio/FMODAudioSystem.cs` | 570 |
| `ActiveInstances` | `AudioSystem` | `int ActiveInstances` | `YamaEngine/Audio/AudioSystem.cs` | 97 |
| `ActiveMixCount` | `SoundMixManager` | `int ActiveMixCount` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 652 |
| `ActiveMixState` | `ActiveMixState` | `ActiveMixState(SoundMix mix)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 643 |
| `ActivePlayingIDs` | `WwiseAudioSource` | `IReadOnlyList<uint> ActivePlayingIDs` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 343 |
| `ActiveStreamCount` | `AudioStreamingManager` | `int ActiveStreamCount` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 519 |
| `ActiveStreams` | `StreamingAudioManager` | `int ActiveStreams` | `YamaEngine/Audio/AudioMixer.cs` | 95 |
| `ActiveVoiceCount` | `AudioBus` | `int ActiveVoiceCount` | `YamaEngine/Audio/AudioMixerSystem.cs` | 105 |
| `ActiveVoiceCount` | `AudioEngine` | `int ActiveVoiceCount` | `YamaEngine/Audio/AudioCoreSystem.cs` | 680 |
| `ActiveVoiceCount` | `Synthesizer` | `int ActiveVoiceCount` | `YamaEngine/Audio/AudioSynthReal.cs` | 876 |
| `ActiveVoices` | `AudioSourceInstance` | `int ActiveVoices` | `YamaEngine/Audio/AudioMixer.cs` | 39 |
| `Add` | `AudioEffectChain` | `void Add(AudioEffect effect)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1051 |
| `AddAuxSend` | `AdvancedAudioBus` | `void AddAuxSend(Guid targetBusId, float sendAmount)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 785 |
| `AddBand` | `AudioEQ` | `void AddBand(float freq, float gain = 0f, float q = 1f)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 289 |
| `AddChildBus` | `AudioBus` | `AudioBus AddChildBus(string name)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 134 |
| `AddCustomGroup` | `AudioBusGroup` | `AudioBus AddCustomGroup(string name, MasterBus master)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 354 |
| `AddDependency` | `AudioBank` | `void AddDependency(string bankId)` | `YamaEngine/Audio/AudioBankSystem.cs` | 369 |
| `AddDucker` | `AudioMixer` | `AudioDucker AddDucker(string name, AudioBus target, AudioBus trigger,` | `YamaEngine/Audio/AudioMixerSystem.cs` | 713 |
| `AddEffect` | `AudioBus` | `AudioBusEffectSlot AddEffect(EffectInsertPoint point, object effect)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 142 |
| `AddEffect` | `AudioEffectChain` | `void AddEffect(AudioEffect effect)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1042 |
| `AddEntry` | `AudioCue` | `void AddEntry(string soundName, float weight = 1f, float minDelay = 0f, float maxDelay = 0f)` | `YamaEngine/Audio/AudioEventSystem.cs` | 323 |
| `AddEvent` | `AudioTimeline` | `void AddEvent(double triggerTime, Action<double> action, AudioSyncMarker? marker = null)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 400 |
| `AddIR` | `MultiIRMixer` | `void AddIR(ImpulseResponse ir, float weight = 1f)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 337 |
| `AddKey` | `AttenuationCurve` | `void AddKey(float time, float value)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 140 |
| `AddLabel` | `AudioEventParameter` | `void AddLabel(string label, int value)` | `YamaEngine/Audio/AudioEventSystem.cs` | 99 |
| `AddNode` | `DSPChain` | `void AddNode(DSPNode node)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 660 |
| `AddOverride` | `SoundMix` | `void AddOverride(string className, float volume = -1f, float pitch = -1f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 629 |
| `AddParameter` | `AudioEvent` | `AudioEventParameter AddParameter(string name, AudioParameterType type,` | `YamaEngine/Audio/AudioEventSystem.cs` | 498 |
| `AddPoint` | `AudioParameterCurve` | `void AddPoint(float x, float y)` | `YamaEngine/Audio/AudioEventSystem.cs` | 173 |
| `AddRef` | `AudioBankReference` | `void AddRef()` | `YamaEngine/Audio/AudioBankSystem.cs` | 396 |
| `AddReflectionSurface` | `AdvancedAudioEngine` | `void AddReflectionSurface(Vector3 position, Vector3 normal, float size,` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2298 |
| `AddSound` | `AudioBank` | `void AddSound(SoundDefinition sound)` | `YamaEngine/Audio/AudioBankSystem.cs` | 362 |
| `AddState` | `AudioSwitch` | `void AddState(string label, int value)` | `YamaEngine/Audio/AudioEventSystem.cs` | 245 |
| `AddSurface` | `ReflectionSurface` | `void AddSurface(Vector3 position, Vector3 normal, float size, float absorption = 0.3f)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1244 |
| `AddTempoChange` | `AudioTempoMap` | `void AddTempoChange(double timePosition, float bpm, int numerator = 4, int denominator = 4)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 283 |
| `AddZone` | `AudioReverbZoneManager` | `void AddZone(AudioReverbZone zone)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 747 |
| `Adv` | `VorbisInfo` | `void Adv(int n)` | `YamaEngine/Audio/VorbisDecoder.cs` | 287 |
| `AdvanceFrames` | `AudioVoice` | `void AdvanceFrames(int frames)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 197 |
| `AdvancedAudioBus` | `AdvancedAudioBus` | `AdvancedAudioBus(string name, string busType = "SubMix")` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 733 |
| `AdvancedAudioEngine` | `AdvancedAudioEngine` | `AdvancedAudioEngine()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1611 |
| `AdvancedAudioSourceComponent` | `AdvancedAudioSourceComponent` | `AdvancedAudioSourceComponent()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1473 |
| `AirAbsorb` | `SpatialAudioProcessor` | `AirAbsorption AirAbsorb` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1010 |
| `AirAbsorption` | `AirAbsorption` | `AirAbsorption(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 398 |
| `AirAbsorption` | `AudioReverbPreset` | `float AirAbsorption` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 333 |
| `AirAbsorptionAmount` | `SoundAttenuationSettings` | `float AirAbsorptionAmount = 0.5f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 242 |
| `AirAbsorptionEnabled` | `SoundAttenuationSettings` | `bool AirAbsorptionEnabled = false` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 239 |
| `AkHash` | `WwiseAudioSystem` | `static uint AkHash(string str)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 608 |
| `Album` | `Mp3Info` | `string Album` | `YamaEngine/Audio/Mp3Decoder.cs` | 62 |
| `Album` | `VorbisInfo` | `string Album` | `YamaEngine/Audio/VorbisDecoder.cs` | 48 |
| `AlgorithmicReverb` | `AlgorithmicReverb` | `AlgorithmicReverb(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 713 |
| `AllClasses` | `SoundClassTree` | `IEnumerable<SoundClass> AllClasses` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 595 |
| `AllNotesOff` | `Synthesizer` | `void AllNotesOff()` | `YamaEngine/Audio/AudioSynthReal.cs` | 1039 |
| `AllpassFilter` | `AllpassFilter` | `AllpassFilter(int delaySamples, double feedback = 0.5)` | `YamaEngine/Audio/AudioDSPReal.cs` | 615 |
| `Ambient` | `AudioBus` | `static AudioBus Ambient` | `YamaEngine/Audio/AudioMixerSystem.cs` | 64 |
| `AmbientBus` | `AdvancedAudioEngine` | `AdvancedAudioBus? AmbientBus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1592 |
| `AmbientClass` | `SoundClassManager` | `SoundClassEntry AmbientClass` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1075 |
| `Analyze` | `SpectrumAnalyzer` | `double[] Analyze(float[] samples, int startOffset = 0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1041 |
| `Analyze` | `SpectrumAnalyzer` | `float[] Analyze(float[] samples, int sampleRate, int fftSize, WindowType window)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1066 |
| `Analyze` | `SpectrumAnalyzer` | `float[] Analyze(float[] samples, int channels, int sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1073 |
| `Analyze` | `VUMeter` | `void Analyze(float[] samples, int channels)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 581 |
| `AnalyzeBands` | `BandAnalyzer` | `Dictionary<FrequencyBand, float> AnalyzeBands(float[] spectrum, int sampleRate, int fftSize)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 320 |
| `AnySoloInTree` | `SoundClassTree` | `bool AnySoloInTree()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 579 |
| `Apply` | `FMODBus` | `void Apply()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 210 |
| `Apply` | `MixerSnapshot` | `void Apply(AudioMixer mixer)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 414 |
| `Apply` | `WindowFunctions` | `static void Apply(float[] data, WindowFunction type)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 85 |
| `ApplyADSR` | `AudioDSP` | `static float[] ApplyADSR(float[] buf, float attack, float decay, float sustain, float release, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 33 |
| `ApplyAttenuation` | `SoundAttenuator` | `SpatializationResult ApplyAttenuation(AudioInstance inst,` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 994 |
| `ApplyChorus` | `AudioDSP` | `static float[] ApplyChorus(float[] buf, float rate, float depth, float mix, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 89 |
| `ApplyCompressor` | `AudioDSP` | `static float[] ApplyCompressor(float[] buf, float threshold, float ratio, float attack, float release, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 114 |
| `ApplyDecay` | `IREditor` | `static ImpulseResponse ApplyDecay(ImpulseResponse ir, float decayTime)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 426 |
| `ApplyDecay` | `ImpulseResponse` | `void ApplyDecay(float decayFactor)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 117 |
| `ApplyDelay` | `AudioDSP` | `static float[] ApplyDelay(float[] buf, float delayTime, float feedback, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 103 |
| `ApplyDistortion` | `AudioDSP` | `static float[] ApplyDistortion(float[] buf, float drive)` | `YamaEngine/Audio/AudioDSP.cs` | 128 |
| `ApplyEQ` | `IREditor` | `static ImpulseResponse ApplyEQ(ImpulseResponse ir, float lowCutHz, float highCutHz)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 440 |
| `ApplyFlanger` | `AudioDSP` | `static float[] ApplyFlanger(float[] buf, float rate, float depth, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 76 |
| `ApplyGain` | `AudioBuffer` | `void ApplyGain(float gain)` | `YamaEngine/Audio/AudioDSPReal.cs` | 215 |
| `ApplyHighPass` | `AudioDSP` | `static float[] ApplyHighPass(float[] buf, float cutoff, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 57 |
| `ApplyLowPass` | `AudioDSP` | `static float[] ApplyLowPass(float[] buf, float cutoff, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 49 |
| `ApplyPatch` | `Synthesizer` | `void ApplyPatch(SynthPatch patch)` | `YamaEngine/Audio/AudioSynthReal.cs` | 943 |
| `ApplyReverb` | `AudioDSP` | `static float[] ApplyReverb(float[] buf, float decay, float delay, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 65 |
| `ApplyWindow` | `FFT` | `static void ApplyWindow(double[] buffer, double[] window)` | `YamaEngine/Audio/AudioDSPReal.cs` | 954 |
| `ApplyWindow` | `FFT` | `static void ApplyWindow(float[] buffer, double[] window)` | `YamaEngine/Audio/AudioDSPReal.cs` | 961 |
| `Artist` | `Mp3Info` | `string Artist` | `YamaEngine/Audio/Mp3Decoder.cs` | 61 |
| `Artist` | `VorbisInfo` | `string Artist` | `YamaEngine/Audio/VorbisDecoder.cs` | 47 |
| `AttachToBus` | `AudioAnalysisPipeline` | `void AttachToBus(AudioBus bus, AudioSystem system)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1331 |
| `AttachToInstance` | `AudioAnalysisPipeline` | `void AttachToInstance(AudioInstance instance, AudioSystem system)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1319 |
| `Attack` | `CompressorEffect` | `float Attack = 0.01f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 457 |
| `Attack` | `SynthPatch` | `double Attack` | `YamaEngine/Audio/AudioSynthReal.cs` | 834 |
| `AttackGain` | `TransientDesigner` | `double AttackGain` | `YamaEngine/Audio/AudioDSPReal.cs` | 1651 |
| `AttackTime` | `ADSR_Envelope` | `double AttackTime` | `YamaEngine/Audio/AudioSynthReal.cs` | 278 |
| `AttackTime` | `AudioCompressor` | `float AttackTime` | `YamaEngine/Audio/AudioEffectSystem.cs` | 326 |
| `AttackTime` | `AudioDucker` | `float AttackTime` | `YamaEngine/Audio/AudioMixerSystem.cs` | 467 |
| `AttackTime` | `Compressor` | `double AttackTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1237 |
| `AttackTime` | `Expander` | `double AttackTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1385 |
| `AttackTime` | `NoiseGate` | `double AttackTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1560 |
| `Attenuation` | `AttenuationNode` | `SoundAttenuationSettings? Attenuation` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1246 |
| `Attenuation` | `SoundCueResult` | `SoundAttenuationSettings? Attenuation` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1161 |
| `AttenuationCurve` | `AudioEvent3DProperties` | `AudioParameterCurve? AttenuationCurve` | `YamaEngine/Audio/AudioEventSystem.cs` | 439 |
| `AttenuationKeyframe` | `AttenuationKeyframe` | `AttenuationKeyframe(float time, float value)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 124 |
| `AttenuationModel` | `Audio3DSettings` | `DistanceAttenuationModel AttenuationModel` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 64 |
| `AttenuationModel` | `SoundAttenuationSettings` | `AttenuationModel AttenuationModel = AttenuationModel.Logarithmic` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 212 |
| `AttenuationNode` | `AttenuationNode` | `AttenuationNode(SoundCueNode? input = null, SoundAttenuationSettings? atten = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1247 |
| `AttenuationPerHit` | `AudioOcclusionCalculator` | `float AttenuationPerHit = 6f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1208 |
| `AttenuationShape` | `SoundAttenuationSettings` | `AttenuationShape AttenuationShape = AttenuationShape.Sphere` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 218 |
| `AudioBankManager` | `AudioBankManager` | `AudioBankManager()` | `YamaEngine/Audio/AudioBankSystem.cs` | 435 |
| `AudioBeatTracker` | `AudioBeatTracker` | `AudioBeatTracker()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 161 |
| `AudioBuffer` | `AudioBuffer` | `AudioBuffer(int channels, int frames, int sampleRate = 44100)` | `YamaEngine/Audio/AudioDSPReal.cs` | 96 |
| `AudioBus` | `AudioBus` | `AudioBus()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 236 |
| `AudioBus` | `AudioBus` | `AudioBus(string name) : this()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 241 |
| `AudioBusGraph` | `AudioBusGraph` | `AudioBusGraph()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 810 |
| `AudioBusGroup` | `AudioBusGroup` | `AudioBusGroup(AudioMixer mixer)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 361 |
| `AudioCallback` | `WasapiAudioOutput` | `delegate void AudioCallback(float[] buffer, int frames, int channels)` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 107 |
| `AudioChorus` | `AudioChorus` | `AudioChorus()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 695 |
| `AudioClip` | `AudioClip` | `AudioClip()` | `YamaEngine/Audio/AudioSystem.cs` | 39 |
| `AudioClip` | `AudioClip` | `AudioClip(string name, float duration, AudioType type = AudioType.SFX)` | `YamaEngine/Audio/AudioSystem.cs` | 40 |
| `AudioClipData` | `AudioClipData` | `AudioClipData()` | `YamaEngine/Audio/AudioMixer.cs` | 16 |
| `AudioCompressor` | `AudioCompressor` | `AudioCompressor()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 342 |
| `AudioCueEntry` | `AudioCueEntry` | `AudioCueEntry(string soundName, float weight = 1f, float minDelay = 0f, float maxDelay = 0f)` | `YamaEngine/Audio/AudioEventSystem.cs` | 288 |
| `AudioDelay` | `AudioDelay` | `AudioDelay()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 623 |
| `AudioDistortion` | `AudioDistortion` | `AudioDistortion()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 903 |
| `AudioEQ` | `AudioEQ` | `AudioEQ()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 274 |
| `AudioEffectChain` | `AudioEffectChain` | `AudioEffectChain()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1037 |
| `AudioEffectChain` | `AudioEffectChain` | `AudioEffectChain(string name)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1039 |
| `AudioEvent` | `AudioEvent` | `AudioEvent()` | `YamaEngine/Audio/AudioEventSystem.cs` | 492 |
| `AudioEventInstance` | `AudioEventInstance` | `AudioEventInstance(AudioEvent audioEvent)` | `YamaEngine/Audio/AudioEventSystem.cs` | 591 |
| `AudioFilter` | `AudioFilter` | `AudioFilter()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 117 |
| `AudioFilter` | `AudioFilter` | `AudioFilter(FilterType type, float cutoff, float q = 0.707f, float gainDb = 0f)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 119 |
| `AudioFlanger` | `AudioFlanger` | `AudioFlanger()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 769 |
| `AudioFormatDescriptor` | `AudioFormatDescriptor` | `AudioFormatDescriptor(int sampleRate = 44100, int bitsPerSample = 16,` | `YamaEngine/Audio/AudioDSPReal.cs` | 41 |
| `AudioLimiter` | `AudioLimiter` | `AudioLimiter()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 425 |
| `AudioListener` | `AudioListener` | `AudioListener()` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 158 |
| `AudioMemoryPool` | `AudioMemoryPool` | `AudioMemoryPool(int poolId)` | `YamaEngine/Audio/AudioBankSystem.cs` | 161 |
| `AudioMixer` | `AudioMixer` | `AudioMixer()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 653 |
| `AudioMixerBus` | `AudioMixerBus` | `AudioMixerBus(string name, BusType type, int channels = 2, double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioMixerReal.cs` | 310 |
| `AudioMixerChannel` | `PanLaw` | `AudioMixerChannel(string name, int inputChannels = 2, double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioMixerReal.cs` | 439 |
| `AudioMixerReal` | `AudioMixerReal` | `AudioMixerReal(int outputChannels = 2, double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioMixerReal.cs` | 583 |
| `AudioOcclusion` | `AudioOcclusion` | `AudioOcclusion(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 464 |
| `AudioParameterCurve` | `AudioParameterCurve` | `AudioParameterCurve()` | `YamaEngine/Audio/AudioEventSystem.cs` | 162 |
| `AudioParameterCurve` | `AudioParameterCurve` | `AudioParameterCurve(string name)` | `YamaEngine/Audio/AudioEventSystem.cs` | 164 |
| `AudioPhaser` | `AudioPhaser` | `AudioPhaser()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 829 |
| `AudioPitchShifter` | `AudioPitchShifter` | `AudioPitchShifter()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 968 |
| `AudioRaycastDelegate` | `AudioObstruction` | `delegate bool AudioRaycastDelegate(Vector3 from, Vector3 to, out AudioObstruction obstruction)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 224 |
| `AudioReverb` | `AudioReverb` | `AudioReverb()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 510 |
| `AudioReverbZone` | `AudioReverbZone` | `AudioReverbZone()` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 470 |
| `AudioSendReturn` | `AudioSendReturn` | `AudioSendReturn(string targetBusName, double sendLevel = 0.0,` | `YamaEngine/Audio/AudioMixerReal.cs` | 56 |
| `AudioSourceConfig` | `AudioSourceConfig` | `AudioSourceConfig()` | `YamaEngine/Audio/AudioMixer.cs` | 31 |
| `AudioStreamResampler` | `AudioStreamResampler` | `AudioStreamResampler(double inputSampleRate, double outputSampleRate,` | `YamaEngine/Audio/AudioDecoderReal.cs` | 572 |
| `AudioSwitch` | `AudioSwitch` | `AudioSwitch(string name = "")` | `YamaEngine/Audio/AudioEventSystem.cs` | 239 |
| `AudioSystem` | `AudioAnalyzerSystem` | `AudioSystem? AudioSystem` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1584 |
| `AudioSystem` | `AudioSystem` | `AudioSystem()` | `YamaEngine/Audio/AudioSystem.cs` | 120 |
| `AudioVoice` | `AudioVoice` | `AudioVoice()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 149 |
| `AuthoredPitch` | `InstanceSpatialState` | `float AuthoredPitch = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 875 |
| `AuthoredVolume` | `InstanceSpatialState` | `float AuthoredVolume = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 874 |
| `AutoPlay` | `AdvancedAudioSourceComponent` | `bool AutoPlay` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1483 |
| `AvailableRead` | `RingBuffer` | `int AvailableRead` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 77 |
| `AvailableWrite` | `RingBuffer` | `int AvailableWrite` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 80 |
| `Azimuth` | `SpatialAudioParams` | `float Azimuth` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2732 |
| `AzimuthCount` | `HRTFData` | `int AzimuthCount = 72` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 59 |
| `AzimuthRad` | `SpatializationResult` | `float AzimuthRad` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 626 |
| `B0` | `BiquadFilter` | `double B0` | `YamaEngine/Audio/AudioDSPReal.cs` | 274 |
| `B1` | `BiquadFilter` | `double B1` | `YamaEngine/Audio/AudioDSPReal.cs` | 275 |
| `B2` | `BiquadFilter` | `double B2` | `YamaEngine/Audio/AudioDSPReal.cs` | 276 |
| `B2` | `EQBand` | `float A0, A1, A2, B1, B2` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 333 |
| `BPM` | `AudioAnalysisSnapshot` | `float BPM` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1232 |
| `BPM` | `AudioSyncMarker` | `float BPM` | `YamaEngine/Audio/AudioSyncSystem.cs` | 74 |
| `BPM` | `BeatDetector` | `float BPM` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 395 |
| `BPM` | `TempoChangeEvent` | `float BPM` | `YamaEngine/Audio/AudioSyncSystem.cs` | 258 |
| `Backend` | `AdvancedAudioEngine` | `IAudioBackendAdvanced? Backend` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1531 |
| `Backend` | `AudioEngine` | `IAudioBackend? Backend` | `YamaEngine/Audio/AudioCoreSystem.cs` | 664 |
| `BackendType` | `CoreAudioBackend` | `AudioBackendType BackendType` | `YamaEngine/Audio/AudioCoreSystem.cs` | 301 |
| `BackendType` | `DummyAudioBackend` | `AudioBackendType BackendType` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1451 |
| `BackendType` | `MiniaudioBackend` | `AudioBackendType BackendType` | `YamaEngine/Audio/MiniaudioBackend.cs` | 13 |
| `BackendType` | `OpenALBackend` | `AudioBackendType BackendType` | `YamaEngine/Audio/AudioCoreSystem.cs` | 266 |
| `BackendType` | `OpenALSoftBackend` | `AudioBackendType BackendType` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 73 |
| `BackendType` | `SoftwareAudioBackend` | `AudioBackendType BackendType` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 30 |
| `BackendType` | `XAudio2Backend` | `AudioBackendType BackendType` | `YamaEngine/Audio/AudioCoreSystem.cs` | 282 |
| `BandAnalyzer` | `AudioAnalysisPipeline` | `BandAnalyzer BandAnalyzer` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1292 |
| `Bands` | `AudioEQ` | `List<EQBand> Bands` | `YamaEngine/Audio/AudioEffectSystem.cs` | 272 |
| `BankAlreadyLoaded` | `WwiseNative` | `const int BankAlreadyLoaded = 28` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 96 |
| `BankID` | `WwiseBank` | `uint BankID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 157 |
| `BankId` | `AudioBank` | `string BankId` | `YamaEngine/Audio/AudioBankSystem.cs` | 332 |
| `BankId` | `AudioBankReference` | `string BankId` | `YamaEngine/Audio/AudioBankSystem.cs` | 384 |
| `BankLoadCallback` | `AudioBankReference` | `delegate void BankLoadCallback(AudioBank bank, bool success)` | `YamaEngine/Audio/AudioBankSystem.cs` | 407 |
| `BankName` | `AudioEvent` | `string BankName` | `YamaEngine/Audio/AudioEventSystem.cs` | 490 |
| `BankName` | `SoundDefinition` | `string BankName` | `YamaEngine/Audio/AudioBankSystem.cs` | 121 |
| `BankName` | `WwiseBank` | `string BankName` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 158 |
| `Banks` | `WwiseAudioSystem` | `IReadOnlyDictionary<uint, WwiseBank> Banks` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 437 |
| `BaseCutoff` | `FilterMode` | `double BaseCutoff` | `YamaEngine/Audio/AudioSynthReal.cs` | 591 |
| `BaseDelay` | `AudioChorus` | `float BaseDelay` | `YamaEngine/Audio/AudioEffectSystem.cs` | 679 |
| `BaseDelay` | `AudioFlanger` | `float BaseDelay` | `YamaEngine/Audio/AudioEffectSystem.cs` | 752 |
| `BeatCallback` | `AudioSyncMarker` | `delegate void BeatCallback(int beat, int bar, double timePosition)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 110 |
| `BeatConfidence` | `AudioAnalysisSnapshot` | `float BeatConfidence` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1238 |
| `BeatDetected` | `AudioAnalysisSnapshot` | `bool BeatDetected` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1229 |
| `BeatDetector` | `AudioAnalysisPipeline` | `BeatDetector BeatDetector` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1293 |
| `BeatPhase` | `AudioAnalysisSnapshot` | `float BeatPhase` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1235 |
| `BesselI0` | `FFT` | `static double BesselI0(double x)` | `YamaEngine/Audio/AudioDSPReal.cs` | 971 |
| `BinFrequencies` | `AudioAnalysisSnapshot` | `float[] BinFrequencies = Array.Empty<float>()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1223 |
| `BinToFrequency` | `FFT` | `static double BinToFrequency(int bin, int fftSize, double sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 988 |
| `BindECS` | `AdvancedAudioEngine` | `void BindECS(EntityComponentSystem ecs)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1815 |
| `BiquadEffectAdapter` | `BiquadEffectAdapter` | `BiquadEffectAdapter(BiquadType type, double frequency, double q, double gainDb, int channels, double sampleRate)` | `YamaEngine/Audio/AudioMixerReal.cs` | 815 |
| `BiquadFilter` | `BiquadFilter` | `BiquadFilter(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 280 |
| `BiquadFilterType` | `FilterMode` | `BiquadType BiquadFilterType` | `YamaEngine/Audio/AudioSynthReal.cs` | 596 |
| `BitDepth` | `AudioDevice` | `int BitDepth` | `YamaEngine/Audio/AudioCoreSystem.cs` | 59 |
| `BitDepth` | `AudioDistortion` | `int BitDepth` | `YamaEngine/Audio/AudioEffectSystem.cs` | 901 |
| `BitPosition` | `FlacInfo` | `int BitPosition` | `YamaEngine/Audio/FlacDecoder.cs` | 171 |
| `BitPosition` | `VorbisInfo` | `int BitPosition` | `YamaEngine/Audio/VorbisDecoder.cs` | 250 |
| `Bitalloc` | `FrameInfo` | `readonly byte[] Bitalloc = new byte[64]` | `YamaEngine/Audio/Mp3Decoder.cs` | 1482 |
| `Bitrate` | `Mp3Info` | `int Bitrate` | `YamaEngine/Audio/Mp3Decoder.cs` | 53 |
| `BitrateKbps` | `FrameInfo` | `int BitrateKbps` | `YamaEngine/Audio/Mp3Decoder.cs` | 76 |
| `BitrateLower` | `VorbisInfo` | `int BitrateLower` | `YamaEngine/Audio/VorbisDecoder.cs` | 44 |
| `BitrateNominal` | `VorbisInfo` | `int BitrateNominal` | `YamaEngine/Audio/VorbisDecoder.cs` | 42 |
| `BitrateUpper` | `VorbisInfo` | `int BitrateUpper` | `YamaEngine/Audio/VorbisDecoder.cs` | 43 |
| `Bitrev` | `MdctLookup` | `int[] Bitrev` | `YamaEngine/Audio/VorbisDecoder.cs` | 1425 |
| `BitsPerSample` | `AudioFormatDescriptor` | `int BitsPerSample` | `YamaEngine/Audio/AudioDSPReal.cs` | 37 |
| `BitsPerSample` | `FlacInfo` | `int BitsPerSample` | `YamaEngine/Audio/FlacDecoder.cs` | 41 |
| `BitsPerSample` | `WavInfo` | `int BitsPerSample` | `YamaEngine/Audio/AudioDecoderReal.cs` | 37 |
| `BlockAlign` | `WavInfo` | `int BlockAlign` | `YamaEngine/Audio/AudioDecoderReal.cs` | 39 |
| `BlockSize` | `FlacInfo` | `int BlockSize` | `YamaEngine/Audio/FlacDecoder.cs` | 590 |
| `Blocksize0` | `VorbisInfo` | `int Blocksize0` | `YamaEngine/Audio/VorbisDecoder.cs` | 39 |
| `Blocksize1` | `VorbisInfo` | `int Blocksize1` | `YamaEngine/Audio/VorbisDecoder.cs` | 40 |
| `BookUnquantize` | `VorbisCodebook` | `static float[] BookUnquantize(VorbisCodebook b, int n, int[] sparsemap)` | `YamaEngine/Audio/VorbisDecoder.cs` | 377 |
| `Booklist` | `VorbisCodebook` | `int[] Booklist` | `YamaEngine/Audio/VorbisDecoder.cs` | 1141 |
| `Books` | `VorbisCodebook` | `int[] Books` | `YamaEngine/Audio/VorbisDecoder.cs` | 738 |
| `BoundBus` | `AudioAnalyzerComponent` | `AudioBus? BoundBus` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1568 |
| `BoundInstanceId` | `AudioAnalyzerComponent` | `Guid BoundInstanceId` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1565 |
| `BoundInstanceId` | `SoundAttenuationComponent` | `Guid BoundInstanceId` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 443 |
| `Buf` | `FrameInfo` | `byte[] Buf` | `YamaEngine/Audio/Mp3Decoder.cs` | 179 |
| `BufOffset` | `FrameInfo` | `int BufOffset` | `YamaEngine/Audio/Mp3Decoder.cs` | 180 |
| `Buffer` | `AudioVoice` | `AudioBuffer? Buffer` | `YamaEngine/Audio/AudioCoreSystem.cs` | 96 |
| `BufferFrames` | `WasapiAudioOutput` | `int BufferFrames` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 112 |
| `BufferLatencySeconds` | `NetworkStreamAudio` | `float BufferLatencySeconds` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 326 |
| `BufferMs` | `AudioAnalysisPipeline` | `int BufferMs = 300` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1281 |
| `BufferPool` | `AdvancedAudioEngine` | `AudioBufferPool BufferPool` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1544 |
| `BufferPool` | `AudioEngine` | `AudioBufferPool BufferPool` | `YamaEngine/Audio/AudioCoreSystem.cs` | 670 |
| `BufferSize` | `AudioDevice` | `int BufferSize` | `YamaEngine/Audio/AudioCoreSystem.cs` | 65 |
| `BufferStrategy` | `AudioStreamingManager` | `StreamingBufferStrategy BufferStrategy` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 511 |
| `Bus` | `AdvancedAudioInstance` | `AdvancedAudioBus? Bus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2754 |
| `Bus` | `AudioBusState` | `AudioBus Bus` | `YamaEngine/Audio/AudioSystem.cs` | 75 |
| `Bus` | `AudioInstance` | `AudioBus Bus = AudioBus.Master` | `YamaEngine/Audio/AudioSystem.cs` | 69 |
| `Bus` | `AudioSourceConfig` | `AudioBusType Bus = AudioBusType.SFX` | `YamaEngine/Audio/AudioMixer.cs` | 27 |
| `BusCount` | `AdvancedAudioEngine` | `int BusCount` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1599 |
| `BusCount` | `AudioSystem` | `int BusCount` | `YamaEngine/Audio/AudioSystem.cs` | 111 |
| `BusGraph` | `AdvancedAudioEngine` | `AudioBusGraph BusGraph` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1540 |
| `BusID` | `WwiseBus` | `uint BusID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 297 |
| `BusId` | `AudioBus` | `int BusId` | `YamaEngine/Audio/AudioMixerSystem.cs` | 69 |
| `BusId` | `AudioVoice` | `int BusId` | `YamaEngine/Audio/AudioCoreSystem.cs` | 136 |
| `BusLimiter` | `AudioMixerBus` | `Limiter BusLimiter` | `YamaEngine/Audio/AudioMixerReal.cs` | 304 |
| `BusName` | `AudioEvent` | `string BusName` | `YamaEngine/Audio/AudioEventSystem.cs` | 487 |
| `BusName` | `FMODAudioInstance` | `string BusName` | `YamaEngine/Audio/FMODAudioSystem.cs` | 176 |
| `BusName` | `WwiseBus` | `string BusName` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 298 |
| `BusPitches` | `MixerSnapshot` | `Dictionary<int, float> BusPitches` | `YamaEngine/Audio/AudioMixerSystem.cs` | 394 |
| `BusType` | `AdvancedAudioBus` | `string BusType = "SubMix"` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 727 |
| `BusVolumes` | `MixerSnapshot` | `Dictionary<int, float> BusVolumes` | `YamaEngine/Audio/AudioMixerSystem.cs` | 391 |
| `Buses` | `AudioMixerReal` | `IReadOnlyDictionary<string, AudioMixerBus> Buses` | `YamaEngine/Audio/AudioMixerReal.cs` | 579 |
| `Bypassed` | `AudioBusEffectSlot` | `bool Bypassed` | `YamaEngine/Audio/AudioMixerSystem.cs` | 45 |
| `Bypassed` | `AudioEffect` | `bool Bypassed` | `YamaEngine/Audio/AudioEffectSystem.cs` | 27 |
| `Bypassed` | `DSPChain` | `bool Bypassed` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 657 |
| `BytesPerSample` | `AudioFormatDescriptor` | `int BytesPerSample` | `YamaEngine/Audio/AudioDSPReal.cs` | 55 |
| `CH_BACK_LEFT` | `ChannelMapper` | `const int CH_BACK_LEFT = 4` | `YamaEngine/Audio/AudioSpatialReal.cs` | 883 |
| `CH_BACK_RIGHT` | `ChannelMapper` | `const int CH_BACK_RIGHT = 5` | `YamaEngine/Audio/AudioSpatialReal.cs` | 884 |
| `CH_FRONT_CENTER` | `ChannelMapper` | `const int CH_FRONT_CENTER = 2` | `YamaEngine/Audio/AudioSpatialReal.cs` | 881 |
| `CH_FRONT_LEFT` | `ChannelMapper` | `const int CH_FRONT_LEFT = 0` | `YamaEngine/Audio/AudioSpatialReal.cs` | 879 |
| `CH_FRONT_RIGHT` | `ChannelMapper` | `const int CH_FRONT_RIGHT = 1` | `YamaEngine/Audio/AudioSpatialReal.cs` | 880 |
| `CH_LOW_FREQ` | `ChannelMapper` | `const int CH_LOW_FREQ = 3;   // LFE` | `YamaEngine/Audio/AudioSpatialReal.cs` | 882 |
| `CH_SIDE_LEFT` | `ChannelMapper` | `const int CH_SIDE_LEFT = 6` | `YamaEngine/Audio/AudioSpatialReal.cs` | 885 |
| `CH_SIDE_RIGHT` | `ChannelMapper` | `const int CH_SIDE_RIGHT = 7` | `YamaEngine/Audio/AudioSpatialReal.cs` | 886 |
| `CachedDistance` | `InstanceSpatialState` | `float CachedDistance` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 887 |
| `CachedLowpassCutoff` | `InstanceSpatialState` | `float CachedLowpassCutoff` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 892 |
| `CachedReverbSend` | `InstanceSpatialState` | `float CachedReverbSend` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 891 |
| `CachedVolumeFactor` | `InstanceSpatialState` | `float CachedVolumeFactor = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 886 |
| `Calculate3D` | `Audio3DSpatializer` | `(float attenuation, float pan) Calculate3D(Vector3 sourcePos)` | `YamaEngine/Audio/AudioMixer.cs` | 64 |
| `CalculateAttenuation` | `Audio3DSettings` | `float CalculateAttenuation(float distance)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 97 |
| `CalculateAttenuation` | `AudioObstruction` | `float CalculateAttenuation()` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 212 |
| `CalculateBeatRange` | `AudioTempoMap` | `double CalculateBeatRange(double start, double end)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 327 |
| `CalculateDoppler` | `Audio3DSpatializer` | `float CalculateDoppler(Vector3 sourceVel, Vector3 listenerVel, float soundSpeed = 343f)` | `YamaEngine/Audio/AudioMixer.cs` | 79 |
| `CalculateFrequencyShift` | `DopplerEffect` | `float CalculateFrequencyShift(Vector3 sourcePos, Vector3 sourceVel,` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 490 |
| `CalculateOcclusion` | `AudioOcclusionCalculator` | `float CalculateOcclusion(Vector3 sourcePos, Vector3 listenerPos)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1213 |
| `CalculatePaths` | `AudioPropagation` | `List<AudioPropagationPath> CalculatePaths(` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 557 |
| `CalculateReflections` | `ReflectionSurface` | `List<(Vector3 hitPoint, float delay, float gain)> CalculateReflections(` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1258 |
| `CalculateSpatialParams` | `AdvancedAudioEngine` | `SpatialAudioParams CalculateSpatialParams(` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1850 |
| `CalculateTransitionFactor` | `AudioReverbZone` | `float CalculateTransitionFactor(Vector3 point)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 439 |
| `CalculatedDecayTime` | `ImpulseResponse` | `float CalculatedDecayTime` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 82 |
| `Callback` | `SyncCallbackEntry` | `Action<double, string>? Callback` | `YamaEngine/Audio/AudioSyncSystem.cs` | 504 |
| `Capacity` | `RingBuffer` | `int Capacity` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 74 |
| `Capture` | `MixerSnapshot` | `void Capture(AudioMixer mixer)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 406 |
| `Cave` | `AudioReverbPreset` | `static AudioReverbPreset Cave` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 356 |
| `CeilingDb` | `AudioLimiter` | `float CeilingDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 415 |
| `ChannelHandle` | `FMODAudioInstance` | `IntPtr ChannelHandle` | `YamaEngine/Audio/FMODAudioSystem.cs` | 159 |
| `ChannelLimiter` | `AudioMixerChannel` | `Limiter ChannelLimiter` | `YamaEngine/Audio/AudioMixerReal.cs` | 431 |
| `Channels` | `AdvancedAudioEngine` | `int Channels = 2` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1524 |
| `Channels` | `AdvancedAudioMixer` | `int Channels = 2` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1140 |
| `Channels` | `AudioBuffer` | `int Channels` | `YamaEngine/Audio/AudioDSPReal.cs` | 90 |
| `Channels` | `AudioClip` | `int Channels` | `YamaEngine/Audio/AudioSystem.cs` | 32 |
| `Channels` | `AudioDevice` | `int Channels` | `YamaEngine/Audio/AudioCoreSystem.cs` | 62 |
| `Channels` | `AudioFormatDescriptor` | `int Channels` | `YamaEngine/Audio/AudioDSPReal.cs` | 38 |
| `Channels` | `AudioMixerReal` | `IReadOnlyDictionary<string, AudioMixerChannel> Channels` | `YamaEngine/Audio/AudioMixerReal.cs` | 578 |
| `Channels` | `AudioSampleClip` | `int Channels = 1` | `YamaEngine/Audio/AudioSource.cs` | 94 |
| `Channels` | `AudioStream` | `int Channels` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 158 |
| `Channels` | `FlacInfo` | `int Channels` | `YamaEngine/Audio/FlacDecoder.cs` | 40 |
| `Channels` | `FlacInfo` | `int[][] Channels` | `YamaEngine/Audio/FlacDecoder.cs` | 591 |
| `Channels` | `FrameInfo` | `int Channels` | `YamaEngine/Audio/Mp3Decoder.cs` | 73 |
| `Channels` | `ImpulseResponse` | `int Channels` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 67 |
| `Channels` | `Mp3Info` | `int Channels` | `YamaEngine/Audio/Mp3Decoder.cs` | 52 |
| `Channels` | `SoftwareAudioBackend` | `int Channels` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 37 |
| `Channels` | `StreamingAudioSource` | `int Channels = 2` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1291 |
| `Channels` | `VorbisInfo` | `int Channels` | `YamaEngine/Audio/VorbisDecoder.cs` | 38 |
| `Channels` | `WasapiAudioOutput` | `int Channels` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 111 |
| `Channels` | `WavInfo` | `int Channels` | `YamaEngine/Audio/AudioDecoderReal.cs` | 36 |
| `ChildBuses` | `AudioBus` | `List<AudioBus> ChildBuses` | `YamaEngine/Audio/AudioMixerSystem.cs` | 96 |
| `Children` | `SoundClassEntry` | `List<SoundClassEntry> Children` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1011 |
| `Chmuxlist` | `VorbisCodebook` | `int[] Chmuxlist` | `YamaEngine/Audio/VorbisDecoder.cs` | 1360 |
| `ChorusEffect` | `ChorusEffect` | `ChorusEffect()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 586 |
| `ClassBook` | `VorbisCodebook` | `int[] ClassDim, ClassSubs, ClassBook` | `YamaEngine/Audio/VorbisDecoder.cs` | 742 |
| `ClassName` | `ClassNode` | `string? ClassName` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1275 |
| `ClassName` | `InstanceSpatialState` | `string? ClassName` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 877 |
| `ClassName` | `SoundAttenuationComponent` | `string? ClassName` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 444 |
| `ClassName` | `SoundCueResult` | `string? ClassName` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1163 |
| `ClassName` | `SoundMixClassOverride` | `string ClassName` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 604 |
| `ClassNode` | `ClassNode` | `ClassNode(SoundCueNode? input = null, string? className = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1276 |
| `ClassSubbook` | `VorbisCodebook` | `int[][] ClassSubbook` | `YamaEngine/Audio/VorbisDecoder.cs` | 743 |
| `ClassTree` | `SoundAttenuationSystem` | `SoundClassTree ClassTree` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1378 |
| `Clear` | `AttenuationCurve` | `void Clear()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 146 |
| `Clear` | `AudioBuffer` | `void Clear()` | `YamaEngine/Audio/AudioDSPReal.cs` | 133 |
| `Clear` | `AudioBufferPool` | `void Clear()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 608 |
| `Clear` | `AudioEffectChain` | `void Clear()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1048 |
| `Clear` | `AudioSyncCallbackManager` | `void Clear()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 550 |
| `Clear` | `AudioSystem` | `void Clear()` | `YamaEngine/Audio/AudioSystem.cs` | 415 |
| `Clear` | `DSPChain` | `void Clear()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 669 |
| `Clear` | `RingBuffer` | `void Clear()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 130 |
| `Clear` | `SoftwareAudioBackend` | `void Clear()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 70 |
| `Clear` | `VoiceChatManager` | `void Clear()` | `YamaEngine/Audio/AudioMixer.cs` | 152 |
| `ClearAllMixes` | `SoundMixManager` | `void ClearAllMixes()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 669 |
| `ClearByType` | `AudioSyncCallbackManager` | `void ClearByType(SyncCallbackType type)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 556 |
| `ClearCache` | `IRLoader` | `void ClearCache()` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 299 |
| `ClearInput` | `AudioMixerBus` | `void ClearInput()` | `YamaEngine/Audio/AudioMixerReal.cs` | 326 |
| `ClearMixBuffer` | `AudioBus` | `void ClearMixBuffer()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 201 |
| `ClearSurfaces` | `ReflectionSurface` | `void ClearSurfaces()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1255 |
| `Clip` | `AdvancedAudioInstance` | `AudioClip? Clip` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2742 |
| `Clip` | `AudioInstance` | `AudioClip Clip` | `YamaEngine/Audio/AudioSystem.cs` | 51 |
| `Clip` | `AudioSource` | `AudioSampleClip? Clip` | `YamaEngine/Audio/AudioSource.cs` | 16 |
| `Clip` | `AudioSourceConfig` | `string Id; public AudioClipData? Clip` | `YamaEngine/Audio/AudioMixer.cs` | 21 |
| `Clip` | `FMODAudioInstance` | `FMODAudioClip? Clip` | `YamaEngine/Audio/FMODAudioSystem.cs` | 158 |
| `Clip` | `SoundCueResult` | `AudioClip? Clip` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1156 |
| `Clip` | `WavePlayerNode` | `AudioClip? Clip` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1175 |
| `ClipCount` | `AdvancedAudioEngine` | `int ClipCount` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1597 |
| `ClipCount` | `AudioSystem` | `int ClipCount` | `YamaEngine/Audio/AudioSystem.cs` | 109 |
| `ClipId` | `AdvancedAudioSourceComponent` | `Guid ClipId` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1475 |
| `Clipping` | `MasterBus` | `bool Clipping` | `YamaEngine/Audio/AudioMixerSystem.cs` | 276 |
| `ClockMode` | `MIDISync` | `MIDIClockMode ClockMode` | `YamaEngine/Audio/AudioSyncSystem.cs` | 570 |
| `Clone` | `AudioFormatDescriptor` | `AudioFormatDescriptor Clone()` | `YamaEngine/Audio/AudioDSPReal.cs` | 72 |
| `Close` | `AudioStream` | `abstract void Close()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 183 |
| `Close` | `FileStreamAudio` | `override void Close()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 240 |
| `Close` | `MemoryStreamAudio` | `override void Close()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 432 |
| `Close` | `NetworkStreamAudio` | `override void Close()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 350 |
| `CloseAll` | `AudioStreamingManager` | `void CloseAll()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 559 |
| `CloseStream` | `AudioStreamingManager` | `void CloseStream(AudioStream stream)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 549 |
| `Coefficient` | `WindowFunctions` | `static float Coefficient(int i, int n, WindowFunction type)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 129 |
| `CombFilter` | `CombFilter` | `CombFilter(int delaySamples, double feedback = 0.5, double damping = 0.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 673 |
| `Compressor` | `Compressor` | `Compressor(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1244 |
| `CompressorEffect` | `CompressorEffect` | `CompressorEffect()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 468 |
| `CompressorEffectAdapter` | `CompressorEffectAdapter` | `CompressorEffectAdapter(double threshold, double ratio, double attack, double release,` | `YamaEngine/Audio/AudioMixerReal.cs` | 853 |
| `ComputeAirAbsorptionCutoff` | `SoundAttenuationSettings` | `float ComputeAirAbsorptionCutoff(float distance)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 400 |
| `ComputeAttenuation` | `SoundAttenuationSettings` | `float ComputeAttenuation(Vector3 sourcePos, Vector3 listenerPos, Quaternion listenerRot)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 274 |
| `ComputeDirectivityFactor` | `SoundAttenuationSettings` | `float ComputeDirectivityFactor(Vector3 sourcePos, Vector3 sourceForward,` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 410 |
| `ComputeDopplerPitch` | `SoundAttenuationSettings` | `float ComputeDopplerPitch(Vector3 sourceVel, Vector3 listenerVel)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 384 |
| `ComputeFinalPitch` | `SoundClassTree` | `float ComputeFinalPitch(string name)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 542 |
| `ComputeFinalVolume` | `SoundClassTree` | `float ComputeFinalVolume(string name)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 526 |
| `ComputeFingerprint` | `AudioFingerprinter` | `int[] ComputeFingerprint(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1158 |
| `ComputeGain` | `DistanceAttenuation` | `double ComputeGain(double distance)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 237 |
| `ComputePan` | `SoundAttenuator` | `float ComputePan(Vector3 sourcePos, AudioListener listener, float spread = 1f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1094 |
| `ComputePitchRatio` | `DopplerEffectReal` | `double ComputePitchRatio(` | `YamaEngine/Audio/AudioSpatialReal.cs` | 325 |
| `ComputeReverbSend` | `SoundAttenuationSettings` | `float ComputeReverbSend(float distance)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 429 |
| `Concurrency` | `ConcurrencyNode` | `SoundConcurrency? Concurrency` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1261 |
| `Concurrency` | `InstanceSpatialState` | `SoundConcurrency? Concurrency` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 878 |
| `Concurrency` | `SoundAttenuationComponent` | `SoundConcurrency? Concurrency` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 445 |
| `Concurrency` | `SoundCueResult` | `SoundConcurrency? Concurrency` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1162 |
| `ConcurrencyGroup` | `SoundConcurrency` | `string ConcurrencyGroup = "Default"` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 757 |
| `ConcurrencyManager` | `SoundAttenuationSystem` | `SoundConcurrencyManager ConcurrencyManager` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1380 |
| `ConcurrencyNode` | `ConcurrencyNode` | `ConcurrencyNode(SoundCueNode? input = null, SoundConcurrency? concurrency = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1262 |
| `ConeGain` | `SpatializationResult` | `float ConeGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 646 |
| `ConeSettings` | `SoundAttenuationSettings` | `ConeSettings ConeSettings = ConeSettings.Default` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 224 |
| `Confidence` | `BeatDetector` | `float Confidence` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 401 |
| `Connect` | `AudioBusGraph` | `void Connect(Guid fromId, Guid toId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 844 |
| `ContainsPoint` | `AudioReverbZone` | `bool ContainsPoint(Vector3 point)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 428 |
| `ConvolutionReverb` | `ConvolutionReverb` | `ConvolutionReverb(int blockSize = 512, double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 537 |
| `Convolve` | `AudioDSP` | `static float[] Convolve(float[] a, float[] b)` | `YamaEngine/Audio/AudioDSP.cs` | 189 |
| `Corridor` | `AudioReverbPreset` | `static AudioReverbPreset Corridor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 353 |
| `CouplingAng` | `VorbisCodebook` | `int[] CouplingMag, CouplingAng` | `YamaEngine/Audio/VorbisDecoder.cs` | 1359 |
| `CouplingSteps` | `VorbisCodebook` | `int CouplingSteps` | `YamaEngine/Audio/VorbisDecoder.cs` | 1358 |
| `CreateAuxBus` | `AudioBusGraph` | `AdvancedAudioBus CreateAuxBus(string name, Guid targetId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 836 |
| `CreateBus` | `AudioBusGraph` | `AdvancedAudioBus CreateBus(string name, string busType = "SubMix")` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 816 |
| `CreateBus` | `AudioMixerReal` | `AudioMixerBus CreateBus(string name, BusType type)` | `YamaEngine/Audio/AudioMixerReal.cs` | 611 |
| `CreateChannel` | `AudioMixerReal` | `AudioMixerChannel CreateChannel(string name, int inputChannels = 2)` | `YamaEngine/Audio/AudioMixerReal.cs` | 618 |
| `CreateChildBus` | `AudioBusGraph` | `AdvancedAudioBus CreateChildBus(string name, Guid parentId, string busType = "SubMix")` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 824 |
| `CreateClass` | `SoundClassManager` | `SoundClassEntry CreateClass(string name, SoundClassEntry parent)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1099 |
| `CreateExplosionSound` | `AudioDemo` | `static AudioSampleClip CreateExplosionSound(float sampleRate = 48000)` | `YamaEngine/Audio/AudioDemo.cs` | 63 |
| `CreateInstance` | `AudioEvent` | `AudioEventInstance CreateInstance()` | `YamaEngine/Audio/AudioEventSystem.cs` | 515 |
| `CreateListener` | `WwiseAudioSystem` | `WwiseAudioListener CreateListener(uint index = 0)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 593 |
| `CreateMemoryPool` | `AudioBankManager` | `AudioMemoryPool CreateMemoryPool(int poolId, string name, long maxCapacity = 0)` | `YamaEngine/Audio/AudioBankSystem.cs` | 567 |
| `CreateSineWave` | `AudioDemo` | `static AudioSampleClip CreateSineWave(float frequency, float duration, float sampleRate = 48000)` | `YamaEngine/Audio/AudioDemo.cs` | 18 |
| `CreateSource` | `WwiseAudioSystem` | `WwiseAudioSource CreateSource(ulong gameObjectID, string? name = null)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 573 |
| `CreateStandardGroups` | `AudioBusGroup` | `void CreateStandardGroups(MasterBus master)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 334 |
| `CreateStreamingSource` | `AdvancedAudioEngine` | `StreamingAudioSource CreateStreamingSource(string filePath, float duration)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2257 |
| `CreateTestTone` | `AudioDemo` | `static AudioSampleClip CreateTestTone(float duration = 1.0f, float sampleRate = 48000)` | `YamaEngine/Audio/AudioDemo.cs` | 89 |
| `CreateVoice` | `AudioEngine` | `AudioVoice CreateVoice(AudioBuffer buffer)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 826 |
| `CreateVoice3D` | `AudioEngine` | `AudioVoice CreateVoice3D(AudioBuffer buffer, Vector3 position)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 835 |
| `CreateWhiteNoise` | `AudioDemo` | `static AudioSampleClip CreateWhiteNoise(float duration, float sampleRate = 48000)` | `YamaEngine/Audio/AudioDemo.cs` | 40 |
| `CreatedTime` | `AudioEventInstance` | `DateTime CreatedTime` | `YamaEngine/Audio/AudioEventSystem.cs` | 579 |
| `CrossfadeDuration` | `SeamlessLoop` | `float CrossfadeDuration` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 652 |
| `CrossfadeProgress` | `SeamlessLoop` | `float CrossfadeProgress` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 676 |
| `CrossfadeTime` | `AudioCue` | `float CrossfadeTime` | `YamaEngine/Audio/AudioEventSystem.cs` | 310 |
| `Crossfader` | `AdvancedAudioEngine` | `AudioCrossfader Crossfader` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1552 |
| `Cue` | `AudioEvent` | `AudioCue? Cue` | `YamaEngine/Audio/AudioEventSystem.cs` | 478 |
| `CuePlayer` | `SoundAttenuationSystem` | `SoundCuePlayer CuePlayer` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1383 |
| `Culling` | `AudioSourceConfig` | `AudioCulling Culling = AudioCulling.DistanceCull` | `YamaEngine/Audio/AudioMixer.cs` | 26 |
| `CurrentBPM` | `AudioBeatTracker` | `float CurrentBPM` | `YamaEngine/Audio/AudioSyncSystem.cs` | 116 |
| `CurrentBPM` | `MIDISync` | `float CurrentBPM` | `YamaEngine/Audio/AudioSyncSystem.cs` | 576 |
| `CurrentBar` | `AudioBeatTracker` | `int CurrentBar` | `YamaEngine/Audio/AudioSyncSystem.cs` | 128 |
| `CurrentBeat` | `AudioBeatTracker` | `int CurrentBeat` | `YamaEngine/Audio/AudioSyncSystem.cs` | 125 |
| `CurrentCueIndex` | `AudioEventInstance` | `int CurrentCueIndex` | `YamaEngine/Audio/AudioEventSystem.cs` | 564 |
| `CurrentCueSound` | `AudioEventInstance` | `string? CurrentCueSound` | `YamaEngine/Audio/AudioEventSystem.cs` | 561 |
| `CurrentDevice` | `AudioEngine` | `AudioDevice? CurrentDevice` | `YamaEngine/Audio/AudioCoreSystem.cs` | 667 |
| `CurrentDevice` | `CoreAudioBackend` | `AudioDevice? CurrentDevice` | `YamaEngine/Audio/AudioCoreSystem.cs` | 302 |
| `CurrentDevice` | `OpenALBackend` | `AudioDevice? CurrentDevice` | `YamaEngine/Audio/AudioCoreSystem.cs` | 267 |
| `CurrentDevice` | `XAudio2Backend` | `AudioDevice? CurrentDevice` | `YamaEngine/Audio/AudioCoreSystem.cs` | 283 |
| `CurrentFrame` | `AudioVoice` | `int CurrentFrame` | `YamaEngine/Audio/AudioCoreSystem.cs` | 115 |
| `CurrentGainReduction` | `Compressor` | `double CurrentGainReduction` | `YamaEngine/Audio/AudioDSPReal.cs` | 1242 |
| `CurrentHRTF` | `HRTFConvolver` | `HRTFData CurrentHRTF` | `YamaEngine/Audio/AudioSpatialReal.cs` | 39 |
| `CurrentPatch` | `Synthesizer` | `SynthPatch CurrentPatch` | `YamaEngine/Audio/AudioSynthReal.cs` | 885 |
| `CurrentPitch` | `AudioSourceInstance` | `float PlaybackTime, CurrentVolume, CurrentPitch` | `YamaEngine/Audio/AudioMixer.cs` | 37 |
| `CurrentPosition` | `AudioStream` | `float CurrentPosition` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 167 |
| `CurrentPreset` | `AudioReverbZoneManager` | `AudioReverbPreset CurrentPreset` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 744 |
| `CurrentProgress` | `AudioDucker` | `float CurrentProgress` | `YamaEngine/Audio/AudioMixerSystem.cs` | 485 |
| `CurrentTime` | `AudioBeatTracker` | `double CurrentTime` | `YamaEngine/Audio/AudioSyncSystem.cs` | 131 |
| `CurrentTime` | `AudioTimeline` | `double CurrentTime` | `YamaEngine/Audio/AudioSyncSystem.cs` | 385 |
| `CurrentTimeCode` | `SMPTEClock` | `SMPTETimeCode CurrentTimeCode` | `YamaEngine/Audio/AudioSyncSystem.cs` | 723 |
| `CurrentValue` | `ADSR_Envelope` | `double CurrentValue` | `YamaEngine/Audio/AudioSynthReal.cs` | 283 |
| `CurrentValue` | `AudioSwitch` | `int CurrentValue` | `YamaEngine/Audio/AudioEventSystem.cs` | 231 |
| `CurrentWeight` | `ActiveMixState` | `float CurrentWeight` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 639 |
| `Curve` | `FadeCurve` | `FadeCurve Curve = FadeCurve.EqualPower` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1365 |
| `CurvePoint` | `CurvePoint` | `CurvePoint(float x, float y)` | `YamaEngine/Audio/AudioEventSystem.cs` | 137 |
| `CustomCurve` | `Audio3DSettings` | `AudioParameterCurve? CustomCurve` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 85 |
| `CustomCurve` | `DistanceAttenuation` | `List<(double distance, double gain)> CustomCurve` | `YamaEngine/Audio/AudioSpatialReal.cs` | 227 |
| `Cutoff` | `SynthPatch` | `double Cutoff` | `YamaEngine/Audio/AudioSynthReal.cs` | 838 |
| `CutoffFrequency` | `AudioFilter` | `float CutoffFrequency` | `YamaEngine/Audio/AudioEffectSystem.cs` | 103 |
| `CutoffHz` | `BeatDetector` | `float CutoffHz = 150f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 389 |
| `CutoffModAmount` | `FilterMode` | `double CutoffModAmount` | `YamaEngine/Audio/AudioSynthReal.cs` | 593 |
| `CutoffModAmount` | `SynthPatch` | `double CutoffModAmount` | `YamaEngine/Audio/AudioSynthReal.cs` | 840 |
| `Damping` | `AlgorithmicReverb` | `double Damping` | `YamaEngine/Audio/AudioSpatialReal.cs` | 708 |
| `Damping` | `CombFilter` | `double Damping` | `YamaEngine/Audio/AudioDSPReal.cs` | 667 |
| `Damping` | `ReverbEffect` | `float Damping = 0.5f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 218 |
| `Data` | `AudioClip` | `byte[] Data` | `YamaEngine/Audio/AudioSystem.cs` | 37 |
| `Data` | `ImpulseResponse` | `float[] Data` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 61 |
| `Data` | `VorbisInfo` | `byte[] Data` | `YamaEngine/Audio/VorbisDecoder.cs` | 124 |
| `DataHandle` | `CoreAudioBackend` | `System.Runtime.InteropServices.GCHandle DataHandle` | `YamaEngine/Audio/AudioCoreSystem.cs` | 521 |
| `DataHandle` | `MiniaudioBackend` | `GCHandle DataHandle` | `YamaEngine/Audio/MiniaudioBackend.cs` | 170 |
| `DataOffset` | `WavInfo` | `int DataOffset` | `YamaEngine/Audio/AudioDecoderReal.cs` | 40 |
| `DataSize` | `WavInfo` | `int DataSize` | `YamaEngine/Audio/AudioDecoderReal.cs` | 41 |
| `DbToLinear` | `AudioOcclusionCalculator` | `static float DbToLinear(float db)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1222 |
| `DbToLinear` | `LevelMeter` | `static double DbToLinear(double db)` | `YamaEngine/Audio/AudioMixerReal.cs` | 270 |
| `Deallocate` | `AudioMemoryPool` | `void Deallocate(long bytes)` | `YamaEngine/Audio/AudioBankSystem.cs` | 176 |
| `Decay` | `SynthPatch` | `double Decay` | `YamaEngine/Audio/AudioSynthReal.cs` | 835 |
| `DecayTime` | `ADSR_Envelope` | `double DecayTime` | `YamaEngine/Audio/AudioSynthReal.cs` | 279 |
| `DecayTime` | `AudioReverb` | `float DecayTime` | `YamaEngine/Audio/AudioEffectSystem.cs` | 475 |
| `DecayTime` | `AudioReverbPreset` | `float DecayTime` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 294 |
| `DecayTime` | `ReverbEffect` | `float DecayTime = 2f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 220 |
| `DecodeAll` | `FlacInfo` | `float[] DecodeAll()` | `YamaEngine/Audio/FlacDecoder.cs` | 343 |
| `DecodeAll` | `FrameInfo` | `float[] DecodeAll()` | `YamaEngine/Audio/Mp3Decoder.cs` | 285 |
| `DecodeAll` | `VorbisInfo` | `float[] DecodeAll()` | `YamaEngine/Audio/VorbisDecoder.cs` | 89 |
| `DecodeAll` | `WavDecoder` | `float[] DecodeAll()` | `YamaEngine/Audio/AudioDecoderReal.cs` | 249 |
| `DecodeFrame` | `FrameInfo` | `int DecodeFrame(byte[] mp3, int mp3Offset, int mp3Bytes, float[] pcm, FrameInfo info)` | `YamaEngine/Audio/Mp3Decoder.cs` | 1657 |
| `DecodeMonoRange` | `PcmSampleUtils` | `static float[] DecodeMonoRange(AudioClip clip, int startFrame, int count)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 195 |
| `DecodeRange` | `WavDecoder` | `float[] DecodeRange(int startSample, int numSamples)` | `YamaEngine/Audio/AudioDecoderReal.cs` | 505 |
| `DecodedBuffer` | `SoundDefinition` | `AudioBuffer? DecodedBuffer` | `YamaEngine/Audio/AudioBankSystem.cs` | 109 |
| `Decodemap` | `VorbisCodebook` | `int[][] Decodemap` | `YamaEngine/Audio/VorbisDecoder.cs` | 1147 |
| `Default` | `ConeSettings` | `static ConeSettings Default` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 191 |
| `Default` | `SoundAttenuationSettings` | `static SoundAttenuationSettings Default` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 436 |
| `DefaultBPM` | `AudioTempoMap` | `float DefaultBPM` | `YamaEngine/Audio/AudioSyncSystem.cs` | 271 |
| `DefaultBuses` | `FMODAudioSystem` | `static readonly string[] DefaultBuses =` | `YamaEngine/Audio/FMODAudioSystem.cs` | 259 |
| `DefaultDenominator` | `AudioTempoMap` | `int DefaultDenominator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 277 |
| `DefaultNumerator` | `AudioTempoMap` | `int DefaultNumerator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 274 |
| `DefaultPitch` | `AudioEvent` | `float DefaultPitch` | `YamaEngine/Audio/AudioEventSystem.cs` | 472 |
| `DefaultPriority` | `SoundClassEntry` | `int DefaultPriority = 100` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1015 |
| `DefaultSettings` | `SoundAttenuationSystem` | `SoundAttenuationSettings DefaultSettings = SoundAttenuationSettings.Default` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1368 |
| `DefaultValue` | `AudioEventParameter` | `float DefaultValue` | `YamaEngine/Audio/AudioEventSystem.cs` | 93 |
| `DefaultVolume` | `AudioEvent` | `float DefaultVolume` | `YamaEngine/Audio/AudioEventSystem.cs` | 469 |
| `Delay` | `AudioPropagationPath` | `float Delay` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 529 |
| `Delay` | `DelayNode` | `float Delay = 0f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1214 |
| `Delay` | `SoundCueResult` | `float Delay` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1160 |
| `DelayEffect` | `DelayEffect` | `DelayEffect()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 527 |
| `DelayNode` | `DelayNode` | `DelayNode(SoundCueNode? input = null, float delay = 0f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1215 |
| `DelayTime` | `AudioDelay` | `float DelayTime` | `YamaEngine/Audio/AudioEffectSystem.cs` | 603 |
| `DelayTime` | `DelayEffect` | `float DelayTime = 0.3f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 516 |
| `DelayTime` | `LFO` | `double DelayTime` | `YamaEngine/Audio/AudioSynthReal.cs` | 468 |
| `DeltaTime` | `BandAnalyzer` | `float DeltaTime` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 308 |
| `Denominator` | `AudioBeatTracker` | `int Denominator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 122 |
| `Denominator` | `AudioSyncMarker` | `int Denominator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 80 |
| `Denominator` | `TempoChangeEvent` | `int Denominator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 264 |
| `Density` | `AudioReverb` | `float Density` | `YamaEngine/Audio/AudioEffectSystem.cs` | 484 |
| `Density` | `AudioReverbPreset` | `float Density` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 303 |
| `Dependencies` | `AudioBank` | `List<string> Dependencies` | `YamaEngine/Audio/AudioBankSystem.cs` | 350 |
| `Depth` | `AudioChorus` | `float Depth` | `YamaEngine/Audio/AudioEffectSystem.cs` | 682 |
| `Depth` | `AudioFlanger` | `float Depth` | `YamaEngine/Audio/AudioEffectSystem.cs` | 755 |
| `Depth` | `AudioPhaser` | `float Depth` | `YamaEngine/Audio/AudioEffectSystem.cs` | 817 |
| `Depth` | `ChorusEffect` | `float Depth = 5f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 575 |
| `Depth` | `LFO` | `double Depth` | `YamaEngine/Audio/AudioSynthReal.cs` | 466 |
| `Description` | `ImpulseResponse` | `string Description` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 58 |
| `DestroySource` | `WwiseAudioSystem` | `void DestroySource(ulong gameObjectID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 583 |
| `DestroyVoice` | `AudioEngine` | `void DestroyVoice(AudioVoice voice)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 849 |
| `Detach` | `AudioAnalysisPipeline` | `void Detach()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1341 |
| `DetectPitch` | `PitchDetector` | `float DetectPitch(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 634 |
| `Detune` | `Oscillator` | `double Detune` | `YamaEngine/Audio/AudioSynthReal.cs` | 67 |
| `Detune` | `SynthPatch` | `double Detune` | `YamaEngine/Audio/AudioSynthReal.cs` | 844 |
| `Detune` | `SynthVoice` | `double Detune` | `YamaEngine/Audio/AudioSynthReal.cs` | 712 |
| `DeviceId` | `AudioDevice` | `string DeviceId` | `YamaEngine/Audio/AudioCoreSystem.cs` | 50 |
| `DeviceName` | `AudioDevice` | `string DeviceName` | `YamaEngine/Audio/AudioCoreSystem.cs` | 53 |
| `DeviceVolume` | `MasterBus` | `float DeviceVolume` | `YamaEngine/Audio/AudioMixerSystem.cs` | 255 |
| `Devirtualize` | `AudioEventInstance` | `void Devirtualize()` | `YamaEngine/Audio/AudioEventSystem.cs` | 715 |
| `Diffusion` | `AudioReverb` | `float Diffusion` | `YamaEngine/Audio/AudioEffectSystem.cs` | 481 |
| `Diffusion` | `AudioReverbPreset` | `float Diffusion` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 300 |
| `DirectivityFactor` | `SpatializationResult` | `float DirectivityFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 624 |
| `Disconnect` | `AudioBusGraph` | `void Disconnect(Guid fromId, Guid toId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 852 |
| `Dispose` | `AdvancedAudioEngine` | `void Dispose()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2663 |
| `Dispose` | `AudioBankManager` | `void Dispose()` | `YamaEngine/Audio/AudioBankSystem.cs` | 644 |
| `Dispose` | `AudioBuffer` | `void Dispose()` | `YamaEngine/Audio/AudioDSPReal.cs` | 226 |
| `Dispose` | `AudioBufferPool` | `void Dispose()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 622 |
| `Dispose` | `AudioEffect` | `void Dispose()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 50 |
| `Dispose` | `AudioEffectChain` | `void Dispose()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1122 |
| `Dispose` | `AudioEngine` | `void Dispose()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 759 |
| `Dispose` | `AudioEventInstance` | `void Dispose()` | `YamaEngine/Audio/AudioEventSystem.cs` | 747 |
| `Dispose` | `AudioEventManager` | `void Dispose()` | `YamaEngine/Audio/AudioEventSystem.cs` | 885 |
| `Dispose` | `AudioMemoryPool` | `void Dispose()` | `YamaEngine/Audio/AudioBankSystem.cs` | 311 |
| `Dispose` | `AudioMixer` | `void Dispose()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 770 |
| `Dispose` | `AudioStream` | `void Dispose()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 188 |
| `Dispose` | `AudioStreamingManager` | `void Dispose()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 634 |
| `Dispose` | `AudioVoice` | `void Dispose()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 217 |
| `Dispose` | `CoreAudioBackend` | `void Dispose()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 538 |
| `Dispose` | `FMODAudioSystem` | `void Dispose()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 575 |
| `Dispose` | `ImpulseResponse` | `void Dispose()` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 168 |
| `Dispose` | `OpenALBackend` | `void Dispose()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 276 |
| `Dispose` | `SeamlessLoop` | `void Dispose()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 764 |
| `Dispose` | `WasapiAudioOutput` | `void Dispose()` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 275 |
| `Dispose` | `WavDecoder` | `void Dispose()` | `YamaEngine/Audio/AudioDecoderReal.cs` | 524 |
| `Dispose` | `WwiseAudioListener` | `void Dispose()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 415 |
| `Dispose` | `WwiseAudioSource` | `void Dispose()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 385 |
| `Dispose` | `WwiseAudioSystem` | `void Dispose()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 477 |
| `Dispose` | `WwiseBank` | `void Dispose()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 185 |
| `Dispose` | `WwiseBus` | `void Dispose()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 322 |
| `Dispose` | `XAudio2Backend` | `void Dispose()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 292 |
| `DistType` | `AudioDistortion` | `DistortionType DistType` | `YamaEngine/Audio/AudioEffectSystem.cs` | 889 |
| `Distance` | `SpatialAudioParams` | `float Distance` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2730 |
| `Distance` | `SpatializationResult` | `float Distance` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 610 |
| `DistanceAtten` | `SpatialAudioProcessor` | `DistanceAttenuation DistanceAtten` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1008 |
| `DistanceAttenuation` | `DistanceAttenuation` | `DistanceAttenuation()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 229 |
| `DistanceGain` | `SpatialAudioParams` | `float DistanceGain` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2731 |
| `DistanceGain` | `SpatializationResult` | `float DistanceGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 637 |
| `Doppler` | `AudioSpatializer` | `DopplerEffect Doppler` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 660 |
| `Doppler` | `SpatialAudioProcessor` | `DopplerEffectReal Doppler` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1009 |
| `DopplerEffectReal` | `DopplerEffectReal` | `DopplerEffectReal()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 311 |
| `DopplerEnabled` | `SoundAttenuationSettings` | `bool DopplerEnabled = true` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 233 |
| `DopplerFactor` | `Audio3DSettings` | `float DopplerFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 88 |
| `DopplerFactor` | `AudioInstance` | `float DopplerFactor = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 63 |
| `DopplerFactor` | `DopplerEffect` | `float DopplerFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 484 |
| `DopplerFactor` | `DopplerEffectReal` | `double DopplerFactor` | `YamaEngine/Audio/AudioSpatialReal.cs` | 301 |
| `DopplerFactor` | `SoundAttenuationSettings` | `float DopplerFactor = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 236 |
| `DopplerLevel` | `AudioSourceConfig` | `float DopplerLevel = 1f, Spread, ConeInner, ConeOuter, ConeOuterVolume = 1f` | `YamaEngine/Audio/AudioMixer.cs` | 29 |
| `DopplerPitch` | `SpatializationResult` | `float DopplerPitch` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 643 |
| `Drive` | `AudioDistortion` | `float Drive` | `YamaEngine/Audio/AudioEffectSystem.cs` | 892 |
| `Dry` | `ConvolutionReverb` | `double Dry` | `YamaEngine/Audio/AudioSpatialReal.cs` | 535 |
| `DryLevel` | `AlgorithmicReverb` | `double DryLevel` | `YamaEngine/Audio/AudioSpatialReal.cs` | 710 |
| `Duckers` | `AudioMixer` | `List<AudioDucker> Duckers` | `YamaEngine/Audio/AudioMixerSystem.cs` | 637 |
| `Duration` | `AudioClip` | `float Duration` | `YamaEngine/Audio/AudioSystem.cs` | 30 |
| `Duration` | `AudioSampleClip` | `float Duration` | `YamaEngine/Audio/AudioSource.cs` | 95 |
| `Duration` | `AudioTimeline` | `double Duration` | `YamaEngine/Audio/AudioSyncSystem.cs` | 388 |
| `Duration` | `FadeCurve` | `float Duration = 2f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1364 |
| `Duration` | `ImpulseResponse` | `float Duration` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 73 |
| `Duration` | `SoundMix` | `float Duration = 0f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 626 |
| `Duration` | `StreamingAudioSource` | `float Duration` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1289 |
| `DurationSeconds` | `AudioFormatDescriptor` | `double DurationSeconds(int totalFrames)` | `YamaEngine/Audio/AudioDSPReal.cs` | 50 |
| `DurationSeconds` | `FMODAudioClip` | `float DurationSeconds` | `YamaEngine/Audio/FMODAudioSystem.cs` | 145 |
| `DurationSeconds` | `FlacInfo` | `double DurationSeconds` | `YamaEngine/Audio/FlacDecoder.cs` | 47 |
| `DurationSeconds` | `Mp3Info` | `double DurationSeconds` | `YamaEngine/Audio/Mp3Decoder.cs` | 58 |
| `EchoDepth` | `AudioReverbPreset` | `float EchoDepth` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 330 |
| `EchoTime` | `AudioReverbPreset` | `float EchoTime` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 327 |
| `Effect` | `AudioBusEffectSlot` | `object? Effect` | `YamaEngine/Audio/AudioMixerSystem.cs` | 39 |
| `EffectChain` | `AudioMixerBus` | `AudioEffectChain EffectChain` | `YamaEngine/Audio/AudioMixerReal.cs` | 302 |
| `EffectChain` | `AudioMixerChannel` | `AudioEffectChain EffectChain` | `YamaEngine/Audio/AudioMixerReal.cs` | 422 |
| `EffectParameters` | `MixerSnapshot` | `Dictionary<int, Dictionary<int, Dictionary<string, float>>> EffectParameters` | `YamaEngine/Audio/AudioMixerSystem.cs` | 397 |
| `EffectiveClassPitch` | `AdvancedAudioInstance` | `float EffectiveClassPitch = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2769 |
| `EffectiveClassVolume` | `AdvancedAudioInstance` | `float EffectiveClassVolume = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2768 |
| `EffectiveVolume` | `ConcurrencyEntry` | `float EffectiveVolume` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 765 |
| `Effects` | `AudioEffectChain` | `List<AudioEffect> Effects` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1026 |
| `EffectsBypassed` | `AudioBus` | `bool EffectsBypassed` | `YamaEngine/Audio/AudioMixerSystem.cs` | 90 |
| `Elapsed` | `ActiveMixState` | `float Elapsed` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 638 |
| `Elevation` | `SpatialAudioParams` | `float Elevation` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2733 |
| `ElevationCount` | `HRTFData` | `int ElevationCount = 14` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 61 |
| `ElevationRad` | `SpatializationResult` | `float ElevationRad` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 628 |
| `Enable3D` | `FMODAudioSystem` | `bool Enable3D` | `YamaEngine/Audio/FMODAudioSystem.cs` | 253 |
| `EnableBeat` | `AudioAnalysisPipeline` | `bool EnableBeat = true` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1284 |
| `EnableDiffractions` | `AudioPropagation` | `bool EnableDiffractions` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 554 |
| `EnableFeatures` | `AudioAnalysisPipeline` | `bool EnableFeatures = true` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1288 |
| `EnableHRTF` | `SoundAttenuator` | `bool EnableHRTF = false` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 989 |
| `EnableLiveUpdate` | `FMODAudioSystem` | `bool EnableLiveUpdate` | `YamaEngine/Audio/FMODAudioSystem.cs` | 254 |
| `EnableLoudness` | `AudioAnalysisPipeline` | `bool EnableLoudness = true` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1287 |
| `EnableOcclusion` | `AdvancedAudioInstance` | `bool EnableOcclusion = true` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2757 |
| `EnableOnset` | `AudioAnalysisPipeline` | `bool EnableOnset = true` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1285 |
| `EnablePitch` | `AudioAnalysisPipeline` | `bool EnablePitch = true` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1286 |
| `EnableReflections` | `AdvancedAudioInstance` | `bool EnableReflections` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2758 |
| `EnableReflections` | `AudioPropagation` | `bool EnableReflections` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 551 |
| `EnableVirtualization` | `AudioBankManager` | `bool EnableVirtualization` | `YamaEngine/Audio/AudioBankSystem.cs` | 428 |
| `Enabled` | `AudioAnalyzerComponent` | `bool Enabled` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1562 |
| `Enabled` | `AudioBusEffectSlot` | `bool Enabled` | `YamaEngine/Audio/AudioMixerSystem.cs` | 42 |
| `Enabled` | `AudioEffect` | `bool Enabled` | `YamaEngine/Audio/AudioEffectSystem.cs` | 24 |
| `Enabled` | `AudioEffectChain` | `bool Enabled` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1035 |
| `Enabled` | `AudioOcclusionSystem` | `bool Enabled` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 236 |
| `Enabled` | `BiquadEffectAdapter` | `bool Enabled` | `YamaEngine/Audio/AudioMixerReal.cs` | 813 |
| `Enabled` | `CompressorEffectAdapter` | `bool Enabled` | `YamaEngine/Audio/AudioMixerReal.cs` | 851 |
| `Enabled` | `EQBand` | `bool Enabled` | `YamaEngine/Audio/AudioEffectSystem.cs` | 253 |
| `Enabled` | `IRMixEntry` | `bool Enabled` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 327 |
| `Enabled` | `ReverbEffectAdapter` | `bool Enabled` | `YamaEngine/Audio/AudioMixerReal.cs` | 896 |
| `Encoding` | `AudioFormatDescriptor` | `AudioSampleFormat Encoding` | `YamaEngine/Audio/AudioDSPReal.cs` | 39 |
| `EnqueueRemoteFrame` | `VoiceChatManager` | `void EnqueueRemoteFrame(short[] frame)` | `YamaEngine/Audio/AudioMixer.cs` | 144 |
| `EntityId` | `InstanceSpatialState` | `int EntityId = -1` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 889 |
| `Entries` | `AudioCue` | `List<AudioCueEntry> Entries` | `YamaEngine/Audio/AudioEventSystem.cs` | 304 |
| `Entries` | `MultiIRMixer` | `List<IRMixEntry> Entries` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 334 |
| `Entries` | `VorbisCodebook` | `int Dim, Entries` | `YamaEngine/Audio/VorbisDecoder.cs` | 335 |
| `EnumerateDevices` | `AudioEngine` | `List<AudioDevice> EnumerateDevices()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 767 |
| `EnumerateDevices` | `CoreAudioBackend` | `List<AudioDevice> EnumerateDevices()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 388 |
| `EnumerateDevices` | `OpenALBackend` | `List<AudioDevice> EnumerateDevices()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 273 |
| `EnumerateDevices` | `XAudio2Backend` | `List<AudioDevice> EnumerateDevices()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 289 |
| `EnvModAmount` | `FilterMode` | `double EnvModAmount` | `YamaEngine/Audio/AudioSynthReal.cs` | 594 |
| `EnvModAmount` | `SynthPatch` | `double EnvModAmount` | `YamaEngine/Audio/AudioSynthReal.cs` | 841 |
| `Envelope` | `SynthVoice` | `ADSR_Envelope Envelope` | `YamaEngine/Audio/AudioSynthReal.cs` | 706 |
| `Eos` | `VorbisInfo` | `bool Eos` | `YamaEngine/Audio/VorbisDecoder.cs` | 126 |
| `EqualizerEffect` | `EQFilterType` | `EqualizerEffect()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 342 |
| `Equals` | `SMPTETimeCode` | `bool Equals(SMPTETimeCode other)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 699 |
| `Equals` | `SMPTETimeCode` | `override bool Equals(object? obj)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 702 |
| `EstimatedMemoryBytes` | `SoundDefinition` | `long EstimatedMemoryBytes` | `YamaEngine/Audio/AudioBankSystem.cs` | 106 |
| `Evaluate` | `AttenuationCurve` | `float Evaluate(float t)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 158 |
| `Evaluate` | `AttenuationNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1249 |
| `Evaluate` | `AudioParameterCurve` | `float Evaluate(float input)` | `YamaEngine/Audio/AudioEventSystem.cs` | 180 |
| `Evaluate` | `ClassNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1278 |
| `Evaluate` | `ConcurrencyNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1264 |
| `Evaluate` | `DelayNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1217 |
| `Evaluate` | `LoopNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1203 |
| `Evaluate` | `MixerNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1290 |
| `Evaluate` | `ModulatorNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1232 |
| `Evaluate` | `RandomNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1191 |
| `Evaluate` | `SoundCue` | `SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1310 |
| `Evaluate` | `SoundCueNode` | `abstract SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1170 |
| `Evaluate` | `WavePlayerNode` | `override SoundCueResult Evaluate()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1180 |
| `Event` | `AudioEventInstance` | `AudioEvent Event` | `YamaEngine/Audio/AudioEventSystem.cs` | 543 |
| `EventID` | `WwiseEvent` | `uint EventID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 191 |
| `EventId` | `AudioEvent` | `int EventId` | `YamaEngine/Audio/AudioEventSystem.cs` | 451 |
| `EventName` | `WwiseEvent` | `string EventName` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 192 |
| `EventRefs` | `AudioBank` | `List<string> EventRefs` | `YamaEngine/Audio/AudioBankSystem.cs` | 344 |
| `Events` | `AudioTimeline` | `List<TimelineEvent> Events` | `YamaEngine/Audio/AudioSyncSystem.cs` | 382 |
| `EvictionPolicy` | `AudioMemoryPool` | `EvictionPolicy EvictionPolicy` | `YamaEngine/Audio/AudioBankSystem.cs` | 147 |
| `ExecuteAction` | `WwiseEvent` | `int ExecuteAction(WwiseActionType action, ulong gameObjectID, int transitionMs = 0, WwiseFadeCurve curve = WwiseFadeCurve.Linear)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 206 |
| `Expander` | `Expander` | `Expander(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1389 |
| `ExportWav16Bit` | `SoftwareAudioBackend` | `byte[] ExportWav16Bit()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 93 |
| `Extensible` | `WaveFormatTag` | `const int Extensible = 0xFFFE` | `YamaEngine/Audio/AudioDecoderReal.cs` | 27 |
| `Extract` | `AudioFeatures` | `static AudioFeatures Extract(float[] samples, float[] spectrum, int sampleRate)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1075 |
| `ExtractMono` | `PcmSampleUtils` | `static float[] ExtractMono(AudioClip clip)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 168 |
| `FFTSize` | `SpectrumAnalyzer` | `int FFTSize` | `YamaEngine/Audio/AudioDSPReal.cs` | 1012 |
| `FMODAudioClip` | `FMODAudioClip` | `FMODAudioClip(string path)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 151 |
| `FMODAudioInstance` | `FMODAudioInstance` | `FMODAudioInstance(FMODAudioClip? clip = null)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 164 |
| `FMODBank` | `FMODBank` | `FMODBank(string path)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 226 |
| `FMODBus` | `FMODBus` | `FMODBus(string path, string name)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 208 |
| `FMOD_3D` | `FMODNative` | `const uint FMOD_3D = 0x00000010` | `YamaEngine/Audio/FMODAudioSystem.cs` | 114 |
| `FMOD_3D_WORLDRELATIVE` | `FMODNative` | `const uint FMOD_3D_WORLDRELATIVE = 0x00000080` | `YamaEngine/Audio/FMODAudioSystem.cs` | 115 |
| `FMOD_CREATESAMPLE` | `FMODNative` | `const uint FMOD_CREATESAMPLE = 0x00000100` | `YamaEngine/Audio/FMODAudioSystem.cs` | 117 |
| `FMOD_CREATESTREAM` | `FMODNative` | `const uint FMOD_CREATESTREAM = 0x00000080` | `YamaEngine/Audio/FMODAudioSystem.cs` | 116 |
| `FMOD_DEFAULT` | `FMODNative` | `const uint FMOD_DEFAULT = 0x00000000` | `YamaEngine/Audio/FMODAudioSystem.cs` | 111 |
| `FMOD_INIT_3D_RIGHTHANDED` | `FMODNative` | `const uint FMOD_INIT_3D_RIGHTHANDED = 0x00000004` | `YamaEngine/Audio/FMODAudioSystem.cs` | 119 |
| `FMOD_INIT_NORMAL` | `FMODNative` | `const uint FMOD_INIT_NORMAL = 0x00000000` | `YamaEngine/Audio/FMODAudioSystem.cs` | 118 |
| `FMOD_LOOP_NORMAL` | `FMODNative` | `const uint FMOD_LOOP_NORMAL = 0x00000002` | `YamaEngine/Audio/FMODAudioSystem.cs` | 113 |
| `FMOD_LOOP_OFF` | `FMODNative` | `const uint FMOD_LOOP_OFF = 0x00000001` | `YamaEngine/Audio/FMODAudioSystem.cs` | 112 |
| `FMOD_OK` | `FMODNative` | `const int FMOD_OK = 0` | `YamaEngine/Audio/FMODAudioSystem.cs` | 122 |
| `FMOD_STUDIO_INIT_LIVEUPDATE` | `FMODNative` | `const uint FMOD_STUDIO_INIT_LIVEUPDATE = 0x00000001` | `YamaEngine/Audio/FMODAudioSystem.cs` | 121 |
| `FMOD_STUDIO_INIT_NORMAL` | `FMODNative` | `const uint FMOD_STUDIO_INIT_NORMAL = 0x00000000` | `YamaEngine/Audio/FMODAudioSystem.cs` | 120 |
| `FMOD_STUDIO_PLAYBACK_PLAYING` | `FMODNative` | `const int FMOD_STUDIO_PLAYBACK_PLAYING = 1` | `YamaEngine/Audio/FMODAudioSystem.cs` | 124 |
| `FMOD_STUDIO_PLAYBACK_STOPPED` | `FMODNative` | `const int FMOD_STUDIO_PLAYBACK_STOPPED = 0` | `YamaEngine/Audio/FMODAudioSystem.cs` | 123 |
| `FMOD_STUDIO_PLAYBACK_SUSTAINING` | `FMODNative` | `const int FMOD_STUDIO_PLAYBACK_SUSTAINING = 2` | `YamaEngine/Audio/FMODAudioSystem.cs` | 125 |
| `FPS` | `SMPTEClock` | `float FPS` | `YamaEngine/Audio/AudioSyncSystem.cs` | 729 |
| `FadeDuration` | `AdvancedAudioInstance` | `float FadeDuration` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2755 |
| `FadeDuration` | `AudioInstance` | `float FadeDuration` | `YamaEngine/Audio/AudioSystem.cs` | 67 |
| `FadeIn` | `AudioDSP` | `static float[] FadeIn(float[] buf, float duration, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 175 |
| `FadeInDuration` | `InstanceSpatialState` | `float FadeInDuration` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 883 |
| `FadeInTime` | `SoundMix` | `float FadeInTime = 0.5f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 624 |
| `FadeOut` | `AudioDSP` | `static float[] FadeOut(float[] buf, float duration, float sampleRate)` | `YamaEngine/Audio/AudioDSP.cs` | 182 |
| `FadeOutDuration` | `InstanceSpatialState` | `float FadeOutDuration` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 884 |
| `FadeOutStartTime` | `InstanceSpatialState` | `DateTime? FadeOutStartTime` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 880 |
| `FadeOutTime` | `SoundMix` | `float FadeOutTime = 0.5f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 625 |
| `FadeTarget` | `AdvancedAudioInstance` | `float FadeTarget` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2756 |
| `FadeTarget` | `AudioInstance` | `float FadeTarget` | `YamaEngine/Audio/AudioSystem.cs` | 68 |
| `FadeTarget` | `AudioSourceInstance` | `float FadeTarget = 1f, FadeTime, FadeTimer` | `YamaEngine/Audio/AudioMixer.cs` | 40 |
| `FadeTo` | `AudioSourceInstance` | `void FadeTo(float target, float time)` | `YamaEngine/Audio/AudioMixer.cs` | 49 |
| `FadingIn` | `InstanceSpatialState` | `bool FadingIn` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 881 |
| `FadingOut` | `InstanceSpatialState` | `bool FadingOut` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 882 |
| `FalloffDistance` | `SoundAttenuationSettings` | `float FalloffDistance = 5000f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 209 |
| `Feedback` | `AllpassFilter` | `double Feedback` | `YamaEngine/Audio/AudioDSPReal.cs` | 609 |
| `Feedback` | `AudioDelay` | `float Feedback` | `YamaEngine/Audio/AudioEffectSystem.cs` | 606 |
| `Feedback` | `AudioFlanger` | `float Feedback` | `YamaEngine/Audio/AudioEffectSystem.cs` | 761 |
| `Feedback` | `ChorusEffect` | `float Feedback = 0.3f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 577 |
| `Feedback` | `CombFilter` | `double Feedback` | `YamaEngine/Audio/AudioDSPReal.cs` | 661 |
| `Feedback` | `DelayEffect` | `float Feedback = 0.4f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 518 |
| `FftSize` | `AudioAnalysisPipeline` | `int FftSize = 1024` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1275 |
| `FftSize` | `AudioFingerprinter` | `int FftSize = 4096` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1144 |
| `FilePath` | `AudioBank` | `string FilePath` | `YamaEngine/Audio/AudioBankSystem.cs` | 353 |
| `FilePath` | `AudioClip` | `string FilePath` | `YamaEngine/Audio/AudioSystem.cs` | 29 |
| `FilePath` | `FMODBank` | `string FilePath` | `YamaEngine/Audio/FMODAudioSystem.cs` | 222 |
| `FilePath` | `FileStreamAudio` | `string FilePath` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 204 |
| `FilePath` | `SoundDefinition` | `string FilePath` | `YamaEngine/Audio/AudioBankSystem.cs` | 82 |
| `FilePath` | `StreamingAudioSource` | `string FilePath` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1288 |
| `FileStreamAudio` | `FileStreamAudio` | `FileStreamAudio(string filePath)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 215 |
| `Filter` | `EQBand` | `AudioFilter Filter` | `YamaEngine/Audio/AudioEffectSystem.cs` | 256 |
| `Filter` | `SyncCallbackEntry` | `string? Filter` | `YamaEngine/Audio/AudioSyncSystem.cs` | 501 |
| `Filter` | `SynthVoice` | `VCF Filter` | `YamaEngine/Audio/AudioSynthReal.cs` | 707 |
| `FilterFreq` | `AudioSourceInstance` | `AudioFilterType Filter; public float FilterFreq = 22000, FilterQ = 0.707f` | `YamaEngine/Audio/AudioMixer.cs` | 41 |
| `FinalLeft` | `SpatializationResult` | `float FinalLeft` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 649 |
| `FinalRight` | `SpatializationResult` | `float FinalRight` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 650 |
| `FindBus` | `AudioMixer` | `AudioBus? FindBus(int busId)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 668 |
| `FindBusByName` | `AudioMixer` | `AudioBus? FindBusByName(string name)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 674 |
| `FindParameter` | `AudioEvent` | `AudioEventParameter? FindParameter(string name)` | `YamaEngine/Audio/AudioEventSystem.cs` | 521 |
| `FindSound` | `AudioBankManager` | `SoundDefinition? FindSound(string soundName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 585 |
| `FindVoices` | `AudioEngine` | `List<AudioVoice> FindVoices(Predicate<AudioVoice> predicate)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 891 |
| `Fire` | `AudioSyncCallbackManager` | `void Fire(SyncCallbackType type, double time, string info = "")` | `YamaEngine/Audio/AudioSyncSystem.cs` | 531 |
| `Fire` | `AudioSyncMarker` | `void Fire()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 92 |
| `Fired` | `AudioSyncMarker` | `bool Fired` | `YamaEngine/Audio/AudioSyncSystem.cs` | 86 |
| `Fired` | `SyncCallbackEntry` | `bool Fired` | `YamaEngine/Audio/AudioSyncSystem.cs` | 510 |
| `Fired` | `TimelineEvent` | `bool Fired` | `YamaEngine/Audio/AudioSyncSystem.cs` | 369 |
| `FixedPredictor` | `FlacInfo` | `static int FixedPredictor(int order, int[] samples, int n)` | `YamaEngine/Audio/FlacDecoder.cs` | 309 |
| `ForceStop` | `ADSR_Envelope` | `void ForceStop()` | `YamaEngine/Audio/AudioSynthReal.cs` | 336 |
| `Forest` | `AudioReverbPreset` | `static AudioReverbPreset Forest` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 359 |
| `Format` | `AudioDevice` | `AudioFormat Format` | `YamaEngine/Audio/AudioCoreSystem.cs` | 68 |
| `Format` | `AudioStream` | `AudioFormat Format` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 161 |
| `Format` | `SMPTEClock` | `SMPTEFormat Format` | `YamaEngine/Audio/AudioSyncSystem.cs` | 720 |
| `Format` | `SoundDefinition` | `AudioFormat Format` | `YamaEngine/Audio/AudioBankSystem.cs` | 88 |
| `FormatBands` | `AudioAnalysisDebugger` | `string FormatBands(AudioAnalysisSnapshot s)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1710 |
| `FormatSnapshot` | `AudioAnalysisDebugger` | `string FormatSnapshot(AudioAnalysisSnapshot s)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1695 |
| `FormatTag` | `WavInfo` | `int FormatTag` | `YamaEngine/Audio/AudioDecoderReal.cs` | 38 |
| `Forward` | `AudioListener` | `Vector3 Forward` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 141 |
| `Forward` | `FFT` | `static void Forward(double[] real, double[] imag)` | `YamaEngine/Audio/AudioDSPReal.cs` | 817 |
| `Forward` | `FMOD_3D_ATTRIBUTES` | `Vector3 Forward` | `YamaEngine/Audio/FMODAudioSystem.cs` | 136 |
| `Forward` | `WwiseAudioListener` | `Vector3 Forward` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 398 |
| `Forward` | `WwiseAudioSource` | `Vector3 Forward` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 337 |
| `FrameCount` | `AudioBuffer` | `int FrameCount` | `YamaEngine/Audio/AudioDSPReal.cs` | 93 |
| `FrameSize` | `Mp3Info` | `int FrameSize` | `YamaEngine/Audio/Mp3Decoder.cs` | 54 |
| `Frames` | `AudioBuffer` | `int Frames` | `YamaEngine/Audio/AudioDSPReal.cs` | 91 |
| `Frames` | `SMPTETimeCode` | `readonly int Frames` | `YamaEngine/Audio/AudioSyncSystem.cs` | 661 |
| `Frequency` | `AudioPhaser` | `float Frequency` | `YamaEngine/Audio/AudioEffectSystem.cs` | 820 |
| `Frequency` | `EQBand` | `float Frequency` | `YamaEngine/Audio/AudioEffectSystem.cs` | 244 |
| `Frequency` | `EQBand` | `float Frequency` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 328 |
| `Frequency` | `LFO` | `double Frequency` | `YamaEngine/Audio/AudioSynthReal.cs` | 465 |
| `Frequency` | `Oscillator` | `double Frequency` | `YamaEngine/Audio/AudioSynthReal.cs` | 68 |
| `FrequencyToBin` | `FFT` | `static int FrequencyToBin(double frequency, int fftSize, double sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 996 |
| `FromClip` | `SoundCue` | `static SoundCue FromClip(AudioClip clip, SoundAttenuationSettings? atten = null, string? className = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1315 |
| `FromInterleaved` | `AudioBuffer` | `void FromInterleaved(float[] interleaved)` | `YamaEngine/Audio/AudioDSPReal.cs` | 194 |
| `FromMatrix` | `AkTransform` | `static AkTransform FromMatrix(Matrix4x4 m)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 107 |
| `FromPositionForwardUp` | `AkTransform` | `static AkTransform FromPositionForwardUp(Vector3 pos, Vector3 forward, Vector3 up)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 117 |
| `FromSeconds` | `SMPTEClock` | `static SMPTETimeCode FromSeconds(double seconds, SMPTEFormat format)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 758 |
| `FromTotalFrames` | `SMPTETimeCode` | `static SMPTETimeCode FromTotalFrames(long totalFrames, SMPTEFormat format)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 682 |
| `Gain` | `AudioListener` | `float Gain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 153 |
| `Gain` | `AudioPropagationPath` | `float Gain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 532 |
| `Gain` | `EQBand` | `float Gain = 0f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 329 |
| `GainDb` | `AudioFilter` | `float GainDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 109 |
| `GainDb` | `EQBand` | `float GainDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 247 |
| `GameObjectID` | `WwiseAudioSource` | `ulong GameObjectID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 332 |
| `GenerateNoise` | `AudioDSP` | `static float[] GenerateNoise(float sampleRate, float duration, float amp = 0.5f)` | `YamaEngine/Audio/AudioDSP.cs` | 26 |
| `GenerateSawWave` | `AudioDSP` | `static float[] GenerateSawWave(float freq, float sampleRate, float duration, float amp = 0.5f)` | `YamaEngine/Audio/AudioDSP.cs` | 19 |
| `GenerateSineWave` | `AudioDSP` | `static float[] GenerateSineWave(float freq, float sampleRate, float duration, float amp = 0.5f)` | `YamaEngine/Audio/AudioDSP.cs` | 5 |
| `GenerateSquareWave` | `AudioDSP` | `static float[] GenerateSquareWave(float freq, float sampleRate, float duration, float amp = 0.5f)` | `YamaEngine/Audio/AudioDSP.cs` | 12 |
| `GenerateSyntheticIR` | `IRLoader` | `static float[] GenerateSyntheticIR(BuiltInIRPreset preset, int sampleRate)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 221 |
| `GenerateTone` | `AudioDSP` | `static float[] GenerateTone(float freq, float sampleRate, float duration, params float[] harmonics)` | `YamaEngine/Audio/AudioDSP.cs` | 198 |
| `GenerateWindow` | `FFT` | `static double[] GenerateWindow(int length, WindowType type, double beta = 8.6)` | `YamaEngine/Audio/AudioDSPReal.cs` | 915 |
| `GetActiveInstanceCount` | `AudioSystem` | `int GetActiveInstanceCount()` | `YamaEngine/Audio/AudioSystem.cs` | 396 |
| `GetBPMAt` | `AudioTempoMap` | `float GetBPMAt(double time)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 297 |
| `GetBand` | `AudioEQ` | `EQBand? GetBand(int index)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 287 |
| `GetBands` | `AudioAnalysisDebugger` | `Dictionary<FrequencyBand, float>? GetBands(AudioAnalysisSnapshot snapshot)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1655 |
| `GetBank` | `AudioBankManager` | `AudioBank? GetBank(string bankName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 536 |
| `GetBeatInfo` | `AudioBeatTracker` | `(int bar, int beat, double time) GetBeatInfo(double time)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 220 |
| `GetBuffer` | `AudioEngine` | `AudioBuffer? GetBuffer(string name)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 912 |
| `GetBufferFillRatio` | `AudioStream` | `abstract float GetBufferFillRatio()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 186 |
| `GetBufferFillRatio` | `FileStreamAudio` | `override float GetBufferFillRatio()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 303 |
| `GetBufferFillRatio` | `MemoryStreamAudio` | `override float GetBufferFillRatio()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 471 |
| `GetBufferFillRatio` | `NetworkStreamAudio` | `override float GetBufferFillRatio()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 388 |
| `GetBuiltInPreset` | `IRLoader` | `ImpulseResponse GetBuiltInPreset(BuiltInIRPreset preset)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 279 |
| `GetBus` | `AudioBusGroup` | `AudioBus? GetBus(AudioBusGroupType type)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 328 |
| `GetBus` | `AudioMixerReal` | `AudioMixerBus GetBus(string name)` | `YamaEngine/Audio/AudioMixerReal.cs` | 630 |
| `GetBusForSoundClass` | `AdvancedAudioEngine` | `AdvancedAudioBus? GetBusForSoundClass(string soundClassName)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2206 |
| `GetBusRmsDb` | `AudioMixerReal` | `double GetBusRmsDb(string busName)` | `YamaEngine/Audio/AudioMixerReal.cs` | 777 |
| `GetBusStates` | `AudioSystem` | `List<AudioBusState> GetBusStates()` | `YamaEngine/Audio/AudioSystem.cs` | 410 |
| `GetBusVolume` | `AudioSystem` | `float GetBusVolume(AudioBus bus)` | `YamaEngine/Audio/AudioSystem.cs` | 291 |
| `GetCenterFrequencies` | `SpectrumAnalyzer` | `static float[] GetCenterFrequencies(int fftSize, int sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1095 |
| `GetChannel` | `AudioBuffer` | `float[] GetChannel(int channel)` | `YamaEngine/Audio/AudioDSPReal.cs` | 109 |
| `GetChannel` | `AudioMixerReal` | `AudioMixerChannel GetChannel(string name)` | `YamaEngine/Audio/AudioMixerReal.cs` | 625 |
| `GetClass` | `SoundClassManager` | `SoundClassEntry GetClass(string name)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1109 |
| `GetClass` | `SoundClassTree` | `SoundClass? GetClass(string name)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 519 |
| `GetClassByAudioType` | `SoundClassManager` | `SoundClassEntry GetClassByAudioType(AudioType type)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1115 |
| `GetClip` | `AdvancedAudioEngine` | `AudioClip? GetClip(Guid id)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1839 |
| `GetClip` | `AudioSystem` | `AudioClip? GetClip(string name)` | `YamaEngine/Audio/AudioSystem.cs` | 157 |
| `GetClip` | `AudioSystem` | `AudioClip? GetClip(Guid id)` | `YamaEngine/Audio/AudioSystem.cs` | 162 |
| `GetClip` | `StreamingAudioManager` | `AudioClipData? GetClip(string name)` | `YamaEngine/Audio/AudioMixer.cs` | 104 |
| `GetClipByName` | `AdvancedAudioEngine` | `AudioClip? GetClipByName(string name)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1840 |
| `GetCurrentCue` | `AudioEventInstance` | `AudioCue? GetCurrentCue()` | `YamaEngine/Audio/AudioEventSystem.cs` | 697 |
| `GetCurrentPitch` | `DopplerEffectReal` | `double GetCurrentPitch()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 370 |
| `GetDevice` | `AudioEngine` | `AudioDevice? GetDevice(string deviceId)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 787 |
| `GetDirectionTo` | `AudioListener` | `Vector3 GetDirectionTo(Vector3 sourcePosition)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 180 |
| `GetDistanceTo` | `AudioListener` | `float GetDistanceTo(Vector3 sourcePosition)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 186 |
| `GetEffectivePaused` | `SoundClassEntry` | `bool GetEffectivePaused()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1046 |
| `GetEffectivePitch` | `SoundClassEntry` | `float GetEffectivePitch()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1033 |
| `GetEffectiveVolume` | `AudioBus` | `float GetEffectiveVolume()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 121 |
| `GetEffectiveVolume` | `AudioSystem` | `float GetEffectiveVolume(AudioInstance inst)` | `YamaEngine/Audio/AudioSystem.cs` | 405 |
| `GetEffectiveVolume` | `SoundClassEntry` | `float GetEffectiveVolume()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1018 |
| `GetEvent` | `AudioEventManager` | `AudioEvent? GetEvent(string name)` | `YamaEngine/Audio/AudioEventSystem.cs` | 802 |
| `GetFadeInGain` | `FadeCurve` | `float GetFadeInGain()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1389 |
| `GetFadeOutGain` | `FadeCurve` | `float GetFadeOutGain()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1401 |
| `GetFinalOutputVolume` | `MasterBus` | `float GetFinalOutputVolume()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 261 |
| `GetFrequencies` | `AudioAnalysisDebugger` | `float[]? GetFrequencies(AudioAnalysisSnapshot snapshot)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1649 |
| `GetGlobalParameter` | `AudioEventManager` | `float GetGlobalParameter(string name)` | `YamaEngine/Audio/AudioEventSystem.cs` | 796 |
| `GetHashCode` | `SMPTETimeCode` | `override int GetHashCode()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 703 |
| `GetIR` | `HRTFData` | `(float[] leftIR, float[] rightIR) GetIR(float azimuthDeg, float elevationDeg)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 138 |
| `GetInstance` | `AdvancedAudioEngine` | `AdvancedAudioInstance? GetInstance(Guid id)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2133 |
| `GetLabelValue` | `AudioEventParameter` | `int GetLabelValue(string label)` | `YamaEngine/Audio/AudioEventSystem.cs` | 105 |
| `GetLabelValue` | `AudioSwitch` | `int GetLabelValue(string label)` | `YamaEngine/Audio/AudioEventSystem.cs` | 266 |
| `GetListener` | `AdvancedAudioEngine` | `AudioListener GetListener()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2281 |
| `GetMasterLufs` | `AudioMixerReal` | `double GetMasterLufs()` | `YamaEngine/Audio/AudioMixerReal.cs` | 769 |
| `GetMasterPeakDb` | `AudioMixerReal` | `double GetMasterPeakDb()` | `YamaEngine/Audio/AudioMixerReal.cs` | 761 |
| `GetMemoryPool` | `AudioBankManager` | `AudioMemoryPool? GetMemoryPool(int poolId)` | `YamaEngine/Audio/AudioBankSystem.cs` | 579 |
| `GetNextEvent` | `AudioTimeline` | `TimelineEvent? GetNextEvent(double afterTime)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 468 |
| `GetNextFrame` | `VoiceChatManager` | `short[] GetNextFrame()` | `YamaEngine/Audio/AudioMixer.cs` | 146 |
| `GetNormalizedSpectrum` | `AudioAnalysisDebugger` | `float[] GetNormalizedSpectrum(AudioAnalysisSnapshot snapshot, int maxBins)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1663 |
| `GetOutput` | `AudioMixerBus` | `float[] GetOutput(int numFrames)` | `YamaEngine/Audio/AudioMixerReal.cs` | 391 |
| `GetPanGains` | `PanLaw` | `(double leftGain, double rightGain) GetPanGains()` | `YamaEngine/Audio/AudioMixerReal.cs` | 459 |
| `GetParameter` | `AudioEffect` | `virtual float GetParameter(string name)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 48 |
| `GetParameter` | `AudioEventInstance` | `float GetParameter(string name)` | `YamaEngine/Audio/AudioEventSystem.cs` | 681 |
| `GetParameter` | `AudioFilter` | `override float GetParameter(string name)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 224 |
| `GetPlaybackState` | `AudioEventInstance` | `AudioEventInstanceState GetPlaybackState()` | `YamaEngine/Audio/AudioEventSystem.cs` | 700 |
| `GetRenderedFrameCount` | `SoftwareAudioBackend` | `int GetRenderedFrameCount()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 88 |
| `GetRenderedSamples` | `SoftwareAudioBackend` | `float[] GetRenderedSamples()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 81 |
| `GetSample` | `AudioBuffer` | `float GetSample(int channel, int frame)` | `YamaEngine/Audio/AudioDSPReal.cs` | 123 |
| `GetSnapshot` | `AudioAnalysisPipeline` | `AudioAnalysisSnapshot GetSnapshot()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1433 |
| `GetSound` | `AudioMemoryPool` | `SoundDefinition? GetSound(string soundName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 223 |
| `GetSoundClassEffectiveVolume` | `AdvancedAudioEngine` | `float GetSoundClassEffectiveVolume(string soundClassName)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2248 |
| `GetSpectrum` | `AudioAnalysisDebugger` | `float[]? GetSpectrum(AudioAnalysisSnapshot snapshot)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1643 |
| `GetStatsString` | `AdvancedAudioEngine` | `string GetStatsString()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2707 |
| `GetSwitch` | `AudioEventManager` | `AudioSwitch? GetSwitch(string name)` | `YamaEngine/Audio/AudioEventSystem.cs` | 808 |
| `GetTimeSignatureAt` | `AudioTempoMap` | `(int numerator, int denominator) GetTimeSignatureAt(double time)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 311 |
| `GetTimeToNextBar` | `AudioBeatTracker` | `double GetTimeToNextBar()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 237 |
| `GetTimeToNextBeat` | `AudioBeatTracker` | `double GetTimeToNextBeat()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 229 |
| `GetTotalMemoryUsage` | `AudioBankManager` | `long GetTotalMemoryUsage()` | `YamaEngine/Audio/AudioBankSystem.cs` | 601 |
| `GetUsageRatio` | `AudioMemoryPool` | `float GetUsageRatio()` | `YamaEngine/Audio/AudioBankSystem.cs` | 279 |
| `GetValue` | `WwiseRTPC` | `float GetValue(ulong gameObjectID = ulong.MaxValue)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 241 |
| `GlobalChannels` | `AudioEngine` | `int GlobalChannels` | `YamaEngine/Audio/AudioCoreSystem.cs` | 693 |
| `GlobalMemoryLimit` | `AudioBankManager` | `long GlobalMemoryLimit` | `YamaEngine/Audio/AudioBankSystem.cs` | 425 |
| `GlobalSampleRate` | `AudioEngine` | `int GlobalSampleRate` | `YamaEngine/Audio/AudioCoreSystem.cs` | 690 |
| `Grain` | `Grain` | `Grain()` | `YamaEngine/Audio/AudioSynthReal.cs` | 1113 |
| `GrainRateHz` | `GranularSynth` | `double GrainRateHz` | `YamaEngine/Audio/AudioSynthReal.cs` | 1148 |
| `GrainSizeMs` | `GranularSynth` | `double GrainSizeMs` | `YamaEngine/Audio/AudioSynthReal.cs` | 1147 |
| `GrainWindowType` | `GranularSynth` | `WindowType GrainWindowType` | `YamaEngine/Audio/AudioSynthReal.cs` | 1154 |
| `GranularSynth` | `GranularSynth` | `GranularSynth(int maxGrains = 64, int sampleRate = 44100)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1159 |
| `Granule` | `VorbisInfo` | `long Granule = -1` | `YamaEngine/Audio/VorbisDecoder.cs` | 125 |
| `Group` | `ConcurrencyEntry` | `string Group` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 767 |
| `GroupBook` | `VorbisCodebook` | `int Begin, End, Grouping, Partitions, GroupBook` | `YamaEngine/Audio/VorbisDecoder.cs` | 1139 |
| `Groups` | `AudioMixer` | `AudioBusGroup Groups` | `YamaEngine/Audio/AudioMixerSystem.cs` | 628 |
| `Guid` | `AudioEvent` | `string Guid` | `YamaEngine/Audio/AudioEventSystem.cs` | 457 |
| `HEADER_VERSION` | `FMODNative` | `const uint HEADER_VERSION = 0x00020221; // FMOD Studio 2.02.33` | `YamaEngine/Audio/FMODAudioSystem.cs` | 128 |
| `HRTF` | `SpatialAudioProcessor` | `HRTFConvolver HRTF` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1007 |
| `HRTFConvolver` | `HRTFConvolver` | `HRTFConvolver(int blockSize = 256, int sampleRate = 44100)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 41 |
| `HRTFData` | `HRTFData` | `HRTFData(int azimuth, int elevation, float[] leftIR, float[] rightIR, int sampleRate)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 77 |
| `Hall` | `AudioReverbPreset` | `static AudioReverbPreset Hall` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 350 |
| `Handle` | `FMODBank` | `IntPtr Handle` | `YamaEngine/Audio/FMODAudioSystem.cs` | 223 |
| `Handle` | `FMODBus` | `IntPtr Handle` | `YamaEngine/Audio/FMODAudioSystem.cs` | 202 |
| `HandleClockTick` | `MIDISync` | `void HandleClockTick()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 620 |
| `HandleContinue` | `MIDISync` | `void HandleContinue()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 614 |
| `HandleSPP` | `MIDISync` | `void HandleSPP(int position)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 632 |
| `HandleStart` | `MIDISync` | `void HandleStart()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 600 |
| `HandleStop` | `MIDISync` | `void HandleStop()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 608 |
| `HasClass` | `SoundClassTree` | `bool HasClass(string name)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 524 |
| `HasValue` | `AudioBus` | `bool HasValue` | `YamaEngine/Audio/AudioMixerSystem.cs` | 180 |
| `HeaderHandle` | `CoreAudioBackend` | `System.Runtime.InteropServices.GCHandle HeaderHandle` | `YamaEngine/Audio/AudioCoreSystem.cs` | 522 |
| `HeaderHandle` | `MiniaudioBackend` | `GCHandle HeaderHandle` | `YamaEngine/Audio/MiniaudioBackend.cs` | 171 |
| `HighCut` | `AudioReverb` | `float HighCut` | `YamaEngine/Audio/AudioEffectSystem.cs` | 493 |
| `HighFrequencyCuttoff` | `AudioReverbPreset` | `float HighFrequencyCuttoff` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 309 |
| `Hineighbor` | `VorbisCodebook` | `int[] ForwardIndex, ReverseIndex, SortedIndex, Loneighbor, Hineighbor` | `YamaEngine/Audio/VorbisDecoder.cs` | 748 |
| `HistoryLength` | `BeatDetector` | `int HistoryLength = 43` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 386 |
| `HistoryLength` | `OnsetDetector` | `int HistoryLength = 20` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 542 |
| `HitCount` | `AudioObstruction` | `int HitCount` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 206 |
| `HoldTime` | `AudioDucker` | `float HoldTime` | `YamaEngine/Audio/AudioMixerSystem.cs` | 470 |
| `HoldTime` | `NoiseGate` | `double HoldTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1561 |
| `HopSize` | `AudioFingerprinter` | `int HopSize = 2048` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1147 |
| `Hours` | `SMPTETimeCode` | `readonly int Hours` | `YamaEngine/Audio/AudioSyncSystem.cs` | 655 |
| `HrtfMode` | `Audio3DSettings` | `HRTFMode HrtfMode` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 94 |
| `Humidity` | `AirAbsorption` | `double Humidity` | `YamaEngine/Audio/AudioSpatialReal.cs` | 391 |
| `IDNotFound` | `WwiseNative` | `const int IDNotFound = 9` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 95 |
| `IMDCT` | `MdctLookup` | `static void IMDCT(double[] input, double[] output, int N)` | `YamaEngine/Audio/VorbisDecoder.cs` | 2357 |
| `IR` | `IRMixEntry` | `ImpulseResponse IR` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 321 |
| `IRLength` | `HRTFData` | `int IRLength = 128` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 63 |
| `Id` | `FMODAudioInstance` | `Guid Id` | `YamaEngine/Audio/FMODAudioSystem.cs` | 157 |
| `IeeeFloat` | `WaveFormatTag` | `const int IeeeFloat = 3` | `YamaEngine/Audio/AudioDecoderReal.cs` | 25 |
| `ImaAdpcm` | `WaveFormatTag` | `const int ImaAdpcm = 2` | `YamaEngine/Audio/AudioDecoderReal.cs` | 26 |
| `Index` | `AudioBusEffectSlot` | `int Index` | `YamaEngine/Audio/AudioMixerSystem.cs` | 33 |
| `Info` | `FlacDecoder` | `FlacInfo Info` | `YamaEngine/Audio/FlacDecoder.cs` | 30 |
| `Info` | `FrameInfo` | `Mp3Info Info` | `YamaEngine/Audio/Mp3Decoder.cs` | 92 |
| `Info` | `VorbisDecoder` | `VorbisInfo Info` | `YamaEngine/Audio/VorbisDecoder.cs` | 29 |
| `Info` | `WavDecoder` | `WavInfo Info` | `YamaEngine/Audio/AudioDecoderReal.cs` | 73 |
| `Init` | `FlacInfo` | `void Init(byte[] buf, int byteOffset, int byteLimitEnd)` | `YamaEngine/Audio/FlacDecoder.cs` | 162 |
| `Init` | `FrameInfo` | `void Init(byte[] buf, int offset, int bytes)` | `YamaEngine/Audio/Mp3Decoder.cs` | 184 |
| `Init` | `VorbisInfo` | `void Init(byte[] buf)` | `YamaEngine/Audio/VorbisDecoder.cs` | 245 |
| `Initialize` | `AdvancedAudioEngine` | `void Initialize(YamaEngine.Core.AudioConfig config)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1627 |
| `Initialize` | `AudioEngine` | `bool Initialize(AudioBackendType backendType = AudioBackendType.CoreAudio)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 700 |
| `Initialize` | `AudioSystem` | `void Initialize(int sampleRate = 44100, int bufferSize = 2048)` | `YamaEngine/Audio/AudioSystem.cs` | 130 |
| `Initialize` | `CoreAudioBackend` | `bool Initialize(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 366 |
| `Initialize` | `CoreAudioBackend` | `bool Initialize(int sampleRate, int channels, int bufferSize)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 413 |
| `Initialize` | `DummyAudioBackend` | `bool Initialize(int sampleRate, int channels, int bufferSize)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1454 |
| `Initialize` | `FMODAudioSystem` | `void Initialize()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 266 |
| `Initialize` | `HRTFData` | `void Initialize()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 94 |
| `Initialize` | `MiniaudioBackend` | `bool Initialize(int sampleRate, int channels, int bufferSize)` | `YamaEngine/Audio/MiniaudioBackend.cs` | 72 |
| `Initialize` | `OpenALBackend` | `bool Initialize(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 271 |
| `Initialize` | `OpenALSoftBackend` | `bool Initialize(int sampleRate, int channels, int bufferSize)` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 79 |
| `Initialize` | `SeamlessLoop` | `void Initialize(AudioStream stream, float loopStart, float loopEnd)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 686 |
| `Initialize` | `SoftwareAudioBackend` | `bool Initialize(int sampleRate, int channels, int bufferSize)` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 45 |
| `Initialize` | `WasapiAudioOutput` | `void Initialize()` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 122 |
| `Initialize` | `WwiseAudioSystem` | `bool Initialize()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 441 |
| `Initialize` | `XAudio2Backend` | `bool Initialize(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 287 |
| `InitializeBackend` | `AdvancedAudioEngine` | `bool InitializeBackend(AudioBackendType backendType = AudioBackendType.WASAPI)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1705 |
| `InitializeStandardGroups` | `AudioMixer` | `void InitializeStandardGroups()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 661 |
| `InjectData` | `NetworkStreamAudio` | `void InjectData(float[] data, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 377 |
| `InnerAngle` | `ConeSettings` | `float InnerAngle` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 185 |
| `InnerConeAngle` | `Audio3DSettings` | `float InnerConeAngle` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 76 |
| `InnerConeAngle` | `AudioEvent3DProperties` | `float InnerConeAngle` | `YamaEngine/Audio/AudioEventSystem.cs` | 430 |
| `InnerRadius` | `SoundAttenuationSettings` | `float InnerRadius = 200f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 206 |
| `Input` | `AttenuationNode` | `SoundCueNode? Input` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1245 |
| `Input` | `ClassNode` | `SoundCueNode? Input` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1274 |
| `Input` | `ConcurrencyNode` | `SoundCueNode? Input` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1260 |
| `Input` | `DelayNode` | `SoundCueNode? Input` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1213 |
| `Input` | `LoopNode` | `SoundCueNode? Input` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1201 |
| `Input` | `ModulatorNode` | `SoundCueNode? Input` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1227 |
| `InputChannels` | `AudioMixerChannel` | `int InputChannels` | `YamaEngine/Audio/AudioMixerReal.cs` | 428 |
| `InputGainDb` | `AudioLimiter` | `float InputGainDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 421 |
| `InputSampleRate` | `AudioStreamResampler` | `double InputSampleRate` | `YamaEngine/Audio/AudioDecoderReal.cs` | 567 |
| `InputSource` | `AudioMixerChannel` | `Func<int, int, float[]> InputSource` | `YamaEngine/Audio/AudioMixerReal.cs` | 427 |
| `InsertNode` | `DSPChain` | `void InsertNode(int index, DSPNode node)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 666 |
| `InsertPoint` | `AudioBusEffectSlot` | `EffectInsertPoint InsertPoint` | `YamaEngine/Audio/AudioMixerSystem.cs` | 36 |
| `Instance` | `AudioEngine` | `static AudioEngine Instance` | `YamaEngine/Audio/AudioCoreSystem.cs` | 645 |
| `Instance` | `WwiseAudioSystem` | `static WwiseAudioSystem? Instance` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 424 |
| `InstanceId` | `AdvancedAudioSourceComponent` | `Guid InstanceId` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1491 |
| `InstanceId` | `AudioEventInstance` | `int InstanceId` | `YamaEngine/Audio/AudioEventSystem.cs` | 540 |
| `InstanceId` | `ConcurrencyEntry` | `Guid InstanceId` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 763 |
| `InstanceId` | `InstanceSpatialState` | `Guid InstanceId` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 873 |
| `IntegratedLoudness` | `AudioAnalysisSnapshot` | `float IntegratedLoudness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1256 |
| `IntegratedLoudness` | `LoudnessAnalyzer` | `float IntegratedLoudness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 784 |
| `Interpolation` | `AudioParameterCurve` | `CurveInterpolationType Interpolation` | `YamaEngine/Audio/AudioEventSystem.cs` | 154 |
| `Inverse` | `FFT` | `static void Inverse(double[] real, double[] imag)` | `YamaEngine/Audio/AudioDSPReal.cs` | 862 |
| `Is3D` | `AdvancedAudioInstance` | `bool Is3D` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2749 |
| `Is3D` | `AudioClip` | `bool Is3D = true` | `YamaEngine/Audio/AudioSystem.cs` | 35 |
| `Is3D` | `AudioClipData` | `bool IsStreaming, IsLooping, Is3D` | `YamaEngine/Audio/AudioMixer.cs` | 14 |
| `Is3D` | `AudioEvent3DProperties` | `bool Is3D` | `YamaEngine/Audio/AudioEventSystem.cs` | 442 |
| `Is3D` | `AudioInstance` | `bool Is3D` | `YamaEngine/Audio/AudioSystem.cs` | 59 |
| `Is3D` | `AudioSource` | `bool Is3D = true` | `YamaEngine/Audio/AudioSource.cs` | 20 |
| `Is3D` | `AudioVoice` | `bool Is3D` | `YamaEngine/Audio/AudioCoreSystem.cs` | 130 |
| `Is3D` | `FMODAudioClip` | `bool Is3D` | `YamaEngine/Audio/FMODAudioSystem.cs` | 146 |
| `IsActive` | `ADSR_Envelope` | `bool IsActive` | `YamaEngine/Audio/AudioSynthReal.cs` | 284 |
| `IsActive` | `AudioListener` | `bool IsActive` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 156 |
| `IsActive` | `FadeCurve` | `bool IsActive` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1366 |
| `IsActive` | `Grain` | `bool IsActive` | `YamaEngine/Audio/AudioSynthReal.cs` | 1111 |
| `IsActive` | `SynthVoice` | `bool IsActive` | `YamaEngine/Audio/AudioSynthReal.cs` | 711 |
| `IsActive` | `VoiceChatManager` | `bool IsActive` | `YamaEngine/Audio/AudioMixer.cs` | 124 |
| `IsBackendInitialized` | `AdvancedAudioEngine` | `bool IsBackendInitialized` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1534 |
| `IsBuiltIn` | `ImpulseResponse` | `bool IsBuiltIn` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 79 |
| `IsCompleted` | `StreamDecodeTask` | `bool IsCompleted` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 495 |
| `IsCrossfading` | `SeamlessLoop` | `bool IsCrossfading` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 673 |
| `IsDeafened` | `VoiceChatManager` | `bool IsDeafened` | `YamaEngine/Audio/AudioMixer.cs` | 126 |
| `IsDefault` | `AudioDevice` | `bool IsDefault` | `YamaEngine/Audio/AudioCoreSystem.cs` | 71 |
| `IsDisposed` | `AudioEventInstance` | `bool IsDisposed` | `YamaEngine/Audio/AudioEventSystem.cs` | 576 |
| `IsDucking` | `AudioDucker` | `bool IsDucking` | `YamaEngine/Audio/AudioMixerSystem.cs` | 488 |
| `IsEmpty` | `AttenuationCurve` | `bool IsEmpty` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 138 |
| `IsEmpty` | `RingBuffer` | `bool IsEmpty` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 83 |
| `IsEnabled` | `DSPNode` | `bool IsEnabled = true` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 179 |
| `IsFinished` | `AudioSourceInstance` | `bool IsFinished` | `YamaEngine/Audio/AudioMixer.cs` | 50 |
| `IsFull` | `RingBuffer` | `bool IsFull` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 86 |
| `IsInitialized` | `CoreAudioBackend` | `bool IsInitialized` | `YamaEngine/Audio/AudioCoreSystem.cs` | 305 |
| `IsInitialized` | `DummyAudioBackend` | `bool IsInitialized` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1452 |
| `IsInitialized` | `FMODAudioSystem` | `bool IsInitialized` | `YamaEngine/Audio/FMODAudioSystem.cs` | 256 |
| `IsInitialized` | `HRTFData` | `bool IsInitialized` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 71 |
| `IsInitialized` | `MiniaudioBackend` | `bool IsInitialized` | `YamaEngine/Audio/MiniaudioBackend.cs` | 14 |
| `IsInitialized` | `OpenALSoftBackend` | `bool IsInitialized` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 74 |
| `IsInitialized` | `SoftwareAudioBackend` | `bool IsInitialized` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 31 |
| `IsInitialized` | `WasapiAudioOutput` | `bool IsInitialized` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 113 |
| `IsInitialized` | `WwiseAudioSystem` | `bool IsInitialized` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 436 |
| `IsLoaded` | `AudioBankReference` | `bool IsLoaded` | `YamaEngine/Audio/AudioBankSystem.cs` | 390 |
| `IsLoaded` | `FMODAudioClip` | `bool IsLoaded` | `YamaEngine/Audio/FMODAudioSystem.cs` | 149 |
| `IsLoaded` | `FMODBank` | `bool IsLoaded` | `YamaEngine/Audio/FMODAudioSystem.cs` | 224 |
| `IsLoaded` | `SoundDefinition` | `bool IsLoaded` | `YamaEngine/Audio/AudioBankSystem.cs` | 112 |
| `IsLoaded` | `StreamingAudioSource` | `bool IsLoaded` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1301 |
| `IsLoaded` | `VorbisDecoder` | `bool IsLoaded` | `YamaEngine/Audio/VorbisDecoder.cs` | 30 |
| `IsLoaded` | `WavDecoder` | `bool IsLoaded` | `YamaEngine/Audio/AudioDecoderReal.cs` | 74 |
| `IsLoaded` | `WwiseBank` | `bool IsLoaded` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 159 |
| `IsLooping` | `FMODAudioInstance` | `bool IsLooping` | `YamaEngine/Audio/FMODAudioSystem.cs` | 173 |
| `IsLooping` | `StreamingAudioSource` | `bool IsLooping` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1292 |
| `IsMuted` | `FMODBus` | `bool IsMuted` | `YamaEngine/Audio/FMODAudioSystem.cs` | 205 |
| `IsMuted` | `VoiceChatManager` | `bool IsMuted` | `YamaEngine/Audio/AudioMixer.cs` | 125 |
| `IsNativeLibraryAvailable` | `OpenALSoftBackend` | `bool IsNativeLibraryAvailable` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 77 |
| `IsObstructed` | `AudioObstruction` | `bool IsObstructed` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 200 |
| `IsOnset` | `OnsetDetector` | `bool IsOnset` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 548 |
| `IsPaused` | `AudioSystem` | `bool IsPaused` | `YamaEngine/Audio/AudioSystem.cs` | 112 |
| `IsPaused` | `FMODAudioInstance` | `bool IsPaused` | `YamaEngine/Audio/FMODAudioSystem.cs` | 172 |
| `IsPaused` | `FMODBus` | `bool IsPaused` | `YamaEngine/Audio/FMODAudioSystem.cs` | 206 |
| `IsPlaying` | `AudioBeatTracker` | `bool IsPlaying` | `YamaEngine/Audio/AudioSyncSystem.cs` | 147 |
| `IsPlaying` | `AudioTimeline` | `bool IsPlaying` | `YamaEngine/Audio/AudioSyncSystem.cs` | 394 |
| `IsPlaying` | `FMODAudioInstance` | `bool IsPlaying` | `YamaEngine/Audio/FMODAudioSystem.cs` | 162 |
| `IsPlaying` | `SeamlessLoop` | `bool IsPlaying` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 679 |
| `IsPowerOfTwo` | `FFT` | `static bool IsPowerOfTwo(int n)` | `YamaEngine/Audio/AudioDSPReal.cs` | 774 |
| `IsReady` | `CoreAudioBackend` | `bool IsReady` | `YamaEngine/Audio/AudioCoreSystem.cs` | 304 |
| `IsReady` | `OpenALBackend` | `bool IsReady` | `YamaEngine/Audio/AudioCoreSystem.cs` | 269 |
| `IsReady` | `XAudio2Backend` | `bool IsReady` | `YamaEngine/Audio/AudioCoreSystem.cs` | 285 |
| `IsReleasing` | `ADSR_Envelope` | `bool IsReleasing` | `YamaEngine/Audio/AudioSynthReal.cs` | 285 |
| `IsRunning` | `SMPTEClock` | `bool IsRunning` | `YamaEngine/Audio/AudioSyncSystem.cs` | 726 |
| `IsStopped` | `AudioSourceInstance` | `AudioSourceConfig Config; public bool IsPlaying, IsPaused, IsStopped = true` | `YamaEngine/Audio/AudioMixer.cs` | 36 |
| `IsStreaming` | `SoundDefinition` | `bool IsStreaming` | `YamaEngine/Audio/AudioBankSystem.cs` | 97 |
| `IsStudioEvent` | `FMODAudioInstance` | `bool IsStudioEvent` | `YamaEngine/Audio/FMODAudioSystem.cs` | 161 |
| `IsTransitioning` | `AudioMixer` | `bool IsTransitioning` | `YamaEngine/Audio/AudioMixerSystem.cs` | 651 |
| `IsVirtualized` | `InstanceSpatialState` | `bool IsVirtualized` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 885 |
| `KeyCount` | `AttenuationCurve` | `int KeyCount` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 137 |
| `KneeDb` | `AudioCompressor` | `float KneeDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 332 |
| `KneeWidth` | `Compressor` | `double KneeWidth` | `YamaEngine/Audio/AudioDSPReal.cs` | 1239 |
| `KneeWidth` | `CompressorEffect` | `float KneeWidth = 6f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 463 |
| `LFO` | `LFO` | `LFO(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 470 |
| `LabelValues` | `AudioEventParameter` | `Dictionary<string, int> LabelValues` | `YamaEngine/Audio/AudioEventSystem.cs` | 96 |
| `Language` | `AudioBank` | `string Language` | `YamaEngine/Audio/AudioBankSystem.cs` | 335 |
| `LargeRoom` | `AudioReverbPreset` | `static AudioReverbPreset LargeRoom` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 347 |
| `LastAccessTime` | `SoundDefinition` | `DateTime LastAccessTime` | `YamaEngine/Audio/AudioBankSystem.cs` | 115 |
| `LastBeatTime` | `AudioBeatTracker` | `double LastBeatTime` | `YamaEngine/Audio/AudioSyncSystem.cs` | 134 |
| `LastFlux` | `OnsetDetector` | `float LastFlux` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 545 |
| `LastMagnitude` | `SpectrumAnalyzer` | `double[] LastMagnitude` | `YamaEngine/Audio/AudioDSPReal.cs` | 1016 |
| `LastPlayedIndex` | `AudioCue` | `int LastPlayedIndex` | `YamaEngine/Audio/AudioEventSystem.cs` | 313 |
| `LastSnapshot` | `AudioAnalysisPipeline` | `AudioAnalysisSnapshot? LastSnapshot` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1299 |
| `LateReverbDelay` | `AudioReverbPreset` | `float LateReverbDelay` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 324 |
| `LateReverbGain` | `AudioReverbPreset` | `float LateReverbGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 318 |
| `LatestSnapshot` | `AudioAnalyzerComponent` | `AudioAnalysisSnapshot? LatestSnapshot` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1559 |
| `Layer` | `Mp3Info` | `MpegLayer Layer` | `YamaEngine/Audio/Mp3Decoder.cs` | 50 |
| `LeftGain` | `SpatializationResult` | `float LeftGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 631 |
| `LeftIR` | `HRTFData` | `float[,,] LeftIR` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 65 |
| `LeftLevel` | `AudioBus` | `float LeftLevel` | `YamaEngine/Audio/AudioMixerSystem.cs` | 108 |
| `Length` | `Grain` | `int Length` | `YamaEngine/Audio/AudioSynthReal.cs` | 1105 |
| `Length` | `ImpulseResponse` | `int Length` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 70 |
| `LengthList` | `VorbisCodebook` | `int[] LengthList` | `YamaEngine/Audio/VorbisDecoder.cs` | 336 |
| `LevelMeter` | `LevelMeter` | `LevelMeter(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioMixerReal.cs` | 108 |
| `LfoDepth` | `SynthPatch` | `double LfoDepth` | `YamaEngine/Audio/AudioSynthReal.cs` | 843 |
| `LfoFrequency` | `SynthPatch` | `double LfoFrequency` | `YamaEngine/Audio/AudioSynthReal.cs` | 842 |
| `Limiter` | `LimitMode` | `Limiter(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1468 |
| `LinearMode` | `ADSR_Envelope` | `bool LinearMode` | `YamaEngine/Audio/AudioSynthReal.cs` | 286 |
| `LinearToDb` | `AudioOcclusionCalculator` | `static float LinearToDb(float linear)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1225 |
| `LinearToDb` | `LevelMeter` | `static double LinearToDb(double linear)` | `YamaEngine/Audio/AudioMixerReal.cs` | 264 |
| `LinkwitzRileyFilter` | `LinkwitzRileyFilter` | `LinkwitzRileyFilter(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 543 |
| `Listener` | `SoundAttenuationSystem` | `AudioListener Listener = new AudioListener` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1371 |
| `ListenerCount` | `AudioSystem` | `int ListenerCount` | `YamaEngine/Audio/AudioSystem.cs` | 110 |
| `ListenerFocusAngle` | `SoundAttenuationSettings` | `float ListenerFocusAngle = 45f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 251 |
| `ListenerFocusEnabled` | `SoundAttenuationSettings` | `bool ListenerFocusEnabled = false` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 245 |
| `ListenerFocusGain` | `SoundAttenuationSettings` | `float ListenerFocusGain = 1.2f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 248 |
| `ListenerId` | `AudioListener` | `int ListenerId` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 129 |
| `ListenerIndex` | `WwiseAudioListener` | `uint ListenerIndex` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 396 |
| `Load` | `FlacInfo` | `FlacInfo Load(byte[] data)` | `YamaEngine/Audio/FlacDecoder.cs` | 64 |
| `Load` | `FlacInfo` | `FlacInfo Load(string path)` | `YamaEngine/Audio/FlacDecoder.cs` | 112 |
| `Load` | `FrameInfo` | `Mp3Info Load(byte[] data)` | `YamaEngine/Audio/Mp3Decoder.cs` | 214 |
| `Load` | `FrameInfo` | `Mp3Info Load(string path)` | `YamaEngine/Audio/Mp3Decoder.cs` | 239 |
| `Load` | `StreamingAudioSource` | `void Load()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1312 |
| `Load` | `VorbisInfo` | `VorbisInfo Load(byte[] data)` | `YamaEngine/Audio/VorbisDecoder.cs` | 58 |
| `Load` | `VorbisInfo` | `VorbisInfo Load(string path)` | `YamaEngine/Audio/VorbisDecoder.cs` | 84 |
| `Load` | `WavDecoder` | `WavInfo Load(byte[] data)` | `YamaEngine/Audio/AudioDecoderReal.cs` | 79 |
| `Load` | `WavDecoder` | `WavInfo Load(string path)` | `YamaEngine/Audio/AudioDecoderReal.cs` | 90 |
| `Load` | `WwiseBank` | `bool Load(int memoryPoolId = -1)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 167 |
| `LoadBank` | `AudioBankManager` | `bool LoadBank(string bankName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 450 |
| `LoadBank` | `FMODAudioSystem` | `FMODBank LoadBank(string filePath)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 308 |
| `LoadBank` | `WwiseAudioSystem` | `WwiseBank? LoadBank(string bankName, int memoryPoolId = -1)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 487 |
| `LoadBankAsync` | `AudioBankManager` | `async Task<bool> LoadBankAsync(string bankName, CancellationToken cancellationToken = default)` | `YamaEngine/Audio/AudioBankSystem.cs` | 496 |
| `LoadClip` | `FMODAudioSystem` | `FMODAudioClip LoadClip(string filePath, bool is3D = true)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 333 |
| `LoadData` | `MemoryStreamAudio` | `void LoadData(float[] pcmData, int channels, int sampleRate)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 416 |
| `LoadFromRaw` | `IRLoader` | `ImpulseResponse LoadFromRaw(float[] data, int sampleRate, string name = "CustomIR")` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 206 |
| `LoadFromWAV` | `IRLoader` | `ImpulseResponse LoadFromWAV(string filePath, string name = "")` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 185 |
| `LoadImpulseResponse` | `ConvolutionReverb` | `void LoadImpulseResponse(float[] ir)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 559 |
| `LoadPatch` | `Synthesizer` | `void LoadPatch(string name)` | `YamaEngine/Audio/AudioSynthReal.cs` | 964 |
| `LoadSnapshot` | `AudioMixer` | `bool LoadSnapshot(string name)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 692 |
| `LoadSound` | `AudioMemoryPool` | `bool LoadSound(SoundDefinition sound)` | `YamaEngine/Audio/AudioBankSystem.cs` | 182 |
| `LoadSource` | `GranularSynth` | `void LoadSource(float[] audio, int sampleRate, int channels = 1)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1181 |
| `LoadState` | `AudioBank` | `AudioBankLoadState LoadState` | `YamaEngine/Audio/AudioBankSystem.cs` | 338 |
| `LoadTimeSeconds` | `AudioBank` | `float LoadTimeSeconds` | `YamaEngine/Audio/AudioBankSystem.cs` | 359 |
| `LoadType` | `SoundDefinition` | `AudioLoadType LoadType` | `YamaEngine/Audio/AudioBankSystem.cs` | 85 |
| `LoadedBankCount` | `FMODAudioSystem` | `int LoadedBankCount` | `YamaEngine/Audio/FMODAudioSystem.cs` | 572 |
| `LoadedClipCount` | `FMODAudioSystem` | `int LoadedClipCount` | `YamaEngine/Audio/FMODAudioSystem.cs` | 571 |
| `LoadedCount` | `AudioMemoryPool` | `int LoadedCount` | `YamaEngine/Audio/AudioBankSystem.cs` | 286 |
| `Log2` | `FFT` | `static int Log2(int n)` | `YamaEngine/Audio/AudioDSPReal.cs` | 782 |
| `Log2n` | `MdctLookup` | `int N, Log2n` | `YamaEngine/Audio/VorbisDecoder.cs` | 1423 |
| `Look` | `VorbisInfo` | `long Look(int n)` | `YamaEngine/Audio/VorbisDecoder.cs` | 280 |
| `Loop` | `AdvancedAudioInstance` | `bool Loop` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2750 |
| `Loop` | `AdvancedAudioSourceComponent` | `bool Loop` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1481 |
| `Loop` | `AudioInstance` | `bool Loop` | `YamaEngine/Audio/AudioSystem.cs` | 64 |
| `Loop` | `AudioSource` | `bool Loop = false` | `YamaEngine/Audio/AudioSource.cs` | 21 |
| `Loop` | `SoundCueResult` | `bool Loop` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1159 |
| `LoopEnd` | `WavInfo` | `int LoopEnd` | `YamaEngine/Audio/AudioDecoderReal.cs` | 43 |
| `LoopEndSeconds` | `SeamlessLoop` | `float LoopEndSeconds` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 664 |
| `LoopNode` | `LoopNode` | `LoopNode(SoundCueNode? input = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1202 |
| `LoopStart` | `WavInfo` | `int LoopStart` | `YamaEngine/Audio/AudioDecoderReal.cs` | 42 |
| `LoopStartSeconds` | `SeamlessLoop` | `float LoopStartSeconds` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 661 |
| `LoopTrigger` | `TimelineEvent` | `bool LoopTrigger` | `YamaEngine/Audio/AudioSyncSystem.cs` | 372 |
| `Looping` | `AudioClip` | `bool Looping` | `YamaEngine/Audio/AudioSystem.cs` | 36 |
| `Looping` | `AudioStream` | `bool Looping` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 170 |
| `Looping` | `AudioTimeline` | `bool Looping` | `YamaEngine/Audio/AudioSyncSystem.cs` | 391 |
| `Looping` | `AudioVoice` | `bool Looping` | `YamaEngine/Audio/AudioCoreSystem.cs` | 112 |
| `LoudnessAnalyzer` | `AudioAnalysisPipeline` | `LoudnessAnalyzer LoudnessAnalyzer` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1296 |
| `LoudnessAnalyzer` | `LoudnessAnalyzer` | `LoudnessAnalyzer()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 820 |
| `LowFrequencyCuttoff` | `AudioReverbPreset` | `float LowFrequencyCuttoff` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 312 |
| `LowFrequencyGain` | `AudioReverbPreset` | `float LowFrequencyGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 306 |
| `LowGain` | `AudioReverb` | `float LowGain` | `YamaEngine/Audio/AudioEffectSystem.cs` | 490 |
| `LowPassFrequency` | `AudioDelay` | `float LowPassFrequency` | `YamaEngine/Audio/AudioEffectSystem.cs` | 615 |
| `LowPassStage1` | `LinkwitzRileyFilter` | `BiquadFilter LowPassStage1` | `YamaEngine/Audio/AudioDSPReal.cs` | 540 |
| `LowPassStage2` | `LinkwitzRileyFilter` | `BiquadFilter LowPassStage2` | `YamaEngine/Audio/AudioDSPReal.cs` | 541 |
| `LowpassCutoff` | `SpatializationResult` | `float LowpassCutoff` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 618 |
| `LpCutoff` | `DelayEffect` | `float LpCutoff = 3000f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 520 |
| `LpcPredict` | `FlacInfo` | `static int LpcPredict(int[] coefficients, int shift, int[] samples, int n, int order)` | `YamaEngine/Audio/FlacDecoder.cs` | 326 |
| `LufsLevel` | `LevelMeter` | `double LufsLevel` | `YamaEngine/Audio/AudioMixerReal.cs` | 105 |
| `Magnitude` | `FFT` | `static double[] Magnitude(double[] real, double[] imag)` | `YamaEngine/Audio/AudioDSPReal.cs` | 887 |
| `MakeupGain` | `Compressor` | `double MakeupGain` | `YamaEngine/Audio/AudioDSPReal.cs` | 1240 |
| `MakeupGain` | `CompressorEffect` | `float MakeupGain = 0f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 461 |
| `MakeupGainDb` | `AudioCompressor` | `float MakeupGainDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 335 |
| `MapType` | `VorbisCodebook` | `int MapType` | `YamaEngine/Audio/VorbisDecoder.cs` | 337 |
| `Mapping` | `MdctLookup` | `int BlockFlag, WindowType, TransformType, Mapping` | `YamaEngine/Audio/VorbisDecoder.cs` | 2183 |
| `MarkedForLoad` | `AudioBankReference` | `bool MarkedForLoad` | `YamaEngine/Audio/AudioBankSystem.cs` | 393 |
| `Marker` | `TimelineEvent` | `AudioSyncMarker? Marker` | `YamaEngine/Audio/AudioSyncSystem.cs` | 363 |
| `Master` | `AudioBus` | `static AudioBus Master` | `YamaEngine/Audio/AudioMixerSystem.cs` | 61 |
| `MasterBus` | `AudioBusGraph` | `AdvancedAudioBus MasterBus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 808 |
| `MasterBus` | `AudioMixerReal` | `AudioMixerBus MasterBus` | `YamaEngine/Audio/AudioMixerReal.cs` | 577 |
| `MasterBus` | `MasterBus` | `MasterBus() : base("Master")` | `YamaEngine/Audio/AudioMixerSystem.cs` | 278 |
| `MasterClass` | `SoundClassManager` | `SoundClassEntry MasterClass` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1068 |
| `MasterLeft` | `MasterBus` | `float MasterLeft` | `YamaEngine/Audio/AudioMixerSystem.cs` | 267 |
| `MasterPeakLevel` | `AdvancedAudioEngine` | `float MasterPeakLevel` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1600 |
| `MasterRight` | `MasterBus` | `float MasterRight` | `YamaEngine/Audio/AudioMixerSystem.cs` | 270 |
| `MasterSpectrum` | `AudioMixer` | `SpectrumAnalyzer MasterSpectrum` | `YamaEngine/Audio/AudioMixerSystem.cs` | 643 |
| `MasterSpectrum` | `MasterBus` | `float[]? MasterSpectrum` | `YamaEngine/Audio/AudioMixerSystem.cs` | 273 |
| `MasterVU` | `AudioMixer` | `VUMeter MasterVU` | `YamaEngine/Audio/AudioMixerSystem.cs` | 640 |
| `MasterVolume` | `AudioSystem` | `float MasterVolume` | `YamaEngine/Audio/AudioSystem.cs` | 113 |
| `MasterVolume` | `CoreAudioBackend` | `float MasterVolume` | `YamaEngine/Audio/AudioCoreSystem.cs` | 303 |
| `MasterVolume` | `FMODAudioSystem` | `float MasterVolume` | `YamaEngine/Audio/FMODAudioSystem.cs` | 255 |
| `MasterVolume` | `OpenALBackend` | `float MasterVolume` | `YamaEngine/Audio/AudioCoreSystem.cs` | 268 |
| `MasterVolume` | `XAudio2Backend` | `float MasterVolume` | `YamaEngine/Audio/AudioCoreSystem.cs` | 284 |
| `MaxActiveVoices` | `VoiceVirtualizationSystem` | `int MaxActiveVoices = 32` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 901 |
| `MaxAttenuation` | `AudioOcclusionCalculator` | `float MaxAttenuation = 30f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1206 |
| `MaxBPM` | `BeatDetector` | `float MaxBPM = 180f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 383 |
| `MaxBlockSize` | `FlacInfo` | `int MaxBlockSize` | `YamaEngine/Audio/FlacDecoder.cs` | 44 |
| `MaxCapacityBytes` | `AudioMemoryPool` | `long MaxCapacityBytes` | `YamaEngine/Audio/AudioBankSystem.cs` | 141 |
| `MaxChannels` | `FMODAudioSystem` | `int MaxChannels` | `YamaEngine/Audio/FMODAudioSystem.cs` | 252 |
| `MaxConcurrency` | `SoundClassEntry` | `int MaxConcurrency = 0` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1013 |
| `MaxConcurrency` | `SoundConcurrency` | `int MaxConcurrency = 8` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 755 |
| `MaxConcurrentStreams` | `AudioStreamingManager` | `int MaxConcurrentStreams` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 505 |
| `MaxConcurrentVoices` | `AudioEngine` | `int MaxConcurrentVoices` | `YamaEngine/Audio/AudioCoreSystem.cs` | 673 |
| `MaxCutoff` | `AudioOcclusion` | `double MaxCutoff` | `YamaEngine/Audio/AudioSpatialReal.cs` | 458 |
| `MaxDelay` | `AudioCueEntry` | `float MaxDelay` | `YamaEngine/Audio/AudioEventSystem.cs` | 286 |
| `MaxDiffractions` | `AudioPropagation` | `int MaxDiffractions` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 545 |
| `MaxDistance` | `AdvancedAudioInstance` | `float MaxDistance = 500f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2752 |
| `MaxDistance` | `AdvancedAudioSourceComponent` | `float MaxDistance = 500f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1487 |
| `MaxDistance` | `AirAbsorption` | `double MaxDistance` | `YamaEngine/Audio/AudioSpatialReal.cs` | 392 |
| `MaxDistance` | `Audio3DSettings` | `float MaxDistance` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 70 |
| `MaxDistance` | `AudioEvent3DProperties` | `float MaxDistance` | `YamaEngine/Audio/AudioEventSystem.cs` | 427 |
| `MaxDistance` | `AudioInstance` | `float MaxDistance = 500f` | `YamaEngine/Audio/AudioSystem.cs` | 61 |
| `MaxDistance` | `DistanceAttenuation` | `double MaxDistance` | `YamaEngine/Audio/AudioSpatialReal.cs` | 223 |
| `MaxDistance` | `FMODAudioClip` | `float MaxDistance` | `YamaEngine/Audio/FMODAudioSystem.cs` | 148 |
| `MaxFrameSize` | `FlacInfo` | `int MaxFrameSize` | `YamaEngine/Audio/FlacDecoder.cs` | 46 |
| `MaxFrequency` | `PitchDetector` | `float MaxFrequency = 2000f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 620 |
| `MaxGrains` | `GranularSynth` | `int MaxGrains` | `YamaEngine/Audio/AudioSynthReal.cs` | 1156 |
| `MaxInstances` | `AdvancedAudioEngine` | `int MaxInstances = 256` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1528 |
| `MaxInstances` | `AudioEvent` | `int MaxInstances` | `YamaEngine/Audio/AudioEventSystem.cs` | 463 |
| `MaxPaths` | `AudioPropagation` | `int MaxPaths` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 548 |
| `MaxPitchShift` | `DopplerEffectReal` | `double MaxPitchShift` | `YamaEngine/Audio/AudioSpatialReal.cs` | 302 |
| `MaxRayDistance` | `AudioOcclusionSystem` | `float MaxRayDistance` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 233 |
| `MaxReflections` | `AudioPropagation` | `int MaxReflections` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 542 |
| `MaxValue` | `AudioEventParameter` | `float MaxValue` | `YamaEngine/Audio/AudioEventSystem.cs` | 90 |
| `MaxVoices` | `Synthesizer` | `int MaxVoices` | `YamaEngine/Audio/AudioSynthReal.cs` | 875 |
| `MdctBackward` | `MdctLookup` | `void MdctBackward(MdctLookup init, float[] input, int inOff, float[] output, int outOff)` | `YamaEngine/Audio/VorbisDecoder.cs` | 1747 |
| `MdctBitreverse` | `MdctLookup` | `static void MdctBitreverse(MdctLookup init, float[] x, int xOff)` | `YamaEngine/Audio/VorbisDecoder.cs` | 1694 |
| `MdctButterflies` | `MdctLookup` | `static void MdctButterflies(MdctLookup init, float[] x, int xOff, int points)` | `YamaEngine/Audio/VorbisDecoder.cs` | 1674 |
| `MdctInit` | `MdctLookup` | `static MdctLookup MdctInit(int n)` | `YamaEngine/Audio/VorbisDecoder.cs` | 1430 |
| `MedianFilterSize` | `PitchDetector` | `int MedianFilterSize = 5` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 626 |
| `MemoryPoolId` | `SoundDefinition` | `int MemoryPoolId` | `YamaEngine/Audio/AudioBankSystem.cs` | 91 |
| `MemoryStreamAudio` | `MemoryStreamAudio` | `MemoryStreamAudio(string name = "MemoryStream")` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 410 |
| `MetalPipe` | `AudioReverbPreset` | `static AudioReverbPreset MetalPipe` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 365 |
| `Meter` | `AudioMixerBus` | `LevelMeter Meter` | `YamaEngine/Audio/AudioMixerReal.cs` | 303 |
| `Meter` | `AudioMixerChannel` | `LevelMeter Meter` | `YamaEngine/Audio/AudioMixerReal.cs` | 423 |
| `MicVolume` | `VoiceChatManager` | `float MicVolume` | `YamaEngine/Audio/AudioMixer.cs` | 127 |
| `MinBPM` | `BeatDetector` | `float MinBPM = 60f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 380 |
| `MinBlockSize` | `FlacInfo` | `int MinBlockSize` | `YamaEngine/Audio/FlacDecoder.cs` | 43 |
| `MinCutoff` | `AudioOcclusion` | `double MinCutoff` | `YamaEngine/Audio/AudioSpatialReal.cs` | 457 |
| `MinDelay` | `AudioCueEntry` | `float MinDelay` | `YamaEngine/Audio/AudioEventSystem.cs` | 284 |
| `MinDistance` | `AdvancedAudioInstance` | `float MinDistance = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2751 |
| `MinDistance` | `AdvancedAudioSourceComponent` | `float MinDistance = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1485 |
| `MinDistance` | `Audio3DSettings` | `float MinDistance` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 67 |
| `MinDistance` | `AudioEvent3DProperties` | `float MinDistance` | `YamaEngine/Audio/AudioEventSystem.cs` | 424 |
| `MinDistance` | `AudioInstance` | `float MinDistance = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 60 |
| `MinDistance` | `AudioSourceConfig` | `float MinDistance = 1f, MaxDistance = 500f, Rolloff = 1f` | `YamaEngine/Audio/AudioMixer.cs` | 24 |
| `MinDistance` | `FMODAudioClip` | `float MinDistance` | `YamaEngine/Audio/FMODAudioSystem.cs` | 147 |
| `MinFrameSize` | `FlacInfo` | `int MinFrameSize` | `YamaEngine/Audio/FlacDecoder.cs` | 45 |
| `MinFrequency` | `PitchDetector` | `float MinFrequency = 50f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 617 |
| `MinValue` | `AudioEventParameter` | `float MinValue` | `YamaEngine/Audio/AudioEventSystem.cs` | 87 |
| `Minutes` | `SMPTETimeCode` | `readonly int Minutes` | `YamaEngine/Audio/AudioSyncSystem.cs` | 657 |
| `Mix` | `ActiveMixState` | `SoundMix Mix` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 637 |
| `Mix` | `AudioDSP` | `static float[] Mix(float[] a, float[] b, float gainA = 1f, float gainB = 1f)` | `YamaEngine/Audio/AudioDSP.cs` | 146 |
| `Mix` | `AudioDistortion` | `float Mix` | `YamaEngine/Audio/AudioEffectSystem.cs` | 898 |
| `Mix` | `AudioEffect` | `float Mix` | `YamaEngine/Audio/AudioEffectSystem.cs` | 33 |
| `Mix` | `ImpulseResponse` | `static ImpulseResponse Mix(ImpulseResponse a, ImpulseResponse b, float mixA = 0.5f, float mixB = 0.5f)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 147 |
| `MixAll` | `MultiIRMixer` | `ImpulseResponse MixAll(string outputName = "MixedIR")` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 343 |
| `MixDown` | `MasterBus` | `void MixDown(float[] outputBuffer, int channels, int sampleRate)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 281 |
| `MixIn` | `AudioBuffer` | `void MixIn(AudioBuffer other, float gain)` | `YamaEngine/Audio/AudioDSPReal.cs` | 202 |
| `MixIn` | `AudioMixerBus` | `void MixIn(float[] source, int numFrames, double gain)` | `YamaEngine/Audio/AudioMixerReal.cs` | 334 |
| `MixInstance` | `AdvancedAudioMixer` | `void MixInstance(float[] output, AdvancedAudioInstance instance, float spatialGain, float pan)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1151 |
| `MixManager` | `SoundAttenuationSystem` | `SoundMixManager MixManager` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1379 |
| `MixReadAll` | `AudioStreamingManager` | `int MixReadAll(float[] outputBuffer, int channels, int sampleRate)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 570 |
| `MixWetDry` | `AudioEffect` | `void MixWetDry(float[] dry, float[] wet)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 58 |
| `Mixer` | `AdvancedAudioEngine` | `AdvancedAudioMixer Mixer` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1546 |
| `Mixer` | `AudioBusGroup` | `AudioMixer Mixer` | `YamaEngine/Audio/AudioMixerSystem.cs` | 325 |
| `MixerNode` | `MixerNode` | `MixerNode()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1289 |
| `ModLFO` | `SynthVoice` | `LFO ModLFO` | `YamaEngine/Audio/AudioSynthReal.cs` | 708 |
| `Mode` | `AudioEffectChain` | `EffectChainMode Mode` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1023 |
| `Mode` | `Compressor` | `DetectionMode Mode` | `YamaEngine/Audio/AudioDSPReal.cs` | 1241 |
| `Mode` | `FilterMode` | `FilterMode Mode` | `YamaEngine/Audio/AudioSynthReal.cs` | 595 |
| `Mode` | `LimitMode` | `LimitMode Mode` | `YamaEngine/Audio/AudioDSPReal.cs` | 1466 |
| `Model` | `DistanceAttenuation` | `AttenuationModel Model` | `YamaEngine/Audio/AudioSpatialReal.cs` | 221 |
| `ModulatorNode` | `ModulatorNode` | `ModulatorNode(SoundCueNode? input = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1231 |
| `MomentaryLoudness` | `AudioAnalysisSnapshot` | `float MomentaryLoudness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1250 |
| `MomentaryLoudness` | `LoudnessAnalyzer` | `float MomentaryLoudness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 778 |
| `MonoToStereo` | `ChannelMapper` | `static void MonoToStereo(float[] mono, float[] stereoLeft, float[] stereoRight)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 894 |
| `MovingAverageFilter` | `MovingAverageFilter` | `MovingAverageFilter(int length = 8)` | `YamaEngine/Audio/AudioDSPReal.cs` | 718 |
| `Music` | `AudioBus` | `static AudioBus Music` | `YamaEngine/Audio/AudioMixerSystem.cs` | 62 |
| `MusicBus` | `AdvancedAudioEngine` | `AdvancedAudioBus? MusicBus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1590 |
| `MusicClass` | `SoundClassManager` | `SoundClassEntry MusicClass` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1072 |
| `Mute` | `AudioMixerBus` | `bool Mute` | `YamaEngine/Audio/AudioMixerReal.cs` | 299 |
| `Mute` | `AudioMixerChannel` | `bool Mute` | `YamaEngine/Audio/AudioMixerReal.cs` | 419 |
| `Mute` | `AudioSourceConfig` | `bool Loop, PlayOnAwake, Mute` | `YamaEngine/Audio/AudioMixer.cs` | 23 |
| `Muted` | `AdvancedAudioBus` | `bool Muted` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 710 |
| `Muted` | `AudioBus` | `bool Muted` | `YamaEngine/Audio/AudioMixerSystem.cs` | 84 |
| `Muted` | `AudioBusState` | `bool Muted` | `YamaEngine/Audio/AudioSystem.cs` | 77 |
| `Muted` | `SoundClass` | `bool Muted` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 473 |
| `Muted` | `SoundClassEntry` | `bool Muted` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1007 |
| `NShortSfb` | `FrameInfo` | `int GlobalGain, BlockType, MixedBlockFlag, NLongSfb, NShortSfb` | `YamaEngine/Audio/Mp3Decoder.cs` | 541 |
| `Name` | `AdvancedAudioBus` | `string Name` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 704 |
| `Name` | `AdvancedAudioEngine` | `string Name` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1518 |
| `Name` | `AudioAnalyzerSystem` | `string Name` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1578 |
| `Name` | `AudioBank` | `string Name` | `YamaEngine/Audio/AudioBankSystem.cs` | 329 |
| `Name` | `AudioBus` | `string Name` | `YamaEngine/Audio/AudioMixerSystem.cs` | 72 |
| `Name` | `AudioClip` | `string Name` | `YamaEngine/Audio/AudioSystem.cs` | 28 |
| `Name` | `AudioCue` | `string Name` | `YamaEngine/Audio/AudioEventSystem.cs` | 301 |
| `Name` | `AudioDucker` | `string Name` | `YamaEngine/Audio/AudioMixerSystem.cs` | 455 |
| `Name` | `AudioEffect` | `string Name` | `YamaEngine/Audio/AudioEffectSystem.cs` | 21 |
| `Name` | `AudioEffectChain` | `string Name` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1020 |
| `Name` | `AudioEvent` | `string Name` | `YamaEngine/Audio/AudioEventSystem.cs` | 454 |
| `Name` | `AudioEventParameter` | `string Name` | `YamaEngine/Audio/AudioEventSystem.cs` | 78 |
| `Name` | `AudioListener` | `string Name` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 132 |
| `Name` | `AudioMemoryPool` | `string Name` | `YamaEngine/Audio/AudioBankSystem.cs` | 135 |
| `Name` | `AudioMixerBus` | `string Name` | `YamaEngine/Audio/AudioMixerReal.cs` | 295 |
| `Name` | `AudioMixerChannel` | `string Name` | `YamaEngine/Audio/AudioMixerReal.cs` | 415 |
| `Name` | `AudioParameterCurve` | `string Name` | `YamaEngine/Audio/AudioEventSystem.cs` | 148 |
| `Name` | `AudioReverbPreset` | `string Name` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 288 |
| `Name` | `AudioReverbZone` | `string Name` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 404 |
| `Name` | `AudioSampleClip` | `string Name = ""` | `YamaEngine/Audio/AudioSource.cs` | 91 |
| `Name` | `AudioStream` | `string Name` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 146 |
| `Name` | `AudioSwitch` | `string Name` | `YamaEngine/Audio/AudioEventSystem.cs` | 225 |
| `Name` | `AudioSyncMarker` | `string Name` | `YamaEngine/Audio/AudioSyncSystem.cs` | 62 |
| `Name` | `AudioTimeline` | `string Name` | `YamaEngine/Audio/AudioSyncSystem.cs` | 379 |
| `Name` | `BiquadEffectAdapter` | `string Name` | `YamaEngine/Audio/AudioMixerReal.cs` | 812 |
| `Name` | `CompressorEffectAdapter` | `string Name` | `YamaEngine/Audio/AudioMixerReal.cs` | 850 |
| `Name` | `DSPNode` | `string Name = ""` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 177 |
| `Name` | `EQBand` | `string Name` | `YamaEngine/Audio/AudioEffectSystem.cs` | 241 |
| `Name` | `FMODBus` | `string Name` | `YamaEngine/Audio/FMODAudioSystem.cs` | 203 |
| `Name` | `ImpulseResponse` | `string Name` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 55 |
| `Name` | `MixerSnapshot` | `string Name` | `YamaEngine/Audio/AudioMixerSystem.cs` | 388 |
| `Name` | `ReverbEffectAdapter` | `string Name` | `YamaEngine/Audio/AudioMixerReal.cs` | 895 |
| `Name` | `SoundAttenuationSystem` | `string Name` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1357 |
| `Name` | `SoundClass` | `string Name` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 468 |
| `Name` | `SoundClassEntry` | `string Name` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 999 |
| `Name` | `SoundCue` | `string Name = "SoundCue"` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1308 |
| `Name` | `SoundDefinition` | `string Name` | `YamaEngine/Audio/AudioBankSystem.cs` | 76 |
| `Name` | `SoundMix` | `string Name = "SoundMix"` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 622 |
| `Name` | `SynthPatch` | `string Name` | `YamaEngine/Audio/AudioSynthReal.cs` | 832 |
| `Name` | `WwiseAudioSource` | `string Name` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 333 |
| `NetworkStreamAudio` | `NetworkStreamAudio` | `NetworkStreamAudio(string url)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 334 |
| `NewGuid` | `AdvancedAudioBus` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 706 |
| `NewGuid` | `AdvancedAudioInstance` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2741 |
| `NewGuid` | `AudioClip` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Audio/AudioSystem.cs` | 27 |
| `NewGuid` | `AudioInstance` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Audio/AudioSystem.cs` | 50 |
| `NextBeatTime` | `AudioBeatTracker` | `double NextBeatTime` | `YamaEngine/Audio/AudioSyncSystem.cs` | 137 |
| `NoiseGate` | `NoiseGate` | `NoiseGate(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1565 |
| `Normal` | `ReflectionSurface` | `Vector3 Normal` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1236 |
| `Normalize` | `AudioDSP` | `static float[] Normalize(float[] buf)` | `YamaEngine/Audio/AudioDSP.cs` | 139 |
| `Normalize` | `IREditor` | `static ImpulseResponse Normalize(ImpulseResponse ir, float targetLevel = 1f)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 480 |
| `Normalize` | `ImpulseResponse` | `void Normalize(float targetLevel = 1f)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 130 |
| `NoteNumber` | `SynthVoice` | `int NoteNumber` | `YamaEngine/Audio/AudioSynthReal.cs` | 709 |
| `NoteOff` | `ADSR_Envelope` | `void NoteOff()` | `YamaEngine/Audio/AudioSynthReal.cs` | 324 |
| `NoteOff` | `SynthVoice` | `void NoteOff()` | `YamaEngine/Audio/AudioSynthReal.cs` | 761 |
| `NoteOff` | `Synthesizer` | `void NoteOff(int noteNumber)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1025 |
| `NoteOn` | `ADSR_Envelope` | `void NoteOn()` | `YamaEngine/Audio/AudioSynthReal.cs` | 312 |
| `NoteOn` | `SynthVoice` | `void NoteOn(int noteNumber, double velocity = 1.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 749 |
| `NoteOn` | `Synthesizer` | `void NoteOn(int noteNumber, double velocity = 1.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 973 |
| `NoteToFrequency` | `SynthVoice` | `static double NoteToFrequency(int noteNumber, double detuneCents = 0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 741 |
| `NumBooks` | `VorbisCodebook` | `int Order, Rate, BarkMap, AmpBits, AmpDb, NumBooks` | `YamaEngine/Audio/VorbisDecoder.cs` | 737 |
| `NumFrames` | `Mp3Info` | `long NumFrames` | `YamaEngine/Audio/Mp3Decoder.cs` | 56 |
| `NumSamples` | `Mp3Info` | `long NumSamples` | `YamaEngine/Audio/Mp3Decoder.cs` | 57 |
| `NumSamples` | `VorbisInfo` | `long NumSamples` | `YamaEngine/Audio/VorbisDecoder.cs` | 41 |
| `NumSamples` | `WavInfo` | `int NumSamples` | `YamaEngine/Audio/AudioDecoderReal.cs` | 44 |
| `Numerator` | `AudioBeatTracker` | `int Numerator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 119 |
| `Numerator` | `AudioSyncMarker` | `int Numerator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 77 |
| `Numerator` | `TempoChangeEvent` | `int Numerator` | `YamaEngine/Audio/AudioSyncSystem.cs` | 261 |
| `OK` | `FMODNative` | `static bool OK(int result)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 126 |
| `Occluded` | `SpatializationResult` | `bool Occluded` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 622 |
| `Occlusion` | `AdvancedAudioEngine` | `AudioOcclusionCalculator Occlusion` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1548 |
| `Occlusion` | `AudioSpatializer` | `AudioOcclusionSystem Occlusion` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 663 |
| `Occlusion` | `SpatialAudioProcessor` | `AudioOcclusion Occlusion` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1011 |
| `OcclusionEnabled` | `SoundAttenuationSettings` | `bool OcclusionEnabled = false` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 254 |
| `OcclusionFactor` | `AudioObstruction` | `float OcclusionFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 203 |
| `OcclusionFactor` | `AudioOcclusion` | `double OcclusionFactor` | `YamaEngine/Audio/AudioSpatialReal.cs` | 456 |
| `OcclusionGain` | `SpatialAudioParams` | `float OcclusionGain` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2734 |
| `OcclusionGain` | `SpatializationResult` | `float OcclusionGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 640 |
| `OcclusionLowpassCutoff` | `SoundAttenuationSettings` | `float OcclusionLowpassCutoff = 800f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 260 |
| `OcclusionTrace` | `SoundAttenuator` | `bool OcclusionTrace(Vector3 sourcePos, Vector3 listenerPos, IPhysicsWorld physics)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1132 |
| `OcclusionVolumeAttenuation` | `SoundAttenuationSettings` | `float OcclusionVolumeAttenuation = 0.4f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 257 |
| `Off` | `AudioReverbPreset` | `static AudioReverbPreset Off` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 341 |
| `OnAudioCallback` | `WasapiAudioOutput` | `event AudioCallback? OnAudioCallback` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 108 |
| `OnBeat` | `AudioBeatTracker` | `event BeatCallback? OnBeat` | `YamaEngine/Audio/AudioSyncSystem.cs` | 153 |
| `OnBeatMissed` | `AudioBeatTracker` | `event Action? OnBeatMissed` | `YamaEngine/Audio/AudioSyncSystem.cs` | 155 |
| `OnBusVolumeChanged` | `AudioSystem` | `event Action<AudioBus, float>? OnBusVolumeChanged` | `YamaEngine/Audio/AudioSystem.cs` | 118 |
| `OnClockTick` | `MIDISync` | `event Action? OnClockTick` | `YamaEngine/Audio/AudioSyncSystem.cs` | 594 |
| `OnComplete` | `AudioTimeline` | `event Action? OnComplete` | `YamaEngine/Audio/AudioSyncSystem.cs` | 397 |
| `OnCompleted` | `AudioEventInstance` | `event Action<AudioEventInstance>? OnCompleted` | `YamaEngine/Audio/AudioEventSystem.cs` | 582 |
| `OnContinue` | `MIDISync` | `event Action? OnContinue` | `YamaEngine/Audio/AudioSyncSystem.cs` | 591 |
| `OnDispose` | `AudioEffect` | `virtual void OnDispose()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 55 |
| `OnFire` | `AudioSyncMarker` | `event Action<AudioSyncMarker>? OnFire` | `YamaEngine/Audio/AudioSyncSystem.cs` | 89 |
| `OnFrameUpdate` | `AudioOcclusionSystem` | `void OnFrameUpdate()` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 268 |
| `OnLogMessage` | `AdvancedAudioEngine` | `event Action<string>? OnLogMessage` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1605 |
| `OnLoop` | `AudioVoice` | `event Action<AudioVoice>? OnLoop` | `YamaEngine/Audio/AudioCoreSystem.cs` | 145 |
| `OnPause` | `AudioSystem` | `event Action<AudioInstance>? OnPause` | `YamaEngine/Audio/AudioSystem.cs` | 117 |
| `OnPlay` | `AdvancedAudioEngine` | `event Action<AdvancedAudioInstance>? OnPlay` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1603 |
| `OnPlay` | `AudioSystem` | `event Action<AudioInstance>? OnPlay` | `YamaEngine/Audio/AudioSystem.cs` | 115 |
| `OnPlay` | `AudioVoice` | `event Action<AudioVoice>? OnPlay` | `YamaEngine/Audio/AudioCoreSystem.cs` | 139 |
| `OnSongPositionPointer` | `MIDISync` | `event Action<int>? OnSongPositionPointer` | `YamaEngine/Audio/AudioSyncSystem.cs` | 597 |
| `OnStart` | `MIDISync` | `event Action? OnStart` | `YamaEngine/Audio/AudioSyncSystem.cs` | 585 |
| `OnStarted` | `AudioEventInstance` | `event Action<AudioEventInstance>? OnStarted` | `YamaEngine/Audio/AudioEventSystem.cs` | 584 |
| `OnStateChanged` | `AudioEventInstance` | `event Action<AudioEventInstance, AudioEventInstanceState, AudioEventInstanceState>? OnStateChanged` | `YamaEngine/Audio/AudioEventSystem.cs` | 586 |
| `OnStateChanged` | `AudioSwitch` | `event Action<AudioSwitch, int, int>? OnStateChanged` | `YamaEngine/Audio/AudioEventSystem.cs` | 237 |
| `OnStop` | `AdvancedAudioEngine` | `event Action<AdvancedAudioInstance>? OnStop` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1604 |
| `OnStop` | `AudioSystem` | `event Action<AudioInstance>? OnStop` | `YamaEngine/Audio/AudioSystem.cs` | 116 |
| `OnStop` | `AudioVoice` | `event Action<AudioVoice>? OnStop` | `YamaEngine/Audio/AudioCoreSystem.cs` | 142 |
| `OnStop` | `MIDISync` | `event Action? OnStop` | `YamaEngine/Audio/AudioSyncSystem.cs` | 588 |
| `Once` | `SyncCallbackEntry` | `bool Once` | `YamaEngine/Audio/AudioSyncSystem.cs` | 507 |
| `OnePoleFilter` | `OnePoleType` | `OnePoleFilter(double sampleRate = 44100.0, double cutoff = 1000.0, OnePoleType type = OnePoleType.LowPass)` | `YamaEngine/Audio/AudioDSPReal.cs` | 474 |
| `OnsetDetected` | `AudioAnalysisSnapshot` | `bool OnsetDetected` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1241 |
| `OnsetDetector` | `AudioAnalysisPipeline` | `OnsetDetector OnsetDetector` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1294 |
| `Open` | `AudioStream` | `abstract bool Open()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 180 |
| `Open` | `FileStreamAudio` | `override bool Open()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 221 |
| `Open` | `MemoryStreamAudio` | `override bool Open()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 424 |
| `Open` | `NetworkStreamAudio` | `override bool Open()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 340 |
| `OpenStream` | `AudioStreamingManager` | `AudioStream? OpenStream(AudioStream stream)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 528 |
| `OrientationFront` | `AkTransform` | `Vector3 OrientationFront` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 104 |
| `OrientationTop` | `AkTransform` | `Vector3 OrientationTop` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 105 |
| `Osc` | `SynthVoice` | `Oscillator Osc` | `YamaEngine/Audio/AudioSynthReal.cs` | 705 |
| `OscType` | `SynthPatch` | `OscillatorType OscType` | `YamaEngine/Audio/AudioSynthReal.cs` | 833 |
| `Oscillator` | `Oscillator` | `Oscillator(double sampleRate = 44100.0, OscillatorType type = OscillatorType.Sine,` | `YamaEngine/Audio/AudioSynthReal.cs` | 81 |
| `OuterAngle` | `ConeSettings` | `float OuterAngle` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 187 |
| `OuterConeAngle` | `Audio3DSettings` | `float OuterConeAngle` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 79 |
| `OuterConeAngle` | `AudioEvent3DProperties` | `float OuterConeAngle` | `YamaEngine/Audio/AudioEventSystem.cs` | 433 |
| `OuterConeVolume` | `Audio3DSettings` | `float OuterConeVolume` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 82 |
| `OuterConeVolume` | `AudioEvent3DProperties` | `float OuterConeVolume` | `YamaEngine/Audio/AudioEventSystem.cs` | 436 |
| `OuterGain` | `ConeSettings` | `float OuterGain` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 189 |
| `Output` | `AudioBus` | `AudioBus? Output` | `YamaEngine/Audio/AudioMixerSystem.cs` | 171 |
| `OutputBufferSize` | `AdvancedAudioEngine` | `int OutputBufferSize = 2048` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1526 |
| `OutputBusName` | `AudioMixerBus` | `string OutputBusName` | `YamaEngine/Audio/AudioMixerReal.cs` | 301 |
| `OutputBusName` | `AudioMixerChannel` | `string OutputBusName` | `YamaEngine/Audio/AudioMixerReal.cs` | 421 |
| `OutputChannels` | `AudioMixerReal` | `int OutputChannels` | `YamaEngine/Audio/AudioMixerReal.cs` | 580 |
| `OutputMax` | `AudioParameterCurve` | `float OutputMax` | `YamaEngine/Audio/AudioEventSystem.cs` | 160 |
| `OutputMin` | `AudioParameterCurve` | `float OutputMin` | `YamaEngine/Audio/AudioEventSystem.cs` | 157 |
| `OutputSampleRate` | `AudioStreamResampler` | `double OutputSampleRate` | `YamaEngine/Audio/AudioDecoderReal.cs` | 568 |
| `Overlap` | `GranularSynth` | `double Overlap` | `YamaEngine/Audio/AudioSynthReal.cs` | 1153 |
| `PPQN` | `MIDISync` | `const int PPQN = 24` | `YamaEngine/Audio/AudioSyncSystem.cs` | 573 |
| `Pan` | `AdvancedAudioBus` | `float Pan` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 714 |
| `Pan` | `AudioBus` | `float Pan` | `YamaEngine/Audio/AudioMixerSystem.cs` | 81 |
| `Pan` | `AudioInstance` | `float Pan` | `YamaEngine/Audio/AudioSystem.cs` | 56 |
| `Pan` | `AudioMixerChannel` | `double Pan` | `YamaEngine/Audio/AudioMixerReal.cs` | 418 |
| `Pan` | `FMODAudioInstance` | `float Pan` | `YamaEngine/Audio/FMODAudioSystem.cs` | 174 |
| `Pan` | `Grain` | `double Pan` | `YamaEngine/Audio/AudioSynthReal.cs` | 1107 |
| `Pan` | `SpatializationResult` | `float Pan` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 616 |
| `PanMode` | `PanLaw` | `PanLaw PanMode` | `YamaEngine/Audio/AudioMixerReal.cs` | 435 |
| `PanRandom` | `GranularSynth` | `double PanRandom` | `YamaEngine/Audio/AudioSynthReal.cs` | 1152 |
| `ParameterId` | `AudioEventParameter` | `string ParameterId` | `YamaEngine/Audio/AudioEventSystem.cs` | 81 |
| `ParameterRefs` | `AudioBank` | `List<string> ParameterRefs` | `YamaEngine/Audio/AudioBankSystem.cs` | 347 |
| `Parameters` | `AudioEvent` | `List<AudioEventParameter> Parameters` | `YamaEngine/Audio/AudioEventSystem.cs` | 481 |
| `Parent` | `SoundClass` | `SoundClass? Parent` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 477 |
| `Parent` | `SoundClassEntry` | `SoundClassEntry Parent` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1009 |
| `ParentBus` | `AudioBus` | `AudioBus? ParentBus` | `YamaEngine/Audio/AudioMixerSystem.cs` | 93 |
| `PartBooks` | `VorbisCodebook` | `VorbisCodebook[][] PartBooks` | `YamaEngine/Audio/VorbisDecoder.cs` | 1145 |
| `PartitionClass` | `VorbisCodebook` | `int[] PartitionClass` | `YamaEngine/Audio/VorbisDecoder.cs` | 741 |
| `Partitions` | `VorbisCodebook` | `int Partitions` | `YamaEngine/Audio/VorbisDecoder.cs` | 740 |
| `Partvals` | `VorbisCodebook` | `int Partvals` | `YamaEngine/Audio/VorbisDecoder.cs` | 1142 |
| `PassiveVolumeMix` | `SoundClass` | `float PassiveVolumeMix = 0f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 475 |
| `Patches` | `Synthesizer` | `IReadOnlyDictionary<string, SynthPatch> Patches` | `YamaEngine/Audio/AudioSynthReal.cs` | 886 |
| `Path` | `FMODAudioClip` | `string Path` | `YamaEngine/Audio/FMODAudioSystem.cs` | 143 |
| `Path` | `FMODBus` | `string Path` | `YamaEngine/Audio/FMODAudioSystem.cs` | 201 |
| `PathPoints` | `AudioPropagationPath` | `List<Vector3> PathPoints` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 523 |
| `Pause` | `AdvancedAudioEngine` | `void Pause(Guid instanceId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2021 |
| `Pause` | `AudioEventInstance` | `void Pause()` | `YamaEngine/Audio/AudioEventSystem.cs` | 646 |
| `Pause` | `AudioSourceInstance` | `void Pause()` | `YamaEngine/Audio/AudioMixer.cs` | 47 |
| `Pause` | `AudioSystem` | `void Pause(Guid instanceId)` | `YamaEngine/Audio/AudioSystem.cs` | 238 |
| `Pause` | `AudioVoice` | `void Pause()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 164 |
| `PauseAll` | `AdvancedAudioEngine` | `void PauseAll()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2059 |
| `PauseAll` | `AudioEngine` | `void PauseAll()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 869 |
| `PauseAll` | `AudioSystem` | `void PauseAll(AudioBus? bus = null)` | `YamaEngine/Audio/AudioSystem.cs` | 263 |
| `PauseAll` | `FMODAudioSystem` | `void PauseAll()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 566 |
| `PauseAllByClass` | `AdvancedAudioEngine` | `void PauseAllByClass(string soundClassName)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2067 |
| `PauseInstance` | `FMODAudioSystem` | `void PauseInstance(Guid instanceId)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 457 |
| `Paused` | `SoundClassEntry` | `bool Paused` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1005 |
| `Pcm` | `WaveFormatTag` | `const int Pcm = 1` | `YamaEngine/Audio/AudioDecoderReal.cs` | 24 |
| `Peak` | `AudioDSP` | `static float Peak(float[] buf)` | `YamaEngine/Audio/AudioDSP.cs` | 173 |
| `Peak` | `AudioFeatures` | `float Peak` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1067 |
| `PeakDecay` | `VUMeter` | `float PeakDecay` | `YamaEngine/Audio/AudioMixerSystem.cs` | 578 |
| `PeakHoldDb` | `LevelMeter` | `double PeakHoldDb` | `YamaEngine/Audio/AudioMixerReal.cs` | 106 |
| `PeakL` | `VUMeter` | `float PeakL` | `YamaEngine/Audio/AudioMixerSystem.cs` | 566 |
| `PeakLevel` | `AdvancedAudioBus` | `float PeakLevel` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 722 |
| `PeakLevel` | `AudioBusState` | `float PeakLevel` | `YamaEngine/Audio/AudioSystem.cs` | 80 |
| `PeakLevel` | `LevelMeter` | `double PeakLevel` | `YamaEngine/Audio/AudioMixerReal.cs` | 101 |
| `PeakLevelDb` | `LevelMeter` | `double PeakLevelDb` | `YamaEngine/Audio/AudioMixerReal.cs` | 102 |
| `PeakR` | `VUMeter` | `float PeakR` | `YamaEngine/Audio/AudioMixerSystem.cs` | 569 |
| `Peaks` | `SpectrumAnalyzer` | `List<(double freq, double mag)> Peaks` | `YamaEngine/Audio/AudioDSPReal.cs` | 1020 |
| `PendingFrames` | `VoiceChatManager` | `int PendingFrames` | `YamaEngine/Audio/AudioMixer.cs` | 151 |
| `PerformVirtualization` | `AudioBankManager` | `void PerformVirtualization()` | `YamaEngine/Audio/AudioBankSystem.cs` | 610 |
| `Phase` | `BeatDetector` | `float Phase` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 398 |
| `Phase` | `Oscillator` | `double Phase` | `YamaEngine/Audio/AudioSynthReal.cs` | 77 |
| `PhaseOffset` | `LFO` | `double PhaseOffset` | `YamaEngine/Audio/AudioSynthReal.cs` | 467 |
| `Phrasebook` | `VorbisCodebook` | `VorbisCodebook Phrasebook` | `YamaEngine/Audio/VorbisDecoder.cs` | 1144 |
| `PhysicsWorld` | `SoundAttenuationSystem` | `IPhysicsWorld? PhysicsWorld` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1369 |
| `PingPong` | `AudioDelay` | `bool PingPong` | `YamaEngine/Audio/AudioEffectSystem.cs` | 612 |
| `Pipeline` | `AudioAnalyzerComponent` | `AudioAnalysisPipeline Pipeline` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1556 |
| `Pitch` | `AdvancedAudioInstance` | `float Pitch = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2746 |
| `Pitch` | `AdvancedAudioSourceComponent` | `float Pitch = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1479 |
| `Pitch` | `AudioAnalysisSnapshot` | `float Pitch` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1247 |
| `Pitch` | `AudioBus` | `float Pitch` | `YamaEngine/Audio/AudioMixerSystem.cs` | 78 |
| `Pitch` | `AudioEventInstance` | `float Pitch` | `YamaEngine/Audio/AudioEventSystem.cs` | 552 |
| `Pitch` | `AudioInstance` | `float Pitch = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 55 |
| `Pitch` | `AudioSource` | `float Pitch = 1.0f` | `YamaEngine/Audio/AudioSource.cs` | 19 |
| `Pitch` | `AudioVoice` | `float Pitch` | `YamaEngine/Audio/AudioCoreSystem.cs` | 109 |
| `Pitch` | `FMODAudioInstance` | `float Pitch` | `YamaEngine/Audio/FMODAudioSystem.cs` | 171 |
| `Pitch` | `Grain` | `double Pitch` | `YamaEngine/Audio/AudioSynthReal.cs` | 1106 |
| `Pitch` | `GranularSynth` | `double Pitch` | `YamaEngine/Audio/AudioSynthReal.cs` | 1149 |
| `Pitch` | `SoundClass` | `float Pitch = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 470 |
| `Pitch` | `SoundClassEntry` | `float Pitch = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1003 |
| `Pitch` | `SoundCueResult` | `float Pitch = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1158 |
| `Pitch` | `SoundMixClassOverride` | `float Pitch` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 606 |
| `Pitch` | `WavePlayerNode` | `float Pitch = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1177 |
| `PitchAdjuster` | `SoundClass` | `float PitchAdjuster = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 472 |
| `PitchDetector` | `AudioAnalysisPipeline` | `PitchDetector PitchDetector` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1295 |
| `PitchFactor` | `SpatializationResult` | `float PitchFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 614 |
| `PitchModulation` | `ModulatorNode` | `float PitchModulation = 0f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1229 |
| `PitchRandom` | `GranularSynth` | `double PitchRandom` | `YamaEngine/Audio/AudioSynthReal.cs` | 1150 |
| `PitchRatio` | `AudioPitchShifter` | `float PitchRatio` | `YamaEngine/Audio/AudioEffectSystem.cs` | 957 |
| `PitchShiftSemitones` | `AudioPitchShifter` | `float PitchShiftSemitones` | `YamaEngine/Audio/AudioEffectSystem.cs` | 954 |
| `Play` | `AudioEventInstance` | `void Play()` | `YamaEngine/Audio/AudioEventSystem.cs` | 618 |
| `Play` | `AudioSourceInstance` | `void Play()` | `YamaEngine/Audio/AudioMixer.cs` | 45 |
| `Play` | `AudioTimeline` | `void Play()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 447 |
| `Play` | `AudioVoice` | `void Play()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 155 |
| `Play` | `SoundCuePlayer` | `AudioInstance? Play(SoundCue cue, Vector3 position)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1336 |
| `Play2D` | `AdvancedAudioEngine` | `AdvancedAudioInstance? Play2D(AudioClip clip, float volume = 1f, float pitch = 1f,` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1948 |
| `Play3D` | `AdvancedAudioEngine` | `AdvancedAudioInstance? Play3D(AudioClip clip, Vector3 position, float volume = 1f,` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1901 |
| `PlayClip` | `FMODAudioSystem` | `FMODAudioInstance PlayClip(FMODAudioClip clip, Vector3? position = null, float volume = 1.0f, float pitch = 1.0f, bool loop = false)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 368 |
| `PlayEvent` | `FMODAudioSystem` | `FMODAudioInstance PlayEvent(string eventPath, Vector3? position = null)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 403 |
| `PlayEvent` | `WwiseAudioSource` | `uint PlayEvent(uint eventID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 352 |
| `PlayEvent` | `WwiseAudioSource` | `uint PlayEvent(WwiseEvent evt)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 359 |
| `PlayForEntity` | `SoundAttenuationSystem` | `AudioInstance? PlayForEntity(int entityId, EntityComponentSystem ecs,` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1621 |
| `PlayLooping` | `AudioSystem` | `AudioInstance PlayLooping(AudioClip? clip, Vector3 position, float volume = 1f, float fadeIn = 0f)` | `YamaEngine/Audio/AudioSystem.cs` | 196 |
| `PlayOneShot` | `AdvancedAudioEngine` | `void PlayOneShot(AudioSampleClip clip, Vector3 position, float volume = 1.0f)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2519 |
| `PlayOneShot` | `AudioSystem` | `AudioInstance PlayOneShot(AudioClip? clip, Vector3 position, float volume = 1f, float pitch = 1f)` | `YamaEngine/Audio/AudioSystem.cs` | 167 |
| `PlayOneShot` | `FMODAudioSystem` | `FMODAudioInstance PlayOneShot(string clipPath, Vector3? position = null, float volume = 1.0f, float pitch = 1.0f)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 362 |
| `PlaySoundFile` | `CoreAudioBackend` | `void PlaySoundFile(string path)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 459 |
| `PlayTime` | `AudioSource` | `int PlayTime` | `YamaEngine/Audio/AudioSource.cs` | 24 |
| `PlayWithAttenuation` | `SoundAttenuationSystem` | `AudioInstance? PlayWithAttenuation(SoundCue cue, Vector3 position)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1556 |
| `PlayWithAttenuation` | `SoundAttenuationSystem` | `AudioInstance? PlayWithAttenuation(AudioClip? clip, Vector3 position,` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1590 |
| `PlayWithFadeIn` | `AdvancedAudioEngine` | `AdvancedAudioInstance? PlayWithFadeIn(AudioClip clip, Vector3 position,` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1988 |
| `PlaybackMode` | `AudioCue` | `AudioEventPlaybackMode PlaybackMode` | `YamaEngine/Audio/AudioEventSystem.cs` | 307 |
| `PlaybackMode` | `AudioEvent` | `AudioEventPlaybackMode PlaybackMode` | `YamaEngine/Audio/AudioEventSystem.cs` | 475 |
| `PlaybackSpeed` | `GranularSynth` | `double PlaybackSpeed` | `YamaEngine/Audio/AudioSynthReal.cs` | 1155 |
| `PlaybackTime` | `AdvancedAudioInstance` | `float PlaybackTime` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2747 |
| `PlaybackTime` | `AudioInstance` | `float PlaybackTime` | `YamaEngine/Audio/AudioSystem.cs` | 57 |
| `PlaybackTime` | `StreamingAudioSource` | `float PlaybackTime` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1293 |
| `Points` | `AudioParameterCurve` | `List<CurvePoint> Points` | `YamaEngine/Audio/AudioEventSystem.cs` | 151 |
| `PoolId` | `AudioMemoryPool` | `int PoolId` | `YamaEngine/Audio/AudioBankSystem.cs` | 132 |
| `PoolType` | `AudioMemoryPool` | `MemoryPoolType PoolType` | `YamaEngine/Audio/AudioBankSystem.cs` | 138 |
| `PooledCount` | `AudioBufferPool` | `int PooledCount` | `YamaEngine/Audio/AudioCoreSystem.cs` | 553 |
| `PopElapsed` | `ActiveMixState` | `float PopElapsed` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 641 |
| `PopMix` | `SoundMixManager` | `void PopMix(SoundMix mix)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 662 |
| `Popping` | `ActiveMixState` | `bool Popping` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 640 |
| `Position` | `AdvancedAudioInstance` | `Vector3 Position` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2743 |
| `Position` | `AkTransform` | `Vector3 Position` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 103 |
| `Position` | `AudioEventInstance` | `Vector3 Position` | `YamaEngine/Audio/AudioEventSystem.cs` | 555 |
| `Position` | `AudioInstance` | `Vector3 Position` | `YamaEngine/Audio/AudioSystem.cs` | 52 |
| `Position` | `AudioListener` | `Vector3 Position` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 135 |
| `Position` | `AudioReverbZone` | `Vector3 Position` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 410 |
| `Position` | `AudioSource` | `Vector3 Position` | `YamaEngine/Audio/AudioSource.cs` | 17 |
| `Position` | `AudioVoice` | `Vector3 Position` | `YamaEngine/Audio/AudioCoreSystem.cs` | 124 |
| `Position` | `ConcurrencyEntry` | `Vector3 Position` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 764 |
| `Position` | `FMODAudioInstance` | `Vector3 Position` | `YamaEngine/Audio/FMODAudioSystem.cs` | 168 |
| `Position` | `FMOD_3D_ATTRIBUTES` | `Vector3 Position` | `YamaEngine/Audio/FMODAudioSystem.cs` | 134 |
| `Position` | `Grain` | `int Position` | `YamaEngine/Audio/AudioSynthReal.cs` | 1104 |
| `Position` | `InstanceSpatialState` | `Vector3 Position` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 890 |
| `Position` | `ReflectionSurface` | `Vector3 Position` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1235 |
| `Position` | `WwiseAudioListener` | `Vector3 Position` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 397 |
| `Position` | `WwiseAudioSource` | `Vector3 Position` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 336 |
| `PositionRandom` | `GranularSynth` | `double PositionRandom` | `YamaEngine/Audio/AudioSynthReal.cs` | 1151 |
| `Post` | `WwiseEvent` | `uint Post(ulong gameObjectID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 201 |
| `PostByName` | `WwiseEvent` | `static uint PostByName(string eventName, ulong gameObjectID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 211 |
| `PostEffects` | `AudioBus` | `List<AudioBusEffectSlot> PostEffects` | `YamaEngine/Audio/AudioMixerSystem.cs` | 102 |
| `PostEvent` | `WwiseAudioSystem` | `uint PostEvent(uint eventID, ulong gameObjectID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 522 |
| `PostTrigger` | `WwiseAudioSource` | `void PostTrigger(string triggerName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 375 |
| `Postlist` | `VorbisCodebook` | `int[] Postlist` | `YamaEngine/Audio/VorbisDecoder.cs` | 745 |
| `PowerSpectrum` | `FFT` | `static double[] PowerSpectrum(double[] real, double[] imag)` | `YamaEngine/Audio/AudioDSPReal.cs` | 899 |
| `PreDelay` | `AudioReverb` | `float PreDelay` | `YamaEngine/Audio/AudioEffectSystem.cs` | 478 |
| `PreDelay` | `AudioReverbPreset` | `float PreDelay` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 297 |
| `PreDelayMs` | `ReverbEffect` | `float PreDelayMs = 20f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 222 |
| `PreEffects` | `AudioBus` | `List<AudioBusEffectSlot> PreEffects` | `YamaEngine/Audio/AudioMixerSystem.cs` | 99 |
| `PreReadBufferSize` | `AudioStreamingManager` | `int PreReadBufferSize` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 508 |
| `PreReadBufferSize` | `FileStreamAudio` | `int PreReadBufferSize` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 207 |
| `PreloadedSeconds` | `AudioClipData` | `float PreloadedSeconds = 2f` | `YamaEngine/Audio/AudioMixer.cs` | 15 |
| `Prepare` | `AudioBus` | `void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 188 |
| `Priority` | `AdvancedAudioInstance` | `int Priority = 100` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2766 |
| `Priority` | `AdvancedAudioSourceComponent` | `int Priority = 100` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1495 |
| `Priority` | `AudioEvent` | `AudioEventPriority Priority` | `YamaEngine/Audio/AudioEventSystem.cs` | 460 |
| `Priority` | `AudioInstance` | `int Priority` | `YamaEngine/Audio/AudioSystem.cs` | 65 |
| `Priority` | `AudioReverbZone` | `int Priority` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 422 |
| `Priority` | `AudioSourceConfig` | `int Priority = 128` | `YamaEngine/Audio/AudioMixer.cs` | 28 |
| `Priority` | `AudioVoice` | `int Priority` | `YamaEngine/Audio/AudioCoreSystem.cs` | 133 |
| `Priority` | `FMODAudioInstance` | `int Priority` | `YamaEngine/Audio/FMODAudioSystem.cs` | 175 |
| `Priority` | `InstanceSpatialState` | `int Priority` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 888 |
| `Priority` | `SoundAttenuationSettings` | `int Priority = 0` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 266 |
| `Priority` | `SoundCueResult` | `int Priority` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1164 |
| `Priority` | `SoundDefinition` | `int Priority` | `YamaEngine/Audio/AudioBankSystem.cs` | 94 |
| `Priority` | `StreamDecodeTask` | `int Priority` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 492 |
| `Process` | `ADSR_Envelope` | `double Process(double dt)` | `YamaEngine/Audio/AudioSynthReal.cs` | 345 |
| `Process` | `ADSR_Envelope` | `void Process(float[] buffer, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 414 |
| `Process` | `AirAbsorption` | `double Process(double sample)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 430 |
| `Process` | `AlgorithmicReverb` | `double Process(double input)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 773 |
| `Process` | `AllpassFilter` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 623 |
| `Process` | `AudioBus` | `void Process(float currentTime, int sampleRate, out float[] output, int frameCount, int channels, bool anySolo)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 215 |
| `Process` | `AudioChorus` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 711 |
| `Process` | `AudioCompressor` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 344 |
| `Process` | `AudioDelay` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 636 |
| `Process` | `AudioDistortion` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 905 |
| `Process` | `AudioEQ` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 296 |
| `Process` | `AudioEffect` | `virtual void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 39 |
| `Process` | `AudioEffectChain` | `void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1060 |
| `Process` | `AudioFilter` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 193 |
| `Process` | `AudioFlanger` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 781 |
| `Process` | `AudioLimiter` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 427 |
| `Process` | `AudioMixerBus` | `void Process(int numFrames, float[] outputBuffer)` | `YamaEngine/Audio/AudioMixerReal.cs` | 349 |
| `Process` | `AudioMixerReal` | `void Process(float[] outputBuffer, int numFrames)` | `YamaEngine/Audio/AudioMixerReal.cs` | 663 |
| `Process` | `AudioOcclusion` | `double Process(double sample)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 490 |
| `Process` | `AudioPhaser` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 839 |
| `Process` | `AudioPitchShifter` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 970 |
| `Process` | `AudioReverb` | `override void Process(float[] samples, int sampleRate)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 539 |
| `Process` | `BeatDetector` | `bool Process(float[] samples, float dt)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 417 |
| `Process` | `BiquadEffectAdapter` | `void Process(float[] buffer, int channels)` | `YamaEngine/Audio/AudioMixerReal.cs` | 825 |
| `Process` | `BiquadFilter` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 426 |
| `Process` | `ChorusEffect` | `override float Process(float input)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 608 |
| `Process` | `CombFilter` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 683 |
| `Process` | `Compressor` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1297 |
| `Process` | `CompressorEffect` | `override float Process(float input)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 470 |
| `Process` | `CompressorEffectAdapter` | `void Process(float[] buffer, int channels)` | `YamaEngine/Audio/AudioMixerReal.cs` | 868 |
| `Process` | `ConvolutionReverb` | `void Process(float[] input, float[] output)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 602 |
| `Process` | `DSPNode` | `abstract float Process(float input)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 189 |
| `Process` | `DelayEffect` | `override float Process(float input)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 542 |
| `Process` | `EQFilterType` | `override float Process(float input)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 426 |
| `Process` | `Expander` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1414 |
| `Process` | `FilterMode` | `double Process(double input, double lfoValue = 0, double envValue = 0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 622 |
| `Process` | `GranularSynth` | `(double left, double right) Process()` | `YamaEngine/Audio/AudioSynthReal.cs` | 1233 |
| `Process` | `GranularSynth` | `void Process(float[] outputLeft, float[] outputRight, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1310 |
| `Process` | `GranularSynth` | `void Process(float[] output, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1320 |
| `Process` | `HRTFConvolver` | `void Process(float[] input, float[] leftOutput, float[] rightOutput)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 121 |
| `Process` | `LFO` | `double Process()` | `YamaEngine/Audio/AudioSynthReal.cs` | 494 |
| `Process` | `LFO` | `void Process(float[] buffer, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 550 |
| `Process` | `LevelMeter` | `void Process(float[] buffer, int channels)` | `YamaEngine/Audio/AudioMixerReal.cs` | 144 |
| `Process` | `LimitMode` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1478 |
| `Process` | `LoudnessAnalyzer` | `void Process(float[] samples, int sampleRate, float dt)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 830 |
| `Process` | `LoudnessAnalyzer` | `float Process(float x)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 999 |
| `Process` | `MovingAverageFilter` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 726 |
| `Process` | `NoiseGate` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1578 |
| `Process` | `OnePoleType` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 510 |
| `Process` | `OnsetDetector` | `float Process(float[] spectrum)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 557 |
| `Process` | `Oscillator` | `double Process()` | `YamaEngine/Audio/AudioSynthReal.cs` | 126 |
| `Process` | `Oscillator` | `void Process(float[] buffer, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 217 |
| `Process` | `PanLaw` | `void Process(float[] outputBuffer, int numFrames, int outputChannels)` | `YamaEngine/Audio/AudioMixerReal.cs` | 480 |
| `Process` | `ReverbEffect` | `override float Process(float input)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 276 |
| `Process` | `ReverbEffectAdapter` | `void Process(float[] buffer, int channels)` | `YamaEngine/Audio/AudioMixerReal.cs` | 911 |
| `Process` | `SpatialAudioProcessor` | `void Process(float[] input, float[] outputLeft, float[] outputRight, double dt)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1066 |
| `Process` | `SynthVoice` | `double Process()` | `YamaEngine/Audio/AudioSynthReal.cs` | 769 |
| `Process` | `SynthVoice` | `void Process(float[] buffer, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 799 |
| `Process` | `Synthesizer` | `double Process()` | `YamaEngine/Audio/AudioSynthReal.cs` | 1048 |
| `Process` | `Synthesizer` | `void Process(float[] outputLeft, float[] outputRight, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1064 |
| `Process` | `Synthesizer` | `void Process(float[] output, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1074 |
| `Process` | `TransientDesigner` | `double Process(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1666 |
| `ProcessBuffer` | `AdvancedAudioBus` | `void ProcessBuffer(float[] buffer, int channels)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 740 |
| `ProcessBuffer` | `AirAbsorption` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 435 |
| `ProcessBuffer` | `AlgorithmicReverb` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 841 |
| `ProcessBuffer` | `AllpassFilter` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 634 |
| `ProcessBuffer` | `AudioOcclusion` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 499 |
| `ProcessBuffer` | `BiquadFilter` | `void ProcessBuffer(float[] buffer, int start, int count)` | `YamaEngine/Audio/AudioDSPReal.cs` | 435 |
| `ProcessBuffer` | `BiquadFilter` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 441 |
| `ProcessBuffer` | `BiquadFilter` | `void ProcessBuffer(double[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 446 |
| `ProcessBuffer` | `CombFilter` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 693 |
| `ProcessBuffer` | `Compressor` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1342 |
| `ProcessBuffer` | `DSPChain` | `void ProcessBuffer(float[] buffer, int channels)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 686 |
| `ProcessBuffer` | `DSPNode` | `virtual void ProcessBuffer(float[] buffer, int channels)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 195 |
| `ProcessBuffer` | `Expander` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1437 |
| `ProcessBuffer` | `FilterMode` | `void ProcessBuffer(float[] buffer, int count)` | `YamaEngine/Audio/AudioSynthReal.cs` | 681 |
| `ProcessBuffer` | `LimitMode` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1531 |
| `ProcessBuffer` | `MovingAverageFilter` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 735 |
| `ProcessBuffer` | `NoiseGate` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1620 |
| `ProcessBuffer` | `OnePoleType` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 518 |
| `ProcessBuffer` | `TransientDesigner` | `void ProcessBuffer(float[] buffer)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1712 |
| `ProcessDecodeQueue` | `AudioStreamingManager` | `void ProcessDecodeQueue()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 617 |
| `ProcessGraph` | `AudioBusGraph` | `void ProcessGraph(float[] outputBuffer, int channels)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 901 |
| `ProcessHighPass` | `LinkwitzRileyFilter` | `double ProcessHighPass(double sample, BiquadFilter highpass1, BiquadFilter highpass2)` | `YamaEngine/Audio/AudioDSPReal.cs` | 579 |
| `ProcessLowPass` | `LinkwitzRileyFilter` | `double ProcessLowPass(double sample)` | `YamaEngine/Audio/AudioDSPReal.cs` | 573 |
| `ProcessMicInput` | `VoiceChatManager` | `short[] ProcessMicInput(short[] rawInput)` | `YamaEngine/Audio/AudioMixer.cs` | 130 |
| `ProcessMix` | `AudioMixer` | `void ProcessMix(float[] outputBuffer, int channels, int sampleRate)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 752 |
| `ProcessStereo` | `AlgorithmicReverb` | `void ProcessStereo(float[] inputLeft, float[] inputRight,` | `YamaEngine/Audio/AudioSpatialReal.cs` | 799 |
| `Progress` | `AudioVoice` | `float Progress` | `YamaEngine/Audio/AudioCoreSystem.cs` | 121 |
| `Progress` | `FadeCurve` | `float Progress` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1367 |
| `Propagation` | `AudioSpatializer` | `AudioPropagation Propagation` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 666 |
| `Protocol` | `NetworkStreamAudio` | `NetworkStreamProtocol Protocol` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 323 |
| `PulseWidth` | `Oscillator` | `double PulseWidth` | `YamaEngine/Audio/AudioSynthReal.cs` | 78 |
| `PushMix` | `SoundMixManager` | `void PushMix(SoundMix mix)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 654 |
| `Q` | `AudioFilter` | `float Q` | `YamaEngine/Audio/AudioEffectSystem.cs` | 106 |
| `Q` | `EQBand` | `float Q` | `YamaEngine/Audio/AudioEffectSystem.cs` | 250 |
| `Q` | `EQBand` | `float Q = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 330 |
| `QDelta` | `VorbisCodebook` | `long QMin, QDelta` | `YamaEngine/Audio/VorbisDecoder.cs` | 338 |
| `QSequenceP` | `VorbisCodebook` | `int QQuant, QSequenceP` | `YamaEngine/Audio/VorbisDecoder.cs` | 339 |
| `Quality` | `AudioStreamResampler` | `ResampleQuality Quality` | `YamaEngine/Audio/AudioDecoderReal.cs` | 570 |
| `QuantList` | `VorbisCodebook` | `int[] QuantList` | `YamaEngine/Audio/VorbisDecoder.cs` | 340 |
| `QuantQ` | `VorbisCodebook` | `int Posts, QuantQ` | `YamaEngine/Audio/VorbisDecoder.cs` | 747 |
| `RMS` | `AudioDSP` | `static float RMS(float[] buf)` | `YamaEngine/Audio/AudioDSP.cs` | 167 |
| `RMS` | `AudioFeatures` | `float RMS` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1064 |
| `RMSLevel` | `AdvancedAudioBus` | `float RMSLevel` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 731 |
| `RMSLevel` | `AudioBusState` | `float RMSLevel` | `YamaEngine/Audio/AudioSystem.cs` | 81 |
| `RTPCID` | `WwiseRTPC` | `uint RTPCID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 222 |
| `RTPCName` | `WwiseRTPC` | `string RTPCName` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 223 |
| `RandomNode` | `RandomNode` | `RandomNode()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1190 |
| `Range` | `Expander` | `double Range` | `YamaEngine/Audio/AudioDSPReal.cs` | 1387 |
| `Range` | `NoiseGate` | `double Range` | `YamaEngine/Audio/AudioDSPReal.cs` | 1563 |
| `Rangebits` | `VorbisCodebook` | `int Mult, Rangebits` | `YamaEngine/Audio/VorbisDecoder.cs` | 744 |
| `Rate` | `AudioChorus` | `float Rate` | `YamaEngine/Audio/AudioEffectSystem.cs` | 685 |
| `Rate` | `AudioFlanger` | `float Rate` | `YamaEngine/Audio/AudioEffectSystem.cs` | 758 |
| `Rate` | `AudioPhaser` | `float Rate` | `YamaEngine/Audio/AudioEffectSystem.cs` | 814 |
| `Rate` | `ChorusEffect` | `float Rate = 1.5f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 573 |
| `Ratio` | `AudioCompressor` | `float Ratio` | `YamaEngine/Audio/AudioEffectSystem.cs` | 323 |
| `Ratio` | `AudioStreamResampler` | `double Ratio` | `YamaEngine/Audio/AudioDecoderReal.cs` | 569 |
| `Ratio` | `Compressor` | `double Ratio` | `YamaEngine/Audio/AudioDSPReal.cs` | 1236 |
| `Ratio` | `CompressorEffect` | `float Ratio = 4f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 455 |
| `Ratio` | `Expander` | `double Ratio` | `YamaEngine/Audio/AudioDSPReal.cs` | 1384 |
| `RaycastCallback` | `AudioOcclusionCalculator` | `Func<Vector3, Vector3, int>? RaycastCallback` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1210 |
| `RaycastCallback` | `AudioOcclusionSystem` | `AudioRaycastDelegate? RaycastCallback` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 230 |
| `Read` | `RingBuffer` | `int Read(float[] output, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 113 |
| `Read` | `SeamlessLoop` | `int Read(float[] buffer, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 712 |
| `Read` | `StreamingAudioSource` | `int Read(float[] output, int count)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1318 |
| `ReadBit` | `FlacInfo` | `uint ReadBit()` | `YamaEngine/Audio/FlacDecoder.cs` | 200 |
| `ReadBit` | `VorbisInfo` | `uint ReadBit()` | `YamaEngine/Audio/VorbisDecoder.cs` | 277 |
| `ReadBits` | `FlacInfo` | `uint ReadBits(int n)` | `YamaEngine/Audio/FlacDecoder.cs` | 185 |
| `ReadBits` | `VorbisInfo` | `uint ReadBits(int n)` | `YamaEngine/Audio/VorbisDecoder.cs` | 264 |
| `ReadBitsSigned` | `FlacInfo` | `int ReadBitsSigned(int n)` | `YamaEngine/Audio/FlacDecoder.cs` | 203 |
| `ReadBitsSigned` | `VorbisInfo` | `int ReadBitsSigned(int n)` | `YamaEngine/Audio/VorbisDecoder.cs` | 297 |
| `ReadFrame` | `AudioBuffer` | `int ReadFrame(float[] outputInterleaved, int maxFrames)` | `YamaEngine/Audio/AudioDSPReal.cs` | 140 |
| `ReadPosition` | `Grain` | `int ReadPosition` | `YamaEngine/Audio/AudioSynthReal.cs` | 1110 |
| `ReadRice` | `FlacInfo` | `int ReadRice(int k)` | `YamaEngine/Audio/FlacDecoder.cs` | 215 |
| `ReadSamples` | `AudioSource` | `bool ReadSamples(float[] outputBuffer, int frames, int channels)` | `YamaEngine/Audio/AudioSource.cs` | 30 |
| `ReadSamples` | `AudioStream` | `abstract int ReadSamples(float[] buffer, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 174 |
| `ReadSamples` | `FileStreamAudio` | `override int ReadSamples(float[] buffer, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 250 |
| `ReadSamples` | `MemoryStreamAudio` | `override int ReadSamples(float[] buffer, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 438 |
| `ReadSamples` | `NetworkStreamAudio` | `override int ReadSamples(float[] buffer, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 358 |
| `RecalculateCoefficients` | `BiquadFilter` | `void RecalculateCoefficients()` | `YamaEngine/Audio/AudioDSPReal.cs` | 312 |
| `RefCount` | `AudioBankReference` | `int RefCount` | `YamaEngine/Audio/AudioBankSystem.cs` | 387 |
| `ReferenceDistance` | `DistanceAttenuation` | `double ReferenceDistance` | `YamaEngine/Audio/AudioSpatialReal.cs` | 222 |
| `ReflectionCount` | `AdvancedAudioInstance` | `int ReflectionCount` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2764 |
| `Reflections` | `AdvancedAudioEngine` | `AudioReflectionSimulator Reflections` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1550 |
| `ReflectionsDelay` | `AudioReverbPreset` | `float ReflectionsDelay` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 321 |
| `ReflectionsGain` | `AudioReverbPreset` | `float ReflectionsGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 315 |
| `RegionCount` | `FrameInfo` | `readonly int[] RegionCount = new int[3]` | `YamaEngine/Audio/Mp3Decoder.cs` | 543 |
| `Register` | `AudioSyncCallbackManager` | `void Register(SyncCallbackType type, Action<double, string> callback, string? filter = null, bool once = false)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 519 |
| `Register` | `SoundClassTree` | `SoundClass Register(string name, string? parent)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 501 |
| `RegisterBank` | `AudioBankManager` | `void RegisterBank(AudioBank bank)` | `YamaEngine/Audio/AudioBankSystem.cs` | 442 |
| `RegisterBuffer` | `AudioEngine` | `void RegisterBuffer(string name, AudioBuffer buffer)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 906 |
| `RegisterBus` | `WwiseAudioSystem` | `WwiseBus RegisterBus(uint busID, string busName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 560 |
| `RegisterClip` | `AdvancedAudioEngine` | `AudioClip RegisterClip(string name, string path, float duration, AudioType type = AudioType.SFX)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1831 |
| `RegisterClip` | `AudioSystem` | `AudioClip RegisterClip(string name, string path, float duration, AudioType type = AudioType.SFX)` | `YamaEngine/Audio/AudioSystem.cs` | 143 |
| `RegisterDevice` | `AudioEngine` | `void RegisterDevice(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 781 |
| `RegisterEvent` | `AudioEventManager` | `void RegisterEvent(AudioEvent audioEvent)` | `YamaEngine/Audio/AudioEventSystem.cs` | 778 |
| `RegisterEvent` | `WwiseAudioSystem` | `WwiseEvent RegisterEvent(uint eventID, string eventName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 515 |
| `RegisterInstance` | `SoundConcurrencyManager` | `void RegisterInstance(AudioInstance inst, SoundConcurrency concurrency,` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 790 |
| `RegisterRTPC` | `WwiseAudioSystem` | `WwiseRTPC RegisterRTPC(uint rtpcID, string rtpcName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 530 |
| `RegisterSettings` | `SoundConcurrencyManager` | `void RegisterSettings(SoundConcurrency concurrency)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 782 |
| `RegisterState` | `WwiseAudioSystem` | `WwiseState RegisterState(uint groupID, string groupName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 552 |
| `RegisterStreamingClip` | `StreamingAudioManager` | `void RegisterStreamingClip(string name, string filePath, float duration, int channels = 2)` | `YamaEngine/Audio/AudioMixer.cs` | 98 |
| `RegisterSwitch` | `AudioEventManager` | `void RegisterSwitch(AudioSwitch audioSwitch)` | `YamaEngine/Audio/AudioEventSystem.cs` | 784 |
| `RegisterSwitch` | `WwiseAudioSystem` | `WwiseSwitch RegisterSwitch(uint groupID, string groupName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 545 |
| `RegisterTime` | `InstanceSpatialState` | `DateTime RegisterTime` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 879 |
| `Release` | `AudioBankReference` | `void Release()` | `YamaEngine/Audio/AudioBankSystem.cs` | 399 |
| `Release` | `AudioBufferPool` | `void Release(float[] buffer)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 559 |
| `Release` | `CompressorEffect` | `float Release = 0.1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 459 |
| `Release` | `SynthPatch` | `double Release` | `YamaEngine/Audio/AudioSynthReal.cs` | 837 |
| `ReleaseBank` | `AudioBankManager` | `void ReleaseBank(string bankName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 556 |
| `ReleaseGain` | `TransientDesigner` | `double ReleaseGain` | `YamaEngine/Audio/AudioDSPReal.cs` | 1652 |
| `ReleaseTime` | `ADSR_Envelope` | `double ReleaseTime` | `YamaEngine/Audio/AudioSynthReal.cs` | 281 |
| `ReleaseTime` | `AudioCompressor` | `float ReleaseTime` | `YamaEngine/Audio/AudioEffectSystem.cs` | 329 |
| `ReleaseTime` | `AudioDucker` | `float ReleaseTime` | `YamaEngine/Audio/AudioMixerSystem.cs` | 473 |
| `ReleaseTime` | `AudioLimiter` | `float ReleaseTime` | `YamaEngine/Audio/AudioEffectSystem.cs` | 418 |
| `ReleaseTime` | `Compressor` | `double ReleaseTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1238 |
| `ReleaseTime` | `Expander` | `double ReleaseTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1386 |
| `ReleaseTime` | `LimitMode` | `double ReleaseTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1465 |
| `ReleaseTime` | `NoiseGate` | `double ReleaseTime` | `YamaEngine/Audio/AudioDSPReal.cs` | 1562 |
| `Remap` | `ChannelMapper` | `static void Remap(float[][] input, int inputChannels,` | `YamaEngine/Audio/AudioSpatialReal.cs` | 979 |
| `RemoveAuxSend` | `AdvancedAudioBus` | `bool RemoveAuxSend(Guid targetBusId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 792 |
| `RemoveBus` | `AudioBusGraph` | `bool RemoveBus(Guid busId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 859 |
| `RemoveBus` | `AudioMixerReal` | `void RemoveBus(string name)` | `YamaEngine/Audio/AudioMixerReal.cs` | 640 |
| `RemoveChannel` | `AudioMixerReal` | `void RemoveChannel(string name)` | `YamaEngine/Audio/AudioMixerReal.cs` | 635 |
| `RemoveEffect` | `AudioBus` | `bool RemoveEffect(AudioBusEffectSlot slot)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 158 |
| `RemoveEffect` | `AudioEffectChain` | `bool RemoveEffect(AudioEffect effect)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1054 |
| `RemoveNode` | `DSPChain` | `bool RemoveNode(DSPNode node)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 663 |
| `RemoveStreamingSource` | `AdvancedAudioEngine` | `void RemoveStreamingSource(Guid id)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2264 |
| `RemoveZone` | `AudioReverbZoneManager` | `bool RemoveZone(AudioReverbZone zone)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 753 |
| `Rent` | `AudioBufferPool` | `float[] Rent(int minSize)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 577 |
| `RequestBank` | `AudioBankManager` | `AudioBankReference? RequestBank(string bankName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 542 |
| `Resample` | `AudioDSP` | `static float[] Resample(float[] buf, int originalRate, int targetRate)` | `YamaEngine/Audio/AudioDSP.cs` | 153 |
| `Resample` | `AudioStreamResampler` | `float[] Resample(float[] input, int channels = 1)` | `YamaEngine/Audio/AudioDecoderReal.cs` | 625 |
| `ResampleBlock` | `AudioStreamResampler` | `int ResampleBlock(float[] input, int inputFrames, float[] output, int channels)` | `YamaEngine/Audio/AudioDecoderReal.cs` | 777 |
| `Reset` | `ADSR_Envelope` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 421 |
| `Reset` | `AirAbsorption` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 440 |
| `Reset` | `AlgorithmicReverb` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 847 |
| `Reset` | `AllpassFilter` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 640 |
| `Reset` | `AudioBeatTracker` | `void Reset()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 174 |
| `Reset` | `AudioBus` | `void Reset()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 195 |
| `Reset` | `AudioBusGraph` | `void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 973 |
| `Reset` | `AudioChorus` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 741 |
| `Reset` | `AudioCompressor` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 391 |
| `Reset` | `AudioCue` | `void Reset()` | `YamaEngine/Audio/AudioEventSystem.cs` | 407 |
| `Reset` | `AudioDelay` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 668 |
| `Reset` | `AudioDistortion` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 943 |
| `Reset` | `AudioDucker` | `void Reset()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 542 |
| `Reset` | `AudioEQ` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 306 |
| `Reset` | `AudioEffect` | `virtual void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 42 |
| `Reset` | `AudioEffectChain` | `void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1116 |
| `Reset` | `AudioFilter` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 208 |
| `Reset` | `AudioFlanger` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 803 |
| `Reset` | `AudioLimiter` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 453 |
| `Reset` | `AudioMixerBus` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 396 |
| `Reset` | `AudioMixerReal` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 784 |
| `Reset` | `AudioOcclusion` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 505 |
| `Reset` | `AudioPhaser` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 867 |
| `Reset` | `AudioPitchShifter` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 998 |
| `Reset` | `AudioReverb` | `override void Reset()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 587 |
| `Reset` | `AudioStreamResampler` | `void Reset()` | `YamaEngine/Audio/AudioDecoderReal.cs` | 807 |
| `Reset` | `AudioSyncMarker` | `void Reset()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 99 |
| `Reset` | `AudioTimeline` | `void Reset()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 460 |
| `Reset` | `BandAnalyzer` | `void Reset()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 354 |
| `Reset` | `BeatDetector` | `void Reset()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 490 |
| `Reset` | `BiquadEffectAdapter` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 838 |
| `Reset` | `BiquadFilter` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 452 |
| `Reset` | `ChorusEffect` | `override void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 633 |
| `Reset` | `CombFilter` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 699 |
| `Reset` | `Compressor` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 1358 |
| `Reset` | `CompressorEffect` | `override void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 503 |
| `Reset` | `CompressorEffectAdapter` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 881 |
| `Reset` | `ConvolutionReverb` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 668 |
| `Reset` | `DSPChain` | `void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 679 |
| `Reset` | `DSPNode` | `virtual void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 203 |
| `Reset` | `DelayEffect` | `override void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 559 |
| `Reset` | `DopplerEffectReal` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 372 |
| `Reset` | `EQFilterType` | `override void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 441 |
| `Reset` | `Expander` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 1443 |
| `Reset` | `FadeCurve` | `void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1412 |
| `Reset` | `FilterMode` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 687 |
| `Reset` | `FrameInfo` | `void Reset()` | `YamaEngine/Audio/Mp3Decoder.cs` | 342 |
| `Reset` | `GranularSynth` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 1338 |
| `Reset` | `HRTFConvolver` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 199 |
| `Reset` | `HRTFData` | `void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 159 |
| `Reset` | `LFO` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 556 |
| `Reset` | `LevelMeter` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 247 |
| `Reset` | `LimitMode` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 1537 |
| `Reset` | `LinkwitzRileyFilter` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 591 |
| `Reset` | `LoudnessAnalyzer` | `void Reset()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 978 |
| `Reset` | `LoudnessAnalyzer` | `void Reset()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1007 |
| `Reset` | `MovingAverageFilter` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 741 |
| `Reset` | `NoiseGate` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 1626 |
| `Reset` | `OnePoleType` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 524 |
| `Reset` | `OnsetDetector` | `void Reset()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 589 |
| `Reset` | `Oscillator` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 223 |
| `Reset` | `PanLaw` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 550 |
| `Reset` | `PitchDetector` | `void Reset()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 752 |
| `Reset` | `ReverbEffect` | `override void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 310 |
| `Reset` | `ReverbEffectAdapter` | `void Reset()` | `YamaEngine/Audio/AudioMixerReal.cs` | 942 |
| `Reset` | `SpatialAudioProcessor` | `void Reset()` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1146 |
| `Reset` | `StreamingAudioSource` | `void Reset()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1345 |
| `Reset` | `SynthVoice` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 812 |
| `Reset` | `Synthesizer` | `void Reset()` | `YamaEngine/Audio/AudioSynthReal.cs` | 1087 |
| `Reset` | `TransientDesigner` | `void Reset()` | `YamaEngine/Audio/AudioDSPReal.cs` | 1718 |
| `Reset` | `VUMeter` | `void Reset()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 607 |
| `Reset` | `VorbisInfo` | `void Reset()` | `YamaEngine/Audio/VorbisDecoder.cs` | 113 |
| `ResetAdjusters` | `SoundClassTree` | `void ResetAdjusters()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 586 |
| `ResetVolume` | `WwiseBus` | `bool ResetVolume()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 316 |
| `Residuesubmap` | `VorbisCodebook` | `int[] Floorsubmap, Residuesubmap` | `YamaEngine/Audio/VorbisDecoder.cs` | 1361 |
| `Resolution` | `SoundConcurrency` | `ConcurrencyResolution Resolution = ConcurrencyResolution.StopOldest` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 756 |
| `Resonance` | `FilterMode` | `double Resonance` | `YamaEngine/Audio/AudioSynthReal.cs` | 592 |
| `Resonance` | `SynthPatch` | `double Resonance` | `YamaEngine/Audio/AudioSynthReal.cs` | 839 |
| `Resume` | `AdvancedAudioEngine` | `void Resume(Guid instanceId)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2031 |
| `Resume` | `AudioEventInstance` | `void Resume()` | `YamaEngine/Audio/AudioEventSystem.cs` | 658 |
| `Resume` | `AudioSourceInstance` | `void Resume()` | `YamaEngine/Audio/AudioMixer.cs` | 48 |
| `Resume` | `AudioSystem` | `void Resume(Guid instanceId)` | `YamaEngine/Audio/AudioSystem.cs` | 247 |
| `Resume` | `AudioVoice` | `void Resume()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 171 |
| `ResumeAll` | `AdvancedAudioEngine` | `void ResumeAll()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2082 |
| `ResumeAll` | `AudioEngine` | `void ResumeAll()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 880 |
| `ResumeAll` | `AudioSystem` | `void ResumeAll(AudioBus? bus = null)` | `YamaEngine/Audio/AudioSystem.cs` | 270 |
| `ResumeAll` | `FMODAudioSystem` | `void ResumeAll()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 567 |
| `ResumeAllByClass` | `AdvancedAudioEngine` | `void ResumeAllByClass(string soundClassName)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2090 |
| `ResumeInstance` | `FMODAudioSystem` | `void ResumeInstance(Guid instanceId)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 466 |
| `Return` | `AudioBufferPool` | `void Return(float[] buffer)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 590 |
| `ReturnAmount` | `AudioEffectChain` | `float ReturnAmount` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1032 |
| `ReturnLevel` | `AudioSendReturn` | `double ReturnLevel` | `YamaEngine/Audio/AudioMixerReal.cs` | 53 |
| `Reverb` | `SpatialAudioProcessor` | `AlgorithmicReverb Reverb` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1012 |
| `ReverbAlgorithm` | `AudioReverb` | `ReverbType ReverbAlgorithm` | `YamaEngine/Audio/AudioEffectSystem.cs` | 472 |
| `ReverbEffect` | `ReverbEffect` | `ReverbEffect()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 236 |
| `ReverbEffectAdapter` | `ReverbEffectAdapter` | `ReverbEffectAdapter(double roomSize, double damping, double wet, double dry,` | `YamaEngine/Audio/AudioMixerReal.cs` | 898 |
| `ReverbGainDb` | `AudioReverb` | `float ReverbGainDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 496 |
| `ReverbPreset` | `AudioReverbZone` | `AudioReverbPreset ReverbPreset` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 416 |
| `ReverbSend` | `AudioDelay` | `float ReverbSend` | `YamaEngine/Audio/AudioEffectSystem.cs` | 609 |
| `ReverbSend` | `SoundAttenuationSettings` | `float ReverbSend = 0f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 263 |
| `ReverbSend` | `SpatializationResult` | `float ReverbSend` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 620 |
| `Reverse` | `IREditor` | `static ImpulseResponse Reverse(ImpulseResponse ir)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 466 |
| `Reverse` | `ImpulseResponse` | `void Reverse()` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 124 |
| `RiceDecode` | `FlacInfo` | `static int RiceDecode(byte[] data, ref int bitOffset, int k)` | `YamaEngine/Audio/FlacDecoder.cs` | 267 |
| `Right` | `AudioListener` | `Vector3 Right` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 150 |
| `RightGain` | `SpatializationResult` | `float RightGain` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 634 |
| `RightIR` | `HRTFData` | `float[,,] RightIR` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 67 |
| `RightLevel` | `AudioBus` | `float RightLevel` | `YamaEngine/Audio/AudioMixerSystem.cs` | 109 |
| `RingBuffer` | `RingBuffer` | `RingBuffer(int capacity)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 88 |
| `Rms` | `VUMeter` | `float Rms` | `YamaEngine/Audio/AudioMixerSystem.cs` | 572 |
| `RmsDb` | `VUMeter` | `float RmsDb` | `YamaEngine/Audio/AudioMixerSystem.cs` | 575 |
| `RmsLevel` | `LevelMeter` | `double RmsLevel` | `YamaEngine/Audio/AudioMixerReal.cs` | 103 |
| `RmsLevelDb` | `AudioBus` | `float RmsLevelDb` | `YamaEngine/Audio/AudioMixerSystem.cs` | 112 |
| `RmsLevelDb` | `LevelMeter` | `double RmsLevelDb` | `YamaEngine/Audio/AudioMixerReal.cs` | 104 |
| `RolloffFactor` | `AdvancedAudioInstance` | `float RolloffFactor = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2753 |
| `RolloffFactor` | `Audio3DSettings` | `float RolloffFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 73 |
| `RolloffFactor` | `AudioInstance` | `float RolloffFactor = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 62 |
| `RolloffFactor` | `DistanceAttenuation` | `double RolloffFactor` | `YamaEngine/Audio/AudioSpatialReal.cs` | 224 |
| `RoomRolloff` | `AudioReverbPreset` | `float RoomRolloff` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 336 |
| `RoomSize` | `AlgorithmicReverb` | `double RoomSize` | `YamaEngine/Audio/AudioSpatialReal.cs` | 707 |
| `RoomSize` | `AudioReverb` | `float RoomSize` | `YamaEngine/Audio/AudioEffectSystem.cs` | 487 |
| `RoomSize` | `AudioReverbPreset` | `float RoomSize` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 291 |
| `RoomSize` | `ReverbEffect` | `float RoomSize = 0.5f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 216 |
| `Root` | `SoundCue` | `SoundCueNode? Root` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1307 |
| `RootBus` | `AudioMixer` | `MasterBus RootBus` | `YamaEngine/Audio/AudioMixerSystem.cs` | 625 |
| `RootName` | `SoundClassTree` | `const string RootName = "Master"` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 489 |
| `Rotation` | `AudioListener` | `Quaternion Rotation` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 138 |
| `SFX` | `AudioBus` | `static AudioBus SFX` | `YamaEngine/Audio/AudioMixerSystem.cs` | 66 |
| `SFXBus` | `AdvancedAudioEngine` | `AdvancedAudioBus? SFXBus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1589 |
| `SFXClass` | `SoundClassManager` | `SoundClassEntry SFXClass` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1071 |
| `SMPTETimeCode` | `SMPTETimeCode` | `SMPTETimeCode(int hours, int minutes, int seconds, int frames)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 663 |
| `SamplePosition` | `AudioSyncMarker` | `long SamplePosition` | `YamaEngine/Audio/AudioSyncSystem.cs` | 68 |
| `SampleRate` | `AdvancedAudioEngine` | `int SampleRate = 48000` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1522 |
| `SampleRate` | `AdvancedAudioMixer` | `int SampleRate = 48000` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1142 |
| `SampleRate` | `AudioBuffer` | `int SampleRate` | `YamaEngine/Audio/AudioDSPReal.cs` | 94 |
| `SampleRate` | `AudioClip` | `int SampleRate` | `YamaEngine/Audio/AudioSystem.cs` | 31 |
| `SampleRate` | `AudioClipData` | `string Name, FilePath; public float Duration, SampleRate` | `YamaEngine/Audio/AudioMixer.cs` | 12 |
| `SampleRate` | `AudioDevice` | `int SampleRate` | `YamaEngine/Audio/AudioCoreSystem.cs` | 56 |
| `SampleRate` | `AudioFormatDescriptor` | `int SampleRate` | `YamaEngine/Audio/AudioDSPReal.cs` | 36 |
| `SampleRate` | `AudioMixerReal` | `double SampleRate` | `YamaEngine/Audio/AudioMixerReal.cs` | 581 |
| `SampleRate` | `AudioSampleClip` | `int SampleRate = 48000` | `YamaEngine/Audio/AudioSource.cs` | 93 |
| `SampleRate` | `AudioStream` | `int SampleRate` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 155 |
| `SampleRate` | `BeatDetector` | `int SampleRate` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 392 |
| `SampleRate` | `DSPNode` | `int SampleRate = 48000` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 183 |
| `SampleRate` | `FlacInfo` | `int SampleRate` | `YamaEngine/Audio/FlacDecoder.cs` | 39 |
| `SampleRate` | `FrameInfo` | `int SampleRate` | `YamaEngine/Audio/Mp3Decoder.cs` | 74 |
| `SampleRate` | `HRTFData` | `int SampleRate = 48000` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 69 |
| `SampleRate` | `ImpulseResponse` | `int SampleRate` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 64 |
| `SampleRate` | `LoudnessAnalyzer` | `int SampleRate` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 790 |
| `SampleRate` | `Mp3Info` | `int SampleRate` | `YamaEngine/Audio/Mp3Decoder.cs` | 51 |
| `SampleRate` | `Oscillator` | `double SampleRate` | `YamaEngine/Audio/AudioSynthReal.cs` | 79 |
| `SampleRate` | `SoftwareAudioBackend` | `int SampleRate` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 34 |
| `SampleRate` | `SpectrumAnalyzer` | `double SampleRate` | `YamaEngine/Audio/AudioDSPReal.cs` | 1013 |
| `SampleRate` | `StreamingAudioSource` | `int SampleRate = 48000` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1290 |
| `SampleRate` | `VoiceChatManager` | `int SampleRate` | `YamaEngine/Audio/AudioMixer.cs` | 128 |
| `SampleRate` | `VorbisInfo` | `int SampleRate` | `YamaEngine/Audio/VorbisDecoder.cs` | 37 |
| `SampleRate` | `WasapiAudioOutput` | `int SampleRate` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 110 |
| `SampleRate` | `WavInfo` | `int SampleRate` | `YamaEngine/Audio/AudioDecoderReal.cs` | 35 |
| `Samples` | `AudioClipData` | `int Channels; public float[]? Samples` | `YamaEngine/Audio/AudioMixer.cs` | 13 |
| `Samples` | `AudioSampleClip` | `float[] Samples = Array.Empty<float>()` | `YamaEngine/Audio/AudioSource.cs` | 92 |
| `Samples` | `Grain` | `float[] Samples` | `YamaEngine/Audio/AudioSynthReal.cs` | 1103 |
| `SamplesPerFrame` | `Mp3Info` | `int SamplesPerFrame` | `YamaEngine/Audio/Mp3Decoder.cs` | 55 |
| `SaveSnapshot` | `AudioMixer` | `MixerSnapshot SaveSnapshot(string name)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 683 |
| `ScalefacCompress` | `FrameInfo` | `int Part23Length, BigValues, ScalefacCompress` | `YamaEngine/Audio/Mp3Decoder.cs` | 540 |
| `ScalingFactor` | `WwiseAudioListener` | `float ScalingFactor` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 401 |
| `ScalingFactor` | `WwiseAudioSource` | `float ScalingFactor` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 339 |
| `Scf` | `FrameInfo` | `readonly float[] Scf = new float[3 * 64]` | `YamaEngine/Audio/Mp3Decoder.cs` | 1480 |
| `Scfcod` | `FrameInfo` | `readonly byte[] Scfcod = new byte[64]` | `YamaEngine/Audio/Mp3Decoder.cs` | 1483 |
| `Scfsi` | `FrameInfo` | `int Preflag, ScalefacScale, Count1Table, Scfsi` | `YamaEngine/Audio/Mp3Decoder.cs` | 545 |
| `SecondStages` | `VorbisCodebook` | `int[] SecondStages` | `YamaEngine/Audio/VorbisDecoder.cs` | 1140 |
| `Seconds` | `SMPTETimeCode` | `readonly int Seconds` | `YamaEngine/Audio/AudioSyncSystem.cs` | 659 |
| `Seek` | `AudioStream` | `abstract bool Seek(float positionSeconds)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 177 |
| `Seek` | `FileStreamAudio` | `override bool Seek(float positionSeconds)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 293 |
| `Seek` | `MemoryStreamAudio` | `override bool Seek(float positionSeconds)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 462 |
| `Seek` | `NetworkStreamAudio` | `override bool Seek(float positionSeconds)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 382 |
| `SelectNextSound` | `AudioCue` | `string SelectNextSound(Random? random = null)` | `YamaEngine/Audio/AudioEventSystem.cs` | 329 |
| `SendAmount` | `AudioEffectChain` | `float SendAmount` | `YamaEngine/Audio/AudioEffectSystem.cs` | 1029 |
| `SendLevel` | `AudioSendReturn` | `double SendLevel` | `YamaEngine/Audio/AudioMixerReal.cs` | 52 |
| `Sends` | `AudioBus` | `List<AudioSend> Sends` | `YamaEngine/Audio/AudioMixerSystem.cs` | 174 |
| `Sends` | `AudioMixerChannel` | `List<AudioSendReturn> Sends` | `YamaEngine/Audio/AudioMixerReal.cs` | 424 |
| `Sensitivity` | `BeatDetector` | `float Sensitivity = 1.5f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 377 |
| `SequenceIndex` | `AudioCue` | `int SequenceIndex` | `YamaEngine/Audio/AudioEventSystem.cs` | 316 |
| `Serial` | `VorbisInfo` | `int Serial` | `YamaEngine/Audio/VorbisDecoder.cs` | 127 |
| `Set` | `WwiseState` | `bool Set(uint stateID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 283 |
| `Set` | `WwiseState` | `bool Set(string stateName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 288 |
| `Set` | `WwiseSwitch` | `bool Set(uint switchStateID, ulong gameObjectID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 261 |
| `Set` | `WwiseSwitch` | `bool Set(string switchStateName, ulong gameObjectID)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 266 |
| `SetBPM` | `AudioBeatTracker` | `void SetBPM(float bpm)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 164 |
| `SetBusMute` | `FMODAudioSystem` | `void SetBusMute(string busPath, bool muted)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 520 |
| `SetBusMuted` | `AdvancedAudioEngine` | `void SetBusMuted(AdvancedAudioBus bus, bool muted)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2203 |
| `SetBusMuted` | `AudioSystem` | `void SetBusMuted(AudioBus bus, bool muted)` | `YamaEngine/Audio/AudioSystem.cs` | 286 |
| `SetBusSolo` | `AdvancedAudioEngine` | `void SetBusSolo(AdvancedAudioBus bus, bool solo)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2204 |
| `SetBusVolume` | `AdvancedAudioEngine` | `void SetBusVolume(AdvancedAudioBus bus, float volume)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2200 |
| `SetBusVolume` | `AudioSystem` | `void SetBusVolume(AudioBus bus, float volume)` | `YamaEngine/Audio/AudioSystem.cs` | 277 |
| `SetBusVolume` | `FMODAudioSystem` | `void SetBusVolume(string busPath, float volume)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 515 |
| `SetBusVolume` | `WwiseAudioSystem` | `bool SetBusVolume(string busName, float volume)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 567 |
| `SetChannel` | `AudioBuffer` | `void SetChannel(int channel, float[] data)` | `YamaEngine/Audio/AudioDSPReal.cs` | 116 |
| `SetCrossover` | `LinkwitzRileyFilter` | `void SetCrossover(double frequency, int order = 4)` | `YamaEngine/Audio/AudioDSPReal.cs` | 555 |
| `SetDistance` | `AirAbsorption` | `void SetDistance(double distance)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 410 |
| `SetEventParameter` | `FMODAudioSystem` | `void SetEventParameter(FMODAudioInstance instance, string paramName, float value)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 434 |
| `SetGlobalParameter` | `AudioEventManager` | `void SetGlobalParameter(string name, float value)` | `YamaEngine/Audio/AudioEventSystem.cs` | 790 |
| `SetHRTF` | `HRTFConvolver` | `void SetHRTF(HRTFData hrtf)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 60 |
| `SetHighPass` | `LoudnessAnalyzer` | `void SetHighPass(float freq, float sampleRate, float q)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1025 |
| `SetHighShelf` | `LoudnessAnalyzer` | `void SetHighShelf(float freq, float sampleRate, float gainDb, float q)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1010 |
| `SetInstancePitch` | `AdvancedAudioEngine` | `void SetInstancePitch(Guid instanceId, float pitch)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2126 |
| `SetInstancePitch` | `FMODAudioSystem` | `void SetInstancePitch(Guid instanceId, float pitch)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 487 |
| `SetInstanceVolume` | `AdvancedAudioEngine` | `void SetInstanceVolume(Guid instanceId, float volume)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2119 |
| `SetInstanceVolume` | `FMODAudioSystem` | `void SetInstanceVolume(Guid instanceId, float volume)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 475 |
| `SetLabel` | `AudioSwitch` | `void SetLabel(string label)` | `YamaEngine/Audio/AudioEventSystem.cs` | 259 |
| `SetListener` | `AdvancedAudioEngine` | `void SetListener(Vector3 position, Quaternion rotation)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2270 |
| `SetListener` | `Audio3DSpatializer` | `void SetListener(Vector3 pos, Vector3 fwd, Vector3 up)` | `YamaEngine/Audio/AudioMixer.cs` | 61 |
| `SetListener` | `FMODAudioSystem` | `void SetListener(Vector3 position, Vector3 forward, Vector3 up, Vector3 velocity)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 500 |
| `SetListenerPosition` | `AudioSystem` | `void SetListenerPosition(Vector3 position, Quaternion? rotation = null)` | `YamaEngine/Audio/AudioSystem.cs` | 296 |
| `SetListenerPosition` | `SpatialAudioProcessor` | `void SetListenerPosition(double x, double y, double z)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1053 |
| `SetListenerVelocity` | `AdvancedAudioEngine` | `void SetListenerVelocity(Vector3 velocity)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2276 |
| `SetListenerVelocity` | `SpatialAudioProcessor` | `void SetListenerVelocity(double vx, double vy, double vz)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1058 |
| `SetMasterVolume` | `AdvancedAudioEngine` | `void SetMasterVolume(float volume)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2194 |
| `SetMasterVolume` | `AudioSystem` | `void SetMasterVolume(float volume)` | `YamaEngine/Audio/AudioSystem.cs` | 141 |
| `SetMuted` | `SoundClassTree` | `void SetMuted(string name, bool muted)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 569 |
| `SetOcclusion` | `AudioOcclusion` | `void SetOcclusion(double factor)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 477 |
| `SetOcclusionRaycastCallback` | `AdvancedAudioEngine` | `void SetOcclusionRaycastCallback(Func<Vector3, Vector3, int> callback)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1822 |
| `SetOrientation` | `AudioListener` | `void SetOrientation(Vector3 forward, Vector3 up)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 164 |
| `SetParameter` | `AudioCompressor` | `override void SetParameter(string name, float value)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 393 |
| `SetParameter` | `AudioEffect` | `virtual void SetParameter(string name, float value)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 45 |
| `SetParameter` | `AudioEventInstance` | `void SetParameter(string name, float value)` | `YamaEngine/Audio/AudioEventSystem.cs` | 670 |
| `SetParameter` | `AudioFilter` | `override void SetParameter(string name, float value)` | `YamaEngine/Audio/AudioEffectSystem.cs` | 214 |
| `SetParameters` | `BiquadFilter` | `void SetParameters(BiquadType type, double frequency, double q, double gainDb = 0.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 299 |
| `SetParameters` | `OnePoleType` | `void SetParameters(double cutoff, OnePoleType type)` | `YamaEngine/Audio/AudioDSPReal.cs` | 483 |
| `SetPhase` | `Oscillator` | `void SetPhase(double phase)` | `YamaEngine/Audio/AudioSynthReal.cs` | 236 |
| `SetPitchAdjuster` | `SoundClassTree` | `void SetPitchAdjuster(string name, float adjuster)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 563 |
| `SetPlaybackPosition` | `GranularSynth` | `void SetPlaybackPosition(double position)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1332 |
| `SetPosition` | `AudioBeatTracker` | `void SetPosition(double timeSeconds)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 185 |
| `SetPreDelay` | `AlgorithmicReverb` | `void SetPreDelay(double seconds)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 764 |
| `SetRTPC` | `WwiseAudioSource` | `void SetRTPC(WwiseRTPC rtpc, float value, int transitionMs = 0)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 374 |
| `SetRTPC` | `WwiseAudioSystem` | `bool SetRTPC(uint rtpcID, float value, ulong gameObjectID = ulong.MaxValue)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 537 |
| `SetSample` | `AudioBuffer` | `void SetSample(int channel, int frame, float value)` | `YamaEngine/Audio/AudioDSPReal.cs` | 128 |
| `SetSampleRate` | `ADSR_Envelope` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioSynthReal.cs` | 304 |
| `SetSampleRate` | `AudioBusGraph` | `void SetSampleRate(int sampleRate)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 966 |
| `SetSampleRate` | `AudioMixerReal` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioMixerReal.cs` | 792 |
| `SetSampleRate` | `BiquadFilter` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 293 |
| `SetSampleRate` | `Compressor` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1262 |
| `SetSampleRate` | `DSPChain` | `void SetSampleRate(int sampleRate)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 672 |
| `SetSampleRate` | `DSPNode` | `virtual void SetSampleRate(int sampleRate)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 186 |
| `SetSampleRate` | `FilterMode` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioSynthReal.cs` | 611 |
| `SetSampleRate` | `LFO` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioSynthReal.cs` | 486 |
| `SetSampleRate` | `LevelMeter` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioMixerReal.cs` | 134 |
| `SetSampleRate` | `LinkwitzRileyFilter` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioDSPReal.cs` | 584 |
| `SetSampleRate` | `Oscillator` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioSynthReal.cs` | 117 |
| `SetSampleRate` | `ReverbEffect` | `override void SetSampleRate(int sampleRate)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 255 |
| `SetSampleRate` | `SynthVoice` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioSynthReal.cs` | 729 |
| `SetSampleRate` | `Synthesizer` | `void SetSampleRate(double sampleRate)` | `YamaEngine/Audio/AudioSynthReal.cs` | 1080 |
| `SetSolo` | `SoundClassTree` | `void SetSolo(string name, bool solo)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 574 |
| `SetSoundClassMuted` | `AdvancedAudioEngine` | `void SetSoundClassMuted(string soundClassName, bool muted)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2231 |
| `SetSoundClassPaused` | `AdvancedAudioEngine` | `void SetSoundClassPaused(string soundClassName, bool paused)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2237 |
| `SetSoundClassVolume` | `AdvancedAudioEngine` | `void SetSoundClassVolume(string soundClassName, float volume)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2224 |
| `SetSourcePosition` | `SpatialAudioProcessor` | `void SetSourcePosition(double x, double y, double z)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1043 |
| `SetSourceVelocity` | `SpatialAudioProcessor` | `void SetSourceVelocity(double vx, double vy, double vz)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1048 |
| `SetSwitch` | `AudioEventInstance` | `void SetSwitch(string switchName, string label)` | `YamaEngine/Audio/AudioEventSystem.cs` | 687 |
| `SetSwitch` | `WwiseAudioSource` | `void SetSwitch(WwiseSwitch sw, string stateName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 373 |
| `SetValue` | `AudioSwitch` | `void SetValue(int value)` | `YamaEngine/Audio/AudioEventSystem.cs` | 251 |
| `SetValue` | `WwiseRTPC` | `bool SetValue(float value, ulong gameObjectID = ulong.MaxValue, int transitionMs = 0)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 231 |
| `SetVirtualized` | `AudioVoice` | `void SetVirtualized(bool virtualized)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 188 |
| `SetVolume` | `SoundClassTree` | `void SetVolume(string name, float volume)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 551 |
| `SetVolume` | `WwiseBus` | `bool SetVolume(float volume)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 307 |
| `SetVolumeAdjuster` | `SoundClassTree` | `void SetVolumeAdjuster(string name, float adjuster)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 557 |
| `Settings` | `AudioSpatializer` | `Audio3DSettings Settings` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 657 |
| `Settings` | `InstanceSpatialState` | `SoundAttenuationSettings Settings` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 876 |
| `Settings` | `SoundAttenuationComponent` | `SoundAttenuationSettings Settings` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 442 |
| `SfbTab` | `FrameInfo` | `byte[] SfbTab` | `YamaEngine/Audio/Mp3Decoder.cs` | 538 |
| `SfbTabOffset` | `FrameInfo` | `int SfbTabOffset` | `YamaEngine/Audio/Mp3Decoder.cs` | 539 |
| `Shape` | `AudioReverbZone` | `ReverbZoneShape Shape` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 407 |
| `ShortTermLoudness` | `AudioAnalysisSnapshot` | `float ShortTermLoudness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1253 |
| `ShortTermLoudness` | `LoudnessAnalyzer` | `float ShortTermLoudness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 781 |
| `ShouldUpdateThisFrame` | `AudioOcclusionSystem` | `bool ShouldUpdateThisFrame()` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 274 |
| `ShowBandMarkers` | `AudioAnalysisDebugger` | `bool ShowBandMarkers = true` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1640 |
| `Shutdown` | `AdvancedAudioEngine` | `void Shutdown()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2692 |
| `Shutdown` | `AudioEngine` | `void Shutdown()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 736 |
| `Shutdown` | `CoreAudioBackend` | `void Shutdown()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 374 |
| `Shutdown` | `DummyAudioBackend` | `void Shutdown()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1462 |
| `Shutdown` | `MiniaudioBackend` | `void Shutdown()` | `YamaEngine/Audio/MiniaudioBackend.cs` | 100 |
| `Shutdown` | `OpenALBackend` | `void Shutdown()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 272 |
| `Shutdown` | `OpenALSoftBackend` | `void Shutdown()` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 144 |
| `Shutdown` | `SoftwareAudioBackend` | `void Shutdown()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 133 |
| `Shutdown` | `WwiseAudioSystem` | `void Shutdown()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 461 |
| `Shutdown` | `XAudio2Backend` | `void Shutdown()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 288 |
| `SidechainInput` | `AudioCompressor` | `float[]? SidechainInput` | `YamaEngine/Audio/AudioEffectSystem.cs` | 338 |
| `Size` | `AudioReverbZone` | `Vector3 Size` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 413 |
| `Size` | `ReflectionSurface` | `float Size` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1237 |
| `SmallRoom` | `AudioReverbPreset` | `static AudioReverbPreset SmallRoom` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 344 |
| `SoftClamp` | `AdvancedAudioMixer` | `void SoftClamp(float[] buffer)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1187 |
| `Solo` | `AdvancedAudioBus` | `bool Solo` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 712 |
| `Solo` | `AudioBus` | `bool Solo` | `YamaEngine/Audio/AudioMixerSystem.cs` | 177 |
| `Solo` | `AudioBusState` | `bool Solo` | `YamaEngine/Audio/AudioSystem.cs` | 78 |
| `Solo` | `AudioMixerBus` | `bool Solo` | `YamaEngine/Audio/AudioMixerReal.cs` | 300 |
| `Solo` | `AudioMixerChannel` | `bool Solo` | `YamaEngine/Audio/AudioMixerReal.cs` | 420 |
| `Solo` | `SoundClass` | `bool Solo` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 474 |
| `Soloed` | `AudioBus` | `bool Soloed` | `YamaEngine/Audio/AudioMixerSystem.cs` | 87 |
| `SongPosition` | `MIDISync` | `int SongPosition` | `YamaEngine/Audio/AudioSyncSystem.cs` | 579 |
| `SoundAttenuationComponent` | `SoundAttenuationComponent` | `SoundAttenuationComponent(SoundAttenuationSettings? settings = null,` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 447 |
| `SoundAttenuationSystem` | `SoundAttenuationSystem` | `SoundAttenuationSystem(AudioSystem audio)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1385 |
| `SoundClass` | `SoundClass` | `SoundClass(string name)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 479 |
| `SoundClassManager` | `SoundClassManager` | `SoundClassManager()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1077 |
| `SoundClassName` | `AdvancedAudioInstance` | `string SoundClassName = "SFX"` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2765 |
| `SoundClassName` | `AdvancedAudioSourceComponent` | `string SoundClassName = "SFX"` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1493 |
| `SoundClassTree` | `SoundClassTree` | `SoundClassTree()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 491 |
| `SoundClasses` | `AdvancedAudioEngine` | `SoundClassManager SoundClasses` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1542 |
| `SoundConcurrencyManager` | `SoundConcurrencyManager` | `SoundConcurrencyManager(AudioSystem audio)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 777 |
| `SoundCuePlayer` | `SoundCuePlayer` | `SoundCuePlayer(AudioSystem audio, SoundAttenuationSystem attenuationSystem)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1330 |
| `SoundHandle` | `FMODAudioClip` | `IntPtr SoundHandle` | `YamaEngine/Audio/FMODAudioSystem.cs` | 144 |
| `SoundId` | `SoundDefinition` | `string SoundId` | `YamaEngine/Audio/AudioBankSystem.cs` | 79 |
| `SoundMixClassOverride` | `SoundMixClassOverride` | `SoundMixClassOverride(string className, float volume = -1f, float pitch = -1f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 608 |
| `SoundName` | `AudioCueEntry` | `string SoundName` | `YamaEngine/Audio/AudioEventSystem.cs` | 280 |
| `Sounds` | `AudioBank` | `List<SoundDefinition> Sounds` | `YamaEngine/Audio/AudioBankSystem.cs` | 341 |
| `SourceFile` | `ImpulseResponse` | `string SourceFile` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 76 |
| `SourceType` | `AudioStream` | `abstract StreamSourceType SourceType` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 149 |
| `SourceType` | `FileStreamAudio` | `override StreamSourceType SourceType` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 201 |
| `SourceType` | `MemoryStreamAudio` | `override StreamSourceType SourceType` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 402 |
| `SourceType` | `NetworkStreamAudio` | `override StreamSourceType SourceType` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 317 |
| `Sources` | `WwiseAudioSystem` | `IReadOnlyDictionary<ulong, WwiseAudioSource> Sources` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 438 |
| `SpatialAudioProcessor` | `SpatialAudioProcessor` | `SpatialAudioProcessor(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 1028 |
| `SpatialAzimuth` | `AdvancedAudioInstance` | `float SpatialAzimuth` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2760 |
| `SpatialDistance` | `AdvancedAudioInstance` | `float SpatialDistance` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2762 |
| `SpatialElevation` | `AdvancedAudioInstance` | `float SpatialElevation` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2761 |
| `SpatialGain` | `AdvancedAudioInstance` | `float SpatialGain = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2759 |
| `SpatialPan` | `AdvancedAudioInstance` | `float SpatialPan` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2763 |
| `SpatialProperties` | `AudioEvent` | `AudioEvent3DProperties SpatialProperties` | `YamaEngine/Audio/AudioEventSystem.cs` | 484 |
| `Spatialization` | `AudioSourceConfig` | `AudioSpatialization Spatialization = AudioSpatialization.Simple3D` | `YamaEngine/Audio/AudioMixer.cs` | 25 |
| `Spatialize` | `AdvancedAudioSourceComponent` | `bool Spatialize = true` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1489 |
| `Spatialize` | `AudioSpatializer` | `SpatializationResult Spatialize(` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 669 |
| `SpatializedInstanceCount` | `SoundAttenuationSystem` | `int SpatializedInstanceCount` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1678 |
| `Spatializer` | `SoundAttenuationSystem` | `SoundAttenuator Spatializer` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1382 |
| `SpectralCentroid` | `AudioFeatures` | `float SpectralCentroid` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1052 |
| `SpectralCentroid` | `SpectrumAnalyzer` | `double SpectralCentroid` | `YamaEngine/Audio/AudioDSPReal.cs` | 1017 |
| `SpectralFlatness` | `AudioFeatures` | `float SpectralFlatness` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1058 |
| `SpectralFlatness` | `SpectrumAnalyzer` | `double SpectralFlatness` | `YamaEngine/Audio/AudioDSPReal.cs` | 1018 |
| `SpectralFlux` | `AudioAnalysisSnapshot` | `float SpectralFlux` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1244 |
| `SpectralRolloff` | `AudioFeatures` | `float SpectralRolloff` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1055 |
| `SpectralRolloff` | `SpectrumAnalyzer` | `double SpectralRolloff` | `YamaEngine/Audio/AudioDSPReal.cs` | 1019 |
| `Spectrum` | `AudioAnalysisSnapshot` | `float[] Spectrum = Array.Empty<float>()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1220 |
| `Spectrum` | `SpectrumAnalyzer` | `float[] Spectrum` | `YamaEngine/Audio/AudioDSPReal.cs` | 1023 |
| `SpectrumAnalyzer` | `AudioAnalysisPipeline` | `SpectrumAnalyzer SpectrumAnalyzer` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1291 |
| `SpectrumAnalyzer` | `SpectrumAnalyzer` | `SpectrumAnalyzer(int fftSize = 1024, double sampleRate = 44100.0,` | `YamaEngine/Audio/AudioDSPReal.cs` | 1025 |
| `SpectrumData` | `AudioBus` | `float[]? SpectrumData` | `YamaEngine/Audio/AudioMixerSystem.cs` | 115 |
| `SpectrumResolution` | `AudioBus` | `int SpectrumResolution` | `YamaEngine/Audio/AudioMixerSystem.cs` | 118 |
| `SpeedOfSound` | `Audio3DSettings` | `float SpeedOfSound` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 91 |
| `SpeedOfSound` | `DopplerEffect` | `float SpeedOfSound` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 487 |
| `SpeedOfSound` | `SoundAttenuator` | `const float SpeedOfSound = 343f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 986 |
| `Stages` | `AudioPhaser` | `int Stages` | `YamaEngine/Audio/AudioEffectSystem.cs` | 823 |
| `Stages` | `VorbisCodebook` | `int Stages` | `YamaEngine/Audio/VorbisDecoder.cs` | 1146 |
| `Start` | `CoreAudioBackend` | `void Start()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 438 |
| `Start` | `DummyAudioBackend` | `void Start()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1460 |
| `Start` | `FadeCurve` | `void Start(float duration, FadeCurve curve)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1369 |
| `Start` | `MiniaudioBackend` | `void Start()` | `YamaEngine/Audio/MiniaudioBackend.cs` | 97 |
| `Start` | `OpenALSoftBackend` | `void Start()` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 105 |
| `Start` | `SMPTEClock` | `void Start(SMPTETimeCode startTimeCode)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 734 |
| `Start` | `SoftwareAudioBackend` | `void Start()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 53 |
| `Start` | `WasapiAudioOutput` | `void Start()` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 193 |
| `StartMusicCrossfade` | `AdvancedAudioEngine` | `void StartMusicCrossfade(float duration = 2f,` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2287 |
| `StartOffset` | `AudioBeatTracker` | `double StartOffset` | `YamaEngine/Audio/AudioSyncSystem.cs` | 150 |
| `StartTime` | `AdvancedAudioInstance` | `DateTime StartTime = DateTime.Now` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2767 |
| `StartTime` | `AudioInstance` | `DateTime StartTime` | `YamaEngine/Audio/AudioSystem.cs` | 66 |
| `StartTime` | `ConcurrencyEntry` | `DateTime StartTime` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 766 |
| `State` | `ADSR_Envelope` | `EnvelopeState State` | `YamaEngine/Audio/AudioSynthReal.cs` | 282 |
| `State` | `AdvancedAudioInstance` | `AudioState State` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2748 |
| `State` | `AudioDucker` | `DuckState State` | `YamaEngine/Audio/AudioMixerSystem.cs` | 479 |
| `State` | `AudioEngine` | `AudioEngineState State` | `YamaEngine/Audio/AudioCoreSystem.cs` | 661 |
| `State` | `AudioEventInstance` | `AudioEventInstanceState State` | `YamaEngine/Audio/AudioEventSystem.cs` | 546 |
| `State` | `AudioInstance` | `AudioState State` | `YamaEngine/Audio/AudioSystem.cs` | 58 |
| `State` | `AudioStream` | `StreamState State` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 152 |
| `State` | `AudioVoice` | `AudioVoiceState State` | `YamaEngine/Audio/AudioCoreSystem.cs` | 103 |
| `State` | `StreamDecodeTask` | `StreamState State` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 498 |
| `StateGroupID` | `WwiseState` | `uint StateGroupID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 274 |
| `StateGroupName` | `WwiseState` | `string StateGroupName` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 275 |
| `States` | `AudioSwitch` | `Dictionary<string, int> States` | `YamaEngine/Audio/AudioEventSystem.cs` | 234 |
| `StereoBands` | `FrameInfo` | `int TotalBands, StereoBands` | `YamaEngine/Audio/Mp3Decoder.cs` | 1481 |
| `StereoSpread` | `SoundAttenuationSettings` | `float StereoSpread = 0.5f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 230 |
| `StereoToMono` | `ChannelMapper` | `static void StereoToMono(float[] left, float[] right, float[] mono)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 907 |
| `StereoToSurround51` | `ChannelMapper` | `static void StereoToSurround51(float[] left, float[] right,` | `YamaEngine/Audio/AudioSpatialReal.cs` | 918 |
| `Stop` | `AdvancedAudioEngine` | `void Stop(Guid instanceId, float fadeOut = 0f)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2003 |
| `Stop` | `AudioEventInstance` | `void Stop()` | `YamaEngine/Audio/AudioEventSystem.cs` | 636 |
| `Stop` | `AudioSourceInstance` | `void Stop()` | `YamaEngine/Audio/AudioMixer.cs` | 46 |
| `Stop` | `AudioSystem` | `void Stop(Guid instanceId, float fadeOut = 0f)` | `YamaEngine/Audio/AudioSystem.cs` | 220 |
| `Stop` | `AudioTimeline` | `void Stop()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 453 |
| `Stop` | `AudioVoice` | `void Stop()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 178 |
| `Stop` | `CoreAudioBackend` | `void Stop()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 439 |
| `Stop` | `DummyAudioBackend` | `void Stop()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1461 |
| `Stop` | `MiniaudioBackend` | `void Stop()` | `YamaEngine/Audio/MiniaudioBackend.cs` | 98 |
| `Stop` | `OpenALSoftBackend` | `void Stop()` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 107 |
| `Stop` | `SMPTEClock` | `void Stop()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 742 |
| `Stop` | `SeamlessLoop` | `void Stop()` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 756 |
| `Stop` | `SoftwareAudioBackend` | `void Stop()` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 55 |
| `Stop` | `WasapiAudioOutput` | `void Stop()` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 214 |
| `StopAll` | `AdvancedAudioEngine` | `void StopAll()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2038 |
| `StopAll` | `AudioEngine` | `void StopAll()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 859 |
| `StopAll` | `AudioEventManager` | `void StopAll()` | `YamaEngine/Audio/AudioEventSystem.cs` | 846 |
| `StopAll` | `AudioSystem` | `void StopAll(AudioBus? bus = null)` | `YamaEngine/Audio/AudioSystem.cs` | 253 |
| `StopAll` | `FMODAudioSystem` | `void StopAll()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 565 |
| `StopAll` | `WwiseAudioSource` | `void StopAll()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 361 |
| `StopAllByClass` | `AdvancedAudioEngine` | `void StopAllByClass(string soundClassName)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2049 |
| `StopAllEventsOnBus` | `FMODAudioSystem` | `void StopAllEventsOnBus(string busPath, bool immediate = false)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 525 |
| `StopEvent` | `WwiseAudioSource` | `void StopEvent(uint playingID, int fadeMs = 0)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 367 |
| `StopInstance` | `FMODAudioSystem` | `void StopInstance(Guid instanceId, bool immediate = false)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 441 |
| `StopInstance` | `SoundAttenuationSystem` | `void StopInstance(Guid instanceId, float fadeOut = 0f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1657 |
| `Stream` | `StreamDecodeTask` | `AudioStream? Stream` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 489 |
| `StreamChunk` | `StreamingAudioManager` | `float[] StreamChunk(string name, int chunkIndex, int chunkSize)` | `YamaEngine/Audio/AudioMixer.cs` | 106 |
| `StreamMd5` | `FlacDecoder` | `byte[] StreamMd5` | `YamaEngine/Audio/FlacDecoder.cs` | 32 |
| `StreamingAudioSource` | `StreamingAudioSource` | `StreamingAudioSource(string filePath, float duration)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1303 |
| `StreamingSourceCount` | `AdvancedAudioEngine` | `int StreamingSourceCount` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1598 |
| `StudioInstanceHandle` | `FMODAudioInstance` | `IntPtr StudioInstanceHandle` | `YamaEngine/Audio/FMODAudioSystem.cs` | 160 |
| `SubblockGain` | `FrameInfo` | `readonly int[] SubblockGain = new int[3]` | `YamaEngine/Audio/Mp3Decoder.cs` | 544 |
| `Submaps` | `VorbisCodebook` | `int Submaps` | `YamaEngine/Audio/VorbisDecoder.cs` | 1357 |
| `SubmitBuffer` | `CoreAudioBackend` | `bool SubmitBuffer(float[] samples, int channels, int sampleRate)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 404 |
| `SubmitBuffer` | `CoreAudioBackend` | `void SubmitBuffer(float[] buffer)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 446 |
| `SubmitBuffer` | `DummyAudioBackend` | `void SubmitBuffer(float[] buffer)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1463 |
| `SubmitBuffer` | `MiniaudioBackend` | `void SubmitBuffer(float[] buffer)` | `YamaEngine/Audio/MiniaudioBackend.cs` | 110 |
| `SubmitBuffer` | `OpenALBackend` | `bool SubmitBuffer(float[] samples, int channels, int sampleRate)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 275 |
| `SubmitBuffer` | `OpenALSoftBackend` | `void SubmitBuffer(float[] buffer)` | `YamaEngine/Audio/OpenALSoftBackend.cs` | 114 |
| `SubmitBuffer` | `SoftwareAudioBackend` | `void SubmitBuffer(float[] buffer)` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 58 |
| `SubmitBuffer` | `XAudio2Backend` | `bool SubmitBuffer(float[] samples, int channels, int sampleRate)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 291 |
| `SubmittedBufferCount` | `SoftwareAudioBackend` | `long SubmittedBufferCount` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 40 |
| `Surround51ToStereo` | `ChannelMapper` | `static void Surround51ToStereo(float[] fl, float[] fr, float[] fc, float[] lfe,` | `YamaEngine/Audio/AudioSpatialReal.cs` | 938 |
| `Surround71ToStereo` | `ChannelMapper` | `static void Surround71ToStereo(float[] fl, float[] fr, float[] fc, float[] lfe,` | `YamaEngine/Audio/AudioSpatialReal.cs` | 959 |
| `Sustain` | `SynthPatch` | `double Sustain` | `YamaEngine/Audio/AudioSynthReal.cs` | 836 |
| `SustainLevel` | `ADSR_Envelope` | `double SustainLevel` | `YamaEngine/Audio/AudioSynthReal.cs` | 280 |
| `SwitchDevice` | `AudioEngine` | `bool SwitchDevice(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 774 |
| `SwitchDevice` | `CoreAudioBackend` | `bool SwitchDevice(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 398 |
| `SwitchDevice` | `OpenALBackend` | `bool SwitchDevice(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 274 |
| `SwitchDevice` | `XAudio2Backend` | `bool SwitchDevice(AudioDevice device)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 290 |
| `SwitchGroupID` | `WwiseSwitch` | `uint SwitchGroupID` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 252 |
| `SwitchGroupName` | `WwiseSwitch` | `string SwitchGroupName` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 253 |
| `SwitchId` | `AudioSwitch` | `string SwitchId` | `YamaEngine/Audio/AudioEventSystem.cs` | 228 |
| `SyncClassVolumesToBuses` | `SoundAttenuationSystem` | `void SyncClassVolumesToBuses()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1647 |
| `SynthPatch` | `SynthPatch` | `SynthPatch()` | `YamaEngine/Audio/AudioSynthReal.cs` | 846 |
| `SynthVoice` | `SynthVoice` | `SynthVoice(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 716 |
| `SynthesizeRange` | `PcmSampleUtils` | `static float[] SynthesizeRange(float startTime, float volume, int sampleRate, int count)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 223 |
| `Synthesizer` | `Synthesizer` | `Synthesizer(int maxVoices = 16, double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 888 |
| `SystemVolume` | `MasterBus` | `float SystemVolume` | `YamaEngine/Audio/AudioMixerSystem.cs` | 258 |
| `TableSelect` | `FrameInfo` | `readonly int[] TableSelect = new int[3]` | `YamaEngine/Audio/Mp3Decoder.cs` | 542 |
| `TargetBufferSeconds` | `NetworkStreamAudio` | `float TargetBufferSeconds` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 329 |
| `TargetBus` | `AudioDucker` | `AudioBus? TargetBus` | `YamaEngine/Audio/AudioMixerSystem.cs` | 458 |
| `TargetBusName` | `AudioSendReturn` | `string TargetBusName` | `YamaEngine/Audio/AudioMixerReal.cs` | 51 |
| `TargetChannels` | `SoundDefinition` | `int TargetChannels` | `YamaEngine/Audio/AudioBankSystem.cs` | 103 |
| `TargetSampleRate` | `SoundDefinition` | `int TargetSampleRate` | `YamaEngine/Audio/AudioBankSystem.cs` | 100 |
| `TargetVolume` | `AudioDucker` | `float TargetVolume` | `YamaEngine/Audio/AudioMixerSystem.cs` | 464 |
| `TaskId` | `StreamDecodeTask` | `int TaskId` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 486 |
| `Temperature` | `AirAbsorption` | `double Temperature` | `YamaEngine/Audio/AudioSpatialReal.cs` | 390 |
| `TempoChanges` | `AudioTempoMap` | `List<TempoChangeEvent> TempoChanges` | `YamaEngine/Audio/AudioSyncSystem.cs` | 280 |
| `TestOcclusion` | `AudioOcclusionSystem` | `AudioObstruction TestOcclusion(Vector3 sourcePos, Vector3 listenerPos)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 244 |
| `Threshold` | `Compressor` | `double Threshold` | `YamaEngine/Audio/AudioDSPReal.cs` | 1235 |
| `Threshold` | `CompressorEffect` | `float Threshold = -20f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 453 |
| `Threshold` | `Expander` | `double Threshold` | `YamaEngine/Audio/AudioDSPReal.cs` | 1383 |
| `Threshold` | `LimitMode` | `double Threshold` | `YamaEngine/Audio/AudioDSPReal.cs` | 1464 |
| `Threshold` | `NoiseGate` | `double Threshold` | `YamaEngine/Audio/AudioDSPReal.cs` | 1559 |
| `Threshold` | `OnsetDetector` | `float Threshold = 1.5f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 539 |
| `ThresholdDb` | `AudioCompressor` | `float ThresholdDb` | `YamaEngine/Audio/AudioEffectSystem.cs` | 320 |
| `TimeConstant` | `BandAnalyzer` | `float TimeConstant = 0.12f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 305 |
| `TimePosition` | `AudioSyncMarker` | `double TimePosition` | `YamaEngine/Audio/AudioSyncSystem.cs` | 71 |
| `TimePosition` | `TempoChangeEvent` | `double TimePosition` | `YamaEngine/Audio/AudioSyncSystem.cs` | 255 |
| `Timestamp` | `AudioAnalysisSnapshot` | `double Timestamp` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1217 |
| `Title` | `Mp3Info` | `string Title` | `YamaEngine/Audio/Mp3Decoder.cs` | 60 |
| `Title` | `VorbisInfo` | `string Title` | `YamaEngine/Audio/VorbisDecoder.cs` | 46 |
| `ToAudioFormat` | `WavInfo` | `AudioFormatDescriptor ToAudioFormat()` | `YamaEngine/Audio/AudioDecoderReal.cs` | 46 |
| `ToInterleaved` | `AudioBuffer` | `static float[] ToInterleaved(float[][] planar, int channels, int frames)` | `YamaEngine/Audio/AudioDSPReal.cs` | 168 |
| `ToInterleaved` | `AudioBuffer` | `float[] ToInterleaved()` | `YamaEngine/Audio/AudioDSPReal.cs` | 189 |
| `ToPlanar` | `AudioBuffer` | `static float[][] ToPlanar(float[] interleaved, int channels, int frames)` | `YamaEngine/Audio/AudioDSPReal.cs` | 178 |
| `ToString` | `AudioBus` | `override string ToString()` | `YamaEngine/Audio/AudioMixerSystem.cs` | 185 |
| `ToString` | `AudioDevice` | `override string ToString()` | `YamaEngine/Audio/AudioCoreSystem.cs` | 73 |
| `ToString` | `SMPTETimeCode` | `override string ToString()` | `YamaEngine/Audio/AudioSyncSystem.cs` | 694 |
| `ToTotalFrames` | `SMPTETimeCode` | `long ToTotalFrames(SMPTEFormat format)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 669 |
| `ToTotalSeconds` | `SMPTETimeCode` | `double ToTotalSeconds(SMPTEFormat format)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 676 |
| `Tone` | `AudioDistortion` | `float Tone` | `YamaEngine/Audio/AudioEffectSystem.cs` | 895 |
| `TotalDuration` | `AudioStream` | `float TotalDuration` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 164 |
| `TotalEstimatedBytes` | `AudioBank` | `long TotalEstimatedBytes` | `YamaEngine/Audio/AudioBankSystem.cs` | 356 |
| `TotalFrames` | `AudioVoice` | `int TotalFrames` | `YamaEngine/Audio/AudioCoreSystem.cs` | 118 |
| `TotalGain` | `SpatialAudioParams` | `float TotalGain` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2735 |
| `TotalLength` | `AudioPropagationPath` | `float TotalLength` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 526 |
| `TotalPooledCount` | `AudioBufferPool` | `int TotalPooledCount` | `YamaEngine/Audio/AudioCoreSystem.cs` | 562 |
| `TotalRenderedSamples` | `SoftwareAudioBackend` | `long TotalRenderedSamples` | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 43 |
| `TotalSamples` | `FlacInfo` | `long TotalSamples` | `YamaEngine/Audio/FlacDecoder.cs` | 42 |
| `TotalSamples` | `MemoryStreamAudio` | `int TotalSamples` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 408 |
| `TotalStreamedBytes` | `StreamingAudioManager` | `long TotalStreamedBytes` | `YamaEngine/Audio/AudioMixer.cs` | 96 |
| `Track` | `Mp3Info` | `int Track` | `YamaEngine/Audio/Mp3Decoder.cs` | 63 |
| `TransientDesigner` | `TransientDesigner` | `TransientDesigner(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioDSPReal.cs` | 1654 |
| `TransitionDuration` | `MixerSnapshot` | `float TransitionDuration` | `YamaEngine/Audio/AudioMixerSystem.cs` | 403 |
| `TransitionTime` | `AudioReverbZone` | `float TransitionTime` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 419 |
| `TransitionToSnapshot` | `AudioMixer` | `bool TransitionToSnapshot(string name, float duration, SnapshotTransitionType type)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 700 |
| `TransitionType` | `MixerSnapshot` | `SnapshotTransitionType TransitionType` | `YamaEngine/Audio/AudioMixerSystem.cs` | 400 |
| `TreeValue` | `VorbisCodebook` | `int[] TreeLeft, TreeRight, TreeValue` | `YamaEngine/Audio/VorbisDecoder.cs` | 345 |
| `Trig` | `MdctLookup` | `float[] Trig` | `YamaEngine/Audio/VorbisDecoder.cs` | 1424 |
| `TriggerBus` | `AudioDucker` | `AudioBus? TriggerBus` | `YamaEngine/Audio/AudioMixerSystem.cs` | 461 |
| `TriggerEvent` | `AudioEventManager` | `AudioEventInstance? TriggerEvent(string eventName)` | `YamaEngine/Audio/AudioEventSystem.cs` | 814 |
| `TriggerThreshold` | `AudioDucker` | `int TriggerThreshold` | `YamaEngine/Audio/AudioMixerSystem.cs` | 476 |
| `TriggerTime` | `TimelineEvent` | `double TriggerTime` | `YamaEngine/Audio/AudioSyncSystem.cs` | 360 |
| `Trim` | `IREditor` | `static ImpulseResponse Trim(ImpulseResponse ir, float maxDurationSeconds)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 410 |
| `Trim` | `ImpulseResponse` | `void Trim(int newLength)` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 108 |
| `TruePeak` | `AudioAnalysisSnapshot` | `float TruePeak` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1259 |
| `TruePeak` | `LoudnessAnalyzer` | `float TruePeak` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 787 |
| `TryAllocate` | `AudioMemoryPool` | `bool TryAllocate(long bytes)` | `YamaEngine/Audio/AudioBankSystem.cs` | 167 |
| `Type` | `AudioClip` | `AudioType Type` | `YamaEngine/Audio/AudioSystem.cs` | 33 |
| `Type` | `AudioEventParameter` | `AudioParameterType Type` | `YamaEngine/Audio/AudioEventSystem.cs` | 84 |
| `Type` | `AudioFilter` | `FilterType Type` | `YamaEngine/Audio/AudioEffectSystem.cs` | 100 |
| `Type` | `AudioMixerBus` | `BusType Type` | `YamaEngine/Audio/AudioMixerReal.cs` | 296 |
| `Type` | `AudioPropagationPath` | `AudioPropagationType Type` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 520 |
| `Type` | `AudioSendReturn` | `SendType Type` | `YamaEngine/Audio/AudioMixerReal.cs` | 54 |
| `Type` | `AudioSyncMarker` | `SyncMarkerType Type` | `YamaEngine/Audio/AudioSyncSystem.cs` | 65 |
| `Type` | `EQBand` | `EQFilterType Type` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 331 |
| `Type` | `Oscillator` | `OscillatorType Type` | `YamaEngine/Audio/AudioSynthReal.cs` | 65 |
| `Type` | `SoundCueNode` | `SoundCueNodeType Type` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1169 |
| `Type` | `SyncCallbackEntry` | `SyncCallbackType Type` | `YamaEngine/Audio/AudioSyncSystem.cs` | 498 |
| `UI` | `AudioBus` | `static AudioBus UI` | `YamaEngine/Audio/AudioMixerSystem.cs` | 65 |
| `UIBus` | `AdvancedAudioEngine` | `AdvancedAudioBus? UIBus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1593 |
| `UIClass` | `SoundClassManager` | `SoundClassEntry UIClass` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1073 |
| `Underwater` | `AudioReverbPreset` | `static AudioReverbPreset Underwater` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 362 |
| `Unload` | `WwiseBank` | `bool Unload(IntPtr? memoryPoolId = null)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 176 |
| `UnloadAll` | `AudioMemoryPool` | `void UnloadAll()` | `YamaEngine/Audio/AudioBankSystem.cs` | 295 |
| `UnloadBank` | `AudioBankManager` | `bool UnloadBank(string bankName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 506 |
| `UnloadBank` | `FMODAudioSystem` | `void UnloadBank(string filePath)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 323 |
| `UnloadBank` | `WwiseAudioSystem` | `bool UnloadBank(string bankName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 502 |
| `UnloadClip` | `FMODAudioSystem` | `void UnloadClip(string filePath)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 352 |
| `UnloadSound` | `AudioMemoryPool` | `bool UnloadSound(string soundName)` | `YamaEngine/Audio/AudioBankSystem.cs` | 208 |
| `UnregisterBuffer` | `AudioEngine` | `bool UnregisterBuffer(string name)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 918 |
| `Up` | `AudioListener` | `Vector3 Up` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 144 |
| `Up` | `FMOD_3D_ATTRIBUTES` | `Vector3 Up` | `YamaEngine/Audio/FMODAudioSystem.cs` | 137 |
| `Up` | `WwiseAudioListener` | `Vector3 Up` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 399 |
| `Up` | `WwiseAudioSource` | `Vector3 Up` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 338 |
| `Update` | `AdvancedAudioEngine` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2309 |
| `Update` | `AdvancedAudioEngine` | `void Update(float dt)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2323 |
| `Update` | `AudioAnalysisPipeline` | `void Update(float dt)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1362 |
| `Update` | `AudioAnalyzerSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1586 |
| `Update` | `AudioBeatTracker` | `void Update(double deltaTime)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 197 |
| `Update` | `AudioDucker` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 491 |
| `Update` | `AudioEngine` | `void Update(double deltaTime)` | `YamaEngine/Audio/AudioCoreSystem.cs` | 795 |
| `Update` | `AudioEventInstance` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioEventSystem.cs` | 727 |
| `Update` | `AudioEventManager` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioEventSystem.cs` | 831 |
| `Update` | `AudioMixer` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioMixerSystem.cs` | 731 |
| `Update` | `AudioReverbZoneManager` | `void Update(Vector3 listenerPosition, float deltaTime)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 759 |
| `Update` | `AudioStreamingManager` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 590 |
| `Update` | `AudioSystem` | `void Update(float dt)` | `YamaEngine/Audio/AudioSystem.cs` | 310 |
| `Update` | `AudioTimeline` | `void Update(double deltaTime)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 413 |
| `Update` | `FMODAudioSystem` | `void Update(float deltaTime)` | `YamaEngine/Audio/FMODAudioSystem.cs` | 532 |
| `Update` | `FadeCurve` | `void Update(float dt)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1377 |
| `Update` | `SMPTEClock` | `void Update(double deltaTime)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 748 |
| `Update` | `SoundAttenuationSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1396 |
| `Update` | `SoundConcurrencyManager` | `void Update(float dt, AudioSystem audio, AudioListener? listener)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 847 |
| `Update` | `SoundMixManager` | `void Update(float dt, SoundClassTree tree)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 671 |
| `Update` | `VoiceVirtualizationSystem` | `void Update(float dt, Dictionary<Guid, InstanceSpatialState> states, AudioListener listener)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 909 |
| `Update` | `WwiseAudioListener` | `void Update()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 408 |
| `Update` | `WwiseAudioSystem` | `void Update()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 480 |
| `Update3DPosition` | `FMODAudioInstance` | `void Update3DPosition()` | `YamaEngine/Audio/FMODAudioSystem.cs` | 178 |
| `UpdateAllBands` | `EQFilterType` | `void UpdateAllBands()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 420 |
| `UpdateBPMFromClockInterval` | `MIDISync` | `void UpdateBPMFromClockInterval(double secondsPerClock)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 640 |
| `UpdateBandCoefficients` | `EQFilterType` | `void UpdateBandCoefficients(int index)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 351 |
| `UpdateFilter` | `EQBand` | `void UpdateFilter()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 258 |
| `UpdateFrequency` | `AudioOcclusionSystem` | `int UpdateFrequency` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 239 |
| `UpdateInstancePosition` | `AdvancedAudioEngine` | `void UpdateInstancePosition(Guid instanceId, Vector3 position)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2105 |
| `UpdateInstancePosition` | `AudioSystem` | `void UpdateInstancePosition(Guid instanceId, Vector3 position)` | `YamaEngine/Audio/AudioSystem.cs` | 305 |
| `UpdateInstanceVelocity` | `AdvancedAudioEngine` | `void UpdateInstanceVelocity(Guid instanceId, Vector3 velocity)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2112 |
| `UpdateListeners` | `WwiseAudioSystem` | `void UpdateListeners()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 600 |
| `UpdateTransform` | `WwiseAudioSource` | `void UpdateTransform()` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 377 |
| `UpdateTransition` | `AudioReverbZone` | `void UpdateTransition(float deltaTime, float targetFactor)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 446 |
| `Url` | `NetworkStreamAudio` | `string Url` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 320 |
| `UseCount` | `SoundDefinition` | `int UseCount` | `YamaEngine/Audio/AudioBankSystem.cs` | 118 |
| `UsedBytes` | `AudioMemoryPool` | `long UsedBytes` | `YamaEngine/Audio/AudioBankSystem.cs` | 144 |
| `UsedEntries` | `VorbisCodebook` | `int UsedEntries` | `YamaEngine/Audio/VorbisDecoder.cs` | 342 |
| `UserData` | `AudioSyncMarker` | `Dictionary<string, string> UserData` | `YamaEngine/Audio/AudioSyncSystem.cs` | 83 |
| `VCF` | `FilterMode` | `VCF(double sampleRate = 44100.0)` | `YamaEngine/Audio/AudioSynthReal.cs` | 598 |
| `Value` | `AudioBus` | `AudioBus Value` | `YamaEngine/Audio/AudioMixerSystem.cs` | 182 |
| `Vector3` | `SoundAttenuationSettings` | `Vector3 ShapeExtents = new Vector3(100f, 100f, 100f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 221 |
| `Vector3` | `SoundAttenuationSettings` | `Vector3 ConeForward = new Vector3(0f, 0f, -1f)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 227 |
| `Velocity` | `AdvancedAudioInstance` | `Vector3 Velocity` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2744 |
| `Velocity` | `AudioEventInstance` | `Vector3 Velocity` | `YamaEngine/Audio/AudioEventSystem.cs` | 558 |
| `Velocity` | `AudioInstance` | `Vector3 Velocity` | `YamaEngine/Audio/AudioSystem.cs` | 53 |
| `Velocity` | `AudioListener` | `Vector3 Velocity` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 147 |
| `Velocity` | `AudioSourceConfig` | `Vector3 Position, Velocity` | `YamaEngine/Audio/AudioMixer.cs` | 30 |
| `Velocity` | `AudioSourceInstance` | `Vector3 Position, Velocity` | `YamaEngine/Audio/AudioMixer.cs` | 38 |
| `Velocity` | `AudioVoice` | `Vector3 Velocity` | `YamaEngine/Audio/AudioCoreSystem.cs` | 127 |
| `Velocity` | `FMODAudioInstance` | `Vector3 Velocity` | `YamaEngine/Audio/FMODAudioSystem.cs` | 169 |
| `Velocity` | `FMOD_3D_ATTRIBUTES` | `Vector3 Velocity` | `YamaEngine/Audio/FMODAudioSystem.cs` | 135 |
| `Velocity` | `SynthVoice` | `double Velocity` | `YamaEngine/Audio/AudioSynthReal.cs` | 710 |
| `Velocity` | `WwiseAudioListener` | `Vector3 Velocity` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 400 |
| `Vendor` | `VorbisInfo` | `string Vendor` | `YamaEngine/Audio/VorbisDecoder.cs` | 45 |
| `Version` | `Mp3Info` | `MpegVersion Version` | `YamaEngine/Audio/Mp3Decoder.cs` | 49 |
| `Virtualization` | `SoundAttenuationSystem` | `VoiceVirtualizationSystem Virtualization` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1381 |
| `VirtualizationThreshold` | `AudioBankManager` | `float VirtualizationThreshold` | `YamaEngine/Audio/AudioBankSystem.cs` | 431 |
| `Virtualize` | `AudioEventInstance` | `void Virtualize()` | `YamaEngine/Audio/AudioEventSystem.cs` | 703 |
| `VirtualizeOldest` | `AudioEvent` | `bool VirtualizeOldest` | `YamaEngine/Audio/AudioEventSystem.cs` | 466 |
| `VirtualizeWhenExceeded` | `SoundConcurrency` | `bool VirtualizeWhenExceeded = false` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 758 |
| `Voice` | `AudioBus` | `static AudioBus Voice` | `YamaEngine/Audio/AudioMixerSystem.cs` | 63 |
| `Voice` | `AudioEventInstance` | `AudioVoice? Voice` | `YamaEngine/Audio/AudioEventSystem.cs` | 573 |
| `VoiceBus` | `AdvancedAudioEngine` | `AdvancedAudioBus? VoiceBus` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1591 |
| `VoiceClass` | `SoundClassManager` | `SoundClassEntry VoiceClass` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1074 |
| `VoiceId` | `AudioVoice` | `int VoiceId` | `YamaEngine/Audio/AudioCoreSystem.cs` | 93 |
| `VoiceVirtualizationSystem` | `VoiceVirtualizationSystem` | `VoiceVirtualizationSystem(AudioSystem audio)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 904 |
| `Voices` | `AudioChorus` | `int Voices` | `YamaEngine/Audio/AudioEffectSystem.cs` | 688 |
| `Voices` | `ChorusEffect` | `int Voices = 3` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 579 |
| `Volume` | `AdvancedAudioBus` | `float Volume = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 708 |
| `Volume` | `AdvancedAudioInstance` | `float Volume = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2745 |
| `Volume` | `AdvancedAudioSourceComponent` | `float Volume = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1477 |
| `Volume` | `AudioBus` | `float Volume` | `YamaEngine/Audio/AudioMixerSystem.cs` | 75 |
| `Volume` | `AudioBusState` | `float Volume = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 76 |
| `Volume` | `AudioClip` | `float Volume = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 34 |
| `Volume` | `AudioEventInstance` | `float Volume` | `YamaEngine/Audio/AudioEventSystem.cs` | 549 |
| `Volume` | `AudioInstance` | `float Volume = 1f` | `YamaEngine/Audio/AudioSystem.cs` | 54 |
| `Volume` | `AudioMixerBus` | `double Volume` | `YamaEngine/Audio/AudioMixerReal.cs` | 297 |
| `Volume` | `AudioMixerChannel` | `double Volume` | `YamaEngine/Audio/AudioMixerReal.cs` | 416 |
| `Volume` | `AudioSource` | `float Volume = 1.0f` | `YamaEngine/Audio/AudioSource.cs` | 18 |
| `Volume` | `AudioSourceConfig` | `float Volume = 1f, Pitch = 1f, Pan = 0f` | `YamaEngine/Audio/AudioMixer.cs` | 22 |
| `Volume` | `AudioVoice` | `float Volume` | `YamaEngine/Audio/AudioCoreSystem.cs` | 106 |
| `Volume` | `FMODAudioInstance` | `float Volume` | `YamaEngine/Audio/FMODAudioSystem.cs` | 170 |
| `Volume` | `FMODBus` | `float Volume` | `YamaEngine/Audio/FMODAudioSystem.cs` | 204 |
| `Volume` | `Grain` | `double Volume` | `YamaEngine/Audio/AudioSynthReal.cs` | 1108 |
| `Volume` | `SoundClass` | `float Volume = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 469 |
| `Volume` | `SoundClassEntry` | `float Volume = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1001 |
| `Volume` | `SoundCueResult` | `float Volume = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1157 |
| `Volume` | `SoundMixClassOverride` | `float Volume` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 605 |
| `Volume` | `WavePlayerNode` | `float Volume = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1176 |
| `Volume` | `WwiseBus` | `float Volume` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 299 |
| `VolumeAdjuster` | `SoundClass` | `float VolumeAdjuster = 1f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 471 |
| `VolumeDb` | `AudioMixerBus` | `double VolumeDb` | `YamaEngine/Audio/AudioMixerReal.cs` | 298 |
| `VolumeDb` | `AudioMixerChannel` | `double VolumeDb` | `YamaEngine/Audio/AudioMixerReal.cs` | 417 |
| `VolumeFactor` | `SpatializationResult` | `float VolumeFactor` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 612 |
| `VolumeModulation` | `ModulatorNode` | `float VolumeModulation = 0f` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1228 |
| `VorbisWindow` | `MdctLookup` | `static double[] VorbisWindow(int N)` | `YamaEngine/Audio/VorbisDecoder.cs` | 2378 |
| `WavePlayerNode` | `WavePlayerNode` | `WavePlayerNode(AudioClip? clip = null)` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1179 |
| `Waveform` | `LFO` | `LFOWaveform Waveform` | `YamaEngine/Audio/AudioSynthReal.cs` | 464 |
| `Weight` | `AudioCueEntry` | `float Weight` | `YamaEngine/Audio/AudioEventSystem.cs` | 282 |
| `Weight` | `IRMixEntry` | `float Weight` | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 324 |
| `Wet` | `ConvolutionReverb` | `double Wet` | `YamaEngine/Audio/AudioSpatialReal.cs` | 534 |
| `WetLevel` | `AlgorithmicReverb` | `double WetLevel` | `YamaEngine/Audio/AudioSpatialReal.cs` | 709 |
| `WetLevel` | `AudioBusEffectSlot` | `float WetLevel` | `YamaEngine/Audio/AudioMixerSystem.cs` | 48 |
| `WetMix` | `AudioEffect` | `float WetMix` | `YamaEngine/Audio/AudioEffectSystem.cs` | 30 |
| `WetMix` | `DSPNode` | `float WetMix = 1f` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 181 |
| `Width` | `AlgorithmicReverb` | `double Width` | `YamaEngine/Audio/AudioSpatialReal.cs` | 711 |
| `Window` | `AudioAnalysisPipeline` | `WindowType Window = WindowType.Hann` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1278 |
| `Window` | `AudioFingerprinter` | `WindowType Window = WindowType.Hann` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1150 |
| `Window` | `Grain` | `double[] Window` | `YamaEngine/Audio/AudioSynthReal.cs` | 1109 |
| `WorldToLocal` | `AudioListener` | `Vector3 WorldToLocal(Vector3 worldPos)` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 171 |
| `Write` | `RingBuffer` | `int Write(float[] data, int offset, int count)` | `YamaEngine/Audio/AudioStreamingSystem.cs` | 95 |
| `Write` | `StreamingAudioSource` | `int Write(float[] input, int count)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1332 |
| `WriteFrame` | `AudioBuffer` | `int WriteFrame(float[] inputInterleaved, int numFrames)` | `YamaEngine/Audio/AudioDSPReal.cs` | 154 |
| `WwiseAudioListener` | `WwiseAudioListener` | `WwiseAudioListener(uint index = 0)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 403 |
| `WwiseAudioSource` | `WwiseAudioSource` | `WwiseAudioSource(ulong gameObjectID, string? name = null)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 345 |
| `WwiseBank` | `WwiseBank` | `WwiseBank(uint bankID, string bankName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 161 |
| `WwiseBus` | `WwiseBus` | `WwiseBus(uint busID, string busName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 301 |
| `WwiseEvent` | `WwiseEvent` | `WwiseEvent(uint eventID, string eventName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 194 |
| `WwiseRTPC` | `WwiseRTPC` | `WwiseRTPC(uint id, string name)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 225 |
| `WwiseState` | `WwiseState` | `WwiseState(uint groupID, string groupName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 277 |
| `WwiseSwitch` | `WwiseSwitch` | `WwiseSwitch(uint groupID, string groupName)` | `YamaEngine/Audio/WwiseAudioSystem.cs` | 255 |
| `X` | `CurvePoint` | `float X` | `YamaEngine/Audio/AudioEventSystem.cs` | 133 |
| `Y` | `CurvePoint` | `float Y` | `YamaEngine/Audio/AudioEventSystem.cs` | 135 |
| `YinThreshold` | `PitchDetector` | `float YinThreshold = 0.12f` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 623 |
| `Z2` | `EQBand` | `float Z1, Z2` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 334 |
| `ZeroCrossingRate` | `AudioFeatures` | `float ZeroCrossingRate` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1061 |
| `ZoneId` | `AudioReverbZone` | `int ZoneId` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 401 |
| `Zones` | `AudioReverbZoneManager` | `List<AudioReverbZone> Zones` | `YamaEngine/Audio/AudioSpatialSystem.cs` | 741 |
| `bApplyToChildren` | `SoundMix` | `bool bApplyToChildren = true` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 627 |
| `cbSize` | `CoreAudioBackend` | `ushort cbSize` | `YamaEngine/Audio/AudioCoreSystem.cs` | 328 |
| `cbSize` | `MiniaudioBackend` | `ushort cbSize` | `YamaEngine/Audio/MiniaudioBackend.cs` | 36 |
| `cbSize` | `WasapiAudioOutput` | `ushort cbSize` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 81 |
| `dim` | `VorbisCodebook` | `float[] ValueList;   // packed * dim` | `YamaEngine/Audio/VorbisDecoder.cs` | 343 |
| `dwBufferLength` | `CoreAudioBackend` | `uint dwBufferLength` | `YamaEngine/Audio/AudioCoreSystem.cs` | 335 |
| `dwBufferLength` | `MiniaudioBackend` | `uint dwBufferLength` | `YamaEngine/Audio/MiniaudioBackend.cs` | 43 |
| `dwBytesRecorded` | `CoreAudioBackend` | `uint dwBytesRecorded` | `YamaEngine/Audio/AudioCoreSystem.cs` | 336 |
| `dwBytesRecorded` | `MiniaudioBackend` | `uint dwBytesRecorded` | `YamaEngine/Audio/MiniaudioBackend.cs` | 44 |
| `dwFlags` | `CoreAudioBackend` | `uint dwFlags` | `YamaEngine/Audio/AudioCoreSystem.cs` | 338 |
| `dwFlags` | `MiniaudioBackend` | `uint dwFlags` | `YamaEngine/Audio/MiniaudioBackend.cs` | 46 |
| `dwLoops` | `CoreAudioBackend` | `uint dwLoops` | `YamaEngine/Audio/AudioCoreSystem.cs` | 339 |
| `dwLoops` | `MiniaudioBackend` | `uint dwLoops` | `YamaEngine/Audio/MiniaudioBackend.cs` | 47 |
| `dwUser` | `CoreAudioBackend` | `System.IntPtr dwUser` | `YamaEngine/Audio/AudioCoreSystem.cs` | 337 |
| `dwUser` | `MiniaudioBackend` | `IntPtr dwUser` | `YamaEngine/Audio/MiniaudioBackend.cs` | 45 |
| `entry` | `VorbisCodebook` | `int[] DecIndex;      // packed → 原始 entry` | `YamaEngine/Audio/VorbisDecoder.cs` | 344 |
| `lpData` | `CoreAudioBackend` | `System.IntPtr lpData` | `YamaEngine/Audio/AudioCoreSystem.cs` | 334 |
| `lpData` | `MiniaudioBackend` | `IntPtr lpData` | `YamaEngine/Audio/MiniaudioBackend.cs` | 42 |
| `lpNext` | `CoreAudioBackend` | `System.IntPtr lpNext` | `YamaEngine/Audio/AudioCoreSystem.cs` | 340 |
| `lpNext` | `MiniaudioBackend` | `IntPtr lpNext` | `YamaEngine/Audio/MiniaudioBackend.cs` | 48 |
| `nAvgBytesPerSec` | `CoreAudioBackend` | `uint nAvgBytesPerSec` | `YamaEngine/Audio/AudioCoreSystem.cs` | 325 |
| `nAvgBytesPerSec` | `MiniaudioBackend` | `uint nAvgBytesPerSec` | `YamaEngine/Audio/MiniaudioBackend.cs` | 33 |
| `nAvgBytesPerSec` | `WasapiAudioOutput` | `uint nAvgBytesPerSec` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 78 |
| `nBlockAlign` | `CoreAudioBackend` | `ushort nBlockAlign` | `YamaEngine/Audio/AudioCoreSystem.cs` | 326 |
| `nBlockAlign` | `MiniaudioBackend` | `ushort nBlockAlign` | `YamaEngine/Audio/MiniaudioBackend.cs` | 34 |
| `nBlockAlign` | `WasapiAudioOutput` | `ushort nBlockAlign` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 79 |
| `nChannels` | `CoreAudioBackend` | `ushort nChannels` | `YamaEngine/Audio/AudioCoreSystem.cs` | 323 |
| `nChannels` | `MiniaudioBackend` | `ushort nChannels` | `YamaEngine/Audio/MiniaudioBackend.cs` | 31 |
| `nChannels` | `WasapiAudioOutput` | `ushort nChannels` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 76 |
| `nSamplesPerSec` | `CoreAudioBackend` | `uint nSamplesPerSec` | `YamaEngine/Audio/AudioCoreSystem.cs` | 324 |
| `nSamplesPerSec` | `MiniaudioBackend` | `uint nSamplesPerSec` | `YamaEngine/Audio/MiniaudioBackend.cs` | 32 |
| `nSamplesPerSec` | `WasapiAudioOutput` | `uint nSamplesPerSec` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 77 |
| `new` | `AdvancedAudioBus` | `readonly DSPChain EffectChain = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 716 |
| `new` | `AdvancedAudioBus` | `readonly List<Guid> OutputBuses = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 718 |
| `new` | `AdvancedAudioBus` | `readonly List<Guid> ChildBuses = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 720 |
| `new` | `AdvancedAudioEngine` | `HRTFData HRTF = new(0, 0, Array.Empty<float>(), Array.Empty<float>(), 48000)` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1538 |
| `new` | `AudioAnalysisSnapshot` | `Dictionary<FrequencyBand, float> BandEnergies = new()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1226 |
| `new` | `AudioAnalysisSnapshot` | `AudioFeatures Features = new()` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1262 |
| `new` | `AudioBusGraph` | `readonly Dictionary<Guid, AdvancedAudioBus> Buses = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 806 |
| `new` | `AudioBusState` | `List<AudioInstance> Instances = new()` | `YamaEngine/Audio/AudioSystem.cs` | 79 |
| `new` | `AudioEffect` | `readonly Dictionary<string, float> Parameters = new()` | `YamaEngine/Audio/AudioEffectSystem.cs` | 36 |
| `new` | `DSPChain` | `readonly List<DSPNode> Nodes = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 655 |
| `new` | `EQFilterType` | `readonly List<EQBand> Bands = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 340 |
| `new` | `MixerNode` | `List<SoundCueNode> Inputs = new()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1288 |
| `new` | `RandomNode` | `List<SoundCueNode> Inputs = new()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1188 |
| `new` | `SoundAttenuationSettings` | `AttenuationCurve CustomCurve = new()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 215 |
| `new` | `SoundClass` | `List<SoundClass> ChildClasses = new()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 476 |
| `new` | `SoundClassManager` | `readonly Dictionary<string, SoundClassEntry> Classes = new()` | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1065 |
| `new` | `SoundMix` | `List<SoundMixClassOverride> ClassOverrides = new()` | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 623 |
| `reserved` | `CoreAudioBackend` | `System.IntPtr reserved` | `YamaEngine/Audio/AudioCoreSystem.cs` | 341 |
| `reserved` | `MiniaudioBackend` | `IntPtr reserved` | `YamaEngine/Audio/MiniaudioBackend.cs` | 49 |
| `s` | `DopplerEffectReal` | `const double SoundSpeed = 343.2; // m/s (20°C空气中)` | `YamaEngine/Audio/AudioSpatialReal.cs` | 299 |
| `static` | `FrequencyBandInfo` | `static (float MinHz, float MaxHz) GetRange(FrequencyBand band)` | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 281 |
| `time` | `AudioBeatTracker` | `event Action<int, int, double>? OnBar;  // (bar, beat, time)` | `YamaEngine/Audio/AudioSyncSystem.cs` | 154 |
| `wBitsPerSample` | `CoreAudioBackend` | `ushort wBitsPerSample` | `YamaEngine/Audio/AudioCoreSystem.cs` | 327 |
| `wBitsPerSample` | `MiniaudioBackend` | `ushort wBitsPerSample` | `YamaEngine/Audio/MiniaudioBackend.cs` | 35 |
| `wBitsPerSample` | `WasapiAudioOutput` | `ushort wBitsPerSample` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 80 |
| `wFormatTag` | `CoreAudioBackend` | `ushort wFormatTag` | `YamaEngine/Audio/AudioCoreSystem.cs` | 322 |
| `wFormatTag` | `MiniaudioBackend` | `ushort wFormatTag` | `YamaEngine/Audio/MiniaudioBackend.cs` | 30 |
| `wFormatTag` | `WasapiAudioOutput` | `ushort wFormatTag` | `YamaEngine/Audio/WasapiAudioOutput.cs` | 75 |
| `位` | `FrameInfo` | `int Pos;    // 位` | `YamaEngine/Audio/Mp3Decoder.cs` | 181 |
| `位` | `FrameInfo` | `int Limit;  // 位` | `YamaEngine/Audio/Mp3Decoder.cs` | 182 |
| `帧头在输入中的偏移` | `FrameInfo` | `int FrameOffset;    // 帧头在输入中的偏移` | `YamaEngine/Audio/Mp3Decoder.cs` | 72 |
| `本帧总消耗字节数` | `FrameInfo` | `int FrameBytes;     // 本帧总消耗字节数 (含头部/填充)` | `YamaEngine/Audio/Mp3Decoder.cs` | 71 |
