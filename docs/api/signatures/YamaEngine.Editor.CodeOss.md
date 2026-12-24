# 签名倒排索引 · `YamaEngine.Editor.CodeOss`

> 241 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 241 |
| 不同成员名 | 204 |
| 涉及类型 | 26 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AcksGenerated` | `YamaCameraSyncEndpoint` | `long AcksGenerated` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 283 |
| `Applied` | `YamaCameraSyncDecision` | `bool Applied` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 125 |
| `AppliedLocal` | `YamaCameraSyncLink` | `long AppliedLocal` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 163 |
| `AppliedLocal` | `YamaCameraSyncState` | `long AppliedLocal` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 137 |
| `AppliedRemote` | `YamaCameraSyncLink` | `long AppliedRemote` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 164 |
| `AppliedRemote` | `YamaCameraSyncState` | `long AppliedRemote` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 138 |
| `Apply` | `YamaEditorCameraAdapter` | `bool Apply(YamaCameraPose pose)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 399 |
| `Attach` | `YamaEditorCameraAdapter` | `void Attach(EditorCameraController? controller)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 390 |
| `Attach` | `YamaEditorEngineInspectorAdapter` | `void Attach(EditorEngineBridge? bridge)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 278 |
| `Attached` | `YamaEditorCameraAdapter` | `bool Attached` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 386 |
| `Bridge` | `YamaCodeOssProduct` | `string Bridge` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 22 |
| `BridgeAttached` | `YamaEditorEngineInspectorAdapter` | `bool BridgeAttached` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 272 |
| `Build` | `YamaExtensionManifest` | `static string Build(string version)` | `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 29 |
| `Build` | `YamaExtensionManifest` | `static string Build(string version, YamaLanguageProfile profile)` | `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 32 |
| `BuiltIn` | `YamaLanguageProfile` | `static YamaLanguageProfile BuiltIn` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 82 |
| `CameraEndpoint` | `YamaHostSessionCoordinator` | `YamaCameraSyncEndpoint? CameraEndpoint` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 136 |
| `Capture` | `YamaEditorCameraAdapter` | `YamaCameraPose? Capture()` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 392 |
| `Clear` | `YamaInspectorStore` | `void Clear()` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 76 |
| `ClientStreamTypeName` | `YamaNamedPipeDebugHost` | `string ClientStreamTypeName` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 340 |
| `ClientsCreated` | `YamaNamedPipeDebugHost` | `int ClientsCreated` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 338 |
| `Clone` | `YamaCameraPose` | `YamaCameraPose Clone()` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 50 |
| `Commands` | `YamaExtensionManifest` | `static readonly string[] Commands = new string[]` | `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 14 |
| `Commit` | `YamaCodeOssProduct` | `string Commit` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 18 |
| `Completion` | `YamaLspClient` | `string Completion(string uri, int line, int character)` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 53 |
| `Conflict` | `YamaCameraSyncDecision` | `bool Conflict` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 126 |
| `Conflicts` | `YamaCameraSyncLink` | `long Conflicts` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 166 |
| `Conflicts` | `YamaCameraSyncState` | `long Conflicts` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 140 |
| `Connect` | `YamaMemoryTransportFactory` | `YamaHostStreams Connect(string endpointId)` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 58 |
| `Connect` | `YamaRemoteInspectorClient` | `static NamedPipeClientStream Connect(string pipeName, int timeoutMs,` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 377 |
| `Connections` | `YamaMemoryTransportFactory` | `int Connections` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 55 |
| `Continue` | `YamaDapClient` | `string Continue(int threadId)` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 40 |
| `CreateClientStream` | `YamaNamedPipeDebugHost` | `NamedPipeClientStream CreateClientStream(string pipeName)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 352 |
| `CreateHostChannel` | `YamaHostStreams` | `YamaDebugFrameChannel CreateHostChannel()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 29 |
| `CreatePeerChannel` | `YamaHostStreams` | `YamaDebugFrameChannel CreatePeerChannel()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 32 |
| `CreateServerStream` | `YamaNamedPipeDebugHost` | `NamedPipeServerStream CreateServerStream(string pipeName)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 342 |
| `Dap` | `YamaCodeOssBridge` | `YamaDapClient Dap` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 18 |
| `DapAdapter` | `YamaHostSessionCoordinator` | `YamaDebugSessionAdapter? DapAdapter` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 134 |
| `Decode` | `YamaDebugFrameCodec` | `static string? Decode(Stream input, int maxFrameBytes = DefaultMaxFrameBytes)` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 38 |
| `DefaultMaxFrameBytes` | `YamaDebugFrameCodec` | `const int DefaultMaxFrameBytes = 1 << 20` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 22 |
| `DefaultPipeName` | `YamaNamedPipeDebugHost` | `const string DefaultPipeName = "yama-remote-inspector"` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 335 |
| `Definition` | `YamaLspClient` | `string Definition(string uri, int line, int character)` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 64 |
| `Diagnostics` | `YamaCodeOssBridge` | `List<string> Diagnostics` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 19 |
| `DidChange` | `YamaLspClient` | `string DidChange(string uri, int version, string text)` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 43 |
| `DidOpen` | `YamaLspClient` | `string DidOpen(string uri, string languageId, int version, string text)` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 27 |
| `Dispatch` | `YamaCodeOssBridge` | `(bool Handled, string Intent, string Payload) Dispatch(string command)` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 35 |
| `Dispatch` | `YamaRemoteInspectorServer` | `string Dispatch(string requestJson)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 116 |
| `DrainOutbound` | `YamaCameraSyncLink` | `IReadOnlyList<YamaCameraPose> DrainOutbound()` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 186 |
| `EchoSuppressed` | `YamaCameraSyncDecision` | `bool EchoSuppressed` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 127 |
| `EchoesSuppressed` | `YamaCameraSyncLink` | `long EchoesSuppressed` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 165 |
| `EchoesSuppressed` | `YamaCameraSyncState` | `long EchoesSuppressed` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 139 |
| `Encode` | `YamaDebugFrameCodec` | `static byte[] Encode(string json)` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 25 |
| `Encode` | `YamaJsonRpcFraming` | `static byte[] Encode(string jsonPayload)` | `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 16 |
| `EndpointCamera` | `YamaHostSessionCoordinator` | `const string EndpointCamera = "camera"` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 112 |
| `EndpointDap` | `YamaHostSessionCoordinator` | `const string EndpointDap = "dap"` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 110 |
| `EndpointIds` | `YamaMemoryTransportFactory` | `IReadOnlyCollection<string> EndpointIds` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 56 |
| `EndpointInspector` | `YamaHostSessionCoordinator` | `const string EndpointInspector = "inspector"` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 111 |
| `Evaluate` | `YamaDapClient` | `string Evaluate(int frameId, string expression)` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 62 |
| `ExactEquals` | `YamaCameraPose` | `bool ExactEquals(YamaCameraPose? other)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 36 |
| `FailedRequests` | `YamaCameraSyncEndpoint` | `long FailedRequests` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 282 |
| `FailedRequests` | `YamaDebugSessionAdapter` | `long FailedRequests` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 149 |
| `FailedRequests` | `YamaRemoteInspectorServer` | `long FailedRequests` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 99 |
| `FailedTransitions` | `YamaHostSessionCoordinator` | `long FailedTransitions` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 129 |
| `FailedTransitions` | `YamaHostSessionSnapshot` | `long FailedTransitions` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 80 |
| `Far` | `YamaCameraPose` | `float Fov, Near, Far` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 27 |
| `Find` | `YamaInspectorStore` | `YamaInspectorNode? Find(string nodeId)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 53 |
| `ForbiddenBuiltinLanguages` | `YamaExtensionManifest` | `static readonly string[] ForbiddenBuiltinLanguages = new string[]` | `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 24 |
| `ForbiddenDefaults` | `YamaLanguageProfile` | `List<string> ForbiddenDefaults` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 23 |
| `FrameInitialize` | `YamaLspClient` | `byte[] FrameInitialize(string rootUri)` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 73 |
| `FramesReceived` | `YamaDebugFrameChannel` | `long FramesReceived` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 101 |
| `FramesSent` | `YamaDebugFrameChannel` | `long FramesSent` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 100 |
| `FromJson` | `YamaCameraPose` | `static YamaCameraPose FromJson(JsonElement e)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 83 |
| `FromJson` | `YamaCameraPose` | `static YamaCameraPose FromJson(string json)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 99 |
| `FromJson` | `YamaCodeOssProduct` | `static YamaCodeOssProduct FromJson(string json)` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 45 |
| `FromJson` | `YamaHostSessionSnapshot` | `static YamaHostSessionSnapshot FromJson(string json)` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 85 |
| `FromJson` | `YamaLanguageProfile` | `static YamaLanguageProfile FromJson(string json)` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 31 |
| `Handle` | `YamaCameraSyncEndpoint` | `string Handle(string requestJson)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 305 |
| `Handle` | `YamaDebugSessionAdapter` | `string Handle(string requestJson)` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 159 |
| `HandledCamera` | `YamaHostSessionCoordinator` | `long HandledCamera` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 128 |
| `HandledCamera` | `YamaHostSessionSnapshot` | `long HandledCamera` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 79 |
| `HandledDap` | `YamaHostSessionCoordinator` | `long HandledDap` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 126 |
| `HandledDap` | `YamaHostSessionSnapshot` | `long HandledDap` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 77 |
| `HandledInspector` | `YamaHostSessionCoordinator` | `long HandledInspector` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 127 |
| `HandledInspector` | `YamaHostSessionSnapshot` | `long HandledInspector` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 78 |
| `HandledRequests` | `YamaCameraSyncEndpoint` | `long HandledRequests` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 281 |
| `HandledRequests` | `YamaDebugSessionAdapter` | `long HandledRequests` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 148 |
| `HandledRequests` | `YamaRemoteInspectorServer` | `long HandledRequests` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 98 |
| `HasExtensionsGallery` | `YamaCodeOssProduct` | `bool HasExtensionsGallery` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 21 |
| `HasHonestDeclaredScriptBinding` | `YamaLanguageProfile` | `bool HasHonestDeclaredScriptBinding` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 126 |
| `HasLanguageProfileSection` | `YamaCodeOssProduct` | `bool HasLanguageProfileSection` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 39 |
| `HasMinimalSection` | `YamaCodeOssProduct` | `bool HasMinimalSection` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 26 |
| `HasScriptBindingSection` | `YamaLanguageProfile` | `bool HasScriptBindingSection` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 26 |
| `HeaderName` | `YamaJsonRpcFraming` | `const string HeaderName = "Content-Length"` | `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 14 |
| `Initialize` | `YamaLspClient` | `string Initialize(string rootUri)` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 17 |
| `InitializeFrame` | `YamaCodeOssBridge` | `int InitializeFrame(string rootUri)` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 87 |
| `InspectorServer` | `YamaHostSessionCoordinator` | `YamaRemoteInspectorServer? InspectorServer` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 135 |
| `InstalledOptionalIds` | `YamaLanguageProfile` | `List<string> InstalledOptionalIds` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 22 |
| `IsBuiltIn` | `YamaLanguageProfile` | `bool IsBuiltIn(string id)` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 131 |
| `IsCleanMitBuild` | `YamaCodeOssBridge` | `bool IsCleanMitBuild` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 31 |
| `IsCleanMitBuild` | `YamaCodeOssProduct` | `bool IsCleanMitBuild` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 107 |
| `IsConnected` | `YamaHostSessionCoordinator` | `bool IsConnected` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 132 |
| `IsMinimalWebBuild` | `YamaCodeOssProduct` | `bool IsMinimalWebBuild` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 119 |
| `IsPaused` | `YamaRemoteInspectorServer` | `bool IsPaused` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 100 |
| `IsWellFormed` | `YamaExtensionManifest` | `static bool IsWellFormed(string json)` | `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 59 |
| `IsYamaFirst` | `YamaLanguageProfile` | `bool IsYamaFirst` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 116 |
| `IsYamaFirstLanguage` | `YamaCodeOssProduct` | `bool IsYamaFirstLanguage` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 133 |
| `JsonRpc` | `YamaJsonRpcFraming` | `static string JsonRpc(string method, int id, string paramsJson)` | `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 60 |
| `Kind` | `YamaMemoryTransportFactory` | `string Kind` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 53 |
| `LanguageProfileEnforced` | `YamaCodeOssProduct` | `bool LanguageProfileEnforced` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 42 |
| `LanguageProfileFile` | `YamaCodeOssProduct` | `string LanguageProfileFile` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 40 |
| `LanguageProfilePrimary` | `YamaCodeOssProduct` | `string LanguageProfilePrimary` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 41 |
| `LanguageProfileStrictYamaProject` | `YamaCodeOssProduct` | `bool LanguageProfileStrictYamaProject` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 43 |
| `LastContinueChangedState` | `YamaDebugSessionAdapter` | `bool LastContinueChangedState` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 150 |
| `LastError` | `YamaHostSessionCoordinator` | `string LastError` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 131 |
| `LastError` | `YamaHostSessionSnapshot` | `string LastError` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 82 |
| `LastExceptionFilters` | `YamaDebugSessionAdapter` | `IReadOnlyList<string> LastExceptionFilters` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 151 |
| `LastId` | `YamaLspClient` | `int LastId` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 15 |
| `LastSeq` | `YamaDapClient` | `int LastSeq` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 16 |
| `LastSeq` | `YamaDebugSessionAdapter` | `int LastSeq` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 147 |
| `LaunchesRealProcess` | `YamaMemoryTransportFactory` | `bool LaunchesRealProcess` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 54 |
| `LicenseName` | `YamaCodeOssProduct` | `string LicenseName` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 16 |
| `Link` | `YamaCameraSyncEndpoint` | `YamaCameraSyncLink Link` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 284 |
| `ListenersCreated` | `YamaNamedPipeDebugHost` | `int ListenersCreated` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 337 |
| `Local` | `YamaCameraSyncLink` | `YamaCameraPose? Local` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 168 |
| `LocalJson` | `YamaCameraSyncState` | `string? LocalJson` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 135 |
| `Locals` | `YamaRemoteInspectorServer` | `IReadOnlyDictionary<string, string> Locals` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 102 |
| `Lsp` | `YamaCodeOssBridge` | `YamaLspClient Lsp` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 17 |
| `ManifestJson` | `YamaCodeOssBridge` | `string ManifestJson` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 15 |
| `ManifestLanguagesJson` | `YamaLanguageProfile` | `string ManifestLanguagesJson()` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 135 |
| `Matches` | `YamaEditorCameraAdapter` | `bool Matches(YamaCameraPose pose)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 417 |
| `MaxFrameBytes` | `YamaDebugFrameChannel` | `int MaxFrameBytes` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 102 |
| `MaxHeaderBytes` | `YamaDebugFrameCodec` | `const int MaxHeaderBytes = 4096` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 23 |
| `MinimalBuildTarget` | `YamaCodeOssProduct` | `string MinimalBuildTarget` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 28 |
| `MinimalCompiledInThisRepo` | `YamaCodeOssProduct` | `bool MinimalCompiledInThisRepo` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 29 |
| `MinimalNoBranding` | `YamaCodeOssProduct` | `bool MinimalNoBranding` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 34 |
| `MinimalNoBuiltinExtensionDownload` | `YamaCodeOssProduct` | `bool MinimalNoBuiltinExtensionDownload` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 35 |
| `MinimalNoElectron` | `YamaCodeOssProduct` | `bool MinimalNoElectron` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 30 |
| `MinimalNoMarketplace` | `YamaCodeOssProduct` | `bool MinimalNoMarketplace` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 32 |
| `MinimalNoNativeModules` | `YamaCodeOssProduct` | `bool MinimalNoNativeModules` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 31 |
| `MinimalNoTelemetry` | `YamaCodeOssProduct` | `bool MinimalNoTelemetry` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 33 |
| `MinimalNoUpdateService` | `YamaCodeOssProduct` | `bool MinimalNoUpdateService` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 36 |
| `MinimalProfile` | `YamaCodeOssProduct` | `string MinimalProfile` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 27 |
| `Mode` | `YamaCameraPose` | `int Mode` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 32 |
| `Name` | `YamaInspectorNode` | `string Name` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 20 |
| `NameLong` | `YamaCodeOssProduct` | `string NameLong` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 15 |
| `NameShort` | `YamaCodeOssProduct` | `string NameShort` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 14 |
| `NodeCount` | `YamaInspectorStore` | `int NodeCount` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 34 |
| `NodeId` | `YamaInspectorNode` | `string NodeId` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 19 |
| `NodeIds` | `YamaInspectorStore` | `IEnumerable<string> NodeIds` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 37 |
| `OptionalIds` | `YamaLanguageProfile` | `List<string> OptionalIds` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 21 |
| `OrbitDistance` | `YamaCameraPose` | `float OrbitDistance` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 31 |
| `Origin` | `YamaCameraPose` | `string Origin = OriginEditor` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 34 |
| `OriginEditor` | `YamaCameraPose` | `const string OriginEditor = "editor"` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 22 |
| `OriginRuntime` | `YamaCameraPose` | `const string OriginRuntime = "runtime"` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 23 |
| `Ortho` | `YamaCameraPose` | `bool Ortho` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 28 |
| `OrthoWidth` | `YamaCameraPose` | `float OrthoWidth` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 29 |
| `Otz` | `YamaCameraPose` | `float Otx, Oty, Otz` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 30 |
| `ParseStackTrace` | `YamaDapClient` | `static List<(int FrameId, string Name, int Line)> ParseStackTrace(string json)` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 70 |
| `Pause` | `YamaHostSessionCoordinator` | `bool Pause()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 208 |
| `PeerChannel` | `YamaHostSessionCoordinator` | `YamaDebugFrameChannel? PeerChannel(string endpointId)` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 139 |
| `PendingOutboundCount` | `YamaCameraSyncLink` | `int PendingOutboundCount` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 167 |
| `PersistedWrites` | `YamaInspectorStore` | `long PersistedWrites` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 36 |
| `Phase` | `YamaHostSessionCoordinator` | `YamaHostSessionPhase Phase` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 123 |
| `Phase` | `YamaHostSessionSnapshot` | `string Phase` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 74 |
| `PrimaryEnforced` | `YamaLanguageProfile` | `bool PrimaryEnforced` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 16 |
| `PrimaryExtensions` | `YamaLanguageProfile` | `string[] PrimaryExtensions` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 17 |
| `PrimaryId` | `YamaLanguageProfile` | `string PrimaryId` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 15 |
| `Product` | `YamaCodeOssBridge` | `YamaCodeOssProduct Product` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 14 |
| `Profile` | `YamaCodeOssBridge` | `YamaLanguageProfile Profile` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 16 |
| `ProjectContract` | `YamaLanguageProfile` | `string ProjectContract` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 18 |
| `Properties` | `YamaInspectorNode` | `Dictionary<string, string> Properties` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 22 |
| `PushLocal` | `YamaCameraSyncLink` | `YamaCameraPose PushLocal(YamaCameraPose pose)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 172 |
| `Pz` | `YamaCameraPose` | `float Px, Py, Pz` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 25 |
| `Quote` | `YamaJsonRpcFraming` | `static string Quote(string s)` | `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 69 |
| `RealProcessLaunched` | `YamaHostSessionCoordinator` | `bool RealProcessLaunched` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 125 |
| `RealProcessLaunched` | `YamaHostSessionSnapshot` | `bool RealProcessLaunched` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 76 |
| `Reason` | `YamaCameraSyncDecision` | `string Reason` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 128 |
| `Receive` | `YamaDebugFrameChannel` | `string? Receive()` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 123 |
| `ReceiveRemote` | `YamaCameraSyncLink` | `YamaCameraSyncDecision ReceiveRemote(YamaCameraPose pose)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 194 |
| `Refresh` | `YamaEditorEngineInspectorAdapter` | `void Refresh()` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 309 |
| `Register` | `YamaInspectorStore` | `bool Register(string nodeId, string name, string typeName,` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 39 |
| `Remove` | `YamaInspectorStore` | `bool Remove(string nodeId)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 73 |
| `RequiredSystemIds` | `YamaLanguageProfile` | `List<string> RequiredSystemIds` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 20 |
| `Reset` | `YamaHostSessionCoordinator` | `bool Reset()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 217 |
| `RestoreState` | `YamaCameraSyncLink` | `void RestoreState(YamaCameraSyncState state)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 254 |
| `RestoreState` | `YamaHostSessionCoordinator` | `void RestoreState(YamaHostSessionSnapshot s)` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 259 |
| `Resume` | `YamaHostSessionCoordinator` | `bool Resume()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 209 |
| `Revision` | `YamaCameraPose` | `long Revision` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 33 |
| `Revision` | `YamaCameraSyncDecision` | `long Revision` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 129 |
| `Revision` | `YamaCameraSyncLink` | `long Revision` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 169 |
| `Revision` | `YamaCameraSyncState` | `long Revision` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 136 |
| `Roll` | `YamaCameraPose` | `float Yaw, Pitch, Roll` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 26 |
| `RunAsync` | `YamaNamedPipeDebugHost` | `async Task<int> RunAsync(string pipeName, YamaRemoteInspectorServer server,` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 363 |
| `Schema` | `YamaLanguageProfile` | `string Schema` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 14 |
| `ScriptBindingAbi` | `YamaLanguageProfile` | `string ScriptBindingAbi` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 28 |
| `ScriptBindingSchema` | `YamaLanguageProfile` | `string ScriptBindingSchema` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 27 |
| `Send` | `YamaDebugFrameChannel` | `void Send(string json)` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 114 |
| `SendPose` | `YamaCameraSyncEndpoint` | `YamaCameraPose SendPose(YamaDebugFrameChannel channel, YamaCameraPose pose,` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 290 |
| `ServeOne` | `YamaCameraSyncEndpoint` | `bool ServeOne(YamaDebugFrameChannel channel)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 363 |
| `ServeOne` | `YamaRemoteInspectorServer` | `bool ServeOne(YamaDebugFrameChannel channel)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 163 |
| `ServeUntilClosed` | `YamaRemoteInspectorServer` | `int ServeUntilClosed(YamaDebugFrameChannel channel, CancellationToken ct = default)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 173 |
| `ServerStreamTypeName` | `YamaNamedPipeDebugHost` | `string ServerStreamTypeName` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 339 |
| `Session` | `YamaDebugSessionAdapter` | `DebugSession Session` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 152 |
| `SetBreakpoints` | `YamaDapClient` | `string SetBreakpoints(string sourcePath, int[] lines)` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 26 |
| `SetExceptionBreakpoints` | `YamaDapClient` | `string SetExceptionBreakpoints(string[] filters)` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 48 |
| `SetLocal` | `YamaRemoteInspectorServer` | `void SetLocal(string name, string value)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 109 |
| `SetProperty` | `YamaInspectorStore` | `bool SetProperty(string nodeId, string name, string value)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 57 |
| `Shutdown` | `YamaLspClient` | `string Shutdown()` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 36 |
| `SkippedTicksWhilePaused` | `YamaHostSessionCoordinator` | `long SkippedTicksWhilePaused` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 130 |
| `SkippedTicksWhilePaused` | `YamaHostSessionSnapshot` | `long SkippedTicksWhilePaused` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 81 |
| `Snapshot` | `YamaInspectorStore` | `IReadOnlyDictionary<string, string> Snapshot(string nodeId)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 66 |
| `SnapshotState` | `YamaCameraSyncLink` | `YamaCameraSyncState SnapshotState()` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 247 |
| `SnapshotState` | `YamaHostSessionCoordinator` | `YamaHostSessionSnapshot SnapshotState()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 250 |
| `StackTrace` | `YamaDapClient` | `string StackTrace(int threadId)` | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 43 |
| `Start` | `YamaHostSessionCoordinator` | `bool Start()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 184 |
| `Stop` | `YamaHostSessionCoordinator` | `bool Stop()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 211 |
| `Store` | `YamaEditorEngineInspectorAdapter` | `YamaInspectorStore Store` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 273 |
| `Store` | `YamaRemoteInspectorServer` | `YamaInspectorStore Store` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 103 |
| `StrictYamaProject` | `YamaLanguageProfile` | `bool StrictYamaProject` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 19 |
| `TelemetryEnabled` | `YamaCodeOssProduct` | `bool TelemetryEnabled` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 19 |
| `TelemetryEndpoint` | `YamaCodeOssProduct` | `string TelemetryEndpoint` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 20 |
| `Tick` | `YamaHostSessionCoordinator` | `int Tick()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 220 |
| `ToJson` | `YamaCameraPose` | `string ToJson()` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 64 |
| `ToJson` | `YamaHostSessionSnapshot` | `string ToJson()` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 84 |
| `TransportKind` | `YamaHostSessionCoordinator` | `string TransportKind` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 124 |
| `TransportKind` | `YamaHostSessionSnapshot` | `string TransportKind` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 75 |
| `TryDecode` | `YamaJsonRpcFraming` | `static bool TryDecode(byte[] frame, out string jsonPayload)` | `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 29 |
| `TryParseResponse` | `YamaLspClient` | `static bool TryParseResponse(string json, out int id,` | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 77 |
| `TypeName` | `YamaInspectorNode` | `string TypeName` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 21 |
| `Version` | `YamaCodeOssProduct` | `string Version` | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 17 |
| `VmImplemented` | `YamaLanguageProfile` | `bool VmImplemented` | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 29 |
| `Watches` | `YamaRemoteInspectorServer` | `IReadOnlyList<string> Watches` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 101 |
| `WriteCount` | `YamaInspectorStore` | `long WriteCount` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 35 |
| `YamaCameraSyncEndpoint` | `YamaCameraSyncEndpoint` | `YamaCameraSyncEndpoint(YamaCameraSyncLink link)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 286 |
| `YamaCodeOssBridge` | `YamaCodeOssBridge` | `YamaCodeOssBridge(string productJson, string version)` | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 21 |
| `YamaDebugFrameChannel` | `YamaDebugFrameChannel` | `YamaDebugFrameChannel(Stream inbound, Stream outbound,` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 104 |
| `YamaDebugSessionAdapter` | `YamaDebugSessionAdapter` | `YamaDebugSessionAdapter(DebugSession session)` | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 154 |
| `YamaEditorCameraAdapter` | `YamaEditorCameraAdapter` | `YamaEditorCameraAdapter(EditorCameraController? controller = null)` | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 387 |
| `YamaEditorEngineInspectorAdapter` | `YamaEditorEngineInspectorAdapter` | `YamaEditorEngineInspectorAdapter(YamaInspectorStore store)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 275 |
| `YamaHostSessionCoordinator` | `YamaHostSessionCoordinator` | `YamaHostSessionCoordinator(IYamaHostTransportFactory factory)` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 120 |
| `YamaHostStreams` | `YamaHostStreams` | `YamaHostStreams(Stream inbound, Stream outbound)` | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 20 |
| `YamaRemoteInspectorServer` | `YamaRemoteInspectorServer` | `YamaRemoteInspectorServer(YamaInspectorStore store)` | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 105 |
