# API 参考 · Diagnostics

> 源码目录 `Diagnostics` 下 24 个 C# 文件、123 个类型声明、886 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 24 |
| 类型声明 | 123 |
| 公开/受保护成员 | 886 |
| 带 XML/行注释的类型 | 89 |
| 源码行数（含注释与空行） | 10804 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Diagnostics` — 123 个类型

## 类型与成员

### 源文件 `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs`

该文件 164 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Security.Cryptography`, `System.Text`

#### `YamaEngine.Diagnostics.AdvancedProfileSummary`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Count` | 12 |  |
| `readonly double AverageMs` | 13 |  |
| `readonly double MinMs` | 14 |  |
| `readonly double MaxMs` | 15 |  |
| `readonly double P50Ms` | 16 |  |
| `readonly double P95Ms` | 17 |  |
| `AdvancedProfileSummary(int count, double averageMs, double minMs, double maxMs, double p50Ms, double p95Ms)` | 19 |  |

#### `YamaEngine.Diagnostics.AdvancedFrameProfiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Record(string marker, double milliseconds)` | 34 |  |
| `AdvancedProfileSummary Summarize(string marker)` | 41 |  |

#### `YamaEngine.Diagnostics.AdvancedLogEntry`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly DateTime TimestampUtc` | 66 |  |
| `readonly string Level` | 67 |  |
| `readonly string Category` | 68 |  |
| `readonly string Message` | 69 |  |
| `AdvancedLogEntry(DateTime timestampUtc, string level, string category, string message)` | 71 |  |

#### `YamaEngine.Diagnostics.IAdvancedLogSink`

- 类别：`public interface`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

#### `YamaEngine.Diagnostics.InMemoryAdvancedLogSink`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:85`
- 继承/泛型尾缀：`: IAdvancedLogSink`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AdvancedLogEntry> Entries` | 87 |  |
| `void Write(AdvancedLogEntry entry)` | 88 |  |

#### `YamaEngine.Diagnostics.AdvancedStructuredLogger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddSink(IAdvancedLogSink sink)` | 96 |  |
| `void AddRedaction(string tokenPrefix, string replacement)` | 97 |  |
| `void Info(string category, string message)` | 98 |  |
| `void Write(string level, string category, string message)` | 100 |  |

#### `YamaEngine.Diagnostics.AdvancedCrashReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ReportId` | 117 |  |
| `string EngineVersion` | 118 |  |
| `string ExceptionType` | 119 |  |
| `string Message` | 120 |  |
| `List<string> RecentLogs` | 121 |  |
| `Dictionary<string, string> CustomData` | 122 |  |

#### `YamaEngine.Diagnostics.AdvancedCrashReportBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdvancedCrashReportBuilder WithEngineVersion(string version)` | 131 |  |
| `AdvancedCrashReportBuilder WithRecentLog(string log)` | 137 |  |
| `AdvancedCrashReportBuilder WithCustomData(string key, string value)` | 143 |  |
| `AdvancedCrashReport Capture(Exception exception)` | 149 |  |

### 源文件 `YamaEngine/Diagnostics/Assert.cs`

该文件 409 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Diagnostics`, `System.Runtime.CompilerServices`

#### `YamaEngine.Diagnostics.AssertionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/Assert.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 断言的行为模式。 / /summary>

#### `YamaEngine.Diagnostics.AssertSettings`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/Assert.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 断言结果处理策略。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AssertionMode Mode` | 39 | summary>全局断言模式。默认 DebugOnly。</summary> |
| `static bool LogOnFailure` | 42 | summary>是否在断言失败时记录日志。</summary> |
| `static bool CatchExceptions` | 45 | summary>是否捕获断言中产生的异常。</summary> |
| `static bool EnableSlowAssertions` | 48 | summary>是否启用慢速断言（用于 UI/Editor 弹窗等）。</summary> |
| `static event Action<string, string, int>? OnAssertionFailed` | 51 | summary>断言失败时触发的事件（编辑器可订阅以弹窗）。</summary> |

#### `YamaEngine.Diagnostics.Assert`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/Assert.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 核心断言类。提供 check()/verify() 风格的契约验证 API。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void That(bool condition, string message = "",` | 75 |  |
| `static void ThatAlways(bool condition, string message = "",` | 84 | summary>始终运行的断言（Release 也生效）。</summary> |
| `static void IsNull(object? obj, string name = "value",` | 95 |  |
| `static void IsNotNull(object? obj, string name = "value",` | 104 |  |
| `static void AreEqual<T>(T expected, T actual, string message = "",` | 115 |  |
| `static void AreNotEqual<T>(T notExpected, T actual, string message = "",` | 126 |  |
| `static void LessThan<T>(T value, T max, string message = "",` | 139 |  |
| `static void LessThanOrEqual<T>(T value, T max, string message = "",` | 148 |  |
| `static void GreaterThan<T>(T value, T min, string message = "",` | 157 |  |
| `static void GreaterThanOrEqual<T>(T value, T min, string message = "",` | 166 |  |
| `static void InRange<T>(T value, T min, T max, string message = "",` | 177 |  |
| `static void AreApproximatelyEqual(float expected, float actual, float tolerance = 1e-6f,` | 188 |  |
| `static void AreApproximatelyEqual(double expected, double actual, double tolerance = 1e-12,` | 201 |  |
| `static void IsTrue(bool condition, string message = "",` | 216 |  |
| `static void IsFalse(bool condition, string message = "",` | 222 |  |
| `static void IsType<T>(object obj, string message = "",` | 230 |  |
| `static void Throws<TException>(Action action, string message = "",` | 243 |  |
| `static void DoesNotThrow(Action action, string message = "",` | 271 |  |
| `static void Unreachable(string message = "到达了不可达的代码路径",` | 290 |  |

#### `YamaEngine.Diagnostics.AssertionException`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/Assert.cs:334`
- 继承/泛型尾缀：`: Exception`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AssertionException(string message)` | 336 |  |

#### `YamaEngine.Diagnostics.Requires`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/Assert.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 前置条件检查。用于方法开头的参数验证。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void NotNull(object? obj, string paramName = "parameter",` | 349 |  |
| `static void Range<T>(T value, T min, T max, string paramName = "parameter",` | 362 |  |
| `static void True(bool condition, string message = "",` | 375 |  |

#### `YamaEngine.Diagnostics.Ensures`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/Assert.cs:386`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 后置条件检查。用于方法返回前的契约验证。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void NotNull(object? obj, string name = "返回值",` | 389 |  |
| `static void True(bool condition, string message = "",` | 402 |  |

### 源文件 `YamaEngine/Diagnostics/AudioProfiler.cs`

该文件 505 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Text`

#### `YamaEngine.Diagnostics.AudioSourceStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频源统计。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveSources` | 26 | summary>当前活跃音频源数</summary> |
| `int MaxSources` | 28 | summary>最大音频源数（硬件/驱动限制）</summary> |
| `int MixingChannels` | 30 | summary>混音通道数</summary> |
| `int SampleRate` | 32 | summary>采样率（Hz）</summary> |
| `int BitDepth` | 34 | summary>比特深度</summary> |
| `int PeakSources` | 36 | summary>当前帧播放的源数峰值</summary> |
| `int VirtualSources` | 38 | summary>虚拟源数（超过最大数被虚拟化的源）</summary> |
| `void SetActiveSources(int active, int virtualized)` | 41 | summary>更新活跃源数</summary> |
| `double SourceUtilization` | 49 | summary>源利用率</summary> |

#### `YamaEngine.Diagnostics.AudioCPUStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频 CPU 统计。各阶段的 CPU 耗时。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double DecodeMs` | 58 | summary>解码耗时（毫秒）</summary> |
| `double MixingMs` | 60 | summary>混音耗时（毫秒）</summary> |
| `double ProcessingMs` | 62 | summary>效果处理耗时（毫秒，DSP/滤波/混响）</summary> |
| `double StreamingMs` | 64 | summary>流式读取耗时（毫秒）</summary> |
| `double TotalMs` | 66 | summary>总音频 CPU 耗时（毫秒）</summary> |
| `double AvgDecodeMs` | 79 | summary>平均解码耗时</summary> |
| `double AvgMixingMs` | 81 | summary>平均混音耗时</summary> |
| `double AvgProcessingMs` | 83 | summary>平均处理耗时</summary> |
| `double AvgStreamingMs` | 85 | summary>平均流式读取耗时</summary> |
| `void RecordDecode(double ms)` | 88 | summary>记录本帧行的解码耗时</summary> |
| `void RecordMixing(double ms)` | 96 | summary>记录本帧行的混音耗时</summary> |
| `void RecordProcessing(double ms)` | 104 | summary>记录本帧行的处理耗时</summary> |
| `void RecordStreaming(double ms)` | 112 | summary>记录本帧行的流式读取耗时</summary> |
| `void ResetFrame()` | 120 | summary>重置本帧数据</summary> |
| `void ResetAll()` | 129 | summary>重置所有数据</summary> |

#### `YamaEngine.Diagnostics.AudioMemoryStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频内存统计。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long LoadedDataBytes` | 145 | summary>已加载的音频数据（字节）</summary> |
| `long DecodeCacheBytes` | 147 | summary>解码缓存（字节）</summary> |
| `long StreamingBufferBytes` | 149 | summary>流式缓冲区（字节）</summary> |
| `long EffectBufferBytes` | 151 | summary>效果器缓冲区（字节）</summary> |
| `long TotalBytes` | 153 | summary>总音频内存（字节）</summary> |
| `void RecordLoad(long bytes)` | 156 | summary>记录加载音频数据</summary> |
| `void RecordUnload(long bytes)` | 159 | summary>记录释放音频数据</summary> |
| `void SetDecodeCache(long bytes)` | 162 | summary>设置解码缓存大小</summary> |
| `void SetStreamingBuffer(long bytes)` | 165 | summary>设置流式缓冲区大小</summary> |
| `void SetEffectBuffer(long bytes)` | 168 | summary>设置效果器缓冲区大小</summary> |
| `void Reset()` | 171 | summary>重置</summary> |

#### `YamaEngine.Diagnostics.AudioEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频事件类型。 / /summary>

#### `YamaEngine.Diagnostics.AudioEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频事件记录。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioEventType EventType` | 208 |  |
| `double TimeMs` | 209 |  |
| `string AudioName` | 210 |  |
| `string Description` | 211 |  |
| `AudioEvent(AudioEventType type)` | 213 |  |

#### `YamaEngine.Diagnostics.AudioBottleneckType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频瓶颈类型。 / /summary>

#### `YamaEngine.Diagnostics.AudioBottleneckResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:236`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频瓶颈检测结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBottleneckType Type` | 238 |  |
| `double Confidence` | 240 | summary>置信度（0~1）</summary> |
| `string Description` | 242 | summary>描述</summary> |
| `string Recommendation` | 244 | summary>建议</summary> |

