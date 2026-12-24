# API 参考 · CodeEditing

> 源码目录 `CodeEditing` 下 8 个 C# 文件、74 个类型声明、557 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 74 |
| 公开/受保护成员 | 557 |
| 带 XML/行注释的类型 | 33 |
| 源码行数（含注释与空行） | 5589 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaEngine.CodeEditing` — 61 个类型
- `YamaGame` — 13 个类型

## 类型与成员

### 源文件 `YamaEngine/CodeEditing/CodeDebugger.cs`

该文件 558 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Reflection`, `YamaEngine.Scripting`

#### `YamaEngine.CodeEditing.Breakpoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>断点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string File` | 39 |  |
| `int Line` | 40 |  |
| `string Condition` | 41 |  |
| `int HitCountTarget` | 42 |  |
| `int CurrentHitCount` | 43 |  |
| `bool Enabled` | 44 |  |
| `bool IsConditional` | 45 |  |
| `string LastError` | 46 |  |
| `override string ToString()` | 47 |  |

#### `YamaEngine.CodeEditing.DebugState`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.DebugBreakMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.VariableInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 59 |  |
| `string Type` | 60 |  |
| `string Value` | 61 |  |
| `bool HasChildren` | 62 |  |
| `List<VariableInfo> Children` | 63 |  |
| `override string ToString()` | 64 |  |

#### `YamaEngine.CodeEditing.StackFrame`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Function` | 69 |  |
| `string File` | 70 |  |
| `int Line` | 71 |  |
| `List<VariableInfo> Variables` | 72 |  |
| `override string ToString()` | 73 |  |

#### `YamaEngine.CodeEditing.WatchExpression`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Expression` | 82 |  |
| `string Value` | 83 |  |
| `string TypeName` | 84 |  |
| `bool IsValid` | 85 |  |
| `string LastError` | 86 |  |

#### `YamaEngine.CodeEditing.WatchWindow`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<WatchExpression> Watches` | 92 |  |
| `void Add(string expression)` | 93 |  |
| `bool Remove(string expression)` | 94 |  |
| `void Clear()` | 95 |  |
| `void EvaluateAll(object? instance)` | 96 |  |

#### `YamaEngine.CodeEditing.ImmediateWindow`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<string> History` | 111 |  |
| `string Execute(string input, object? instance)` | 112 |  |
| `void ClearHistory()` | 128 |  |

#### `YamaEngine.CodeEditing.DebugSession`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DebugState State` | 157 |  |
| `DebugBreakMode BreakMode` | 158 |  |
| `ScriptInstance? CurrentInstance` | 159 |  |
| `int CurrentLine` | 160 |  |
| `WatchWindow Watches` | 161 |  |
| `ImmediateWindow Immediate` | 162 |  |
| `IReadOnlyList<Breakpoint> Breakpoints` | 163 |  |
| `event EventHandler? BreakpointHit` | 165 |  |
| `event EventHandler<DebugState>? StateChanged` | 166 |  |
| `void Attach()` | 168 |  |
| `void Detach()` | 177 |  |
| `Breakpoint SetBreakpoint(string file, int line, string? condition = null, int hitCountTarget = 0)` | 186 |  |
| `bool RemoveBreakpoint(Breakpoint bp)` | 193 |  |
| `Breakpoint? ToggleBreakpoint(string file, int line)` | 195 |  |
| `void ClearBreakpoints()` | 202 |  |
| `IReadOnlyList<Breakpoint> GetBreakpoints(string file)` | 203 |  |
| `void Continue()` | 205 |  |
| `void StepOver()` | 206 |  |
| `void StepInto()` | 207 |  |
| `void StepOut()` | 208 |  |
| `void Pause()` | 209 |  |
| `void Stop()` | 210 |  |
| `bool OnBeforeUpdate(ScriptInstance instance, int line)` | 213 | summary>在 ScriptInstance.OnUpdate 之前调用, 检查是否命中断点。</summary> |
| `void OnAfterUpdate(ScriptInstance instance, int line)` | 231 | summary>在 ScriptInstance.OnUpdate 之后调用, 处理单步。</summary> |
| `bool OnBeforeFrame(string sourcePath, int line, object? instance)` | 252 | summary> |
| `void OnAfterFrame(string sourcePath, int line, object? instance)` | 270 |  |
| `void DebugTick(ScriptRuntimeManager runtime, float deltaTime)` | 320 | summary>驱动整个 ScriptRuntimeManager 的调试更新 (替代直接 Tick)。</summary> |
| `bool EvaluateCondition(object? instance, string condition, out bool result, out string error)` | 383 |  |
| `IReadOnlyList<StackFrame> GetCallStack()` | 386 |  |
| `List<VariableInfo> GetLocalVariables()` | 405 |  |
| `VariableInfo? EvaluateExpression(string expression)` | 412 |  |

#### `YamaEngine.CodeEditing.DebugEvaluator`

- 类别：`internal static class`
- 声明位置：`YamaEngine/CodeEditing/CodeDebugger.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static object? GetValue(object? obj, string path)` | 436 |  |
| `static bool TrySetValue(object obj, string path, string literal)` | 451 |  |
| `static List<VariableInfo> GetVariables(object obj)` | 471 |  |
| `static string Format(object? val)` | 491 |  |
| `static bool HasChildren(object? val)` | 503 |  |
| `static bool EvaluateCondition(object? instance, string condition, out bool result, out string error)` | 511 |  |

### 源文件 `YamaEngine/CodeEditing/CodeEditingSystem.cs`

该文件 548 行；下列 18 个类型声明。
文件级 using（3）：`System.Text`, `System.Text.Json`, `YamaGame`

#### `YamaEngine.CodeEditing.CodeEditorBoundary`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.ScriptTemplate`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.CodeWorkspaceOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectRoot` | 21 |  |
| `string ProjectName` | 22 |  |
| `string EngineAssemblyName` | 23 |  |
| `bool GenerateVsCodeCompatibility` | 24 |  |

#### `YamaEngine.CodeEditing.CodeWorkspaceResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectRoot` | 29 |  |
| `string ScriptsDirectory` | 30 |  |
| `string ScriptProjectFile` | 31 |  |
| `string WorkspaceFile` | 32 |  |
| `string TasksFile` | 33 |  |
| `string LaunchFile` | 34 |  |
| `CodeEditorBoundary EditorBoundary` | 35 |  |

