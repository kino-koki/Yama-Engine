# 深度说明 · Editor

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 55 |
| 类型声明 | 299 |
| 公开/受保护成员 | 2368 |
| 源码行数 | 30105 |
| 命名空间 | 4 |
| 外部 using 命名空间 | 36 |
| 平均成员/类型 | 7.92 |

---

## 结构画像

本组共 299 个类型声明，类型形态分布：`class` 219、`enum` 55、`struct` 18、`interface` 5、`record` 2。
公开/受保护成员 2368 个，平均每个类型 7.92 个。
命名空间分布：`YamaEngine.Editor.LevelEditor` 130、`YamaEngine.Editor` 102、`YamaEngine.Editor.Panels` 39、`YamaEngine.Editor.CodeOss` 28。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` | 2407 | 42 | 371 |
| `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 1577 | 1 | 9 |
| `YamaEngine/Editor/EditorEngineBridge.cs` | 1412 | 3 | 74 |
| `YamaEngine/Editor/GizmoSystem.cs` | 1334 | 8 | 67 |
| `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` | 1322 | 13 | 141 |
| `YamaEngine/Editor/MainEditorWindow.cs` | 1315 | 1 | 25 |
| `YamaEngine/Editor/EditorViewport.cs` | 1282 | 15 | 99 |
| `YamaEngine/Editor/EditorWorld.cs` | 1059 | 13 | 134 |
| `YamaEngine/Editor/EditorCameraController.cs` | 994 | 4 | 83 |
| `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` | 896 | 15 | 93 |
| `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 888 | 1 | 5 |
| `YamaEngine/Editor/LevelEditor/SceneEditorWorkflow.cs` | 744 | 20 | 109 |
| `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 653 | 1 | 8 |
| `YamaEngine/Editor/EditorUI.cs` | 644 | 16 | 106 |
| `YamaEngine/Editor/Panels/EcsCommands.cs` | 597 | 11 | 99 |
| `YamaEngine/Editor/PieIntegration.cs` | 584 | 4 | 41 |
| `YamaEngine/Editor/LevelEditor/WorldStreamingGridEditor.cs` | 554 | 11 | 84 |
| `YamaEngine/Editor/EditorPlayModeController.cs` | 549 | 4 | 34 |
| `YamaEngine/Editor/Panels/TerrainEditorPanel.cs` | 539 | 1 | 3 |
| `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 505 | 1 | 5 |
| `YamaEngine/Editor/EditorSceneController.cs` | 488 | 3 | 29 |
| `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 483 | 2 | 6 |
| `YamaEngine/Editor/LevelEditor/QuickActionsBar.cs` | 482 | 12 | 41 |
| `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | 12 | 62 |
| `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 437 | 6 | 54 |
| `YamaEngine/Editor/EditorCommands.cs` | 435 | 9 | 74 |
| `YamaEngine/Editor/EditorGizmo.cs` | 422 | 1 | 28 |
| `YamaEngine/Editor/Panels/InspectorPanel.cs` | 416 | 1 | 3 |
| `YamaEngine/Editor/Panels/ModelingPanel.cs` | 414 | 4 | 6 |
| `YamaEngine/Editor/LevelEditor/GridSnappingSystem.cs` | 406 | 5 | 43 |
| `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 387 | 6 | 39 |
| `YamaEngine/Editor/Panels/StatsPanel.cs` | 373 | 4 | 24 |
| `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 366 | 1 | 5 |
| `YamaEngine/Editor/Panels/OutlinerPanel.cs` | 364 | 1 | 2 |
| `YamaEngine/Editor/EditorWorkflowSuite.cs` | 352 | 12 | 53 |
| `YamaEngine/Editor/EditorAudioBridge.cs` | 341 | 3 | 37 |
| `YamaEngine/Editor/EditorShortcuts.cs` | 324 | 2 | 22 |
| `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 316 | 3 | 18 |
| `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 293 | 4 | 27 |
| `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 270 | 6 | 45 |
| `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 267 | 1 | 7 |
| `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 262 | 1 | 19 |
| `YamaEngine/Editor/Panels/ConsolePanel.cs` | 231 | 1 | 5 |
| `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 225 | 1 | 6 |
| `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 216 | 3 | 13 |
| `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 207 | 1 | 11 |
| `YamaEngine/Editor/Panels/AudioSettingsPanel.cs` | 174 | 1 | 2 |
| `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 157 | 1 | 20 |
| `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 140 | 1 | 29 |
| `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 111 | 1 | 12 |
| `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 93 | 1 | 9 |
| `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 90 | 1 | 10 |
| `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 89 | 1 | 7 |
| `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 88 | 1 | 5 |
| `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 86 | 1 | 5 |