#### `YamaEngine.Diagnostics.AudioProfiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/AudioProfiler.cs:251`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 音频性能分析器。提供完整的音频性能分析能力， / 包括源统计、CPU 耗时、内存追踪、事件时间线与瓶颈检测。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<AudioBottleneckResult>? OnBottleneckDetected` | 282 | summary>事件：瓶颈检测到问题时触发</summary> |
| `AudioSourceStats GetSourceStats()` | 287 | summary>获取源统计</summary> |
| `void SetActiveSources(int active, int virtualized = 0)` | 290 | summary>更新活跃源数</summary> |
| `AudioCPUStats GetCPUStats()` | 305 | summary>获取 CPU 统计</summary> |
| `void RecordDecode(double ms)` | 308 | summary>记录解码耗时</summary> |
| `void RecordMixing(double ms)` | 310 | summary>记录混音耗时</summary> |
| `void RecordProcessing(double ms)` | 312 | summary>记录处理耗时</summary> |
| `void RecordStreaming(double ms)` | 314 | summary>记录流式读取耗时</summary> |
| `AudioMemoryStats GetMemoryStats()` | 319 | summary>获取内存统计</summary> |
| `void RecordAudioLoad(string name, long bytes)` | 322 | summary>记录音频加载</summary> |
| `void RecordAudioUnload(string name, long bytes)` | 335 | summary>记录音频卸载</summary> |
| `void RecordPlay(string audioName)` | 347 | summary>记录播放事件</summary> |
| `void RecordStop(string audioName)` | 358 | summary>记录停止事件</summary> |
| `void RecordPause(string audioName)` | 362 | summary>记录暂停事件</summary> |
| `void RecordResume(string audioName)` | 366 | summary>记录恢复事件</summary> |
| `void RecordBufferUnderrun(string audioName)` | 370 | summary>记录缓冲区下溢</summary> |
| `void RecordEvent(AudioEventType type, string audioName = "", string description = "")` | 382 | summary>记录自定义事件</summary> |
| `IReadOnlyList<AudioEvent> GetEvents()` | 396 | summary>获取事件列表</summary> |
| `IReadOnlyDictionary<string, int> GetPlayCounts()` | 399 | summary>获取播放次数统计</summary> |
| `int GetBufferUnderrunCount()` | 406 | summary>获取缓冲区下溢次数</summary> |
| `int GetRecentUnderrunCount(double minutes = 1.0)` | 409 | summary>获取最近 N 分钟的缓冲区下溢次数</summary> |
| `AudioBottleneckResult DetectBottleneck()` | 421 | summary>运行音频瓶颈检测</summary> |
| `AudioBottleneckResult GetLastBottleneck()` | 474 | summary>获取上次瓶颈检测结果</summary> |
| `void OnFrameEnd()` | 479 | summary>帧结束时重置本帧行的数据</summary> |
| `void Reset()` | 485 | summary>重置所有数据</summary> |

### 源文件 `YamaEngine/Diagnostics/CPUProfiler.cs`

该文件 191 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`

#### `YamaEngine.Diagnostics.CPUFrameTiming`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/CPUProfiler.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>CPU 帧时间统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong FrameNumber` | 17 |  |
| `float MainThreadMs` | 18 |  |
| `float TotalFrameMs` | 19 |  |

#### `YamaEngine.Diagnostics.FPSStatistics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/CPUProfiler.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>FPS 统计快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double CurrentFPS` | 25 |  |
| `double AverageFPS` | 26 |  |
| `double AvgFrameTimeMs` | 27 |  |
| `double MaxFPS` | 28 |  |
| `double MinFPS` | 29 |  |
| `double FPS_1Percent` | 30 |  |
| `double FPS_0_1Percent` | 31 |  |
| `double StdDevFrameTimeMs` | 32 |  |

#### `YamaEngine.Diagnostics.CPUProfiler`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CPUProfiler.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>CPU 性能分析器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CPUFrameTiming CurrentFrame` | 49 | summary>当前帧的 CPU 计时。</summary> |
| `static void BeginSample(string name)` | 52 | summary>开始 CPU 采样。</summary> |
| `static double EndSample(string name)` | 55 | summary>结束 CPU 采样并返回耗时(ms)。</summary> |
| `void RecordFrame(CPUFrameTiming timing)` | 62 | summary>记录一帧的 CPU 计时。</summary> |
| `float CurrentFPS` | 81 | summary>当前 FPS。</summary> |
| `float AverageFPS` | 84 | summary>平均 FPS。</summary> |
| `float WorstFrameMs` | 87 | summary>最差帧耗时（ms，取历史最大值）。</summary> |
| `float BestFrameMs` | 93 | summary>最佳帧耗时（ms，取历史最小值）。</summary> |
| `FPSStatistics GetFPSStatistics()` | 104 | summary>获取 FPS 统计快照。</summary> |
| `Dictionary<string, double> GetThreadUtilization()` | 125 | summary>获取线程利用率字典。</summary> |
| `List<CPUHotSpot> GetHotSpots(CallTreeNode? root, int count = 10)` | 129 | summary>获取调用热点（最多 count 个）。</summary> |
| `float[] GetFrameTimeHistory()` | 148 | summary>获取帧时间历史。</summary> |
| `void Reset()` | 156 | summary>重置统计。</summary> |

### 源文件 `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs`

该文件 185 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Diagnostics.FeatureEvidence`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/CapabilityFeatureLedger.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>单个功能点的可核对证据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Group` | 12 |  |
| `readonly string Feature` | 13 |  |
| `readonly string Domains` | 14 |  |
| `readonly int Registry` | 15 |  |
| `readonly int Execution` | 16 |  |
| `readonly string Sample` | 17 |  |
| `readonly string State` | 18 |  |
| `FeatureEvidence(string group, string feature, string domains,` | 19 |  |
| `override string ToString()` | 23 |  |

#### `YamaEngine.Diagnostics.CapabilityFeatureLedger`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/CapabilityFeatureLedger.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>功能点级能力台账：18 组拆成 82 个可核对功能点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Count = 82` | 31 |  |
| `const int GroupCount = 18` | 32 |  |
| `const int ExecutedCount = 81` | 33 |  |
| `static IReadOnlyList<FeatureEvidence> Items()` | 121 |  |
| `static bool TryGet(string feature, out FeatureEvidence evidence)` | 123 |  |
| `static FeatureEvidence[] ForGroup(string group)` | 133 | summary>取指定组下的全部功能点。</summary> |
| `static string[] Gaps()` | 144 | summary>没有真实执行证据的功能点，如实列出。</summary> |
| `static double Coverage()` | 153 | summary>组级覆盖率（有执行证据的功能点 / 全部功能点）。</summary> |
| `static bool Verify(out string reason)` | 155 |  |
| `static string Diagnostics()` | 178 |  |

### 源文件 `YamaEngine/Diagnostics/CapabilityParityMatrix.cs`

该文件 133 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Diagnostics.ParityEvidence`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/CapabilityParityMatrix.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>单个功能域组的可核对证据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Group` | 12 |  |
| `readonly string Domains` | 13 |  |
| `readonly int Registry` | 14 |  |
| `readonly int Execution` | 15 |  |
| `readonly int A1a` | 16 |  |
| `readonly int A1b` | 17 |  |
| `readonly int A2` | 18 |  |
| `readonly string State` | 19 |  |
| `ParityEvidence(string group, string domains, int registry, int execution,` | 20 |  |
| `int StrongLines` | 26 |  |
| `override string ToString()` | 27 |  |

#### `YamaEngine.Diagnostics.CapabilityParityMatrix`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/CapabilityParityMatrix.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>Godot 功能面对照矩阵：18 组，证据来自可复现清单，不手工填数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int GroupCount = 18` | 36 |  |
| `const int ExecutedGroupCount = 18` | 37 |  |
| `const int TotalExecutionEntries = 802` | 38 |  |
| `const int TotalRegistryEntries = 1639` | 39 |  |
| `static IReadOnlyList<ParityEvidence> Items()` | 63 |  |
| `static bool TryGet(string group, out ParityEvidence evidence)` | 66 | summary>按组名取证据；未找到返回 false。</summary> |
| `static string[] Gaps()` | 76 | summary>没有真实执行证据的组（如实列出，不粉饰）。</summary> |
| `static double Coverage()` | 85 | summary>执行证据覆盖率（组级，18 组为分母）。</summary> |
| `static long StrongLinesTotal()` | 89 | summary>强有效代码行合计（A1a + A1b），按组口径求和。</summary> |
| `static bool Verify(out string reason)` | 97 | summary>自校验：数组长度、常量一致、状态合法、名称唯一。</summary> |
| `static string Diagnostics()` | 122 | summary>可核对诊断：组数、覆盖、执行条目、缺口数、强链行数。</summary> |

### 源文件 `YamaEngine/Diagnostics/CrashReporter.cs`

该文件 579 行；下列 9 个类型声明。
文件级 using（13）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Net.Http`, `System.Reflection`, `System.Runtime.InteropServices`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Diagnostics.CrashReport`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ReportId` | 21 |  |
| `DateTime Timestamp` | 22 |  |
| `string Platform` | 23 |  |
| `string EngineVersion` | 24 |  |
| `string ExceptionType` | 25 |  |
| `string ExceptionMessage` | 26 |  |
| `string StackTrace` | 27 |  |
| `string InnerException` | 28 |  |
| `SystemInfo System` | 30 |  |
| `EngineStateInfo EngineState` | 31 |  |
| `List<string> RecentLogs` | 32 |  |
| `List<ThreadSnapshot> ThreadSnapshots` | 33 |  |
| `Dictionary<string, string> CustomData` | 34 |  |
| `string ToJson()` | 36 |  |
| `string ToPlainText()` | 45 |  |

#### `YamaEngine.Diagnostics.SystemInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string OS` | 95 |  |
| `string OSVersion` | 96 |  |
| `string Architecture` | 97 |  |
| `string CPU` | 98 |  |
| `int CPUCores` | 99 |  |
| `string GPU` | 100 |  |
| `string GPUDriver` | 101 |  |
| `ulong TotalMemoryMB` | 102 |  |
| `ulong FreeMemoryMB` | 103 |  |
| `ulong ProcessMemoryMB` | 104 |  |

#### `YamaEngine.Diagnostics.EngineStateInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CurrentScene` | 109 |  |
| `int EntityCount` | 110 |  |
| `double LastFPS` | 111 |  |
| `ulong CurrentFrame` | 112 |  |
| `TimeSpan Uptime` | 113 |  |
| `bool IsPlaying` | 114 |  |
| `string ActiveSystem` | 115 |  |

#### `YamaEngine.Diagnostics.ThreadSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ManagedThreadId` | 120 |  |
| `string Name` | 121 |  |
| `bool IsBackground` | 122 |  |
| `string StackTrace` | 123 |  |

#### `YamaEngine.Diagnostics.MinidumpWriter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 简化版 minidump 生成器。捕获线程信息与托管调用栈。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void WriteMinidump(string outputPath, Exception? primaryException = null)` | 133 |  |

#### `YamaEngine.Diagnostics.CircularLogBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CircularLogBuffer(int capacity = 500)` | 196 |  |
| `void Append(string? message)` | 201 |  |
| `List<string> GetRecent(int count)` | 211 |  |

#### `YamaEngine.Diagnostics.RecoverySystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:225`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 自动保存与恢复系统。在检测到不稳定状态时触发自动保存。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RecoverySystem(string recoveryDirectory, int autoSaveIntervalMs = 30000)` | 232 |  |
| `void SetCaptureCallback(Func<string>? callback)` | 239 |  |
| `void Enable()` | 241 |  |
| `void Disable()` | 242 |  |
| `string? GetLatestRecoveryPath()` | 257 |  |
| `string? LoadLatestRecovery()` | 265 |  |
| `void CleanupOldRecoveries(int keepCount)` | 272 |  |
| `void Dispose()` | 283 |  |