#### `YamaEngine.CodeEditing.CodeWorkspaceGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CodeWorkspaceResult Generate(CodeWorkspaceOptions options)` | 40 |  |

#### `YamaGame.YamaScript`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual void OnStart()` | 106 |  |
| `virtual void OnUpdate(float deltaTime)` | 107 |  |
| `void Log(string message)` | 108 |  |

#### `YamaGame.InEngineCodeEditor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:175`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ScriptsDirectory` | 177 |  |
| `static InEngineCodeEditor Open(string scriptsDirectory)` | 185 |  |
| `CodeDocument CreateScript(string className, ScriptTemplate template)` | 190 |  |
| `CodeDocument OpenDocument(string filePath)` | 204 |  |
| `sealed class` | 214 |  |
| `override void OnStart()` | 216 |  |
| `override void OnUpdate(float deltaTime)` | 220 |  |
| `sealed class` | 232 |  |
| `override void OnUpdate(float deltaTime)` | 234 |  |
| `sealed class` | 247 |  |
| `override void OnStart()` | 249 |  |

#### `YamaGame.CodeDiagnosticSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaGame`

#### `YamaGame.CodeDiagnostic`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:265`
- 继承/泛型尾缀：`(CodeDiagnosticSeverity Severity, string Message, int Line)`
- 公开/受保护成员：0
- 命名空间：`YamaGame`

#### `YamaGame.CodeDiagnostics`

- 类别：`public static class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IReadOnlyList<CodeDiagnostic> Analyze(CodeDocument document)` | 269 |  |

#### `YamaGame.CodeEditorKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:295`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaGame`

#### `YamaGame.CodeCorePolicy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool RequiresSelfDevelopedRuntimeCore` | 305 |  |
| `string PolicyText` | 306 |  |

#### `YamaGame.ExternalCodeEditorDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:309`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CodeEditorKind Kind` | 311 |  |
| `string DisplayName` | 312 |  |
| `IReadOnlyList<string> ExecutableCandidates` | 313 |  |
| `CodeEditorBoundary Boundary` | 314 |  |

#### `YamaGame.ExternalCodeEditorOpenPlan`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:317`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CodeEditorKind Kind` | 319 |  |
| `IReadOnlyList<string> ExecutableCandidates` | 320 |  |
| `string Arguments` | 321 |  |
| `CodeEditorBoundary Boundary` | 322 |  |
| `CodeCorePolicy CorePolicy` | 323 |  |

#### `YamaGame.ExternalCodeEditorCatalog`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaGame`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ExternalCodeEditorDescriptor> Editors` | 328 |  |
| `static ExternalCodeEditorCatalog CreateDefault()` | 330 |  |
| `ExternalCodeEditorOpenPlan CreateOpenPlan(CodeEditorKind kind, string workspaceFile)` | 365 |  |

#### `YamaGame.CompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:385`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaGame`
- 源码注释摘要：summary>编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 387 |  |
| `List<CompileMessage> Messages` | 388 |  |
| `int ErrorCount` | 389 |  |
| `int WarningCount` | 390 |  |
| `TimeSpan CompileTime` | 391 |  |

#### `YamaGame.CompileMessage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:395`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaGame`
- 源码注释摘要：summary>编译消息 (错误/警告)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CodeDiagnosticSeverity Severity` | 397 |  |
| `string Code` | 398 |  |
| `string Message` | 399 |  |
| `string FilePath` | 400 |  |
| `int Line` | 401 |  |
| `int Column` | 402 |  |

#### `YamaGame.CompileFeedbackAnalyzer`

- 类别：`public static class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditingSystem.cs:406`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaGame`
- 源码注释摘要：summary>编译反馈分析器: 对代码文档执行轻量级静态分析, 模拟编译反馈。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CompileResult Analyze(CodeDocument document)` | 409 | summary>分析代码文档并生成编译反馈结果。</summary> |

### 源文件 `YamaEngine/CodeEditing/CodeEditorCore.cs`

该文件 675 行；下列 13 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Drawing`, `System.IO`, `System.Linq`, `System.Text`

#### `YamaEngine.CodeEditing.TokenType`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>Token 类型 (用于着色分类)。</summary>

#### `YamaEngine.CodeEditing.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:34`
- 继承/泛型尾缀：`Token(TokenType Type, string Text, int Line, int Column, int Length)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>词法 Token: 类型 + 文本 + 位置 (Line/Column 均为 0 基) + 长度。</summary>

#### `YamaEngine.CodeEditing.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:37`
- 继承/泛型尾缀：`TextSegment(string Text, int StartLine, int StartCol)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>文本片段 (基于行/列)。</summary>

#### `YamaEngine.CodeEditing.CodeLanguage`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>支持的语言。</summary>

#### `YamaEngine.CodeEditing.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:43`
- 继承/泛型尾缀：`TextPosition(int Line, int Column) : IComparable<TextPosition>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>文本位置 (Line/Column 均为 0 基)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly TextPosition Zero = new(0, 0)` | 45 |  |
| `int CompareTo(TextPosition other)` | 46 |  |
| `static bool operator <(TextPosition a, TextPosition b)` | 51 |  |
| `static bool operator >(TextPosition a, TextPosition b)` | 52 |  |
| `static bool operator <=(TextPosition a, TextPosition b)` | 53 |  |
| `static bool operator >=(TextPosition a, TextPosition b)` | 54 |  |

