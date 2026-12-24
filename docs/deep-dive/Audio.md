# 深度说明 · Audio

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 41 |
| 类型声明 | 403 |
| 公开/受保护成员 | 3012 |
| 源码行数 | 33108 |
| 命名空间 | 4 |
| 外部 using 命名空间 | 14 |
| 平均成员/类型 | 7.47 |

---

## 结构画像

本组共 403 个类型声明，类型形态分布：`class` 293、`enum` 91、`struct` 15、`interface` 4。
公开/受保护成员 3012 个，平均每个类型 7.47 个。
命名空间分布：`YamaEngine.Audio` 315、`YamaEngine.Audio.Middleware` 48、`YamaEngine.Audio.Effects` 26、`YamaEngine.Audio.MetaSounds` 14。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2771 | 28 | 290 |
| `YamaEngine/Audio/VorbisDecoder.cs` | 2389 | 4 | 75 |
| `YamaEngine/Audio/Mp3Decoder.cs` | 1753 | 5 | 43 |
| `YamaEngine/Audio/AudioDSPReal.cs` | 1725 | 21 | 138 |
| `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1722 | 17 | 107 |
| `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1680 | 35 | 203 |
| `YamaEngine/Audio/AudioEffectsSystem.cs` | 1420 | 26 | 119 |
| `YamaEngine/Audio/AudioSynthReal.cs` | 1345 | 13 | 123 |
| `YamaEngine/Audio/AudioSpatialReal.cs` | 1158 | 10 | 79 |
| `YamaEngine/Audio/AudioEffectSystem.cs` | 1129 | 19 | 122 |
| `YamaEngine/Audio/AudioCoreSystem.cs` | 955 | 10 | 122 |
| `YamaEngine/Audio/AudioMixerReal.cs` | 947 | 12 | 84 |
| `YamaEngine/Audio/AudioEngineCore.cs` | 925 | 15 | 107 |
| `YamaEngine/Audio/AudioEventSystem.cs` | 897 | 15 | 110 |
| `YamaEngine/Audio/AudioBusSystem.cs` | 879 | 13 | 101 |
| `YamaEngine/Audio/AudioDecoderReal.cs` | 814 | 5 | 30 |
| `YamaEngine/Audio/AudioMixerSystem.cs` | 800 | 12 | 106 |
| `YamaEngine/Audio/AudioSpatialSystem.cs` | 785 | 16 | 122 |
| `YamaEngine/Audio/AudioStreamingSystem.cs` | 772 | 12 | 80 |
| `YamaEngine/Audio/AudioSyncSystem.cs` | 765 | 15 | 108 |
| `YamaEngine/Audio/FlacDecoder.cs` | 763 | 2 | 25 |
| `YamaEngine/Audio/AudioBankSystem.cs` | 656 | 9 | 69 |
| `YamaEngine/Audio/WwiseAudioSystem.cs` | 620 | 14 | 96 |
| `YamaEngine/Audio/FMODAudioSystem.cs` | 589 | 7 | 90 |
| `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | 11 | 68 |
| `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 514 | 9 | 64 |
| `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 493 | 7 | 32 |
| `YamaEngine/Audio/AudioSystem.cs` | 421 | 6 | 74 |
| `YamaEngine/Audio/Mp3Tables.cs` | 417 | 1 | 0 |
| `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | 4 | 24 |
| `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 375 | 8 | 42 |
| `YamaEngine/Audio/WasapiAudioOutput.cs` | 302 | 1 | 17 |
| `YamaEngine/Audio/AudioDSP.cs` | 206 | 1 | 22 |
| `YamaEngine/Audio/OpenALSoftBackend.cs` | 191 | 1 | 8 |
| `YamaEngine/Audio/MiniaudioBackend.cs` | 187 | 1 | 24 |
| `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 178 | 1 | 6 |
| `YamaEngine/Audio/AudioMixer.cs` | 153 | 12 | 46 |
| `YamaEngine/Audio/SoftwareAudioBackend.cs` | 140 | 1 | 15 |
| `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 118 | 1 | 4 |
| `YamaEngine/Audio/AudioSource.cs` | 97 | 2 | 13 |
| `YamaEngine/Audio/AudioDemo.cs` | 94 | 1 | 4 |

## 行数最高的十个文件

- `YamaEngine/Audio/AdvancedAudioEngine.cs` — 2771 行
- `YamaEngine/Audio/VorbisDecoder.cs` — 2389 行
- `YamaEngine/Audio/Mp3Decoder.cs` — 1753 行
- `YamaEngine/Audio/AudioDSPReal.cs` — 1725 行
- `YamaEngine/Audio/AudioAnalyzerSystem.cs` — 1722 行
- `YamaEngine/Audio/SoundAttenuationSystem.cs` — 1680 行
- `YamaEngine/Audio/AudioEffectsSystem.cs` — 1420 行
- `YamaEngine/Audio/AudioSynthReal.cs` — 1345 行
- `YamaEngine/Audio/AudioSpatialReal.cs` — 1158 行
- `YamaEngine/Audio/AudioEffectSystem.cs` — 1129 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 382 |
| `System.Numerics` | 197 |
| `YamaEngine.ECS` | 80 |
| `System.Threading` | 75 |
| `System.IO` | 59 |
| `YamaEngine.Assets.Importers` | 57 |
| `System.Text` | 35 |
| `YamaEngine.Physics` | 35 |
| `System.Runtime.InteropServices` | 34 |
| `System.Linq` | 32 |
| `System.Globalization` | 26 |
| `System.Threading.Tasks` | 21 |
| `System.Security.Cryptography` | 2 |
| `System.Collections.Concurrent` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 10 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Audio.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `HRTFData` | `class` | 11 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 56 |
| `DSPNode` | `class` | 8 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 174 |
| `ReverbEffect` | `class` | 8 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 213 |
| `EqualizerEffect` | `class` | 0 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 324 |
| `EQBand` | `class` | 6 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 326 |
| `EQFilterType` | `enum` | 6 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 337 |
| `CompressorEffect` | `class` | 9 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 450 |
| `DelayEffect` | `class` | 6 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 513 |
| `ChorusEffect` | `class` | 7 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 570 |
| `DSPChain` | `class` | 9 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 652 |
| `AdvancedAudioBus` | `class` | 17 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 701 |
| `AudioBusGraph` | `class` | 12 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 803 |
| `SoundClassEntry` | `class` | 12 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 996 |
| `SoundClassManager` | `class` | 11 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1062 |
| `AdvancedAudioMixer` | `class` | 4 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1137 |
| `AudioOcclusionCalculator` | `class` | 6 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1203 |
| `AudioReflectionSimulator` | `class` | 0 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1231 |
| `ReflectionSurface` | `struct` | 7 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1233 |
| `StreamingAudioSource` | `class` | 12 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1286 |
| `AudioCrossfader` | `class` | 0 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1360 |
| `FadeCurve` | `enum` | 9 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1362 |
| `AudioBackendType` | `enum` | 0 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1424 |
| `IAudioBackendAdvanced` | `interface` | 0 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1437 |
| `DummyAudioBackend` | `class` | 7 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1449 |
| `AdvancedAudioSourceComponent` | `struct` | 12 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1471 |
| `AdvancedAudioEngine` | `class` | 76 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 1515 |
| `SpatialAudioParams` | `struct` | 6 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2728 |
| `AdvancedAudioInstance` | `class` | 29 | `YamaEngine/Audio/AdvancedAudioEngine.cs` | 2739 |
| `MWAudioListener` | `class` | 11 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 30 |
| `MWSourceType` | `enum` | 0 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 87 |
| `MWAudio3DSource` | `class` | 28 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 102 |
| `MWOcclusionMaterial` | `enum` | 0 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 240 |
| `MWOcclusionResult` | `class` | 6 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 258 |
| `MWOcclusionMaterialFactors` | `class` | 1 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 277 |
| `MWAudioOcclusion` | `class` | 5 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 302 |
| `MWSpatialResult` | `class` | 8 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 372 |
| `MWAudio3DSpatializer` | `class` | 5 | `YamaEngine/Audio/Audio3DSpatialSystem.cs` | 396 |
| `WindowFunction` | `enum` | 0 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 59 |
| `WindowFunctions` | `class` | 2 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 77 |
| `PcmSampleUtils` | `class` | 3 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 163 |
| `FrequencyBand` | `enum` | 0 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 257 |
| `FrequencyBandInfo` | `class` | 1 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 278 |
| `BandAnalyzer` | `class` | 4 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 302 |
| `BeatDetector` | `class` | 11 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 374 |
| `OnsetDetector` | `class` | 6 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 536 |
| `PitchDetector` | `class` | 6 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 614 |
| `LoudnessAnalyzer` | `class` | 12 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 775 |
| `AudioFeatures` | `class` | 7 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1049 |
| `AudioFingerprinter` | `class` | 4 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1141 |
| `AudioAnalysisSnapshot` | `class` | 16 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1214 |
| `AudioAnalysisPipeline` | `class` | 20 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1272 |
| `AudioAnalyzerComponent` | `struct` | 5 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1553 |
| `AudioAnalyzerSystem` | `class` | 3 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1575 |
| `AudioAnalysisDebugger` | `class` | 7 | `YamaEngine/Audio/AudioAnalyzerSystem.cs` | 1637 |
| `AudioLoadType` | `enum` | 0 | `YamaEngine/Audio/AudioBankSystem.cs` | 22 |
| `AudioBankLoadState` | `enum` | 0 | `YamaEngine/Audio/AudioBankSystem.cs` | 37 |
| `MemoryPoolType` | `enum` | 0 | `YamaEngine/Audio/AudioBankSystem.cs` | 47 |
| `EvictionPolicy` | `enum` | 0 | `YamaEngine/Audio/AudioBankSystem.cs` | 56 |
| `SoundDefinition` | `class` | 16 | `YamaEngine/Audio/AudioBankSystem.cs` | 73 |
| `AudioMemoryPool` | `class` | 16 | `YamaEngine/Audio/AudioBankSystem.cs` | 129 |
| `AudioBank` | `class` | 13 | `YamaEngine/Audio/AudioBankSystem.cs` | 326 |
| `AudioBankReference` | `class` | 7 | `YamaEngine/Audio/AudioBankSystem.cs` | 381 |
| `AudioBankManager` | `class` | 17 | `YamaEngine/Audio/AudioBankSystem.cs` | 410 |
| `MWAudioBusType` | `enum` | 0 | `YamaEngine/Audio/AudioBusSystem.cs` | 29 |
| `MWTransitionCurve` | `enum` | 0 | `YamaEngine/Audio/AudioBusSystem.cs` | 54 |
| `MWEffectSlotType` | `enum` | 0 | `YamaEngine/Audio/AudioBusSystem.cs` | 70 |
| `MWAudioEffectSlot` | `class` | 7 | `YamaEngine/Audio/AudioBusSystem.cs` | 91 |
| `MWAudioSend` | `class` | 5 | `YamaEngine/Audio/AudioBusSystem.cs` | 154 |
| `MWAudioDucker` | `class` | 10 | `YamaEngine/Audio/AudioBusSystem.cs` | 176 |
| `MWAudioBus` | `class` | 23 | `YamaEngine/Audio/AudioBusSystem.cs` | 232 |
| `MWBusSnapshotEntry` | `class` | 4 | `YamaEngine/Audio/AudioBusSystem.cs` | 359 |
| `MWAudioBusSnapshot` | `class` | 9 | `YamaEngine/Audio/AudioBusSystem.cs` | 374 |
| `MWBusSnapshotTransition` | `class` | 13 | `YamaEngine/Audio/AudioBusSystem.cs` | 449 |
| `MWVirtualizationPolicy` | `enum` | 0 | `YamaEngine/Audio/AudioBusSystem.cs` | 532 |
| `MWVoiceVirtualization` | `class` | 13 | `YamaEngine/Audio/AudioBusSystem.cs` | 548 |
| `MWAudioMixer` | `class` | 17 | `YamaEngine/Audio/AudioBusSystem.cs` | 618 |
| `ConvolutionMethod` | `enum` | 0 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 17 |
| `BuiltInIRPreset` | `enum` | 0 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 30 |
| `ImpulseResponse` | `class` | 16 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 52 |
| `IRLoader` | `class` | 5 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 179 |
| `IRMixEntry` | `class` | 3 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 318 |
| `MultiIRMixer` | `class` | 3 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 331 |
| `IREditor` | `class` | 5 | `YamaEngine/Audio/AudioConvolutionReverbSystem.cs` | 407 |
| `AudioEngineState` | `enum` | 0 | `YamaEngine/Audio/AudioCoreSystem.cs` | 21 |
| `AudioVoiceState` | `enum` | 0 | `YamaEngine/Audio/AudioCoreSystem.cs` | 34 |
| `AudioDevice` | `class` | 9 | `YamaEngine/Audio/AudioCoreSystem.cs` | 47 |
| `AudioVoice` | `class` | 25 | `YamaEngine/Audio/AudioCoreSystem.cs` | 87 |
| `IAudioBackend` | `interface` | 0 | `YamaEngine/Audio/AudioCoreSystem.cs` | 233 |
| `OpenALBackend` | `class` | 10 | `YamaEngine/Audio/AudioCoreSystem.cs` | 264 |
| `XAudio2Backend` | `class` | 10 | `YamaEngine/Audio/AudioCoreSystem.cs` | 280 |
| `CoreAudioBackend` | `class` | 33 | `YamaEngine/Audio/AudioCoreSystem.cs` | 299 |
| `AudioBufferPool` | `class` | 8 | `YamaEngine/Audio/AudioCoreSystem.cs` | 546 |
| `AudioEngine` | `class` | 27 | `YamaEngine/Audio/AudioCoreSystem.cs` | 641 |
| `AudioDSP` | `class` | 22 | `YamaEngine/Audio/AudioDSP.cs` | 3 |
| `AudioSampleFormat` | `enum` | 0 | `YamaEngine/Audio/AudioDSPReal.cs` | 21 |
| `AudioFormatDescriptor` | `class` | 8 | `YamaEngine/Audio/AudioDSPReal.cs` | 34 |
| `AudioBuffer` | `class` | 19 | `YamaEngine/Audio/AudioDSPReal.cs` | 82 |
| `BiquadType` | `enum` | 0 | `YamaEngine/Audio/AudioDSPReal.cs` | 243 |
| `BiquadFilter` | `class` | 14 | `YamaEngine/Audio/AudioDSPReal.cs` | 260 |
| `OnePoleFilter` | `class` | 0 | `YamaEngine/Audio/AudioDSPReal.cs` | 463 |
| `OnePoleType` | `enum` | 5 | `YamaEngine/Audio/AudioDSPReal.cs` | 465 |
| `LinkwitzRileyFilter` | `class` | 8 | `YamaEngine/Audio/AudioDSPReal.cs` | 534 |
| `AllpassFilter` | `class` | 5 | `YamaEngine/Audio/AudioDSPReal.cs` | 602 |
| `CombFilter` | `class` | 6 | `YamaEngine/Audio/AudioDSPReal.cs` | 652 |
| `MovingAverageFilter` | `class` | 4 | `YamaEngine/Audio/AudioDSPReal.cs` | 711 |
| `WindowType` | `enum` | 0 | `YamaEngine/Audio/AudioDSPReal.cs` | 756 |
| `FFT` | `class` | 12 | `YamaEngine/Audio/AudioDSPReal.cs` | 769 |
| `SpectrumAnalyzer` | `class` | 13 | `YamaEngine/Audio/AudioDSPReal.cs` | 1005 |
| `DetectionMode` | `enum` | 0 | `YamaEngine/Audio/AudioDSPReal.cs` | 1204 |
| `Compressor` | `class` | 13 | `YamaEngine/Audio/AudioDSPReal.cs` | 1214 |
| `Expander` | `class` | 9 | `YamaEngine/Audio/AudioDSPReal.cs` | 1372 |
| `Limiter` | `class` | 0 | `YamaEngine/Audio/AudioDSPReal.cs` | 1454 |
| `LimitMode` | `enum` | 7 | `YamaEngine/Audio/AudioDSPReal.cs` | 1462 |
| `NoiseGate` | `class` | 9 | `YamaEngine/Audio/AudioDSPReal.cs` | 1547 |
| `TransientDesigner` | `class` | 6 | `YamaEngine/Audio/AudioDSPReal.cs` | 1638 |
| `WaveFormatTag` | `class` | 4 | `YamaEngine/Audio/AudioDecoderReal.cs` | 22 |
| `WavInfo` | `class` | 11 | `YamaEngine/Audio/AudioDecoderReal.cs` | 33 |
| `WavDecoder` | `class` | 7 | `YamaEngine/Audio/AudioDecoderReal.cs` | 68 |
| `ResampleQuality` | `enum` | 0 | `YamaEngine/Audio/AudioDecoderReal.cs` | 537 |
| `AudioStreamResampler` | `class` | 8 | `YamaEngine/Audio/AudioDecoderReal.cs` | 549 |
| `AudioDemo` | `class` | 4 | `YamaEngine/Audio/AudioDemo.cs` | 13 |
| `AudioEffect` | `class` | 13 | `YamaEngine/Audio/AudioEffectSystem.cs` | 18 |
| `FilterType` | `enum` | 0 | `YamaEngine/Audio/AudioEffectSystem.cs` | 70 |
| `QMode` | `enum` | 0 | `YamaEngine/Audio/AudioEffectSystem.cs` | 85 |
| `AudioFilter` | `class` | 10 | `YamaEngine/Audio/AudioEffectSystem.cs` | 97 |
| `EQBand` | `class` | 7 | `YamaEngine/Audio/AudioEffectSystem.cs` | 238 |
| `AudioEQ` | `class` | 6 | `YamaEngine/Audio/AudioEffectSystem.cs` | 269 |
| `AudioCompressor` | `class` | 11 | `YamaEngine/Audio/AudioEffectSystem.cs` | 317 |
| `AudioLimiter` | `class` | 6 | `YamaEngine/Audio/AudioEffectSystem.cs` | 412 |
| `ReverbType` | `enum` | 0 | `YamaEngine/Audio/AudioEffectSystem.cs` | 461 |
| `AudioReverb` | `class` | 12 | `YamaEngine/Audio/AudioEffectSystem.cs` | 469 |
| `AudioDelay` | `class` | 8 | `YamaEngine/Audio/AudioEffectSystem.cs` | 600 |
| `AudioChorus` | `class` | 7 | `YamaEngine/Audio/AudioEffectSystem.cs` | 676 |
| `AudioFlanger` | `class` | 7 | `YamaEngine/Audio/AudioEffectSystem.cs` | 749 |
| `AudioPhaser` | `class` | 7 | `YamaEngine/Audio/AudioEffectSystem.cs` | 811 |
| `DistortionType` | `enum` | 0 | `YamaEngine/Audio/AudioEffectSystem.cs` | 875 |
| `AudioDistortion` | `class` | 8 | `YamaEngine/Audio/AudioEffectSystem.cs` | 886 |
| `AudioPitchShifter` | `class` | 5 | `YamaEngine/Audio/AudioEffectSystem.cs` | 951 |
| `EffectChainMode` | `enum` | 0 | `YamaEngine/Audio/AudioEffectSystem.cs` | 1006 |
| `AudioEffectChain` | `class` | 15 | `YamaEngine/Audio/AudioEffectSystem.cs` | 1017 |
| `AudioEffectParameter` | `class` | 11 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 44 |
| `AudioEffect` | `class` | 14 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 115 |
| `BiquadFilter` | `class` | 0 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 198 |
| `FilterType` | `enum` | 3 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 205 |
| `CombFilter` | `class` | 5 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 272 |
| `AllpassFilter` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 299 |
| `ReverbEffect` | `class` | 0 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 329 |
| `ReverbMode` | `enum` | 5 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 331 |
| `EqualizerEffect` | `class` | 0 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 463 |
| `EQBand` | `class` | 11 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 466 |
| `CompressorEffect` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 536 |
| `LimiterEffect` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 605 |
| `DelayEffect` | `class` | 0 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 662 |
| `DelayMode` | `enum` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 664 |
| `ChorusEffect` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 746 |
| `FlangerEffect` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 818 |
| `DistortionEffect` | `class` | 0 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 886 |
| `DistortionMode` | `enum` | 2 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 888 |
| `PitchShiftEffect` | `class` | 0 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 939 |
| `PitchMode` | `enum` | 3 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 941 |
| `NoiseGateEffect` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 989 |
| `BitcrusherEffect` | `class` | 4 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1053 |
| `AudioSend` | `class` | 3 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1116 |
| `AudioEffectPreset` | `class` | 2 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1143 |
| `Entry` | `class` | 10 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1151 |
| `AudioDspSystem` | `class` | 18 | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1269 |
| `AudioEngineState` | `enum` | 0 | `YamaEngine/Audio/AudioEngineCore.cs` | 36 |
| `RolloffModel` | `enum` | 0 | `YamaEngine/Audio/AudioEngineCore.cs` | 55 |
| `StreamingBufferStrategy` | `enum` | 0 | `YamaEngine/Audio/AudioEngineCore.cs` | 70 |
| `AudioDevice` | `class` | 12 | `YamaEngine/Audio/AudioEngineCore.cs` | 87 |
| `DoubleStreamBuffer` | `class` | 8 | `YamaEngine/Audio/AudioEngineCore.cs` | 131 |
| `TripleStreamBuffer` | `class` | 6 | `YamaEngine/Audio/AudioEngineCore.cs` | 202 |
| `RingStreamBuffer` | `class` | 8 | `YamaEngine/Audio/AudioEngineCore.cs` | 266 |
| `IAudioDecoder` | `interface` | 0 | `YamaEngine/Audio/AudioEngineCore.cs` | 338 |
| `AudioDecodeInfo` | `class` | 6 | `YamaEngine/Audio/AudioEngineCore.cs` | 363 |
| `WavDecoder` | `class` | 7 | `YamaEngine/Audio/AudioEngineCore.cs` | 382 |
| `VorbisDecoder` | `class` | 7 | `YamaEngine/Audio/AudioEngineCore.cs` | 441 |
| `Mp3Decoder` | `class` | 7 | `YamaEngine/Audio/AudioEngineCore.cs` | 488 |
| `Audio3DSettings` | `class` | 9 | `YamaEngine/Audio/AudioEngineCore.cs` | 538 |
| `AudioEngineConfig` | `class` | 15 | `YamaEngine/Audio/AudioEngineCore.cs` | 615 |
| `AudioEngineCore` | `class` | 22 | `YamaEngine/Audio/AudioEngineCore.cs` | 657 |
| `AudioEventPlaybackMode` | `enum` | 0 | `YamaEngine/Audio/AudioEventSystem.cs` | 20 |
| `AudioEventPriority` | `enum` | 0 | `YamaEngine/Audio/AudioEventSystem.cs` | 37 |
| `AudioParameterType` | `enum` | 0 | `YamaEngine/Audio/AudioEventSystem.cs` | 51 |
| `AudioEventInstanceState` | `enum` | 0 | `YamaEngine/Audio/AudioEventSystem.cs` | 60 |
| `AudioEventParameter` | `class` | 9 | `YamaEngine/Audio/AudioEventSystem.cs` | 75 |
| `CurveInterpolationType` | `enum` | 0 | `YamaEngine/Audio/AudioEventSystem.cs` | 116 |
| `CurvePoint` | `struct` | 3 | `YamaEngine/Audio/AudioEventSystem.cs` | 130 |
| `AudioParameterCurve` | `class` | 9 | `YamaEngine/Audio/AudioEventSystem.cs` | 145 |
| `AudioSwitch` | `class` | 10 | `YamaEngine/Audio/AudioEventSystem.cs` | 222 |
| `AudioCueEntry` | `struct` | 5 | `YamaEngine/Audio/AudioEventSystem.cs` | 277 |
| `AudioCue` | `class` | 9 | `YamaEngine/Audio/AudioEventSystem.cs` | 298 |
| `AudioEvent3DProperties` | `class` | 7 | `YamaEngine/Audio/AudioEventSystem.cs` | 421 |
| `AudioEvent` | `class` | 18 | `YamaEngine/Audio/AudioEventSystem.cs` | 446 |
| `AudioEventInstance` | `class` | 29 | `YamaEngine/Audio/AudioEventSystem.cs` | 535 |
| `AudioEventManager` | `class` | 11 | `YamaEngine/Audio/AudioEventSystem.cs` | 761 |
| `AudioBusType` | `enum` | 0 | `YamaEngine/Audio/AudioMixer.cs` | 3 |
| `AudioCurveType` | `enum` | 0 | `YamaEngine/Audio/AudioMixer.cs` | 4 |
| `AudioFilterType` | `enum` | 0 | `YamaEngine/Audio/AudioMixer.cs` | 5 |
| `AudioChannel` | `enum` | 0 | `YamaEngine/Audio/AudioMixer.cs` | 6 |
| `AudioSpatialization` | `enum` | 0 | `YamaEngine/Audio/AudioMixer.cs` | 7 |
| `AudioCulling` | `enum` | 0 | `YamaEngine/Audio/AudioMixer.cs` | 8 |
| `AudioClipData` | `struct` | 5 | `YamaEngine/Audio/AudioMixer.cs` | 10 |
| `AudioSourceConfig` | `struct` | 11 | `YamaEngine/Audio/AudioMixer.cs` | 19 |
| `AudioSourceInstance` | `class` | 12 | `YamaEngine/Audio/AudioMixer.cs` | 34 |
| `Audio3DSpatializer` | `class` | 3 | `YamaEngine/Audio/AudioMixer.cs` | 56 |
| `StreamingAudioManager` | `class` | 5 | `YamaEngine/Audio/AudioMixer.cs` | 88 |
| `VoiceChatManager` | `class` | 10 | `YamaEngine/Audio/AudioMixer.cs` | 116 |
| `IAudioEffect` | `interface` | 0 | `YamaEngine/Audio/AudioMixerReal.cs` | 21 |
| `SendType` | `enum` | 0 | `YamaEngine/Audio/AudioMixerReal.cs` | 40 |
| `AudioSendReturn` | `class` | 5 | `YamaEngine/Audio/AudioMixerReal.cs` | 49 |
| `LevelMeter` | `class` | 12 | `YamaEngine/Audio/AudioMixerReal.cs` | 73 |
| `BusType` | `enum` | 0 | `YamaEngine/Audio/AudioMixerReal.cs` | 283 |
| `AudioMixerBus` | `class` | 16 | `YamaEngine/Audio/AudioMixerReal.cs` | 293 |
| `AudioMixerChannel` | `class` | 13 | `YamaEngine/Audio/AudioMixerReal.cs` | 413 |
| `PanLaw` | `enum` | 5 | `YamaEngine/Audio/AudioMixerReal.cs` | 434 |
| `AudioMixerReal` | `class` | 18 | `YamaEngine/Audio/AudioMixerReal.cs` | 565 |
| `BiquadEffectAdapter` | `class` | 5 | `YamaEngine/Audio/AudioMixerReal.cs` | 809 |
| `CompressorEffectAdapter` | `class` | 5 | `YamaEngine/Audio/AudioMixerReal.cs` | 847 |
| `ReverbEffectAdapter` | `class` | 5 | `YamaEngine/Audio/AudioMixerReal.cs` | 890 |
| `EffectInsertPoint` | `enum` | 0 | `YamaEngine/Audio/AudioMixerSystem.cs` | 21 |
| `AudioBusEffectSlot` | `class` | 6 | `YamaEngine/Audio/AudioMixerSystem.cs` | 30 |
| `AudioBus` | `class` | 41 | `YamaEngine/Audio/AudioMixerSystem.cs` | 56 |
| `MasterBus` | `class` | 9 | `YamaEngine/Audio/AudioMixerSystem.cs` | 252 |
| `AudioBusGroupType` | `enum` | 0 | `YamaEngine/Audio/AudioMixerSystem.cs` | 308 |
| `AudioBusGroup` | `class` | 5 | `YamaEngine/Audio/AudioMixerSystem.cs` | 320 |
| `SnapshotTransitionType` | `enum` | 0 | `YamaEngine/Audio/AudioMixerSystem.cs` | 372 |
| `MixerSnapshot` | `class` | 8 | `YamaEngine/Audio/AudioMixerSystem.cs` | 385 |
| `DuckState` | `enum` | 0 | `YamaEngine/Audio/AudioMixerSystem.cs` | 443 |
| `AudioDucker` | `class` | 13 | `YamaEngine/Audio/AudioMixerSystem.cs` | 452 |
| `VUMeter` | `class` | 7 | `YamaEngine/Audio/AudioMixerSystem.cs` | 563 |
| `AudioMixer` | `class` | 17 | `YamaEngine/Audio/AudioMixerSystem.cs` | 622 |
| `MWAudioSoundType` | `enum` | 0 | `YamaEngine/Audio/AudioSoundSystem.cs` | 28 |
| `MWAudioSoundMode` | `enum` | 0 | `YamaEngine/Audio/AudioSoundSystem.cs` | 45 |
| `MWCurveType` | `enum` | 0 | `YamaEngine/Audio/AudioSoundSystem.cs` | 60 |
| `MWDistanceCurve` | `class` | 5 | `YamaEngine/Audio/AudioSoundSystem.cs` | 76 |
| `MWConeSettings` | `class` | 4 | `YamaEngine/Audio/AudioSoundSystem.cs` | 164 |
| `MWAudio3DProperties` | `class` | 10 | `YamaEngine/Audio/AudioSoundSystem.cs` | 186 |
| `MWAudioSound` | `class` | 28 | `YamaEngine/Audio/AudioSoundSystem.cs` | 234 |
| `MWAudioSoundRegistry` | `class` | 7 | `YamaEngine/Audio/AudioSoundSystem.cs` | 326 |
| `MWPreloadStrategy` | `enum` | 0 | `YamaEngine/Audio/AudioSoundSystem.cs` | 405 |
| `MWPreloadEntry` | `class` | 5 | `YamaEngine/Audio/AudioSoundSystem.cs` | 418 |
| `MWPreloadPool` | `class` | 9 | `YamaEngine/Audio/AudioSoundSystem.cs` | 435 |
| `AudioSource` | `class` | 8 | `YamaEngine/Audio/AudioSource.cs` | 14 |
| `AudioSampleClip` | `class` | 5 | `YamaEngine/Audio/AudioSource.cs` | 89 |
| `HRTFConvolver` | `class` | 5 | `YamaEngine/Audio/AudioSpatialReal.cs` | 25 |
| `DistanceAttenuation` | `class` | 7 | `YamaEngine/Audio/AudioSpatialReal.cs` | 219 |
| `DopplerEffectReal` | `class` | 7 | `YamaEngine/Audio/AudioSpatialReal.cs` | 297 |
| `AirAbsorption` | `class` | 8 | `YamaEngine/Audio/AudioSpatialReal.cs` | 388 |
| `AudioOcclusion` | `class` | 8 | `YamaEngine/Audio/AudioSpatialReal.cs` | 454 |
| `ConvolutionReverb` | `class` | 6 | `YamaEngine/Audio/AudioSpatialReal.cs` | 520 |
| `AlgorithmicReverb` | `class` | 11 | `YamaEngine/Audio/AudioSpatialReal.cs` | 685 |
| `ChannelConfiguration` | `enum` | 0 | `YamaEngine/Audio/AudioSpatialReal.cs` | 863 |
| `ChannelMapper` | `class` | 14 | `YamaEngine/Audio/AudioSpatialReal.cs` | 876 |
| `SpatialAudioProcessor` | `class` | 13 | `YamaEngine/Audio/AudioSpatialReal.cs` | 1005 |
| `DistanceAttenuationModel` | `enum` | 0 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 19 |
| `HRTFMode` | `enum` | 0 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 32 |
| `AudioPropagationType` | `enum` | 0 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 44 |
| `Audio3DSettings` | `class` | 12 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 61 |
| `AudioListener` | `class` | 15 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 124 |
| `AudioObstruction` | `class` | 6 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 197 |
| `AudioOcclusionSystem` | `class` | 7 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 227 |
| `AudioReverbPreset` | `class` | 26 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 285 |
| `ReverbZoneShape` | `enum` | 0 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 389 |
| `AudioReverbZone` | `class` | 13 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 396 |
| `DopplerEffect` | `class` | 3 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 481 |
| `AudioPropagationPath` | `class` | 6 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 517 |
| `AudioPropagation` | `class` | 6 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 539 |
| `SpatializationResult` | `class` | 18 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 607 |
| `AudioSpatializer` | `class` | 5 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 654 |
| `AudioReverbZoneManager` | `class` | 5 | `YamaEngine/Audio/AudioSpatialSystem.cs` | 738 |
| `StreamingBufferStrategy` | `enum` | 0 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 22 |
| `StreamSourceType` | `enum` | 0 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 33 |
| `StreamState` | `enum` | 0 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 41 |
| `NetworkStreamProtocol` | `enum` | 0 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 53 |
| `RingBuffer` | `class` | 9 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 65 |
| `AudioStream` | `class` | 15 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 143 |
| `FileStreamAudio` | `class` | 9 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 199 |
| `NetworkStreamAudio` | `class` | 12 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 315 |
| `MemoryStreamAudio` | `class` | 9 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 400 |
| `StreamDecodeTask` | `class` | 5 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 483 |
| `AudioStreamingManager` | `class` | 11 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 502 |
| `SeamlessLoop` | `class` | 10 | `YamaEngine/Audio/AudioStreamingSystem.cs` | 649 |
| `SyncMarkerType` | `enum` | 0 | `YamaEngine/Audio/AudioSyncSystem.cs` | 18 |
| `MIDIClockMode` | `enum` | 0 | `YamaEngine/Audio/AudioSyncSystem.cs` | 32 |
| `SMPTEFormat` | `enum` | 0 | `YamaEngine/Audio/AudioSyncSystem.cs` | 40 |
| `AudioSyncMarker` | `class` | 13 | `YamaEngine/Audio/AudioSyncSystem.cs` | 59 |
| `AudioBeatTracker` | `class` | 21 | `YamaEngine/Audio/AudioSyncSystem.cs` | 113 |
| `TempoChangeEvent` | `class` | 4 | `YamaEngine/Audio/AudioSyncSystem.cs` | 252 |
| `AudioTempoMap` | `class` | 8 | `YamaEngine/Audio/AudioSyncSystem.cs` | 268 |
| `TimelineEvent` | `class` | 5 | `YamaEngine/Audio/AudioSyncSystem.cs` | 357 |
| `AudioTimeline` | `class` | 13 | `YamaEngine/Audio/AudioSyncSystem.cs` | 376 |
| `SyncCallbackType` | `enum` | 0 | `YamaEngine/Audio/AudioSyncSystem.cs` | 484 |
| `SyncCallbackEntry` | `class` | 5 | `YamaEngine/Audio/AudioSyncSystem.cs` | 495 |
| `AudioSyncCallbackManager` | `class` | 4 | `YamaEngine/Audio/AudioSyncSystem.cs` | 514 |
| `MIDISync` | `class` | 15 | `YamaEngine/Audio/AudioSyncSystem.cs` | 567 |
| `SMPTETimeCode` | `struct` | 12 | `YamaEngine/Audio/AudioSyncSystem.cs` | 652 |
| `SMPTEClock` | `class` | 8 | `YamaEngine/Audio/AudioSyncSystem.cs` | 717 |
| `OscillatorType` | `enum` | 0 | `YamaEngine/Audio/AudioSynthReal.cs` | 21 |
| `Oscillator` | `class` | 12 | `YamaEngine/Audio/AudioSynthReal.cs` | 45 |
| `EnvelopeState` | `enum` | 0 | `YamaEngine/Audio/AudioSynthReal.cs` | 249 |
| `ADSR_Envelope` | `class` | 17 | `YamaEngine/Audio/AudioSynthReal.cs` | 263 |
| `LFOWaveform` | `enum` | 0 | `YamaEngine/Audio/AudioSynthReal.cs` | 436 |
| `LFO` | `class` | 10 | `YamaEngine/Audio/AudioSynthReal.cs` | 449 |
| `VCF` | `class` | 0 | `YamaEngine/Audio/AudioSynthReal.cs` | 574 |
| `FilterMode` | `enum` | 11 | `YamaEngine/Audio/AudioSynthReal.cs` | 576 |
| `SynthVoice` | `class` | 16 | `YamaEngine/Audio/AudioSynthReal.cs` | 703 |
| `SynthPatch` | `class` | 14 | `YamaEngine/Audio/AudioSynthReal.cs` | 830 |
| `Synthesizer` | `class` | 15 | `YamaEngine/Audio/AudioSynthReal.cs` | 867 |
| `Grain` | `class` | 10 | `YamaEngine/Audio/AudioSynthReal.cs` | 1101 |
| `GranularSynth` | `class` | 18 | `YamaEngine/Audio/AudioSynthReal.cs` | 1125 |
| `AudioType` | `enum` | 0 | `YamaEngine/Audio/AudioSystem.cs` | 7 |
| `AudioState` | `enum` | 0 | `YamaEngine/Audio/AudioSystem.cs` | 16 |
| `AudioClip` | `class` | 13 | `YamaEngine/Audio/AudioSystem.cs` | 25 |
| `AudioInstance` | `class` | 20 | `YamaEngine/Audio/AudioSystem.cs` | 48 |
| `AudioBusState` | `class` | 7 | `YamaEngine/Audio/AudioSystem.cs` | 73 |
| `AudioSystem` | `class` | 34 | `YamaEngine/Audio/AudioSystem.cs` | 85 |
| `FMODNative` | `class` | 17 | `YamaEngine/Audio/FMODAudioSystem.cs` | 21 |
| `FMOD_3D_ATTRIBUTES` | `struct` | 4 | `YamaEngine/Audio/FMODAudioSystem.cs` | 132 |
| `FMODAudioClip` | `class` | 8 | `YamaEngine/Audio/FMODAudioSystem.cs` | 141 |
| `FMODAudioInstance` | `class` | 17 | `YamaEngine/Audio/FMODAudioSystem.cs` | 155 |
| `FMODBus` | `class` | 8 | `YamaEngine/Audio/FMODAudioSystem.cs` | 199 |
| `FMODBank` | `class` | 4 | `YamaEngine/Audio/FMODAudioSystem.cs` | 220 |
| `FMODAudioSystem` | `class` | 32 | `YamaEngine/Audio/FMODAudioSystem.cs` | 231 |
| `FlacDecoder` | `class` | 2 | `YamaEngine/Audio/FlacDecoder.cs` | 22 |
| `FlacInfo` | `class` | 23 | `YamaEngine/Audio/FlacDecoder.cs` | 37 |
| `MetaSoundPinType` | `enum` | 0 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 21 |
| `MetaSoundNodeKind` | `enum` | 0 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 31 |
| `MetaSoundPinConnection` | `class` | 3 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 52 |
| `MetaSoundPin` | `class` | 5 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 65 |
| `MetaSoundParameter` | `class` | 5 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 83 |
| `MetaSoundNode` | `class` | 9 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 100 |
| `MetaSoundNodeState` | `class` | 11 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 269 |
| `MetaSoundGraph` | `class` | 9 | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 298 |
| `MetaSoundPresets` | `class` | 4 | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 8 |
| `MetaSoundGraphInstance` | `class` | 14 | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 14 |
| `MetaSoundRuntime` | `class` | 2 | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 110 |
| `MetaSoundVoice` | `class` | 7 | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 308 |
| `MetaSoundWav` | `class` | 1 | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 381 |
| `MetaSoundTests` | `class` | 6 | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 13 |
| `MiniaudioBackend` | `class` | 24 | `YamaEngine/Audio/MiniaudioBackend.cs` | 11 |
| `Mp3Decoder` | `class` | 0 | `YamaEngine/Audio/Mp3Decoder.cs` | 22 |
| `MpegVersion` | `enum` | 0 | `YamaEngine/Audio/Mp3Decoder.cs` | 41 |
| `MpegLayer` | `enum` | 0 | `YamaEngine/Audio/Mp3Decoder.cs` | 42 |
| `Mp3Info` | `class` | 14 | `YamaEngine/Audio/Mp3Decoder.cs` | 47 |
| `FrameInfo` | `class` | 29 | `YamaEngine/Audio/Mp3Decoder.cs` | 69 |
| `Mp3Tables` | `class` | 0 | `YamaEngine/Audio/Mp3Tables.cs` | 9 |
| `OpenALSoftBackend` | `class` | 8 | `YamaEngine/Audio/OpenALSoftBackend.cs` | 22 |
| `SoftwareAudioBackend` | `class` | 15 | `YamaEngine/Audio/SoftwareAudioBackend.cs` | 21 |
| `AttenuationModel` | `enum` | 0 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 52 |
| `AttenuationShape` | `enum` | 0 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 77 |
| `ConcurrencyResolution` | `enum` | 0 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 90 |
| `SoundCueNodeType` | `enum` | 0 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 101 |
| `AttenuationKeyframe` | `struct` | 3 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 119 |
| `AttenuationCurve` | `class` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 132 |
| `ConeSettings` | `struct` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 182 |
| `SoundAttenuationSettings` | `class` | 27 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 203 |
| `SoundAttenuationComponent` | `struct` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 440 |
| `SoundClass` | `class` | 11 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 466 |
| `SoundClassTree` | `class` | 15 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 486 |
| `SoundMixClassOverride` | `struct` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 602 |
| `SoundMix` | `class` | 7 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 620 |
| `ActiveMixState` | `class` | 6 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 635 |
| `SoundMixManager` | `class` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 649 |
| `SoundConcurrency` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 753 |
| `ConcurrencyEntry` | `class` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 761 |
| `SoundConcurrencyManager` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 771 |
| `InstanceSpatialState` | `class` | 20 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 871 |
| `VoiceVirtualizationSystem` | `class` | 3 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 899 |
| `SoundAttenuator` | `class` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 984 |
| `SoundCueResult` | `class` | 9 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1154 |
| `SoundCueNode` | `class` | 2 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1167 |
| `WavePlayerNode` | `class` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1173 |
| `RandomNode` | `class` | 3 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1186 |
| `LoopNode` | `class` | 3 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1199 |
| `DelayNode` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1211 |
| `ModulatorNode` | `class` | 5 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1225 |
| `AttenuationNode` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1243 |
| `ConcurrencyNode` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1258 |
| `ClassNode` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1272 |
| `MixerNode` | `class` | 3 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1286 |
| `SoundCue` | `class` | 4 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1305 |
| `SoundCuePlayer` | `class` | 2 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1325 |
| `SoundAttenuationSystem` | `class` | 18 | `YamaEngine/Audio/SoundAttenuationSystem.cs` | 1355 |
| `VorbisDecoder` | `class` | 2 | `YamaEngine/Audio/VorbisDecoder.cs` | 23 |
| `VorbisInfo` | `class` | 27 | `YamaEngine/Audio/VorbisDecoder.cs` | 35 |
| `VorbisCodebook` | `class` | 36 | `YamaEngine/Audio/VorbisDecoder.cs` | 333 |
| `MdctLookup` | `class` | 10 | `YamaEngine/Audio/VorbisDecoder.cs` | 1421 |
| `WasapiAudioOutput` | `class` | 17 | `YamaEngine/Audio/WasapiAudioOutput.cs` | 22 |
| `WwiseNative` | `class` | 7 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 21 |
| `AkTransform` | `struct` | 5 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 101 |
| `WwiseActionType` | `enum` | 0 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 129 |
| `WwiseFadeCurve` | `enum` | 0 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 137 |
| `WwisePreparationType` | `enum` | 0 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 148 |
| `WwiseBank` | `class` | 7 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 155 |
| `WwiseEvent` | `class` | 6 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 189 |
| `WwiseRTPC` | `class` | 5 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 220 |
| `WwiseSwitch` | `class` | 5 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 250 |
| `WwiseState` | `class` | 5 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 272 |
| `WwiseBus` | `class` | 7 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 295 |
| `WwiseAudioSource` | `class` | 17 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 330 |
| `WwiseAudioListener` | `class` | 9 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 394 |
| `WwiseAudioSystem` | `class` | 23 | `YamaEngine/Audio/WwiseAudioSystem.cs` | 422 |
