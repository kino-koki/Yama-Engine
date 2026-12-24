# 类型索引 · `YamaEngine.CodeEditing`

> 命名空间 YamaEngine.CodeEditing 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 62 |
| 公开/受保护成员 | 519 |
| 涉及源文件 | 9 |

---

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
| `ColoredSegment` | `class` | 3 | `YamaEngine/EngineCompatTypes.cs` | 166 |