#### `YamaEngine.CodeEditing.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:58`
- 继承/泛型尾缀：`TextRange(TextPosition Start, TextPosition End)`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>文本范围 (半开区间 [Start, End))。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static TextRange Empty(TextPosition p)` | 60 |  |
| `bool IsEmpty` | 61 |  |
| `TextRange Normalized` | 62 |  |

#### `YamaEngine.CodeEditing.CodeDocument`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>代码文档: 按行存储文本, 维护光标/选择/撤销重做栈与修改标记。</summary>

#### `YamaEngine.CodeEditing.Snapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Lines` | 74 |  |
| `TextPosition Cursor` | 75 |  |
| `TextRange? Selection` | 76 |  |
| `bool Modified` | 77 |  |
| `Snapshot(List<string> lines, TextPosition cursor, TextRange? sel, bool modified)` | 78 |  |
| `string FilePath` | 86 |  |
| `IReadOnlyList<string> TextLines` | 87 |  |
| `TextPosition Cursor` | 88 |  |
| `TextRange? Selection` | 89 |  |
| `Stack<Snapshot> UndoStack` | 90 |  |
| `Stack<Snapshot> RedoStack` | 91 |  |
| `bool Modified` | 92 |  |
| `int LineCount` | 93 |  |
| `string Text` | 94 |  |
| `CodeLanguage Language` | 95 |  |
| `CodeDocument(string filePath, string text)` | 97 |  |
| `void InsertText(TextPosition pos, string text)` | 110 |  |
| `void DeleteText(TextRange range)` | 118 |  |
| `void ReplaceText(TextRange range, string text)` | 128 |  |
| `int Replace(string oldText, string newText)` | 141 | summary> |
| `bool Undo()` | 216 |  |
| `bool Redo()` | 225 |  |
| `void MarkSaved()` | 234 |  |
| `void Save()` | 236 |  |
| `int PositionToOffset(TextPosition pos)` | 245 |  |
| `TextPosition OffsetToPosition(int offset)` | 254 |  |
| `string GetText(TextRange range)` | 267 |  |
| `string GetLineText(int line)` | 276 |  |
| `int GetBraceDepth(int line)` | 278 |  |
| `void ApplyEdit(int startOffset, int endOffset, string newText)` | 287 | summary>按绝对字符偏移区间应用文本替换（供批量编辑/格式化/搜索替换路径使用）。</summary> |
| `string GetLineIndent(int line)` | 298 | summary>获取指定行的前导空白（缩进）字符串。</summary> |
| `CodeDocument Clone()` | 307 |  |

#### `YamaEngine.CodeEditing.SyntaxTokenizer`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:315`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>词法分析器基类。子类通过 IsKeyword/IsKnownType 提供语言词表。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract IReadOnlyList<Token> Tokenize(string source)` | 317 |  |
| `abstract bool IsKeyword(string word)` | 318 |  |
| `abstract bool IsKnownType(string word)` | 319 |  |
| `static SyntaxTokenizer Create(CodeLanguage lang)` | 321 |  |
| `List<Token> ScanCore(string src)` | 328 |  |
| `TokenType ClassifyIdentifier(string word, string src, int next)` | 470 |  |

#### `YamaEngine.CodeEditing.CSharpTokenizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:537`
- 继承/泛型尾缀：`: SyntaxTokenizer`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsKeyword(string word)` | 560 |  |
| `override bool IsKnownType(string word)` | 561 |  |
| `override IReadOnlyList<Token> Tokenize(string source)` | 562 |  |

#### `YamaEngine.CodeEditing.HlslTokenizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:569`
- 继承/泛型尾缀：`: SyntaxTokenizer`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsKeyword(string word)` | 591 |  |
| `override bool IsKnownType(string word)` | 592 |  |
| `override IReadOnlyList<Token> Tokenize(string source)` | 593 |  |

#### `YamaEngine.CodeEditing.PlainTokenizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:600`
- 继承/泛型尾缀：`: SyntaxTokenizer`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsKeyword(string word)` | 602 |  |
| `override bool IsKnownType(string word)` | 603 |  |
| `override IReadOnlyList<Token> Tokenize(string source)` | 604 |  |

#### `YamaEngine.CodeEditing.SyntaxHighlighter`

- 类别：`public static class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorCore.cs:623`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<(TextSegment Segment, Color Color)> Highlight(string text, CodeLanguage language)` | 641 |  |
| `static List<int> ComputeLineStarts(string text)` | 659 |  |
| `static int OffsetFromLineCol(List<int> lineStarts, int line, int column)` | 666 |  |
| `static Color GetColor(TokenType type)` | 673 |  |

### 源文件 `YamaEngine/CodeEditing/CodeEditorView.cs`

该文件 2164 行；下列 15 个类型声明。
文件级 using（12）：`System`, `System.Collections`, `System.Collections.Generic`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Drawing`, `System.Linq`, `System.Runtime.CompilerServices`, `System.Text`, `System.Text.RegularExpressions`, `System.Windows.Input`, `YamaEngine.Scripting`

#### `YamaEngine.CodeEditing.SearchState`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>搜索状态。</summary>

#### `YamaEngine.CodeEditing.ErrorSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>错误严重性级别。</summary>

#### `YamaEngine.CodeEditing.ErrorMark`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:77`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary> / 错误标记。记录源代码中某行的错误/警告信息, 用于编辑器边距图标和波浪线显示。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Line` | 86 | summary>行号 (1 基)。</summary> |
| `string Message` | 93 | summary>错误消息。</summary> |
| `ErrorSeverity Severity` | 100 | summary>严重性。</summary> |
| `int StartColumn` | 107 | summary>波浪线起始列 (0 基, -1 表示整行)。</summary> |
| `int EndColumn` | 114 | summary>波浪线结束列 (0 基, -1 表示行尾)。</summary> |
| `ErrorMark()` | 120 |  |
| `ErrorMark(int line, string message, ErrorSeverity severity)` | 122 |  |
| `ErrorMark(int line, string message, ErrorSeverity severity, int startColumn, int endColumn)` | 131 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 140 |  |

#### `YamaEngine.CodeEditing.EditorFontSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:150`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>编辑器字体设置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FontFamily` | 157 | summary>等宽字体族 (推荐 Cascadia Code, 回退 Consolas)。</summary> |
| `double FontSize` | 164 | summary>字号 (px)。</summary> |
| `double LineHeight` | 171 | summary>行高 (px)。</summary> |
| `double CharWidth` | 178 | summary>字符宽度估算 (等宽字体 = FontSize * 0.6)。</summary> |
| `event PropertyChangedEventHandler? PropertyChanged` | 180 |  |