#### `YamaEngine.Diagnostics.CrashHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:291`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<CrashReport>? OnCrashReportGenerated` | 303 |  |
| `CrashHandler(string crashesDirectory, string engineVersion = "1.0.0")` | 305 |  |
| `void SetRemoteEndpoint(string? endpoint)` | 315 |  |
| `void SetShowDialog(bool show)` | 316 |  |
| `void SetEngineStateCallback(Func<EngineStateInfo>? callback)` | 317 |  |
| `RecoverySystem Recovery` | 318 |  |
| `CircularLogBuffer LogBuffer` | 319 |  |
| `void Register()` | 321 |  |
| `void Unregister()` | 329 |  |
| `void HandleCrash(Exception ex, bool isTerminating)` | 349 |  |
| `uint dwLength` | 393 |  |
| `uint dwMemoryLoad` | 394 |  |
| `ulong ullTotalPhys` | 395 |  |
| `ulong ullAvailPhys` | 396 |  |
| `ulong ullTotalPageFile` | 397 |  |
| `ulong ullAvailPageFile` | 398 |  |
| `ulong ullTotalVirtual` | 399 |  |
| `ulong ullAvailVirtual` | 400 |  |
| `ulong ullAvailExtendedVirtual` | 401 |  |
| `void Log(string? message)` | 521 |  |
| `void Dispose()` | 526 |  |

#### `YamaEngine.Diagnostics.CrashReporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporter.cs:536`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Initialize(string crashesDirectory, string engineVersion = "1.0.0")` | 540 |  |
| `static void ConfigureFromFile(string configPath)` | 551 | summary> |
| `static CrashHandler? Handler` | 563 |  |
| `static void Log(string? message)` | 565 |  |
| `static void SetRemoteEndpoint(string? endpoint)` | 567 |  |
| `static void SetShowDialog(bool show)` | 568 |  |
| `static void SetEngineStateCallback(Func<EngineStateInfo>? callback)` | 569 |  |
| `static void ForceReport(Exception ex)` | 571 |  |
| `static void Shutdown()` | 573 |  |

### 源文件 `YamaEngine/Diagnostics/CrashReporterConfig.cs`

该文件 73 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.Diagnostics.CrashReporterConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/CrashReporterConfig.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 崩溃上报配置。由打包管线写入包内 <c>CrashReporterConfig.json</c>, / 运行时由 <see cref="CrashReporter.ConfigureFromFile(string)"/> 读取并应用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 31 | summary>是否启用崩溃上报。</summary> |
| `string ReportsDirectory` | 34 | summary>崩溃报告输出目录 (相对包根或绝对路径)。</summary> |
| `string EngineVersion` | 37 | summary>引擎版本 (写入崩溃报告)。</summary> |
| `string? RemoteEndpoint` | 40 | summary>远端上报端点 (可选; 为空则仅本地落盘)。</summary> |
| `string? ProjectName` | 43 | summary>项目名 (写入崩溃报告的自定义数据)。</summary> |
| `string ToJson()` | 46 | summary>序列化为 JSON。</summary> |
| `static CrashReporterConfig FromJson(string json)` | 49 | summary>从 JSON 反序列化 (无效/空则返回默认)。</summary> |
| `void Apply()` | 60 | summary> |

### 源文件 `YamaEngine/Diagnostics/EngineDiagnostics.cs`

该文件 154 行；下列 5 个类型声明。
文件级 using（2）：`YamaEngine.Assets`, `YamaEngine.Build`

#### `YamaEngine.Diagnostics.EngineDiagnostics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/EngineDiagnostics.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ProjectDiagnosticsReport Run(ProjectDiagnosticsOptions options)` | 12 |  |

#### `YamaEngine.Diagnostics.ProjectDiagnosticsOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/EngineDiagnostics.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectRoot` | 123 |  |
| `AssetDatabase? Assets` | 124 |  |
| `string ExportDirectory` | 125 |  |

#### `YamaEngine.Diagnostics.ProjectDiagnosticsReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/EngineDiagnostics.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 130 |  |
| `List<ProjectDiagnosticIssue> Issues` | 131 |  |
| `int ErrorCount` | 132 |  |
| `int WarningCount` | 133 |  |
| `void AddError(string code, string path, string message)` | 135 |  |
| `void AddWarning(string code, string path, string message)` | 140 |  |

#### `YamaEngine.Diagnostics.ProjectDiagnosticIssue`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Diagnostics/EngineDiagnostics.cs:146`
- 继承/泛型尾缀：`(string Code, ProjectDiagnosticSeverity Severity, string Path, string Message)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

#### `YamaEngine.Diagnostics.ProjectDiagnosticSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/EngineDiagnostics.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

### 源文件 `YamaEngine/Diagnostics/FrameDebugger.cs`

该文件 142 行；下列 3 个类型声明。
文件级 using（2）：`System.Collections.Concurrent`, `System.Diagnostics`

#### `YamaEngine.Diagnostics.FrameDebugger`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/FrameDebugger.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / Frame-by-frame debugging tool that captures per-frame performance data. / Allows capturing snapshots of CPU/GPU timing, draw calls, memory allocations,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsCapturing` | 19 | summary>Whether frame capture is enabled.</summary> |
| `static int CapturedFrameCount` | 22 | summary>Number of captured frames available for inspection.</summary> |
| `static void StartCapture()` | 25 | summary>Start capturing frame data.</summary> |
| `static void StopCapture()` | 33 | summary>Stop capturing frame data.</summary> |
| `static void Clear()` | 41 | summary>Clear all captured data.</summary> |
| `static void RecordEvent(string category, string label, long durationMicroseconds = 0)` | 48 | summary>Record a frame event (e.g. "BeginDraw", "Present").</summary> |
| `static void SnapshotFrame(string? label = null)` | 61 | summary>Record a frame snapshot. Call at the end of each frame.</summary> |
| `static FrameSnapshot[] GetCapturedFrames()` | 86 | summary>Get captured frames (oldest first).</summary> |
| `static FrameSnapshot? GetLastFrame()` | 92 | summary>Get the most recent frame snapshot.</summary> |
| `static void ExportCapture(string filePath)` | 98 | summary>Save captured frame data to a JSON file for offline analysis.</summary> |

#### `YamaEngine.Diagnostics.FrameSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/FrameDebugger.cs:122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>A single frame's performance data.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameNumber` | 124 |  |
| `string Label` | 125 |  |
| `DateTime Timestamp` | 126 |  |
| `double TotalFrameTimeMs` | 127 |  |
| `FrameEvent[] Events` | 128 |  |
| `double FPS` | 130 |  |

#### `YamaEngine.Diagnostics.FrameEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/FrameDebugger.cs:134`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>An event recorded within a frame.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Category` | 136 |  |
| `string Label` | 137 |  |
| `double Timestamp` | 138 |  |
| `long DurationUs` | 139 |  |

### 源文件 `YamaEngine/Diagnostics/GPUProfiler.cs`

该文件 146 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`

#### `YamaEngine.Diagnostics.RenderPassStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/GPUProfiler.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>渲染 Pass 统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 17 |  |
| `double DurationMs` | 18 |  |
| `int DrawCalls` | 19 |  |
| `long Triangles` | 20 |  |

#### `YamaEngine.Diagnostics.GPUOverlayData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/GPUProfiler.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>GPU 叠加显示数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DrawCalls` | 26 |  |
| `long Triangles` | 27 |  |
| `long Vertices` | 28 |  |
| `double TotalGpuMs` | 29 |  |
| `int ShaderSwitches` | 30 |  |
| `double TextureMemoryMB` | 31 |  |
| `double BufferMemoryMB` | 32 |  |
| `int RenderPassCount` | 33 |  |

#### `YamaEngine.Diagnostics.GPUDetectedBottleneck`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/GPUProfiler.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>GPU 瓶颈检测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 39 |  |

#### `YamaEngine.Diagnostics.GPUProfiler`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/GPUProfiler.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>GPU 性能分析器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double AverageGpuMs` | 52 | summary>平均 GPU 耗时 (ms)。</summary> |
| `double PeakGpuMs` | 55 | summary>峰值 GPU 耗时 (ms)。</summary> |
| `GPUBottleneckType DetectedBottleneck` | 58 | summary>检测到的 GPU 瓶颈类型。</summary> |
| `List<RenderPassStats> RenderPasses` | 61 | summary>当前帧的 Pass 列表。</summary> |
| `Dictionary<GPUCounter, long> Counters` | 64 | summary>当前帧的 GPU 计数器。</summary> |
| `float CurrentFrameGpuMs` | 67 | summary>当前帧 GPU 耗时 (ms)。</summary> |
| `static void BeginSample(string name)` | 70 | summary>开始 GPU 采样（需 RHI TimestampQuery 支持）。</summary> |
| `static double EndSample(string name)` | 73 | summary>结束 GPU 采样。</summary> |
| `void BeginFrame()` | 76 | summary>帧开始（重置帧内统计）。</summary> |
| `void RecordPass(RenderPassStats pass)` | 84 | summary>记录一个渲染 Pass。</summary> |
| `void SetCounter(GPUCounter counter, long value)` | 95 | summary>设置 GPU 计数器。</summary> |
| `GPUOverlayData GetOverlay()` | 98 | summary>获取 GPU 叠加数据。</summary> |
| `GPUDetectedBottleneck DetectBottleneck()` | 114 | summary>检测 GPU 瓶颈。</summary> |
| `float[] GetGpuTimeHistory()` | 129 | summary>获取 GPU 耗时历史。</summary> |
| `void Reset()` | 137 | summary>重置统计。</summary> |

### 源文件 `YamaEngine/Diagnostics/LogConsoleSystem.cs`

