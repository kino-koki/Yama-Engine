# 签名倒排索引 · `YamaEngine.Diagnostics`

> 893 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 893 |
| 不同成员名 | 641 |
| 涉及类型 | 101 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `A1a` | `ParityEvidence` | `readonly int A1a` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 16 |
| `A1b` | `ParityEvidence` | `readonly int A1b` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 17 |
| `A2` | `ParityEvidence` | `readonly int A2` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 18 |
| `AI` | `Colors` | `const uint AI = 0xFFAA44AA;           // 紫色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 106 |
| `ActiveAllocationCount` | `MemorySnapshot` | `int ActiveAllocationCount` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 18 |
| `ActiveAllocations` | `MemoryStats` | `int ActiveAllocations` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 43 |
| `ActiveAllocations` | `ProfilerReport` | `int ActiveAllocations` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 470 |
| `ActiveSession` | `Profiler` | `static ProfilerSession ActiveSession` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 770 |
| `ActiveSources` | `AudioSourceStats` | `int ActiveSources` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 26 |
| `ActiveSystem` | `EngineStateInfo` | `string ActiveSystem` | `YamaEngine/Diagnostics/CrashReporter.cs` | 115 |
| `AddCustomVisibleMetric` | `ProfilerOverlaySystem` | `void AddCustomVisibleMetric(OverlayMetric metric)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 486 |
| `AddError` | `ProjectDiagnosticsReport` | `void AddError(string code, string path, string message)` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 135 |
| `AddRedaction` | `AdvancedStructuredLogger` | `void AddRedaction(string tokenPrefix, string replacement)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 97 |
| `AddSink` | `AdvancedStructuredLogger` | `void AddSink(IAdvancedLogSink sink)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 96 |
| `AddSink` | `Log` | `static void AddSink(ILogSink sink)` | `YamaEngine/Diagnostics/Logger.cs` | 288 |
| `AddWarning` | `ProjectDiagnosticsReport` | `void AddWarning(string code, string path, string message)` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 140 |
| `AdvancedLogEntry` | `AdvancedLogEntry` | `AdvancedLogEntry(DateTime timestampUtc, string level, string category, string message)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 71 |
| `AdvancedProfileSummary` | `AdvancedProfileSummary` | `AdvancedProfileSummary(int count, double averageMs, double minMs, double maxMs, double p50Ms, double p95Ms)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 19 |
| `Age` | `LeakSuspect` | `float Age` | `YamaEngine/EngineSubsystemScaffold.cs` | 317 |
| `AllDomains` | `SubsystemRegistry` | `static IReadOnlyList<string> AllDomains()` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3365 |
| `AllNames` | `SubsystemRegistry` | `static IReadOnlyList<string> AllNames()` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3363 |
| `AllTypes` | `SubsystemRegistry` | `static IReadOnlyList<Type> AllTypes()` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3361 |
| `AllocationCount` | `MemoryProfiler` | `int AllocationCount` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 34 |
| `AllocationCount` | `MemoryStats` | `int AllocationCount` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 41 |
| `AllocationCount` | `ProfilerReportData` | `int AllocationCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 410 |
| `AnalyzeTrends` | `ProfilerReportSystem` | `string AnalyzeTrends()` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 425 |
| `Animation` | `Colors` | `const uint Animation = 0xFF44FFFF;    // 青色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 97 |
| `Append` | `CircularLogBuffer` | `void Append(string? message)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 201 |
| `Apply` | `CrashReporterConfig` | `void Apply()` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 60 |
| `Architecture` | `SystemInfo` | `string Architecture` | `YamaEngine/Diagnostics/CrashReporter.cs` | 97 |
| `AreApproximatelyEqual` | `Assert` | `static void AreApproximatelyEqual(float expected, float actual, float tolerance = 1e-6f,` | `YamaEngine/Diagnostics/Assert.cs` | 188 |
| `AreApproximatelyEqual` | `Assert` | `static void AreApproximatelyEqual(double expected, double actual, double tolerance = 1e-12,` | `YamaEngine/Diagnostics/Assert.cs` | 201 |
| `AssertionException` | `AssertionException` | `AssertionException(string message)` | `YamaEngine/Diagnostics/Assert.cs` | 336 |
| `Assets` | `ProjectDiagnosticsOptions` | `AssetDatabase? Assets` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 124 |
| `Audio` | `Colors` | `const uint Audio = 0xFFFF44FF;       // 紫粉` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 96 |
| `AudioActiveSources` | `ProfilerReport` | `int AudioActiveSources` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 483 |
| `AudioBottleneckDescription` | `ProfilerReport` | `string AudioBottleneckDescription` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 487 |
| `AudioEvent` | `AudioEvent` | `AudioEvent(AudioEventType type)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 213 |
| `AudioMemoryBytes` | `ProfilerReport` | `long AudioMemoryBytes` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 485 |
| `AudioName` | `AudioEvent` | `string AudioName` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 210 |
| `AudioTimeMs` | `PerformanceMonitor` | `static float AudioTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 38 |
| `AudioTotalCpuMs` | `ProfilerReport` | `double AudioTotalCpuMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 484 |
| `AudioUnderrunCount` | `ProfilerReport` | `int AudioUnderrunCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 486 |
| `AutoSample` | `ProfilerMarker` | `bool AutoSample` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 80 |
| `AverageAllocationSize` | `MemoryStats` | `float AverageAllocationSize` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 46 |
| `AverageFPS` | `CPUProfiler` | `float AverageFPS` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 84 |
| `AverageFPS` | `FPSStatistics` | `double AverageFPS` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 26 |
| `AverageFPS` | `ProfilerReport` | `double AverageFPS` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 447 |
| `AverageFPS` | `ProfilerReportData` | `float AverageFPS` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 393 |
| `AverageFrameMs` | `ProfilerReportData` | `float AverageFrameMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 396 |
| `AverageGpuMs` | `GPUProfiler` | `double AverageGpuMs` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 52 |
| `AverageGpuMs` | `ProfilerReportData` | `double AverageGpuMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 401 |
| `AverageLatencyMs` | `NetworkProfiler` | `float AverageLatencyMs` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 49 |
| `AverageMs` | `AdvancedProfileSummary` | `readonly double AverageMs` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 13 |
| `AvgDecodeMs` | `AudioCPUStats` | `double AvgDecodeMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 79 |
| `AvgFPS` | `TrendDataPoint` | `double AvgFPS` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 133 |
| `AvgFrameTimeMs` | `FPSStatistics` | `double AvgFrameTimeMs` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 27 |
| `AvgFrameTimeMs` | `ProfilerReport` | `double AvgFrameTimeMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 448 |
| `AvgFrameTimeMs` | `ProfilerSessionSummary` | `double AvgFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 537 |
| `AvgFrameTimeMs` | `TrendDataPoint` | `double AvgFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 134 |
| `AvgMixingMs` | `AudioCPUStats` | `double AvgMixingMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 81 |
| `AvgMs` | `CPUHotSpot` | `dynamic AvgMs` | `YamaEngine/EngineSubsystemScaffold.cs` | 293 |
| `AvgMs` | `ProfileSampleStats` | `double AvgMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 84 |
| `AvgProcessingMs` | `AudioCPUStats` | `double AvgProcessingMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 83 |
| `AvgStreamingMs` | `AudioCPUStats` | `double AvgStreamingMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 85 |
| `BaselineValue` | `RegressionCheckResult` | `double BaselineValue` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 428 |
| `Begin` | `ProfilingScope` | `static ProfilingScope Begin(string name)` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 212 |
| `BeginCpuScope` | `Profiler` | `void BeginCpuScope(string name)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 810 |
| `BeginFrame` | `GPUProfiler` | `void BeginFrame()` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 76 |
| `BeginFrame` | `PerformanceMonitor` | `static void BeginFrame()` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 41 |
| `BeginFrame` | `Profiler` | `void BeginFrame()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 862 |
| `BeginSample` | `CPUProfiler` | `static void BeginSample(string name)` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 52 |
| `BeginSample` | `GPUProfiler` | `static void BeginSample(string name)` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 70 |
| `BeginSample` | `Profiler` | `static void BeginSample(string name, ProfilerCategory category = ProfilerCategory.CPU)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 782 |
| `BeginSample` | `ProfilerThread` | `ProfilerSample BeginSample(ProfilerMarker marker)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 222 |
| `BestFrameMs` | `CPUProfiler` | `float BestFrameMs` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 93 |
| `BestFrameMs` | `ProfilerReportData` | `float BestFrameMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 395 |
| `BitDepth` | `AudioSourceStats` | `int BitDepth` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 34 |
| `Bottleneck` | `ProfilerReportData` | `GPUBottleneckType Bottleneck` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 403 |
| `BottleneckChanges` | `ReportComparison` | `string BottleneckChanges` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 122 |
| `Bottlenecks` | `ProfilerReport` | `List<BottleneckDetection> Bottlenecks` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 490 |
| `Broadcast` | `RemoteProfilerServer` | `void Broadcast(RemoteProfilerMessageType type, byte[] payload, RemoteDataChannel? channelFilter = null)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 427 |
| `BroadcastFrameData` | `RemoteProfilerServer` | `void BroadcastFrameData(RemoteFrameDataMessage frameData)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 442 |
| `BroadcastRaw` | `RemoteProfilerServer` | `void BroadcastRaw(RemoteProfilerMessageType type, byte[] data, RemoteDataChannel channel)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 458 |
| `Budget` | `ProfilerReportSystem` | `PerformanceBudget Budget` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 150 |
| `BudgetChecks` | `ProfilerReport` | `Dictionary<string, bool> BudgetChecks` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 491 |
| `BudgetWarnings` | `ProfilerReport` | `List<string> BudgetWarnings` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 492 |
| `BufferMemoryMB` | `GPUOverlayData` | `double BufferMemoryMB` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 32 |
| `BufferMemoryMB` | `ProfilerReport` | `double BufferMemoryMB` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 462 |
| `BufferedLogSink` | `BufferedLogSink` | `BufferedLogSink(int maxEntries = 1000)` | `YamaEngine/Diagnostics/Logger.cs` | 230 |
| `BytesReceived` | `NetworkTrafficStats` | `long BytesReceived` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 15 |
| `BytesReceivedPerSecond` | `NetworkProfiler` | `long BytesReceivedPerSecond` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 46 |
| `BytesSent` | `NetworkTrafficStats` | `long BytesSent` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 14 |
| `BytesSentPerSecond` | `NetworkProfiler` | `long BytesSentPerSecond` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 43 |
| `CPU` | `Colors` | `const uint CPU = 0xFFFFCC00;        // 黄色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 91 |
| `CPU` | `Profiler` | `CPUProfiler CPU` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 724 |
| `CPU` | `SystemInfo` | `string CPU` | `YamaEngine/Diagnostics/CrashReporter.cs` | 98 |
| `CPUCores` | `SystemInfo` | `int CPUCores` | `YamaEngine/Diagnostics/CrashReporter.cs` | 99 |
| `CPUTimeChart` | `ProfilerOverlaySystem` | `FrameTimeChartData CPUTimeChart` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 165 |
| `CPUTimeMs` | `RemoteFrameDataMessage` | `double CPUTimeMs` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 191 |
| `CallCount` | `CPUHotSpot` | `int CallCount` | `YamaEngine/EngineSubsystemScaffold.cs` | 292 |
| `CallCount` | `ProfileSampleStats` | `long CallCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 81 |
| `CallStack` | `MemoryAllocRecord` | `readonly string? CallStack` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 24 |
| `CallTreeNode` | `CallTreeNode` | `CallTreeNode(string name, ProfilerThreadType threadType)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 149 |
| `Capture` | `AdvancedCrashReportBuilder` | `AdvancedCrashReport Capture(Exception exception)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 149 |
| `CaptureCallStack` | `MemoryTracker` | `static bool CaptureCallStack` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 73 |
| `CapturedFrameCount` | `FrameDebugger` | `static int CapturedFrameCount` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 22 |
| `CatchExceptions` | `AssertSettings` | `static bool CatchExceptions` | `YamaEngine/Diagnostics/Assert.cs` | 45 |
| `Category` | `AdvancedLogEntry` | `readonly string Category` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 68 |
| `Category` | `FrameEvent` | `string Category` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 136 |
| `Category` | `LogEntry` | `LogCategory Category` | `YamaEngine/Diagnostics/Logger.cs` | 63 |
| `Category` | `ProfilerEvent` | `string Category` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 241 |
| `Category` | `ProfilerMarker` | `ProfilerCategory Category` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 76 |
| `CheckRegression` | `Profiler` | `List<RegressionCheckResult> CheckRegression(ProfilerReportData baseline)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 985 |
| `CheckRegression` | `ProfilerReport` | `List<RegressionCheckResult> CheckRegression(` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 618 |
| `Children` | `CallTreeNode` | `List<CallTreeNode> Children` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 141 |
| `Children` | `ProfilerSample` | `List<ProfilerSample> Children` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 167 |
| `CircularLogBuffer` | `CircularLogBuffer` | `CircularLogBuffer(int capacity = 500)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 196 |
| `CleanupOldRecoveries` | `RecoverySystem` | `void CleanupOldRecoveries(int keepCount)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 272 |
| `Clear` | `BufferedLogSink` | `void Clear()` | `YamaEngine/Diagnostics/Logger.cs` | 250 |
| `Clear` | `FrameDebugger` | `static void Clear()` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 41 |
| `Clear` | `LogConsoleSystem` | `static void Clear()` | `YamaEngine/Diagnostics/LogConsoleSystem.cs` | 38 |
| `Clear` | `ProfilerThread` | `void Clear()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 269 |
| `ClearSinks` | `Log` | `static void ClearSinks()` | `YamaEngine/Diagnostics/Logger.cs` | 306 |
| `ClientId` | `RemoteClientInfo` | `Guid ClientId` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 164 |
| `ClientName` | `RemoteClientInfo` | `string ClientName` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 181 |
| `ColorARGB` | `ProfilerMarker` | `uint ColorARGB` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 78 |
| `ColorArgb` | `ProfilerEvent` | `uint ColorArgb` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 246 |
| `CompareReports` | `ProfilerReportSystem` | `ReportComparison CompareReports(ProfilerReport a, ProfilerReport b)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 370 |
| `Confidence` | `AudioBottleneckResult` | `double Confidence` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 240 |
| `Confidence` | `BottleneckDetection` | `double Confidence` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 52 |
| `ConfigureFromFile` | `CrashReporter` | `static void ConfigureFromFile(string configPath)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 551 |
| `ConnectAsync` | `RemoteProfilerClient` | `async Task<bool> ConnectAsync()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 545 |
| `ConnectedAt` | `RemoteClientInfo` | `DateTime ConnectedAt` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 170 |
| `ConnectedClients` | `RemoteProfilerServer` | `IReadOnlyList<RemoteClientInfo> ConnectedClients` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 211 |
| `ConnectionCount` | `NetworkProfiler` | `int ConnectionCount` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 55 |
| `ConnectionCount` | `ProfilerReportData` | `int ConnectionCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 416 |
| `Count` | `AdvancedProfileSummary` | `readonly int Count` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 12 |
| `Count` | `CapabilityFeatureLedger` | `const int Count = 82` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 31 |
| `Count` | `FrameTimeChartData` | `int Count` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 78 |
| `Count` | `MemoryAllocRecord` | `readonly int Count` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 23 |
| `Count` | `SubsystemCapabilityProbe` | `const int Count = 25` | `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs` | 12 |
| `CountIn` | `SubsystemRegistry` | `static int CountIn(string domain)` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3398 |
| `Counters` | `GPUProfiler` | `Dictionary<GPUCounter, long> Counters` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 64 |
| `Coverage` | `CapabilityFeatureLedger` | `static double Coverage()` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 153 |
| `Coverage` | `CapabilityParityMatrix` | `static double Coverage()` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 85 |
| `CpuMs` | `FrameStatsPanel` | `float CpuMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 703 |
| `CpuProfilingEnabled` | `Profiler` | `bool CpuProfilingEnabled` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 754 |
| `CpuScope` | `ProfilerColors` | `const uint CpuScope = 0xFF4CAF50` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 691 |
| `CrashHandler` | `CrashHandler` | `CrashHandler(string crashesDirectory, string engineVersion = "1.0.0")` | `YamaEngine/Diagnostics/CrashReporter.cs` | 305 |
| `CreateSnapshot` | `MemoryProfiler` | `MemorySnapshot CreateSnapshot()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 69 |
| `CurrentDepth` | `ProfilerThread` | `int CurrentDepth` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 200 |
| `CurrentFPS` | `CPUProfiler` | `float CurrentFPS` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 81 |
| `CurrentFPS` | `FPSStatistics` | `double CurrentFPS` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 25 |
| `CurrentFPS` | `ProfilerReport` | `double CurrentFPS` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 446 |
| `CurrentFrame` | `CPUProfiler` | `CPUFrameTiming CurrentFrame` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 49 |
| `CurrentFrame` | `EngineStateInfo` | `ulong CurrentFrame` | `YamaEngine/Diagnostics/CrashReporter.cs` | 112 |
| `CurrentFrameGpuMs` | `GPUProfiler` | `float CurrentFrameGpuMs` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 67 |
| `CurrentRTTMs` | `NetworkLatencyStats` | `double CurrentRTTMs` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 21 |
| `CurrentSample` | `ProfilerThread` | `ProfilerSample? CurrentSample` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 266 |
| `CurrentScene` | `EngineStateInfo` | `string CurrentScene` | `YamaEngine/Diagnostics/CrashReporter.cs` | 109 |
| `CurrentUsageBytes` | `MemoryStats` | `long CurrentUsageBytes` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 40 |
| `CurrentValue` | `RegressionCheckResult` | `double CurrentValue` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 429 |
| `CustomData` | `AdvancedCrashReport` | `Dictionary<string, string> CustomData` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 122 |
| `CustomData` | `CrashReport` | `Dictionary<string, string> CustomData` | `YamaEngine/Diagnostics/CrashReporter.cs` | 34 |
| `CycleNextMode` | `ProfilerOverlaySystem` | `void CycleNextMode()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 228 |
| `CyclePrevMode` | `ProfilerOverlaySystem` | `void CyclePrevMode()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 234 |
| `Debug` | `Log` | `static void Debug(string message, LogCategory category = LogCategory.Default,` | `YamaEngine/Diagnostics/Logger.cs` | 352 |
| `Debug` | `Logger` | `static void Debug(string message, LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 414 |
| `DecodeCacheBytes` | `AudioMemoryStats` | `long DecodeCacheBytes` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 147 |
| `DecodeMs` | `AudioCPUStats` | `double DecodeMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 58 |
| `Depth` | `ProfilerSample` | `int Depth` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 165 |
| `Description` | `AudioBottleneckResult` | `string Description` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 242 |
| `Description` | `AudioEvent` | `string Description` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 211 |
| `Description` | `BottleneckDetection` | `string Description` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 56 |
| `Description` | `GPUDetectedBottleneck` | `string Description` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 39 |
| `Description` | `ProfilerMarker` | `string Description` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 82 |
| `Description` | `RegressionCheckResult` | `string Description` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 431 |
| `DetectBottleneck` | `AudioProfiler` | `AudioBottleneckResult DetectBottleneck()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 421 |
| `DetectBottleneck` | `GPUProfiler` | `GPUDetectedBottleneck DetectBottleneck()` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 114 |
| `DetectBottlenecks` | `ProfilerReportSystem` | `List<BottleneckDetection> DetectBottlenecks(ProfilerReport report)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 268 |
| `DetectLeaks` | `MemoryProfiler` | `List<LeakSuspect> DetectLeaks()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 91 |
| `DetectedBottleneck` | `GPUProfiler` | `GPUBottleneckType DetectedBottleneck` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 58 |
| `Diagnostics` | `CapabilityFeatureLedger` | `static string Diagnostics()` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 178 |
| `Diagnostics` | `CapabilityParityMatrix` | `static string Diagnostics()` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 122 |
| `Diagnostics` | `SubsystemCapabilityProbe` | `static string Diagnostics()` | `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs` | 98 |
| `Diagnostics` | `SubsystemRegistry` | `static string Diagnostics()` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3432 |
| `Disable` | `RecoverySystem` | `void Disable()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 242 |
| `Disconnect` | `RemoteProfilerClient` | `void Disconnect()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 572 |
| `Dispose` | `CrashHandler` | `void Dispose()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 526 |
| `Dispose` | `FileLogSink` | `void Dispose()` | `YamaEngine/Diagnostics/Logger.cs` | 191 |
| `Dispose` | `ProfilerSampleScope` | `void Dispose()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 566 |
| `Dispose` | `ProfilingScope` | `void Dispose()` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 217 |
| `Dispose` | `RecoverySystem` | `void Dispose()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 283 |
| `Dispose` | `RemoteProfilerClient` | `void Dispose()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 769 |
| `Dispose` | `RemoteProfilerServer` | `void Dispose()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 494 |
| `DoesNotThrow` | `Assert` | `static void DoesNotThrow(Action action, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 271 |
| `DomainCount` | `SubsystemRegistry` | `const int DomainCount = 39` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 13 |
| `DomainCounts` | `SubsystemRegistry` | `static Dictionary<string, int> DomainCounts()` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3386 |
| `Domains` | `FeatureEvidence` | `readonly string Domains` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 14 |
| `Domains` | `ParityEvidence` | `readonly string Domains` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 13 |
| `DrawCallChange` | `ReportComparison` | `int DrawCallChange` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 118 |
| `DrawCalls` | `FrameStatsPanel` | `int DrawCalls` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 705 |
| `DrawCalls` | `GPUOverlayData` | `int DrawCalls` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 26 |
| `DrawCalls` | `ProfilerReport` | `int DrawCalls` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 456 |
| `DrawCalls` | `RemoteFrameDataMessage` | `int DrawCalls` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 194 |
| `DrawCalls` | `RenderPassStats` | `int DrawCalls` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 19 |
| `DrawCalls` | `TrendDataPoint` | `int DrawCalls` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 136 |
| `DurationMs` | `ProfilerReport` | `double DurationMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 441 |
| `DurationMs` | `ProfilerSample` | `double DurationMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 157 |
| `DurationMs` | `ProfilerSession` | `double DurationMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 293 |
| `DurationMs` | `ProfilerSessionSummary` | `double DurationMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 533 |
| `DurationMs` | `RenderPassStats` | `double DurationMs` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 18 |
| `DurationSeconds` | `ProfilerReportData` | `double DurationSeconds` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 390 |
| `DurationUs` | `FrameEvent` | `long DurationUs` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 139 |
| `EffectBufferBytes` | `AudioMemoryStats` | `long EffectBufferBytes` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 151 |
| `EmitCounter` | `Profiler` | `void EmitCounter(string name, string category, double value, uint color = 0)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 924 |
| `EmitInstant` | `Profiler` | `void EmitInstant(string name, string category, uint color = 0)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 916 |
| `Enable` | `RecoverySystem` | `void Enable()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 241 |
| `EnableSlowAssertions` | `AssertSettings` | `static bool EnableSlowAssertions` | `YamaEngine/Diagnostics/Assert.cs` | 48 |
| `Enabled` | `CrashReporterConfig` | `bool Enabled` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 31 |
| `EndCpuScope` | `Profiler` | `void EndCpuScope()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 813 |
| `EndFrame` | `MemoryProfiler` | `void EndFrame()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 95 |
| `EndFrame` | `PerformanceMonitor` | `static void EndFrame()` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 46 |
| `EndFrame` | `Profiler` | `void EndFrame(float frameMs)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 871 |
| `EndSample` | `CPUProfiler` | `static double EndSample(string name)` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 55 |
| `EndSample` | `GPUProfiler` | `static double EndSample(string name)` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 73 |
| `EndSample` | `Profiler` | `static void EndSample()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 791 |
| `EndSample` | `ProfilerThread` | `ProfilerSample? EndSample()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 241 |
| `EndSampleAndGetDuration` | `ProfilerThread` | `double EndSampleAndGetDuration()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 259 |
| `EndTimestamp` | `ProfilerSample` | `long EndTimestamp` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 155 |
| `EngineState` | `CrashReport` | `EngineStateInfo EngineState` | `YamaEngine/Diagnostics/CrashReporter.cs` | 31 |
| `EngineVersion` | `AdvancedCrashReport` | `string EngineVersion` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 118 |
| `EngineVersion` | `CrashReport` | `string EngineVersion` | `YamaEngine/Diagnostics/CrashReporter.cs` | 24 |
| `EngineVersion` | `CrashReporterConfig` | `string EngineVersion` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 37 |
| `EntityCount` | `EngineStateInfo` | `int EntityCount` | `YamaEngine/Diagnostics/CrashReporter.cs` | 110 |
| `Entries` | `BufferedLogSink` | `IReadOnlyList<LogEntry> Entries` | `YamaEngine/Diagnostics/Logger.cs` | 225 |
| `Entries` | `InMemoryAdvancedLogSink` | `List<AdvancedLogEntry> Entries` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 87 |
| `Error` | `Log` | `static void Error(string message, LogCategory category = LogCategory.Default,` | `YamaEngine/Diagnostics/Logger.cs` | 364 |
| `Error` | `Logger` | `static void Error(string message, LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 420 |
| `ErrorCount` | `ProjectDiagnosticsReport` | `int ErrorCount` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 132 |
| `ErrorF` | `Log` | `static void ErrorF(string format, LogCategory category, params object[] args)` | `YamaEngine/Diagnostics/Logger.cs` | 379 |
| `EvaluateQuality` | `NetworkProfiler` | `NetworkQuality EvaluateQuality()` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 78 |
| `EventType` | `AudioEvent` | `AudioEventType EventType` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 208 |
| `Events` | `FrameSnapshot` | `FrameEvent[] Events` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 128 |
| `Exception` | `Log` | `static void Exception(Exception ex, string context = "",` | `YamaEngine/Diagnostics/Logger.cs` | 383 |
| `Exception` | `Logger` | `static void Exception(Exception ex, string context = "", LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 424 |
| `ExceptionMessage` | `CrashReport` | `string ExceptionMessage` | `YamaEngine/Diagnostics/CrashReporter.cs` | 26 |
| `ExceptionType` | `AdvancedCrashReport` | `string ExceptionType` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 119 |
| `ExceptionType` | `CrashReport` | `string ExceptionType` | `YamaEngine/Diagnostics/CrashReporter.cs` | 25 |
| `ExecutedCount` | `CapabilityFeatureLedger` | `const int ExecutedCount = 81` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 33 |
| `ExecutedGroupCount` | `CapabilityParityMatrix` | `const int ExecutedGroupCount = 18` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 37 |
| `Execution` | `FeatureEvidence` | `readonly int Execution` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 16 |
| `Execution` | `ParityEvidence` | `readonly int Execution` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 15 |
| `ExportCSV` | `ProfilerReportSystem` | `string ExportCSV(ProfilerReport report)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 600 |
| `ExportCapture` | `FrameDebugger` | `static void ExportCapture(string filePath)` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 98 |
| `ExportChromeTracingJson` | `Profiler` | `string ExportChromeTracingJson()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 934 |
| `ExportDirectory` | `ProjectDiagnosticsOptions` | `string ExportDirectory` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 125 |
| `ExportHTML` | `ProfilerReport` | `string ExportHTML(ProfilerReportData data)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 532 |
| `ExportHTML` | `ProfilerReportSystem` | `string ExportHTML(ProfilerReport report)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 527 |
| `ExportJSON` | `ProfilerReport` | `string ExportJSON(ProfilerReportData data)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 525 |
| `ExportJSON` | `ProfilerReportSystem` | `string ExportJSON(ProfilerReport report)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 457 |
| `ExportToFile` | `ProfilerReportSystem` | `void ExportToFile(ProfilerReport report, string path, string format = "json")` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 629 |
| `FPS` | `FrameSnapshot` | `double FPS` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 130 |
| `FPS` | `PerformanceMonitor` | `static int FPS` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 33 |
| `FPS` | `RemoteFrameDataMessage` | `double FPS` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 193 |
| `FPSChange` | `ReportComparison` | `double FPSChange` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 112 |
| `FPSWarningThreshold` | `PerformanceBudget` | `double FPSWarningThreshold` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 82 |
| `FPS_0_1Percent` | `FPSStatistics` | `double FPS_0_1Percent` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 31 |
| `FPS_0_1Percent` | `ProfilerReport` | `double FPS_0_1Percent` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 452 |
| `FPS_1Percent` | `FPSStatistics` | `double FPS_1Percent` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 30 |
| `FPS_1Percent` | `ProfilerReport` | `double FPS_1Percent` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 451 |
| `Fatal` | `Log` | `static void Fatal(string message, LogCategory category = LogCategory.Default,` | `YamaEngine/Diagnostics/Logger.cs` | 368 |
| `Fatal` | `Logger` | `static void Fatal(string message, LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 422 |
| `Feature` | `FeatureEvidence` | `readonly string Feature` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 13 |
| `FeatureEvidence` | `FeatureEvidence` | `FeatureEvidence(string group, string feature, string domains,` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 19 |
| `FileLogSink` | `FileLogSink` | `FileLogSink(string directory, string fileName = "YamaEngine.log")` | `YamaEngine/Diagnostics/Logger.cs` | 152 |
| `Find` | `SubsystemRegistry` | `static Type? Find(string fullName)` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3368 |
| `Flush` | `BufferedLogSink` | `void Flush()` | `YamaEngine/Diagnostics/Logger.cs` | 248 |
| `Flush` | `CallbackLogSink` | `void Flush()` | `YamaEngine/Diagnostics/Logger.cs` | 214 |
| `Flush` | `ConsoleLogSink` | `void Flush()` | `YamaEngine/Diagnostics/Logger.cs` | 141 |
| `Flush` | `FileLogSink` | `void Flush()` | `YamaEngine/Diagnostics/Logger.cs` | 183 |
| `Flush` | `Log` | `static void Flush()` | `YamaEngine/Diagnostics/Logger.cs` | 394 |
| `ForGroup` | `CapabilityFeatureLedger` | `static FeatureEvidence[] ForGroup(string group)` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 133 |
| `ForceReport` | `CrashReporter` | `static void ForceReport(Exception ex)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 571 |
| `FormattedMessage` | `LogEntry` | `string FormattedMessage` | `YamaEngine/Diagnostics/Logger.cs` | 88 |
| `FormattedValue` | `OverlayMetricData` | `string FormattedValue` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 121 |
| `Fps` | `FrameStatsPanel` | `float Fps` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 701 |
| `FrameCount` | `ProfilerReport` | `int FrameCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 442 |
| `FrameCount` | `ProfilerSession` | `ulong FrameCount` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 310 |
| `FrameCount` | `ProfilerSessionSummary` | `ulong FrameCount` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 534 |
| `FrameMs` | `FrameStatsPanel` | `float FrameMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 702 |
| `FrameNumber` | `CPUFrameTiming` | `ulong FrameNumber` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 17 |
| `FrameNumber` | `FrameSnapshot` | `int FrameNumber` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 124 |
| `FrameNumber` | `FrameStatsPanel` | `ulong FrameNumber` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 700 |
| `FrameNumber` | `Profiler` | `ulong FrameNumber` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 908 |
| `FrameNumber` | `ProfilerReport` | `int FrameNumber` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 443 |
| `FrameNumber` | `RemoteFrameDataMessage` | `ulong FrameNumber` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 189 |
| `FrameSelfMs` | `CallTreeNode` | `double FrameSelfMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 146 |
| `FrameTimeChangeMs` | `ReportComparison` | `double FrameTimeChangeMs` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 114 |
| `FrameTimeChart` | `ProfilerOverlaySystem` | `FrameTimeChartData FrameTimeChart` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 164 |
| `FrameTimeHistory` | `ProfilerReportData` | `float[] FrameTimeHistory` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 419 |
| `FrameTimeMs` | `PerformanceMonitor` | `static float FrameTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 32 |
| `FrameTimeMs` | `RemoteFrameDataMessage` | `double FrameTimeMs` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 190 |
| `FrameTotalMs` | `CallTreeNode` | `double FrameTotalMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 147 |
| `FreeCount` | `MemoryStats` | `int FreeCount` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 42 |
| `FreeMemoryMB` | `SystemInfo` | `ulong FreeMemoryMB` | `YamaEngine/Diagnostics/CrashReporter.cs` | 103 |
| `FromJson` | `CrashReporterConfig` | `static CrashReporterConfig FromJson(string json)` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 49 |
| `FunctionName` | `CPUHotSpot` | `string FunctionName` | `YamaEngine/EngineSubsystemScaffold.cs` | 290 |
| `GPU` | `Colors` | `const uint GPU = 0xFF0088FF;         // 蓝色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 92 |
| `GPU` | `Profiler` | `GPUProfiler GPU` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 727 |
| `GPU` | `SystemInfo` | `string GPU` | `YamaEngine/Diagnostics/CrashReporter.cs` | 100 |
| `GPUBottleneckDescription` | `ProfilerReport` | `string GPUBottleneckDescription` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 464 |
| `GPUCounters` | `ProfilerReportData` | `Dictionary<GPUCounter, long> GPUCounters` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 405 |
| `GPUDriver` | `SystemInfo` | `string GPUDriver` | `YamaEngine/Diagnostics/CrashReporter.cs` | 101 |
| `GPUTimeChart` | `ProfilerOverlaySystem` | `FrameTimeChartData GPUTimeChart` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 166 |
| `GPUTimeMs` | `RemoteFrameDataMessage` | `double GPUTimeMs` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 192 |
| `Gaps` | `CapabilityFeatureLedger` | `static string[] Gaps()` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 144 |
| `Gaps` | `CapabilityParityMatrix` | `static string[] Gaps()` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 76 |
| `Generate` | `ProfilerReport` | `ProfilerReportData Generate(Profiler profiler)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 495 |
| `GenerateOverlayText` | `ProfilerOverlaySystem` | `string GenerateOverlayText()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 360 |
| `GenerateReport` | `EngineHealthReport` | `static string GenerateReport()` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 237 |
| `GenerateReport` | `MemoryProfiler` | `static string GenerateReport()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 41 |
| `GenerateReport` | `MemoryTracker` | `static string GenerateReport()` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 167 |
| `GenerateReport` | `Profiler` | `ProfilerReportData GenerateReport()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 974 |
| `GenerateReport` | `ProfilerReportSystem` | `ProfilerReport GenerateReport(` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 158 |
| `GeneratedAt` | `ProfilerReport` | `DateTime GeneratedAt` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 440 |
| `GeneratedAt` | `ProfilerReportData` | `DateTime GeneratedAt` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 389 |
| `GetAllCategoryBytes` | `MemoryProfiler` | `Dictionary<MemoryCategory, long> GetAllCategoryBytes()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 81 |
| `GetAllMetrics` | `ProfilerOverlaySystem` | `IReadOnlyDictionary<OverlayMetric, OverlayMetricData> GetAllMetrics()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 505 |
| `GetAllModuleStats` | `MemoryTracker` | `static IEnumerable<KeyValuePair<string, MemoryStats>> GetAllModuleStats()` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 93 |
| `GetAllSamples` | `ProfilerSession` | `List<ProfilerSample> GetAllSamples()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 356 |
| `GetBufferUnderrunCount` | `AudioProfiler` | `int GetBufferUnderrunCount()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 406 |
| `GetCPUStats` | `AudioProfiler` | `AudioCPUStats GetCPUStats()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 305 |
| `GetCapturedFrames` | `FrameDebugger` | `static FrameSnapshot[] GetCapturedFrames()` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 86 |
| `GetCategoryBytes` | `MemoryProfiler` | `long GetCategoryBytes(MemoryCategory category)` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 63 |
| `GetCategoryUsage` | `MemoryProfiler` | `Dictionary<MemoryCategory, long> GetCategoryUsage()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 87 |
| `GetDefaultColor` | `Colors` | `static uint GetDefaultColor(ProfilerCategory category)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 111 |
| `GetElapsedMs` | `Profiler` | `double GetElapsedMs(long startTimestamp)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 804 |
| `GetEvents` | `AudioProfiler` | `IReadOnlyList<AudioEvent> GetEvents()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 396 |
| `GetFPSColor` | `ProfilerOverlaySystem` | `uint GetFPSColor()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 392 |
| `GetFPSColorHex` | `ProfilerOverlaySystem` | `string GetFPSColorHex()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 404 |
| `GetFPSStatistics` | `CPUProfiler` | `FPSStatistics GetFPSStatistics()` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 104 |
| `GetFrameReport` | `PerformanceMonitor` | `static string GetFrameReport()` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 71 |
| `GetFrameTimeHistory` | `CPUProfiler` | `float[] GetFrameTimeHistory()` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 148 |
| `GetFrameTimeHistory` | `Profiler` | `float[] GetFrameTimeHistory()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 899 |
| `GetFrameTimeHistory` | `ProfilerSession` | `double[] GetFrameTimeHistory()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 473 |
| `GetGpuTimeHistory` | `GPUProfiler` | `float[] GetGpuTimeHistory()` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 129 |
| `GetHotSpots` | `CPUProfiler` | `List<CPUHotSpot> GetHotSpots(CallTreeNode? root, int count = 10)` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 129 |
| `GetHudText` | `Profiler` | `string GetHudText()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 854 |
| `GetLastBottleneck` | `AudioProfiler` | `AudioBottleneckResult GetLastBottleneck()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 474 |
| `GetLastFrame` | `FrameDebugger` | `static FrameSnapshot? GetLastFrame()` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 92 |
| `GetLatencyStats` | `NetworkProfiler` | `NetworkLatencyStats GetLatencyStats()` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 68 |
| `GetLatestRecoveryPath` | `RecoverySystem` | `string? GetLatestRecoveryPath()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 257 |
| `GetManagedMemoryMB` | `MemoryProfiler` | `static double GetManagedMemoryMB()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 37 |
| `GetMemoryStats` | `AudioProfiler` | `AudioMemoryStats GetMemoryStats()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 319 |
| `GetMemoryUsage` | `Profiler` | `long GetMemoryUsage(MemoryCategory category)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 851 |
| `GetMetricData` | `ProfilerOverlaySystem` | `OverlayMetricData? GetMetricData(OverlayMetric metric)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 499 |
| `GetModuleStats` | `MemoryTracker` | `static MemoryStats GetModuleStats(string module)` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 88 |
| `GetOrCreateChild` | `CallTreeNode` | `CallTreeNode GetOrCreateChild(string name, ProfilerThreadType threadType)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 156 |
| `GetOrCreateMarker` | `ProfilerSession` | `ProfilerMarker GetOrCreateMarker(string name, ProfilerCategory category, uint? color = null)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 396 |
| `GetOrCreateThread` | `ProfilerSession` | `ProfilerThread GetOrCreateThread(int threadId, string threadName, ProfilerThreadType threadType = ProfilerThreadType.Other)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 409 |
| `GetOrderedValues` | `FrameTimeChartData` | `float[] GetOrderedValues()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 94 |
| `GetOverlay` | `GPUProfiler` | `GPUOverlayData GetOverlay()` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 98 |
| `GetPlayCounts` | `AudioProfiler` | `IReadOnlyDictionary<string, int> GetPlayCounts()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 399 |
| `GetRecent` | `CircularLogBuffer` | `List<string> GetRecent(int count)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 211 |
| `GetRecentUnderrunCount` | `AudioProfiler` | `int GetRecentUnderrunCount(double minutes = 1.0)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 409 |
| `GetReportHistory` | `ProfilerReportSystem` | `IReadOnlyList<ProfilerReport> GetReportHistory()` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 641 |
| `GetRootNode` | `Profiler` | `CallTreeNode? GetRootNode()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 834 |
| `GetSourceStats` | `AudioProfiler` | `AudioSourceStats GetSourceStats()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 287 |
| `GetSummary` | `NetworkProfiler` | `string GetSummary()` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 87 |
| `GetSummary` | `ProfilerSession` | `ProfilerSessionSummary GetSummary()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 485 |
| `GetThreadType` | `ProfilingScopeTimer` | `static ProfilerThreadType GetThreadType()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 203 |
| `GetThreadUtilization` | `CPUProfiler` | `Dictionary<string, double> GetThreadUtilization()` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 125 |
| `GetTimestamp` | `Profiler` | `long GetTimestamp()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 801 |
| `GetTrafficStats` | `NetworkProfiler` | `NetworkTrafficStats GetTrafficStats()` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 58 |
| `GetTrendHistory` | `ProfilerReportSystem` | `IReadOnlyList<TrendDataPoint> GetTrendHistory()` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 422 |
| `GlobalMinimumLevel` | `Log` | `static LogLevel GlobalMinimumLevel` | `YamaEngine/Diagnostics/Logger.cs` | 261 |
| `GlobalStats` | `MemoryTracker` | `static MemoryStats GlobalStats` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 76 |
| `GpuMemoryTotalMb` | `FrameStatsPanel` | `float GpuMemoryTotalMb` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 712 |
| `GpuMemoryUsedMb` | `FrameStatsPanel` | `float GpuMemoryUsedMb` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 711 |
| `GpuMs` | `FrameStatsPanel` | `float GpuMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 704 |
| `GpuPass` | `ProfilerColors` | `const uint GpuPass = 0xFF2196F3` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 692 |
| `GpuProfilingEnabled` | `Profiler` | `bool GpuProfilingEnabled` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 757 |
| `GpuTimeChangeMs` | `ReportComparison` | `double GpuTimeChangeMs` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 120 |
| `GpuTimeHistory` | `ProfilerReportData` | `float[] GpuTimeHistory` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 420 |
| `Group` | `FeatureEvidence` | `readonly string Group` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 12 |
| `Group` | `ParityEvidence` | `readonly string Group` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 12 |
| `GroupCount` | `CapabilityFeatureLedger` | `const int GroupCount = 18` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 32 |
| `GroupCount` | `CapabilityParityMatrix` | `const int GroupCount = 18` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 36 |
| `HandleCrash` | `CrashHandler` | `void HandleCrash(Exception ex, bool isTerminating)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 349 |
| `HandleKeyDown` | `ProfilerOverlaySystem` | `void HandleKeyDown(string key, bool ctrl = false, bool shift = false)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 247 |
| `Handler` | `CrashReporter` | `static CrashHandler? Handler` | `YamaEngine/Diagnostics/CrashReporter.cs` | 563 |
| `HasRegression` | `RegressionCheckResult` | `bool HasRegression` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 426 |
| `HeaderSize` | `RemoteProfilerProtocol` | `const int HeaderSize = 16` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 101 |
| `HistorySize` | `FrameTimeChartData` | `const int HistorySize = 240` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 80 |
| `Host` | `RemoteProfilerClient` | `string Host` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 510 |
| `HotSpots` | `ProfilerReportData` | `List<CPUHotSpot> HotSpots` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 397 |
| `HudEnabled` | `Profiler` | `bool HudEnabled` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 760 |
| `IO` | `Colors` | `const uint IO = 0xFFFF8800;          // 橙色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 99 |
| `IndexOf` | `SubsystemRegistry` | `static int IndexOf(Type t)` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3377 |
| `Info` | `AdvancedStructuredLogger` | `void Info(string category, string message)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 98 |
| `Info` | `Log` | `static void Info(string message, LogCategory category = LogCategory.Default,` | `YamaEngine/Diagnostics/Logger.cs` | 356 |
| `Info` | `Logger` | `static void Info(string message, LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 416 |
| `InfoF` | `Log` | `static void InfoF(string format, LogCategory category, params object[] args)` | `YamaEngine/Diagnostics/Logger.cs` | 373 |
| `Initialize` | `CrashReporter` | `static void Initialize(string crashesDirectory, string engineVersion = "1.0.0")` | `YamaEngine/Diagnostics/CrashReporter.cs` | 540 |
| `Initialize` | `LogConsoleSystem` | `static void Initialize()` | `YamaEngine/Diagnostics/LogConsoleSystem.cs` | 25 |
| `InnerException` | `CrashReport` | `string InnerException` | `YamaEngine/Diagnostics/CrashReporter.cs` | 28 |
| `Input` | `Colors` | `const uint Input = 0xFFAAAAFF;       // 淡蓝` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 101 |
| `Instance` | `Profiler` | `static Profiler Instance` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 742 |
| `Invoke` | `SubsystemCapabilityProbe` | `static string? Invoke(int index)` | `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs` | 48 |
| `InvokeAll` | `SubsystemCapabilityProbe` | `static string[] InvokeAll()` | `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs` | 89 |
| `IsBackground` | `ThreadSnapshot` | `bool IsBackground` | `YamaEngine/Diagnostics/CrashReporter.cs` | 122 |
| `IsCapturing` | `FrameDebugger` | `static bool IsCapturing` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 19 |
| `IsConnected` | `RemoteClientInfo` | `bool IsConnected` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 178 |
| `IsConnected` | `RemoteProfilerClient` | `bool IsConnected` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 508 |
| `IsDrawCallsOverBudget` | `PerformanceBudget` | `bool IsDrawCallsOverBudget(int drawCalls)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 96 |
| `IsEnabled` | `BufferedLogSink` | `bool IsEnabled(LogLevel level)` | `YamaEngine/Diagnostics/Logger.cs` | 235 |
| `IsEnabled` | `CallbackLogSink` | `bool IsEnabled(LogLevel level)` | `YamaEngine/Diagnostics/Logger.cs` | 206 |
| `IsEnabled` | `ConsoleLogSink` | `bool IsEnabled(LogLevel level)` | `YamaEngine/Diagnostics/Logger.cs` | 124 |
| `IsEnabled` | `FileLogSink` | `bool IsEnabled(LogLevel level)` | `YamaEngine/Diagnostics/Logger.cs` | 171 |
| `IsEnabled` | `LogConsoleSystem` | `static bool IsEnabled` | `YamaEngine/Diagnostics/LogConsoleSystem.cs` | 19 |
| `IsEnabled` | `MemoryTracker` | `static bool IsEnabled` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 65 |
| `IsFalse` | `Assert` | `static void IsFalse(bool condition, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 222 |
| `IsFrameTimeOverBudget` | `PerformanceBudget` | `bool IsFrameTimeOverBudget(double frameTimeMs)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 87 |
| `IsGpuTimeOverBudget` | `PerformanceBudget` | `bool IsGpuTimeOverBudget(double gpuMs)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 93 |
| `IsMemoryOverBudget` | `PerformanceBudget` | `bool IsMemoryOverBudget(long memoryBytes)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 90 |
| `IsNotNull` | `Assert` | `static void IsNotNull(object? obj, string name = "value",` | `YamaEngine/Diagnostics/Assert.cs` | 104 |
| `IsNull` | `Assert` | `static void IsNull(object? obj, string name = "value",` | `YamaEngine/Diagnostics/Assert.cs` | 95 |
| `IsPlaying` | `EngineStateInfo` | `bool IsPlaying` | `YamaEngine/Diagnostics/CrashReporter.cs` | 114 |
| `IsRunning` | `RemoteProfilerServer` | `bool IsRunning` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 207 |
| `IsTrue` | `Assert` | `static void IsTrue(bool condition, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 216 |
| `IsVisible` | `ProfilerOverlaySystem` | `bool IsVisible` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 158 |
| `IsWarning` | `OverlayMetricData` | `bool IsWarning` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 127 |
| `Issues` | `ProjectDiagnosticsReport` | `List<ProjectDiagnosticIssue> Issues` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 131 |
| `Items` | `CapabilityFeatureLedger` | `static IReadOnlyList<FeatureEvidence> Items()` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 121 |
| `Items` | `CapabilityParityMatrix` | `static IReadOnlyList<ParityEvidence> Items()` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 63 |
| `KeyBindings` | `ProfilerOverlaySystem` | `OverlayKeyBindings KeyBindings` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 161 |
| `Label` | `FrameEvent` | `string Label` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 137 |
| `Label` | `FrameSnapshot` | `string Label` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 125 |
| `Label` | `OverlayMetricData` | `string Label` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 117 |
| `LastActiveAt` | `RemoteClientInfo` | `DateTime LastActiveAt` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 176 |
| `LastFPS` | `EngineStateInfo` | `double LastFPS` | `YamaEngine/Diagnostics/CrashReporter.cs` | 111 |
| `LeakCount` | `ProfilerReport` | `int LeakCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 471 |
| `LeakSuspects` | `ProfilerReportData` | `List<LeakSuspect> LeakSuspects` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 412 |
| `Level` | `AdvancedLogEntry` | `readonly string Level` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 67 |
| `Level` | `LogEntry` | `LogLevel Level` | `YamaEngine/Diagnostics/Logger.cs` | 62 |
| `LoadLatestRecovery` | `RecoverySystem` | `string? LoadLatestRecovery()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 265 |
| `LoadedDataBytes` | `AudioMemoryStats` | `long LoadedDataBytes` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 145 |
| `Log` | `CrashHandler` | `void Log(string? message)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 521 |
| `Log` | `CrashReporter` | `static void Log(string? message)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 565 |
| `LogBuffer` | `CrashHandler` | `CircularLogBuffer LogBuffer` | `YamaEngine/Diagnostics/CrashReporter.cs` | 319 |
| `LogEntry` | `LogEntry` | `LogEntry(` | `YamaEngine/Diagnostics/Logger.cs` | 70 |
| `LogOnFailure` | `AssertSettings` | `static bool LogOnFailure` | `YamaEngine/Diagnostics/Assert.cs` | 42 |
| `Magic` | `RemoteProfilerProtocol` | `const uint Magic = 0x53505246; // "SPRF" (Yama Profiler Remote)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 99 |
| `MainThreadMs` | `CPUFrameTiming` | `float MainThreadMs` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 18 |
| `ManagedBytes` | `MemorySnapshot` | `long ManagedBytes` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 16 |
| `ManagedMemoryBytes` | `ProfilerReport` | `long ManagedMemoryBytes` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 468 |
| `ManagedMemoryBytes` | `RemoteFrameDataMessage` | `long ManagedMemoryBytes` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 197 |
| `ManagedMemoryKb` | `FrameStatsPanel` | `long ManagedMemoryKb` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 709 |
| `ManagedThreadId` | `ThreadSnapshot` | `int ManagedThreadId` | `YamaEngine/Diagnostics/CrashReporter.cs` | 120 |
| `MarkDirty` | `ProfilerOverlay` | `void MarkDirty()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 298 |
| `Marker` | `ProfilerSample` | `ProfilerMarker Marker` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 151 |
| `MarkerCount` | `ProfilerSessionSummary` | `int MarkerCount` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 539 |
| `Markers` | `ProfilerSession` | `IReadOnlyDictionary<string, ProfilerMarker> Markers` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 344 |
| `MaxBufferedLogEntries` | `EngineHealthReport` | `static int MaxBufferedLogEntries` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 279 |
| `MaxEntries` | `LogConsoleSystem` | `static int MaxEntries` | `YamaEngine/Diagnostics/LogConsoleSystem.cs` | 22 |
| `MaxFPS` | `FPSStatistics` | `double MaxFPS` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 28 |
| `MaxFrameTimeMs` | `PerformanceMonitor` | `static float MaxFrameTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 35 |
| `MaxFrameTimeMs` | `ProfilerReport` | `double MaxFrameTimeMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 449 |
| `MaxFrameTimeMs` | `ProfilerSession` | `double MaxFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 312 |
| `MaxFrameTimeMs` | `ProfilerSessionSummary` | `double MaxFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 535 |
| `MaxMessageSize` | `RemoteProfilerProtocol` | `const int MaxMessageSize = 4 * 1024 * 1024; // 4MB` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 103 |
| `MaxMs` | `AdvancedProfileSummary` | `readonly double MaxMs` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 15 |
| `MaxMs` | `ProfileSampleStats` | `double MaxMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 83 |
| `MaxSources` | `AudioSourceStats` | `int MaxSources` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 28 |
| `Memory` | `Colors` | `const uint Memory = 0xFF888888;       // 灰色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 93 |
| `Memory` | `Profiler` | `MemoryProfiler Memory` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 730 |
| `Memory` | `ProfilerColors` | `const uint Memory = 0xFFFF9800` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 693 |
| `MemoryAllocRecord` | `MemoryAllocRecord` | `MemoryAllocRecord(string tag, long size, int count, string? callStack)` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 26 |
| `MemoryByCategory` | `ProfilerReportData` | `Dictionary<MemoryCategory, long> MemoryByCategory` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 411 |
| `MemoryBytes` | `RemoteFrameDataMessage` | `long MemoryBytes` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 196 |
| `MemoryCategoryBreakdown` | `ProfilerReport` | `Dictionary<string, long> MemoryCategoryBreakdown` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 473 |
| `MemoryChangeBytes` | `ReportComparison` | `long MemoryChangeBytes` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 116 |
| `MemoryLeakSummary` | `ProfilerReport` | `string MemoryLeakSummary` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 472 |
| `MemoryWarningThresholdPercent` | `PerformanceBudget` | `double MemoryWarningThresholdPercent` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 84 |
| `Message` | `AdvancedCrashReport` | `string Message` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 120 |
| `Message` | `AdvancedLogEntry` | `readonly string Message` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 69 |
| `Message` | `LogEntry` | `string Message` | `YamaEngine/Diagnostics/Logger.cs` | 64 |
| `Metadata` | `ProfilerSample` | `Dictionary<string, object>? Metadata` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 171 |
| `Metric` | `OverlayMetricData` | `OverlayMetric Metric` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 116 |
| `MetricName` | `RegressionCheckResult` | `string MetricName` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 427 |
| `Metrics` | `BottleneckDetection` | `Dictionary<string, double> Metrics` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 60 |
| `MinFPS` | `FPSStatistics` | `double MinFPS` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 29 |
| `MinFrameTimeMs` | `PerformanceMonitor` | `static float MinFrameTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 34 |
| `MinFrameTimeMs` | `ProfilerReport` | `double MinFrameTimeMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 450 |
| `MinFrameTimeMs` | `ProfilerSession` | `double MinFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 314 |
| `MinFrameTimeMs` | `ProfilerSessionSummary` | `double MinFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 536 |
| `MinMs` | `AdvancedProfileSummary` | `readonly double MinMs` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 14 |
| `MinMs` | `ProfileSampleStats` | `double MinMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 82 |
| `MinimumLevel` | `BufferedLogSink` | `LogLevel MinimumLevel` | `YamaEngine/Diagnostics/Logger.cs` | 220 |
| `MinimumLevel` | `CallbackLogSink` | `LogLevel MinimumLevel` | `YamaEngine/Diagnostics/Logger.cs` | 203 |
| `MinimumLevel` | `ConsoleLogSink` | `LogLevel MinimumLevel` | `YamaEngine/Diagnostics/Logger.cs` | 122 |
| `MinimumLevel` | `FileLogSink` | `LogLevel MinimumLevel` | `YamaEngine/Diagnostics/Logger.cs` | 147 |
| `MixingChannels` | `AudioSourceStats` | `int MixingChannels` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 30 |
| `MixingMs` | `AudioCPUStats` | `double MixingMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 60 |
| `Mode` | `AssertSettings` | `static AssertionMode Mode` | `YamaEngine/Diagnostics/Assert.cs` | 39 |
| `Mode` | `ProfilerOverlay` | `OverlayMode Mode` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 286 |
| `Mode` | `ProfilerOverlaySystem` | `ProfilerOverlayMode Mode` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 156 |
| `Name` | `CallTreeNode` | `string Name` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 137 |
| `Name` | `ProfileSampleStats` | `string Name` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 77 |
| `Name` | `ProfilerEvent` | `string Name` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 240 |
| `Name` | `ProfilerMarker` | `string Name` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 74 |
| `Name` | `ProfilerReport` | `string Name` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 438 |
| `Name` | `ProfilerSession` | `string Name` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 287 |
| `Name` | `ProfilerSessionSummary` | `string Name` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 532 |
| `Name` | `RenderPassStats` | `string Name` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 17 |
| `Name` | `ThreadSnapshot` | `string Name` | `YamaEngine/Diagnostics/CrashReporter.cs` | 121 |
| `Names` | `SubsystemCapabilityProbe` | `static string[] Names()` | `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs` | 15 |
| `Network` | `Colors` | `const uint Network = 0xFF88FF88;      // 浅绿` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 98 |
| `Network` | `Profiler` | `NetworkProfiler Network` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 733 |
| `Network` | `ProfilerColors` | `const uint Network = 0xFF9C27B0` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 694 |
| `NetworkBytesReceived` | `ProfilerReport` | `long NetworkBytesReceived` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 477 |
| `NetworkBytesSent` | `ProfilerReport` | `long NetworkBytesSent` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 476 |
| `NetworkPacketLoss` | `ProfilerReport` | `double NetworkPacketLoss` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 479 |
| `NetworkQuality` | `ProfilerReport` | `string NetworkQuality` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 480 |
| `NetworkRTTMs` | `ProfilerReport` | `double NetworkRTTMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 478 |
| `NetworkSummary` | `ProfilerReportData` | `string NetworkSummary` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 415 |
| `NextMode` | `OverlayKeyBindings` | `string NextMode` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 144 |
| `Node` | `ScopeFrame` | `readonly CallTreeNode Node` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 226 |
| `NotNull` | `Ensures` | `static void NotNull(object? obj, string name = "返回值",` | `YamaEngine/Diagnostics/Assert.cs` | 389 |
| `NotNull` | `Requires` | `static void NotNull(object? obj, string paramName = "parameter",` | `YamaEngine/Diagnostics/Assert.cs` | 349 |
| `OS` | `SystemInfo` | `string OS` | `YamaEngine/Diagnostics/CrashReporter.cs` | 95 |
| `OSVersion` | `SystemInfo` | `string OSVersion` | `YamaEngine/Diagnostics/CrashReporter.cs` | 96 |
| `Offset` | `FrameTimeChartData` | `int Offset` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 76 |
| `OnAllocate` | `MemoryTracker` | `static void OnAllocate(string module, long size)` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 97 |
| `OnAssertionFailed` | `AssertSettings` | `static event Action<string, string, int>? OnAssertionFailed` | `YamaEngine/Diagnostics/Assert.cs` | 51 |
| `OnAutoScreenshotRequested` | `ProfilerReportSystem` | `event Action<ProfilerReport>? OnAutoScreenshotRequested` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 153 |
| `OnBottleneckDetected` | `AudioProfiler` | `event Action<AudioBottleneckResult>? OnBottleneckDetected` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 282 |
| `OnClientConnected` | `RemoteProfilerServer` | `event Action<RemoteClientInfo>? OnClientConnected` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 227 |
| `OnClientDisconnected` | `RemoteProfilerServer` | `event Action<RemoteClientInfo>? OnClientDisconnected` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 229 |
| `OnConnected` | `RemoteProfilerClient` | `event Action? OnConnected` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 528 |
| `OnCrashReportGenerated` | `CrashHandler` | `event Action<CrashReport>? OnCrashReportGenerated` | `YamaEngine/Diagnostics/CrashReporter.cs` | 303 |
| `OnDisconnected` | `RemoteProfilerClient` | `event Action? OnDisconnected` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 530 |
| `OnFrameData` | `RemoteProfilerClient` | `event Action<RemoteFrameDataMessage>? OnFrameData` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 520 |
| `OnFrameEnd` | `AudioProfiler` | `void OnFrameEnd()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 479 |
| `OnFree` | `MemoryTracker` | `static void OnFree(string module, long size)` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 135 |
| `OnLog` | `CallbackLogSink` | `event Action<LogEntry>? OnLog` | `YamaEngine/Diagnostics/Logger.cs` | 204 |
| `OnMemoryWarning` | `Profiler` | `event Action<MemoryCategory, long, long>? OnMemoryWarning` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 763 |
| `OnRemoteCommand` | `RemoteProfilerServer` | `event Action<RemoteProfilerMessageType, byte[]>? OnRemoteCommand` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 231 |
| `OnReportData` | `RemoteProfilerClient` | `event Action<byte[]>? OnReportData` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 524 |
| `OnResponse` | `RemoteProfilerClient` | `event Action<byte[]>? OnResponse` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 532 |
| `OnSampleThresholdExceeded` | `ProfilerSession` | `event Action<ProfilerSample>? OnSampleThresholdExceeded` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 324 |
| `OnScreenshotData` | `RemoteProfilerClient` | `event Action<byte[]>? OnScreenshotData` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 526 |
| `OnSnapshotData` | `RemoteProfilerClient` | `event Action<byte[]>? OnSnapshotData` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 522 |
| `OnStateChanged` | `ProfilerSession` | `event Action<ProfilerSession, ProfilerSessionState>? OnStateChanged` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 326 |
| `Other` | `Colors` | `const uint Other = 0xFFFFFFFF;         // 白色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 107 |
| `OverallAssessment` | `ReportComparison` | `string OverallAssessment` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 124 |
| `Overlay` | `Profiler` | `ProfilerOverlay Overlay` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 736 |
| `OverlayMetricData` | `OverlayMetricData` | `OverlayMetricData(OverlayMetric metric)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 133 |
| `OverlayText` | `ProfilerOverlay` | `string OverlayText` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 289 |
| `P50Ms` | `AdvancedProfileSummary` | `readonly double P50Ms` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 16 |
| `P95Ms` | `AdvancedProfileSummary` | `readonly double P95Ms` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 17 |
| `PacketLossRate` | `NetworkLatencyStats` | `double PacketLossRate` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 22 |
| `PacketLossRate` | `NetworkProfiler` | `float PacketLossRate` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 52 |
| `Parent` | `CallTreeNode` | `CallTreeNode? Parent` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 140 |
| `Parent` | `ProfilerSample` | `ProfilerSample? Parent` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 169 |
| `ParityEvidence` | `ParityEvidence` | `ParityEvidence(string group, string domains, int registry, int execution,` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 20 |
| `Particles` | `Colors` | `const uint Particles = 0xFFFF6688;   // 粉红` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 104 |
| `PeakGpuMs` | `GPUProfiler` | `double PeakGpuMs` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 55 |
| `PeakGpuMs` | `ProfilerReportData` | `double PeakGpuMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 402 |
| `PeakSources` | `AudioSourceStats` | `int PeakSources` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 36 |
| `PeakUsageBytes` | `MemoryStats` | `long PeakUsageBytes` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 45 |
| `Physics` | `Colors` | `const uint Physics = 0xFF88FF00;      // 黄绿` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 95 |
| `PhysicsTimeMs` | `PerformanceMonitor` | `static float PhysicsTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 37 |
| `Ping` | `RemoteProfilerClient` | `void Ping()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 753 |
| `Platform` | `CrashReport` | `string Platform` | `YamaEngine/Diagnostics/CrashReporter.cs` | 23 |
| `Port` | `RemoteProfilerClient` | `int Port` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 512 |
| `Port` | `RemoteProfilerServer` | `int Port` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 209 |
| `PrevMode` | `OverlayKeyBindings` | `string PrevMode` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 146 |
| `ProcessBytes` | `MemorySnapshot` | `long ProcessBytes` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 17 |
| `ProcessMemoryBytes` | `ProfilerReport` | `long ProcessMemoryBytes` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 469 |
| `ProcessMemoryBytes` | `ProfilerReportData` | `long ProcessMemoryBytes` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 409 |
| `ProcessMemoryKb` | `FrameStatsPanel` | `long ProcessMemoryKb` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 710 |
| `ProcessMemoryMB` | `SystemInfo` | `ulong ProcessMemoryMB` | `YamaEngine/Diagnostics/CrashReporter.cs` | 104 |
| `ProcessMessages` | `RemoteProfilerClient` | `void ProcessMessages()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 628 |
| `ProcessingMs` | `AudioCPUStats` | `double ProcessingMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 62 |
| `ProfileSampleStats` | `ProfileSampleStats` | `ProfileSampleStats(string name)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 79 |
| `Profiler` | `Profiler` | `Profiler()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 765 |
| `ProfilerEvent` | `ProfilerEvent` | `ProfilerEvent(string name, string category, ProfilerEventType type,` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 248 |
| `ProfilerMarker` | `Colors` | `ProfilerMarker(string name, ProfilerCategory category, uint? color = null, bool autoSample = false)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 134 |
| `ProfilerOverlaySystem` | `ProfilerOverlaySystem` | `ProfilerOverlaySystem()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 184 |
| `ProfilerSample` | `ProfilerSample` | `ProfilerSample(ProfilerMarker marker, int threadId, string threadName, int depth)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 178 |
| `ProfilerSampleScope` | `ProfilerSampleScope` | `ProfilerSampleScope(string name, ProfilerCategory category)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 559 |
| `ProfilerThread` | `ProfilerThread` | `ProfilerThread(int threadId, string threadName, ProfilerThreadType threadType = ProfilerThreadType.Other)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 214 |
| `ProjectName` | `CrashReporterConfig` | `string? ProjectName` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 43 |
| `ProjectRoot` | `ProjectDiagnosticsOptions` | `string ProjectRoot` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 123 |
| `Push` | `FrameTimeChartData` | `void Push(float value)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 86 |
| `RecentLogs` | `AdvancedCrashReport` | `List<string> RecentLogs` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 121 |
| `RecentLogs` | `CrashReport` | `List<string> RecentLogs` | `YamaEngine/Diagnostics/CrashReporter.cs` | 32 |
| `Recommendation` | `AudioBottleneckResult` | `string Recommendation` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 244 |
| `Recommendation` | `BottleneckDetection` | `string Recommendation` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 58 |
| `Record` | `AdvancedFrameProfiler` | `void Record(string marker, double milliseconds)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 34 |
| `Record` | `ProfileSampleStats` | `void Record(double milliseconds)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 98 |
| `RecordAudioLoad` | `AudioProfiler` | `void RecordAudioLoad(string name, long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 322 |
| `RecordAudioUnload` | `AudioProfiler` | `void RecordAudioUnload(string name, long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 335 |
| `RecordBufferUnderrun` | `AudioProfiler` | `void RecordBufferUnderrun(string audioName)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 370 |
| `RecordDecode` | `AudioCPUStats` | `void RecordDecode(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 88 |
| `RecordDecode` | `AudioProfiler` | `void RecordDecode(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 308 |
| `RecordEvent` | `AudioProfiler` | `void RecordEvent(AudioEventType type, string audioName = "", string description = "")` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 382 |
| `RecordEvent` | `FrameDebugger` | `static void RecordEvent(string category, string label, long durationMicroseconds = 0)` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 48 |
| `RecordFrame` | `CPUProfiler` | `void RecordFrame(CPUFrameTiming timing)` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 62 |
| `RecordFrame` | `ProfilerSession` | `void RecordFrame(double frameTimeMs)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 461 |
| `RecordLoad` | `AudioMemoryStats` | `void RecordLoad(long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 156 |
| `RecordMixing` | `AudioCPUStats` | `void RecordMixing(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 96 |
| `RecordMixing` | `AudioProfiler` | `void RecordMixing(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 310 |
| `RecordPass` | `GPUProfiler` | `void RecordPass(RenderPassStats pass)` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 84 |
| `RecordPause` | `AudioProfiler` | `void RecordPause(string audioName)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 362 |
| `RecordPlay` | `AudioProfiler` | `void RecordPlay(string audioName)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 347 |
| `RecordProcessing` | `AudioCPUStats` | `void RecordProcessing(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 104 |
| `RecordProcessing` | `AudioProfiler` | `void RecordProcessing(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 312 |
| `RecordResume` | `AudioProfiler` | `void RecordResume(string audioName)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 366 |
| `RecordStop` | `AudioProfiler` | `void RecordStop(string audioName)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 358 |
| `RecordStreaming` | `AudioCPUStats` | `void RecordStreaming(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 112 |
| `RecordStreaming` | `AudioProfiler` | `void RecordStreaming(double ms)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 314 |
| `RecordTrend` | `ProfilerReportSystem` | `void RecordTrend(ProfilerReport report)` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 406 |
| `RecordUnload` | `AudioMemoryStats` | `void RecordUnload(long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 159 |
| `Recovery` | `CrashHandler` | `RecoverySystem Recovery` | `YamaEngine/Diagnostics/CrashReporter.cs` | 318 |
| `RecoverySystem` | `RecoverySystem` | `RecoverySystem(string recoveryDirectory, int autoSaveIntervalMs = 30000)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 232 |
| `Register` | `CrashHandler` | `void Register()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 321 |
| `RegisterMarker` | `ProfilerSession` | `ProfilerMarker RegisterMarker(ProfilerMarker marker)` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 382 |
| `RegisteredCount` | `SubsystemRegistry` | `const int RegisteredCount = 1111` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 12 |
| `Registry` | `FeatureEvidence` | `readonly int Registry` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 15 |
| `Registry` | `ParityEvidence` | `readonly int Registry` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 14 |
| `RegressionPercent` | `RegressionCheckResult` | `double RegressionPercent` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 430 |
| `RemoteEndPoint` | `RemoteClientInfo` | `EndPoint? RemoteEndPoint` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 168 |
| `RemoteEndpoint` | `CrashReporterConfig` | `string? RemoteEndpoint` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 40 |
| `RemoteProfilerClient` | `RemoteProfilerClient` | `RemoteProfilerClient(string host = "127.0.0.1", int port = 9510)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 538 |
| `RemoteProfilerServer` | `RemoteProfilerServer` | `RemoteProfilerServer(int port = 9510)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 233 |
| `RemoveCustomVisibleMetric` | `ProfilerOverlaySystem` | `void RemoveCustomVisibleMetric(OverlayMetric metric)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 493 |
| `RemoveSink` | `Log` | `static bool RemoveSink(ILogSink sink)` | `YamaEngine/Diagnostics/Logger.cs` | 297 |
| `RenderPassCount` | `GPUOverlayData` | `int RenderPassCount` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 33 |
| `RenderPassCount` | `ProfilerReport` | `int RenderPassCount` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 463 |
| `RenderPasses` | `FrameStatsPanel` | `int RenderPasses` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 708 |
| `RenderPasses` | `GPUProfiler` | `List<RenderPassStats> RenderPasses` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 61 |
| `RenderPasses` | `ProfilerReportData` | `List<RenderPassStats> RenderPasses` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 404 |
| `RenderTimeMs` | `PerformanceMonitor` | `static float RenderTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 36 |
| `Rendering` | `Colors` | `const uint Rendering = 0xFF00FF88;   // 绿色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 94 |
| `Report` | `Profiler` | `ProfilerReport Report` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 739 |
| `ReportA` | `ReportComparison` | `ProfilerReport ReportA` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 108 |
| `ReportB` | `ReportComparison` | `ProfilerReport ReportB` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 109 |
| `ReportId` | `AdvancedCrashReport` | `string ReportId` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 117 |
| `ReportId` | `CrashReport` | `string ReportId` | `YamaEngine/Diagnostics/CrashReporter.cs` | 21 |
| `ReportId` | `ProfilerReport` | `Guid ReportId` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 439 |
| `ReportsDirectory` | `CrashReporterConfig` | `string ReportsDirectory` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 34 |
| `RequestReport` | `RemoteProfilerClient` | `void RequestReport()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 733 |
| `RequestScreenshot` | `RemoteProfilerClient` | `void RequestScreenshot()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 730 |
| `Reset` | `AudioMemoryStats` | `void Reset()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 171 |
| `Reset` | `AudioProfiler` | `void Reset()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 485 |
| `Reset` | `CPUProfiler` | `void Reset()` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 156 |
| `Reset` | `FrameTimeChartData` | `void Reset()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 103 |
| `Reset` | `GPUProfiler` | `void Reset()` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 137 |
| `Reset` | `MemoryProfiler` | `void Reset()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 101 |
| `Reset` | `MemoryTracker` | `static void Reset()` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 155 |
| `Reset` | `NetworkProfiler` | `void Reset()` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 94 |
| `Reset` | `PerformanceMonitor` | `static void Reset()` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 64 |
| `Reset` | `ProfileSampleStats` | `void Reset()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 107 |
| `Reset` | `ProfilerOverlaySystem` | `void Reset()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 516 |
| `Reset` | `ProfilerSession` | `void Reset()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 444 |
| `ResetAll` | `AudioCPUStats` | `void ResetAll()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 129 |
| `ResetAll` | `Profiler` | `void ResetAll()` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 989 |
| `ResetFrame` | `AudioCPUStats` | `void ResetFrame()` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 120 |
| `ResetPeaks` | `ProfilerOverlaySystem` | `void ResetPeaks()` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 508 |
| `RootSamples` | `ProfilerThread` | `IReadOnlyList<ProfilerSample> RootSamples` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 206 |
| `Run` | `EngineDiagnostics` | `static ProjectDiagnosticsReport Run(ProjectDiagnosticsOptions options)` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 12 |
| `Sample` | `FeatureEvidence` | `readonly string Sample` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 17 |
| `SampleCount` | `ProfilerThread` | `long SampleCount` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 212 |
| `SampleRate` | `AudioSourceStats` | `int SampleRate` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 32 |
| `SampleThresholdMs` | `ProfilerSession` | `double SampleThresholdMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 329 |
| `SaveHTMLReport` | `Profiler` | `void SaveHTMLReport(string path)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 977 |
| `SaveJSONReport` | `Profiler` | `void SaveJSONReport(string path)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 981 |
| `SaveToFile` | `ProfilerReport` | `void SaveToFile(ProfilerReportData data, string path, ReportFormat format)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 609 |
| `Scene` | `Colors` | `const uint Scene = 0xFF44AA44;       // 深绿` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 105 |
| `Scope` | `Profiler` | `ProfilingScope Scope(string name)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 816 |
| `ScopeFrame` | `ScopeFrame` | `ScopeFrame(CallTreeNode node, long ts)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 228 |
| `ScriptTimeMs` | `PerformanceMonitor` | `static float ScriptTimeMs` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 39 |
| `Scripting` | `Colors` | `const uint Scripting = 0xFFFFAA44;    // 金色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 102 |
| `SelfMs` | `CPUHotSpot` | `dynamic SelfMs` | `YamaEngine/EngineSubsystemScaffold.cs` | 291 |
| `Send` | `RemoteProfilerClient` | `void Send(RemoteProfilerMessageType type, byte[] payload)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 693 |
| `SendMessage` | `RemoteProfilerServer` | `void SendMessage(RemoteClientInfo client, RemoteProfilerMessageType type, byte[] payload)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 407 |
| `SessionId` | `ProfilerSession` | `Guid SessionId` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 285 |
| `SessionId` | `ProfilerSessionSummary` | `Guid SessionId` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 531 |
| `SetActiveSources` | `AudioProfiler` | `void SetActiveSources(int active, int virtualized = 0)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 290 |
| `SetActiveSources` | `AudioSourceStats` | `void SetActiveSources(int active, int virtualized)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 41 |
| `SetCaptureCallback` | `RecoverySystem` | `void SetCaptureCallback(Func<string>? callback)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 239 |
| `SetCounter` | `GPUProfiler` | `void SetCounter(GPUCounter counter, long value)` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 95 |
| `SetCustomMetricVisible` | `ProfilerOverlaySystem` | `void SetCustomMetricVisible(OverlayMetric metric, bool visible)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 479 |
| `SetDecodeCache` | `AudioMemoryStats` | `void SetDecodeCache(long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 162 |
| `SetEffectBuffer` | `AudioMemoryStats` | `void SetEffectBuffer(long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 168 |
| `SetEngineStateCallback` | `CrashHandler` | `void SetEngineStateCallback(Func<EngineStateInfo>? callback)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 317 |
| `SetEngineStateCallback` | `CrashReporter` | `static void SetEngineStateCallback(Func<EngineStateInfo>? callback)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 569 |
| `SetMode` | `ProfilerOverlaySystem` | `void SetMode(ProfilerOverlayMode mode)` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 241 |
| `SetOverlayMode` | `RemoteProfilerClient` | `void SetOverlayMode(ProfilerOverlayMode mode)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 719 |
| `SetRemoteEndpoint` | `CrashHandler` | `void SetRemoteEndpoint(string? endpoint)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 315 |
| `SetRemoteEndpoint` | `CrashReporter` | `static void SetRemoteEndpoint(string? endpoint)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 567 |
| `SetShowDialog` | `CrashHandler` | `void SetShowDialog(bool show)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 316 |
| `SetShowDialog` | `CrashReporter` | `static void SetShowDialog(bool show)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 568 |
| `SetStreamingBuffer` | `AudioMemoryStats` | `void SetStreamingBuffer(long bytes)` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 165 |
| `SetThreadType` | `ProfilingScopeTimer` | `static void SetThreadType(ProfilerThreadType type)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 202 |
| `SetUpdateRate` | `RemoteProfilerClient` | `void SetUpdateRate(int intervalMs)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 746 |
| `Severity` | `BottleneckDetection` | `double Severity` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 54 |
| `ShaderSwitches` | `GPUOverlayData` | `int ShaderSwitches` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 30 |
| `ShaderSwitches` | `ProfilerReport` | `int ShaderSwitches` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 460 |
| `Shutdown` | `CrashReporter` | `static void Shutdown()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 573 |
| `Size` | `MemoryAllocRecord` | `readonly long Size` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 22 |
| `SizeBytes` | `LeakSuspect` | `float SizeBytes` | `YamaEngine/EngineSubsystemScaffold.cs` | 316 |
| `SnapshotFrame` | `FrameDebugger` | `static void SnapshotFrame(string? label = null)` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 61 |
| `Socket` | `RemoteClientInfo` | `Socket? Socket` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 166 |
| `SourceFile` | `LogEntry` | `string SourceFile` | `YamaEngine/Diagnostics/Logger.cs` | 65 |
| `SourceLine` | `LogEntry` | `int SourceLine` | `YamaEngine/Diagnostics/Logger.cs` | 66 |
| `SourceMember` | `LogEntry` | `string SourceMember` | `YamaEngine/Diagnostics/Logger.cs` | 67 |
| `SourceUtilization` | `AudioSourceStats` | `double SourceUtilization` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 49 |
| `StackTrace` | `CrashReport` | `string StackTrace` | `YamaEngine/Diagnostics/CrashReporter.cs` | 27 |
| `StackTrace` | `ThreadSnapshot` | `string StackTrace` | `YamaEngine/Diagnostics/CrashReporter.cs` | 123 |
| `Start` | `ProfilerSession` | `void Start()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 424 |
| `Start` | `RemoteProfilerServer` | `void Start()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 239 |
| `StartCapture` | `FrameDebugger` | `static void StartCapture()` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 25 |
| `StartProfiling` | `RemoteProfilerClient` | `void StartProfiling()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 713 |
| `StartTime` | `ProfilerSession` | `DateTime StartTime` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 291 |
| `StartTimeMs` | `ProfilerSample` | `double StartTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 159 |
| `StartTimestamp` | `ProfilerSample` | `long StartTimestamp` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 153 |
| `StartTimestamp` | `ScopeFrame` | `readonly long StartTimestamp` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 227 |
| `State` | `FeatureEvidence` | `readonly string State` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 18 |
| `State` | `ParityEvidence` | `readonly string State` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 19 |
| `State` | `ProfilerSession` | `ProfilerSessionState State` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 289 |
| `Stats` | `CallTreeNode` | `ProfileSampleStats Stats` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 139 |
| `StdDevFrameTimeMs` | `FPSStatistics` | `double StdDevFrameTimeMs` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 32 |
| `StdDevFrameTimeMs` | `ProfilerReport` | `double StdDevFrameTimeMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 453 |
| `StdDevMs` | `ProfileSampleStats` | `double StdDevMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 87 |
| `Stop` | `ProfilerSession` | `void Stop()` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 435 |
| `Stop` | `RemoteProfilerServer` | `void Stop()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 261 |
| `StopCapture` | `FrameDebugger` | `static void StopCapture()` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 33 |
| `StopProfiling` | `RemoteProfilerClient` | `void StopProfiling()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 716 |
| `Streaming` | `Colors` | `const uint Streaming = 0xFF88CCFF;    // 天蓝` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 103 |
| `StreamingBufferBytes` | `AudioMemoryStats` | `long StreamingBufferBytes` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 149 |
| `StreamingMs` | `AudioCPUStats` | `double StreamingMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 64 |
| `StrongLines` | `ParityEvidence` | `int StrongLines` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 26 |
| `StrongLinesTotal` | `CapabilityParityMatrix` | `static long StrongLinesTotal()` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 89 |
| `Subscribe` | `RemoteProfilerClient` | `void Subscribe(RemoteDataChannel channels)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 736 |
| `Subscriptions` | `RemoteClientInfo` | `RemoteDataChannel Subscriptions` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 172 |
| `Success` | `ProjectDiagnosticsReport` | `bool Success` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 130 |
| `Summarize` | `AdvancedFrameProfiler` | `AdvancedProfileSummary Summarize(string marker)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 41 |
| `System` | `CrashReport` | `SystemInfo System` | `YamaEngine/Diagnostics/CrashReporter.cs` | 30 |
| `Tag` | `LeakSuspect` | `string Tag` | `YamaEngine/EngineSubsystemScaffold.cs` | 315 |
| `Tag` | `MemoryAllocRecord` | `readonly string Tag` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 21 |
| `TargetDrawCalls` | `PerformanceBudget` | `int TargetDrawCalls` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 78 |
| `TargetFPS` | `PerformanceBudget` | `double TargetFPS` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 70 |
| `TargetFrameTimeMs` | `FrameTimeChartData` | `double TargetFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 83 |
| `TargetFrameTimeMs` | `PerformanceBudget` | `double TargetFrameTimeMs` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 72 |
| `TargetGpuTimeMs` | `PerformanceBudget` | `double TargetGpuTimeMs` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 76 |
| `TargetMemoryBytes` | `PerformanceBudget` | `long TargetMemoryBytes` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 74 |
| `TargetTriangles` | `PerformanceBudget` | `ulong TargetTriangles` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 80 |
| `TextureMemoryMB` | `GPUOverlayData` | `double TextureMemoryMB` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 31 |
| `TextureMemoryMB` | `ProfilerReport` | `double TextureMemoryMB` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 461 |
| `That` | `Assert` | `static void That(bool condition, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 75 |
| `ThatAlways` | `Assert` | `static void ThatAlways(bool condition, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 84 |
| `ThreadCount` | `ProfilerSessionSummary` | `int ThreadCount` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 538 |
| `ThreadId` | `LogEntry` | `int ThreadId` | `YamaEngine/Diagnostics/Logger.cs` | 68 |
| `ThreadId` | `ProfilerEvent` | `int ThreadId` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 244 |
| `ThreadId` | `ProfilerSample` | `int ThreadId` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 161 |
| `ThreadId` | `ProfilerThread` | `int ThreadId` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 194 |
| `ThreadName` | `ProfilerSample` | `string ThreadName` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 163 |
| `ThreadName` | `ProfilerThread` | `string ThreadName` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 196 |
| `ThreadSnapshots` | `CrashReport` | `List<ThreadSnapshot> ThreadSnapshots` | `YamaEngine/Diagnostics/CrashReporter.cs` | 33 |
| `ThreadType` | `CallTreeNode` | `ProfilerThreadType ThreadType` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 138 |
| `ThreadType` | `ProfilerThread` | `ProfilerThreadType ThreadType` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 198 |
| `ThreadUtilization` | `ProfilerReportData` | `Dictionary<string, double> ThreadUtilization` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 398 |
| `Threads` | `ProfilerSession` | `IReadOnlyDictionary<int, ProfilerThread> Threads` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 332 |
| `TimeMs` | `AudioEvent` | `double TimeMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 209 |
| `Timestamp` | `CrashReport` | `DateTime Timestamp` | `YamaEngine/Diagnostics/CrashReporter.cs` | 22 |
| `Timestamp` | `FrameEvent` | `double Timestamp` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 138 |
| `Timestamp` | `FrameSnapshot` | `DateTime Timestamp` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 126 |
| `Timestamp` | `LogEntry` | `DateTime Timestamp` | `YamaEngine/Diagnostics/Logger.cs` | 61 |
| `Timestamp` | `TrendDataPoint` | `DateTime Timestamp` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 132 |
| `TimestampUs` | `ProfilerEvent` | `long TimestampUs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 243 |
| `TimestampUtc` | `AdvancedLogEntry` | `readonly DateTime TimestampUtc` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 66 |
| `Title` | `ProfilerReportData` | `string Title` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 388 |
| `ToJson` | `CrashReport` | `string ToJson()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 36 |
| `ToJson` | `CrashReporterConfig` | `string ToJson()` | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 46 |
| `ToPlainText` | `CrashReport` | `string ToPlainText()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 45 |
| `ToString` | `FeatureEvidence` | `override string ToString()` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 23 |
| `ToString` | `ParityEvidence` | `override string ToString()` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 27 |
| `ToggleOverlay` | `OverlayKeyBindings` | `string ToggleOverlay` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 142 |
| `TotalActiveTimeMs` | `ProfilerThread` | `double TotalActiveTimeMs` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 209 |
| `TotalAllocatedBytes` | `MemoryProfiler` | `long TotalAllocatedBytes` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 31 |
| `TotalAllocatedBytes` | `MemoryStats` | `long TotalAllocatedBytes` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 38 |
| `TotalBytes` | `AudioMemoryStats` | `long TotalBytes` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 153 |
| `TotalBytes` | `MemorySnapshot` | `long TotalBytes` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 15 |
| `TotalExecutionEntries` | `CapabilityParityMatrix` | `const int TotalExecutionEntries = 825` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 38 |
| `TotalFrameMs` | `CPUFrameTiming` | `float TotalFrameMs` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 19 |
| `TotalFrameTimeMs` | `FrameSnapshot` | `double TotalFrameTimeMs` | `YamaEngine/Diagnostics/FrameDebugger.cs` | 127 |
| `TotalFreedBytes` | `MemoryStats` | `long TotalFreedBytes` | `YamaEngine/Diagnostics/MemoryTracker.cs` | 39 |
| `TotalGpuMs` | `GPUOverlayData` | `double TotalGpuMs` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 29 |
| `TotalGpuMs` | `ProfilerReport` | `double TotalGpuMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 459 |
| `TotalMemoryAllocated` | `ProfilerReportData` | `long TotalMemoryAllocated` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 408 |
| `TotalMemoryBytes` | `ProfilerReport` | `long TotalMemoryBytes` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 467 |
| `TotalMemoryMB` | `SystemInfo` | `ulong TotalMemoryMB` | `YamaEngine/Diagnostics/CrashReporter.cs` | 102 |
| `TotalMemoryMB` | `TrendDataPoint` | `long TotalMemoryMB` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 135 |
| `TotalMs` | `AudioCPUStats` | `double TotalMs` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 66 |
| `TotalMs` | `ProfileSampleStats` | `double TotalMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 85 |
| `TotalRegistryEntries` | `CapabilityParityMatrix` | `const int TotalRegistryEntries = 1639` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 39 |
| `Trace` | `Log` | `static void Trace(string message, LogCategory category = LogCategory.Default,` | `YamaEngine/Diagnostics/Logger.cs` | 347 |
| `Trace` | `Logger` | `static void Trace(string message, LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 412 |
| `TrackAllocation` | `MemoryProfiler` | `int TrackAllocation(long bytes, string name, MemoryCategory category)` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 45 |
| `TrackAllocation` | `Profiler` | `int TrackAllocation(MemoryCategory category, long bytes, string name, bool isGpu = false)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 842 |
| `Triangles` | `FrameStatsPanel` | `long Triangles` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 706 |
| `Triangles` | `GPUOverlayData` | `long Triangles` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 27 |
| `Triangles` | `ProfilerReport` | `long Triangles` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 457 |
| `Triangles` | `RemoteFrameDataMessage` | `ulong Triangles` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 195 |
| `Triangles` | `RenderPassStats` | `long Triangles` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 20 |
| `TriggerSnapshot` | `RemoteProfilerClient` | `void TriggerSnapshot()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 727 |
| `True` | `Ensures` | `static void True(bool condition, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 402 |
| `True` | `Requires` | `static void True(bool condition, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 375 |
| `TryGet` | `CapabilityFeatureLedger` | `static bool TryGet(string feature, out FeatureEvidence evidence)` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 123 |
| `TryGet` | `CapabilityParityMatrix` | `static bool TryGet(string group, out ParityEvidence evidence)` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 66 |
| `Type` | `AudioBottleneckResult` | `AudioBottleneckType Type` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 238 |
| `Type` | `BottleneckDetection` | `BottleneckType Type` | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 50 |
| `Type` | `ProfilerEvent` | `ProfilerEventType Type` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 242 |
| `UI` | `Colors` | `const uint UI = 0xFFFF4444;          // 红色` | `YamaEngine/Diagnostics/ProfilerCore.cs` | 100 |
| `Unit` | `OverlayMetricData` | `string Unit` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 123 |
| `Unreachable` | `Assert` | `static void Unreachable(string message = "到达了不可达的代码路径",` | `YamaEngine/Diagnostics/Assert.cs` | 290 |
| `Unregister` | `CrashHandler` | `void Unregister()` | `YamaEngine/Diagnostics/CrashReporter.cs` | 329 |
| `Unsubscribe` | `RemoteProfilerClient` | `void Unsubscribe()` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 743 |
| `UntrackAllocation` | `MemoryProfiler` | `void UntrackAllocation(int handle)` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 56 |
| `UntrackAllocation` | `Profiler` | `void UntrackAllocation(int handle)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 848 |
| `Update` | `ProfilerOverlay` | `void Update(float deltaTime, Profiler profiler)` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 301 |
| `Update` | `ProfilerOverlaySystem` | `void Update(` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 266 |
| `UpdateBandwidth` | `NetworkProfiler` | `void UpdateBandwidth()` | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 91 |
| `UpdateGCInfo` | `MemoryProfiler` | `void UpdateGCInfo()` | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 98 |
| `UpdateInterval` | `ProfilerOverlay` | `float UpdateInterval` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 292 |
| `UpdateIntervalMs` | `RemoteClientInfo` | `int UpdateIntervalMs` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 174 |
| `Uptime` | `EngineStateInfo` | `TimeSpan Uptime` | `YamaEngine/Diagnostics/CrashReporter.cs` | 113 |
| `ValidateHeader` | `RemoteProfilerProtocol` | `static bool ValidateHeader(byte[] buffer, out RemoteProfilerMessageType type, out uint sequence, out uint payloadSize)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 128 |
| `Value` | `OverlayMetricData` | `double Value` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 119 |
| `Value` | `ProfilerEvent` | `double Value` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 245 |
| `Values` | `FrameTimeChartData` | `float[] Values` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 74 |
| `Verify` | `CapabilityFeatureLedger` | `static bool Verify(out string reason)` | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 155 |
| `Verify` | `CapabilityParityMatrix` | `static bool Verify(out string reason)` | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 97 |
| `Verify` | `SubsystemRegistry` | `static bool Verify(out string reason)` | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 3408 |
| `Version` | `RemoteProfilerProtocol` | `const int Version = 1` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 97 |
| `Vertices` | `FrameStatsPanel` | `long Vertices` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 707 |
| `Vertices` | `GPUOverlayData` | `long Vertices` | `YamaEngine/Diagnostics/GPUProfiler.cs` | 28 |
| `Vertices` | `ProfilerReport` | `long Vertices` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 458 |
| `VirtualSources` | `AudioSourceStats` | `int VirtualSources` | `YamaEngine/Diagnostics/AudioProfiler.cs` | 38 |
| `Visible` | `OverlayMetricData` | `bool Visible` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 125 |
| `Warning` | `Log` | `static void Warning(string message, LogCategory category = LogCategory.Default,` | `YamaEngine/Diagnostics/Logger.cs` | 360 |
| `Warning` | `Logger` | `static void Warning(string message, LogCategory category = LogCategory.Default)` | `YamaEngine/Diagnostics/Logger.cs` | 418 |
| `WarningColor` | `OverlayMetricData` | `uint WarningColor` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 131 |
| `WarningCount` | `ProjectDiagnosticsReport` | `int WarningCount` | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 133 |
| `WarningF` | `Log` | `static void WarningF(string format, LogCategory category, params object[] args)` | `YamaEngine/Diagnostics/Logger.cs` | 376 |
| `WarningThreshold` | `OverlayMetricData` | `double WarningThreshold` | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 129 |
| `WithCustomData` | `AdvancedCrashReportBuilder` | `AdvancedCrashReportBuilder WithCustomData(string key, string value)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 143 |
| `WithEngineVersion` | `AdvancedCrashReportBuilder` | `AdvancedCrashReportBuilder WithEngineVersion(string version)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 131 |
| `WithRecentLog` | `AdvancedCrashReportBuilder` | `AdvancedCrashReportBuilder WithRecentLog(string log)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 137 |
| `WorstFrameMs` | `CPUProfiler` | `float WorstFrameMs` | `YamaEngine/Diagnostics/CPUProfiler.cs` | 87 |
| `WorstFrameMs` | `ProfilerReportData` | `float WorstFrameMs` | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 394 |
| `Write` | `AdvancedStructuredLogger` | `void Write(string level, string category, string message)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 100 |
| `Write` | `BufferedLogSink` | `void Write(in LogEntry entry)` | `YamaEngine/Diagnostics/Logger.cs` | 237 |
| `Write` | `CallbackLogSink` | `void Write(in LogEntry entry)` | `YamaEngine/Diagnostics/Logger.cs` | 208 |
| `Write` | `ConsoleLogSink` | `void Write(in LogEntry entry)` | `YamaEngine/Diagnostics/Logger.cs` | 126 |
| `Write` | `FileLogSink` | `void Write(in LogEntry entry)` | `YamaEngine/Diagnostics/Logger.cs` | 173 |
| `Write` | `InMemoryAdvancedLogSink` | `void Write(AdvancedLogEntry entry)` | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 88 |
| `WriteHeader` | `RemoteProfilerProtocol` | `static void WriteHeader(byte[] buffer, RemoteProfilerMessageType type, uint sequence, uint payloadSize)` | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 114 |
| `WriteMinidump` | `MinidumpWriter` | `static void WriteMinidump(string outputPath, Exception? primaryException = null)` | `YamaEngine/Diagnostics/CrashReporter.cs` | 133 |
| `dwLength` | `CrashHandler` | `uint dwLength` | `YamaEngine/Diagnostics/CrashReporter.cs` | 393 |
| `dwMemoryLoad` | `CrashHandler` | `uint dwMemoryLoad` | `YamaEngine/Diagnostics/CrashReporter.cs` | 394 |
| `message` | `Assert` | `static void AreEqual<T>(T expected, T actual, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 115 |
| `message` | `Assert` | `static void AreNotEqual<T>(T notExpected, T actual, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 126 |
| `message` | `Assert` | `static void LessThan<T>(T value, T max, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 139 |
| `message` | `Assert` | `static void LessThanOrEqual<T>(T value, T max, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 148 |
| `message` | `Assert` | `static void GreaterThan<T>(T value, T min, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 157 |
| `message` | `Assert` | `static void GreaterThanOrEqual<T>(T value, T min, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 166 |
| `message` | `Assert` | `static void InRange<T>(T value, T min, T max, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 177 |
| `message` | `Assert` | `static void IsType<T>(object obj, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 230 |
| `message` | `Assert` | `static void Throws<TException>(Action action, string message = "",` | `YamaEngine/Diagnostics/Assert.cs` | 243 |
| `paramName` | `Requires` | `static void Range<T>(T value, T min, T max, string paramName = "parameter",` | `YamaEngine/Diagnostics/Assert.cs` | 362 |
| `ullAvailExtendedVirtual` | `CrashHandler` | `ulong ullAvailExtendedVirtual` | `YamaEngine/Diagnostics/CrashReporter.cs` | 401 |
| `ullAvailPageFile` | `CrashHandler` | `ulong ullAvailPageFile` | `YamaEngine/Diagnostics/CrashReporter.cs` | 398 |
| `ullAvailPhys` | `CrashHandler` | `ulong ullAvailPhys` | `YamaEngine/Diagnostics/CrashReporter.cs` | 396 |
| `ullAvailVirtual` | `CrashHandler` | `ulong ullAvailVirtual` | `YamaEngine/Diagnostics/CrashReporter.cs` | 400 |
| `ullTotalPageFile` | `CrashHandler` | `ulong ullTotalPageFile` | `YamaEngine/Diagnostics/CrashReporter.cs` | 397 |
| `ullTotalPhys` | `CrashHandler` | `ulong ullTotalPhys` | `YamaEngine/Diagnostics/CrashReporter.cs` | 395 |
| `ullTotalVirtual` | `CrashHandler` | `ulong ullTotalVirtual` | `YamaEngine/Diagnostics/CrashReporter.cs` | 399 |
