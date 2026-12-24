# 签名倒排索引 · `YamaEngine.Editor.Panels`

> 250 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 250 |
| 不同成员名 | 152 |
| 涉及类型 | 35 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AcceptDrop` | `EcsAssetDropHandler` | `bool AcceptDrop()` | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 56 |
| `Active` | `EcsSelectionState` | `int Active` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 31 |
| `ActiveTool` | `ModelingPanel` | `ModelingTool ActiveTool` | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 355 |
| `Add` | `EcsBatchCommand` | `void Add(IEditorCommand command)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 519 |
| `AddLog` | `ConsolePanel` | `void AddLog(LogLevel level, string message, string category = "", string source = "")` | `YamaEngine/Editor/Panels/ConsolePanel.cs` | 71 |
| `AddNode` | `BlueprintEditorPanel` | `GraphNode? AddNode(string nodeType, Vector2 canvasPosition)` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 69 |
| `AnimGraphEditorPanel` | `AnimGraphEditorPanel` | `AnimGraphEditorPanel(Skeleton? skeleton = null)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 47 |
| `AudioMs` | `FrameTimeBreakdown` | `float AudioMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 30 |
| `AudioSettingsPanel` | `AudioSettingsPanel` | `AudioSettingsPanel() : base("音频设置", "AudioSettings")` | `YamaEngine/Editor/Panels/AudioSettingsPanel.cs` | 31 |
| `BindTerrain` | `TerrainEditorPanel` | `void BindTerrain(TerrainComponent component)` | `YamaEngine/Editor/Panels/TerrainEditorPanel.cs` | 88 |
| `BlueprintEditorPanel` | `BlueprintEditorPanel` | `BlueprintEditorPanel() : base("蓝图编辑器", "BlueprintEditor")` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 43 |
| `BuildPreview` | `AnimGraphEditorPanel` | `void BuildPreview()` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 87 |
| `Camera` | `EcsEntitySnapshot` | `CameraComponent? Camera` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 49 |
| `CanMergeWith` | `EcsAddComponentCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 457 |
| `CanMergeWith` | `EcsBatchCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 538 |
| `CanMergeWith` | `EcsCreateEntityCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 155 |
| `CanMergeWith` | `EcsDeleteEntityCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 204 |
| `CanMergeWith` | `EcsRemoveComponentCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 495 |
| `CanMergeWith` | `EcsSetComponentCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 258 |
| `CanMergeWith` | `EcsSetEntityNameCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 289 |
| `CanMergeWith` | `EcsSetParentCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 419 |
| `CanMergeWith` | `EcsSetTransformCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 346 |
| `CanRedo` | `EcsCommandStackAdapter` | `bool CanRedo` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 556 |
| `CanUndo` | `EcsCommandStackAdapter` | `bool CanUndo` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 555 |
| `Capture` | `EcsEntitySnapshot` | `static EcsEntitySnapshot Capture(EntityComponentSystem ecs, int entityId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 58 |
| `Clear` | `ConsolePanel` | `void Clear()` | `YamaEngine/Editor/Panels/ConsolePanel.cs` | 89 |
| `Clear` | `EcsCommandStackAdapter` | `void Clear()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 568 |
| `Clear` | `EcsSelectionState` | `void Clear()` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 85 |
| `CodeEditorPanel` | `CodeEditorPanel` | `CodeEditorPanel() : base("代码编辑器", "CodeEditor")` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 161 |
| `Compile` | `BlueprintEditorPanel` | `void Compile()` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 75 |
| `ConsolePanel` | `ConsolePanel` | `ConsolePanel() : base("控制台", "Console")` | `YamaEngine/Editor/Panels/ConsolePanel.cs` | 58 |
| `Content` | `CodeEditorPanel` | `string Content = string.Empty` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 52 |
| `ContentBrowserPanel` | `ContentBrowserPanel` | `ContentBrowserPanel() : base("内容浏览器", "ContentBrowser")` | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 60 |
| `Count` | `ConsolePanel` | `int Count` | `YamaEngine/Editor/Panels/ConsolePanel.cs` | 64 |
| `Count` | `EcsSelectionState` | `int Count` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 38 |
| `CreateAndRestore` | `EcsEntitySnapshot` | `int CreateAndRestore(EntityComponentSystem ecs)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 95 |
| `CurrentAsset` | `AnimGraphEditorPanel` | `AnimationBlueprintAsset? CurrentAsset` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 29 |
| `CurrentAsset` | `BlueprintEditorPanel` | `BlueprintAsset? CurrentAsset` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 29 |
| `CurrentFps` | `StatsPanel` | `float CurrentFps` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 68 |
| `CurrentFrameTimeMs` | `StatsPanel` | `float CurrentFrameTimeMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 69 |
| `Description` | `EcsAddComponentCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 435 |
| `Description` | `EcsBatchCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 511 |
| `Description` | `EcsCreateEntityCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 124 |
| `Description` | `EcsDeleteEntityCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 172 |
| `Description` | `EcsRemoveComponentCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 473 |
| `Description` | `EcsSetComponentCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 224 |
| `Description` | `EcsSetEntityNameCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 275 |
| `Description` | `EcsSetParentCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 364 |
| `Description` | `EcsSetTransformCommand` | `string Description` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 306 |
| `DraggingAssetPath` | `ContentBrowserPanel` | `string DraggingAssetPath` | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 42 |
| `DrawCalls` | `StatsPanel` | `DrawCallStats DrawCalls` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 72 |
| `EcsAddComponentCommand` | `EcsAddComponentCommand` | `EcsAddComponentCommand(EntityComponentSystem ecs, int entityId, T component)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 437 |
| `EcsAssetDropHandler` | `EcsAssetDropHandler` | `EcsAssetDropHandler(` | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 42 |
| `EcsBatchCommand` | `EcsBatchCommand` | `EcsBatchCommand(string description, params IEditorCommand[] commands)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 513 |
| `EcsCommandStackAdapter` | `EcsCommandStackAdapter` | `EcsCommandStackAdapter(EntityComponentSystem ecs, EditorCommandStack stack)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 560 |
| `EcsCreateEntityCommand` | `EcsCreateEntityCommand` | `EcsCreateEntityCommand(EntityComponentSystem ecs, EcsEntitySnapshot snapshot)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 128 |
| `EcsDeleteEntityCommand` | `EcsDeleteEntityCommand` | `EcsDeleteEntityCommand(EntityComponentSystem ecs, int entityId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 174 |
| `EcsHierarchyPanel` | `EcsHierarchyPanel` | `EcsHierarchyPanel(EntityComponentSystem ecs, EcsSelectionState selection)` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 72 |
| `EcsInspectorPanel` | `EcsInspectorPanel` | `EcsInspectorPanel(EntityComponentSystem ecs, EcsSelectionState selection)` | `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 81 |
| `EcsRemoveComponentCommand` | `EcsRemoveComponentCommand` | `EcsRemoveComponentCommand(EntityComponentSystem ecs, int entityId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 475 |
| `EcsSetComponentCommand` | `EcsSetComponentCommand` | `EcsSetComponentCommand(EntityComponentSystem ecs, int entityId, T after, string fieldName = "")` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 226 |
| `EcsSetEntityNameCommand` | `EcsSetEntityNameCommand` | `EcsSetEntityNameCommand(EntityComponentSystem ecs, int entityId, string newName)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 277 |
| `EcsSetParentCommand` | `EcsSetParentCommand` | `EcsSetParentCommand(EntityComponentSystem ecs, int childId, int newParentId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 366 |
| `EcsSetTransformCommand` | `EcsSetTransformCommand` | `EcsSetTransformCommand(EntityComponentSystem ecs, int entityId,` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 308 |
| `EditMode` | `ModelingPanel` | `MeshEditMode EditMode` | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 352 |
| `Editor` | `BlueprintEditorPanel` | `VisualScriptEditor Editor` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 26 |
| `EntityId` | `EcsCreateEntityCommand` | `int EntityId` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 126 |
| `Execute` | `EcsAddComponentCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 444 |
| `Execute` | `EcsAddComponentCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 458 |
| `Execute` | `EcsBatchCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 524 |
| `Execute` | `EcsBatchCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 539 |
| `Execute` | `EcsCommandStackAdapter` | `void Execute(IEditorCommand command)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 570 |
| `Execute` | `EcsCreateEntityCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 134 |
| `Execute` | `EcsCreateEntityCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 156 |
| `Execute` | `EcsDeleteEntityCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 185 |
| `Execute` | `EcsDeleteEntityCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 205 |
| `Execute` | `EcsRemoveComponentCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 482 |
| `Execute` | `EcsRemoveComponentCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 496 |
| `Execute` | `EcsSetComponentCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 235 |
| `Execute` | `EcsSetComponentCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 259 |
| `Execute` | `EcsSetEntityNameCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 285 |
| `Execute` | `EcsSetEntityNameCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 290 |
| `Execute` | `EcsSetParentCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 382 |
| `Execute` | `EcsSetParentCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 420 |
| `Execute` | `EcsSetTransformCommand` | `void Execute()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 323 |
| `Execute` | `EcsSetTransformCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 347 |
| `FilePath` | `CodeEditorPanel` | `string FilePath = string.Empty` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 51 |
| `FrameTime` | `StatsPanel` | `FrameTimeBreakdown FrameTime` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 70 |
| `GcMs` | `FrameTimeBreakdown` | `float GcMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 31 |
| `GetColor` | `ThumbnailCache` | `static Vector4 GetColor(AssetType type)` | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 449 |
| `GetTag` | `ThumbnailCache` | `static string GetTag(AssetType type)` | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 464 |
| `GpuBytes` | `MemoryStats` | `long GpuBytes` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 40 |
| `GridSize` | `ToolbarPanel` | `float GridSize` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 51 |
| `HandleAssetDrop` | `EcsAssetDropHandler` | `int HandleAssetDrop(string path)` | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 82 |
| `HandleKeyboardShortcuts` | `EcsHierarchyPanel` | `void HandleKeyboardShortcuts()` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 627 |
| `HasSelection` | `EcsSelectionState` | `bool HasSelection` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 41 |
| `Initialize` | `ContentBrowserPanel` | `override void Initialize(EditorContext ctx)` | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 66 |
| `InspectorPanel` | `InspectorPanel` | `InspectorPanel() : base("检查器", "Inspector")` | `YamaEngine/Editor/Panels/InspectorPanel.cs` | 42 |
| `InstantiateAndBeginPlay` | `BlueprintEditorPanel` | `BlueprintInstance? InstantiateAndBeginPlay()` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 90 |
| `IsSelected` | `EcsSelectionState` | `bool IsSelected(int entityId)` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 94 |
| `IsVisible` | `EcsHierarchyPanel` | `bool IsVisible` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 66 |
| `IsVisible` | `EcsInspectorPanel` | `bool IsVisible` | `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 75 |
| `IsVisible` | `ParticleEditorPanel` | `bool IsVisible` | `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 47 |
| `IsVisible` | `TimelineEditorPanel` | `bool IsVisible` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 59 |
| `IsVisible` | `UIEditorPanel` | `bool IsVisible` | `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 45 |
| `Language` | `CodeEditorPanel` | `CodeLanguage Language = CodeLanguage.CSharp` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 54 |
| `LastCompileOutput` | `BlueprintEditorPanel` | `string? LastCompileOutput` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 32 |
| `LastCompileSuccess` | `BlueprintEditorPanel` | `bool LastCompileSuccess` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 35 |
| `Light` | `EcsEntitySnapshot` | `LightComponent? Light` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 46 |
| `ManagedBytes` | `MemoryStats` | `long ManagedBytes` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 39 |
| `Memory` | `StatsPanel` | `MemoryStats Memory` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 71 |
| `Mesh` | `EcsEntitySnapshot` | `MeshComponent? Mesh` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 43 |
| `MeshBytes` | `MemoryStats` | `long MeshBytes` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 42 |
| `ModelingPanel` | `ModelingPanel` | `ModelingPanel() : base("建模工具", "Modeling")` | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 72 |
| `Modified` | `CodeEditorPanel` | `bool Modified` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 60 |
| `Name` | `EcsAddComponentCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 456 |
| `Name` | `EcsBatchCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 537 |
| `Name` | `EcsCreateEntityCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 154 |
| `Name` | `EcsDeleteEntityCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 203 |
| `Name` | `EcsEntitySnapshot` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 37 |
| `Name` | `EcsRemoveComponentCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 494 |
| `Name` | `EcsSetComponentCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 257 |
| `Name` | `EcsSetEntityNameCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 288 |
| `Name` | `EcsSetParentCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 418 |
| `Name` | `EcsSetTransformCommand` | `string Name` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 345 |
| `NewBlueprint` | `AnimGraphEditorPanel` | `AnimationBlueprintAsset NewBlueprint(string name)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 77 |
| `NewBlueprint` | `BlueprintEditorPanel` | `BlueprintAsset NewBlueprint(string name)` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 61 |
| `OnActiveChanged` | `EcsSelectionState` | `event Action<int>? OnActiveChanged` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 47 |
| `OnCreatePrimitive` | `ModelingPanel` | `event Action<PrimitiveType> OnCreatePrimitive` | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 349 |
| `OnDraw` | `AnimGraphEditorPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 127 |
| `OnDraw` | `AudioSettingsPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/AudioSettingsPanel.cs` | 37 |
| `OnDraw` | `BlueprintEditorPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 100 |
| `OnDraw` | `CodeEditorPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 172 |
| `OnDraw` | `ConsolePanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/ConsolePanel.cs` | 96 |
| `OnDraw` | `ContentBrowserPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 74 |
| `OnDraw` | `InspectorPanel` | `override unsafe void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/InspectorPanel.cs` | 51 |
| `OnDraw` | `ModelingPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 80 |
| `OnDraw` | `OutlinerPanel` | `override unsafe void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/OutlinerPanel.cs` | 46 |
| `OnDraw` | `StatsPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 123 |
| `OnDraw` | `TerrainEditorPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/TerrainEditorPanel.cs` | 97 |
| `OnDraw` | `ToolbarPanel` | `override void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 60 |
| `OnEntityCreated` | `EcsAssetDropHandler` | `event Action<int>? OnEntityCreated` | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 36 |
| `OnEntityCreated` | `EcsHierarchyPanel` | `event Action<int>? OnEntityCreated` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 52 |
| `OnEntityDeleted` | `EcsHierarchyPanel` | `event Action<int>? OnEntityDeleted` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 55 |
| `OnPreviewTimeChanged` | `TimelineEditorPanel` | `event Action<int, float>? OnPreviewTimeChanged` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 51 |
| `OnRequestLoadScene` | `EcsAssetDropHandler` | `event Action<string>? OnRequestLoadScene` | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 40 |
| `OnSceneModified` | `EcsAssetDropHandler` | `event Action? OnSceneModified` | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 37 |
| `OnSceneModified` | `EcsHierarchyPanel` | `event Action? OnSceneModified` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 58 |
| `OnSceneModified` | `EcsInspectorPanel` | `event Action? OnSceneModified` | `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 67 |
| `OnSceneModified` | `ParticleEditorPanel` | `event Action? OnSceneModified` | `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 42 |
| `OnSceneModified` | `TimelineEditorPanel` | `event Action? OnSceneModified` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 54 |
| `OnSceneModified` | `UIEditorPanel` | `event Action? OnSceneModified` | `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 40 |
| `OnSelectionChanged` | `EcsSelectionState` | `event Action<IReadOnlyList<int>>? OnSelectionChanged` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 44 |
| `Opaque` | `DrawCallStats` | `int Opaque` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 53 |
| `OpenAsset` | `AnimGraphEditorPanel` | `void OpenAsset(AnimationBlueprintAsset asset)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 68 |
| `OpenAsset` | `BlueprintEditorPanel` | `void OpenAsset(BlueprintAsset asset)` | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 52 |
| `OutlinerPanel` | `OutlinerPanel` | `OutlinerPanel() : base("大纲", "Outliner")` | `YamaEngine/Editor/Panels/OutlinerPanel.cs` | 40 |
| `ParameterCount` | `AnimGraphEditorPanel` | `int ParameterCount` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 123 |
| `ParticleEditorPanel` | `ParticleEditorPanel` | `ParticleEditorPanel(EntityComponentSystem ecs, EcsSelectionState selection, EcsParticleBridge bridge)` | `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 53 |
| `PhysicsMs` | `FrameTimeBreakdown` | `float PhysicsMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 29 |
| `Position` | `SnapSettings` | `float Position = 0.25f` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 30 |
| `PositionSnap` | `SnapSettings` | `bool PositionSnap = true` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 29 |
| `PreviewAnimator` | `AnimGraphEditorPanel` | `Animator? PreviewAnimator` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 32 |
| `PreviewController` | `AnimGraphEditorPanel` | `AnimatorController? PreviewController` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 35 |
| `PreviewState` | `AnimGraphEditorPanel` | `string PreviewState` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 114 |
| `RecordCreate` | `EcsCommandStackAdapter` | `int RecordCreate(EcsEntitySnapshot snapshot)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 587 |
| `RecordDelete` | `EcsCommandStackAdapter` | `void RecordDelete(int entityId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 584 |
| `RecordNameChange` | `EcsCommandStackAdapter` | `void RecordNameChange(int entityId, string newName)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 574 |
| `RecordParentChange` | `EcsCommandStackAdapter` | `void RecordParentChange(int childId, int newParentId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 594 |
| `RecordTransformChange` | `EcsCommandStackAdapter` | `void RecordTransformChange(int entityId, TransformComponent newTransform)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 577 |
| `Redo` | `EcsCommandStackAdapter` | `bool Redo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 567 |
| `RedoDescription` | `EcsCommandStackAdapter` | `string RedoDescription` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 558 |
| `RegisterClip` | `AnimGraphEditorPanel` | `void RegisterClip(Guid id, AnimationClip clip)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 62 |
| `Relationship` | `EcsEntitySnapshot` | `RelationshipComponent? Relationship` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 55 |
| `Render` | `EcsHierarchyPanel` | `void Render()` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 83 |
| `Render` | `EcsInspectorPanel` | `void Render()` | `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 92 |
| `Render` | `ParticleEditorPanel` | `void Render()` | `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 64 |
| `Render` | `TimelineEditorPanel` | `void Render()` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 78 |
| `Render` | `UIEditorPanel` | `void Render()` | `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 61 |
| `RenderMode` | `ToolbarPanel` | `ViewportRenderMode RenderMode` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 49 |
| `RenderMs` | `FrameTimeBreakdown` | `float RenderMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 28 |
| `Reset` | `TimelineEditorPanel` | `void Reset()` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 260 |
| `RestoreTo` | `EcsEntitySnapshot` | `void RestoreTo(EntityComponentSystem ecs, int entityId)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 82 |
| `Rotation` | `SnapSettings` | `float Rotation = 15.0f` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 33 |
| `RotationSnap` | `SnapSettings` | `bool RotationSnap = true` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 32 |
| `SavedContent` | `CodeEditorPanel` | `string SavedContent = string.Empty` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 53 |
| `Scale` | `SnapSettings` | `float Scale = 0.25f` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 36 |
| `ScaleSnap` | `SnapSettings` | `bool ScaleSnap = false` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 35 |
| `ScrollPending` | `CodeEditorPanel` | `bool ScrollPending` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 55 |
| `Select` | `EcsSelectionState` | `void Select(int entityId)` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 50 |
| `SelectAdd` | `EcsSelectionState` | `void SelectAdd(int entityId)` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 59 |
| `SelectToggle` | `EcsSelectionState` | `void SelectToggle(int entityId)` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 68 |
| `Selected` | `EcsSelectionState` | `IReadOnlyList<int> Selected` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 28 |
| `SetActive` | `EcsSelectionState` | `void SetActive(int entityId)` | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 97 |
| `SetBool` | `AnimGraphEditorPanel` | `void SetBool(string name, bool value)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 101 |
| `SetFloat` | `AnimGraphEditorPanel` | `void SetFloat(string name, float value)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 100 |
| `SetInt` | `AnimGraphEditorPanel` | `void SetInt(string name, int value)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 102 |
| `SetSkeleton` | `AnimGraphEditorPanel` | `void SetSkeleton(Skeleton skeleton)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 59 |
| `SetTarget` | `InspectorPanel` | `void SetTarget(SceneObject obj)` | `YamaEngine/Editor/Panels/InspectorPanel.cs` | 49 |
| `SetTrigger` | `AnimGraphEditorPanel` | `void SetTrigger(string name)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 103 |
| `Shadow` | `DrawCallStats` | `int Shadow` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 51 |
| `ShowGrid` | `ToolbarPanel` | `bool ShowGrid` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 50 |
| `ShowStatsOverlay` | `ToolbarPanel` | `bool ShowStatsOverlay` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 52 |
| `Snap` | `ToolbarPanel` | `SnapSettings Snap` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 48 |
| `StateCount` | `AnimGraphEditorPanel` | `int StateCount` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 117 |
| `StatsPanel` | `StatsPanel` | `StatsPanel() : base("统计", "Stats")` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 98 |
| `Tag` | `EcsEntitySnapshot` | `TagComponent? Tag` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 52 |
| `TerrainEditorPanel` | `TerrainEditorPanel` | `TerrainEditorPanel() : base("地形编辑器", "TerrainEditor")` | `YamaEngine/Editor/Panels/TerrainEditorPanel.cs` | 81 |
| `TextureBytes` | `MemoryStats` | `long TextureBytes` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 41 |
| `TickPreview` | `AnimGraphEditorPanel` | `void TickPreview(float deltaTime)` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 106 |
| `TimelineEditorPanel` | `TimelineEditorPanel` | `TimelineEditorPanel(EntityComponentSystem ecs,` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 65 |
| `Title` | `CodeEditorPanel` | `string Title` | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 56 |
| `Title` | `EcsHierarchyPanel` | `string Title` | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 63 |
| `Title` | `EcsInspectorPanel` | `string Title` | `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 72 |
| `Title` | `ParticleEditorPanel` | `string Title` | `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 46 |
| `Title` | `TimelineEditorPanel` | `string Title` | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 58 |
| `Title` | `UIEditorPanel` | `string Title` | `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 44 |
| `ToolbarPanel` | `ToolbarPanel` | `ToolbarPanel() : base("工具栏", "Toolbar")` | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 54 |
| `Total` | `DrawCallStats` | `int Total` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 50 |
| `TotalBytes` | `MemoryStats` | `long TotalBytes` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 44 |
| `TotalMs` | `FrameTimeBreakdown` | `float TotalMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 33 |
| `Transform` | `EcsEntitySnapshot` | `TransformComponent? Transform` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 40 |
| `TransitionCount` | `AnimGraphEditorPanel` | `int TransitionCount` | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 120 |
| `Transparent` | `DrawCallStats` | `int Transparent` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 52 |
| `Triangles` | `DrawCallStats` | `int Triangles` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 54 |
| `UIEditorPanel` | `UIEditorPanel` | `UIEditorPanel(EntityComponentSystem ecs, EcsSelectionState selection)` | `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 51 |
| `Undo` | `EcsAddComponentCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 450 |
| `Undo` | `EcsAddComponentCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 459 |
| `Undo` | `EcsBatchCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 530 |
| `Undo` | `EcsBatchCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 540 |
| `Undo` | `EcsCommandStackAdapter` | `bool Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 566 |
| `Undo` | `EcsCreateEntityCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 146 |
| `Undo` | `EcsCreateEntityCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 157 |
| `Undo` | `EcsDeleteEntityCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 196 |
| `Undo` | `EcsDeleteEntityCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 206 |
| `Undo` | `EcsRemoveComponentCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 488 |
| `Undo` | `EcsRemoveComponentCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 497 |
| `Undo` | `EcsSetComponentCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 246 |
| `Undo` | `EcsSetComponentCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 260 |
| `Undo` | `EcsSetEntityNameCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 286 |
| `Undo` | `EcsSetEntityNameCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 291 |
| `Undo` | `EcsSetParentCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 383 |
| `Undo` | `EcsSetParentCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 421 |
| `Undo` | `EcsSetTransformCommand` | `void Undo()` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 334 |
| `Undo` | `EcsSetTransformCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 348 |
| `UndoDescription` | `EcsCommandStackAdapter` | `string UndoDescription` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 557 |
| `UpdateMs` | `FrameTimeBreakdown` | `float UpdateMs` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 27 |
| `UpdateStats` | `ModelingPanel` | `void UpdateStats(int verts, int edges, int faces, int selVerts)` | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 358 |
| `UpdateStats` | `StatsPanel` | `void UpdateStats(float fps, float frameMs, FrameTimeBreakdown frame, MemoryStats mem, DrawCallStats dc)` | `YamaEngine/Editor/Panels/StatsPanel.cs` | 105 |
| `fieldName` | `EcsCommandStackAdapter` | `void RecordComponentChange<T>(int entityId, T newValue, string fieldName = "") where T : struct, IComponent` | `YamaEngine/Editor/Panels/EcsCommands.cs` | 581 |