该文件 40 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Diagnostics.LogConsoleSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/LogConsoleSystem.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 编辑器控制台日志输出。将 Logger 的事件转发到编辑器 UI。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsEnabled` | 19 | summary>是否启用控制台输出。</summary> |
| `static int MaxEntries` | 22 | summary>最大保留条目数。</summary> |
| `static void Initialize()` | 25 | summary>初始化控制台。</summary> |
| `static void Clear()` | 38 | summary>清空控制台。</summary> |

### 源文件 `YamaEngine/Diagnostics/Logger.cs`

该文件 427 行；下列 10 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Runtime.CompilerServices`, `System.Text`, `System.Threading`

#### `YamaEngine.Diagnostics.LogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

#### `YamaEngine.Diagnostics.LogCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

#### `YamaEngine.Diagnostics.LogEntry`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime Timestamp` | 61 |  |
| `LogLevel Level` | 62 |  |
| `LogCategory Category` | 63 |  |
| `string Message` | 64 |  |
| `string SourceFile` | 65 |  |
| `int SourceLine` | 66 |  |
| `string SourceMember` | 67 |  |
| `int ThreadId` | 68 |  |
| `LogEntry(` | 70 |  |
| `string FormattedMessage` | 88 |  |

#### `YamaEngine.Diagnostics.ILogSink`

- 类别：`public interface`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

#### `YamaEngine.Diagnostics.ConsoleLogSink`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:120`
- 继承/泛型尾缀：`: ILogSink`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LogLevel MinimumLevel` | 122 |  |
| `bool IsEnabled(LogLevel level)` | 124 |  |
| `void Write(in LogEntry entry)` | 126 |  |
| `void Flush()` | 141 |  |

#### `YamaEngine.Diagnostics.FileLogSink`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:145`
- 继承/泛型尾缀：`: ILogSink, IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LogLevel MinimumLevel` | 147 |  |
| `FileLogSink(string directory, string fileName = "YamaEngine.log")` | 152 |  |
| `bool IsEnabled(LogLevel level)` | 171 |  |
| `void Write(in LogEntry entry)` | 173 |  |
| `void Flush()` | 183 |  |
| `void Dispose()` | 191 |  |

#### `YamaEngine.Diagnostics.CallbackLogSink`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:201`
- 继承/泛型尾缀：`: ILogSink`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LogLevel MinimumLevel` | 203 |  |
| `event Action<LogEntry>? OnLog` | 204 |  |
| `bool IsEnabled(LogLevel level)` | 206 |  |
| `void Write(in LogEntry entry)` | 208 |  |
| `void Flush()` | 214 |  |

#### `YamaEngine.Diagnostics.BufferedLogSink`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:218`
- 继承/泛型尾缀：`: ILogSink`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LogLevel MinimumLevel` | 220 |  |
| `IReadOnlyList<LogEntry> Entries` | 225 |  |
| `BufferedLogSink(int maxEntries = 1000)` | 230 |  |
| `bool IsEnabled(LogLevel level)` | 235 |  |
| `void Write(in LogEntry entry)` | 237 |  |
| `void Flush()` | 248 |  |
| `void Clear()` | 250 |  |

#### `YamaEngine.Diagnostics.Log`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / yama引擎结构化日志系统。 / 全局可通过 Log.Info(...)/Log.Warning(...)/Log.Error(...) 等静态方法访问。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LogLevel GlobalMinimumLevel` | 261 |  |
| `static void AddSink(ILogSink sink)` | 288 | summary>注册一个新的日志输出目标。</summary> |
| `static bool RemoveSink(ILogSink sink)` | 297 | summary>移除日志输出目标。</summary> |
| `static void ClearSinks()` | 306 | summary>清空所有日志输出目标。</summary> |
| `static void Trace(string message, LogCategory category = LogCategory.Default,` | 347 |  |
| `static void Debug(string message, LogCategory category = LogCategory.Default,` | 352 |  |
| `static void Info(string message, LogCategory category = LogCategory.Default,` | 356 |  |
| `static void Warning(string message, LogCategory category = LogCategory.Default,` | 360 |  |
| `static void Error(string message, LogCategory category = LogCategory.Default,` | 364 |  |
| `static void Fatal(string message, LogCategory category = LogCategory.Default,` | 368 |  |
| `static void InfoF(string format, LogCategory category, params object[] args)` | 373 |  |
| `static void WarningF(string format, LogCategory category, params object[] args)` | 376 |  |
| `static void ErrorF(string format, LogCategory category, params object[] args)` | 379 |  |
| `static void Exception(Exception ex, string context = "",` | 383 |  |
| `static void Flush()` | 394 |  |

#### `YamaEngine.Diagnostics.Logger`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/Logger.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 日志便捷别名。部分模块以 <c>Logger</c> 作为入口调用， / 本类型将 <c>Logger</c> 接口转发到 <c>Log</c>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Trace(string message, LogCategory category = LogCategory.Default)` | 412 |  |
| `static void Debug(string message, LogCategory category = LogCategory.Default)` | 414 |  |
| `static void Info(string message, LogCategory category = LogCategory.Default)` | 416 |  |
| `static void Warning(string message, LogCategory category = LogCategory.Default)` | 418 |  |
| `static void Error(string message, LogCategory category = LogCategory.Default)` | 420 |  |
| `static void Fatal(string message, LogCategory category = LogCategory.Default)` | 422 |  |
| `static void Exception(Exception ex, string context = "", LogCategory category = LogCategory.Default)` | 424 |  |

### 源文件 `YamaEngine/Diagnostics/MemoryProfiler.cs`

该文件 109 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Diagnostics.MemorySnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/MemoryProfiler.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>内存快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalBytes` | 15 |  |
| `long ManagedBytes` | 16 |  |
| `long ProcessBytes` | 17 |  |
| `int ActiveAllocationCount` | 18 |  |

#### `YamaEngine.Diagnostics.MemoryProfiler`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/MemoryProfiler.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>内存分析器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalAllocatedBytes` | 31 | summary>累计分配字节数。</summary> |
| `int AllocationCount` | 34 | summary>分配计数。</summary> |
| `static double GetManagedMemoryMB()` | 37 | summary>获取当前托管内存用量 (MB)。</summary> |
| `static string GenerateReport()` | 41 | summary>获取当前内存统计报告。</summary> |
| `int TrackAllocation(long bytes, string name, MemoryCategory category)` | 45 | summary>跟踪一次内存分配，返回句柄。</summary> |
| `void UntrackAllocation(int handle)` | 56 | summary>取消跟踪一次内存分配。</summary> |
| `long GetCategoryBytes(MemoryCategory category)` | 63 | summary>获取某分类的内存使用量。</summary> |
| `MemorySnapshot CreateSnapshot()` | 69 | summary>创建内存快照。</summary> |
| `Dictionary<MemoryCategory, long> GetAllCategoryBytes()` | 81 | summary>获取各分类内存占用。</summary> |
| `Dictionary<MemoryCategory, long> GetCategoryUsage()` | 87 | summary>获取分类内存占用（别名）。</summary> |
| `List<LeakSuspect> DetectLeaks()` | 91 | summary>检测疑似内存泄漏。</summary> |
| `void EndFrame()` | 95 | summary>帧结束钩子。</summary> |
| `void UpdateGCInfo()` | 98 | summary>更新 GC 信息。</summary> |
| `void Reset()` | 101 | summary>重置统计。</summary> |

### 源文件 `YamaEngine/Diagnostics/MemoryTracker.cs`

该文件 281 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.Diagnostics.MemoryAllocRecord`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/MemoryTracker.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Tag` | 21 |  |
| `readonly long Size` | 22 |  |
| `readonly int Count` | 23 |  |
| `readonly string? CallStack` | 24 |  |
| `MemoryAllocRecord(string tag, long size, int count, string? callStack)` | 26 |  |

#### `YamaEngine.Diagnostics.MemoryStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Diagnostics/MemoryTracker.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalAllocatedBytes` | 38 |  |
| `long TotalFreedBytes` | 39 |  |
| `long CurrentUsageBytes` | 40 |  |
| `int AllocationCount` | 41 |  |
| `int FreeCount` | 42 |  |
| `int ActiveAllocations` | 43 |  |
| `long PeakUsageBytes` | 45 |  |
| `float AverageAllocationSize` | 46 |  |

#### `YamaEngine.Diagnostics.MemoryTracker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/MemoryTracker.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 内存分配追踪器。可监控每个模块的内存使用情况。 / 在 Debug 构建中启用，Release 构建中条件编译移除。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsEnabled` | 65 | summary>是否启用分配追踪。Debug 构建默认启用。</summary> |
| `static bool CaptureCallStack` | 73 | summary>是否记录调用栈（开销大，仅按需启用）。</summary> |
| `static MemoryStats GlobalStats` | 76 | summary>全局内存统计。</summary> |
| `static MemoryStats GetModuleStats(string module)` | 88 |  |
| `static IEnumerable<KeyValuePair<string, MemoryStats>> GetAllModuleStats()` | 93 |  |
| `static void OnAllocate(string module, long size)` | 97 |  |
| `static void OnFree(string module, long size)` | 135 |  |
| `static void Reset()` | 155 |  |
| `static string GenerateReport()` | 167 |  |

#### `YamaEngine.Diagnostics.ProfilingScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/MemoryTracker.cs:201`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 使用 using 语句的性能分析范围。自动记录耗时到 ProfilingSystem。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ProfilingScope Begin(string name)` | 212 |  |
| `void Dispose()` | 217 |  |

#### `YamaEngine.Diagnostics.EngineHealthReport`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/MemoryTracker.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>收集引擎运行时诊断数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GenerateReport()` | 237 | summary>生成完整的引擎健康报告。</summary> |
| `static int MaxBufferedLogEntries` | 279 | summary>最大日志缓冲条目数。</summary> |

### 源文件 `YamaEngine/Diagnostics/NetworkProfiler.cs`

该文件 110 行；下列 4 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Diagnostics.NetworkTrafficStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/NetworkProfiler.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>网络流量统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long BytesSent` | 14 |  |
| `long BytesReceived` | 15 |  |

#### `YamaEngine.Diagnostics.NetworkLatencyStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/NetworkProfiler.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>网络延迟统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double CurrentRTTMs` | 21 |  |
| `double PacketLossRate` | 22 |  |

#### `YamaEngine.Diagnostics.NetworkQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/NetworkProfiler.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>网络质量等级。</summary>

#### `YamaEngine.Diagnostics.NetworkProfiler`

