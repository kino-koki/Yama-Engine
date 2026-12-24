# 签名倒排索引 · `YamaGame`

> 41 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 41 |
| 不同成员名 | 31 |
| 涉及类型 | 10 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Analyze` | `CodeDiagnostics` | `static IReadOnlyList<CodeDiagnostic> Analyze(CodeDocument document)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 269 |
| `Analyze` | `CompileFeedbackAnalyzer` | `static CompileResult Analyze(CodeDocument document)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 409 |
| `Arguments` | `ExternalCodeEditorOpenPlan` | `string Arguments` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 321 |
| `Boundary` | `ExternalCodeEditorDescriptor` | `CodeEditorBoundary Boundary` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 314 |
| `Boundary` | `ExternalCodeEditorOpenPlan` | `CodeEditorBoundary Boundary` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 322 |
| `Code` | `CompileMessage` | `string Code` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 398 |
| `Column` | `CompileMessage` | `int Column` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 402 |
| `CompileTime` | `CompileResult` | `TimeSpan CompileTime` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 391 |
| `CorePolicy` | `ExternalCodeEditorOpenPlan` | `CodeCorePolicy CorePolicy` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 323 |
| `CreateDefault` | `ExternalCodeEditorCatalog` | `static ExternalCodeEditorCatalog CreateDefault()` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 330 |
| `CreateOpenPlan` | `ExternalCodeEditorCatalog` | `ExternalCodeEditorOpenPlan CreateOpenPlan(CodeEditorKind kind, string workspaceFile)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 365 |
| `CreateScript` | `InEngineCodeEditor` | `CodeDocument CreateScript(string className, ScriptTemplate template)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 190 |
| `DisplayName` | `ExternalCodeEditorDescriptor` | `string DisplayName` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 312 |
| `Editors` | `ExternalCodeEditorCatalog` | `IReadOnlyList<ExternalCodeEditorDescriptor> Editors` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 328 |
| `ErrorCount` | `CompileResult` | `int ErrorCount` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 389 |
| `ExecutableCandidates` | `ExternalCodeEditorDescriptor` | `IReadOnlyList<string> ExecutableCandidates` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 313 |
| `ExecutableCandidates` | `ExternalCodeEditorOpenPlan` | `IReadOnlyList<string> ExecutableCandidates` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 320 |
| `FilePath` | `CompileMessage` | `string FilePath` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 400 |
| `Kind` | `ExternalCodeEditorDescriptor` | `CodeEditorKind Kind` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 311 |
| `Kind` | `ExternalCodeEditorOpenPlan` | `CodeEditorKind Kind` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 319 |
| `Line` | `CompileMessage` | `int Line` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 401 |
| `Log` | `YamaScript` | `void Log(string message)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 108 |
| `Message` | `CompileMessage` | `string Message` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 399 |
| `Messages` | `CompileResult` | `List<CompileMessage> Messages` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 388 |
| `OnStart` | `InEngineCodeEditor` | `override void OnStart()` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 216 |
| `OnStart` | `InEngineCodeEditor` | `override void OnStart()` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 249 |
| `OnStart` | `YamaScript` | `virtual void OnStart()` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 106 |
| `OnUpdate` | `InEngineCodeEditor` | `override void OnUpdate(float deltaTime)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 220 |
| `OnUpdate` | `InEngineCodeEditor` | `override void OnUpdate(float deltaTime)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 234 |
| `OnUpdate` | `YamaScript` | `virtual void OnUpdate(float deltaTime)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 107 |
| `Open` | `InEngineCodeEditor` | `static InEngineCodeEditor Open(string scriptsDirectory)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 185 |
| `OpenDocument` | `InEngineCodeEditor` | `CodeDocument OpenDocument(string filePath)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 204 |
| `PolicyText` | `CodeCorePolicy` | `string PolicyText` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 306 |
| `RequiresSelfDevelopedRuntimeCore` | `CodeCorePolicy` | `bool RequiresSelfDevelopedRuntimeCore` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 305 |
| `ScriptsDirectory` | `InEngineCodeEditor` | `string ScriptsDirectory` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 177 |
| `Severity` | `CompileMessage` | `CodeDiagnosticSeverity Severity` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 397 |
| `Success` | `CompileResult` | `bool Success` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 387 |
| `WarningCount` | `CompileResult` | `int WarningCount` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 390 |
| `class` | `InEngineCodeEditor` | `sealed class` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 214 |
| `class` | `InEngineCodeEditor` | `sealed class` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 232 |
| `class` | `InEngineCodeEditor` | `sealed class` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 247 |
