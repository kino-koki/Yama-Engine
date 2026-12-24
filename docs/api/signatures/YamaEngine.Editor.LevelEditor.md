# 签名倒排索引 · `YamaEngine.Editor.LevelEditor`

> 944 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 944 |
| 不同成员名 | 679 |
| 涉及类型 | 96 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Accumulate` | `TransformTool` | `void Accumulate(Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 679 |
| `AccumulatedRotation` | `TransformTool` | `Quaternion AccumulatedRotation = Quaternion.Identity` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 603 |
| `AccumulatedScale` | `TransformTool` | `Vector3 AccumulatedScale = Vector3.One` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 604 |
| `AccumulatedTranslation` | `TransformTool` | `Vector3 AccumulatedTranslation` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 602 |
| `Action` | `EditorMouseEvent` | `MouseAction Action` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 235 |
| `Action` | `QuickActionButton` | `QuickAction Action` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 49 |
| `ActionsBar` | `QuickActionsBarManager` | `QuickActionsBar ActionsBar` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 415 |
| `ActiveAxis` | `TransformTool` | `TransformAxis ActiveAxis` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 594 |
| `ActiveColor` | `SelectionHighlight` | `Vector3 ActiveColor` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 260 |
| `ActiveId` | `EnhancedSelectionSystem` | `Guid ActiveId` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 980 |
| `ActiveId` | `SelectionListManager` | `Guid ActiveId` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 793 |
| `ActiveObjectId` | `ComponentSelectionBridge` | `Guid ActiveObjectId` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 707 |
| `ActiveSnapMode` | `GridSnappingSystem` | `SnapMode ActiveSnapMode` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 214 |
| `Add` | `CompositeEditorCommand` | `void Add(IEditorCommand cmd)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 430 |
| `Add` | `SceneBookmarkManager` | `SceneBookmark Add(string name, Vector3 position, Vector3 forward, float fov = 60f)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 90 |
| `AddActorToLayer` | `DataLayerEditor` | `void AddActorToLayer(Guid layerId, int actorId)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 421 |
| `AddChild` | `HierarchyNode` | `void AddChild(HierarchyNode child)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1037 |
| `AddLayer` | `SelectionFilter` | `void AddLayer(int layerIndex)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 142 |
| `AddLayer` | `TerrainComponent` | `TerrainLayer AddLayer(string name)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 188 |
| `AddObject` | `HierarchyTreeManager` | `void AddObject(SceneObject obj)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1161 |
| `AddOverride` | `PrefabInstance` | `void AddOverride(string propertyPath, string originalValue, string overrideValue)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 53 |
| `AddOverride` | `PrefabVariant` | `void AddOverride(string path, string value)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 302 |
| `AddTag` | `SelectionFilter` | `void AddTag(string tag)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 153 |
| `AddToSelection` | `SelectionListManager` | `void AddToSelection(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 844 |
| `AddToSelection` | `SelectionListManager` | `void AddToSelection(IEnumerable<Guid> ids)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 855 |
| `AddType` | `SelectionFilter` | `void AddType(string typeName)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 124 |
| `AddWorkspace` | `GridSnappingSystem` | `GridWorkspace AddWorkspace(string name, float gridSize)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 358 |
| `AlignToCamera` | `TransformAlignTools` | `static Quaternion AlignToCamera(Vector3 objectPosition, Vector3 cameraPosition)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 275 |
| `AlignToNormal` | `TransformAlignTools` | `static Quaternion AlignToNormal(Vector3 normal)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 258 |
| `AlignToSurface` | `PlaceTool` | `bool AlignToSurface` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 740 |
| `AlignToTransform` | `TransformAlignTools` | `static void AlignToTransform(` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 285 |
| `AlignX` | `AlignTools` | `static void AlignX(List<Vector3> positions, AlignAxis mode)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 124 |
| `AlignY` | `AlignTools` | `static void AlignY(List<Vector3> positions, AlignAxis mode)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 135 |
| `AlignZ` | `AlignTools` | `static void AlignZ(List<Vector3> positions, AlignAxis mode)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 146 |
| `Alt` | `EditorMouseEvent` | `bool Alt` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 241 |
| `Amplitude` | `NoiseBrushMode` | `float Amplitude` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 478 |
| `Apply` | `NoiseBrushMode` | `override void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 489 |
| `Apply` | `PaintBrushMode` | `override void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 452 |
| `Apply` | `SculptBrushMode` | `override void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 404 |
| `Apply` | `TerrainBrushModeBase` | `abstract void Apply(TerrainData data, float worldX, float worldZ, TerrainBrush brush)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 392 |
| `ApplyConfig` | `WorldStreamingGridEditor` | `void ApplyConfig(World.WorldStreamingGridSystem partitionSystem)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 544 |
| `ApplyKeyBindings` | `EditorPreferences` | `void ApplyKeyBindings(CommandRegistry registry, EditorContext ctx)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1734 |
| `ApplyPreciseInput` | `TransformTool` | `void ApplyPreciseInput()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 667 |
| `ArriveSpeed` | `PathPoint` | `float ArriveSpeed` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 951 |
| `AssetPath` | `DragDropEventArgs` | `string AssetPath` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 265 |
| `AssetPath` | `PlaceTool` | `string AssetPath` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 737 |
| `AssetPath` | `PrefabVariant` | `string AssetPath` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 299 |
| `AssetType` | `DragDropEventArgs` | `string AssetType` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 266 |
| `AsyncLoading` | `WorldStreamingGridEditorConfig` | `bool AsyncLoading` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 39 |
| `AutoGenerate` | `HlodConfig` | `bool AutoGenerate` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 86 |
| `AutoSaveBeforePlay` | `EditorPreferences` | `bool AutoSaveBeforePlay` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1690 |
| `AutoSaveInterval` | `EditorPreferences` | `float AutoSaveInterval` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1695 |
| `AxisXColor` | `GridSettings` | `Vector3 AxisXColor` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 63 |
| `AxisYColor` | `GridSettings` | `Vector3 AxisYColor` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 65 |
| `AxisZColor` | `GridSettings` | `Vector3 AxisZColor` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 67 |
| `BaseColor` | `LevelEditorPieStateMachine` | `float[]? BaseColor` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1606 |
| `BaseColor` | `TerrainLayer` | `Vector3 BaseColor` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 266 |
| `BeginDrag` | `DragDropManager` | `void BeginDrag(string assetPath, string assetType)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1420 |
| `BeginTemporaryOverride` | `GridSnappingSystem` | `void BeginTemporaryOverride(SnapMode tempMode)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 253 |
| `BeginTransaction` | `LevelEditorCore` | `void BeginTransaction(string description)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2184 |
| `BeginTransaction` | `LevelEditorUndoSystem` | `void BeginTransaction(string description)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 367 |
| `BeginTransaction` | `SceneUndoStack` | `void BeginTransaction()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 421 |
| `Bookmarks` | `SceneEditor` | `SceneBookmarkManager Bookmarks` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 36 |
| `Boundary` | `WorldStreamingGridEditor` | `WorldBoundary Boundary` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 538 |
| `Bounds` | `TerrainLodNode` | `(Vector3 Min, Vector3 Max) Bounds` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 711 |
| `BoxSelectEnd` | `SelectTool` | `Vector2? BoxSelectEnd` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 494 |
| `BoxSelectStart` | `SelectTool` | `Vector2? BoxSelectStart` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 493 |
| `BoxSize` | `StreamingVolume` | `Vector3 BoxSize` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 187 |
| `BoxSize` | `TriggerTool` | `Vector3 BoxSize` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 898 |
| `BrushFalloff` | `LandscapeTool` | `float BrushFalloff` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 823 |
| `BrushOp` | `FoliageTool` | `FoliageBrushOp BrushOp` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 852 |
| `BrushOp` | `LandscapeTool` | `LandscapeBrushOp BrushOp` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 820 |
| `BrushRadius` | `FoliageTool` | `float BrushRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 853 |
| `BrushRadius` | `LandscapeTool` | `float BrushRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 822 |
| `BrushRadius` | `SelectTool` | `float BrushRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 498 |
| `BrushStrength` | `LandscapeTool` | `float BrushStrength` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 821 |
| `BuildCellGridLines` | `PartitionCellVisualization` | `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildCellGridLines(` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 131 |
| `BuildGridLines` | `GridRenderer` | `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildGridLines(` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 97 |
| `BuildOriginMarker` | `GridRenderer` | `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildOriginMarker(float yPlane)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 172 |
| `BuildPreviewLines` | `TerrainBrushPreview` | `List<(Vector3 A, Vector3 B)> BuildPreviewLines(float terrainHeight)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 657 |
| `BuildRangeCircles` | `LoadRangeDebugVisualizer` | `List<(Vector3 A, Vector3 B, Vector3 Color)> BuildRangeCircles(float yPlane)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 301 |
| `BuildSelectionBoundsLines` | `OutlineRenderer` | `List<(Vector3 a, Vector3 b, Vector3 color)> BuildSelectionBoundsLines(` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 408 |
| `BuildViewMatrix` | `SceneBookmark` | `Matrix4x4 BuildViewMatrix()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 74 |
| `BuildWireframe` | `StreamingVolume` | `List<(Vector3 A, Vector3 B)> BuildWireframe()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 207 |
| `BuildWireframe` | `WorldBoundary` | `List<(Vector3 A, Vector3 B)> BuildWireframe()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 500 |
| `Button` | `EditorMouseEvent` | `EditorMouseButton Button` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 234 |
| `CalculateLod` | `TerrainComponent` | `int CalculateLod(float distance)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 214 |
| `CalculateWeight` | `TerrainBrush` | `float CalculateWeight(float distance)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 302 |
| `CameraBoostMultiplier` | `EditorPreferences` | `float CameraBoostMultiplier` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1679 |
| `CameraForward` | `SceneBookmark` | `Vector3 CameraForward` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 63 |
| `CameraLookSensitivity` | `EditorPreferences` | `float CameraLookSensitivity` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1680 |
| `CameraMoveSpeed` | `EditorPreferences` | `float CameraMoveSpeed` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1678 |
| `CameraPosition` | `SceneBookmark` | `Vector3 CameraPosition` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 61 |
| `CameraUp` | `SceneBookmark` | `Vector3 CameraUp` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 65 |
| `CanGoBackward` | `SelectionHistory` | `bool CanGoBackward` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 477 |
| `CanGoForward` | `SelectionHistory` | `bool CanGoForward` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 475 |
| `CanMergeWith` | `CompositeEditorCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 447 |
| `CanRedo` | `LevelEditorUndoSystem` | `bool CanRedo` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 303 |
| `CanRedo` | `SceneUndoStack` | `bool CanRedo` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 362 |
| `CanSelect` | `SelectionListManager` | `bool CanSelect(Guid id, ObjectVisibilityState vis)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 899 |
| `CanUndo` | `LevelEditorUndoSystem` | `bool CanUndo` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 301 |
| `CanUndo` | `SceneUndoStack` | `bool CanUndo` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 360 |
| `CapsuleHalfHeight` | `TriggerTool` | `float CapsuleHalfHeight` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 901 |
| `CapsuleRadius` | `TriggerTool` | `float CapsuleRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 900 |
| `Category` | `CommandEntry` | `string Category` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 324 |
| `CellSize` | `WorldStreamingGridEditorConfig` | `float CellSize` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 29 |
| `CellVisualization` | `WorldStreamingGridEditor` | `PartitionCellVisualization CellVisualization` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 530 |
| `Center` | `WorldBoundary` | `Vector3 Center` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 474 |
| `Character` | `EditorKeyEvent` | `char Character` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 248 |
| `Children` | `TerrainLodNode` | `TerrainLodNode[] Children` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 715 |
| `ClampPosition` | `WorldBoundary` | `Vector3 ClampPosition(Vector3 position)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 477 |
| `Clear` | `EnhancedSelectionSystem` | `void Clear()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1079 |
| `Clear` | `LevelEditorClipboard` | `void Clear()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1894 |
| `Clear` | `LevelEditorUndoSystem` | `void Clear()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 357 |
| `Clear` | `PrefabUpdatePropagator` | `void Clear()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 245 |
| `Clear` | `SceneUndoStack` | `void Clear()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 411 |
| `Clear` | `SelectionFilter` | `void Clear()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 164 |
| `Clear` | `SelectionHistory` | `void Clear()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 525 |
| `Clear` | `SelectionListManager` | `void Clear()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 888 |
| `ClearDirty` | `TerrainData` | `void ClearDirty()` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 136 |
| `ClearHover` | `EnhancedSelectionSystem` | `void ClearHover()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1163 |
| `ClearPath` | `PathTool` | `void ClearPath()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 995 |
| `Click` | `QuickActionButton` | `void Click()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 71 |
| `Clipboard` | `LevelEditorCore` | `readonly LevelEditorClipboard Clipboard` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2035 |
| `Close` | `CommandPalette` | `void Close()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 402 |
| `CollapseAll` | `HierarchyTreeManager` | `void CollapseAll()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1245 |
| `CommandPalette` | `QuickActionsBarManager` | `CommandPalette CommandPalette` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 417 |
| `CommitTransaction` | `LevelEditorCore` | `void CommitTransaction()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2190 |
| `CommitTransaction` | `LevelEditorUndoSystem` | `void CommitTransaction()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 377 |
| `CommitTransaction` | `SceneUndoStack` | `void CommitTransaction()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 427 |
| `Compare` | `SceneDiff` | `static SceneDiff Compare(SceneSnapshot before, SceneSnapshot after)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 248 |
| `Compare` | `SceneSnapshotManager` | `static SceneDiff Compare(SceneSnapshot before, SceneSnapshot after)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 188 |
| `ComponentType` | `InspectorRequest` | `string? ComponentType` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 685 |
| `CompositeEditorCommand` | `CompositeEditorCommand` | `CompositeEditorCommand(string description)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 425 |
| `CompoundUndoAction` | `CompoundUndoAction` | `CompoundUndoAction(ISceneUndoAction[] actions)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 486 |
| `ComputeBoxSelection` | `EnhancedSelectionSystem` | `List<Guid> ComputeBoxSelection(` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1230 |
| `ComputeBrushSelection` | `EnhancedSelectionSystem` | `List<Guid> ComputeBrushSelection(Vector2 center, float radius, List<Vector2> brushStroke)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1254 |
| `ComputeLassoSelection` | `EnhancedSelectionSystem` | `List<Guid> ComputeLassoSelection(` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1279 |
| `Config` | `WorldStreamingGridEditor` | `WorldStreamingGridEditorConfig Config` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 528 |
| `Contains` | `SelectionListManager` | `bool Contains(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 896 |
| `Contains` | `StreamingVolume` | `bool Contains(Vector3 point)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 198 |
| `Copy` | `LevelEditorClipboard` | `void Copy(IEnumerable<SceneObject> selection)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1841 |
| `Copy` | `LevelEditorCore` | `void Copy()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2223 |
| `Count` | `CompositeEditorCommand` | `int Count` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 423 |
| `Count` | `LevelEditorClipboard` | `int Count` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1829 |
| `Count` | `SelectionHistory` | `int Count` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 522 |
| `Count` | `SelectionListManager` | `int Count` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 796 |
| `Create` | `SceneSnapshotManager` | `SceneSnapshot Create(string name, string serializedData, int objectCount)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 164 |
| `Create` | `StreamingVolumeEditor` | `StreamingVolume Create(Vector3 position, Vector3 size)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 240 |
| `CreateLayer` | `DataLayerEditor` | `DataLayer CreateLayer(string name)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 380 |
| `CreateObject` | `LevelEditorCore` | `SceneObject? CreateObject(string name, string meshType, Vector3 position)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2348 |
| `CreateUndoAction` | `CreateUndoAction` | `CreateUndoAction(Func<Assets.SceneObject> factory, Action<Assets.SceneObject> remover)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 610 |
| `CreateVariantFromInstance` | `PrefabWorkflowManager` | `string CreateVariantFromInstance(PrefabInstance instance, string variantName, string outputPath)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 440 |
| `CreatedAt` | `SceneBookmark` | `DateTime CreatedAt` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 69 |
| `CreatedAt` | `SceneSnapshot` | `DateTime CreatedAt` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 131 |
| `Ctrl` | `EditorMouseEvent` | `bool Ctrl` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 240 |
| `CurrentDragAssetPath` | `DragDropManager` | `string? CurrentDragAssetPath` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1388 |
| `CurrentDragAssetType` | `DragDropManager` | `string? CurrentDragAssetType` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1390 |
| `CurrentLod` | `TerrainLodNode` | `int CurrentLod` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 713 |
| `CurrentMode` | `LevelEditorCore` | `LevelEditorMode CurrentMode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2043 |
| `CurrentMode` | `ToolbarManager` | `LevelEditorMode CurrentMode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1938 |
| `CurrentSceneName` | `LevelEditorCore` | `string CurrentSceneName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2048 |
| `CurrentScenePath` | `LevelEditorCore` | `string CurrentScenePath` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2050 |
| `CurrentTool` | `LevelEditorCore` | `LevelEditorTool? CurrentTool` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2045 |
| `CurrentTool` | `ToolbarManager` | `LevelEditorTool? CurrentTool` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1937 |
| `CustomAxis` | `TransformTool` | `Vector3 CustomAxis = Vector3.UnitY` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 593 |
| `CustomData` | `PathPoint` | `float CustomData` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 953 |
| `Cut` | `LevelEditorClipboard` | `void Cut(IEnumerable<SceneObject> selection)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1854 |
| `Cut` | `LevelEditorCore` | `void Cut()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2230 |
| `Data` | `TerrainComponent` | `TerrainData Data` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 154 |
| `DataLayer` | `DataLayer` | `DataLayer(string name)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 362 |
| `DataLayerEditor` | `WorldStreamingGridEditor` | `DataLayerEditor DataLayerEditor` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 536 |
| `Delete` | `LevelEditorCore` | `void Delete()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2272 |
| `DeleteUndoAction` | `DeleteUndoAction` | `DeleteUndoAction(Assets.SceneObject target, Action<Assets.SceneObject> adder, Action<Assets.SceneObject> remover)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 634 |
| `Delta` | `EditorMouseEvent` | `Vector2 Delta` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 236 |
| `DeltaTime` | `ToolRenderContext` | `float DeltaTime` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 258 |
| `Density` | `FoliageTool` | `float Density` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 854 |
| `Depth` | `HierarchyNode` | `int Depth` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1030 |
| `Description` | `ChangeRecord` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 220 |
| `Description` | `CommandEntry` | `string Description` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 320 |
| `Description` | `CompositeEditorCommand` | `string Description` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 422 |
| `Description` | `CompoundUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 484 |
| `Description` | `CreateUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 608 |
| `Description` | `DeleteUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 632 |
| `Description` | `GroupUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 675 |
| `Description` | `MoveUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 521 |
| `Description` | `PropertyChangeUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 653 |
| `Description` | `ReparentUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 713 |
| `Description` | `RotateUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 550 |
| `Description` | `ScaleUndoAction` | `string Description` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 579 |
| `DiffuseTexturePath` | `TerrainLayer` | `string DiffuseTexturePath` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 247 |
| `DisplayName` | `FoliageTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 850 |
| `DisplayName` | `HierarchyNode` | `string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1026 |
| `DisplayName` | `LandscapeTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 817 |
| `DisplayName` | `LevelEditorTool` | `abstract string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 462 |
| `DisplayName` | `PathTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 960 |
| `DisplayName` | `PlaceTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 733 |
| `DisplayName` | `SelectTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 488 |
| `DisplayName` | `TransformTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 588 |
| `DisplayName` | `TriggerTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 895 |
| `DisplayName` | `VolumeTool` | `override string DisplayName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 925 |
| `Dispose` | `EnhancedSelectionSystem` | `void Dispose()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1315 |
| `Dispose` | `LevelEditorCore` | `void Dispose()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2401 |
| `Dispose` | `OutlineRenderer` | `void Dispose()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 451 |
| `Distribute` | `DistributeTools` | `static void Distribute(List<Vector3> positions, DistributeDirection direction)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 194 |
| `Do` | `CompoundUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 494 |
| `Do` | `CreateUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 616 |
| `Do` | `DeleteUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 641 |
| `Do` | `GroupUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 687 |
| `Do` | `MoveUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 530 |
| `Do` | `PropertyChangeUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 663 |
| `Do` | `ReparentUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 723 |
| `Do` | `RotateUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 559 |
| `Do` | `ScaleUndoAction` | `void Do()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 588 |
| `DragDrop` | `LevelEditorCore` | `readonly DragDropManager DragDrop` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2037 |
| `DragDropManager` | `DragDropManager` | `DragDropManager(AssetDatabase assets, LevelEditorUndoSystem undo)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1413 |
| `Duplicate` | `LevelEditorCore` | `void Duplicate()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2251 |
| `EditMode` | `PrefabWorkflowManager` | `PrefabEditModeController EditMode` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 410 |
| `EditingPrefabGuid` | `PrefabEditModeController` | `string EditingPrefabGuid` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 134 |
| `EditingPrefabPath` | `PrefabEditModeController` | `string EditingPrefabPath` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 132 |
| `ElapsedTime` | `ToolRenderContext` | `float ElapsedTime` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 259 |
| `EnableActorMerging` | `HlodConfig` | `bool EnableActorMerging` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 79 |
| `Enabled` | `GridRenderer` | `bool Enabled` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 89 |
| `Enabled` | `OutlineRenderer` | `bool Enabled` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 306 |
| `EndDrag` | `DragDropManager` | `void EndDrag()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1471 |
| `EndTemporaryOverride` | `GridSnappingSystem` | `void EndTemporaryOverride()` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 262 |
| `EnhancedSelectionSystem` | `EnhancedSelectionSystem` | `EnhancedSelectionSystem(AssetDatabase assets, RHIDevice? device = null)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 984 |
| `Enter` | `PrefabEditModeController` | `void Enter(string prefabPath, string prefabGuid)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 145 |
| `ExcludeHidden` | `SelectionFilter` | `bool ExcludeHidden` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 68 |
| `ExcludeLocked` | `SelectionFilter` | `bool ExcludeLocked` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 70 |
| `Execute` | `CommandEntry` | `void Execute()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 329 |
| `Execute` | `CompositeEditorCommand` | `void Execute()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 435 |
| `Execute` | `CompositeEditorCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 448 |
| `Execute` | `LevelEditorUndoSystem` | `void Execute(IEditorCommand command)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 315 |
| `Execute` | `SceneUndoStack` | `void Execute(ISceneUndoAction action)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 372 |
| `ExecuteCommand` | `CommandPalette` | `bool ExecuteCommand(string commandId)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 378 |
| `ExecuteCommand` | `LevelEditorCore` | `void ExecuteCommand(IEditorCommand cmd)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2177 |
| `ExitAndApply` | `PrefabEditModeController` | `void ExitAndApply()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 156 |
| `ExitAndDiscard` | `PrefabEditModeController` | `void ExitAndDiscard()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 165 |
| `ExpandAll` | `HierarchyTreeManager` | `void ExpandAll()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1238 |
| `Export` | `TerrainExporter` | `static bool Export(TerrainData data, TerrainExportFormat format, string filePath)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 770 |
| `ExtractToVariant` | `PrefabOverrideExtractor` | `string ExtractToVariant(` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 258 |
| `Extractor` | `PrefabWorkflowManager` | `PrefabOverrideExtractor Extractor` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 414 |
| `Falloff` | `TerrainBrush` | `float Falloff` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 293 |
| `FarClip` | `EditorPreferences` | `float FarClip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1677 |
| `FieldOfView` | `EditorPreferences` | `float FieldOfView` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1675 |
| `FieldOfView` | `SceneBookmark` | `float FieldOfView` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 67 |
| `FindById` | `HierarchyNode` | `HierarchyNode? FindById(Guid id)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1085 |
| `FindByName` | `HierarchyNode` | `HierarchyNode? FindByName(string name, bool ignoreCase = true)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1067 |
| `FindByName` | `SceneBookmarkManager` | `SceneBookmark FindByName(string name)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 115 |
| `FindByShortcut` | `CommandPalette` | `CommandEntry FindByShortcut(string shortcut)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 388 |
| `FlattenHeight` | `LandscapeTool` | `float FlattenHeight` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 826 |
| `FlattenTargetHeight` | `SculptBrushMode` | `float FlattenTargetHeight` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 402 |
| `FocusOnProperty` | `ComponentSelectionBridge` | `void FocusOnProperty(Guid objectId, string propertyPath)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 760 |
| `FocusProperty` | `InspectorRequest` | `bool FocusProperty` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 689 |
| `FrameCount` | `LevelEditorPieStateMachine` | `ulong FrameCount` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1505 |
| `Frequency` | `NoiseBrushMode` | `float Frequency` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 476 |
| `GetActiveObject` | `SelectionListManager` | `SceneObject? GetActiveObject()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 823 |
| `GetActiveVolumesAt` | `StreamingVolumeEditor` | `List<StreamingVolume> GetActiveVolumesAt(Vector3 position)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 263 |
| `GetActualMode` | `TransformTool` | `LevelEditorMode GetActualMode()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 614 |
| `GetAffectedPixels` | `TerrainBrush` | `List<(int X, int Y, float Weight)> GetAffectedPixels(` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 322 |
| `GetAllTools` | `ToolbarManager` | `IReadOnlyDictionary<LevelEditorMode, LevelEditorTool> GetAllTools()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2003 |
| `GetBoxSelectRect` | `SelectTool` | `(Vector2 Min, Vector2 Max)? GetBoxSelectRect()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 561 |
| `GetColor` | `SelectionHighlight` | `Vector3 GetColor(bool isActive, bool isHovered)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 282 |
| `GetCurrent` | `SelectionHistory` | `List<Guid> GetCurrent()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 516 |
| `GetDescendants` | `HierarchyNode` | `List<HierarchyNode> GetDescendants()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1055 |
| `GetHeight` | `TerrainData` | `float GetHeight(int x, int y)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 66 |
| `GetInstances` | `PrefabUpdatePropagator` | `IReadOnlyList<PrefabInstance> GetInstances(string prefabGuid)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 217 |
| `GetLayersForActor` | `DataLayerEditor` | `List<DataLayer> GetLayersForActor(int actorId)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 443 |
| `GetLodLevel` | `HlodConfig` | `int GetLodLevel(float distance)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 95 |
| `GetNormal` | `TerrainData` | `Vector3 GetNormal(int x, int y)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 82 |
| `GetOverriddenPaths` | `PrefabInstance` | `IEnumerable<string> GetOverriddenPaths()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 80 |
| `GetOverride` | `PrefabInstance` | `PrefabOverrideEntry GetOverride(string propertyPath)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 76 |
| `GetPulseIntensity` | `SelectionHighlight` | `float GetPulseIntensity(float time)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 275 |
| `GetSelectedObjects` | `SelectionListManager` | `List<SceneObject> GetSelectedObjects()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 811 |
| `GetSelectionBoundsLines` | `EnhancedSelectionSystem` | `List<(Vector3 a, Vector3 b, Vector3 color)> GetSelectionBoundsLines(float time)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1210 |
| `GetSpaceMatrix` | `TransformTool` | `Matrix4x4 GetSpaceMatrix(Quaternion objectRotation)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 713 |
| `GetVisibleNodes` | `HierarchyTreeManager` | `List<HierarchyNode> GetVisibleNodes()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1218 |
| `GetWorldHeight` | `TerrainData` | `float GetWorldHeight(int x, int y)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 76 |
| `GizmoScreenSize` | `TransformTool` | `float GizmoScreenSize = 80f` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 606 |
| `GizmoSize` | `EditorPreferences` | `float GizmoSize` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1687 |
| `GoBackward` | `SelectionHistory` | `bool GoBackward()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 498 |
| `GoForward` | `SelectionHistory` | `bool GoForward()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 507 |
| `GridHalfExtent` | `EditorPreferences` | `int GridHalfExtent` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1666 |
| `GridLineColor` | `PartitionCellVisualization` | `Vector3 GridLineColor` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 118 |
| `GridRenderer` | `GridRenderer` | `GridRenderer(GridSettings settings)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 91 |
| `GridSize` | `EditorPreferences` | `float GridSize` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1665 |
| `GridSnappingSystem` | `GridSnappingSystem` | `GridSnappingSystem()` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 239 |
| `GridWorkspace` | `GridWorkspace` | `GridWorkspace(string name)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 198 |
| `GroundOffset` | `FoliageTool` | `float GroundOffset` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 859 |
| `GroupUndoAction` | `GroupUndoAction` | `GroupUndoAction(` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 677 |
| `Guid` | `PrefabVariant` | `string Guid` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 287 |
| `HandleDragDrop` | `LevelEditorCore` | `bool HandleDragDrop(string assetPath, Vector3 worldPosition)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2383 |
| `HandleDragDrop` | `PlaceTool` | `void HandleDragDrop(DragDropEventArgs args)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 782 |
| `HandleDrop` | `DragDropManager` | `bool HandleDrop(Vector3 worldPosition, Func<string, Vector3, Vector2, Ray>? screenToWorldRay = null)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1438 |
| `HandleKeyEvent` | `LevelEditorCore` | `void HandleKeyEvent(EditorKeyEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2113 |
| `HandleKeyEvent` | `ToolbarManager` | `void HandleKeyEvent(EditorKeyEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1972 |
| `HandleMouseEvent` | `LevelEditorCore` | `void HandleMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2106 |
| `HandleMouseEvent` | `ToolbarManager` | `void HandleMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1981 |
| `HandleShortcut` | `QuickActionsBarManager` | `bool HandleShortcut(string shortcut)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 471 |
| `HardClamp` | `WorldBoundary` | `bool HardClamp` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 469 |
| `HasChanges` | `SceneDiff` | `bool HasChanges` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 239 |
| `HasContent` | `LevelEditorClipboard` | `bool HasContent` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1827 |
| `HasOverride` | `PrefabInstance` | `bool HasOverride(string propertyPath)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 72 |
| `HasSelection` | `EnhancedSelectionSystem` | `bool HasSelection` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 978 |
| `HasSelection` | `SelectionListManager` | `bool HasSelection` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 798 |
| `Height` | `TerrainData` | `int Height` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 31 |
| `HeightOffset` | `TerrainLayer` | `float HeightOffset` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 261 |
| `HeightRange` | `TerrainData` | `float HeightRange` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 47 |
| `HeightScale` | `TerrainLayer` | `float HeightScale` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 259 |
| `Heightmap` | `TerrainData` | `float[] Heightmap` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 34 |
| `HeightmapToWorld` | `TerrainData` | `(float X, float Z) HeightmapToWorld(int hx, int hy)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 103 |
| `HiddenCount` | `ObjectVisibilityState` | `int HiddenCount` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 630 |
| `Hide` | `ObjectVisibilityState` | `void Hide(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 571 |
| `Hierarchy` | `LevelEditorCore` | `readonly HierarchyTreeManager Hierarchy` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2036 |
| `HierarchyTreeManager` | `HierarchyTreeManager` | `HierarchyTreeManager(AssetDatabase assets, LevelEditorUndoSystem undo)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1126 |
| `Highlight` | `OutlineRenderer` | `SelectionHighlight Highlight` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 303 |
| `HighlightSelected` | `EditorPreferences` | `bool HighlightSelected` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1683 |
| `HistoryBack` | `EnhancedSelectionSystem` | `bool HistoryBack()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1175 |
| `HistoryForward` | `EnhancedSelectionSystem` | `bool HistoryForward()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1184 |
| `Hlod` | `WorldStreamingGridEditorConfig` | `HlodConfig Hlod` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 44 |
| `Holes` | `TerrainData` | `bool[] Holes` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 40 |
| `HoverColor` | `SelectionHighlight` | `Vector3 HoverColor` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 255 |
| `HoverOutlineWidth` | `SelectionHighlight` | `float HoverOutlineWidth` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 257 |
| `HoverScreenPosition` | `DragDropManager` | `Vector2 HoverScreenPosition` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1405 |
| `HoverWorldPosition` | `DragDropManager` | `Vector3 HoverWorldPosition` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1403 |
| `HoveredId` | `EnhancedSelectionSystem` | `Guid HoveredId` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 962 |
| `HoveredId` | `OutlineRenderer` | `Guid HoveredId` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 311 |
| `IconName` | `LevelEditorTool` | `virtual string IconName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 470 |
| `Id` | `CommandEntry` | `string Id` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 316 |
| `Id` | `DataLayer` | `Guid Id` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 348 |
| `Id` | `HierarchyNode` | `Guid Id` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1028 |
| `Id` | `LevelEditorPieStateMachine` | `Guid Id` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1600 |
| `Id` | `SceneBookmark` | `Guid Id` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 57 |
| `Id` | `SceneSnapshot` | `Guid Id` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 127 |
| `Id` | `StreamingVolume` | `Guid Id` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 181 |
| `InactiveColor` | `SelectionHighlight` | `Vector3 InactiveColor` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 262 |
| `Initialize` | `QuickActionsBarManager` | `void Initialize()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 420 |
| `InitializeDefaults` | `QuickActionsBar` | `void InitializeDefaults()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 84 |
| `InitializeDefaults` | `ToolbarManager` | `void InitializeDefaults()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2006 |
| `InspectComponent` | `ComponentSelectionBridge` | `void InspectComponent(Guid objectId, string componentType)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 748 |
| `InspectorSplitRatio` | `EditorPreferences` | `float InspectorSplitRatio` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1702 |
| `InstanceId` | `PrefabInstance` | `Guid InstanceId` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 29 |
| `Invert` | `EnhancedSelectionSystem` | `void Invert()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1097 |
| `Inverted` | `TerrainBrush` | `bool Inverted` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 299 |
| `IsAccepted` | `DragDropEventArgs` | `bool IsAccepted` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 269 |
| `IsActive` | `GridWorkspace` | `bool IsActive` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 196 |
| `IsActive` | `LevelEditorTool` | `bool IsActive` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 464 |
| `IsActive` | `PrefabEditModeController` | `bool IsActive` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 129 |
| `IsClosed` | `PathTool` | `bool IsClosed` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 964 |
| `IsDirty` | `LevelEditorCore` | `bool IsDirty` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2052 |
| `IsDirty` | `TerrainData` | `bool IsDirty` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 50 |
| `IsDown` | `EditorKeyEvent` | `bool IsDown` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 249 |
| `IsDragging` | `DragDropManager` | `bool IsDragging` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1386 |
| `IsDragging` | `SelectTool` | `bool IsDragging` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 497 |
| `IsDragging` | `TransformTool` | `bool IsDragging` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 595 |
| `IsEditable` | `DataLayer` | `bool IsEditable` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 356 |
| `IsEditing` | `LevelEditorPieStateMachine` | `bool IsEditing` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1518 |
| `IsEnabled` | `QuickActionButton` | `bool IsEnabled` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 57 |
| `IsEnabled` | `SelectionFilter` | `bool IsEnabled` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 72 |
| `IsEnabled` | `StreamingVolume` | `bool IsEnabled` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 193 |
| `IsEnabled` | `TerrainLayer` | `bool IsEnabled` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 269 |
| `IsHidden` | `ObjectVisibilityState` | `bool IsHidden(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 621 |
| `IsHole` | `TerrainData` | `bool IsHole(int x, int y)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 85 |
| `IsInPaintBrush` | `SelectTool` | `bool IsInPaintBrush(Vector2 point)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 571 |
| `IsInTransaction` | `LevelEditorUndoSystem` | `bool IsInTransaction` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 309 |
| `IsInside` | `WorldBoundary` | `bool IsInside(Vector3 position)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 484 |
| `IsKeyframe` | `PathPoint` | `bool IsKeyframe` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 952 |
| `IsLeaf` | `TerrainLodNode` | `bool IsLeaf` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 744 |
| `IsLoaded` | `DataLayer` | `bool IsLoaded` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 352 |
| `IsLoadedInScene` | `PrefabInstance` | `bool IsLoadedInScene` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 50 |
| `IsLocked` | `ObjectVisibilityState` | `bool IsLocked(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 619 |
| `IsNested` | `PrefabInstance` | `bool IsNested` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 35 |
| `IsOpen` | `CommandPalette` | `bool IsOpen` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 342 |
| `IsOutside` | `WorldBoundary` | `bool IsOutside(Vector3 position, float tolerance = 0f)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 492 |
| `IsOverlayPass` | `ToolRenderContext` | `bool IsOverlayPass` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 257 |
| `IsPaused` | `LevelEditorPieStateMachine` | `bool IsPaused` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1517 |
| `IsPlaying` | `LevelEditorPieStateMachine` | `bool IsPlaying` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1516 |
| `IsRoot` | `HierarchyNode` | `bool IsRoot` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1032 |
| `IsScatterMode` | `PlaceTool` | `bool IsScatterMode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 745 |
| `IsSelectable` | `ObjectVisibilityState` | `bool IsSelectable(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 623 |
| `IsSupportedAssetType` | `DragDropManager` | `static bool IsSupportedAssetType(string type)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1481 |
| `IsValid` | `TerrainBrushPreview` | `bool IsValid` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 651 |
| `IsVisible` | `DataLayer` | `bool IsVisible` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 354 |
| `IsVisible` | `LevelEditorPieStateMachine` | `bool IsVisible` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1610 |
| `IsVisible` | `ObjectSnapshotRecord` | `bool IsVisible` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 150 |
| `IsVisible` | `ObjectVisibilityState` | `bool IsVisible(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 625 |
| `IsVisible` | `QuickActionButton` | `bool IsVisible` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 59 |
| `IsVisible` | `TerrainComponent` | `bool IsVisible` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 179 |
| `IsVisibleInTree` | `HierarchyNode` | `bool IsVisibleInTree = true` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1034 |
| `KeyBindings` | `EditorPreferences` | `Dictionary<string, string> KeyBindings` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1705 |
| `KeyCode` | `EditorKeyEvent` | `int KeyCode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 247 |
| `Label` | `QuickActionButton` | `string Label` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 51 |
| `Lacunarity` | `NoiseBrushMode` | `float Lacunarity` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 484 |
| `Layer` | `LevelEditorPieStateMachine` | `int Layer` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1609 |
| `Layer` | `ObjectSnapshotRecord` | `int Layer` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 149 |
| `LayerCount` | `TerrainComponent` | `int LayerCount` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 166 |
| `LayerGroup` | `DataLayer` | `string LayerGroup` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 360 |
| `LayerIndex` | `TerrainLayer` | `int LayerIndex` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 244 |
| `Level` | `TerrainLodNode` | `int Level` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 707 |
| `LevelEditorClipboard` | `LevelEditorClipboard` | `LevelEditorClipboard(AssetDatabase assets, LevelEditorUndoSystem undo)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1834 |
| `LevelEditorCore` | `LevelEditorCore` | `LevelEditorCore(AssetDatabase assets, EntityComponentSystem ecs)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2063 |
| `LevelEditorPieStateMachine` | `LevelEditorPieStateMachine` | `LevelEditorPieStateMachine(AssetDatabase assets, EntityComponentSystem ecs)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1510 |
| `LevelEditorTool` | `ToolbarManager` | `T? GetTool<T>(LevelEditorMode mode) where T : LevelEditorTool` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1996 |
| `ListManager` | `EnhancedSelectionSystem` | `readonly SelectionListManager ListManager` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 943 |
| `LoadColor` | `LoadRangeDebugVisualizer` | `Vector3 LoadColor` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 296 |
| `LoadFromFile` | `EditorPreferences` | `bool LoadFromFile(string? path = null)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1758 |
| `LoadPreferences` | `LevelEditorCore` | `void LoadPreferences()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2373 |
| `LoadRadius` | `WorldStreamingGridEditorConfig` | `int LoadRadius` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 31 |
| `LoadRadiusWorld` | `LoadRangeDebugVisualizer` | `float LoadRadiusWorld` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 291 |
| `LoadRangeDebug` | `WorldStreamingGridEditor` | `LoadRangeDebugVisualizer LoadRangeDebug` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 534 |
| `LoadScene` | `LevelEditorCore` | `bool LoadScene(string path)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2307 |
| `LocalPosition` | `PrefabNestedInstance` | `Vector3 LocalPosition` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 111 |
| `LocalRotation` | `PrefabNestedInstance` | `Quaternion LocalRotation` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 113 |
| `LocalScale` | `PrefabNestedInstance` | `Vector3 LocalScale` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 115 |
| `Lock` | `ObjectVisibilityState` | `void Lock(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 559 |
| `LockAllExcept` | `ObjectVisibilityState` | `void LockAllExcept(IEnumerable<Guid> exceptIds)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 595 |
| `LockedCount` | `ObjectVisibilityState` | `int LockedCount` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 628 |
| `Lod0Distance` | `HlodConfig` | `float Lod0Distance` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 70 |
| `Lod0Resolution` | `TerrainComponent` | `int Lod0Resolution` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 163 |
| `Lod1Distance` | `HlodConfig` | `float Lod1Distance` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 72 |
| `Lod2Distance` | `HlodConfig` | `float Lod2Distance` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 74 |
| `Lod3Distance` | `HlodConfig` | `float Lod3Distance` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 76 |
| `LodCount` | `TerrainComponent` | `int LodCount` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 161 |
| `LodDistanceFactor` | `WorldStreamingGridEditorConfig` | `float LodDistanceFactor` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 41 |
| `LodDistances` | `TerrainComponent` | `float[] LodDistances` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 171 |
| `MarkModified` | `SceneEditor` | `void MarkModified()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 46 |
| `MarkObjectAdded` | `PrefabVariant` | `void MarkObjectAdded(string objectPath)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 313 |
| `MarkObjectRemoved` | `PrefabVariant` | `void MarkObjectRemoved(string objectPath)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 321 |
| `MaskTexturePath` | `TerrainBrush` | `string MaskTexturePath` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 296 |
| `MatchWildcard` | `SelectionFilter` | `static bool MatchWildcard(string input, string pattern)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 175 |
| `Max` | `WorldBoundary` | `Vector3 Max` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 465 |
| `MaxActiveCells` | `WorldStreamingGridEditorConfig` | `int MaxActiveCells` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 37 |
| `MaxActorsPerCluster` | `HlodConfig` | `int MaxActorsPerCluster` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 81 |
| `MaxAutoSaveBackups` | `EditorPreferences` | `int MaxAutoSaveBackups` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1696 |
| `MaxConcurrentLoads` | `WorldStreamingGridEditorConfig` | `int MaxConcurrentLoads` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 35 |
| `MaxHistory` | `SelectionHistory` | `int MaxHistory` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 472 |
| `MaxPlayTime` | `EditorPreferences` | `float MaxPlayTime` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1691 |
| `MaxUndoSteps` | `SceneUndoStack` | `int MaxUndoSteps` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 352 |
| `Merge` | `TerrainLodNode` | `void Merge()` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 738 |
| `MeshAssetPath` | `LevelEditorPieStateMachine` | `string? MeshAssetPath` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1605 |
| `MeshAssetPath` | `ObjectSnapshotRecord` | `string MeshAssetPath` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 151 |
| `Metallic` | `LevelEditorPieStateMachine` | `float Metallic` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1607 |
| `Metallic` | `TerrainLayer` | `float Metallic` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 264 |
| `Min` | `WorldBoundary` | `Vector3 Min` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 463 |
| `Mode` | `FoliageTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 849 |
| `Mode` | `LandscapeTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 816 |
| `Mode` | `LevelEditorTool` | `abstract LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 460 |
| `Mode` | `NoiseBrushMode` | `override TerrainBrushMode Mode` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 472 |
| `Mode` | `PaintBrushMode` | `override TerrainBrushMode Mode` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 446 |
| `Mode` | `PathTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 959 |
| `Mode` | `PlaceTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 732 |
| `Mode` | `SculptBrushMode` | `override TerrainBrushMode Mode` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 398 |
| `Mode` | `SelectTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 487 |
| `Mode` | `SelectionHighlight` | `HighlightMode Mode` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 242 |
| `Mode` | `StreamingVolume` | `StreamingVolumeMode Mode` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 191 |
| `Mode` | `TerrainBrushModeBase` | `abstract TerrainBrushMode Mode` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 390 |
| `Mode` | `TransformTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 587 |
| `Mode` | `TriggerTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 894 |
| `Mode` | `VolumeTool` | `override LevelEditorMode Mode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 924 |
| `Modifiers` | `EditorKeyEvent` | `ModifierKeys Modifiers` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 250 |
| `Modifiers` | `EditorMouseEvent` | `ModifierKeys Modifiers` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 238 |
| `MoveUndoAction` | `MoveUndoAction` | `MoveUndoAction(object target, Vector3 before, Vector3 after)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 523 |
| `Name` | `CommandEntry` | `string Name` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 318 |
| `Name` | `CompositeEditorCommand` | `string Name` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 446 |
| `Name` | `DataLayer` | `string Name` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 350 |
| `Name` | `GridWorkspace` | `string Name` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 192 |
| `Name` | `LevelEditorPieStateMachine` | `string? Name` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1601 |
| `Name` | `ObjectSnapshotRecord` | `string Name` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 145 |
| `Name` | `PrefabVariant` | `string Name` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 289 |
| `Name` | `SceneBookmark` | `string Name` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 59 |
| `Name` | `SceneSnapshot` | `string Name` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 129 |
| `Name` | `StreamingVolume` | `string Name` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 183 |
| `Name` | `TerrainLayer` | `string Name` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 242 |
| `NamePattern` | `SelectionFilter` | `string NamePattern` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 65 |
| `NameTemplate` | `TriggerTool` | `string NameTemplate` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 904 |
| `NearClip` | `EditorPreferences` | `float NearClip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1676 |
| `NestedInstanceId` | `PrefabNestedInstance` | `Guid NestedInstanceId` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 105 |
| `NestedPrefabGuid` | `PrefabNestedInstance` | `string NestedPrefabGuid` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 107 |
| `NewScene` | `LevelEditorCore` | `void NewScene(string name = "Untitled")` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2295 |
| `NewValue` | `ChangeRecord` | `string NewValue` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 226 |
| `NoiseOctaves` | `LandscapeTool` | `int NoiseOctaves` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 829 |
| `NoiseScale` | `LandscapeTool` | `float NoiseScale` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 827 |
| `NoiseStrength` | `LandscapeTool` | `float NoiseStrength` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 828 |
| `NoiseType` | `NoiseBrushMode` | `TerrainNoiseType NoiseType` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 474 |
| `NormalMap` | `TerrainData` | `Vector3[] NormalMap` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 38 |
| `NormalTexturePath` | `TerrainLayer` | `string NormalTexturePath` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 249 |
| `NotifyExpandChanged` | `OutlinerSync` | `void NotifyExpandChanged(Guid id, bool expanded)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 669 |
| `NotifyPropertyChanged` | `ComponentSelectionBridge` | `void NotifyPropertyChanged(Guid objectId, string propertyPath, object newValue)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 772 |
| `NotifySelectionChanged` | `OutlinerSync` | `void NotifySelectionChanged(List<Guid> selectedIds)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 651 |
| `ObjectCount` | `SceneSnapshot` | `int ObjectCount` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 135 |
| `ObjectId` | `ChangeRecord` | `Guid ObjectId` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 218 |
| `ObjectId` | `ObjectSnapshotRecord` | `Guid ObjectId` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 144 |
| `ObjectName` | `ChangeRecord` | `string ObjectName` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 216 |
| `Octaves` | `NoiseBrushMode` | `int Octaves` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 480 |
| `OldValue` | `ChangeRecord` | `string OldValue` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 224 |
| `OnActionExecuted` | `QuickActionsBar` | `event Action<QuickAction> OnActionExecuted` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 81 |
| `OnActivate` | `LevelEditorTool` | `virtual void OnActivate()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 472 |
| `OnActivate` | `TransformTool` | `override void OnActivate()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 621 |
| `OnActiveChanged` | `SelectionListManager` | `event Action<Guid> OnActiveChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 803 |
| `OnApplyTransform` | `TransformTool` | `event Action<TransformSubType, Vector3, Quaternion, Vector3>? OnApplyTransform` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 610 |
| `OnAssetDropped` | `DragDropManager` | `event Action<string, Vector3, Quaternion, Vector3>? OnAssetDropped` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1400 |
| `OnBatchStateChanged` | `ObjectVisibilityState` | `event Action OnBatchStateChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 556 |
| `OnBeforeExecute` | `CommandPalette` | `event Action<CommandEntry> OnBeforeExecute` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 348 |
| `OnBookmarksChanged` | `SceneBookmarkManager` | `event Action OnBookmarksChanged` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 87 |
| `OnBrushApply` | `LandscapeTool` | `event Action<LandscapeBrushOp, Vector3, float, float, float, BrushShape>? OnBrushApply` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 831 |
| `OnClick` | `QuickActionButton` | `event Action OnClick` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 62 |
| `OnClipboardChanged` | `LevelEditorClipboard` | `event Action? OnClipboardChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1832 |
| `OnCommandsChanged` | `CommandPalette` | `event Action OnCommandsChanged` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 339 |
| `OnConfigChanged` | `WorldStreamingGridEditor` | `event Action OnConfigChanged` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 541 |
| `OnDataChanged` | `TerrainData` | `event Action OnDataChanged` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 53 |
| `OnDeactivate` | `LevelEditorTool` | `virtual void OnDeactivate()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 473 |
| `OnDeactivate` | `TransformTool` | `override void OnDeactivate()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 627 |
| `OnDirtyChanged` | `LevelEditorCore` | `event Action<bool>? OnDirtyChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2057 |
| `OnDragBegin` | `DragDropManager` | `event Action<string, string>? OnDragBegin` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1396 |
| `OnDragEnd` | `DragDropManager` | `event Action? OnDragEnd` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1398 |
| `OnEnterEditMode` | `PrefabEditModeController` | `event Action<string> OnEnterEditMode` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 140 |
| `OnExecute` | `CommandEntry` | `event Action OnExecute` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 326 |
| `OnExpandStateChanged` | `OutlinerSync` | `event Action<Guid, bool> OnExpandStateChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 645 |
| `OnFilterChanged` | `SelectionFilter` | `event Action OnFilterChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 75 |
| `OnFoliageErase` | `FoliageTool` | `event Action<Vector3, float>? OnFoliageErase` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 864 |
| `OnFoliagePaint` | `FoliageTool` | `event Action<string, Vector3, float, float, float, float, bool, float>? OnFoliagePaint` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 863 |
| `OnGenerateRequested` | `HlodConfig` | `event Action OnGenerateRequested` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 89 |
| `OnHistoryNavigated` | `SelectionHistory` | `event Action<List<Guid>> OnHistoryNavigated` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 480 |
| `OnHoverChanged` | `EnhancedSelectionSystem` | `event Action<Guid> OnHoverChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 956 |
| `OnInspectorRequested` | `ComponentSelectionBridge` | `event Action<InspectorRequest> OnInspectorRequested` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 700 |
| `OnInvertSelection` | `SelectTool` | `event Action? OnInvertSelection` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 502 |
| `OnKeyEvent` | `LevelEditorTool` | `virtual void OnKeyEvent(EditorKeyEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 475 |
| `OnKeyEvent` | `SelectTool` | `override void OnKeyEvent(EditorKeyEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 555 |
| `OnKeyEvent` | `TransformTool` | `override void OnKeyEvent(EditorKeyEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 656 |
| `OnLayersChanged` | `DataLayerEditor` | `event Action OnLayersChanged` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 377 |
| `OnModeChanged` | `LevelEditorCore` | `event Action<LevelEditorMode, LevelEditorMode>? OnModeChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2055 |
| `OnMouseEvent` | `FoliageTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 868 |
| `OnMouseEvent` | `LandscapeTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 833 |
| `OnMouseEvent` | `LevelEditorTool` | `virtual void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 474 |
| `OnMouseEvent` | `PathTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 974 |
| `OnMouseEvent` | `PlaceTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 755 |
| `OnMouseEvent` | `SelectTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 506 |
| `OnMouseEvent` | `TransformTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 633 |
| `OnMouseEvent` | `TriggerTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 908 |
| `OnMouseEvent` | `VolumeTool` | `override void OnMouseEvent(EditorMouseEvent e)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 935 |
| `OnMultiObjectInspectRequested` | `ComponentSelectionBridge` | `event Action<List<Guid>> OnMultiObjectInspectRequested` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 704 |
| `OnNodeExpandChanged` | `HierarchyTreeManager` | `event Action<Guid, bool>? OnNodeExpandChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1122 |
| `OnOutlinerSelectRequested` | `OutlinerSync` | `event Action<List<Guid>, SelectionMode> OnOutlinerSelectRequested` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 643 |
| `OnOutlinerSelectionChanged` | `OutlinerSync` | `event Action<List<Guid>> OnOutlinerSelectionChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 641 |
| `OnPathChanged` | `PathTool` | `event Action<List<PathPoint>, bool, int>? OnPathChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 971 |
| `OnPieStateChanged` | `LevelEditorCore` | `event Action<PieState, PieState>? OnPieStateChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2059 |
| `OnPlaceRequest` | `PlaceTool` | `event Action<string, Vector3, Quaternion, Vector3>? OnPlaceRequest` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 750 |
| `OnPointSelected` | `PathTool` | `event Action<int>? OnPointSelected` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 972 |
| `OnPreferencesChanged` | `EditorPreferences` | `event Action? OnPreferencesChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1731 |
| `OnPropagationComplete` | `PrefabUpdatePropagator` | `event Action<string, int> OnPropagationComplete` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 198 |
| `OnPropertyValueChanged` | `ComponentSelectionBridge` | `event Action<Guid, string, object> OnPropertyValueChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 702 |
| `OnRenameRequest` | `HierarchyTreeManager` | `event Action<Guid, string>? OnRenameRequest` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1120 |
| `OnRenderOverlay` | `LevelEditorTool` | `virtual void OnRenderOverlay(ToolRenderContext ctx)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 477 |
| `OnScatterRequest` | `PlaceTool` | `event Action<string, Vector3, float, float, float, float>? OnScatterRequest` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 751 |
| `OnSceneModified` | `SceneEditor` | `event Action OnSceneModified` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 43 |
| `OnSelectByType` | `SelectTool` | `event Action<string>? OnSelectByType` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 501 |
| `OnSelectionChanged` | `ComponentSelectionBridge` | `void OnSelectionChanged(List<Guid> newSelection, Guid activeId)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 712 |
| `OnSelectionChanged` | `EnhancedSelectionSystem` | `event Action<List<Guid>> OnSelectionChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 954 |
| `OnSelectionChanged` | `SelectTool` | `event Action<List<Guid>, bool>? OnSelectionChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 500 |
| `OnSelectionChanged` | `SelectionListManager` | `event Action<IReadOnlyList<Guid>> OnSelectionChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 801 |
| `OnSelectionRequest` | `HierarchyTreeManager` | `event Action<List<Guid>, bool>? OnSelectionRequest` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1118 |
| `OnSnapModeChanged` | `GridSnappingSystem` | `event Action<SnapMode, SnapMode> OnSnapModeChanged` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 233 |
| `OnSnapshotsChanged` | `SceneSnapshotManager` | `event Action OnSnapshotsChanged` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 161 |
| `OnStackChanged` | `SceneUndoStack` | `event Action OnStackChanged` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 369 |
| `OnStateChanged` | `LevelEditorPieStateMachine` | `event Action<PieState, PieState>? OnStateChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1496 |
| `OnStateChanged` | `LevelEditorUndoSystem` | `event Action? OnStateChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 312 |
| `OnStateChanged` | `ObjectVisibilityState` | `event Action<Guid, bool, bool> OnStateChanged` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 554 |
| `OnStateChanged` | `PrefabWorkflowManager` | `event Action OnStateChanged` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 420 |
| `OnToolChanged` | `ToolbarManager` | `event Action<LevelEditorMode, LevelEditorMode>? OnToolChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1940 |
| `OnTransformBegin` | `TransformTool` | `event Action? OnTransformBegin` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 611 |
| `OnTransformEnd` | `TransformTool` | `event Action? OnTransformEnd` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 612 |
| `OnTreeChanged` | `HierarchyTreeManager` | `event Action? OnTreeChanged` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1116 |
| `OnTriggerCreate` | `TriggerTool` | `event Action<TriggerShape, Vector3, Vector3, float, float, float, List<Vector2>, float, string>? OnTriggerCreate` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 906 |
| `OnUpdate` | `LevelEditorTool` | `virtual void OnUpdate(float dt)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 476 |
| `OnVolumeCreate` | `VolumeTool` | `event Action<VolumeType, Vector3, Vector3, bool, float, float>? OnVolumeCreate` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 933 |
| `OnVolumesChanged` | `StreamingVolumeEditor` | `event Action OnVolumesChanged` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 237 |
| `Open` | `CommandPalette` | `void Open()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 395 |
| `OriginalValue` | `PrefabOverrideEntry` | `string OriginalValue` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 92 |
| `OutlineColor` | `SelectionHighlight` | `Vector3 OutlineColor` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 248 |
| `OutlineRenderer` | `EnhancedSelectionSystem` | `readonly OutlineRenderer? OutlineRenderer` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 946 |
| `OutlineRenderer` | `OutlineRenderer` | `OutlineRenderer(RHIDevice device)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 319 |
| `OutlineWidth` | `EditorPreferences` | `float OutlineWidth` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1684 |
| `OutlineWidth` | `SelectionHighlight` | `float OutlineWidth` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 250 |
| `OutlinerSplitRatio` | `EditorPreferences` | `float OutlinerSplitRatio` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1701 |
| `OverlayOpacity` | `SelectionHighlight` | `float OverlayOpacity` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 265 |
| `OverrideLoadRadius` | `StreamingVolume` | `float OverrideLoadRadius` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 195 |
| `OverrideValue` | `PrefabOverrideEntry` | `string OverrideValue` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 94 |
| `Pack` | `PackMode` | `static string Pack(` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 348 |
| `PaintValue` | `PaintBrushMode` | `byte PaintValue` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 450 |
| `Parent` | `HierarchyNode` | `HierarchyNode? Parent` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1020 |
| `ParentPath` | `PrefabNestedInstance` | `string ParentPath` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 109 |
| `ParentPrefabGuid` | `PrefabVariant` | `string ParentPrefabGuid` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 291 |
| `PassesSceneObject` | `SelectionFilter` | `bool PassesSceneObject(SceneObject obj, ObjectVisibilityState vis)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 107 |
| `Paste` | `LevelEditorClipboard` | `List<SceneObject> Paste(Vector3? position = null)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1866 |
| `Paste` | `LevelEditorCore` | `void Paste()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2238 |
| `PathType` | `PathTool` | `PathType PathType` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 962 |
| `Pause` | `LevelEditorPieStateMachine` | `void Pause()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1532 |
| `Persistence` | `NoiseBrushMode` | `float Persistence` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 482 |
| `PhysicsDownsample` | `TerrainComponent` | `int PhysicsDownsample` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 176 |
| `PhysicsEnabled` | `TerrainComponent` | `bool PhysicsEnabled` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 174 |
| `Pie` | `LevelEditorCore` | `readonly LevelEditorPieStateMachine Pie` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2038 |
| `PlacedCount` | `PlaceTool` | `int PlacedCount` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 746 |
| `PlaneNormal` | `GridSettings` | `Vector3 PlaneNormal` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 70 |
| `Play` | `LevelEditorPieStateMachine` | `void Play()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1521 |
| `PlayTime` | `LevelEditorPieStateMachine` | `float PlayTime` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1503 |
| `PointInPolygon` | `EnhancedSelectionSystem` | `static bool PointInPolygon(Vector2 point, List<Vector2> polygon)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1298 |
| `PolygonHeight` | `TriggerTool` | `float PolygonHeight` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 903 |
| `Pos` | `LevelEditorPieStateMachine` | `float[]? Pos` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1602 |
| `PosZ` | `ObjectSnapshotRecord` | `float PosX, PosY, PosZ` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 146 |
| `Position` | `PathPoint` | `Vector3 Position` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 950 |
| `Position` | `PrefabInstance` | `Vector3 Position` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 43 |
| `Position` | `StreamingVolume` | `Vector3 Position` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 185 |
| `Position` | `TerrainComponent` | `Vector3 Position` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 156 |
| `PositionSnapEnabled` | `GridSnappingSystem` | `bool PositionSnapEnabled` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 217 |
| `PreciseRotation` | `TransformTool` | `Vector3 PreciseRotation = Vector3.Zero` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 598 |
| `PreciseScale` | `TransformTool` | `Vector3 PreciseScale = Vector3.One` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 599 |
| `PreciseTranslation` | `TransformTool` | `Vector3 PreciseTranslation = Vector3.Zero` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 597 |
| `PreferencesFilePath` | `EditorPreferences` | `string PreferencesFilePath` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1728 |
| `PrimaryLineColor` | `GridSettings` | `Vector3 PrimaryLineColor` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 59 |
| `PrimarySize` | `GridSettings` | `float PrimarySize` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 42 |
| `Priority` | `StreamingVolume` | `float Priority` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 189 |
| `Priority` | `VolumeTool` | `float Priority` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 931 |
| `PropagateChanges` | `PrefabUpdatePropagator` | `int PropagateChanges(string prefabGuid)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 228 |
| `Propagator` | `PrefabWorkflowManager` | `PrefabUpdatePropagator Propagator` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 412 |
| `PropertyChangeUndoAction` | `PropertyChangeUndoAction` | `PropertyChangeUndoAction(object target, string propertyPath, string oldValue, string newValue)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 655 |
| `PropertyPath` | `ChangeRecord` | `string PropertyPath` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 222 |
| `PropertyPath` | `InspectorRequest` | `string? PropertyPath` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 687 |
| `PropertyPath` | `PrefabOverrideEntry` | `string PropertyPath` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 90 |
| `PulseFrequency` | `SelectionHighlight` | `float PulseFrequency` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 252 |
| `QuickActionButton` | `QuickActionButton` | `QuickActionButton(QuickAction action, string label)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 64 |
| `Radius` | `TerrainBrush` | `float Radius` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 289 |
| `RandomRotation` | `PlaceTool` | `bool RandomRotation` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 738 |
| `RandomRotationRange` | `FoliageTool` | `float RandomRotationRange` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 855 |
| `RandomRotationRange` | `PlaceTool` | `float RandomRotationRange` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 739 |
| `RandomScaleMax` | `FoliageTool` | `float RandomScaleMax` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 857 |
| `RandomScaleMin` | `FoliageTool` | `float RandomScaleMin` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 856 |
| `RebuildFromScene` | `HierarchyTreeManager` | `void RebuildFromScene()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1133 |
| `RecalculateNormals` | `TerrainData` | `void RecalculateNormals()` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 111 |
| `RecordEditOverride` | `PrefabEditModeController` | `void RecordEditOverride(string path, string original, string overrideValue)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 174 |
| `RecordSelection` | `SelectionHistory` | `void RecordSelection(List<Guid> selectedIds)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 483 |
| `Redo` | `CompoundUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 505 |
| `Redo` | `CreateUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 623 |
| `Redo` | `DeleteUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 643 |
| `Redo` | `GroupUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 699 |
| `Redo` | `LevelEditorCore` | `bool Redo()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2211 |
| `Redo` | `LevelEditorUndoSystem` | `bool Redo()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 346 |
| `Redo` | `MoveUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 532 |
| `Redo` | `PropertyChangeUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 665 |
| `Redo` | `ReparentUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 742 |
| `Redo` | `RotateUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 561 |
| `Redo` | `ScaleUndoAction` | `void Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 590 |
| `Redo` | `SceneUndoStack` | `bool Redo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 400 |
| `RedoCount` | `LevelEditorUndoSystem` | `int RedoCount` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 299 |
| `RedoCount` | `SceneUndoStack` | `int RedoCount` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 366 |
| `RedoDescription` | `LevelEditorUndoSystem` | `string RedoDescription` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 307 |
| `RegisterCommand` | `CommandPalette` | `void RegisterCommand(CommandEntry command)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 351 |
| `RegisterInstance` | `PrefabUpdatePropagator` | `void RegisterInstance(PrefabInstance instance)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 201 |
| `RegisterInstance` | `PrefabWorkflowManager` | `void RegisterInstance(PrefabInstance instance)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 423 |
| `RegisterTool` | `ToolbarManager` | `void RegisterTool(LevelEditorTool tool)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1942 |
| `Remove` | `SceneBookmarkManager` | `bool Remove(Guid id)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 105 |
| `Remove` | `SceneSnapshotManager` | `bool Remove(Guid id)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 178 |
| `Remove` | `StreamingVolumeEditor` | `bool Remove(Guid id)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 253 |
| `RemoveActorFromLayer` | `DataLayerEditor` | `void RemoveActorFromLayer(Guid layerId, int actorId)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 432 |
| `RemoveChild` | `HierarchyNode` | `bool RemoveChild(HierarchyNode child)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1046 |
| `RemoveFromSelection` | `SelectionListManager` | `void RemoveFromSelection(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 868 |
| `RemoveLayer` | `DataLayerEditor` | `bool RemoveLayer(Guid id)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 389 |
| `RemoveLayer` | `TerrainComponent` | `bool RemoveLayer(int index)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 200 |
| `RemoveObject` | `HierarchyTreeManager` | `bool RemoveObject(Guid id)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1171 |
| `RemoveOverride` | `PrefabInstance` | `bool RemoveOverride(string propertyPath)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 66 |
| `RemoveType` | `SelectionFilter` | `void RemoveType(string typeName)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 135 |
| `Render` | `OutlineRenderer` | `void Render(RHICommandList cmd, RHITexture sceneColor, float time)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 340 |
| `RenderHighlights` | `EnhancedSelectionSystem` | `void RenderHighlights(RHICommandList cmd, RHITexture sceneColor, float time)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1197 |
| `RenderOverlay` | `ToolbarManager` | `void RenderOverlay(ToolRenderContext ctx)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1991 |
| `Renderer` | `GridSnappingSystem` | `GridRenderer Renderer` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 227 |
| `ReparentUndoAction` | `ReparentUndoAction` | `ReparentUndoAction(Assets.SceneObject child, Assets.SceneObject newParent)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 715 |
| `RequestGenerate` | `HlodConfig` | `void RequestGenerate()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 92 |
| `RequestRename` | `HierarchyTreeManager` | `void RequestRename(Guid id, string newName)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1258 |
| `RequestSelectByType` | `SelectTool` | `void RequestSelectByType(string typeName)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 568 |
| `RequestSelection` | `HierarchyTreeManager` | `void RequestSelection(Guid id, bool additive)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1252 |
| `RequestSelection` | `OutlinerSync` | `void RequestSelection(List<Guid> ids, SelectionMode mode)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 660 |
| `ResetAccumulated` | `TransformTool` | `void ResetAccumulated()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 686 |
| `ResetCount` | `PlaceTool` | `void ResetCount()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 797 |
| `Resize` | `EnhancedSelectionSystem` | `void Resize(int width, int height)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1218 |
| `Resize` | `OutlineRenderer` | `void Resize(int width, int height)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 325 |
| `Resume` | `LevelEditorPieStateMachine` | `void Resume()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1539 |
| `RollbackTransaction` | `LevelEditorCore` | `void RollbackTransaction()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2197 |
| `RollbackTransaction` | `LevelEditorUndoSystem` | `void RollbackTransaction()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 396 |
| `RollbackTransaction` | `SceneUndoStack` | `void RollbackTransaction()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 445 |
| `Roots` | `HierarchyTreeManager` | `IReadOnlyList<HierarchyNode> Roots` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1124 |
| `Rot` | `LevelEditorPieStateMachine` | `float[]? Rot` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1603 |
| `RotW` | `ObjectSnapshotRecord` | `float RotX, RotY, RotZ, RotW` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 147 |
| `RotateUndoAction` | `RotateUndoAction` | `RotateUndoAction(object target, Quaternion before, Quaternion after)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 552 |
| `Rotation` | `PrefabInstance` | `Quaternion Rotation` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 45 |
| `Rotation` | `TerrainComponent` | `Quaternion Rotation` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 158 |
| `RotationSnapEnabled` | `GridSnappingSystem` | `bool RotationSnapEnabled` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 219 |
| `RotationStep` | `GridSettings` | `float RotationStep` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 47 |
| `Roughness` | `LevelEditorPieStateMachine` | `float Roughness` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1608 |
| `Roughness` | `TerrainLayer` | `float Roughness` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 265 |
| `RoughnessTexturePath` | `TerrainLayer` | `string RoughnessTexturePath` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 251 |
| `SavePreferences` | `LevelEditorCore` | `void SavePreferences()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2376 |
| `SaveScene` | `LevelEditorCore` | `bool SaveScene()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2320 |
| `SaveSceneAs` | `LevelEditorCore` | `bool SaveSceneAs(string path)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2334 |
| `SaveToFile` | `EditorPreferences` | `bool SaveToFile(string? path = null)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1740 |
| `Scale` | `PrefabInstance` | `Vector3 Scale` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 47 |
| `ScaleSnapEnabled` | `GridSnappingSystem` | `bool ScaleSnapEnabled` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 221 |
| `ScaleStep` | `GridSettings` | `float ScaleStep` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 49 |
| `ScaleUndoAction` | `ScaleUndoAction` | `ScaleUndoAction(object target, Vector3 before, Vector3 after)` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 581 |
| `ScaleVariance` | `PlaceTool` | `float ScaleVariance` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 744 |
| `ScatterDensity` | `PlaceTool` | `float ScatterDensity` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 743 |
| `ScatterRadius` | `PlaceTool` | `float ScatterRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 742 |
| `SceneName` | `SceneEditor` | `string SceneName` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 33 |
| `SceneObject` | `HierarchyNode` | `SceneObject? SceneObject` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1018 |
| `Scl` | `LevelEditorPieStateMachine` | `float[]? Scl` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1604 |
| `SclZ` | `ObjectSnapshotRecord` | `float SclX, SclY, SclZ` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 148 |
| `ScreenPosition` | `DragDropEventArgs` | `Vector2 ScreenPosition` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 267 |
| `ScreenPosition` | `EditorMouseEvent` | `Vector2 ScreenPosition` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 232 |
| `ScreenshotPath` | `SceneBookmark` | `string ScreenshotPath` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 71 |
| `Search` | `CommandPalette` | `List<CommandEntry> Search(string query)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 358 |
| `SearchFilter` | `HierarchyTreeManager` | `string SearchFilter` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1109 |
| `SearchQuery` | `CommandPalette` | `string SearchQuery` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 345 |
| `Select` | `EnhancedSelectionSystem` | `void Select(SelectionMode mode, List<Guid> candidateIds)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1014 |
| `SelectAdd` | `EnhancedSelectionSystem` | `void SelectAdd(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1066 |
| `SelectAll` | `EnhancedSelectionSystem` | `void SelectAll()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1085 |
| `SelectAll` | `LevelEditorCore` | `void SelectAll()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2285 |
| `SelectByLayer` | `EnhancedSelectionSystem` | `void SelectByLayer(int layerIndex)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1121 |
| `SelectByNamePattern` | `EnhancedSelectionSystem` | `void SelectByNamePattern(string pattern)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1133 |
| `SelectByType` | `EnhancedSelectionSystem` | `void SelectByType(string typeName)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1109 |
| `SelectSingle` | `EnhancedSelectionSystem` | `void SelectSingle(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1059 |
| `SelectToggle` | `EnhancedSelectionSystem` | `void SelectToggle(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1073 |
| `SelectedIds` | `EnhancedSelectionSystem` | `IReadOnlyList<Guid> SelectedIds` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 982 |
| `SelectedPointIndex` | `PathTool` | `int SelectedPointIndex` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 969 |
| `SelectedTypeIndex` | `FoliageTool` | `int SelectedTypeIndex` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 861 |
| `SelectionCount` | `EnhancedSelectionSystem` | `int SelectionCount` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 976 |
| `SelectionListManager` | `SelectionListManager` | `SelectionListManager(AssetDatabase assets)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 805 |
| `SerializedData` | `SceneSnapshot` | `string SerializedData` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 133 |
| `SetHeight` | `TerrainData` | `void SetHeight(int x, int y, float value)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 69 |
| `SetHole` | `TerrainData` | `void SetHole(int x, int y, bool isHole)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 88 |
| `SetLayerLoaded` | `DataLayerEditor` | `void SetLayerLoaded(Guid id, bool loaded)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 399 |
| `SetParent` | `HierarchyTreeManager` | `bool SetParent(Guid childId, Guid? newParentId)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1184 |
| `SetSelection` | `SelectionListManager` | `void SetSelection(List<Guid> ids)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 830 |
| `SetSnapMode` | `GridSnappingSystem` | `void SetSnapMode(SnapMode mode)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 245 |
| `Settings` | `GridSnappingSystem` | `GridSettings Settings` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 224 |
| `Settings` | `GridWorkspace` | `GridSettings Settings` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 194 |
| `Shape` | `LandscapeTool` | `BrushShape Shape` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 824 |
| `Shape` | `TerrainBrush` | `BrushShape Shape` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 286 |
| `Shape` | `TriggerTool` | `TriggerShape Shape` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 897 |
| `Shift` | `EditorMouseEvent` | `bool Shift` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 239 |
| `Shortcut` | `CommandEntry` | `string Shortcut` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 322 |
| `Shortcut` | `QuickActionButton` | `string Shortcut` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 55 |
| `ShortcutKey` | `LevelEditorTool` | `virtual string? ShortcutKey` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 466 |
| `ShortcutKey` | `PlaceTool` | `override string ShortcutKey` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 734 |
| `ShortcutKey` | `SelectTool` | `override string ShortcutKey` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 489 |
| `Show` | `ObjectVisibilityState` | `void Show(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 577 |
| `ShowAll` | `ObjectVisibilityState` | `void ShowAll()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 605 |
| `ShowAxes` | `GridSettings` | `bool ShowAxes` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 56 |
| `ShowBounds` | `SelectionHighlight` | `bool ShowBounds` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 268 |
| `ShowConnections` | `PathTool` | `bool ShowConnections` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 967 |
| `ShowContentStats` | `PartitionCellVisualization` | `bool ShowContentStats` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 116 |
| `ShowGizmo` | `EditorPreferences` | `bool ShowGizmo` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1686 |
| `ShowGizmo` | `SelectionHighlight` | `bool ShowGizmo` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 270 |
| `ShowGrid` | `EditorPreferences` | `bool ShowGrid` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1667 |
| `ShowGridLines` | `PartitionCellVisualization` | `bool ShowGridLines` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 112 |
| `ShowHiddenObjects` | `HierarchyTreeManager` | `bool ShowHiddenObjects` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1113 |
| `ShowLoadStateColors` | `PartitionCellVisualization` | `bool ShowLoadStateColors` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 114 |
| `ShowNormals` | `PathTool` | `bool ShowNormals` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 968 |
| `ShowPIEOverlay` | `EditorPreferences` | `bool ShowPIEOverlay` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1692 |
| `ShowPrimaryGrid` | `GridSettings` | `bool ShowPrimaryGrid` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 52 |
| `ShowSelectionBounds` | `EditorPreferences` | `bool ShowSelectionBounds` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1685 |
| `ShowSubGrid` | `GridSettings` | `bool ShowSubGrid` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 54 |
| `ShowWireframeOverlay` | `SelectionHighlight` | `bool ShowWireframeOverlay` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 272 |
| `ShowWorldAxes` | `EditorPreferences` | `bool ShowWorldAxes` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1668 |
| `SimplificationRatio` | `HlodConfig` | `float SimplificationRatio` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 83 |
| `Size` | `WorldBoundary` | `Vector3 Size` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 472 |
| `SnapAngleValue` | `EditorPreferences` | `float SnapAngleValue` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1671 |
| `SnapEnabled` | `PlaceTool` | `bool SnapEnabled` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 748 |
| `SnapPosition` | `GridSnappingSystem` | `Vector3 SnapPosition(Vector3 position, IReadOnlyList<Vector3> vertices = null)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 346 |
| `SnapRotation` | `GridSnappingSystem` | `Quaternion SnapRotation(Quaternion rotation)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 321 |
| `SnapScale` | `GridSnappingSystem` | `Vector3 SnapScale(Vector3 scale)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 335 |
| `SnapScaleValue` | `EditorPreferences` | `float SnapScaleValue` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1672 |
| `SnapToGrid` | `EditorPreferences` | `bool SnapToGrid` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1669 |
| `SnapToGrid` | `GridSnappingSystem` | `Vector3 SnapToGrid(Vector3 position)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 270 |
| `SnapToGrid` | `TransformTool` | `Vector3 SnapToGrid(Vector3 value)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 694 |
| `SnapToGridSize` | `PlaceTool` | `float SnapToGridSize` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 747 |
| `SnapToGround` | `FoliageTool` | `bool SnapToGround` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 858 |
| `SnapToGround` | `TransformAlignTools` | `static Vector3 SnapToGround(Vector3 position, float groundY = 0f)` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 252 |
| `SnapToIncrement` | `GridSnappingSystem` | `Vector3 SnapToIncrement(Vector3 position)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 281 |
| `SnapToSurface` | `GridSnappingSystem` | `Vector3 SnapToSurface(Vector3 position, Vector3 surfaceNormal, float offset = 0f)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 292 |
| `SnapToVertex` | `GridSnappingSystem` | `Vector3 SnapToVertex(Vector3 position, IReadOnlyList<Vector3> vertices, float threshold = 1f)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 301 |
| `SnapValue` | `EditorPreferences` | `float SnapValue` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1670 |
| `SnapValue` | `TransformTool` | `float SnapValue` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 607 |
| `SnapshotA` | `SceneDiff` | `SceneSnapshot SnapshotA` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 235 |
| `SnapshotB` | `SceneDiff` | `SceneSnapshot SnapshotB` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 237 |
| `Snapshots` | `SceneEditor` | `SceneSnapshotManager Snapshots` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 38 |
| `SoftClamp` | `WorldBoundary` | `bool SoftClamp` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 467 |
| `SortMode` | `HierarchyTreeManager` | `HierarchySortMode SortMode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1111 |
| `SourcePrefabGuid` | `PrefabInstance` | `string SourcePrefabGuid` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 31 |
| `SourcePrefabPath` | `PrefabInstance` | `string SourcePrefabPath` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 33 |
| `Space` | `TransformTool` | `CoordinateSpace Space` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 592 |
| `SphereRadius` | `TriggerTool` | `float SphereRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 899 |
| `SphereRadius` | `VolumeTool` | `float SphereRadius` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 930 |
| `SplineResolution` | `PathTool` | `int SplineResolution` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 965 |
| `SplineTension` | `PathTool` | `float SplineTension` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 966 |
| `State` | `HierarchyNode` | `HierarchyNodeState State = HierarchyNodeState.Collapsed` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1024 |
| `State` | `LevelEditorPieStateMachine` | `PieState State` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1495 |
| `StepFrame` | `LevelEditorPieStateMachine` | `void StepFrame()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1546 |
| `Stop` | `LevelEditorPieStateMachine` | `void Stop()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1554 |
| `StreamingVolumeEditor` | `WorldStreamingGridEditor` | `StreamingVolumeEditor StreamingVolumeEditor` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 532 |
| `Strength` | `TerrainBrush` | `float Strength` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 291 |
| `SubLineColor` | `GridSettings` | `Vector3 SubLineColor` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 61 |
| `SubMode` | `SelectTool` | `SelectSubMode SubMode` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 492 |
| `SubOp` | `SculptBrushMode` | `SculptSubOp SubOp` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 400 |
| `SubType` | `TransformTool` | `TransformSubType SubType` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 591 |
| `Subdivide` | `TerrainLodNode` | `void Subdivide()` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 724 |
| `SubdivisionSize` | `GridSettings` | `float SubdivisionSize` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 44 |
| `SubdivisionsPerPrimary` | `GridSettings` | `int SubdivisionsPerPrimary` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 73 |
| `SurfaceOffset` | `PlaceTool` | `float SurfaceOffset` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 741 |
| `SwitchByShortcut` | `ToolbarManager` | `bool SwitchByShortcut(string key)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1964 |
| `SwitchTo` | `ToolbarManager` | `bool SwitchTo(LevelEditorMode mode)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1950 |
| `SwitchWorkspace` | `GridSnappingSystem` | `bool SwitchWorkspace(string name)` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 369 |
| `TargetId` | `InspectorRequest` | `Guid TargetId` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 683 |
| `TargetLayer` | `LandscapeTool` | `int TargetLayer` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 825 |
| `TargetLayerIndex` | `PaintBrushMode` | `int TargetLayerIndex` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 448 |
| `Technique` | `SelectionHighlight` | `OutlineTechnique Technique` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 245 |
| `TerrainBrushPreview` | `TerrainBrushPreview` | `TerrainBrushPreview(TerrainBrush brush)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 686 |
| `TerrainComponent` | `TerrainComponent` | `TerrainComponent(TerrainData data)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 181 |
| `TerrainData` | `TerrainData` | `TerrainData(int width, int height)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 55 |
| `TerrainLayer` | `TerrainLayer` | `TerrainLayer(string name, int index)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 271 |
| `TerrainLodNode` | `TerrainLodNode` | `TerrainLodNode(int level, (int, int) index)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 717 |
| `ThemeName` | `EditorPreferences` | `string ThemeName` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1699 |
| `TileIndex` | `TerrainLodNode` | `(int X, int Z) TileIndex` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 709 |
| `TilingX` | `TerrainLayer` | `float TilingX` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 254 |
| `TilingY` | `TerrainLayer` | `float TilingY` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 256 |
| `ToStreamingOptions` | `WorldStreamingGridEditorConfig` | `StreamingOptions ToStreamingOptions()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 47 |
| `ToXZ` | `LevelEditorVectorExtensions` | `static Vector3 ToXZ(this Vector2 v)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 277 |
| `ToggleExpand` | `HierarchyTreeManager` | `void ToggleExpand(Guid id)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1227 |
| `ToggleHide` | `ObjectVisibilityState` | `void ToggleHide(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 589 |
| `ToggleLayerVisibility` | `DataLayerEditor` | `void ToggleLayerVisibility(Guid id)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 410 |
| `ToggleLock` | `ObjectVisibilityState` | `void ToggleLock(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 583 |
| `TogglePie` | `LevelEditorCore` | `void TogglePie()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2362 |
| `ToggleSelection` | `SelectionListManager` | `void ToggleSelection(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 879 |
| `Tooltip` | `LandscapeTool` | `override string Tooltip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 818 |
| `Tooltip` | `LevelEditorTool` | `virtual string Tooltip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 468 |
| `Tooltip` | `PlaceTool` | `override string Tooltip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 735 |
| `Tooltip` | `QuickActionButton` | `string Tooltip` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 53 |
| `Tooltip` | `SelectTool` | `override string Tooltip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 490 |
| `Tooltip` | `TransformTool` | `override string Tooltip` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 589 |
| `Type` | `ChangeRecord` | `ChangeType Type` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 214 |
| `UILayerOpacity` | `EditorPreferences` | `float UILayerOpacity` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1700 |
| `Undo` | `CompositeEditorCommand` | `void Undo()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 440 |
| `Undo` | `CompositeEditorCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 449 |
| `Undo` | `CompoundUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 499 |
| `Undo` | `CreateUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 622 |
| `Undo` | `DeleteUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 642 |
| `Undo` | `GroupUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 693 |
| `Undo` | `LevelEditorCore` | `bool Undo()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2203 |
| `Undo` | `LevelEditorUndoSystem` | `bool Undo()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 335 |
| `Undo` | `MoveUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 531 |
| `Undo` | `PropertyChangeUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 664 |
| `Undo` | `ReparentUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 732 |
| `Undo` | `RotateUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 560 |
| `Undo` | `ScaleUndoAction` | `void Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 589 |
| `Undo` | `SceneUndoStack` | `bool Undo()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 389 |
| `UndoCount` | `LevelEditorUndoSystem` | `int UndoCount` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 297 |
| `UndoCount` | `SceneUndoStack` | `int UndoCount` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 364 |
| `UndoDescription` | `LevelEditorUndoSystem` | `string UndoDescription` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 305 |
| `UndoStack` | `SceneEditor` | `SceneUndoStack UndoStack` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 40 |
| `UnloadColor` | `LoadRangeDebugVisualizer` | `Vector3 UnloadColor` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 298 |
| `UnloadRadius` | `WorldStreamingGridEditorConfig` | `int UnloadRadius` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 33 |
| `UnloadRadiusWorld` | `LoadRangeDebugVisualizer` | `float UnloadRadiusWorld` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 293 |
| `Unlock` | `ObjectVisibilityState` | `void Unlock(Guid id)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 565 |
| `UnlockAll` | `ObjectVisibilityState` | `void UnlockAll()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 612 |
| `Unpack` | `UnpackMode` | `static bool Unpack(` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 381 |
| `UnregisterInstance` | `PrefabUpdatePropagator` | `void UnregisterInstance(Guid instanceId)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 210 |
| `UnregisterInstance` | `PrefabWorkflowManager` | `void UnregisterInstance(Guid instanceId)` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 432 |
| `Update` | `LevelEditorCore` | `void Update(float dt)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2099 |
| `Update` | `LevelEditorPieStateMachine` | `void Update(float dt)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1563 |
| `Update` | `ToolbarManager` | `void Update(float dt)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1986 |
| `Update` | `WorldStreamingGridEditor` | `void Update(float dt)` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 552 |
| `UpdateDragPosition` | `DragDropManager` | `void UpdateDragPosition(Vector2 screenPos, Vector3 worldPos)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1431 |
| `UpdateHover` | `EnhancedSelectionSystem` | `void UpdateHover(Guid hoveredId)` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1150 |
| `UpdatePoint` | `PathTool` | `void UpdatePoint(int index, Vector3 position)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1002 |
| `UpdatePosition` | `TerrainBrushPreview` | `void UpdatePosition(Vector3 worldPos, bool isValid)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 692 |
| `UsePreciseInput` | `TransformTool` | `bool UsePreciseInput` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 600 |
| `UseSnapping` | `TransformTool` | `bool UseSnapping` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 608 |
| `UseSphere` | `VolumeTool` | `bool UseSphere` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 929 |
| `Viewpoint` | `LoadRangeDebugVisualizer` | `Vector3 Viewpoint` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 288 |
| `ViewportSize` | `ToolRenderContext` | `Vector2 ViewportSize` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 256 |
| `Visible` | `LoadRangeDebugVisualizer` | `bool Visible` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 285 |
| `Visible` | `TerrainBrushPreview` | `bool Visible` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 646 |
| `VolumeKind` | `VolumeTool` | `VolumeType VolumeKind` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 927 |
| `VolumeSize` | `VolumeTool` | `Vector3 VolumeSize` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 928 |
| `WheelDelta` | `EditorMouseEvent` | `float WheelDelta` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 237 |
| `Width` | `TerrainData` | `int Width` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 29 |
| `WorldPosition` | `DragDropEventArgs` | `Vector3 WorldPosition` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 268 |
| `WorldPosition` | `EditorMouseEvent` | `Vector2 WorldPosition` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 233 |
| `WorldPosition` | `TerrainBrushPreview` | `Vector3 WorldPosition` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 649 |
| `WorldSizeX` | `TerrainData` | `float WorldSizeX` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 43 |
| `WorldSizeZ` | `TerrainData` | `float WorldSizeZ` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 45 |
| `WorldToHeightmap` | `TerrainData` | `(int X, int Y) WorldToHeightmap(float worldX, float worldZ)` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 95 |
| `bool` | `PrefabEditModeController` | `event Action<bool> OnExitEditMode; // bool = applied` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 142 |
| `getLayer` | `SelectionFilter` | `bool Passes<T>(T obj, Func<T, string> getTypeName, Func<T, int> getLayer,` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 78 |
| `new` | `ComponentSelectionBridge` | `readonly List<Guid> SelectedIds = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 709 |
| `new` | `DataLayer` | `readonly List<int> ActorIds = new()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 358 |
| `new` | `DataLayerEditor` | `readonly List<DataLayer> Layers = new()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 374 |
| `new` | `DragDropManager` | `static readonly HashSet<string> SupportedAssetTypes = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1408 |
| `new` | `EnhancedSelectionSystem` | `readonly SelectionFilter Filter = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 944 |
| `new` | `EnhancedSelectionSystem` | `readonly SelectionHighlight Highlight = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 945 |
| `new` | `EnhancedSelectionSystem` | `readonly SelectionHistory History = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 947 |
| `new` | `EnhancedSelectionSystem` | `readonly ObjectVisibilityState Visibility = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 948 |
| `new` | `EnhancedSelectionSystem` | `readonly OutlinerSync OutlinerSync = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 949 |
| `new` | `EnhancedSelectionSystem` | `readonly ComponentSelectionBridge ComponentBridge = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 950 |
| `new` | `FoliageTool` | `readonly List<string> FoliageTypes = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 860 |
| `new` | `GridSnappingSystem` | `readonly List<GridWorkspace> Workspaces = new()` | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 230 |
| `new` | `HierarchyNode` | `readonly List<HierarchyNode> Children = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1022 |
| `new` | `LevelEditorCore` | `readonly LevelEditorUndoSystem UndoSystem = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2034 |
| `new` | `LevelEditorCore` | `readonly EditorPreferences Preferences = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2039 |
| `new` | `LevelEditorCore` | `readonly ToolbarManager Toolbar = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2040 |
| `new` | `OutlineRenderer` | `readonly List<Guid> SelectedIds = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 309 |
| `new` | `PartitionCellVisualization` | `static readonly Dictionary<CellState, Vector3> StateColors = new()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 121 |
| `new` | `PathTool` | `readonly List<PathPoint> Points = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 963 |
| `new` | `PrefabEditModeController` | `readonly Dictionary<string, PrefabOverrideEntry> EditOverrides = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 137 |
| `new` | `PrefabInstance` | `readonly List<PrefabOverrideEntry> Overrides = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 38 |
| `new` | `PrefabInstance` | `readonly List<PrefabNestedInstance> NestedInstances = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 40 |
| `new` | `PrefabNestedInstance` | `readonly List<PrefabOverrideEntry> Overrides = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 118 |
| `new` | `PrefabVariant` | `readonly List<PrefabOverrideEntry> Overrides = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 293 |
| `new` | `PrefabVariant` | `readonly List<string> AddedObjects = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 295 |
| `new` | `PrefabVariant` | `readonly List<string> RemovedObjects = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 297 |
| `new` | `PrefabWorkflowManager` | `readonly List<PrefabInstance> AllInstances = new()` | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 417 |
| `new` | `QuickActionsBar` | `readonly List<QuickActionButton> Buttons = new()` | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 78 |
| `new` | `SceneBookmarkManager` | `readonly List<SceneBookmark> Bookmarks = new()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 84 |
| `new` | `SceneDiff` | `readonly List<ChangeRecord> Changes = new()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 233 |
| `new` | `SceneSnapshot` | `readonly List<ObjectSnapshotRecord> Records = new()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 138 |
| `new` | `SceneSnapshotManager` | `readonly List<SceneSnapshot> Snapshots = new()` | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 158 |
| `new` | `SelectTool` | `readonly List<Vector2> LassoPoints = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 495 |
| `new` | `SelectTool` | `readonly List<Vector2> PaintStroke = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 496 |
| `new` | `SelectionFilter` | `readonly List<string> AllowedTypes = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 59 |
| `new` | `SelectionFilter` | `readonly List<int> AllowedLayers = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 61 |
| `new` | `SelectionFilter` | `readonly List<string> AllowedTags = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 63 |
| `new` | `SelectionListManager` | `readonly List<Guid> SelectedIds = new()` | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 791 |
| `new` | `StreamingVolumeEditor` | `readonly List<StreamingVolume> Volumes = new()` | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 234 |
| `new` | `TerrainComponent` | `readonly List<TerrainLayer> Layers = new()` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 168 |
| `new` | `TerrainData` | `readonly List<byte[]> WeightMaps = new()` | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 36 |
| `new` | `TriggerTool` | `readonly List<Vector2> PolygonVertices = new()` | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 902 |