- 类别：`public class`
- 声明位置：`YamaEngine/Diagnostics/NetworkProfiler.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>网络分析器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long BytesSentPerSecond` | 43 | summary>每秒发送字节数。</summary> |
| `long BytesReceivedPerSecond` | 46 | summary>每秒接收字节数。</summary> |
| `float AverageLatencyMs` | 49 | summary>平均延迟 (ms)。</summary> |
| `float PacketLossRate` | 52 | summary>丢包率 (0~1)。</summary> |
| `int ConnectionCount` | 55 | summary>活跃连接数。</summary> |
| `NetworkTrafficStats GetTrafficStats()` | 58 | summary>获取网络流量统计。</summary> |
| `NetworkLatencyStats GetLatencyStats()` | 68 | summary>获取网络延迟统计。</summary> |
| `NetworkQuality EvaluateQuality()` | 78 | summary>评估网络质量。</summary> |
| `string GetSummary()` | 87 | summary>获取网络摘要文本。</summary> |
| `void UpdateBandwidth()` | 91 | summary>更新带宽统计。</summary> |
| `void Reset()` | 94 | summary>重置统计。</summary> |

### 源文件 `YamaEngine/Diagnostics/PerformanceMonitor.cs`

该文件 80 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Diagnostics`, `System.Threading`

#### `YamaEngine.Diagnostics.PerformanceMonitor`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/PerformanceMonitor.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float FrameTimeMs` | 32 |  |
| `static int FPS` | 33 |  |
| `static float MinFrameTimeMs` | 34 |  |
| `static float MaxFrameTimeMs` | 35 |  |
| `static float RenderTimeMs` | 36 |  |
| `static float PhysicsTimeMs` | 37 |  |
| `static float AudioTimeMs` | 38 |  |
| `static float ScriptTimeMs` | 39 |  |
| `static void BeginFrame()` | 41 |  |
| `static void EndFrame()` | 46 |  |
| `static void Reset()` | 64 |  |
| `static string GetFrameReport()` | 71 |  |

### 源文件 `YamaEngine/Diagnostics/ProfilerCore.cs`

该文件 572 行；下列 9 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Text`, `System.Threading`

#### `YamaEngine.Diagnostics.ProfilerCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 性能采样类别。覆盖引擎所有主要子系统， / 用于标记分类、颜色编码、过滤与聚合统计。

#### `YamaEngine.Diagnostics.ProfilerMarker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 性能标记。代表一个可复用的分析采样点， / 类似 UE 的 FProfileStatGroup 或 Unity 的 ProfilerMarker。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 74 | summary>标记名称（如 "Render.Shadows.Cascade0"）</summary> |
| `ProfilerCategory Category` | 76 | summary>标记类别</summary> |
| `uint ColorARGB` | 78 | summary>显示颜色（ARGB 格式，用于 UI 和时间线渲染）</summary> |
| `bool AutoSample` | 80 | summary>是否在每帧自动采样（无需手动 Begin/End）</summary> |
| `string Description` | 82 | summary>标记描述（用于报告与工具提示）</summary> |

#### `YamaEngine.Diagnostics.Colors`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 预定义的常用颜色常量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint CPU = 0xFFFFCC00;        // 黄色` | 91 |  |
| `const uint GPU = 0xFF0088FF;         // 蓝色` | 92 |  |
| `const uint Memory = 0xFF888888;       // 灰色` | 93 |  |
| `const uint Rendering = 0xFF00FF88;   // 绿色` | 94 |  |
| `const uint Physics = 0xFF88FF00;      // 黄绿` | 95 |  |
| `const uint Audio = 0xFFFF44FF;       // 紫粉` | 96 |  |
| `const uint Animation = 0xFF44FFFF;    // 青色` | 97 |  |
| `const uint Network = 0xFF88FF88;      // 浅绿` | 98 |  |
| `const uint IO = 0xFFFF8800;          // 橙色` | 99 |  |
| `const uint UI = 0xFFFF4444;          // 红色` | 100 |  |
| `const uint Input = 0xFFAAAAFF;       // 淡蓝` | 101 |  |
| `const uint Scripting = 0xFFFFAA44;    // 金色` | 102 |  |
| `const uint Streaming = 0xFF88CCFF;    // 天蓝` | 103 |  |
| `const uint Particles = 0xFFFF6688;   // 粉红` | 104 |  |
| `const uint Scene = 0xFF44AA44;       // 深绿` | 105 |  |
| `const uint AI = 0xFFAA44AA;           // 紫色` | 106 |  |
| `const uint Other = 0xFFFFFFFF;         // 白色` | 107 |  |
| `static uint GetDefaultColor(ProfilerCategory category)` | 111 | summary>根据类别获取默认颜色</summary> |
| `ProfilerMarker(string name, ProfilerCategory category, uint? color = null, bool autoSample = false)` | 134 |  |

#### `YamaEngine.Diagnostics.ProfilerSample`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 单次性能采样数据。记录一个分析标记在一次 Begin/End 期间的完整信息， / 包含时间范围、所属线程、嵌套深度与子采样列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProfilerMarker Marker` | 151 | summary>关联的性能标记</summary> |
| `long StartTimestamp` | 153 | summary>开始时间戳（高精度 ticks）</summary> |
| `long EndTimestamp` | 155 | summary>结束时间戳（高精度 ticks）</summary> |
| `double DurationMs` | 157 | summary>持续时间（毫秒）</summary> |
| `double StartTimeMs` | 159 | summary>采样开始的绝对时间（自分析器启动起的毫秒）</summary> |
| `int ThreadId` | 161 | summary>所属线程 ID</summary> |
| `string ThreadName` | 163 | summary>所属线程名称</summary> |
| `int Depth` | 165 | summary>调用栈嵌套深度（0 = 根级）</summary> |
| `List<ProfilerSample> Children` | 167 | summary>子采样列表（嵌套在当前采样内的所有子标记采样）</summary> |
| `ProfilerSample? Parent` | 169 | summary>父采样（根级为 null）</summary> |
| `Dictionary<string, object>? Metadata` | 171 | summary>附加的元数据（用于自定义标记携带额外数据）</summary> |
| `ProfilerSample(ProfilerMarker marker, int threadId, string threadName, int depth)` | 178 |  |

#### `YamaEngine.Diagnostics.ProfilerThread`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 线程级采样器。管理单个线程上的采样栈，支持嵌套 Begin/End， / 自动维护父子关系和深度信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ThreadId` | 194 | summary>线程 ID</summary> |
| `string ThreadName` | 196 | summary>线程名称</summary> |
| `ProfilerThreadType ThreadType` | 198 | summary>线程类型</summary> |
| `int CurrentDepth` | 200 | summary>当前采样栈深度</summary> |
| `IReadOnlyList<ProfilerSample> RootSamples` | 206 | summary>当前线程所有根级采样（已完成的）</summary> |
| `double TotalActiveTimeMs` | 209 | summary>该线程在整个会话中的累计活跃时间（毫秒）</summary> |
| `long SampleCount` | 212 | summary>该线程的采样次数</summary> |
| `ProfilerThread(int threadId, string threadName, ProfilerThreadType threadType = ProfilerThreadType.Other)` | 214 |  |
| `ProfilerSample BeginSample(ProfilerMarker marker)` | 222 | summary>开始一个采样（压入栈）</summary> |
| `ProfilerSample? EndSample()` | 241 | summary>结束当前采样（弹出栈）</summary> |
| `double EndSampleAndGetDuration()` | 259 | summary>结束当前采样并返回持续时间</summary> |
| `ProfilerSample? CurrentSample` | 266 | summary>获取当前栈顶的采样（未结束）</summary> |
| `void Clear()` | 269 | summary>清除所有采样数据</summary> |

#### `YamaEngine.Diagnostics.ProfilerSession`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:282`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 分析会话。管理一次完整的性能分析运行，聚合所有线程的采样数据， / 提供开始/停止/重置的生命周期控制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid SessionId` | 285 | summary>会话 ID</summary> |
| `string Name` | 287 | summary>会话名称</summary> |
| `ProfilerSessionState State` | 289 | summary>会话状态</summary> |
| `DateTime StartTime` | 291 | summary>会话开始时间</summary> |
| `double DurationMs` | 293 | summary>会话持续时间（毫秒）</summary> |
| `ulong FrameCount` | 310 | summary>采样帧计数</summary> |
| `double MaxFrameTimeMs` | 312 | summary>捕获的最大帧时间（毫秒）</summary> |
| `double MinFrameTimeMs` | 314 | summary>捕获的最小帧时间（毫秒）</summary> |
| `event Action<ProfilerSample>? OnSampleThresholdExceeded` | 324 | summary>事件：采样超出阈值时触发</summary> |
| `event Action<ProfilerSession, ProfilerSessionState>? OnStateChanged` | 326 | summary>事件：会话状态变化时触发</summary> |
| `double SampleThresholdMs` | 329 | summary>采样阈值（毫秒），超过此值的采样将触发事件</summary> |
| `IReadOnlyDictionary<int, ProfilerThread> Threads` | 332 | summary>获取所有线程采样器（只读快照）</summary> |
| `IReadOnlyDictionary<string, ProfilerMarker> Markers` | 344 | summary>获取所有已注册标记（只读快照）</summary> |
| `List<ProfilerSample> GetAllSamples()` | 356 | summary>获取会话内所有采样（从所有线程聚合，深度优先遍历）</summary> |
| `ProfilerMarker RegisterMarker(ProfilerMarker marker)` | 382 | summary>注册一个性能标记</summary> |
| `ProfilerMarker GetOrCreateMarker(string name, ProfilerCategory category, uint? color = null)` | 396 | summary>获取或创建标记</summary> |
| `ProfilerThread GetOrCreateThread(int threadId, string threadName, ProfilerThreadType threadType = ProfilerThreadType.Other)` | 409 | summary>获取当前线程的采样器（不存在则自动创建）</summary> |
| `void Start()` | 424 | summary>开始录制</summary> |
| `void Stop()` | 435 | summary>停止录制</summary> |
| `void Reset()` | 444 | summary>重置所有采样数据（可保留标记注册）</summary> |
| `void RecordFrame(double frameTimeMs)` | 461 | summary>记录一帧完成</summary> |
| `double[] GetFrameTimeHistory()` | 473 | summary>获取帧时间历史</summary> |
| `ProfilerSessionSummary GetSummary()` | 485 | summary>生成会话摘要</summary> |

#### `YamaEngine.Diagnostics.ProfilerSessionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:516`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 会话状态枚举。 / /summary>

#### `YamaEngine.Diagnostics.ProfilerSessionSummary`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 会话摘要数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid SessionId` | 531 |  |
| `string Name` | 532 |  |
| `double DurationMs` | 533 |  |
| `ulong FrameCount` | 534 |  |
| `double MaxFrameTimeMs` | 535 |  |
| `double MinFrameTimeMs` | 536 |  |
| `double AvgFrameTimeMs` | 537 |  |
| `int ThreadCount` | 538 |  |
| `int MarkerCount` | 539 |  |