#### `YamaEngine.CodeEditing.EditorSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:186`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>编辑器显示与行为设置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorFontSettings Font` | 201 |  |
| `int TabSize` | 204 | summary>Tab 宽度 (空格数)。</summary> |
| `bool InsertSpaces` | 211 | summary>是否用空格替代 Tab。</summary> |
| `bool ShowLineNumbers` | 217 |  |
| `bool ShowWhitespace` | 223 |  |
| `bool WordWrap` | 229 |  |
| `bool ShowBreakpointMargin` | 235 |  |
| `bool ShowFoldMargin` | 241 |  |
| `bool HighlightCurrentLine` | 247 |  |
| `bool AutoIndent` | 253 |  |
| `bool AutoBraceCompletion` | 259 |  |
| `int MaxVisibleLines` | 266 | summary>最大可见行数 (虚拟化用)。</summary> |
| `string GetIndentString()` | 273 | summary>获取缩进字符串。</summary> |
| `event PropertyChangedEventHandler? PropertyChanged` | 276 |  |

#### `YamaEngine.CodeEditing.ViewportInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:286`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>编辑器视口信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FirstVisibleLine` | 296 |  |
| `int VisibleLineCount` | 302 |  |
| `int TotalLines` | 308 |  |
| `double ScrollX` | 314 |  |
| `double ScrollY` | 320 |  |
| `double MaxScrollX` | 326 |  |
| `double MaxScrollY` | 332 |  |
| `double VerticalScrollRatio` | 339 | summary>垂直滚动比例 (0~1)。</summary> |
| `double HorizontalScrollRatio` | 343 | summary>水平滚动比例 (0~1)。</summary> |
| `int LastVisibleLineExclusive` | 347 | summary>最后可见行 (0 基, 不含)。</summary> |
| `event PropertyChangedEventHandler? PropertyChanged` | 350 |  |

#### `YamaEngine.CodeEditing.VisibleLineInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>可见行渲染信息 (供上层绘制使用)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LineNumber` | 359 | summary>行号 (1 基)。</summary> |
| `string Text` | 362 | summary>行文本 (0 基行索引对应的 TextLines[i])。</summary> |
| `IReadOnlyList<ColoredSegment> Segments` | 365 | summary>该行的着色段。</summary> |
| `bool HasBreakpoint` | 368 | summary>该行是否有断点。</summary> |
| `bool HasError` | 371 | summary>该行是否有错误标记。</summary> |
| `IReadOnlyList<ErrorMark> Errors` | 374 | summary>该行的错误标记列表。</summary> |
| `bool IsCurrentLine` | 377 | summary>是否为当前光标所在行。</summary> |
| `bool IsFolded` | 380 | summary>是否在折叠区域内 (被折叠隐藏)。</summary> |
| `string Indent` | 383 | summary>行首缩进字符串。</summary> |

#### `YamaEngine.CodeEditing.SearchOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:391`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>搜索选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SearchText` | 400 |  |
| `string ReplaceText` | 406 |  |
| `bool MatchCase` | 412 |  |
| `bool WholeWord` | 418 |  |
| `bool UseRegex` | 424 |  |
| `bool SearchUp` | 430 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 436 |  |

#### `YamaEngine.CodeEditing.SearchResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:442`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>搜索结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Line` | 444 |  |
| `int Column` | 445 |  |
| `int Length` | 446 |  |
| `string MatchText` | 447 |  |
| `TextPosition ToPosition()` | 449 |  |
| `TextRange ToRange()` | 450 |  |

#### `YamaEngine.CodeEditing.BreakpointToggleEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:460`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>断点切换事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Line` | 462 |  |
| `bool Enabled` | 463 |  |

#### `YamaEngine.CodeEditing.CursorMovedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:467`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>光标移动事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextPosition OldPosition` | 469 |  |
| `TextPosition NewPosition` | 470 |  |

#### `YamaEngine.CodeEditing.TextChangedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:474`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>文本变更事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextRange ChangedRange` | 476 |  |
| `string OldText` | 477 |  |
| `string NewText` | 478 |  |

