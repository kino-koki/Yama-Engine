# 签名倒排索引 · `YamaEngine.Audio.MetaSounds`

> 76 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 76 |
| 不同成员名 | 71 |
| 涉及类型 | 12 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Add` | `MetaSoundGraph` | `MetaSoundNode Add(MetaSoundNodeKind kind)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 306 |
| `AddParameter` | `MetaSoundGraph` | `MetaSoundGraph AddParameter(string name, MetaSoundNode target, string inputName, float defaultValue)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 337 |
| `BeginBlock` | `MetaSoundGraphInstance` | `void BeginBlock()` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 85 |
| `Clone` | `MetaSoundGraph` | `MetaSoundGraph Clone()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 346 |
| `Clone` | `MetaSoundNode` | `MetaSoundNode Clone()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 244 |
| `Compute` | `MetaSoundRuntime` | `static float Compute(MetaSoundGraphInstance inst, MetaSoundNode node, MetaSoundNodeState s, int outIdx, int i)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 112 |
| `Connect` | `MetaSoundGraph` | `MetaSoundGraph Connect(MetaSoundNode from, int outputIndex, MetaSoundNode to, int inputIndex)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 319 |
| `Connect` | `MetaSoundGraph` | `MetaSoundGraph Connect(MetaSoundNode from, MetaSoundNode to, string inputName)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 329 |
| `Connection` | `MetaSoundPin` | `MetaSoundPinConnection Connection` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 71 |
| `Create` | `MetaSoundNode` | `static MetaSoundNode Create(MetaSoundNodeKind kind)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 123 |
| `DefaultValue` | `MetaSoundParameter` | `float DefaultValue` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 86 |
| `DefaultValue` | `MetaSoundPin` | `float DefaultValue` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 69 |
| `DelayPos` | `MetaSoundNodeState` | `int DelayPos` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 278 |
| `EnsureDelay` | `MetaSoundNodeState` | `void EnsureDelay(int length)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 282 |
| `EnvTimer` | `MetaSoundNodeState` | `float EnvTimer` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 275 |
| `EnvValue` | `MetaSoundNodeState` | `float EnvValue` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 274 |
| `Eval` | `MetaSoundGraphInstance` | `float Eval(MetaSoundNode node, int outIdx, int i)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 95 |
| `EvaluateTrigger` | `MetaSoundRuntime` | `static bool EvaluateTrigger(MetaSoundGraphInstance inst, MetaSoundNode node, int outIdx, int i)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 288 |
| `FilterSweep` | `MetaSoundPresets` | `static MetaSoundGraph FilterSweep()` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 84 |
| `FloatParams` | `MetaSoundNode` | `Dictionary<string, float> FloatParams = new Dictionary<string, float>()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 110 |
| `ForceTrigger` | `MetaSoundGraphInstance` | `bool ForceTrigger` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 23 |
| `GlobalSample` | `MetaSoundGraphInstance` | `long GlobalSample` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 21 |
| `Graph` | `MetaSoundGraphInstance` | `MetaSoundGraph Graph` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 16 |
| `IndexOfInput` | `MetaSoundNode` | `int IndexOfInput(string name)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 112 |
| `Inputs` | `MetaSoundNode` | `List<MetaSoundPin> Inputs = new List<MetaSoundPin>()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 104 |
| `Instance` | `MetaSoundVoice` | `MetaSoundGraphInstance Instance` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 310 |
| `IntParams` | `MetaSoundNode` | `Dictionary<string, int> IntParams = new Dictionary<string, int>()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 108 |
| `IsConnected` | `MetaSoundPin` | `bool IsConnected` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 73 |
| `IsTriggered` | `MetaSoundGraphInstance` | `bool IsTriggered(MetaSoundNode node, int outIdx, int i)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 105 |
| `Kind` | `MetaSoundNode` | `MetaSoundNodeKind Kind` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 103 |
| `Loop` | `MetaSoundVoice` | `bool Loop = true` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 312 |
| `MetaSoundGraphInstance` | `MetaSoundGraphInstance` | `MetaSoundGraphInstance(MetaSoundGraph graph, double sampleRate = 48000.0)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 30 |
| `MetaSoundParameter` | `MetaSoundParameter` | `MetaSoundParameter(string name, float defaultValue, string targetNodeId, int targetInputIndex)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 90 |
| `MetaSoundPin` | `MetaSoundPin` | `MetaSoundPin(MetaSoundPinType type, float defaultValue = 0f)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 75 |
| `MetaSoundPinConnection` | `MetaSoundPinConnection` | `MetaSoundPinConnection(string nodeId, int outputIndex)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 57 |
| `MetaSoundVoice` | `MetaSoundVoice` | `MetaSoundVoice(MetaSoundGraph graph, double sampleRate = 48000.0)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 314 |
| `Name` | `MetaSoundParameter` | `string Name` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 85 |
| `NewGuid` | `MetaSoundNode` | `string Id = Guid.NewGuid().ToString()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 102 |
| `NodeId` | `MetaSoundPinConnection` | `string NodeId` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 54 |
| `Nodes` | `MetaSoundGraph` | `List<MetaSoundNode> Nodes = new List<MetaSoundNode>()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 300 |
| `Nodes` | `MetaSoundGraphInstance` | `Dictionary<string, MetaSoundNode> Nodes = new Dictionary<string, MetaSoundNode>()` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 17 |
| `NoisePerc` | `MetaSoundPresets` | `static MetaSoundGraph NoisePerc()` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 62 |
| `OutputIndex` | `MetaSoundPinConnection` | `int OutputIndex` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 55 |
| `OutputNode` | `MetaSoundGraphInstance` | `MetaSoundNode OutputNode` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 19 |
| `OutputNodeId` | `MetaSoundGraph` | `string OutputNodeId` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 302 |
| `Outputs` | `MetaSoundNode` | `List<MetaSoundPinType> Outputs = new List<MetaSoundPinType>()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 105 |
| `Parameters` | `MetaSoundGraph` | `List<MetaSoundParameter> Parameters = new List<MetaSoundParameter>()` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 301 |
| `Pluck` | `MetaSoundPresets` | `static MetaSoundGraph Pluck()` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 35 |
| `PrevTrig` | `MetaSoundNodeState` | `bool PrevTrig` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 276 |
| `ReadInput` | `MetaSoundGraphInstance` | `float ReadInput(MetaSoundNode node, int inputIndex, int i)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 87 |
| `ReadSamples` | `MetaSoundVoice` | `bool ReadSamples(float[] outputBuffer, int frames, int channels)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 324 |
| `RenderInto` | `MetaSoundVoice` | `bool RenderInto(float[] outputBuffer, int frameOffset, int frames, int channels)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 327 |
| `RenderToClip` | `MetaSoundVoice` | `AudioSampleClip RenderToClip(float durationSec, int channels = 1)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 357 |
| `RunAll` | `MetaSoundTests` | `static bool RunAll(string outDir = null)` | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 163 |
| `SampleRate` | `MetaSoundGraphInstance` | `double SampleRate = 48000.0` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 20 |
| `SampleRate` | `MetaSoundVoice` | `float SampleRate` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 311 |
| `SetOutput` | `MetaSoundGraph` | `MetaSoundGraph SetOutput(MetaSoundNode outputNode)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 313 |
| `SetParameter` | `MetaSoundGraphInstance` | `void SetParameter(string name, float value)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 58 |
| `States` | `MetaSoundGraphInstance` | `Dictionary<string, MetaSoundNodeState> States = new Dictionary<string, MetaSoundNodeState>()` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 18 |
| `SubBass` | `MetaSoundPresets` | `static MetaSoundGraph SubBass()` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` | 11 |
| `TargetInputIndex` | `MetaSoundParameter` | `int TargetInputIndex` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 88 |
| `TargetNodeId` | `MetaSoundParameter` | `string TargetNodeId` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 87 |
| `TestEnvelopeShape` | `MetaSoundTests` | `static void TestEnvelopeShape()` | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 73 |
| `TestFilterAttenuates` | `MetaSoundTests` | `static void TestFilterAttenuates()` | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 103 |
| `TestInstanceIsolation` | `MetaSoundTests` | `static void TestInstanceIsolation()` | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 136 |
| `TestSinePitch` | `MetaSoundTests` | `static void TestSinePitch()` | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 49 |
| `TestWavWrite` | `MetaSoundTests` | `static void TestWavWrite(string outDir)` | `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs` | 148 |
| `Trigger` | `MetaSoundGraphInstance` | `void Trigger()` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 72 |
| `Type` | `MetaSoundPin` | `MetaSoundPinType Type` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 67 |
| `Write` | `MetaSoundWav` | `static void Write(string path, float[] samples, int sampleRate, int channels = 1)` | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 388 |
| `release` | `MetaSoundNodeState` | `int EnvStage;          // 0 idle 1 attack 2 decay 3 sustain 4 release` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 273 |
| `双二阶滤波器记忆` | `MetaSoundNodeState` | `float X1, X2, Y1, Y2;  // 双二阶滤波器记忆` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 272 |
| `延迟线` | `MetaSoundNodeState` | `float[] DelayBuf;      // 延迟线` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 277 |
| `延迟线当前长度` | `MetaSoundNodeState` | `int DelayLen;          // 延迟线当前长度 (样本)` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 280 |
| `振荡器相位` | `MetaSoundNodeState` | `double Phase;          // 振荡器相位` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 271 |
| `随机状态` | `MetaSoundNodeState` | `uint RngState;         // 随机状态` | `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs` | 279 |