#### `YamaEngine.Diagnostics.ProfilerSampleScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/ProfilerCore.cs:555`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 采样作用域。配合 using 语句自动 Begin/End 采样。 / code>using (Profiler.SampleScope("Update.GameLogic")) { ... }</code>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProfilerSampleScope(string name, ProfilerCategory category)` | 559 |  |
| `void Dispose()` | 566 |  |

### 源文件 `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs`

该文件 532 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Text`

#### `YamaEngine.Diagnostics.ProfilerOverlayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerOverlaySystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 覆盖层显示模式。控制覆盖层显示的信息详细程度。 / /summary>

#### `YamaEngine.Diagnostics.OverlayMetric`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerOverlaySystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 可选覆盖层指标。 / /summary>

#### `YamaEngine.Diagnostics.FrameTimeChartData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerOverlaySystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 帧时间图表数据。提供实时波形图绘制所需的采样数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] Values` | 74 | summary>采样值数组（帧时间，毫秒）</summary> |
| `int Offset` | 76 | summary>当前写入偏移</summary> |
| `int Count` | 78 | summary>当前有效数据量</summary> |
| `const int HistorySize = 240` | 80 | summary>最大采样数</summary> |
| `double TargetFrameTimeMs` | 83 | summary>目标帧时间线（毫秒）</summary> |
| `void Push(float value)` | 86 | summary>添加采样值（环形缓冲）</summary> |
| `float[] GetOrderedValues()` | 94 | summary>获取按时间顺序排列的值（从旧到新）</summary> |
| `void Reset()` | 103 | summary>重置</summary> |

#### `YamaEngine.Diagnostics.OverlayMetricData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerOverlaySystem.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 覆盖层指标数据。单个指标的当前值与显示配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OverlayMetric Metric` | 116 |  |
| `string Label` | 117 |  |
| `double Value` | 119 | summary>当前值</summary> |
| `string FormattedValue` | 121 | summary>格式化字符串</summary> |
| `string Unit` | 123 | summary>单位</summary> |
| `bool Visible` | 125 | summary>是否显示</summary> |
| `bool IsWarning` | 127 | summary>是否警告（值超出正常范围）</summary> |
| `double WarningThreshold` | 129 | summary>警告阈值</summary> |
| `uint WarningColor` | 131 | summary>警告颜色（ARGB）</summary> |
| `OverlayMetricData(OverlayMetric metric)` | 133 |  |

#### `YamaEngine.Diagnostics.OverlayKeyBindings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerOverlaySystem.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 覆盖层快捷键配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ToggleOverlay` | 142 | summary>切换覆盖层显示的快捷键</summary> |
| `string NextMode` | 144 | summary>切换到下一个模式的快捷键</summary> |
| `string PrevMode` | 146 | summary>切换到上一个模式的快捷键</summary> |

#### `YamaEngine.Diagnostics.ProfilerOverlaySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerOverlaySystem.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 运行时分析覆盖层系统。将性能数据渲染为实时叠加文本， / 显示在视口上方（类似 UE 的 stat 命令、Unity Profiler overlay）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProfilerOverlayMode Mode` | 156 | summary>当前显示模式</summary> |
| `bool IsVisible` | 158 | summary>是否显示覆盖层</summary> |
| `OverlayKeyBindings KeyBindings` | 161 | summary>快捷键配置</summary> |
| `FrameTimeChartData FrameTimeChart` | 164 |  |
| `FrameTimeChartData CPUTimeChart` | 165 |  |
| `FrameTimeChartData GPUTimeChart` | 166 |  |
| `ProfilerOverlaySystem()` | 184 |  |
| `void CycleNextMode()` | 228 | summary>切换到下一个显示模式</summary> |
| `void CyclePrevMode()` | 234 | summary>切换到上一个显示模式</summary> |
| `void SetMode(ProfilerOverlayMode mode)` | 241 | summary>设置显示模式</summary> |
| `void HandleKeyDown(string key, bool ctrl = false, bool shift = false)` | 247 | summary>处理快捷键输入（由输入系统调用）</summary> |
| `void Update(` | 266 | summary>每帧更新覆盖层数据</summary> |
| `string GenerateOverlayText()` | 360 | summary>生成覆盖层文本（供 ImGui/自绘渲染使用）</summary> |
| `uint GetFPSColor()` | 392 | summary>获取 FPS 颜色（ARGB）</summary> |
| `string GetFPSColorHex()` | 404 | summary>获取 FPS 颜色字符串（用于 ImGui）</summary> |
| `void SetCustomMetricVisible(OverlayMetric metric, bool visible)` | 479 | summary>设置自定义指标可见性</summary> |
| `void AddCustomVisibleMetric(OverlayMetric metric)` | 486 | summary>添加自定义显示指标</summary> |
| `void RemoveCustomVisibleMetric(OverlayMetric metric)` | 493 | summary>移除自定义显示指标</summary> |
| `OverlayMetricData? GetMetricData(OverlayMetric metric)` | 499 | summary>获取自定义指标数据</summary> |
| `IReadOnlyDictionary<OverlayMetric, OverlayMetricData> GetAllMetrics()` | 505 | summary>获取所有自定义指标</summary> |
| `void ResetPeaks()` | 508 | summary>重置峰值</summary> |
| `void Reset()` | 516 | summary>重置所有数据</summary> |

### 源文件 `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs`

该文件 775 行；下列 7 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net`, `System.Net.Sockets`, `System.Text`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Diagnostics.RemoteProfilerMessageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 远程分析协议消息类型。 / /summary>

#### `YamaEngine.Diagnostics.RemoteDataChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`

#### `YamaEngine.Diagnostics.RemoteProfilerProtocol`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 协议版本信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Version = 1` | 97 | summary>协议版本号</summary> |
| `const uint Magic = 0x53505246; // "SPRF" (Yama Profiler Remote)` | 99 | summary>魔数（用于协议识别）</summary> |
| `const int HeaderSize = 16` | 101 | summary>消息头大小（字节）</summary> |
| `const int MaxMessageSize = 4 * 1024 * 1024; // 4MB` | 103 | summary>最大单条消息体大小</summary> |
| `static void WriteHeader(byte[] buffer, RemoteProfilerMessageType type, uint sequence, uint payloadSize)` | 114 | summary> |
| `static bool ValidateHeader(byte[] buffer, out RemoteProfilerMessageType type, out uint sequence, out uint payloadSize)` | 128 |  |

#### `YamaEngine.Diagnostics.RemoteClientInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 远程客户端连接信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ClientId` | 164 | summary>客户端 ID</summary> |
| `Socket? Socket` | 166 | summary>连接的 Socket</summary> |
| `EndPoint? RemoteEndPoint` | 168 | summary>连接的远程端点</summary> |
| `DateTime ConnectedAt` | 170 | summary>连接时间</summary> |
| `RemoteDataChannel Subscriptions` | 172 | summary>订阅的数据通道</summary> |
| `int UpdateIntervalMs` | 174 | summary>更新频率（毫秒）</summary> |
| `DateTime LastActiveAt` | 176 | summary>最后一次活动时间</summary> |
| `bool IsConnected` | 178 | summary>是否已连接</summary> |
| `string ClientName` | 181 | summary>客户端名称（由客户端报告）</summary> |

#### `YamaEngine.Diagnostics.RemoteFrameDataMessage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 帧数据消息（服务器 -> 客户端推送）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong FrameNumber` | 189 |  |
| `double FrameTimeMs` | 190 |  |
| `double CPUTimeMs` | 191 |  |
| `double GPUTimeMs` | 192 |  |
| `double FPS` | 193 |  |
| `int DrawCalls` | 194 |  |
| `ulong Triangles` | 195 |  |
| `long MemoryBytes` | 196 |  |
| `long ManagedMemoryBytes` | 197 |  |

#### `YamaEngine.Diagnostics.RemoteProfilerServer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:204`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 远程分析服务器。通过 TCP 发送实时性能数据给已连接的客户端， / 并接收来自客户端的远程控制指令。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRunning` | 207 | summary>服务器状态</summary> |
| `int Port` | 209 | summary>监听端口</summary> |
| `IReadOnlyList<RemoteClientInfo> ConnectedClients` | 211 | summary>已连接的客户端列表</summary> |
| `event Action<RemoteClientInfo>? OnClientConnected` | 227 | summary>事件：客户端连接</summary> |
| `event Action<RemoteClientInfo>? OnClientDisconnected` | 229 | summary>事件：客户端断开</summary> |
| `event Action<RemoteProfilerMessageType, byte[]>? OnRemoteCommand` | 231 | summary>事件：收到远程控制指令</summary> |
| `RemoteProfilerServer(int port = 9510)` | 233 |  |
| `void Start()` | 239 | summary>启动服务器</summary> |
| `void Stop()` | 261 | summary>停止服务器</summary> |
| `void SendMessage(RemoteClientInfo client, RemoteProfilerMessageType type, byte[] payload)` | 407 | summary>发送消息到指定客户端</summary> |
| `void Broadcast(RemoteProfilerMessageType type, byte[] payload, RemoteDataChannel? channelFilter = null)` | 427 | summary>广播消息到所有已连接客户端</summary> |
| `void BroadcastFrameData(RemoteFrameDataMessage frameData)` | 442 | summary>广播帧数据到所有客户端</summary> |
| `void BroadcastRaw(RemoteProfilerMessageType type, byte[] data, RemoteDataChannel channel)` | 458 | summary>广播原始数据</summary> |
| `void Dispose()` | 494 |  |

#### `YamaEngine.Diagnostics.RemoteProfilerClient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerRemoteViewer.cs:505`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 远程分析客户端。连接到远程分析服务器，接收实时性能数据， / 并可发送远程控制指令（开始/停止采样、切换覆盖层等）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsConnected` | 508 | summary>是否已连接</summary> |
| `string Host` | 510 | summary>服务器地址</summary> |
| `int Port` | 512 | summary>服务器端口</summary> |
| `event Action<RemoteFrameDataMessage>? OnFrameData` | 520 | summary>事件：接收到帧数据</summary> |
| `event Action<byte[]>? OnSnapshotData` | 522 | summary>事件：接收到快照数据</summary> |
| `event Action<byte[]>? OnReportData` | 524 | summary>事件：接收到报告数据</summary> |
| `event Action<byte[]>? OnScreenshotData` | 526 | summary>事件：接收到截图数据</summary> |
| `event Action? OnConnected` | 528 | summary>事件：连接成功</summary> |
| `event Action? OnDisconnected` | 530 | summary>事件：连接断开</summary> |
| `event Action<byte[]>? OnResponse` | 532 | summary>事件：收到响应</summary> |
| `RemoteProfilerClient(string host = "127.0.0.1", int port = 9510)` | 538 |  |
| `async Task<bool> ConnectAsync()` | 545 | summary>连接到服务器</summary> |
| `void Disconnect()` | 572 | summary>断开连接</summary> |
| `void ProcessMessages()` | 628 | summary>处理所有已接收的消息（应在主线程调用）</summary> |
| `void Send(RemoteProfilerMessageType type, byte[] payload)` | 693 | summary>发送消息到服务器</summary> |
| `void StartProfiling()` | 713 | summary>远程开始采样</summary> |
| `void StopProfiling()` | 716 | summary>远程停止采样</summary> |
| `void SetOverlayMode(ProfilerOverlayMode mode)` | 719 | summary>远程切换覆盖层模式</summary> |
| `void TriggerSnapshot()` | 727 | summary>远程触发快照</summary> |
| `void RequestScreenshot()` | 730 | summary>远程请求截图</summary> |
| `void RequestReport()` | 733 | summary>远程请求报告</summary> |
| `void Subscribe(RemoteDataChannel channels)` | 736 | summary>设置订阅通道</summary> |
| `void Unsubscribe()` | 743 | summary>取消订阅</summary> |
| `void SetUpdateRate(int intervalMs)` | 746 | summary>设置更新频率</summary> |
| `void Ping()` | 753 | summary>发送 Ping</summary> |
| `void Dispose()` | 769 |  |