#### `YamaEngine.CodeEditing.RelayCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:486`
- 继承/泛型尾缀：`: ICommand`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>简单的 ICommand 实现, 用于 ViewModel 命令绑定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RelayCommand(Action execute, Func<bool>? canExecute = null)` | 491 |  |
| `RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)` | 497 |  |
| `bool CanExecute(object? parameter)` | 503 |  |
| `void Execute(object? parameter)` | 504 |  |
| `event EventHandler? CanExecuteChanged` | 506 |  |
| `void RaiseCanExecuteChanged()` | 507 |  |

#### `YamaEngine.CodeEditing.TextEditorControl`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:518`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：76
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary> / 代码编辑器控件逻辑层。管理文档、光标、选择、滚动、断点、搜索等状态, / 为上层 WinUI 渲染提供数据。不继承任何 UI 类, 纯逻辑控制器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CodeDocument? Document` | 538 | summary>当前编辑的代码文档。</summary> |
| `EditorSettings Settings` | 553 | summary>编辑器设置。</summary> |
| `ViewportInfo Viewport` | 556 | summary>视口信息。</summary> |
| `CodeLanguage Language` | 559 | summary>当前语言。</summary> |
| `SearchOptions SearchOptions` | 566 | summary>搜索选项。</summary> |
| `SearchState SearchState` | 573 | summary>搜索状态。</summary> |
| `int SearchResultCount` | 580 | summary>搜索结果数量。</summary> |
| `int CurrentSearchIndex` | 583 | summary>当前搜索结果索引 (0 基, -1 表示无)。</summary> |
| `IReadOnlyCollection<int> BreakpointLines` | 590 | summary>断点行集合 (1 基, 只读)。</summary> |
| `IReadOnlyList<FoldRange> FoldRanges` | 593 | summary>折叠范围列表。</summary> |
| `TextPosition Cursor` | 596 | summary>光标位置。</summary> |
| `TextRange? Selection` | 599 | summary>选择范围。</summary> |
| `bool HasSelection` | 602 | summary>是否有选择文本。</summary> |
| `bool CanUndo` | 605 | summary>是否可撤销。</summary> |
| `bool CanRedo` | 608 | summary>是否可重做。</summary> |
| `int LineNumberMarginWidth` | 611 | summary>行号边距宽度 (字符数)。</summary> |
| `event EventHandler<CursorMovedEventArgs>? CursorMoved` | 617 | summary>光标移动事件。</summary> |
| `event EventHandler<TextChangedEventArgs>? TextChanged` | 620 | summary>文本变更事件。</summary> |
| `event EventHandler<BreakpointToggleEventArgs>? BreakpointToggled` | 623 | summary>断点切换事件。</summary> |
| `event PropertyChangedEventHandler? PropertyChanged` | 626 | summary>属性变更事件。</summary> |
| `void SetDocument(CodeDocument? document)` | 657 | summary>设置文档内容。</summary> |
| `void LoadFile(string filePath)` | 663 | summary>从文件加载文档。</summary> |
| `bool Save()` | 671 | summary>保存当前文档。</summary> |
| `void TypeText(string text)` | 681 | summary>在光标处插入文本。</summary> |
| `void Backspace()` | 706 | summary>删除选择区域或光标前的字符 (Backspace)。</summary> |
| `void Delete()` | 748 | summary>删除选择区域或光标后的字符 (Delete)。</summary> |
| `void InsertNewLine()` | 788 | summary>插入换行 (带自动缩进)。</summary> |
| `void InsertTab()` | 828 | summary>Tab 键处理 (插入缩进)。</summary> |
| `void RemoveIndent()` | 853 | summary>Shift+Tab: 减少缩进。</summary> |
| `void Undo()` | 895 |  |
| `void Redo()` | 903 |  |
| `void MoveCursor(TextPosition position, bool extendSelection = false)` | 914 | summary>移动光标。</summary> |
| `void MoveLeft(bool extendSelection = false)` | 942 | summary>光标左移。</summary> |
| `void MoveRight(bool extendSelection = false)` | 954 | summary>光标右移。</summary> |
| `void MoveUp(bool extendSelection = false)` | 966 | summary>光标上移。</summary> |
| `void MoveDown(bool extendSelection = false)` | 979 | summary>光标下移。</summary> |
| `void MoveToLineStart(bool extendSelection = false)` | 992 | summary>光标移到行首。</summary> |
| `void MoveToLineEnd(bool extendSelection = false)` | 1003 | summary>光标移到行尾。</summary> |
| `void MoveToDocumentStart(bool extendSelection = false)` | 1010 | summary>光标移到文档开头。</summary> |
| `void MoveToDocumentEnd(bool extendSelection = false)` | 1014 | summary>光标移到文档末尾。</summary> |
| `void MovePageUp(bool extendSelection = false)` | 1022 | summary>光标按页上移。</summary> |
| `void MovePageDown(bool extendSelection = false)` | 1032 | summary>光标按页下移。</summary> |
| `void SelectAll()` | 1044 | summary>全选。</summary> |
| `void SelectLine()` | 1056 | summary>选择当前行。</summary> |
| `void SelectRange(TextRange range)` | 1068 | summary>选择指定范围。</summary> |
| `void ClearSelection()` | 1078 | summary>清除选择。</summary> |
| `string GetSelectedText()` | 1087 | summary>获取选中文本。</summary> |
| `string? Copy()` | 1091 | summary>复制选中文本到剪贴板 (返回文本, 由上层设置剪贴板)。</summary> |
| `string? Cut()` | 1098 | summary>剪切选中文本 (返回文本并删除)。</summary> |
| `void Paste(string text)` | 1107 | summary>粘贴文本。</summary> |
| `void EnsureCursorVisible()` | 1116 | summary>确保光标在可见区域内。</summary> |
| `void ScrollToLine(int line)` | 1145 | summary>滚动到指定行。</summary> |
| `void ScrollToCenter(int line)` | 1153 | summary>滚动使指定行居中。</summary> |
| `void ScrollVertical(double delta)` | 1161 | summary>垂直滚动。</summary> |
| `void ToggleBreakpoint(int line)` | 1184 | summary>切换断点。</summary> |
| `void SetBreakpoint(int line)` | 1203 | summary>设置断点。</summary> |
| `void RemoveBreakpoint(int line)` | 1214 | summary>移除断点。</summary> |
| `void ClearAllBreakpoints()` | 1224 | summary>清除所有断点。</summary> |
| `bool HasBreakpoint(int line)` | 1234 | summary>检查指定行是否有断点。</summary> |
| `void AddErrorMark(ErrorMark mark)` | 1239 | summary>添加错误标记。</summary> |
| `void SetErrorMarks(IEnumerable<ErrorMark> marks)` | 1250 | summary>设置错误标记列表 (替换全部)。</summary> |
| `IReadOnlyList<ErrorMark> GetErrorMarks(int line)` | 1265 | summary>获取指定行的错误标记。</summary> |
| `IReadOnlyList<ErrorMark> GetAllErrorMarks()` | 1271 | summary>获取所有错误标记。</summary> |
| `void ClearErrorMarks()` | 1275 | summary>清除所有错误标记。</summary> |
| `void UpdateFoldRanges()` | 1280 | summary>更新折叠范围。</summary> |
| `void ToggleFold(int line)` | 1292 | summary>切换折叠状态。</summary> |
| `bool IsLineFolded(int line)` | 1301 | summary>检查行是否在折叠区域内 (被隐藏)。</summary> |
| `void UnfoldAll()` | 1313 | summary>全部展开。</summary> |
| `void Search()` | 1318 | summary>执行搜索。</summary> |
| `void FindNext()` | 1372 | summary>查找下一个。</summary> |
| `void FindPrevious()` | 1380 | summary>查找上一个。</summary> |
| `void ReplaceCurrent()` | 1388 | summary>替换当前匹配。</summary> |
| `int ReplaceAll()` | 1402 | summary>替换全部。</summary> |
| `void FormatDocument(FormatterOptions? options = null)` | 1457 | summary>格式化当前文档。</summary> |
| `void InvalidateHighlighting()` | 1488 | summary>使高亮缓存失效。</summary> |
| `IReadOnlyList<VisibleLineInfo> GetVisibleLines()` | 1495 | summary>获取可见行的渲染信息。</summary> |

#### `YamaEngine.CodeEditing.CodeEditorViewModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorView.cs:1568`
- 继承/泛型尾缀：`: INotifyPropertyChanged, IDisposable`
- 公开/受保护成员：56
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary> / 代码编辑器 ViewModel。提供 MVVM 数据绑定支持, / 管理 opened documents、补全列表、签名提示、错误标记、断点标记等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextEditorControl Editor` | 1601 | summary>编辑器控件。</summary> |
| `ObservableCollection<CodeDocument> OpenedDocuments` | 1604 | summary>已打开的文档列表。</summary> |
| `CodeDocument? CurrentDocument` | 1607 | summary>当前活动文档。</summary> |
| `ObservableCollection<CompletionItem> ActiveCompletionList` | 1624 | summary>活动补全列表。</summary> |
| `SignatureHelp? ActiveSignatureHelp` | 1627 | summary>活动签名提示。</summary> |
| `QuickInfo? ActiveQuickInfo` | 1634 | summary>活动悬停提示。</summary> |
| `ObservableCollection<ErrorMark> ErrorMarks` | 1641 | summary>错误标记列表。</summary> |
| `ObservableCollection<int> BreakpointMarks` | 1644 | summary>断点标记列表 (1 基行号)。</summary> |
| `bool IsModified` | 1647 | summary>文档是否已修改。</summary> |
| `bool IsSearching` | 1654 | summary>是否处于搜索模式。</summary> |
| `bool IsReplacing` | 1661 | summary>是否处于替换模式。</summary> |
| `string StatusText` | 1668 | summary>状态栏文本。</summary> |
| `IntelliSenseProvider? IntelliSense` | 1675 | summary>IntelliSense 提供者。</summary> |
| `DebugSession? DebugSession` | 1685 | summary> |
| `DebugState DebugUiState` | 1700 | summary>调试会话当前状态（供 UI 绑定显示）。</summary> |
| `bool IsDebugPaused` | 1703 | summary>是否因断点 / 手动暂停处于 Paused。</summary> |
| `int BreakpointHitCount` | 1713 | summary>BreakpointHit 累计触发次数：UI 确实订阅了事件的可观测证据。</summary> |
| `string DebugHitFile` | 1714 |  |
| `int DebugHitLine` | 1715 |  |
| `IReadOnlyList<StackFrame> DebugCallStack` | 1716 |  |
| `IReadOnlyList<VariableInfo> DebugLocals` | 1717 |  |
| `IReadOnlyList<int> DebugBreakpointLines` | 1723 | summary> |
| `SearchOptions SearchOptions` | 1729 | summary>搜索选项 (转发到 Editor)。</summary> |
| `int SearchResultCount` | 1732 | summary>搜索结果数量。</summary> |
| `int CurrentSearchIndex` | 1735 | summary>当前搜索结果索引。</summary> |
| `ICommand SaveCommand` | 1740 | summary>保存命令。</summary> |
| `ICommand FormatCommand` | 1743 | summary>格式化命令。</summary> |
| `ICommand UndoCommand` | 1746 | summary>撤销命令。</summary> |
| `ICommand RedoCommand` | 1749 | summary>重做命令。</summary> |
| `ICommand SearchCommand` | 1752 | summary>搜索命令。</summary> |
| `ICommand FindNextCommand` | 1755 | summary>查找下一个命令。</summary> |
| `ICommand FindPreviousCommand` | 1758 | summary>查找上一个命令。</summary> |
| `ICommand ReplaceCurrentCommand` | 1761 | summary>替换当前命令。</summary> |
| `ICommand ReplaceAllCommand` | 1764 | summary>全部替换命令。</summary> |
| `ICommand CloseSearchCommand` | 1767 | summary>关闭搜索面板命令。</summary> |
| `ICommand ToggleBreakpointCommand` | 1770 | summary>切换断点命令。</summary> |
| `ICommand SelectAllCommand` | 1773 | summary>全选命令。</summary> |
| `CodeEditorViewModel()` | 1777 |  |
| `void OpenDocument(CodeDocument document)` | 1838 | summary>打开文档。</summary> |
| `void OpenFile(string filePath)` | 1848 | summary>从文件打开文档。</summary> |
| `void CloseDocument(CodeDocument document)` | 1856 | summary>关闭文档。</summary> |
| `bool Save()` | 1867 | summary>保存当前文档。</summary> |
| `void RequestCompletion()` | 1879 | summary>请求补全列表。</summary> |
| `void RequestSignatureHelp()` | 1896 | summary>请求签名提示。</summary> |
| `void RequestQuickInfo(TextPosition position)` | 1910 | summary>请求悬停提示。</summary> |
| `void CommitCompletion(CompletionItem item)` | 1923 | summary>提交补全项 (插入到文档)。</summary> |
| `void DismissCompletion()` | 1949 | summary>关闭补全列表。</summary> |
| `void DismissSignatureHelp()` | 1955 | summary>关闭签名提示。</summary> |
| `void RefreshDiagnostics()` | 1963 | summary>刷新错误标记 (从 IntelliSense 诊断)。</summary> |
| `void FormatDocument(FormatterOptions? options = null)` | 2008 | summary>格式化当前文档。</summary> |
| `void StartDebug(ScriptRuntimeManager runtime)` | 2018 | summary>开始调试。</summary> |
| `void StopDebug()` | 2028 | summary>停止调试。</summary> |
| `IReadOnlyList<StackFrame> GetCallStack()` | 2038 | summary>获取调用栈。</summary> |
| `IReadOnlyList<VariableInfo> GetLocalVariables()` | 2042 | summary>获取局部变量。</summary> |
| `event PropertyChangedEventHandler? PropertyChanged` | 2149 |  |
| `void Dispose()` | 2156 |  |