## 行数最高的十个文件

- `YamaEngine/Editor/LevelEditor/LevelEditorCore.cs` — 2407 行
- `YamaEngine/Editor/Panels/CodeEditorPanel.cs` — 1577 行
- `YamaEngine/Editor/EditorEngineBridge.cs` — 1412 行
- `YamaEngine/Editor/GizmoSystem.cs` — 1334 行
- `YamaEngine/Editor/LevelEditor/SelectionSystem.cs` — 1322 行
- `YamaEngine/Editor/MainEditorWindow.cs` — 1315 行
- `YamaEngine/Editor/EditorViewport.cs` — 1282 行
- `YamaEngine/Editor/EditorWorld.cs` — 1059 行
- `YamaEngine/Editor/EditorCameraController.cs` — 994 行
- `YamaEngine/Editor/LevelEditor/TerrainEditor.cs` — 896 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 274 |
| `System.Numerics` | 270 |
| `YamaEngine.Assets` | 146 |
| `YamaEngine.ECS` | 122 |
| `System.IO` | 118 |
| `System.Text.Json` | 104 |
| `YamaEngine.RHI` | 103 |
| `YamaEngine.Rendering` | 92 |
| `YamaEngine.Input` | 82 |
| `System.Linq` | 72 |
| `System.Text` | 22 |
| `YamaEngine.Scenes` | 19 |
| `YamaEngine.Particles` | 17 |
| `System.Runtime.InteropServices` | 15 |
| `YamaEngine.VFX` | 15 |
| `YamaEngine.Scripting` | 11 |
| `YamaEngine.World` | 11 |
| `System.Threading.Tasks` | 9 |
| `YamaEngine.Runtime.Physics` | 8 |
| `YamaEngine.Audio` | 7 |
| `YamaEngine.Physics` | 7 |
| `System.Globalization` | 6 |
| `YamaEngine.Reality` | 6 |
| `System.IO.Pipes` | 6 |
| `System.Threading` | 6 |
| `YamaEngine.CodeEditing` | 4 |
| `YamaEngine.Runtime` | 4 |
| `YamaEngine.Core` | 4 |
| `System.Diagnostics` | 3 |
| `YamaEngine.Assets.Importers` | 3 |
| `YamaEngine.Modeling` | 3 |
| `YamaEngine.Animation` | 2 |
| `System.Reflection` | 2 |
| `YamaEngine.Config` | 1 |
| `YamaEngine.VisualScript` | 1 |
| `YamaEngine.UI` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EngineApplication` | 1 |
| `SceneRendererReal` | 2 |
| `EntityComponentSystem` | 55 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Editor.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `YamaCameraPose` | `class` | 17 | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 20 |
| `YamaCameraSyncDecision` | `class` | 5 | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 123 |
| `YamaCameraSyncState` | `class` | 6 | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 133 |
| `YamaCameraSyncLink` | `class` | 12 | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 157 |
| `YamaCameraSyncEndpoint` | `class` | 8 | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 276 |
| `YamaEditorCameraAdapter` | `class` | 6 | `YamaEngine/Editor/CodeOss/YamaCameraSync.cs` | 382 |
| `YamaCodeOssBridge` | `class` | 10 | `YamaEngine/Editor/CodeOss/YamaCodeOssBridge.cs` | 12 |
| `YamaCodeOssProduct` | `class` | 29 | `YamaEngine/Editor/CodeOss/YamaCodeOssProduct.cs` | 12 |
| `YamaDapClient` | `class` | 7 | `YamaEngine/Editor/CodeOss/YamaDapClient.cs` | 13 |
| `YamaDebugFrameCodec` | `class` | 4 | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 20 |
| `YamaDebugFrameChannel` | `class` | 6 | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 94 |
| `YamaDebugSessionAdapter` | `class` | 8 | `YamaEngine/Editor/CodeOss/YamaDebugTransport.cs` | 142 |
| `YamaExtensionManifest` | `class` | 5 | `YamaEngine/Editor/CodeOss/YamaExtensionManifest.cs` | 12 |
| `YamaHostSessionPhase` | `enum` | 0 | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 9 |
| `YamaHostStreams` | `class` | 3 | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 15 |
| `IYamaHostTransportFactory` | `interface` | 0 | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 41 |
| `YamaMemoryTransportFactory` | `class` | 5 | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 49 |
| `YamaHostSessionSnapshot` | `class` | 11 | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 72 |
| `YamaHostSessionCoordinator` | `class` | 26 | `YamaEngine/Editor/CodeOss/YamaHostSession.cs` | 108 |
| `YamaJsonRpcFraming` | `class` | 5 | `YamaEngine/Editor/CodeOss/YamaJsonRpcFraming.cs` | 12 |
| `YamaLanguageProfile` | `class` | 20 | `YamaEngine/Editor/CodeOss/YamaLanguageProfile.cs` | 12 |
| `YamaLspClient` | `class` | 9 | `YamaEngine/Editor/CodeOss/YamaLspClient.cs` | 12 |
| `YamaInspectorNode` | `class` | 4 | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 17 |
| `YamaInspectorStore` | `class` | 10 | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 30 |
| `YamaRemoteInspectorServer` | `class` | 11 | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 92 |
| `YamaEditorEngineInspectorAdapter` | `class` | 5 | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 267 |
| `YamaNamedPipeDebugHost` | `class` | 8 | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 333 |
| `YamaRemoteInspectorClient` | `class` | 1 | `YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs` | 375 |
| `AudioSourceGizmoInfo` | `class` | 8 | `YamaEngine/Editor/EditorAudioBridge.cs` | 30 |
| `EditorAudioBridge` | `class` | 24 | `YamaEngine/Editor/EditorAudioBridge.cs` | 65 |
| `AudioDebugStats` | `class` | 5 | `YamaEngine/Editor/EditorAudioBridge.cs` | 324 |
| `CameraMode` | `enum` | 0 | `YamaEngine/Editor/EditorCameraController.cs` | 38 |
| `EditorCamera` | `class` | 22 | `YamaEngine/Editor/EditorCameraController.cs` | 59 |
| `EditorCameraController` | `class` | 49 | `YamaEngine/Editor/EditorCameraController.cs` | 199 |
| `EditorCameraSnapshot` | `class` | 12 | `YamaEngine/Editor/EditorCameraController.cs` | 979 |
| `EditorCommandStack` | `class` | 10 | `YamaEngine/Editor/EditorCommands.cs` | 7 |
| `CreateObjectCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 52 |
| `DeleteObjectCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 98 |
| `MoveObjectCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 130 |
| `SetObjectPropertyCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 163 |
| `RotateObjectCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 206 |
| `ScaleObjectCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 240 |
| `DuplicateObjectCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 274 |
| `BatchTransformCommand` | `class` | 8 | `YamaEngine/Editor/EditorCommands.cs` | 351 |
| `EditorScene` | `class` | 5 | `YamaEngine/Editor/EditorEngineBridge.cs` | 51 |
| `TextureHandle` | `struct` | 10 | `YamaEngine/Editor/EditorEngineBridge.cs` | 76 |
| `EditorEngineBridge` | `class` | 59 | `YamaEngine/Editor/EditorEngineBridge.cs` | 110 |
| `EditorGizmo` | `class` | 28 | `YamaEngine/Editor/EditorGizmo.cs` | 30 |
| `PlayModeState` | `enum` | 0 | `YamaEngine/Editor/EditorPlayModeController.cs` | 32 |
| `EditorStateSnapshot` | `class` | 4 | `YamaEngine/Editor/EditorPlayModeController.cs` | 52 |
| `TransformSnapshot` | `struct` | 4 | `YamaEngine/Editor/EditorPlayModeController.cs` | 68 |
| `EditorPlayModeController` | `class` | 26 | `YamaEngine/Editor/EditorPlayModeController.cs` | 90 |
| `SceneFormat` | `enum` | 0 | `YamaEngine/Editor/EditorSceneController.cs` | 33 |
| `SceneLoadResult` | `class` | 5 | `YamaEngine/Editor/EditorSceneController.cs` | 47 |
| `EditorSceneController` | `class` | 24 | `YamaEngine/Editor/EditorSceneController.cs` | 73 |
| `EditorShortcut` | `struct` | 11 | `YamaEngine/Editor/EditorShortcuts.cs` | 42 |
| `EditorShortcutManager` | `class` | 11 | `YamaEngine/Editor/EditorShortcuts.cs` | 115 |
| `EditorThemePreset` | `enum` | 0 | `YamaEngine/Editor/EditorUI.cs` | 32 |
| `EditorTheme` | `class` | 21 | `YamaEngine/Editor/EditorUI.cs` | 39 |
| `EditorThemeManager` | `class` | 7 | `YamaEngine/Editor/EditorUI.cs` | 177 |
| `ConsoleLogEntry` | `struct` | 6 | `YamaEngine/Editor/EditorUI.cs` | 217 |
| `IEditorConsole` | `interface` | 0 | `YamaEngine/Editor/EditorUI.cs` | 228 |
| `DockDirection` | `enum` | 0 | `YamaEngine/Editor/EditorUI.cs` | 237 |
| `DockNodeType` | `enum` | 0 | `YamaEngine/Editor/EditorUI.cs` | 246 |
| `RectangleF` | `struct` | 4 | `YamaEngine/Editor/EditorUI.cs` | 254 |
| `DockNode` | `class` | 6 | `YamaEngine/Editor/EditorUI.cs` | 262 |
| `DockSpace` | `class` | 13 | `YamaEngine/Editor/EditorUI.cs` | 277 |
| `EditorContext` | `class` | 18 | `YamaEngine/Editor/EditorUI.cs` | 379 |
| `IEditorPanel` | `interface` | 0 | `YamaEngine/Editor/EditorUI.cs` | 417 |
| `EditorPanel` | `class` | 12 | `YamaEngine/Editor/EditorUI.cs` | 432 |
| `CommandRegistry` | `class` | 12 | `YamaEngine/Editor/EditorUI.cs` | 503 |
| `EditorMathExtensions` | `class` | 6 | `YamaEngine/Editor/EditorUI.cs` | 598 |
| `LinqHelper` | `class` | 1 | `YamaEngine/Editor/EditorUI.cs` | 637 |
| `ViewportCameraMode` | `enum` | 0 | `YamaEngine/Editor/EditorViewport.cs` | 36 |
| `GizmoMode` | `enum` | 0 | `YamaEngine/Editor/EditorViewport.cs` | 47 |
| `GizmoAxis` | `enum` | 0 | `YamaEngine/Editor/EditorViewport.cs` | 62 |
| `ViewportLayout` | `enum` | 0 | `YamaEngine/Editor/EditorViewport.cs` | 72 |
| `ViewportRenderTarget` | `class` | 11 | `YamaEngine/Editor/EditorViewport.cs` | 88 |
| `ViewportCamera` | `class` | 14 | `YamaEngine/Editor/EditorViewport.cs` | 194 |
| `OrthoView` | `enum` | 12 | `YamaEngine/Editor/EditorViewport.cs` | 229 |
| `Ray` | `struct` | 3 | `YamaEngine/Editor/EditorViewport.cs` | 391 |
| `GizmoSystem` | `class` | 10 | `YamaEngine/Editor/EditorViewport.cs` | 402 |
| `GizmoDelta` | `struct` | 5 | `YamaEngine/Editor/EditorViewport.cs` | 544 |
| `ViewportOverlay` | `class` | 11 | `YamaEngine/Editor/EditorViewport.cs` | 557 |
| `ViewportPostProcessPreview` | `class` | 5 | `YamaEngine/Editor/EditorViewport.cs` | 641 |
| `RayPicking` | `class` | 1 | `YamaEngine/Editor/EditorViewport.cs` | 669 |
| `ViewportCapture` | `class` | 6 | `YamaEngine/Editor/EditorViewport.cs` | 728 |
| `EditorViewport` | `class` | 21 | `YamaEngine/Editor/EditorViewport.cs` | 768 |
| `struct` | `record` | 2 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 9 |
| `EditorSelectionChanged` | `record` | 0 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 15 |
| `EditorSelectionSet` | `class` | 4 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 17 |
| `IEditorCommand` | `interface` | 0 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 44 |
| `EditorUndoStack` | `class` | 5 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 59 |
| `SceneHierarchyNode` | `class` | 12 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 98 |
| `SceneHierarchyModel` | `class` | 6 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 147 |
| `InspectorProperty` | `class` | 7 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 210 |
| `InspectorSession` | `class` | 3 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 241 |
| `EditorWorkspace` | `class` | 6 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 270 |
| `RenameNodeCommand` | `class` | 5 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 288 |
| `EditorCommandRouter` | `class` | 3 | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 316 |
| `PieState` | `enum` | 0 | `YamaEngine/Editor/EditorWorld.cs` | 34 |
| `EditorLayer` | `class` | 6 | `YamaEngine/Editor/EditorWorld.cs` | 47 |
| `LayerSystem` | `class` | 10 | `YamaEngine/Editor/EditorWorld.cs` | 71 |
| `SelectionSystem` | `class` | 14 | `YamaEngine/Editor/EditorWorld.cs` | 146 |
| `EditorClipboard` | `class` | 6 | `YamaEngine/Editor/EditorWorld.cs` | 276 |
| `PrefabEditMode` | `class` | 10 | `YamaEngine/Editor/EditorWorld.cs` | 366 |
| `AlignMode` | `enum` | 0 | `YamaEngine/Editor/EditorWorld.cs` | 425 |
| `TransformTools` | `class` | 6 | `YamaEngine/Editor/EditorWorld.cs` | 431 |
| `PieStateMachine` | `class` | 22 | `YamaEngine/Editor/EditorWorld.cs` | 544 |
| `AutoSaveSystem` | `class` | 9 | `YamaEngine/Editor/EditorWorld.cs` | 699 |
| `EditorSceneManager` | `class` | 16 | `YamaEngine/Editor/EditorWorld.cs` | 777 |
| `EditorWorld` | `class` | 31 | `YamaEngine/Editor/EditorWorld.cs` | 888 |
| `EditorMatrixExtensions` | `class` | 4 | `YamaEngine/Editor/EditorWorld.cs` | 1048 |
| `GizmoTransformMode` | `enum` | 0 | `YamaEngine/Editor/GizmoSystem.cs` | 42 |
| `GizmoCoordinateSpace` | `enum` | 0 | `YamaEngine/Editor/GizmoSystem.cs` | 55 |
| `GizmoAxisHit` | `enum` | 0 | `YamaEngine/Editor/GizmoSystem.cs` | 68 |
| `GizmoState` | `struct` | 12 | `YamaEngine/Editor/GizmoSystem.cs` | 96 |
| `GizmoColors` | `class` | 13 | `YamaEngine/Editor/GizmoSystem.cs` | 155 |
| `GizmoVertex` | `struct` | 3 | `YamaEngine/Editor/GizmoSystem.cs` | 228 |
| `GizmoMeshData` | `class` | 4 | `YamaEngine/Editor/GizmoSystem.cs` | 247 |
| `TransformGizmo` | `class` | 35 | `YamaEngine/Editor/GizmoSystem.cs` | 275 |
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
| `MainEditorWindow` | `class` | 25 | `YamaEngine/Editor/MainEditorWindow.cs` | 41 |
| `AnimGraphEditorPanel` | `class` | 19 | `YamaEngine/Editor/Panels/AnimGraphEditorPanel.cs` | 26 |
| `AudioSettingsPanel` | `class` | 2 | `YamaEngine/Editor/Panels/AudioSettingsPanel.cs` | 22 |
| `BlueprintEditorPanel` | `class` | 11 | `YamaEngine/Editor/Panels/BlueprintEditorPanel.cs` | 23 |
| `CodeEditorPanel` | `class` | 9 | `YamaEngine/Editor/Panels/CodeEditorPanel.cs` | 44 |
| `ConsolePanel` | `class` | 5 | `YamaEngine/Editor/Panels/ConsolePanel.cs` | 25 |
| `ContentBrowserPanel` | `class` | 4 | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 27 |
| `ThumbnailCache` | `class` | 2 | `YamaEngine/Editor/Panels/ContentBrowserPanel.cs` | 447 |
| `EcsHierarchyPanel` | `class` | 8 | `YamaEngine/Editor/Panels/ECSHierarchyPanel.cs` | 32 |
| `EcsAssetDropHandler` | `class` | 6 | `YamaEngine/Editor/Panels/EcsAssetDropHandler.cs` | 30 |
| `EcsEntitySnapshot` | `class` | 10 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 34 |
| `EcsCreateEntityCommand` | `class` | 9 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 117 |
| `EcsDeleteEntityCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 165 |
| `EcsSetComponentCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 216 |
| `EcsSetEntityNameCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 268 |
| `EcsSetTransformCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 299 |
| `EcsSetParentCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 356 |
| `EcsAddComponentCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 429 |
| `EcsRemoveComponentCommand` | `class` | 8 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 467 |
| `EcsBatchCommand` | `class` | 9 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 507 |
| `EcsCommandStackAdapter` | `class` | 15 | `YamaEngine/Editor/Panels/EcsCommands.cs` | 550 |
| `EcsInspectorPanel` | `class` | 5 | `YamaEngine/Editor/Panels/EcsInspectorPanel.cs` | 37 |
| `EcsSelectionState` | `class` | 12 | `YamaEngine/Editor/Panels/EcsSelectionState.cs` | 22 |
| `InspectorPanel` | `class` | 3 | `YamaEngine/Editor/Panels/InspectorPanel.cs` | 26 |
| `ModelingPanel` | `class` | 6 | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 29 |
| `MeshEditMode` | `enum` | 0 | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 372 |
| `PrimitiveType` | `enum` | 0 | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 381 |
| `ModelingTool` | `enum` | 0 | `YamaEngine/Editor/Panels/ModelingPanel.cs` | 393 |
| `OutlinerPanel` | `class` | 2 | `YamaEngine/Editor/Panels/OutlinerPanel.cs` | 26 |
| `ParticleEditorPanel` | `class` | 5 | `YamaEngine/Editor/Panels/ParticleEditorPanel.cs` | 26 |
| `FrameTimeBreakdown` | `struct` | 6 | `YamaEngine/Editor/Panels/StatsPanel.cs` | 25 |
| `MemoryStats` | `struct` | 5 | `YamaEngine/Editor/Panels/StatsPanel.cs` | 37 |
| `DrawCallStats` | `struct` | 5 | `YamaEngine/Editor/Panels/StatsPanel.cs` | 48 |
| `StatsPanel` | `class` | 8 | `YamaEngine/Editor/Panels/StatsPanel.cs` | 58 |
| `TerrainEditorPanel` | `class` | 3 | `YamaEngine/Editor/Panels/TerrainEditorPanel.cs` | 29 |
| `TimelineEditorPanel` | `class` | 7 | `YamaEngine/Editor/Panels/TimelineEditorPanel.cs` | 32 |
| `ViewportRenderMode` | `enum` | 0 | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 22 |
| `SnapSettings` | `class` | 6 | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 27 |
| `ToolbarPanel` | `class` | 7 | `YamaEngine/Editor/Panels/ToolbarPanel.cs` | 39 |
| `UIEditorPanel` | `class` | 5 | `YamaEngine/Editor/Panels/UIEditorPanel.cs` | 26 |
| `PieIntegration` | `class` | 28 | `YamaEngine/Editor/PieIntegration.cs` | 43 |
| `RuntimeWorld` | `class` | 2 | `YamaEngine/Editor/PieIntegration.cs` | 556 |
| `RuntimeObject` | `class` | 9 | `YamaEngine/Editor/PieIntegration.cs` | 562 |
| `ScriptComponentRef` | `class` | 2 | `YamaEngine/Editor/PieIntegration.cs` | 579 |
| `EditorMode` | `enum` | 0 | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 29 |
| `ModeContext` | `class` | 9 | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 48 |
| `UnifiedEditorModeSystem` | `class` | 12 | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 69 |
| `ModeInfo` | `class` | 6 | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 278 |