### 源文件 `YamaEngine/Diagnostics/ProfilerReportSystem.cs`

该文件 652 行；下列 6 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Diagnostics.BottleneckType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilerReportSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 性能瓶颈类型。 / /summary>

#### `YamaEngine.Diagnostics.BottleneckDetection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerReportSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 瓶颈检测结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BottleneckType Type` | 50 |  |
| `double Confidence` | 52 | summary>置信度（0~1）</summary> |
| `double Severity` | 54 | summary>严重程度（0~1）</summary> |
| `string Description` | 56 | summary>描述</summary> |
| `string Recommendation` | 58 | summary>优化建议</summary> |
| `Dictionary<string, double> Metrics` | 60 | summary>相关指标值</summary> |

#### `YamaEngine.Diagnostics.PerformanceBudget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerReportSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 性能预算。设定目标帧率、目标内存等上限， / 超标时触发报警。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TargetFPS` | 70 | summary>目标帧率</summary> |
| `double TargetFrameTimeMs` | 72 | summary>目标帧时间（毫秒），由 TargetFPS 自动计算</summary> |
| `long TargetMemoryBytes` | 74 | summary>目标内存（字节）</summary> |
| `double TargetGpuTimeMs` | 76 | summary>目标 GPU 时间（毫秒）</summary> |
| `int TargetDrawCalls` | 78 | summary>目标 DrawCall 数</summary> |
| `ulong TargetTriangles` | 80 | summary>目标三角形数</summary> |
| `double FPSWarningThreshold` | 82 | summary>FPS 警告阈值（低于此值报警）</summary> |
| `double MemoryWarningThresholdPercent` | 84 | summary>内存警告阈值（超出预算百分比报警）</summary> |
| `bool IsFrameTimeOverBudget(double frameTimeMs)` | 87 | summary>检查帧时间是否超标</summary> |
| `bool IsMemoryOverBudget(long memoryBytes)` | 90 | summary>检查内存是否超标</summary> |
| `bool IsGpuTimeOverBudget(double gpuMs)` | 93 | summary>检查 GPU 时间是否超标</summary> |
| `bool IsDrawCallsOverBudget(int drawCalls)` | 96 | summary>检查 DrawCall 是否超标</summary> |

#### `YamaEngine.Diagnostics.ReportComparison`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerReportSystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 报告比较结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProfilerReport ReportA` | 108 |  |
| `ProfilerReport ReportB` | 109 |  |
| `double FPSChange` | 112 | summary>帧率变化（正数 = 改善）</summary> |
| `double FrameTimeChangeMs` | 114 | summary>帧时间变化（正数 = 恶化）</summary> |
| `long MemoryChangeBytes` | 116 | summary>内存变化（正数 = 增加）</summary> |
| `int DrawCallChange` | 118 | summary>DrawCall 变化</summary> |
| `double GpuTimeChangeMs` | 120 | summary>GPU 时间变化</summary> |
| `string BottleneckChanges` | 122 | summary>瓶颈变化描述</summary> |
| `string OverallAssessment` | 124 | summary>整体评估</summary> |

#### `YamaEngine.Diagnostics.TrendDataPoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerReportSystem.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 历史趋势数据点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime Timestamp` | 132 |  |
| `double AvgFPS` | 133 |  |
| `double AvgFrameTimeMs` | 134 |  |
| `long TotalMemoryMB` | 135 |  |
| `int DrawCalls` | 136 |  |

#### `YamaEngine.Diagnostics.ProfilerReportSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilerReportSystem.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 分析报告系统。聚合各子分析器的数据，生成综合性能报告， / 支持多格式导出、报告比较、自动瓶颈检测、性能预算与趋势分析。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PerformanceBudget Budget` | 150 | summary>性能预算</summary> |
| `event Action<ProfilerReport>? OnAutoScreenshotRequested` | 153 | summary>事件：性能低于阈值时触发自动截图</summary> |
| `ProfilerReport GenerateReport(` | 158 | summary>从各分析器数据生成综合报告</summary> |
| `List<BottleneckDetection> DetectBottlenecks(ProfilerReport report)` | 268 | summary>自动瓶颈检测</summary> |
| `ReportComparison CompareReports(ProfilerReport a, ProfilerReport b)` | 370 | summary>比较两份报告</summary> |
| `void RecordTrend(ProfilerReport report)` | 406 | summary>记录趋势数据点</summary> |
| `IReadOnlyList<TrendDataPoint> GetTrendHistory()` | 422 | summary>获取趋势历史</summary> |
| `string AnalyzeTrends()` | 425 | summary>分析趋势（FPS 是否在下降，内存在上升等）</summary> |
| `string ExportJSON(ProfilerReport report)` | 457 | summary>导出为 JSON</summary> |
| `string ExportHTML(ProfilerReport report)` | 527 | summary>导出为 HTML 报告</summary> |
| `string ExportCSV(ProfilerReport report)` | 600 | summary>导出为 CSV</summary> |
| `void ExportToFile(ProfilerReport report, string path, string format = "json")` | 629 | summary>导出报告到文件</summary> |
| `IReadOnlyList<ProfilerReport> GetReportHistory()` | 641 | summary>获取报告历史</summary> |

### 源文件 `YamaEngine/Diagnostics/ProfilingSystem.cs`

该文件 1000 行；下列 19 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`, `System.Threading`

#### `YamaEngine.Diagnostics.ProfilerThreadType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>线程类型标记。</summary>

#### `YamaEngine.Diagnostics.MemoryCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>内存分配类别。</summary>

#### `YamaEngine.Diagnostics.ProfilerEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>性能事件类型。</summary>

#### `YamaEngine.Diagnostics.GPUCounter`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>GPU 计数器类型。</summary>

#### `YamaEngine.Diagnostics.GPUBottleneckType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>GPU 瓶颈类型。</summary>

#### `YamaEngine.Diagnostics.ProfileSampleStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / 单次性能采样统计（Welford 在线算法）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 77 |  |
| `ProfileSampleStats(string name)` | 79 |  |
| `long CallCount` | 81 |  |
| `double MinMs` | 82 |  |
| `double MaxMs` | 83 |  |
| `double AvgMs` | 84 |  |
| `double TotalMs` | 85 |  |
| `double StdDevMs` | 87 |  |
| `void Record(double milliseconds)` | 98 |  |
| `void Reset()` | 107 |  |

#### `YamaEngine.Diagnostics.CallTreeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>调用树节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 137 |  |
| `ProfilerThreadType ThreadType` | 138 |  |
| `ProfileSampleStats Stats` | 139 |  |
| `CallTreeNode? Parent` | 140 |  |
| `List<CallTreeNode> Children` | 141 |  |
| `double FrameSelfMs` | 146 |  |
| `double FrameTotalMs` | 147 |  |
| `CallTreeNode(string name, ProfilerThreadType threadType)` | 149 |  |
| `CallTreeNode GetOrCreateChild(string name, ProfilerThreadType threadType)` | 156 |  |

#### `YamaEngine.Diagnostics.ProfilingScopeTimer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:193`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>线程安全的分层性能计时器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetThreadType(ProfilerThreadType type)` | 202 |  |
| `static ProfilerThreadType GetThreadType()` | 203 |  |

#### `YamaEngine.Diagnostics.ScopeFrame`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:224`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Diagnostics`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly CallTreeNode Node` | 226 |  |
| `readonly long StartTimestamp` | 227 |  |
| `ScopeFrame(CallTreeNode node, long ts)` | 228 |  |

#### `YamaEngine.Diagnostics.ProfilerEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>性能事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 240 |  |
| `string Category` | 241 |  |
| `ProfilerEventType Type` | 242 |  |
| `long TimestampUs` | 243 |  |
| `int ThreadId` | 244 |  |
| `double Value` | 245 |  |
| `uint ColorArgb` | 246 |  |
| `ProfilerEvent(string name, string category, ProfilerEventType type,` | 248 |  |

#### `YamaEngine.Diagnostics.OverlayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>叠加显示模式。</summary>

#### `YamaEngine.Diagnostics.ProfilerOverlay`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:283`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>性能叠加显示。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OverlayMode Mode` | 286 | summary>显示模式。</summary> |
| `string OverlayText` | 289 | summary>叠加文本内容。</summary> |
| `float UpdateInterval` | 292 | summary>更新频率限制（秒）。</summary> |
| `void MarkDirty()` | 298 | summary>标记内容需要更新。</summary> |
| `void Update(float deltaTime, Profiler profiler)` | 301 | summary>每帧更新叠加文本。</summary> |

#### `YamaEngine.Diagnostics.ReportFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:383`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>报告格式。</summary>

#### `YamaEngine.Diagnostics.ProfilerReportData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:386`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>报告内容。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Title` | 388 |  |
| `DateTime GeneratedAt` | 389 |  |
| `double DurationSeconds` | 390 |  |
| `float AverageFPS` | 393 |  |
| `float WorstFrameMs` | 394 |  |
| `float BestFrameMs` | 395 |  |
| `float AverageFrameMs` | 396 |  |
| `List<CPUHotSpot> HotSpots` | 397 |  |
| `Dictionary<string, double> ThreadUtilization` | 398 |  |
| `double AverageGpuMs` | 401 |  |
| `double PeakGpuMs` | 402 |  |
| `GPUBottleneckType Bottleneck` | 403 |  |
| `List<RenderPassStats> RenderPasses` | 404 |  |
| `Dictionary<GPUCounter, long> GPUCounters` | 405 |  |
| `long TotalMemoryAllocated` | 408 |  |
| `long ProcessMemoryBytes` | 409 |  |
| `int AllocationCount` | 410 |  |
| `Dictionary<MemoryCategory, long> MemoryByCategory` | 411 |  |
| `List<LeakSuspect> LeakSuspects` | 412 |  |
| `string NetworkSummary` | 415 |  |
| `int ConnectionCount` | 416 |  |
| `float[] FrameTimeHistory` | 419 |  |
| `float[] GpuTimeHistory` | 420 |  |