### 源文件 `YamaEngine/CodeEditing/CodeEditorViewModel.cs`

该文件 431 行；下列 3 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Linq`, `System.Runtime.CompilerServices`

#### `YamaEngine.CodeEditing.SearchStateData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorViewModel.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>搜索替换状态数据（搜索条件与结果集合；区别于 <see cref="SearchState"/> 状态枚举）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Query` | 36 |  |
| `string Replacement` | 37 |  |
| `bool IsRegex` | 38 |  |
| `bool MatchCase` | 39 |  |
| `bool MatchWholeWord` | 40 |  |
| `bool IsSearchActive` | 41 |  |
| `bool IsReplaceActive` | 42 |  |
| `int CurrentResultIndex` | 43 |  |
| `List<TextRange> Results` | 44 |  |

#### `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorViewModel.cs:51`
- 继承/泛型尾缀：`: INotifyPropertyChanged`
- 公开/受保护成员：37
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ObservableCollection<CodeDocument> OpenedDocuments` | 69 |  |
| `CodeDocument? CurrentDocument` | 71 |  |
| `string CurrentFileName` | 87 |  |
| `ObservableCollection<CompletionItem>? ActiveCompletionList` | 89 |  |
| `SignatureHelp? ActiveSignatureHelp` | 95 |  |
| `List<ErrorMark> ErrorMarks` | 101 |  |
| `List<int> BreakpointMarks` | 107 |  |
| `bool IsCompletionActive` | 113 |  |
| `bool IsSignatureHelpActive` | 119 |  |
| `bool IsReadOnly` | 125 |  |
| `string FontName` | 131 |  |
| `double FontSize` | 137 |  |
| `bool ShowLineNumbers` | 143 |  |
| `bool ShowWhitespace` | 149 |  |
| `bool WordWrap` | 155 |  |
| `SearchStateData Search` | 161 |  |
| `IntelliSenseProvider IntelliSense` | 162 |  |
| `event PropertyChangedEventHandler? PropertyChanged` | 164 |  |
| `void OpenDocument(string filePath)` | 171 |  |
| `void NewDocument(string? filePath = null)` | 183 |  |
| `bool CloseDocument(CodeDocument? doc)` | 190 |  |
| `void SaveCurrentDocument()` | 202 |  |
| `void SaveAllDocuments()` | 208 |  |
| `void RequestCompletion(int position)` | 215 |  |
| `void HideCompletion()` | 227 |  |
| `void RequestSignatureHelp(int position)` | 233 |  |
| `void HideSignatureHelp()` | 245 |  |
| `void RequestQuickInfo(int position)` | 251 |  |
| `event EventHandler<QuickInfo>? QuickInfoRequested` | 262 |  |
| `void RefreshDiagnostics()` | 266 |  |
| `void RefreshBreakpoints()` | 281 |  |
| `void SetBreakpointMarks(IEnumerable<int> lines)` | 292 |  |
| `void FormatDocument()` | 299 |  |
| `IReadOnlyList<FoldRange> GetFoldRanges()` | 306 |  |
| `void FindAll(string query)` | 314 |  |
| `void ReplaceCurrent(string replacement)` | 332 |  |
| `void ReplaceAll(string replacement)` | 340 |  |

