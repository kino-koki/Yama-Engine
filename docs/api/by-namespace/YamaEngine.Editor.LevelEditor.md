# 类型索引 · `YamaEngine.Editor.LevelEditor`

> 命名空间 YamaEngine.Editor.LevelEditor 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 130 |
| 公开/受保护成员 | 944 |
| 涉及源文件 | 8 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `SnapMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 20 |
| `GridSettings` | `class` | 14 | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 39 |
| `GridRenderer` | `class` | 4 | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 84 |
| `GridWorkspace` | `class` | 4 | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 189 |
| `GridSnappingSystem` | `class` | 21 | `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 211 |
| `LevelEditorMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 37 |
| `CoordinateSpace` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 70 |
| `EditorMouseButton` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 81 |
| `BrushShape` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 89 |
| `TriggerShape` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 99 |
| `VolumeType` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 108 |
| `PathType` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 119 |
| `LandscapeBrushOp` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 129 |
| `FoliageBrushOp` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 142 |
| `SelectSubMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 150 |
| `TransformSubType` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 159 |
| `TransformAxis` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 167 |
| `MouseAction` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 180 |
| `ModifierKeys` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 190 |
| `PieState` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 199 |
| `HierarchySortMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 212 |
| `HierarchyNodeState` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 221 |
| `EditorMouseEvent` | `struct` | 10 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 230 |
| `EditorKeyEvent` | `struct` | 4 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 245 |
| `ToolRenderContext` | `struct` | 4 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 254 |
| `DragDropEventArgs` | `struct` | 5 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 263 |
| `LevelEditorVectorExtensions` | `class` | 1 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 275 |
| `LevelEditorUndoSystem` | `class` | 15 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 286 |
| `CompositeEditorCommand` | `class` | 10 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 417 |
| `LevelEditorTool` | `class` | 12 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 457 |
| `SelectTool` | `class` | 19 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 485 |
| `TransformTool` | `class` | 31 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 585 |
| `PlaceTool` | `class` | 21 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 730 |
| `LandscapeTool` | `class` | 15 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 814 |
| `FoliageTool` | `class` | 15 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 847 |
| `TriggerTool` | `class` | 12 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 892 |
| `VolumeTool` | `class` | 9 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 922 |
| `PathPoint` | `struct` | 4 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 948 |
| `PathTool` | `class` | 15 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 957 |
| `HierarchyNode` | `class` | 14 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1015 |
| `HierarchyTreeManager` | `class` | 19 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1100 |
| `DragDropManager` | `class` | 15 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1380 |
| `LevelEditorPieStateMachine` | `class` | 25 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1493 |
| `EditorPreferences` | `class` | 34 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1662 |
| `LevelEditorClipboard` | `class` | 8 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1817 |
| `ToolbarManager` | `class` | 13 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 1932 |
| `LevelEditorCore` | `class` | 41 | `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2027 |
| `PrefabInstance` | `class` | 15 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 26 |
| `PrefabOverrideEntry` | `class` | 3 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 87 |
| `PrefabNestedInstance` | `class` | 7 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 102 |
| `PrefabEditModeController` | `class` | 10 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 126 |
| `PrefabUpdatePropagator` | `class` | 6 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 192 |
| `PrefabOverrideExtractor` | `class` | 1 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 255 |
| `PrefabVariant` | `class` | 10 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 284 |
| `PrefabPacker` | `class` | 0 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 334 |
| `PackMode` | `enum` | 1 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 337 |
| `PrefabUnpacker` | `class` | 0 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 369 |
| `UnpackMode` | `enum` | 1 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 372 |
| `PrefabWorkflowManager` | `class` | 8 | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 407 |
| `QuickAction` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 23 |
| `QuickActionButton` | `class` | 9 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 46 |
| `QuickActionsBar` | `class` | 3 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 75 |
| `AlignAxis` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 113 |
| `AlignTools` | `class` | 3 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 121 |
| `DistributeDirection` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 180 |
| `DistributeTools` | `class` | 1 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 191 |
| `TransformAlignType` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 238 |
| `TransformAlignTools` | `class` | 4 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 249 |
| `CommandEntry` | `class` | 7 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 313 |
| `CommandPalette` | `class` | 10 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 333 |
| `QuickActionsBarManager` | `class` | 4 | `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 412 |
| `SceneEditor` | `class` | 6 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 30 |
| `SceneBookmark` | `class` | 9 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 54 |
| `SceneBookmarkManager` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 81 |
| `SceneSnapshot` | `class` | 6 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 124 |
| `ObjectSnapshotRecord` | `class` | 8 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 142 |
| `SceneSnapshotManager` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 155 |
| `ChangeType` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 199 |
| `ChangeRecord` | `class` | 7 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 211 |
| `SceneDiff` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 230 |
| `ISceneUndoAction` | `interface` | 0 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 336 |
| `SceneUndoStack` | `class` | 13 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 349 |
| `CompoundUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 480 |
| `MoveUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 516 |
| `RotateUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 545 |
| `ScaleUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 574 |
| `CreateUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 603 |
| `DeleteUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 627 |
| `PropertyChangeUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 647 |
| `GroupUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 669 |
| `ReparentUndoAction` | `class` | 5 | `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 707 |
| `SelectionMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 33 |
| `SelectionFilter` | `class` | 16 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 56 |
| `HighlightMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 213 |
| `OutlineTechnique` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 226 |
| `SelectionHighlight` | `class` | 15 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 239 |
| `OutlineRenderer` | `class` | 9 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 297 |
| `SelectionHistory` | `class` | 10 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 466 |
| `ObjectVisibilityState` | `class` | 17 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 548 |
| `OutlinerSync` | `class` | 6 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 638 |
| `InspectorRequest` | `struct` | 4 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 680 |
| `ComponentSelectionBridge` | `class` | 9 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 697 |
| `SelectionListManager` | `class` | 17 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 786 |
| `EnhancedSelectionSystem` | `class` | 38 | `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 936 |
| `TerrainData` | `class` | 22 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 26 |
| `TerrainComponent` | `class` | 15 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 151 |
| `TerrainLayer` | `class` | 14 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 239 |
| `TerrainBrush` | `class` | 8 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 283 |
| `TerrainBrushMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 356 |
| `SculptSubOp` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 367 |
| `TerrainNoiseType` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 376 |
| `TerrainBrushModeBase` | `class` | 2 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 387 |
| `SculptBrushMode` | `class` | 4 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 396 |
| `PaintBrushMode` | `class` | 4 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 444 |
| `NoiseBrushMode` | `class` | 8 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 470 |
| `TerrainBrushPreview` | `class` | 6 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 643 |
| `TerrainLodNode` | `class` | 9 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 704 |
| `TerrainExportFormat` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 752 |
| `TerrainExporter` | `class` | 1 | `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 767 |
| `WorldStreamingGridEditorConfig` | `class` | 9 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 26 |
| `HlodConfig` | `class` | 11 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 67 |
| `PartitionCellVisualization` | `class` | 6 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 109 |
| `StreamingVolumeMode` | `enum` | 0 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 168 |
| `StreamingVolume` | `class` | 10 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 178 |
| `StreamingVolumeEditor` | `class` | 5 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 231 |
| `LoadRangeDebugVisualizer` | `class` | 7 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 282 |
| `DataLayer` | `class` | 8 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 345 |
| `DataLayerEditor` | `class` | 9 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 371 |
| `WorldBoundary` | `class` | 10 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 460 |
| `WorldStreamingGridEditor` | `class` | 9 | `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 525 |