#### `YamaEngine.Diagnostics.RegressionCheckResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>回归检测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasRegression` | 426 |  |
| `string MetricName` | 427 |  |
| `double BaselineValue` | 428 |  |
| `double CurrentValue` | 429 |  |
| `double RegressionPercent` | 430 |  |
| `string Description` | 431 |  |

#### `YamaEngine.Diagnostics.ProfilerReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:435`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：48
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>报告生成器 + 综合报告数据模型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 438 |  |
| `Guid ReportId` | 439 |  |
| `DateTime GeneratedAt` | 440 |  |
| `double DurationMs` | 441 |  |
| `int FrameCount` | 442 |  |
| `int FrameNumber` | 443 |  |
| `double CurrentFPS` | 446 |  |
| `double AverageFPS` | 447 |  |
| `double AvgFrameTimeMs` | 448 |  |
| `double MaxFrameTimeMs` | 449 |  |
| `double MinFrameTimeMs` | 450 |  |
| `double FPS_1Percent` | 451 |  |
| `double FPS_0_1Percent` | 452 |  |
| `double StdDevFrameTimeMs` | 453 |  |
| `int DrawCalls` | 456 |  |
| `long Triangles` | 457 |  |
| `long Vertices` | 458 |  |
| `double TotalGpuMs` | 459 |  |
| `int ShaderSwitches` | 460 |  |
| `double TextureMemoryMB` | 461 |  |
| `double BufferMemoryMB` | 462 |  |
| `int RenderPassCount` | 463 |  |
| `string GPUBottleneckDescription` | 464 |  |
| `long TotalMemoryBytes` | 467 |  |
| `long ManagedMemoryBytes` | 468 |  |
| `long ProcessMemoryBytes` | 469 |  |
| `int ActiveAllocations` | 470 |  |
| `int LeakCount` | 471 |  |
| `string MemoryLeakSummary` | 472 |  |
| `Dictionary<string, long> MemoryCategoryBreakdown` | 473 |  |
| `long NetworkBytesSent` | 476 |  |
| `long NetworkBytesReceived` | 477 |  |
| `double NetworkRTTMs` | 478 |  |
| `double NetworkPacketLoss` | 479 |  |
| `string NetworkQuality` | 480 |  |
| `int AudioActiveSources` | 483 |  |
| `double AudioTotalCpuMs` | 484 |  |
| `long AudioMemoryBytes` | 485 |  |
| `int AudioUnderrunCount` | 486 |  |
| `string AudioBottleneckDescription` | 487 |  |
| `List<BottleneckDetection> Bottlenecks` | 490 |  |
| `Dictionary<string, bool> BudgetChecks` | 491 |  |
| `List<string> BudgetWarnings` | 492 |  |
| `ProfilerReportData Generate(Profiler profiler)` | 495 | summary>生成报告数据。</summary> |
| `string ExportJSON(ProfilerReportData data)` | 525 | summary>导出为 JSON 格式。</summary> |
| `string ExportHTML(ProfilerReportData data)` | 532 | summary>导出为 HTML 格式。</summary> |
| `void SaveToFile(ProfilerReportData data, string path, ReportFormat format)` | 609 | summary>保存报告到文件。</summary> |
| `List<RegressionCheckResult> CheckRegression(` | 618 | summary>回归检测：与基线对比，检测性能退化。</summary> |

#### `YamaEngine.Diagnostics.ProfilerColors`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:689`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>性能分析颜色常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint CpuScope = 0xFF4CAF50` | 691 |  |
| `const uint GpuPass = 0xFF2196F3` | 692 |  |
| `const uint Memory = 0xFFFF9800` | 693 |  |
| `const uint Network = 0xFF9C27B0` | 694 |  |

#### `YamaEngine.Diagnostics.FrameStatsPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:698`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>帧统计面板数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong FrameNumber` | 700 |  |
| `float Fps` | 701 |  |
| `float FrameMs` | 702 |  |
| `float CpuMs` | 703 |  |
| `float GpuMs` | 704 |  |
| `int DrawCalls` | 705 |  |
| `long Triangles` | 706 |  |
| `long Vertices` | 707 |  |
| `int RenderPasses` | 708 |  |
| `long ManagedMemoryKb` | 709 |  |
| `long ProcessMemoryKb` | 710 |  |
| `float GpuMemoryUsedMb` | 711 |  |
| `float GpuMemoryTotalMb` | 712 |  |

#### `YamaEngine.Diagnostics.Profiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Diagnostics/ProfilingSystem.cs:719`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary> / yama引擎性能分析器全局入口。 / 整合 CPU / GPU / Memory / Network / Overlay / Report 全部子系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CPUProfiler CPU` | 724 | summary>CPU 性能分析器。</summary> |
| `GPUProfiler GPU` | 727 | summary>GPU 性能分析器。</summary> |
| `MemoryProfiler Memory` | 730 | summary>内存分析器。</summary> |
| `NetworkProfiler Network` | 733 | summary>网络分析器。</summary> |
| `ProfilerOverlay Overlay` | 736 | summary>性能叠加显示。</summary> |
| `ProfilerReport Report` | 739 | summary>报告生成器。</summary> |
| `static Profiler Instance` | 742 | summary>全局默认分析器实例。</summary> |
| `bool CpuProfilingEnabled` | 754 | summary>是否启用 CPU 性能分析。</summary> |
| `bool GpuProfilingEnabled` | 757 | summary>是否启用 GPU 性能分析。</summary> |
| `bool HudEnabled` | 760 | summary>是否启用叠加显示。</summary> |
| `event Action<MemoryCategory, long, long>? OnMemoryWarning` | 763 | summary>性能警告回调。</summary> |
| `Profiler()` | 765 |  |
| `static ProfilerSession ActiveSession` | 770 | summary>当前默认分析会话。</summary> |
| `static void BeginSample(string name, ProfilerCategory category = ProfilerCategory.CPU)` | 782 | summary>开始一次命名采样（静态便捷 API）。</summary> |
| `static void EndSample()` | 791 | summary>结束当前采样（静态便捷 API）。</summary> |
| `long GetTimestamp()` | 801 | summary>获取高精度时间戳（Tick）。</summary> |
| `double GetElapsedMs(long startTimestamp)` | 804 | summary>计算两个时间戳之间的毫秒差。</summary> |
| `void BeginCpuScope(string name)` | 810 | summary>开始一个 CPU 采样作用域。</summary> |
| `void EndCpuScope()` | 813 | summary>结束当前 CPU 采样作用域。</summary> |
| `ProfilingScope Scope(string name)` | 816 | summary>便捷 API：创建一个 using 作用域（委托给新版 ProfilingScope）。</summary> |
| `CallTreeNode? GetRootNode()` | 834 | summary>获取调用树根节点（默认取第一个）。</summary> |
| `int TrackAllocation(MemoryCategory category, long bytes, string name, bool isGpu = false)` | 842 | summary>跟踪内存分配。</summary> |
| `void UntrackAllocation(int handle)` | 848 | summary>取消跟踪内存分配。</summary> |
| `long GetMemoryUsage(MemoryCategory category)` | 851 | summary>获取内存使用量。</summary> |
| `string GetHudText()` | 854 | summary>获取叠加文本。</summary> |
| `void BeginFrame()` | 862 | summary>帧开始。</summary> |
| `void EndFrame(float frameMs)` | 871 | summary>帧结束。</summary> |
| `float[] GetFrameTimeHistory()` | 899 | summary>获取帧时间历史。</summary> |
| `ulong FrameNumber` | 908 | summary>当前帧号。</summary> |
| `void EmitInstant(string name, string category, uint color = 0)` | 916 | summary>发出即时事件。</summary> |
| `void EmitCounter(string name, string category, double value, uint color = 0)` | 924 | summary>发出计数器事件。</summary> |
| `string ExportChromeTracingJson()` | 934 | summary>导出 Chrome Tracing JSON。</summary> |
| `ProfilerReportData GenerateReport()` | 974 | summary>生成性能报告。</summary> |
| `void SaveHTMLReport(string path)` | 977 | summary>保存 HTML 报告。</summary> |
| `void SaveJSONReport(string path)` | 981 | summary>保存 JSON 报告。</summary> |
| `List<RegressionCheckResult> CheckRegression(ProfilerReportData baseline)` | 985 | summary>回归检测。</summary> |
| `void ResetAll()` | 989 | summary>重置所有子系统。</summary> |

### 源文件 `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs`

该文件 105 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Diagnostics.SubsystemCapabilityProbe`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>子系统能力探针：把登记面实现变成编译集内真实可执行的调用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Count = 25` | 12 |  |
| `static string[] Names()` | 15 | summary>与 Invoke 下标一致的完整方法名。</summary> |
| `static string? Invoke(int index)` | 48 | summary>按下标真实调用；返回可核对的结果摘要，越界返回 null。</summary> |
| `static string[] InvokeAll()` | 89 | summary>顺序调用全部探针，返回每个结果摘要；任一异常原样抛出。</summary> |
| `static string Diagnostics()` | 98 | summary>可核对诊断：探针数、覆盖文件数、结果摘要数。</summary> |

### 源文件 `YamaEngine/Diagnostics/SubsystemRegistry.cs`

该文件 3440 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Diagnostics.SubsystemRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/Diagnostics/SubsystemRegistry.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Diagnostics`
- 源码注释摘要：summary>子系统类型注册表：编译集内真实实现的统一可核对入口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int RegisteredCount = 1111` | 12 |  |
| `const int DomainCount = 39` | 13 |  |
| `static IReadOnlyList<Type> AllTypes()` | 3361 | summary>已登记的全部 CLR 类型（顺序与清单一致）。</summary> |
| `static IReadOnlyList<string> AllNames()` | 3363 | summary>与 AllTypes 平行的完整类型名。</summary> |
| `static IReadOnlyList<string> AllDomains()` | 3365 | summary>与 AllTypes 平行的子系统域名。</summary> |
| `static Type? Find(string fullName)` | 3368 | summary>线性查找完整类型名，未命中返回 null（不用字典、无额外分配）。</summary> |
| `static int IndexOf(Type t)` | 3377 | summary>返回类型在登记表中的下标，未登记返回 -1。</summary> |
| `static Dictionary<string, int> DomainCounts()` | 3386 | summary>按子系统域聚合登记数量。</summary> |
| `static int CountIn(string domain)` | 3398 | summary>单域登记数。</summary> |
| `static bool Verify(out string reason)` | 3408 | summary>自校验：数量、空项、名称一致性、程序集归属、重复项。</summary> |
| `static string Diagnostics()` | 3432 | summary>可核对诊断：登记数、域数、程序集名。</summary> |