#### `YamaEngine.CodeEditing.TextEditorControlDescription`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeEditorViewModel.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：40
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary> / WinUI 3 自定义文本编辑器控件蓝图。 / 以下为框架无关的属性/事件/接口定义, 供视图层实现时参考。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FontFamily` | 362 |  |
| `double FontSize` | 363 |  |
| `bool ShowLineNumbers` | 364 |  |
| `bool ShowWhitespace` | 365 |  |
| `bool WordWrap` | 366 |  |
| `bool IsReadOnly` | 367 |  |
| `CodeDocument? Document` | 370 |  |
| `CodeEditorViewModelAdvanced? ViewModel` | 371 |  |
| `List<(TextSegment Segment, System.Drawing.Color Color)> ColoredSegments` | 374 |  |
| `List<ErrorMark> ErrorMarks` | 375 |  |
| `List<int> BreakpointLineNumbers` | 376 |  |
| `TextPosition CursorPosition` | 379 |  |
| `TextRange? SelectionRange` | 380 |  |
| `double ScrollOffsetX` | 383 |  |
| `double ScrollOffsetY` | 384 |  |
| `double LineHeight` | 385 |  |
| `double CharWidth` | 386 |  |
| `event EventHandler<TextPosition>? CursorPositionChanged` | 389 |  |
| `event EventHandler<TextRange>? SelectionChanged` | 390 |  |
| `event EventHandler<string>? TextChanged` | 391 |  |
| `event EventHandler<int>? CaretPositionChanged; // 基于字符偏移` | 392 |  |
| `event EventHandler? BreakpointToggleRequested` | 393 |  |
| `event EventHandler? CompletionRequested` | 394 |  |
| `event EventHandler? SignatureHelpRequested` | 395 |  |
| `event EventHandler? QuickInfoRequested` | 396 |  |
| `event EventHandler? FindRequested` | 397 |  |
| `void DrawDescription()` | 400 |  |
| `void Undo()` | 417 |  |
| `void Redo()` | 418 |  |
| `void Cut()` | 419 |  |
| `void Copy()` | 420 |  |
| `void Paste()` | 421 |  |
| `void SelectAll()` | 422 |  |
| `void DeleteLine()` | 423 |  |
| `void ToggleBreakpointCurrentLine()` | 424 |  |
| `void RequestCompletion()` | 425 |  |
| `void RequestSignatureHelp()` | 426 |  |
| `void RequestQuickInfo()` | 427 |  |
| `void ShowFind()` | 428 |  |
| `void GoToDefinition()` | 429 |  |

### 源文件 `YamaEngine/CodeEditing/CodeFormatter.cs`

该文件 404 行；下列 5 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.CodeEditing.FoldKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/CodeFormatter.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.FoldRange`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeFormatter.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StartLine` | 31 |  |
| `int EndLine` | 32 |  |
| `FoldKind Kind` | 33 |  |
| `string DisplayText` | 34 |  |
| `override string ToString()` | 35 |  |

#### `YamaEngine.CodeEditing.CodeSyntaxRewriter`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/CodeEditing/CodeFormatter.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>模拟 Roslyn SyntaxRewriter 的接口骨架。实际格式化器继承并重写 Visit 方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual string VisitDocument(string source)` | 45 |  |
| `virtual string VisitUsingDirective(string line)` | 46 |  |
| `virtual string VisitBlock(string block, int depth)` | 47 |  |
| `virtual string VisitExpression(string expression)` | 48 |  |
| `virtual string VisitStatement(string statement, int depth)` | 49 |  |

#### `YamaEngine.CodeEditing.FormatterOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/CodeFormatter.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary>最小占位代码格式化选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool SortUsings` | 59 |  |
| `bool RemoveTrailingWhitespace` | 60 |  |
| `int IndentSize` | 61 |  |

