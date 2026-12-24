# 签名倒排索引 · `YamaEngine.CodeEditing`

> 519 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 519 |
| 不同成员名 | 393 |
| 涉及类型 | 47 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActiveCompletionList` | `CodeEditorViewModel` | `ObservableCollection<CompletionItem> ActiveCompletionList` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1624 |
| `ActiveCompletionList` | `CodeEditorViewModelAdvanced` | `ObservableCollection<CompletionItem>? ActiveCompletionList` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 89 |
| `ActiveParameter` | `SignatureHelp` | `int ActiveParameter` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 69 |
| `ActiveQuickInfo` | `CodeEditorViewModel` | `QuickInfo? ActiveQuickInfo` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1634 |
| `ActiveSignature` | `SignatureHelp` | `int ActiveSignature` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 68 |
| `ActiveSignatureHelp` | `CodeEditorViewModel` | `SignatureHelp? ActiveSignatureHelp` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1627 |
| `ActiveSignatureHelp` | `CodeEditorViewModelAdvanced` | `SignatureHelp? ActiveSignatureHelp` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 95 |
| `Add` | `WatchWindow` | `void Add(string expression)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 93 |
| `AddErrorMark` | `TextEditorControl` | `void AddErrorMark(ErrorMark mark)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1239 |
| `ApplyCameraPose` | `YamaDebugViewModel` | `void ApplyCameraPose(string poseJson)` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 105 |
| `ApplyEdit` | `Snapshot` | `void ApplyEdit(int startOffset, int endOffset, string newText)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 287 |
| `ApplyInspectorNodeCount` | `YamaDebugViewModel` | `void ApplyInspectorNodeCount(int count)` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 111 |
| `Attach` | `DebugSession` | `void Attach()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 168 |
| `Attach` | `YamaDebugViewModel` | `void Attach(DebugSession? session)` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 48 |
| `AttachCompilation` | `IntelliSenseProvider` | `void AttachCompilation(Compilation? compilation, SyntaxTree? tree)` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 113 |
| `AutoBraceCompletion` | `EditorSettings` | `bool AutoBraceCompletion` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 259 |
| `AutoIndent` | `EditorSettings` | `bool AutoIndent` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 253 |
| `Backspace` | `TextEditorControl` | `void Backspace()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 706 |
| `BreakMode` | `DebugSession` | `DebugBreakMode BreakMode` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 158 |
| `BreakpointHit` | `DebugSession` | `event EventHandler? BreakpointHit` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 165 |
| `BreakpointHitCount` | `CodeEditorViewModel` | `int BreakpointHitCount` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1713 |
| `BreakpointHitCount` | `YamaDebugViewModel` | `long BreakpointHitCount` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 142 |
| `BreakpointLineNumbers` | `TextEditorControlDescription` | `List<int> BreakpointLineNumbers` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 376 |
| `BreakpointLines` | `TextEditorControl` | `IReadOnlyCollection<int> BreakpointLines` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 590 |
| `BreakpointMarks` | `CodeEditorViewModel` | `ObservableCollection<int> BreakpointMarks` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1644 |
| `BreakpointMarks` | `CodeEditorViewModelAdvanced` | `List<int> BreakpointMarks` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 107 |
| `BreakpointToggleRequested` | `TextEditorControlDescription` | `event EventHandler? BreakpointToggleRequested` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 393 |
| `BreakpointToggled` | `TextEditorControl` | `event EventHandler<BreakpointToggleEventArgs>? BreakpointToggled` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 623 |
| `Breakpoints` | `DebugSession` | `IReadOnlyList<Breakpoint> Breakpoints` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 163 |
| `CallStackCount` | `YamaDebugViewModel` | `int CallStackCount` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 145 |
| `CameraPoseJson` | `YamaDebugViewModel` | `string CameraPoseJson` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 153 |
| `CanExecute` | `RelayCommand` | `bool CanExecute(object? parameter)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 503 |
| `CanExecuteChanged` | `RelayCommand` | `event EventHandler? CanExecuteChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 506 |
| `CanRedo` | `TextEditorControl` | `bool CanRedo` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 608 |
| `CanUndo` | `TextEditorControl` | `bool CanUndo` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 605 |
| `ChangedRange` | `TextChangedEventArgs` | `TextRange ChangedRange` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 476 |
| `CharWidth` | `EditorFontSettings` | `double CharWidth` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 178 |
| `CharWidth` | `TextEditorControlDescription` | `double CharWidth` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 386 |
| `Children` | `VariableInfo` | `List<VariableInfo> Children` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 63 |
| `ClassifyIdentifier` | `SyntaxTokenizer` | `TokenType ClassifyIdentifier(string word, string src, int next)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 470 |
| `Clear` | `WatchWindow` | `void Clear()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 95 |
| `ClearAllBreakpoints` | `TextEditorControl` | `void ClearAllBreakpoints()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1224 |
| `ClearBreakpoints` | `DebugSession` | `void ClearBreakpoints()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 202 |
| `ClearErrorMarks` | `TextEditorControl` | `void ClearErrorMarks()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1275 |
| `ClearHistory` | `ImmediateWindow` | `void ClearHistory()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 128 |
| `ClearSelection` | `TextEditorControl` | `void ClearSelection()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1078 |
| `Clone` | `Snapshot` | `CodeDocument Clone()` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 307 |
| `CloseDocument` | `CodeEditorViewModel` | `void CloseDocument(CodeDocument document)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1856 |
| `CloseDocument` | `CodeEditorViewModelAdvanced` | `bool CloseDocument(CodeDocument? doc)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 190 |
| `CloseSearchCommand` | `CodeEditorViewModel` | `ICommand CloseSearchCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1767 |
| `CodeDocument` | `Snapshot` | `CodeDocument(string filePath, string text)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 97 |
| `CodeEditorViewModel` | `CodeEditorViewModel` | `CodeEditorViewModel()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1777 |
| `Color` | `ColoredSegment` | `Color Color` | `YamaEngine/EngineCompatTypes.cs` | 169 |
| `ColoredSegment` | `ColoredSegment` | `ColoredSegment(TextSegment segment, Color color)` | `YamaEngine/EngineCompatTypes.cs` | 171 |
| `ColoredSegments` | `TextEditorControlDescription` | `List<(TextSegment Segment, System.Drawing.Color Color)> ColoredSegments` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 374 |
| `Column` | `DefinitionLocation` | `int Column` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 87 |
| `Column` | `SearchResult` | `int Column` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 445 |
| `CommitCompletion` | `CodeEditorViewModel` | `void CommitCompletion(CompletionItem item)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1923 |
| `CompareTo` | `struct` | `int CompareTo(TextPosition other)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 46 |
| `CompletionRequested` | `TextEditorControlDescription` | `event EventHandler? CompletionRequested` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 394 |
| `ComputeLineStarts` | `SyntaxHighlighter` | `static List<int> ComputeLineStarts(string text)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 659 |
| `Condition` | `Breakpoint` | `string Condition` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 41 |
| `ContainingSymbol` | `DefinitionLocation` | `string ContainingSymbol` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 88 |
| `Content` | `QuickInfo` | `string Content` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 75 |
| `Continue` | `DebugSession` | `void Continue()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 205 |
| `Copy` | `TextEditorControl` | `string? Copy()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1091 |
| `Copy` | `TextEditorControlDescription` | `void Copy()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 420 |
| `Create` | `SyntaxTokenizer` | `static SyntaxTokenizer Create(CodeLanguage lang)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 321 |
| `CurrentDocument` | `CodeEditorViewModel` | `CodeDocument? CurrentDocument` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1607 |
| `CurrentDocument` | `CodeEditorViewModelAdvanced` | `CodeDocument? CurrentDocument` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 71 |
| `CurrentFileName` | `CodeEditorViewModelAdvanced` | `string CurrentFileName` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 87 |
| `CurrentHitCount` | `Breakpoint` | `int CurrentHitCount` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 43 |
| `CurrentInstance` | `DebugSession` | `ScriptInstance? CurrentInstance` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 159 |
| `CurrentLine` | `DebugSession` | `int CurrentLine` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 160 |
| `CurrentResultIndex` | `SearchStateData` | `int CurrentResultIndex` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 43 |
| `CurrentSearchIndex` | `CodeEditorViewModel` | `int CurrentSearchIndex` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1735 |
| `CurrentSearchIndex` | `TextEditorControl` | `int CurrentSearchIndex` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 583 |
| `Cursor` | `Snapshot` | `TextPosition Cursor` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 75 |
| `Cursor` | `Snapshot` | `TextPosition Cursor` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 88 |
| `Cursor` | `TextEditorControl` | `TextPosition Cursor` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 596 |
| `CursorMoved` | `TextEditorControl` | `event EventHandler<CursorMovedEventArgs>? CursorMoved` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 617 |
| `CursorPosition` | `TextEditorControlDescription` | `TextPosition CursorPosition` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 379 |
| `CursorPositionChanged` | `TextEditorControlDescription` | `event EventHandler<TextPosition>? CursorPositionChanged` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 389 |
| `Cut` | `TextEditorControl` | `string? Cut()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1098 |
| `Cut` | `TextEditorControlDescription` | `void Cut()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 419 |
| `DebugBreakpointLines` | `CodeEditorViewModel` | `IReadOnlyList<int> DebugBreakpointLines` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1723 |
| `DebugCallStack` | `CodeEditorViewModel` | `IReadOnlyList<StackFrame> DebugCallStack` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1716 |
| `DebugHitFile` | `CodeEditorViewModel` | `string DebugHitFile` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1714 |
| `DebugHitLine` | `CodeEditorViewModel` | `int DebugHitLine` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1715 |
| `DebugLocals` | `CodeEditorViewModel` | `IReadOnlyList<VariableInfo> DebugLocals` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1717 |
| `DebugSession` | `CodeEditorViewModel` | `DebugSession? DebugSession` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1685 |
| `DebugStateText` | `YamaDebugViewModel` | `string DebugStateText` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 140 |
| `DebugTick` | `DebugSession` | `void DebugTick(ScriptRuntimeManager runtime, float deltaTime)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 320 |
| `DebugUiState` | `CodeEditorViewModel` | `DebugState DebugUiState` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1700 |
| `Delete` | `TextEditorControl` | `void Delete()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 748 |
| `DeleteLine` | `TextEditorControlDescription` | `void DeleteLine()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 423 |
| `DeleteText` | `Snapshot` | `void DeleteText(TextRange range)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 118 |
| `Description` | `CompletionItem` | `string Description` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 43 |
| `Detach` | `DebugSession` | `void Detach()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 177 |
| `DetachCompilation` | `IntelliSenseProvider` | `void DetachCompilation()` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 119 |
| `DismissCompletion` | `CodeEditorViewModel` | `void DismissCompletion()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1949 |
| `DismissSignatureHelp` | `CodeEditorViewModel` | `void DismissSignatureHelp()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1955 |
| `DisplayString` | `SignatureInfo` | `string DisplayString` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 59 |
| `DisplayText` | `CompletionItem` | `string DisplayText` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 41 |
| `DisplayText` | `FoldRange` | `string DisplayText` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 34 |
| `Dispose` | `CodeEditorViewModel` | `void Dispose()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2156 |
| `Dispose` | `IntelliSenseProvider` | `void Dispose()` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 124 |
| `Dispose` | `YamaDebugViewModel` | `void Dispose()` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 138 |
| `Document` | `TextEditorControl` | `CodeDocument? Document` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 538 |
| `Document` | `TextEditorControlDescription` | `CodeDocument? Document` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 370 |
| `Documentation` | `SignatureInfo` | `string Documentation` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 61 |
| `Documentation` | `SignatureParameter` | `string Documentation` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 54 |
| `DrawDescription` | `TextEditorControlDescription` | `void DrawDescription()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 400 |
| `Editor` | `CodeEditorViewModel` | `TextEditorControl Editor` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1601 |
| `EditorBoundary` | `CodeWorkspaceResult` | `CodeEditorBoundary EditorBoundary` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 35 |
| `Empty` | `struct` | `static TextRange Empty(TextPosition p)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 60 |
| `Enabled` | `Breakpoint` | `bool Enabled` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 44 |
| `Enabled` | `BreakpointToggleEventArgs` | `bool Enabled` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 463 |
| `EndColumn` | `ErrorMark` | `int EndColumn` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 114 |
| `EndLine` | `FoldRange` | `int EndLine` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 32 |
| `EngineAssemblyName` | `CodeWorkspaceOptions` | `string EngineAssemblyName` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 23 |
| `EnsureCursorVisible` | `TextEditorControl` | `void EnsureCursorVisible()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1116 |
| `ErrorMark` | `ErrorMark` | `ErrorMark()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 120 |
| `ErrorMark` | `ErrorMark` | `ErrorMark(int line, string message, ErrorSeverity severity)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 122 |
| `ErrorMark` | `ErrorMark` | `ErrorMark(int line, string message, ErrorSeverity severity, int startColumn, int endColumn)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 131 |
| `ErrorMarks` | `CodeEditorViewModel` | `ObservableCollection<ErrorMark> ErrorMarks` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1641 |
| `ErrorMarks` | `CodeEditorViewModelAdvanced` | `List<ErrorMark> ErrorMarks` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 101 |
| `ErrorMarks` | `TextEditorControlDescription` | `List<ErrorMark> ErrorMarks` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 375 |
| `ErrorMessage` | `QuickInfo` | `string ErrorMessage` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 79 |
| `Errors` | `VisibleLineInfo` | `IReadOnlyList<ErrorMark> Errors` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 374 |
| `EvaluateAll` | `WatchWindow` | `void EvaluateAll(object? instance)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 96 |
| `EvaluateCondition` | `DebugEvaluator` | `static bool EvaluateCondition(object? instance, string condition, out bool result, out string error)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 511 |
| `EvaluateCondition` | `DebugSession` | `bool EvaluateCondition(object? instance, string condition, out bool result, out string error)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 383 |
| `EvaluateExpression` | `DebugSession` | `VariableInfo? EvaluateExpression(string expression)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 412 |
| `Execute` | `ImmediateWindow` | `string Execute(string input, object? instance)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 112 |
| `Execute` | `RelayCommand` | `void Execute(object? parameter)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 504 |
| `Expression` | `WatchExpression` | `string Expression` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 82 |
| `File` | `Breakpoint` | `string File` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 39 |
| `File` | `StackFrame` | `string File` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 70 |
| `FilePath` | `DefinitionLocation` | `string FilePath` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 85 |
| `FilePath` | `Snapshot` | `string FilePath` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 86 |
| `FilterText` | `CompletionItem` | `string FilterText` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 46 |
| `FindAll` | `CodeEditorViewModelAdvanced` | `void FindAll(string query)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 314 |
| `FindNext` | `TextEditorControl` | `void FindNext()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1372 |
| `FindNextCommand` | `CodeEditorViewModel` | `ICommand FindNextCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1755 |
| `FindPrevious` | `TextEditorControl` | `void FindPrevious()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1380 |
| `FindPreviousCommand` | `CodeEditorViewModel` | `ICommand FindPreviousCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1758 |
| `FindRequested` | `TextEditorControlDescription` | `event EventHandler? FindRequested` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 397 |
| `FirstVisibleLine` | `ViewportInfo` | `int FirstVisibleLine` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 296 |
| `FoldRanges` | `TextEditorControl` | `IReadOnlyList<FoldRange> FoldRanges` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 593 |
| `Font` | `EditorSettings` | `EditorFontSettings Font` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 201 |
| `FontFamily` | `EditorFontSettings` | `string FontFamily` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 157 |
| `FontFamily` | `TextEditorControlDescription` | `string FontFamily` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 362 |
| `FontName` | `CodeEditorViewModelAdvanced` | `string FontName` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 131 |
| `FontSize` | `CodeEditorViewModelAdvanced` | `double FontSize` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 137 |
| `FontSize` | `EditorFontSettings` | `double FontSize` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 164 |
| `FontSize` | `TextEditorControlDescription` | `double FontSize` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 363 |
| `Format` | `CSharpFormatter` | `static string Format(string source)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 67 |
| `Format` | `CSharpFormatter` | `static string Format(string source, FormatterOptions? options)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 80 |
| `Format` | `DebugEvaluator` | `static string Format(object? val)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 491 |
| `FormatCommand` | `CodeEditorViewModel` | `ICommand FormatCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1743 |
| `FormatDocument` | `CodeEditorViewModel` | `void FormatDocument(FormatterOptions? options = null)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2008 |
| `FormatDocument` | `CodeEditorViewModelAdvanced` | `void FormatDocument()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 299 |
| `FormatDocument` | `TextEditorControl` | `void FormatDocument(FormatterOptions? options = null)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1457 |
| `Function` | `StackFrame` | `string Function` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 69 |
| `Generate` | `CodeWorkspaceGenerator` | `static CodeWorkspaceResult Generate(CodeWorkspaceOptions options)` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 40 |
| `GenerateVsCodeCompatibility` | `CodeWorkspaceOptions` | `bool GenerateVsCodeCompatibility` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 24 |
| `GetAllErrorMarks` | `TextEditorControl` | `IReadOnlyList<ErrorMark> GetAllErrorMarks()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1271 |
| `GetBraceDepth` | `Snapshot` | `int GetBraceDepth(int line)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 278 |
| `GetBreakpoints` | `DebugSession` | `IReadOnlyList<Breakpoint> GetBreakpoints(string file)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 203 |
| `GetCallStack` | `CodeEditorViewModel` | `IReadOnlyList<StackFrame> GetCallStack()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2038 |
| `GetCallStack` | `DebugSession` | `IReadOnlyList<StackFrame> GetCallStack()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 386 |
| `GetColor` | `SyntaxHighlighter` | `static Color GetColor(TokenType type)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 673 |
| `GetCompletionItems` | `IntelliSenseProvider` | `IReadOnlyList<CompletionItem> GetCompletionItems(CodeDocument document, int position)` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 254 |
| `GetDiagnostics` | `IntelliSenseProvider` | `IReadOnlyList<(TextRange Span, string Message, CodeDiagnosticSeverity Severity)> GetDiagnostics(CodeDocument document)` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 606 |
| `GetErrorMarks` | `TextEditorControl` | `IReadOnlyList<ErrorMark> GetErrorMarks(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1265 |
| `GetFoldRanges` | `CSharpFormatter` | `static IReadOnlyList<FoldRange> GetFoldRanges(string source)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 129 |
| `GetFoldRanges` | `CodeEditorViewModelAdvanced` | `IReadOnlyList<FoldRange> GetFoldRanges()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 306 |
| `GetIndentString` | `EditorSettings` | `string GetIndentString()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 273 |
| `GetLineIndent` | `Snapshot` | `string GetLineIndent(int line)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 298 |
| `GetLineText` | `Snapshot` | `string GetLineText(int line)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 276 |
| `GetLocalVariables` | `CodeEditorViewModel` | `IReadOnlyList<VariableInfo> GetLocalVariables()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2042 |
| `GetLocalVariables` | `DebugSession` | `List<VariableInfo> GetLocalVariables()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 405 |
| `GetQuickInfo` | `IntelliSenseProvider` | `QuickInfo? GetQuickInfo(CodeDocument document, int position)` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 523 |
| `GetSelectedText` | `TextEditorControl` | `string GetSelectedText()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1087 |
| `GetSignatureHelp` | `IntelliSenseProvider` | `SignatureHelp? GetSignatureHelp(CodeDocument document, int position)` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 467 |
| `GetText` | `Snapshot` | `string GetText(TextRange range)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 267 |
| `GetValue` | `DebugEvaluator` | `static object? GetValue(object? obj, string path)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 436 |
| `GetVariables` | `DebugEvaluator` | `static List<VariableInfo> GetVariables(object obj)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 471 |
| `GetVisibleLines` | `TextEditorControl` | `IReadOnlyList<VisibleLineInfo> GetVisibleLines()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1495 |
| `GoToDefinition` | `IntelliSenseProvider` | `DefinitionLocation? GoToDefinition(CodeDocument document, int position)` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 559 |
| `GoToDefinition` | `TextEditorControlDescription` | `void GoToDefinition()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 429 |
| `HasBreakpoint` | `TextEditorControl` | `bool HasBreakpoint(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1234 |
| `HasBreakpoint` | `VisibleLineInfo` | `bool HasBreakpoint` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 368 |
| `HasChildren` | `DebugEvaluator` | `static bool HasChildren(object? val)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 503 |
| `HasChildren` | `VariableInfo` | `bool HasChildren` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 62 |
| `HasError` | `QuickInfo` | `bool HasError` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 78 |
| `HasError` | `VisibleLineInfo` | `bool HasError` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 371 |
| `HasRoslynBackend` | `IntelliSenseProvider` | `bool HasRoslynBackend` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 121 |
| `HasSelection` | `TextEditorControl` | `bool HasSelection` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 602 |
| `HideCompletion` | `CodeEditorViewModelAdvanced` | `void HideCompletion()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 227 |
| `HideSignatureHelp` | `CodeEditorViewModelAdvanced` | `void HideSignatureHelp()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 245 |
| `Highlight` | `SyntaxHighlighter` | `static List<(TextSegment Segment, Color Color)> Highlight(string text, CodeLanguage language)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 641 |
| `HighlightCurrentLine` | `EditorSettings` | `bool HighlightCurrentLine` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 247 |
| `History` | `ImmediateWindow` | `IReadOnlyList<string> History` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 111 |
| `HitCountTarget` | `Breakpoint` | `int HitCountTarget` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 42 |
| `HitFunction` | `YamaDebugViewModel` | `string HitFunction` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 144 |
| `HitLine` | `YamaDebugViewModel` | `int HitLine` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 143 |
| `HorizontalScrollRatio` | `ViewportInfo` | `double HorizontalScrollRatio` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 343 |
| `HostHandledCamera` | `YamaDebugViewModel` | `long HostHandledCamera` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 152 |
| `HostHandledDap` | `YamaDebugViewModel` | `long HostHandledDap` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 150 |
| `HostHandledInspector` | `YamaDebugViewModel` | `long HostHandledInspector` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 151 |
| `HostPhase` | `YamaDebugViewModel` | `string HostPhase` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 147 |
| `HostRealProcessLaunched` | `YamaDebugViewModel` | `bool HostRealProcessLaunched` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 149 |
| `HostTransportKind` | `YamaDebugViewModel` | `string HostTransportKind` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 148 |
| `IconType` | `CompletionItem` | `CompletionIconType IconType` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 44 |
| `Immediate` | `DebugSession` | `ImmediateWindow Immediate` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 162 |
| `Indent` | `VisibleLineInfo` | `string Indent` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 383 |
| `IndentSize` | `FormatterOptions` | `int IndentSize` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 61 |
| `InsertNewLine` | `TextEditorControl` | `void InsertNewLine()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 788 |
| `InsertSpaces` | `EditorSettings` | `bool InsertSpaces` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 211 |
| `InsertTab` | `TextEditorControl` | `void InsertTab()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 828 |
| `InsertText` | `CompletionItem` | `string InsertText` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 42 |
| `InsertText` | `Snapshot` | `void InsertText(TextPosition pos, string text)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 110 |
| `InspectorNodeCount` | `YamaDebugViewModel` | `int InspectorNodeCount` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 154 |
| `IntelliSense` | `CodeEditorViewModel` | `IntelliSenseProvider? IntelliSense` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1675 |
| `IntelliSense` | `CodeEditorViewModelAdvanced` | `IntelliSenseProvider IntelliSense` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 162 |
| `InvalidateHighlighting` | `TextEditorControl` | `void InvalidateHighlighting()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1488 |
| `IsActive` | `SignatureHelp` | `bool IsActive` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 70 |
| `IsCompletionActive` | `CodeEditorViewModelAdvanced` | `bool IsCompletionActive` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 113 |
| `IsConditional` | `Breakpoint` | `bool IsConditional` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 45 |
| `IsCurrentLine` | `VisibleLineInfo` | `bool IsCurrentLine` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 377 |
| `IsDebugPaused` | `CodeEditorViewModel` | `bool IsDebugPaused` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1703 |
| `IsEmpty` | `struct` | `bool IsEmpty` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 61 |
| `IsExternal` | `DefinitionLocation` | `bool IsExternal` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 89 |
| `IsFolded` | `VisibleLineInfo` | `bool IsFolded` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 380 |
| `IsKeyword` | `CSharpTokenizer` | `override bool IsKeyword(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 560 |
| `IsKeyword` | `HlslTokenizer` | `override bool IsKeyword(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 591 |
| `IsKeyword` | `PlainTokenizer` | `override bool IsKeyword(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 602 |
| `IsKeyword` | `SyntaxTokenizer` | `abstract bool IsKeyword(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 318 |
| `IsKnownType` | `CSharpTokenizer` | `override bool IsKnownType(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 561 |
| `IsKnownType` | `HlslTokenizer` | `override bool IsKnownType(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 592 |
| `IsKnownType` | `PlainTokenizer` | `override bool IsKnownType(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 603 |
| `IsKnownType` | `SyntaxTokenizer` | `abstract bool IsKnownType(string word)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 319 |
| `IsLineFolded` | `TextEditorControl` | `bool IsLineFolded(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1301 |
| `IsModified` | `CodeEditorViewModel` | `bool IsModified` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1647 |
| `IsPaused` | `YamaDebugViewModel` | `bool IsPaused` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 141 |
| `IsReadOnly` | `CodeEditorViewModelAdvanced` | `bool IsReadOnly` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 125 |
| `IsReadOnly` | `TextEditorControlDescription` | `bool IsReadOnly` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 367 |
| `IsRegex` | `SearchStateData` | `bool IsRegex` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 38 |
| `IsReplaceActive` | `SearchStateData` | `bool IsReplaceActive` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 42 |
| `IsReplacing` | `CodeEditorViewModel` | `bool IsReplacing` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1661 |
| `IsSearchActive` | `SearchStateData` | `bool IsSearchActive` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 41 |
| `IsSearching` | `CodeEditorViewModel` | `bool IsSearching` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1654 |
| `IsSignatureHelpActive` | `CodeEditorViewModelAdvanced` | `bool IsSignatureHelpActive` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 119 |
| `IsValid` | `DefinitionLocation` | `bool IsValid` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 90 |
| `IsValid` | `QuickInfo` | `bool IsValid` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 80 |
| `IsValid` | `WatchExpression` | `bool IsValid` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 85 |
| `Kind` | `FoldRange` | `FoldKind Kind` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 33 |
| `Kind` | `QuickInfo` | `CompletionIconType Kind` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 76 |
| `Language` | `Snapshot` | `CodeLanguage Language` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 95 |
| `Language` | `TextEditorControl` | `CodeLanguage Language` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 559 |
| `LastError` | `Breakpoint` | `string LastError` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 46 |
| `LastError` | `WatchExpression` | `string LastError` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 86 |
| `LastVisibleLineExclusive` | `ViewportInfo` | `int LastVisibleLineExclusive` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 347 |
| `LaunchFile` | `CodeWorkspaceResult` | `string LaunchFile` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 34 |
| `Length` | `SearchResult` | `int Length` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 446 |
| `Line` | `Breakpoint` | `int Line` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 40 |
| `Line` | `BreakpointToggleEventArgs` | `int Line` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 462 |
| `Line` | `DefinitionLocation` | `int Line` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 86 |
| `Line` | `ErrorMark` | `int Line` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 86 |
| `Line` | `SearchResult` | `int Line` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 444 |
| `Line` | `StackFrame` | `int Line` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 71 |
| `LineCount` | `Snapshot` | `int LineCount` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 93 |
| `LineHeight` | `EditorFontSettings` | `double LineHeight` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 171 |
| `LineHeight` | `TextEditorControlDescription` | `double LineHeight` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 385 |
| `LineNumber` | `VisibleLineInfo` | `int LineNumber` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 359 |
| `LineNumberMarginWidth` | `TextEditorControl` | `int LineNumberMarginWidth` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 611 |
| `Lines` | `Snapshot` | `List<string> Lines` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 74 |
| `LoadFile` | `TextEditorControl` | `void LoadFile(string filePath)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 663 |
| `LocalsCount` | `YamaDebugViewModel` | `int LocalsCount` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 146 |
| `MarkSaved` | `Snapshot` | `void MarkSaved()` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 234 |
| `MatchCase` | `SearchOptions` | `bool MatchCase` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 412 |
| `MatchCase` | `SearchStateData` | `bool MatchCase` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 39 |
| `MatchText` | `SearchResult` | `string MatchText` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 447 |
| `MatchWholeWord` | `SearchStateData` | `bool MatchWholeWord` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 40 |
| `MaxScrollX` | `ViewportInfo` | `double MaxScrollX` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 326 |
| `MaxScrollY` | `ViewportInfo` | `double MaxScrollY` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 332 |
| `MaxVisibleLines` | `EditorSettings` | `int MaxVisibleLines` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 266 |
| `Message` | `ErrorMark` | `string Message` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 93 |
| `Modified` | `Snapshot` | `bool Modified` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 77 |
| `Modified` | `Snapshot` | `bool Modified` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 92 |
| `MoveCursor` | `TextEditorControl` | `void MoveCursor(TextPosition position, bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 914 |
| `MoveDown` | `TextEditorControl` | `void MoveDown(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 979 |
| `MoveLeft` | `TextEditorControl` | `void MoveLeft(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 942 |
| `MovePageDown` | `TextEditorControl` | `void MovePageDown(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1032 |
| `MovePageUp` | `TextEditorControl` | `void MovePageUp(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1022 |
| `MoveRight` | `TextEditorControl` | `void MoveRight(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 954 |
| `MoveToDocumentEnd` | `TextEditorControl` | `void MoveToDocumentEnd(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1014 |
| `MoveToDocumentStart` | `TextEditorControl` | `void MoveToDocumentStart(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1010 |
| `MoveToLineEnd` | `TextEditorControl` | `void MoveToLineEnd(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1003 |
| `MoveToLineStart` | `TextEditorControl` | `void MoveToLineStart(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 992 |
| `MoveUp` | `TextEditorControl` | `void MoveUp(bool extendSelection = false)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 966 |
| `Name` | `SignatureParameter` | `string Name` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 52 |
| `Name` | `VariableInfo` | `string Name` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 59 |
| `NewDocument` | `CodeEditorViewModelAdvanced` | `void NewDocument(string? filePath = null)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 183 |
| `NewPosition` | `CursorMovedEventArgs` | `TextPosition NewPosition` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 470 |
| `NewText` | `TextChangedEventArgs` | `string NewText` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 478 |
| `Normalized` | `struct` | `TextRange Normalized` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 62 |
| `OffsetFromLineCol` | `SyntaxHighlighter` | `static int OffsetFromLineCol(List<int> lineStarts, int line, int column)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 666 |
| `OffsetToPosition` | `Snapshot` | `TextPosition OffsetToPosition(int offset)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 254 |
| `OldPosition` | `CursorMovedEventArgs` | `TextPosition OldPosition` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 469 |
| `OldText` | `TextChangedEventArgs` | `string OldText` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 477 |
| `OnAfterFrame` | `DebugSession` | `void OnAfterFrame(string sourcePath, int line, object? instance)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 270 |
| `OnAfterUpdate` | `DebugSession` | `void OnAfterUpdate(ScriptInstance instance, int line)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 231 |
| `OnBeforeFrame` | `DebugSession` | `bool OnBeforeFrame(string sourcePath, int line, object? instance)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 252 |
| `OnBeforeUpdate` | `DebugSession` | `bool OnBeforeUpdate(ScriptInstance instance, int line)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 213 |
| `OpenDocument` | `CodeEditorViewModel` | `void OpenDocument(CodeDocument document)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1838 |
| `OpenDocument` | `CodeEditorViewModelAdvanced` | `void OpenDocument(string filePath)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 171 |
| `OpenFile` | `CodeEditorViewModel` | `void OpenFile(string filePath)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1848 |
| `OpenedDocuments` | `CodeEditorViewModel` | `ObservableCollection<CodeDocument> OpenedDocuments` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1604 |
| `OpenedDocuments` | `CodeEditorViewModelAdvanced` | `ObservableCollection<CodeDocument> OpenedDocuments` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 69 |
| `Parameters` | `SignatureInfo` | `IReadOnlyList<SignatureParameter> Parameters` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 62 |
| `Paste` | `TextEditorControl` | `void Paste(string text)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1107 |
| `Paste` | `TextEditorControlDescription` | `void Paste()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 421 |
| `Pause` | `DebugSession` | `void Pause()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 209 |
| `PositionToOffset` | `Snapshot` | `int PositionToOffset(TextPosition pos)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 245 |
| `ProjectName` | `CodeWorkspaceOptions` | `string ProjectName` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 22 |
| `ProjectRoot` | `CodeWorkspaceOptions` | `string ProjectRoot` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 21 |
| `ProjectRoot` | `CodeWorkspaceResult` | `string ProjectRoot` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 29 |
| `PropertyChanged` | `CodeEditorViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2149 |
| `PropertyChanged` | `CodeEditorViewModelAdvanced` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 164 |
| `PropertyChanged` | `EditorFontSettings` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 180 |
| `PropertyChanged` | `EditorSettings` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 276 |
| `PropertyChanged` | `ErrorMark` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 140 |
| `PropertyChanged` | `SearchOptions` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 436 |
| `PropertyChanged` | `TextEditorControl` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 626 |
| `PropertyChanged` | `ViewportInfo` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 350 |
| `PropertyChanged` | `YamaDebugViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 44 |
| `Query` | `SearchStateData` | `string Query` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 36 |
| `QuickInfoRequested` | `CodeEditorViewModelAdvanced` | `event EventHandler<QuickInfo>? QuickInfoRequested` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 262 |
| `QuickInfoRequested` | `TextEditorControlDescription` | `event EventHandler? QuickInfoRequested` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 396 |
| `RaiseCanExecuteChanged` | `RelayCommand` | `void RaiseCanExecuteChanged()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 507 |
| `Redo` | `Snapshot` | `bool Redo()` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 225 |
| `Redo` | `TextEditorControl` | `void Redo()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 903 |
| `Redo` | `TextEditorControlDescription` | `void Redo()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 418 |
| `RedoCommand` | `CodeEditorViewModel` | `ICommand RedoCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1749 |
| `RedoStack` | `Snapshot` | `Stack<Snapshot> RedoStack` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 91 |
| `RefreshBreakpoints` | `CodeEditorViewModelAdvanced` | `void RefreshBreakpoints()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 281 |
| `RefreshCount` | `YamaDebugViewModel` | `long RefreshCount` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 155 |
| `RefreshDiagnostics` | `CodeEditorViewModel` | `void RefreshDiagnostics()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1963 |
| `RefreshDiagnostics` | `CodeEditorViewModelAdvanced` | `void RefreshDiagnostics()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 266 |
| `RefreshHost` | `YamaDebugViewModel` | `void RefreshHost(YamaEngine.Editor.CodeOss.YamaHostSessionCoordinator host)` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 88 |
| `RelayCommand` | `RelayCommand` | `RelayCommand(Action execute, Func<bool>? canExecute = null)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 491 |
| `RelayCommand` | `RelayCommand` | `RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 497 |
| `Remove` | `WatchWindow` | `bool Remove(string expression)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 94 |
| `RemoveBreakpoint` | `DebugSession` | `bool RemoveBreakpoint(Breakpoint bp)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 193 |
| `RemoveBreakpoint` | `TextEditorControl` | `void RemoveBreakpoint(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1214 |
| `RemoveIndent` | `TextEditorControl` | `void RemoveIndent()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 853 |
| `RemoveTrailingWhitespace` | `FormatterOptions` | `bool RemoveTrailingWhitespace` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 60 |
| `Replace` | `Snapshot` | `int Replace(string oldText, string newText)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 141 |
| `ReplaceAll` | `CodeEditorViewModelAdvanced` | `void ReplaceAll(string replacement)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 340 |
| `ReplaceAll` | `TextEditorControl` | `int ReplaceAll()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1402 |
| `ReplaceAllCommand` | `CodeEditorViewModel` | `ICommand ReplaceAllCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1764 |
| `ReplaceCurrent` | `CodeEditorViewModelAdvanced` | `void ReplaceCurrent(string replacement)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 332 |
| `ReplaceCurrent` | `TextEditorControl` | `void ReplaceCurrent()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1388 |
| `ReplaceCurrentCommand` | `CodeEditorViewModel` | `ICommand ReplaceCurrentCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1761 |
| `ReplaceText` | `SearchOptions` | `string ReplaceText` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 406 |
| `ReplaceText` | `Snapshot` | `void ReplaceText(TextRange range, string text)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 128 |
| `Replacement` | `SearchStateData` | `string Replacement` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 37 |
| `RequestCompletion` | `CodeEditorViewModel` | `void RequestCompletion()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1879 |
| `RequestCompletion` | `CodeEditorViewModelAdvanced` | `void RequestCompletion(int position)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 215 |
| `RequestCompletion` | `TextEditorControlDescription` | `void RequestCompletion()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 425 |
| `RequestQuickInfo` | `CodeEditorViewModel` | `void RequestQuickInfo(TextPosition position)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1910 |
| `RequestQuickInfo` | `CodeEditorViewModelAdvanced` | `void RequestQuickInfo(int position)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 251 |
| `RequestQuickInfo` | `TextEditorControlDescription` | `void RequestQuickInfo()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 427 |
| `RequestSignatureHelp` | `CodeEditorViewModel` | `void RequestSignatureHelp()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1896 |
| `RequestSignatureHelp` | `CodeEditorViewModelAdvanced` | `void RequestSignatureHelp(int position)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 233 |
| `RequestSignatureHelp` | `TextEditorControlDescription` | `void RequestSignatureHelp()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 426 |
| `Results` | `SearchStateData` | `List<TextRange> Results` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 44 |
| `ReturnType` | `SignatureInfo` | `string ReturnType` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 60 |
| `Save` | `CodeEditorViewModel` | `bool Save()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1867 |
| `Save` | `Snapshot` | `void Save()` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 236 |
| `Save` | `TextEditorControl` | `bool Save()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 671 |
| `SaveAllDocuments` | `CodeEditorViewModelAdvanced` | `void SaveAllDocuments()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 208 |
| `SaveCommand` | `CodeEditorViewModel` | `ICommand SaveCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1740 |
| `SaveCurrentDocument` | `CodeEditorViewModelAdvanced` | `void SaveCurrentDocument()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 202 |
| `ScanCore` | `SyntaxTokenizer` | `List<Token> ScanCore(string src)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 328 |
| `ScriptProjectFile` | `CodeWorkspaceResult` | `string ScriptProjectFile` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 31 |
| `ScriptsDirectory` | `CodeWorkspaceResult` | `string ScriptsDirectory` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 30 |
| `ScrollOffsetX` | `TextEditorControlDescription` | `double ScrollOffsetX` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 383 |
| `ScrollOffsetY` | `TextEditorControlDescription` | `double ScrollOffsetY` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 384 |
| `ScrollToCenter` | `TextEditorControl` | `void ScrollToCenter(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1153 |
| `ScrollToLine` | `TextEditorControl` | `void ScrollToLine(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1145 |
| `ScrollVertical` | `TextEditorControl` | `void ScrollVertical(double delta)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1161 |
| `ScrollX` | `ViewportInfo` | `double ScrollX` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 314 |
| `ScrollY` | `ViewportInfo` | `double ScrollY` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 320 |
| `Search` | `CodeEditorViewModelAdvanced` | `SearchStateData Search` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 161 |
| `Search` | `TextEditorControl` | `void Search()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1318 |
| `SearchCommand` | `CodeEditorViewModel` | `ICommand SearchCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1752 |
| `SearchOptions` | `CodeEditorViewModel` | `SearchOptions SearchOptions` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1729 |
| `SearchOptions` | `TextEditorControl` | `SearchOptions SearchOptions` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 566 |
| `SearchResultCount` | `CodeEditorViewModel` | `int SearchResultCount` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1732 |
| `SearchResultCount` | `TextEditorControl` | `int SearchResultCount` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 580 |
| `SearchState` | `TextEditorControl` | `SearchState SearchState` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 573 |
| `SearchText` | `SearchOptions` | `string SearchText` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 400 |
| `SearchUp` | `SearchOptions` | `bool SearchUp` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 430 |
| `Segment` | `ColoredSegment` | `TextSegment Segment` | `YamaEngine/EngineCompatTypes.cs` | 168 |
| `Segments` | `VisibleLineInfo` | `IReadOnlyList<ColoredSegment> Segments` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 365 |
| `SelectAll` | `TextEditorControl` | `void SelectAll()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1044 |
| `SelectAll` | `TextEditorControlDescription` | `void SelectAll()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 422 |
| `SelectAllCommand` | `CodeEditorViewModel` | `ICommand SelectAllCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1773 |
| `SelectLine` | `TextEditorControl` | `void SelectLine()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1056 |
| `SelectRange` | `TextEditorControl` | `void SelectRange(TextRange range)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1068 |
| `Selection` | `Snapshot` | `TextRange? Selection` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 76 |
| `Selection` | `Snapshot` | `TextRange? Selection` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 89 |
| `Selection` | `TextEditorControl` | `TextRange? Selection` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 599 |
| `SelectionChanged` | `TextEditorControlDescription` | `event EventHandler<TextRange>? SelectionChanged` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 390 |
| `SelectionRange` | `TextEditorControlDescription` | `TextRange? SelectionRange` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 380 |
| `SetBreakpoint` | `DebugSession` | `Breakpoint SetBreakpoint(string file, int line, string? condition = null, int hitCountTarget = 0)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 186 |
| `SetBreakpoint` | `TextEditorControl` | `void SetBreakpoint(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1203 |
| `SetBreakpointMarks` | `CodeEditorViewModelAdvanced` | `void SetBreakpointMarks(IEnumerable<int> lines)` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 292 |
| `SetDocument` | `TextEditorControl` | `void SetDocument(CodeDocument? document)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 657 |
| `SetErrorMarks` | `TextEditorControl` | `void SetErrorMarks(IEnumerable<ErrorMark> marks)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1250 |
| `Settings` | `TextEditorControl` | `EditorSettings Settings` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 553 |
| `Severity` | `ErrorMark` | `ErrorSeverity Severity` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 100 |
| `ShowBreakpointMargin` | `EditorSettings` | `bool ShowBreakpointMargin` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 235 |
| `ShowFind` | `TextEditorControlDescription` | `void ShowFind()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 428 |
| `ShowFoldMargin` | `EditorSettings` | `bool ShowFoldMargin` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 241 |
| `ShowLineNumbers` | `CodeEditorViewModelAdvanced` | `bool ShowLineNumbers` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 143 |
| `ShowLineNumbers` | `EditorSettings` | `bool ShowLineNumbers` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 217 |
| `ShowLineNumbers` | `TextEditorControlDescription` | `bool ShowLineNumbers` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 364 |
| `ShowWhitespace` | `CodeEditorViewModelAdvanced` | `bool ShowWhitespace` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 149 |
| `ShowWhitespace` | `EditorSettings` | `bool ShowWhitespace` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 223 |
| `ShowWhitespace` | `TextEditorControlDescription` | `bool ShowWhitespace` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 365 |
| `SignatureHelpRequested` | `TextEditorControlDescription` | `event EventHandler? SignatureHelpRequested` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 395 |
| `Signatures` | `SignatureHelp` | `IReadOnlyList<SignatureInfo> Signatures` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 67 |
| `Snapshot` | `Snapshot` | `Snapshot(List<string> lines, TextPosition cursor, TextRange? sel, bool modified)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 78 |
| `SortText` | `CompletionItem` | `string SortText` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 45 |
| `SortUsings` | `CSharpFormatter` | `static string SortUsings(string source)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 87 |
| `SortUsings` | `FormatterOptions` | `bool SortUsings` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 59 |
| `Span` | `QuickInfo` | `TextRange Span` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 77 |
| `StartColumn` | `ErrorMark` | `int StartColumn` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 107 |
| `StartDebug` | `CodeEditorViewModel` | `void StartDebug(ScriptRuntimeManager runtime)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2018 |
| `StartLine` | `FoldRange` | `int StartLine` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 31 |
| `State` | `DebugSession` | `DebugState State` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 157 |
| `StateChanged` | `DebugSession` | `event EventHandler<DebugState>? StateChanged` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 166 |
| `StatusText` | `CodeEditorViewModel` | `string StatusText` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1668 |
| `StepInto` | `DebugSession` | `void StepInto()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 207 |
| `StepOut` | `DebugSession` | `void StepOut()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 208 |
| `StepOver` | `DebugSession` | `void StepOver()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 206 |
| `Stop` | `DebugSession` | `void Stop()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 210 |
| `StopDebug` | `CodeEditorViewModel` | `void StopDebug()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 2028 |
| `TabSize` | `EditorSettings` | `int TabSize` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 204 |
| `TasksFile` | `CodeWorkspaceResult` | `string TasksFile` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 33 |
| `Text` | `Snapshot` | `string Text` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 94 |
| `Text` | `VisibleLineInfo` | `string Text` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 362 |
| `TextChanged` | `TextEditorControl` | `event EventHandler<TextChangedEventArgs>? TextChanged` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 620 |
| `TextChanged` | `TextEditorControlDescription` | `event EventHandler<string>? TextChanged` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 391 |
| `TextLines` | `Snapshot` | `IReadOnlyList<string> TextLines` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 87 |
| `ToJson` | `YamaDebugViewModel` | `string ToJson()` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 118 |
| `ToPosition` | `SearchResult` | `TextPosition ToPosition()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 449 |
| `ToRange` | `SearchResult` | `TextRange ToRange()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 450 |
| `ToString` | `Breakpoint` | `override string ToString()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 47 |
| `ToString` | `CompletionItem` | `override string ToString()` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 47 |
| `ToString` | `FoldRange` | `override string ToString()` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 35 |
| `ToString` | `StackFrame` | `override string ToString()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 73 |
| `ToString` | `VariableInfo` | `override string ToString()` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 64 |
| `ToggleBreakpoint` | `DebugSession` | `Breakpoint? ToggleBreakpoint(string file, int line)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 195 |
| `ToggleBreakpoint` | `TextEditorControl` | `void ToggleBreakpoint(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1184 |
| `ToggleBreakpointCommand` | `CodeEditorViewModel` | `ICommand ToggleBreakpointCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1770 |
| `ToggleBreakpointCurrentLine` | `TextEditorControlDescription` | `void ToggleBreakpointCurrentLine()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 424 |
| `ToggleFold` | `TextEditorControl` | `void ToggleFold(int line)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1292 |
| `Tokenize` | `CSharpTokenizer` | `override IReadOnlyList<Token> Tokenize(string source)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 562 |
| `Tokenize` | `HlslTokenizer` | `override IReadOnlyList<Token> Tokenize(string source)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 593 |
| `Tokenize` | `PlainTokenizer` | `override IReadOnlyList<Token> Tokenize(string source)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 604 |
| `Tokenize` | `SyntaxTokenizer` | `abstract IReadOnlyList<Token> Tokenize(string source)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 317 |
| `TotalLines` | `ViewportInfo` | `int TotalLines` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 308 |
| `TrySetValue` | `DebugEvaluator` | `static bool TrySetValue(object obj, string path, string literal)` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 451 |
| `Type` | `SignatureParameter` | `string Type` | `YamaEngine/CodeEditing/IntelliSenseEngine.cs` | 53 |
| `Type` | `VariableInfo` | `string Type` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 60 |
| `TypeName` | `WatchExpression` | `string TypeName` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 84 |
| `TypeText` | `TextEditorControl` | `void TypeText(string text)` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 681 |
| `Undo` | `Snapshot` | `bool Undo()` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 216 |
| `Undo` | `TextEditorControl` | `void Undo()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 895 |
| `Undo` | `TextEditorControlDescription` | `void Undo()` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 417 |
| `UndoCommand` | `CodeEditorViewModel` | `ICommand UndoCommand` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1746 |
| `UndoStack` | `Snapshot` | `Stack<Snapshot> UndoStack` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 90 |
| `UnfoldAll` | `TextEditorControl` | `void UnfoldAll()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1313 |
| `UpdateFoldRanges` | `TextEditorControl` | `void UpdateFoldRanges()` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 1280 |
| `UseRegex` | `SearchOptions` | `bool UseRegex` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 424 |
| `Value` | `VariableInfo` | `string Value` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 61 |
| `Value` | `WatchExpression` | `string Value` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 83 |
| `Variables` | `StackFrame` | `List<VariableInfo> Variables` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 72 |
| `VerticalScrollRatio` | `ViewportInfo` | `double VerticalScrollRatio` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 339 |
| `ViewModel` | `TextEditorControlDescription` | `CodeEditorViewModelAdvanced? ViewModel` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 371 |
| `Viewport` | `TextEditorControl` | `ViewportInfo Viewport` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 556 |
| `VisibleLineCount` | `ViewportInfo` | `int VisibleLineCount` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 302 |
| `VisitBlock` | `CodeSyntaxRewriter` | `virtual string VisitBlock(string block, int depth)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 47 |
| `VisitDocument` | `CSharpFormatter` | `override string VisitDocument(string source)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 207 |
| `VisitDocument` | `CodeSyntaxRewriter` | `virtual string VisitDocument(string source)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 45 |
| `VisitExpression` | `CodeSyntaxRewriter` | `virtual string VisitExpression(string expression)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 48 |
| `VisitStatement` | `CodeSyntaxRewriter` | `virtual string VisitStatement(string statement, int depth)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 49 |
| `VisitUsingDirective` | `CodeSyntaxRewriter` | `virtual string VisitUsingDirective(string line)` | `YamaEngine/CodeEditing/CodeFormatter.cs` | 46 |
| `Watches` | `DebugSession` | `WatchWindow Watches` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 161 |
| `Watches` | `WatchWindow` | `IReadOnlyList<WatchExpression> Watches` | `YamaEngine/CodeEditing/CodeDebugger.cs` | 92 |
| `WholeWord` | `SearchOptions` | `bool WholeWord` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 418 |
| `WordWrap` | `CodeEditorViewModelAdvanced` | `bool WordWrap` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 155 |
| `WordWrap` | `EditorSettings` | `bool WordWrap` | `YamaEngine/CodeEditing/CodeEditorView.cs` | 229 |
| `WordWrap` | `TextEditorControlDescription` | `bool WordWrap` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 366 |
| `WorkspaceFile` | `CodeWorkspaceResult` | `string WorkspaceFile` | `YamaEngine/CodeEditing/CodeEditingSystem.cs` | 32 |
| `XamlBindingApplied` | `YamaDebugViewModel` | `bool XamlBindingApplied` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 156 |
| `YamaDebugViewModel` | `YamaDebugViewModel` | `YamaDebugViewModel(DebugSession? session = null)` | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 46 |
| `b` | `struct` | `static bool operator <(TextPosition a, TextPosition b)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 51 |
| `b` | `struct` | `static bool operator >(TextPosition a, TextPosition b)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 52 |
| `new` | `struct` | `static readonly TextPosition Zero = new(0, 0)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 45 |
| `operator` | `struct` | `static bool operator <=(TextPosition a, TextPosition b)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 53 |
| `operator` | `struct` | `static bool operator >=(TextPosition a, TextPosition b)` | `YamaEngine/CodeEditing/CodeEditorCore.cs` | 54 |
| `基于字符偏移` | `TextEditorControlDescription` | `event EventHandler<int>? CaretPositionChanged; // 基于字符偏移` | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 392 |
