# 类型索引 · `YamaEngine.Diagnostics`

> 命名空间 YamaEngine.Diagnostics 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 125 |
| 公开/受保护成员 | 893 |
| 涉及源文件 | 25 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AdvancedProfileSummary` | `struct` | 7 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 10 |
| `AdvancedFrameProfiler` | `class` | 2 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 30 |
| `AdvancedLogEntry` | `struct` | 5 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 64 |
| `IAdvancedLogSink` | `interface` | 0 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 80 |
| `InMemoryAdvancedLogSink` | `class` | 2 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 85 |
| `AdvancedStructuredLogger` | `class` | 4 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 91 |
| `AdvancedCrashReport` | `class` | 6 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 115 |
| `AdvancedCrashReportBuilder` | `class` | 4 | `YamaEngine/Diagnostics/AdvancedDiagnosticsInfrastructure.cs` | 125 |
| `AssertionMode` | `enum` | 0 | `YamaEngine/Diagnostics/Assert.cs` | 18 |
| `AssertSettings` | `class` | 5 | `YamaEngine/Diagnostics/Assert.cs` | 36 |
| `Assert` | `class` | 19 | `YamaEngine/Diagnostics/Assert.cs` | 69 |
| `AssertionException` | `class` | 1 | `YamaEngine/Diagnostics/Assert.cs` | 334 |
| `Requires` | `class` | 3 | `YamaEngine/Diagnostics/Assert.cs` | 346 |
| `Ensures` | `class` | 2 | `YamaEngine/Diagnostics/Assert.cs` | 386 |
| `AudioSourceStats` | `class` | 9 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 23 |
| `AudioCPUStats` | `class` | 15 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 55 |
| `AudioMemoryStats` | `class` | 11 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 142 |
| `AudioEventType` | `enum` | 0 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 183 |
| `AudioEvent` | `class` | 5 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 206 |
| `AudioBottleneckType` | `enum` | 0 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 219 |
| `AudioBottleneckResult` | `class` | 4 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 236 |
| `AudioProfiler` | `class` | 25 | `YamaEngine/Diagnostics/AudioProfiler.cs` | 251 |
| `CPUFrameTiming` | `class` | 3 | `YamaEngine/Diagnostics/CPUProfiler.cs` | 15 |
| `FPSStatistics` | `class` | 8 | `YamaEngine/Diagnostics/CPUProfiler.cs` | 23 |
| `CPUProfiler` | `class` | 13 | `YamaEngine/Diagnostics/CPUProfiler.cs` | 36 |
| `FeatureEvidence` | `struct` | 9 | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 10 |
| `CapabilityFeatureLedger` | `class` | 10 | `YamaEngine/Diagnostics/CapabilityFeatureLedger.cs` | 29 |
| `ParityEvidence` | `struct` | 11 | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 10 |
| `CapabilityParityMatrix` | `class` | 11 | `YamaEngine/Diagnostics/CapabilityParityMatrix.cs` | 34 |
| `CrashReport` | `class` | 15 | `YamaEngine/Diagnostics/CrashReporter.cs` | 19 |
| `SystemInfo` | `class` | 10 | `YamaEngine/Diagnostics/CrashReporter.cs` | 93 |
| `EngineStateInfo` | `class` | 7 | `YamaEngine/Diagnostics/CrashReporter.cs` | 107 |
| `ThreadSnapshot` | `class` | 4 | `YamaEngine/Diagnostics/CrashReporter.cs` | 118 |
| `MinidumpWriter` | `class` | 1 | `YamaEngine/Diagnostics/CrashReporter.cs` | 131 |
| `CircularLogBuffer` | `class` | 3 | `YamaEngine/Diagnostics/CrashReporter.cs` | 190 |
| `RecoverySystem` | `class` | 8 | `YamaEngine/Diagnostics/CrashReporter.cs` | 225 |
| `CrashHandler` | `class` | 21 | `YamaEngine/Diagnostics/CrashReporter.cs` | 291 |
| `CrashReporter` | `class` | 9 | `YamaEngine/Diagnostics/CrashReporter.cs` | 536 |
| `CrashReporterConfig` | `class` | 8 | `YamaEngine/Diagnostics/CrashReporterConfig.cs` | 21 |
| `EngineDiagnostics` | `class` | 1 | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 6 |
| `ProjectDiagnosticsOptions` | `class` | 3 | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 121 |
| `ProjectDiagnosticsReport` | `class` | 6 | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 128 |
| `ProjectDiagnosticIssue` | `record` | 0 | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 146 |
| `ProjectDiagnosticSeverity` | `enum` | 0 | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 148 |
| `FrameDebugger` | `class` | 10 | `YamaEngine/Diagnostics/FrameDebugger.cs` | 11 |
| `FrameSnapshot` | `class` | 6 | `YamaEngine/Diagnostics/FrameDebugger.cs` | 122 |
| `FrameEvent` | `class` | 4 | `YamaEngine/Diagnostics/FrameDebugger.cs` | 134 |
| `RenderPassStats` | `class` | 4 | `YamaEngine/Diagnostics/GPUProfiler.cs` | 15 |
| `GPUOverlayData` | `class` | 8 | `YamaEngine/Diagnostics/GPUProfiler.cs` | 24 |
| `GPUDetectedBottleneck` | `class` | 1 | `YamaEngine/Diagnostics/GPUProfiler.cs` | 37 |
| `GPUProfiler` | `class` | 15 | `YamaEngine/Diagnostics/GPUProfiler.cs` | 43 |
| `LogConsoleSystem` | `class` | 4 | `YamaEngine/Diagnostics/LogConsoleSystem.cs` | 16 |
| `LogLevel` | `enum` | 0 | `YamaEngine/Diagnostics/Logger.cs` | 20 |
| `LogCategory` | `enum` | 0 | `YamaEngine/Diagnostics/Logger.cs` | 34 |
| `LogEntry` | `struct` | 10 | `YamaEngine/Diagnostics/Logger.cs` | 59 |
| `ILogSink` | `interface` | 0 | `YamaEngine/Diagnostics/Logger.cs` | 112 |
| `ConsoleLogSink` | `class` | 4 | `YamaEngine/Diagnostics/Logger.cs` | 120 |
| `FileLogSink` | `class` | 6 | `YamaEngine/Diagnostics/Logger.cs` | 145 |
| `CallbackLogSink` | `class` | 5 | `YamaEngine/Diagnostics/Logger.cs` | 201 |
| `BufferedLogSink` | `class` | 7 | `YamaEngine/Diagnostics/Logger.cs` | 218 |
| `Log` | `class` | 15 | `YamaEngine/Diagnostics/Logger.cs` | 258 |
| `Logger` | `class` | 7 | `YamaEngine/Diagnostics/Logger.cs` | 410 |
| `MemorySnapshot` | `class` | 4 | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 13 |
| `MemoryProfiler` | `class` | 14 | `YamaEngine/Diagnostics/MemoryProfiler.cs` | 22 |
| `MemoryAllocRecord` | `struct` | 5 | `YamaEngine/Diagnostics/MemoryTracker.cs` | 19 |
| `MemoryStats` | `struct` | 8 | `YamaEngine/Diagnostics/MemoryTracker.cs` | 36 |
| `MemoryTracker` | `class` | 9 | `YamaEngine/Diagnostics/MemoryTracker.cs` | 54 |
| `ProfilingScope` | `struct` | 2 | `YamaEngine/Diagnostics/MemoryTracker.cs` | 201 |
| `EngineHealthReport` | `class` | 2 | `YamaEngine/Diagnostics/MemoryTracker.cs` | 234 |
| `NetworkTrafficStats` | `class` | 2 | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 12 |
| `NetworkLatencyStats` | `class` | 2 | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 19 |
| `NetworkQuality` | `enum` | 0 | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 26 |
| `NetworkProfiler` | `class` | 11 | `YamaEngine/Diagnostics/NetworkProfiler.cs` | 35 |
| `PerformanceMonitor` | `class` | 12 | `YamaEngine/Diagnostics/PerformanceMonitor.cs` | 15 |
| `ProfilerCategory` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 28 |
| `ProfilerMarker` | `class` | 5 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 71 |
| `Colors` | `class` | 19 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 89 |
| `ProfilerSample` | `class` | 12 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 148 |
| `ProfilerThread` | `class` | 13 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 191 |
| `ProfilerSession` | `class` | 23 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 282 |
| `ProfilerSessionState` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 516 |
| `ProfilerSessionSummary` | `class` | 9 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 529 |
| `ProfilerSampleScope` | `struct` | 2 | `YamaEngine/Diagnostics/ProfilerCore.cs` | 555 |
| `ProfilerOverlayMode` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 24 |
| `OverlayMetric` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 41 |
| `FrameTimeChartData` | `class` | 8 | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 71 |
| `OverlayMetricData` | `class` | 10 | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 114 |
| `OverlayKeyBindings` | `class` | 3 | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 139 |
| `ProfilerOverlaySystem` | `class` | 22 | `YamaEngine/Diagnostics/ProfilerOverlaySystem.cs` | 153 |
| `RemoteProfilerMessageType` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 32 |
| `RemoteDataChannel` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 79 |
| `RemoteProfilerProtocol` | `class` | 6 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 94 |
| `RemoteClientInfo` | `class` | 9 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 161 |
| `RemoteFrameDataMessage` | `class` | 9 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 187 |
| `RemoteProfilerServer` | `class` | 14 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 204 |
| `RemoteProfilerClient` | `class` | 26 | `YamaEngine/Diagnostics/ProfilerRemoteViewer.cs` | 505 |
| `BottleneckType` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 27 |
| `BottleneckDetection` | `class` | 6 | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 48 |
| `PerformanceBudget` | `class` | 12 | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 67 |
| `ReportComparison` | `class` | 9 | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 106 |
| `TrendDataPoint` | `class` | 5 | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 130 |
| `ProfilerReportSystem` | `class` | 13 | `YamaEngine/Diagnostics/ProfilerReportSystem.cs` | 143 |
| `ProfilerThreadType` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 30 |
| `MemoryCategory` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 36 |
| `ProfilerEventType` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 42 |
| `GPUCounter` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 48 |
| `GPUBottleneckType` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 57 |
| `ProfileSampleStats` | `class` | 10 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 69 |
| `CallTreeNode` | `class` | 9 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 135 |
| `ProfilingScopeTimer` | `class` | 2 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 193 |
| `ScopeFrame` | `struct` | 3 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 224 |
| `ProfilerEvent` | `struct` | 8 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 238 |
| `OverlayMode` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 277 |
| `ProfilerOverlay` | `class` | 5 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 283 |
| `ReportFormat` | `enum` | 0 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 383 |
| `ProfilerReportData` | `class` | 23 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 386 |
| `RegressionCheckResult` | `class` | 6 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 424 |
| `ProfilerReport` | `class` | 48 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 435 |
| `ProfilerColors` | `class` | 4 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 689 |
| `FrameStatsPanel` | `class` | 13 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 698 |
| `Profiler` | `class` | 37 | `YamaEngine/Diagnostics/ProfilingSystem.cs` | 719 |
| `SubsystemCapabilityProbe` | `class` | 5 | `YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs` | 10 |
| `SubsystemRegistry` | `class` | 11 | `YamaEngine/Diagnostics/SubsystemRegistry.cs` | 10 |
| `CPUHotSpot` | `class` | 4 | `YamaEngine/EngineSubsystemScaffold.cs` | 268 |
| `LeakSuspect` | `class` | 3 | `YamaEngine/EngineSubsystemScaffold.cs` | 296 |