#### `YamaEngine.CodeEditing.CSharpFormatter`

- 类别：`public static class`
- 声明位置：`YamaEngine/CodeEditing/CodeFormatter.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Format(string source)` | 67 | summary>格式化 C# 源代码。</summary> |
| `static string Format(string source, FormatterOptions? options)` | 80 | summary>格式化 C# 源代码（使用可选格式选项）。</summary> |
| `static string SortUsings(string source)` | 87 | summary>仅排序 using 指令。</summary> |
| `static IReadOnlyList<FoldRange> GetFoldRanges(string source)` | 129 | summary>获取折叠范围列表。</summary> |
| `override string VisitDocument(string source)` | 207 |  |

### 源文件 `YamaEngine/CodeEditing/IntelliSenseEngine.cs`

该文件 651 行；下列 9 个类型声明。
文件级 using（6）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.CodeEditing.CompletionIconType`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.CompletionItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DisplayText` | 41 |  |
| `string InsertText` | 42 |  |
| `string Description` | 43 |  |
| `CompletionIconType IconType` | 44 |  |
| `string SortText` | 45 |  |
| `string FilterText` | 46 |  |
| `override string ToString()` | 47 |  |

#### `YamaEngine.CodeEditing.SignatureParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 52 |  |
| `string Type` | 53 |  |
| `string Documentation` | 54 |  |

#### `YamaEngine.CodeEditing.SignatureInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DisplayString` | 59 |  |
| `string ReturnType` | 60 |  |
| `string Documentation` | 61 |  |
| `IReadOnlyList<SignatureParameter> Parameters` | 62 |  |

#### `YamaEngine.CodeEditing.SignatureHelp`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<SignatureInfo> Signatures` | 67 |  |
| `int ActiveSignature` | 68 |  |
| `int ActiveParameter` | 69 |  |
| `bool IsActive` | 70 |  |

#### `YamaEngine.CodeEditing.QuickInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Content` | 75 |  |
| `CompletionIconType Kind` | 76 |  |
| `TextRange Span` | 77 |  |
| `bool HasError` | 78 |  |
| `string ErrorMessage` | 79 |  |
| `bool IsValid` | 80 |  |

#### `YamaEngine.CodeEditing.DefinitionLocation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.CodeEditing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 85 |  |
| `int Line` | 86 |  |
| `int Column` | 87 |  |
| `string ContainingSymbol` | 88 |  |
| `bool IsExternal` | 89 |  |
| `bool IsValid` | 90 |  |

#### `YamaEngine.CodeEditing.CompletionTriggerKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.CodeEditing`

#### `YamaEngine.CodeEditing.IntelliSenseProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/IntelliSenseEngine.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary> / 智能感知提供器。默认实现基于字符串分析与字典匹配; / 可通过 <see cref="AttachCompilation"/> 接入 Roslyn Compilation 进行增强。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AttachCompilation(Compilation? compilation, SyntaxTree? tree)` | 113 | summary>接入真实 Roslyn Compilation (可选)。</summary> |
| `void DetachCompilation()` | 119 |  |
| `bool HasRoslynBackend` | 121 |  |
| `void Dispose()` | 124 | summary>释放资源（当前无原生资源，保留接口以支持 IDisposable 风格调用）。</summary> |
| `IReadOnlyList<CompletionItem> GetCompletionItems(CodeDocument document, int position)` | 254 |  |
| `SignatureHelp? GetSignatureHelp(CodeDocument document, int position)` | 467 |  |
| `QuickInfo? GetQuickInfo(CodeDocument document, int position)` | 523 |  |
| `DefinitionLocation? GoToDefinition(CodeDocument document, int position)` | 559 |  |
| `IReadOnlyList<(TextRange Span, string Message, CodeDiagnosticSeverity Severity)> GetDiagnostics(CodeDocument document)` | 606 |  |

### 源文件 `YamaEngine/CodeEditing/YamaDebugViewModel.cs`

该文件 158 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.ComponentModel`, `System.Runtime.CompilerServices`, `System.Text.Json`

#### `YamaEngine.CodeEditing.YamaDebugViewModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/CodeEditing/YamaDebugViewModel.cs:24`
- 继承/泛型尾缀：`: INotifyPropertyChanged, IDisposable`
- 公开/受保护成员：25
- 命名空间：`YamaEngine.CodeEditing`
- 源码注释摘要：summary> / 统一调试绑定源（第二十九轮）。纯 C# INotifyPropertyChanged， / 不引用任何 WinUI / XAML 类型，因此能在 dotnet CLI 的 CI 里真编译真测试。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event PropertyChangedEventHandler? PropertyChanged` | 44 |  |
| `YamaDebugViewModel(DebugSession? session = null)` | 46 |  |
| `void Attach(DebugSession? session)` | 48 |  |
| `void RefreshHost(YamaEngine.Editor.CodeOss.YamaHostSessionCoordinator host)` | 88 | summary>由宿主帧循环显式调用，不隐式订阅跨层事件。</summary> |
| `void ApplyCameraPose(string poseJson)` | 105 |  |
| `void ApplyInspectorNodeCount(int count)` | 111 |  |
| `string ToJson()` | 118 | summary>统一导出，便于契约/日志/未来 XAML 绑定层复用。</summary> |
| `void Dispose()` | 138 |  |
| `string DebugStateText` | 140 |  |
| `bool IsPaused` | 141 |  |
| `long BreakpointHitCount` | 142 |  |
| `int HitLine` | 143 |  |
| `string HitFunction` | 144 |  |
| `int CallStackCount` | 145 |  |
| `int LocalsCount` | 146 |  |
| `string HostPhase` | 147 |  |
| `string HostTransportKind` | 148 |  |
| `bool HostRealProcessLaunched` | 149 |  |
| `long HostHandledDap` | 150 |  |
| `long HostHandledInspector` | 151 |  |
| `long HostHandledCamera` | 152 |  |
| `string CameraPoseJson` | 153 |  |
| `int InspectorNodeCount` | 154 |  |
| `long RefreshCount` | 155 |  |
| `bool XamlBindingApplied` | 156 |  |

