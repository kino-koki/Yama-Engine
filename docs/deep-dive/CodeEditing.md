# 深度说明 · CodeEditing

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 74 |
| 公开/受保护成员 | 557 |
| 源码行数 | 5589 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 17 |
| 平均成员/类型 | 7.53 |

---

## 结构画像

本组共 74 个类型声明，类型形态分布：`class` 56、`enum` 13、`record` 5。
公开/受保护成员 557 个，平均每个类型 7.53 个。
命名空间分布：`YamaEngine.CodeEditing` 61、`YamaGame` 13。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/CodeEditing/CodeEditorView.cs` | 2164 | 15 | 206 |
| `YamaEngine/CodeEditing/CodeEditorCore.cs` | 675 | 13 | 60 |
| `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 651 | 9 | 39 |
| `YamaEngine/CodeEditing/CodeDebugger.cs` | 558 | 10 | 70 |
| `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 548 | 18 | 53 |
| `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | 3 | 86 |
| `YamaEngine/CodeEditing/CodeFormatter.cs` | 404 | 5 | 18 |
| `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 158 | 1 | 25 |

## 行数最高的十个文件

- `YamaEngine/CodeEditing/CodeEditorView.cs` — 2164 行
- `YamaEngine/CodeEditing/CodeEditorCore.cs` — 675 行
- `YamaEngine/CodeEditing/IntelliSenseEngine.cs` — 651 行
- `YamaEngine/CodeEditing/CodeDebugger.cs` — 558 行
- `YamaEngine/CodeEditing/CodeEditingSystem.cs` — 548 行
- `YamaEngine/CodeEditing/CodeEditorViewModel.cs` — 431 行
- `YamaEngine/CodeEditing/CodeFormatter.cs` — 404 行
- `YamaEngine/CodeEditing/YamaDebugViewModel.cs` — 158 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Text` | 60 |
| `System.Collections.Generic` | 56 |
| `System.Linq` | 55 |
| `System.Drawing` | 28 |
| `YamaEngine.Scripting` | 25 |
| `System.Text.Json` | 19 |
| `System.ComponentModel` | 19 |
| `System.Runtime.CompilerServices` | 19 |
| `System.Collections.ObjectModel` | 18 |
| `System.Collections` | 15 |
| `System.Text.RegularExpressions` | 15 |
| `System.Windows.Input` | 15 |
| `System.IO` | 13 |
| `System.Globalization` | 10 |
| `System.Reflection` | 10 |
| `Microsoft.CodeAnalysis` | 9 |
| `Microsoft.CodeAnalysis.CSharp` | 9 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/CodeEditing.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `Breakpoint` | `class` | 9 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 37 |
| `DebugState` | `enum` | 0 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 50 |
| `DebugBreakMode` | `enum` | 0 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 51 |
| `VariableInfo` | `class` | 6 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 57 |
| `StackFrame` | `class` | 5 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 67 |
| `WatchExpression` | `class` | 5 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 80 |
| `WatchWindow` | `class` | 5 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 89 |
| `ImmediateWindow` | `class` | 3 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 108 |
| `DebugSession` | `class` | 31 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 148 |
| `DebugEvaluator` | `class` | 6 | `YamaEngine/CodeEditing/CodeDebugger.cs` | 432 |
| `CodeEditorBoundary` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 6 |
| `ScriptTemplate` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 12 |
| `CodeWorkspaceOptions` | `class` | 4 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 19 |
| `CodeWorkspaceResult` | `class` | 7 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 27 |
| `CodeWorkspaceGenerator` | `class` | 1 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 38 |
| `YamaScript` | `class` | 3 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 104 |
| `InEngineCodeEditor` | `class` | 11 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 175 |
| `CodeDiagnosticSeverity` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 258 |
| `CodeDiagnostic` | `record` | 0 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 265 |
| `CodeDiagnostics` | `class` | 1 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 267 |
| `CodeEditorKind` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 295 |
| `CodeCorePolicy` | `class` | 2 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 303 |
| `ExternalCodeEditorDescriptor` | `class` | 4 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 309 |
| `ExternalCodeEditorOpenPlan` | `class` | 5 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 317 |
| `ExternalCodeEditorCatalog` | `class` | 3 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 326 |
| `CompileResult` | `class` | 5 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 385 |
| `CompileMessage` | `class` | 6 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 395 |
| `CompileFeedbackAnalyzer` | `class` | 1 | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 406 |
| `TokenType` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 27 |
| `struct` | `record` | 0 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 34 |
| `struct` | `record` | 0 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 37 |
| `CodeLanguage` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 40 |
| `struct` | `record` | 6 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 43 |
| `struct` | `record` | 3 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 58 |
| `CodeDocument` | `class` | 0 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 70 |
| `Snapshot` | `class` | 32 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 72 |
| `SyntaxTokenizer` | `class` | 6 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 315 |
| `CSharpTokenizer` | `class` | 3 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 537 |
| `HlslTokenizer` | `class` | 3 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 569 |
| `PlainTokenizer` | `class` | 3 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 600 |
| `SyntaxHighlighter` | `class` | 4 | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 623 |
| `SearchState` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 47 |
| `ErrorSeverity` | `enum` | 0 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 64 |
| `ErrorMark` | `class` | 9 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 77 |
| `EditorFontSettings` | `class` | 5 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 150 |
| `EditorSettings` | `class` | 14 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 186 |
| `ViewportInfo` | `class` | 11 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 286 |
| `VisibleLineInfo` | `class` | 9 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 356 |
| `SearchOptions` | `class` | 7 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 391 |
| `SearchResult` | `class` | 6 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 442 |
| `BreakpointToggleEventArgs` | `class` | 2 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 460 |
| `CursorMovedEventArgs` | `class` | 2 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 467 |
| `TextChangedEventArgs` | `class` | 3 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 474 |
| `RelayCommand` | `class` | 6 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 486 |
| `TextEditorControl` | `class` | 76 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 518 |
| `CodeEditorViewModel` | `class` | 56 | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1568 |
| `SearchStateData` | `class` | 9 | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 34 |
| `CodeEditorViewModelAdvanced` | `class` | 37 | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 51 |
| `TextEditorControlDescription` | `class` | 40 | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 359 |
| `FoldKind` | `enum` | 0 | `YamaEngine/CodeEditing/CodeFormatter.cs` | 27 |
| `FoldRange` | `class` | 5 | `YamaEngine/CodeEditing/CodeFormatter.cs` | 29 |
| `CodeSyntaxRewriter` | `class` | 5 | `YamaEngine/CodeEditing/CodeFormatter.cs` | 43 |
| `FormatterOptions` | `class` | 3 | `YamaEngine/CodeEditing/CodeFormatter.cs` | 57 |
| `CSharpFormatter` | `class` | 5 | `YamaEngine/CodeEditing/CodeFormatter.cs` | 64 |
| `CompletionIconType` | `enum` | 0 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 33 |
| `CompletionItem` | `class` | 7 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 39 |
| `SignatureParameter` | `class` | 3 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 50 |
| `SignatureInfo` | `class` | 4 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 57 |
| `SignatureHelp` | `class` | 4 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 65 |
| `QuickInfo` | `class` | 6 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 73 |
| `DefinitionLocation` | `class` | 6 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 83 |
| `CompletionTriggerKind` | `enum` | 0 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 93 |
| `IntelliSenseProvider` | `class` | 9 | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 106 |
| `YamaDebugViewModel` | `class` | 25 | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 24 |
