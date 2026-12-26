# 签名倒排索引 · `YamaEngine.Audio.Effects`

> 119 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 119 |
| 不同成员名 | 72 |
| 涉及类型 | 20 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddAutomationPoint` | `AudioEffectParameter` | `void AddAutomationPoint(float time, float value)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 72 |
| `AddBand` | `EQBand` | `EQBand AddBand(BiquadFilter.FilterType type, float freq, float gainDb = 0f, float q = 0.707f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 483 |
| `AddParam` | `AudioEffect` | `AudioEffectParameter AddParam(string name, float value, float min = 0f, float max = 1f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 132 |
| `AddSend` | `AudioDspSystem` | `void AddSend(string fromBus, string toBus, float level = 1f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1318 |
| `AllpassFilter` | `AllpassFilter` | `AllpassFilter(int delaySamples)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 305 |
| `ApplyMix` | `AudioEffect` | `void ApplyMix(float[] buffer, float[] wet, int frameCount, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 168 |
| `ApplyTo` | `Entry` | `void ApplyTo(AudioEffectChain chain)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1178 |
| `Attach` | `AudioDspSystem` | `void Attach(AudioSystem audioEngine)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1301 |
| `AudioDspSystem` | `AudioDspSystem` | `AudioDspSystem()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1288 |
| `AudioEffect` | `AudioEffect` | `AudioEffect(string name)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 129 |
| `AudioEffectParameter` | `AudioEffectParameter` | `AudioEffectParameter(string name, float value, float min = 0f, float max = 1f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 62 |
| `AudioEngine` | `AudioDspSystem` | `AudioSystem? AudioEngine` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1272 |
| `AudioSend` | `AudioSend` | `AudioSend(AudioBus target, float level = 1f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1123 |
| `BitcrusherEffect` | `BitcrusherEffect` | `BitcrusherEffect() : base("Bitcrusher")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1058 |
| `BufferFrames` | `AudioDspSystem` | `int BufferFrames = 512` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1278 |
| `CaptureFrom` | `Entry` | `void CaptureFrom(AudioEffectChain chain)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1160 |
| `Channels` | `AudioDspSystem` | `int Channels = 2` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1276 |
| `ChorusEffect` | `ChorusEffect` | `ChorusEffect() : base("Chorus")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 753 |
| `ClearAutomation` | `AudioEffectParameter` | `void ClearAutomation()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 79 |
| `CombFilter` | `CombFilter` | `CombFilter(int delaySamples)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 280 |
| `CompressorEffect` | `CompressorEffect` | `CompressorEffect() : base("Compressor")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 540 |
| `CreateBus` | `AudioDspSystem` | `AudioBus CreateBus(string name, AudioBus? output = null)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1308 |
| `CurrentTime` | `AudioDspSystem` | `float CurrentTime` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1286 |
| `CurrentTime` | `AudioEffect` | `float CurrentTime` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 127 |
| `DefaultValue` | `AudioEffectParameter` | `float DefaultValue = 0f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 55 |
| `DelayEffect` | `DelayMode` | `DelayEffect() : base("Delay")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 670 |
| `Deserialize` | `Entry` | `static AudioEffectPreset Deserialize(string text)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1224 |
| `DistortionEffect` | `DistortionMode` | `DistortionEffect() : base("Distortion")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 890 |
| `EffectName` | `Entry` | `string EffectName = ""` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1154 |
| `EffectType` | `Entry` | `string EffectType = ""` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1153 |
| `Enabled` | `AudioEffect` | `new bool Enabled = true` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 120 |
| `Enabled` | `EQBand` | `bool Enabled = true` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 472 |
| `EqualizerEffect` | `EQBand` | `EqualizerEffect() : base("Equalizer")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 480 |
| `Evaluate` | `AudioEffectParameter` | `float Evaluate(float t)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 82 |
| `FlangerEffect` | `FlangerEffect` | `FlangerEffect() : base("Flanger")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 825 |
| `Frequency` | `EQBand` | `float Frequency = 1000f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 469 |
| `Gain` | `EQBand` | `float Gain = 0f;     // dB（峰值/架用）` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 470 |
| `GetParameter` | `AudioEffect` | `AudioEffectParameter? GetParameter(string name)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 149 |
| `IsAutomated` | `AudioEffectParameter` | `bool IsAutomated` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 57 |
| `Level` | `AudioSend` | `float Level = 1f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1121 |
| `LimiterEffect` | `LimiterEffect` | `LimiterEffect() : base("Limiter")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 609 |
| `Load` | `Entry` | `static AudioEffectPreset Load(string path)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1254 |
| `MasterBus` | `AudioDspSystem` | `AudioBus MasterBus` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1283 |
| `MaxValue` | `AudioEffectParameter` | `float MaxValue = 1f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 53 |
| `MinValue` | `AudioEffectParameter` | `float MinValue = 0f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 51 |
| `Mix` | `AudioEffect` | `new float Mix = 1f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 122 |
| `Mix` | `Entry` | `float Mix = 1f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1155 |
| `Name` | `AudioEffect` | `new string Name` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 118 |
| `Name` | `AudioEffectParameter` | `string Name` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 47 |
| `Name` | `AudioEffectPreset` | `string Name = "Preset"` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1146 |
| `NoiseGateEffect` | `NoiseGateEffect` | `NoiseGateEffect() : base("NoiseGate")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 994 |
| `P` | `AudioEffect` | `float P(string name)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 140 |
| `PitchShiftEffect` | `PitchMode` | `PitchShiftEffect() : base("PitchShift")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 947 |
| `Prepare` | `AudioEffect` | `virtual void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 162 |
| `Prepare` | `BitcrusherEffect` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1065 |
| `Prepare` | `ChorusEffect` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 761 |
| `Prepare` | `CompressorEffect` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 550 |
| `Prepare` | `DelayMode` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 679 |
| `Prepare` | `EQBand` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 490 |
| `Prepare` | `FlangerEffect` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 833 |
| `Prepare` | `LimiterEffect` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 616 |
| `Prepare` | `NoiseGateEffect` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1003 |
| `Prepare` | `PitchMode` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 955 |
| `Prepare` | `ReverbMode` | `override void Prepare(int sampleRate, int channels)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 358 |
| `PrepareAll` | `AudioDspSystem` | `void PrepareAll()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1343 |
| `Process` | `AllpassFilter` | `float Process(float input)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 309 |
| `Process` | `AudioDspSystem` | `float[] Process(float deltaTime)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1361 |
| `Process` | `AudioEffect` | `abstract void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 159 |
| `Process` | `BitcrusherEffect` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1071 |
| `Process` | `ChorusEffect` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 770 |
| `Process` | `CombFilter` | `float Process(float input)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 285 |
| `Process` | `CompressorEffect` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 554 |
| `Process` | `DelayMode` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 692 |
| `Process` | `DistortionMode` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 898 |
| `Process` | `EQBand` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 509 |
| `Process` | `FilterType` | `float Process(float x)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 260 |
| `Process` | `FlangerEffect` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 842 |
| `Process` | `LimiterEffect` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 618 |
| `Process` | `NoiseGateEffect` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1010 |
| `Process` | `PitchMode` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 960 |
| `Process` | `ReverbMode` | `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 388 |
| `Q` | `EQBand` | `float Q = 0.707f` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 471 |
| `Reset` | `AllpassFilter` | `void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 317 |
| `Reset` | `AudioEffect` | `virtual void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 165 |
| `Reset` | `BitcrusherEffect` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1102 |
| `Reset` | `ChorusEffect` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 810 |
| `Reset` | `CombFilter` | `void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 295 |
| `Reset` | `CompressorEffect` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 552 |
| `Reset` | `DelayMode` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 687 |
| `Reset` | `EQBand` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 527 |
| `Reset` | `FilterType` | `void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 268 |
| `Reset` | `FlangerEffect` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 878 |
| `Reset` | `LimiterEffect` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 656 |
| `Reset` | `NoiseGateEffect` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1045 |
| `Reset` | `ReverbMode` | `override void Reset()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 380 |
| `ResetAll` | `AudioDspSystem` | `void ResetAll()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1349 |
| `ReverbEffect` | `ReverbMode` | `ReverbEffect() : base("Reverb")` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 346 |
| `SampleRate` | `AudioDspSystem` | `int SampleRate = 48000` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1274 |
| `Save` | `Entry` | `void Save(string path)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1251 |
| `Serialize` | `Entry` | `string Serialize()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1210 |
| `Set` | `FilterType` | `void Set(FilterType type, float frequency, float sampleRate, float q = 0.707f, float gainDb = 0f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 208 |
| `SetBusMuted` | `AudioDspSystem` | `void SetBusMuted(string name, bool muted)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1331 |
| `SetBusSolo` | `AudioDspSystem` | `void SetBusSolo(string name, bool solo)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1337 |
| `SetBusVolume` | `AudioDspSystem` | `void SetBusVolume(string name, float volume)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1325 |
| `SetDamping` | `CombFilter` | `void SetDamping(float d)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 283 |
| `SetFeedback` | `AllpassFilter` | `void SetFeedback(float f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 307 |
| `SetFeedback` | `CombFilter` | `void SetFeedback(float f)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 282 |
| `SetImpulseResponse` | `ReverbMode` | `void SetImpulseResponse(float[] ir)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 356 |
| `SetParameter` | `AudioEffect` | `void SetParameter(string name, float value)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 143 |
| `SetValue` | `AudioEffectParameter` | `void SetValue(float v)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 69 |
| `Target` | `AudioSend` | `AudioBus Target` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1119 |
| `Type` | `EQBand` | `BiquadFilter.FilterType Type = BiquadFilter.FilterType.Peak` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 468 |
| `Update` | `AudioDspSystem` | `void Update(float deltaTime)` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1418 |
| `Value` | `AudioEffectParameter` | `float Value` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 49 |
| `new` | `AudioDspSystem` | `readonly Dictionary<string, AudioBus> Buses = new()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1281 |
| `new` | `AudioEffect` | `new readonly Dictionary<string, AudioEffectParameter> Parameters = new()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 124 |
| `new` | `AudioEffectPreset` | `readonly List<Entry> Entries = new()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1148 |
| `new` | `EQBand` | `readonly List<EQBand> Bands = new()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 476 |
| `new` | `Entry` | `readonly Dictionary<string, float> Parameters = new()` | `YamaEngine/Audio/AudioEffectsSystem.cs` | 1156 |
