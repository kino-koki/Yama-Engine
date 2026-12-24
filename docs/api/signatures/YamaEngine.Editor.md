# 签名倒排索引 · `YamaEngine.Editor`

> 933 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 933 |
| 不同成员名 | 597 |
| 涉及类型 | 82 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Accept` | `InspectorProperty` | `void Accept()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 238 |
| `AccumulatedAngle` | `GizmoState` | `float AccumulatedAngle` | `YamaEngine/Editor/GizmoSystem.cs` | 129 |
| `Active` | `GizmoState` | `bool Active` | `YamaEngine/Editor/GizmoSystem.cs` | 99 |
| `Active` | `SelectionSystem` | `SceneObject? Active` | `YamaEngine/Editor/EditorWorld.cs` | 153 |
| `ActiveAxis` | `EditorGizmo` | `GizmoAxis ActiveAxis` | `YamaEngine/Editor/EditorGizmo.cs` | 72 |
| `ActiveAxis` | `GizmoSystem` | `GizmoAxis ActiveAxis = GizmoAxis.None` | `YamaEngine/Editor/EditorViewport.cs` | 407 |
| `ActiveInstanceCount` | `AudioDebugStats` | `int ActiveInstanceCount` | `YamaEngine/Editor/EditorAudioBridge.cs` | 327 |
| `AddLayer` | `LayerSystem` | `EditorLayer? AddLayer(string name)` | `YamaEngine/Editor/EditorWorld.cs` | 90 |
| `AlignX` | `TransformTools` | `static void AlignX(SelectionSystem selection, AlignMode mode, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 434 |
| `AlignY` | `TransformTools` | `static void AlignY(SelectionSystem selection, AlignMode mode, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 452 |
| `AlignZ` | `TransformTools` | `static void AlignZ(SelectionSystem selection, AlignMode mode, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 470 |
| `Alt` | `EditorShortcut` | `readonly bool Alt` | `YamaEngine/Editor/EditorShortcuts.cs` | 47 |
| `AnimGraphEditor` | `MainEditorWindow` | `AnimGraphEditorPanel AnimGraphEditor` | `YamaEngine/Editor/MainEditorWindow.cs` | 70 |
| `Apply` | `InspectorSession` | `IReadOnlyList<string> Apply(Dictionary<string, object?> patch)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 253 |
| `Apply` | `ViewportPostProcessPreview` | `void Apply(RHICommandList cmd, RHITexture input, RHITexture output)` | `YamaEngine/Editor/EditorViewport.cs` | 653 |
| `ApplyBoxSelect` | `EditorGizmo` | `void ApplyBoxSelect(Vector2 min, Vector2 max, ViewportCamera cam,` | `YamaEngine/Editor/EditorGizmo.cs` | 329 |
| `ApplyCurrent` | `EditorThemeManager` | `void ApplyCurrent()` | `YamaEngine/Editor/EditorUI.cs` | 211 |
| `ApplyLayout` | `EditorViewport` | `void ApplyLayout(ViewportLayout layout)` | `YamaEngine/Editor/EditorViewport.cs` | 843 |
| `ApplyOverrides` | `PrefabEditMode` | `bool ApplyOverrides(string prefabPath)` | `YamaEngine/Editor/EditorWorld.cs` | 394 |
| `ApplyPreset` | `EditorTheme` | `void ApplyPreset(EditorThemePreset preset)` | `YamaEngine/Editor/EditorUI.cs` | 58 |
| `ApplyToImGuiStyle` | `EditorTheme` | `void ApplyToImGuiStyle()` | `YamaEngine/Editor/EditorUI.cs` | 91 |
| `ApplyTransform` | `TransformGizmo` | `static Matrix4x4 ApplyTransform(` | `YamaEngine/Editor/GizmoSystem.cs` | 1037 |
| `ApplyTransform` | `TransformGizmo` | `static Matrix4x4 ApplyTransform(` | `YamaEngine/Editor/GizmoSystem.cs` | 1074 |
| `Aspect` | `EditorCamera` | `float Aspect = 1.777f; // 16:9` | `YamaEngine/Editor/EditorCameraController.cs` | 128 |
| `Aspect` | `EditorCameraController` | `float Aspect` | `YamaEngine/Editor/EditorCameraController.cs` | 243 |
| `Aspect` | `OrthoView` | `float Aspect` | `YamaEngine/Editor/EditorViewport.cs` | 249 |
| `AssetGuid` | `TextureHandle` | `readonly Guid AssetGuid` | `YamaEngine/Editor/EditorEngineBridge.cs` | 79 |
| `AssetPath` | `TextureHandle` | `readonly string AssetPath` | `YamaEngine/Editor/EditorEngineBridge.cs` | 82 |
| `Assets` | `EditorContext` | `readonly AssetDatabase Assets` | `YamaEngine/Editor/EditorUI.cs` | 382 |
| `Assets` | `EditorEngineBridge` | `AssetDatabase Assets` | `YamaEngine/Editor/EditorEngineBridge.cs` | 121 |
| `Assets` | `EditorWorld` | `readonly AssetDatabase Assets` | `YamaEngine/Editor/EditorWorld.cs` | 893 |
| `Attach` | `SceneHierarchyNode` | `void Attach(SceneHierarchyNode child)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 121 |
| `Audio` | `EditorEngineBridge` | `AdvancedAudioEngine? Audio` | `YamaEngine/Editor/EditorEngineBridge.cs` | 136 |
| `AudioBridge` | `EditorContext` | `EditorAudioBridge? AudioBridge` | `YamaEngine/Editor/EditorUI.cs` | 411 |
| `AudioBridge` | `MainEditorWindow` | `EditorAudioBridge? AudioBridge` | `YamaEngine/Editor/MainEditorWindow.cs` | 73 |
| `AudioEngine` | `EditorAudioBridge` | `AdvancedAudioEngine AudioEngine` | `YamaEngine/Editor/EditorAudioBridge.cs` | 88 |
| `AudioSettings` | `MainEditorWindow` | `AudioSettingsPanel AudioSettings` | `YamaEngine/Editor/MainEditorWindow.cs` | 68 |
| `AutoSave` | `EditorWorld` | `readonly AutoSaveSystem AutoSave` | `YamaEngine/Editor/EditorWorld.cs` | 914 |
| `AutoSaveDirectory` | `EditorSceneController` | `string AutoSaveDirectory` | `YamaEngine/Editor/EditorSceneController.cs` | 135 |
| `AutoSaveSystem` | `AutoSaveSystem` | `AutoSaveSystem(AssetDatabase assets)` | `YamaEngine/Editor/EditorWorld.cs` | 715 |
| `Available` | `EditorThemeManager` | `IEnumerable<string> Available` | `YamaEngine/Editor/EditorUI.cs` | 203 |
| `AvailableBackends` | `EditorAudioBridge` | `static IReadOnlyList<AudioBackendType> AvailableBackends` | `YamaEngine/Editor/EditorAudioBridge.cs` | 221 |
| `AxisLength` | `TransformGizmo` | `const float AxisLength = 1.0f` | `YamaEngine/Editor/GizmoSystem.cs` | 280 |
| `BaseColor` | `PieStateMachine` | `float[] BaseColor` | `YamaEngine/Editor/EditorWorld.cs` | 641 |
| `BatchTransformCommand` | `BatchTransformCommand` | `BatchTransformCommand(` | `YamaEngine/Editor/EditorCommands.cs` | 364 |
| `BeginDrag` | `GizmoSystem` | `void BeginDrag(Vector2 screenPos, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | `YamaEngine/Editor/EditorViewport.cs` | 431 |
| `BeginDrag` | `TransformGizmo` | `void BeginDrag(GizmoAxisHit axis, Vector3 worldPos, Vector2 mousePos, Matrix4x4 objectTransform)` | `YamaEngine/Editor/GizmoSystem.cs` | 1109 |
| `Bind` | `InspectorSession` | `InspectorProperty Bind(string path, Type type, object? value)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 246 |
| `BlueprintEditor` | `MainEditorWindow` | `BlueprintEditorPanel BlueprintEditor` | `YamaEngine/Editor/MainEditorWindow.cs` | 69 |
| `BoostMultiplier` | `ViewportCamera` | `float BoostMultiplier = 3.0f` | `YamaEngine/Editor/EditorViewport.cs` | 220 |
| `BoxSelect` | `SelectionSystem` | `void BoxSelect(IEnumerable<SceneObject> candidates, bool additive = false)` | `YamaEngine/Editor/EditorWorld.cs` | 191 |
| `BoxSelectMax` | `GizmoDelta` | `Vector2 BoxSelectMax` | `YamaEngine/Editor/EditorViewport.cs` | 550 |
| `BoxSelectMin` | `GizmoDelta` | `Vector2 BoxSelectMin` | `YamaEngine/Editor/EditorViewport.cs` | 549 |
| `BuildGizmoMeshes` | `TransformGizmo` | `GizmoMeshData BuildGizmoMeshes()` | `YamaEngine/Editor/GizmoSystem.cs` | 785 |
| `BuildGridLines` | `ViewportOverlay` | `List<(Vector3 a, Vector3 b)> BuildGridLines(ViewportCamera cam)` | `YamaEngine/Editor/EditorViewport.cs` | 577 |
| `BuildSelectionBounds` | `ViewportOverlay` | `List<(Vector3 a, Vector3 b)> BuildSelectionBounds(List<SceneObject> selection)` | `YamaEngine/Editor/EditorViewport.cs` | 608 |
| `BuildWorldAxes` | `ViewportOverlay` | `List<(Vector3 a, Vector3 b, Vector3 color)> BuildWorldAxes()` | `YamaEngine/Editor/EditorViewport.cs` | 596 |
| `CalculateDragDelta` | `TransformGizmo` | `(Vector3 Translation, Quaternion Rotation, Vector3 Scale) CalculateDragDelta(` | `YamaEngine/Editor/GizmoSystem.cs` | 507 |
| `Camera` | `EditorCameraController` | `EditorCamera Camera` | `YamaEngine/Editor/EditorCameraController.cs` | 232 |
| `Camera` | `EditorContext` | `EditorCamera? Camera` | `YamaEngine/Editor/EditorUI.cs` | 408 |
| `Camera` | `EditorEngineBridge` | `EditorCameraController? Camera` | `YamaEngine/Editor/EditorEngineBridge.cs` | 214 |
| `Camera` | `EditorWorld` | `readonly EditorCamera Camera` | `YamaEngine/Editor/EditorWorld.cs` | 916 |
| `CanClose` | `EditorPanel` | `bool CanClose` | `YamaEngine/Editor/EditorUI.cs` | 438 |
| `CanMergeWith` | `BatchTransformCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 431 |
| `CanMergeWith` | `CreateObjectCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 93 |
| `CanMergeWith` | `DeleteObjectCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 125 |
| `CanMergeWith` | `DuplicateObjectCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 345 |
| `CanMergeWith` | `MoveObjectCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 158 |
| `CanMergeWith` | `RenameNodeCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 301 |
| `CanMergeWith` | `RotateObjectCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 234 |
| `CanMergeWith` | `ScaleObjectCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 268 |
| `CanMergeWith` | `SetObjectPropertyCommand` | `bool CanMergeWith(IEditorCommand next)` | `YamaEngine/Editor/EditorCommands.cs` | 200 |
| `CanRedo` | `EditorCommandStack` | `bool CanRedo` | `YamaEngine/Editor/EditorCommands.cs` | 13 |
| `CanUndo` | `EditorCommandStack` | `bool CanUndo` | `YamaEngine/Editor/EditorCommands.cs` | 12 |
| `Capture` | `EditorViewport` | `ViewportCapture Capture` | `YamaEngine/Editor/EditorViewport.cs` | 791 |
| `CaptureFrame` | `ViewportCapture` | `string CaptureFrame(RHITexture colorTexture)` | `YamaEngine/Editor/EditorViewport.cs` | 746 |
| `CaptureStateSnapshot` | `EditorPlayModeController` | `EditorStateSnapshot CaptureStateSnapshot()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 385 |
| `CaptureTime` | `EditorStateSnapshot` | `DateTime CaptureTime` | `YamaEngine/Editor/EditorPlayModeController.cs` | 55 |
| `CastShadow` | `RuntimeObject` | `bool CastShadow` | `YamaEngine/Editor/PieIntegration.cs` | 571 |
| `Category` | `ConsoleLogEntry` | `string Category = string.Empty` | `YamaEngine/Editor/EditorUI.cs` | 223 |
| `Category` | `EditorShortcut` | `readonly string Category` | `YamaEngine/Editor/EditorShortcuts.cs` | 49 |
| `ChildA` | `DockNode` | `DockNode? ChildA` | `YamaEngine/Editor/EditorUI.cs` | 267 |
| `ChildB` | `DockNode` | `DockNode? ChildB` | `YamaEngine/Editor/EditorUI.cs` | 268 |
| `Children` | `SceneHierarchyNode` | `IReadOnlyList<SceneHierarchyNode> Children` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 107 |
| `ClampSafe` | `EditorMathExtensions` | `static float ClampSafe(this float v, float min, float max)` | `YamaEngine/Editor/EditorUI.cs` | 633 |
| `Clear` | `EditorCommandStack` | `void Clear()` | `YamaEngine/Editor/EditorCommands.cs` | 45 |
| `Clear` | `EditorShortcutManager` | `void Clear()` | `YamaEngine/Editor/EditorShortcuts.cs` | 161 |
| `Clear` | `GizmoMeshData` | `void Clear()` | `YamaEngine/Editor/GizmoSystem.cs` | 258 |
| `Clear` | `SelectionSystem` | `void Clear()` | `YamaEngine/Editor/EditorWorld.cs` | 244 |
| `Clear` | `ViewportRenderTarget` | `void Clear(RHICommandList cmd)` | `YamaEngine/Editor/EditorViewport.cs` | 174 |
| `ClearDirty` | `EditorSceneController` | `void ClearDirty()` | `YamaEngine/Editor/EditorSceneController.cs` | 482 |
| `ClearDirty` | `EditorSceneManager` | `void ClearDirty()` | `YamaEngine/Editor/EditorWorld.cs` | 809 |
| `ClearImportedModels` | `EditorEngineBridge` | `void ClearImportedModels()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1142 |
| `ClearSelection` | `EditorEngineBridge` | `void ClearSelection()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 693 |
| `Clipboard` | `EditorWorld` | `readonly EditorClipboard Clipboard` | `YamaEngine/Editor/EditorWorld.cs` | 906 |
| `CodeEditor` | `MainEditorWindow` | `CodeEditorPanel CodeEditor` | `YamaEngine/Editor/MainEditorWindow.cs` | 65 |
| `Color` | `EditorLayer` | `Vector3 Color = Vector3.One` | `YamaEngine/Editor/EditorWorld.cs` | 58 |
| `Color` | `GizmoVertex` | `Vector4 Color` | `YamaEngine/Editor/GizmoSystem.cs` | 231 |
| `ColorTexture` | `ViewportRenderTarget` | `RHITexture ColorTexture` | `YamaEngine/Editor/EditorViewport.cs` | 100 |
| `CommandHandler` | `CommandRegistry` | `delegate void CommandHandler(string[] args, EditorContext ctx)` | `YamaEngine/Editor/EditorUI.cs` | 508 |
| `Commands` | `MainEditorWindow` | `CommandRegistry Commands` | `YamaEngine/Editor/MainEditorWindow.cs` | 81 |
| `CompileScriptFiles` | `PieIntegration` | `CompileResult CompileScriptFiles(IEnumerable<string> filePaths, string assemblyName = "YamaScripts")` | `YamaEngine/Editor/PieIntegration.cs` | 434 |
| `CompleteHotReload` | `EditorPlayModeController` | `void CompleteHotReload(ScriptStateSnapshot? previousState = null)` | `YamaEngine/Editor/EditorPlayModeController.cs` | 369 |
| `CompleteHotReload` | `PieIntegration` | `void CompleteHotReload(ScriptStateSnapshot? previousState = null)` | `YamaEngine/Editor/PieIntegration.cs` | 287 |
| `Compose` | `TransformGizmo` | `static Matrix4x4 Compose(Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Editor/GizmoSystem.cs` | 1320 |
| `ComputePickableMask` | `LayerSystem` | `uint ComputePickableMask()` | `YamaEngine/Editor/EditorWorld.cs` | 123 |
| `ComputeSelectionBounds` | `EditorGizmo` | `BoundingBox ComputeSelectionBounds(List<SceneObject> selection)` | `YamaEngine/Editor/EditorGizmo.cs` | 358 |
| `ComputeVisibleMask` | `LayerSystem` | `uint ComputeVisibleMask()` | `YamaEngine/Editor/EditorWorld.cs` | 115 |
| `ConeSegments` | `TransformGizmo` | `const int ConeSegments = 8` | `YamaEngine/Editor/GizmoSystem.cs` | 295 |
| `Console` | `EditorContext` | `IEditorConsole? Console` | `YamaEngine/Editor/EditorUI.cs` | 386 |
| `Console` | `MainEditorWindow` | `ConsolePanel Console` | `YamaEngine/Editor/MainEditorWindow.cs` | 63 |
| `ConsoleLogEntry` | `ConsoleLogEntry` | `ConsoleLogEntry()` | `YamaEngine/Editor/EditorUI.cs` | 219 |
| `ContentBrowser` | `MainEditorWindow` | `ContentBrowserPanel ContentBrowser` | `YamaEngine/Editor/MainEditorWindow.cs` | 61 |
| `Copy` | `EditorClipboard` | `void Copy(IEnumerable<SceneObject> selection)` | `YamaEngine/Editor/EditorWorld.cs` | 292 |
| `Copy` | `EditorWorld` | `void Copy()` | `YamaEngine/Editor/EditorWorld.cs` | 981 |
| `Count` | `SelectionSystem` | `int Count` | `YamaEngine/Editor/EditorWorld.cs` | 159 |
| `CreateActor` | `EditorEngineBridge` | `Guid CreateActor(string name, Vector3 position)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 709 |
| `CreateDefault` | `EditorCommandRouter` | `static EditorCommandRouter CreateDefault()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 335 |
| `CreateNewScene` | `EditorEngineBridge` | `void CreateNewScene(string name = "Untitled Scene")` | `YamaEngine/Editor/EditorEngineBridge.cs` | 961 |
| `CreateObject` | `EditorSceneManager` | `SceneObject CreateObject(string? name = null, string meshType = "Box", Vector3? position = null)` | `YamaEngine/Editor/EditorWorld.cs` | 859 |
| `CreateObjectCommand` | `CreateObjectCommand` | `CreateObjectCommand(AssetDatabase assets, string name, string meshAssetPath, Vector3 position)` | `YamaEngine/Editor/EditorCommands.cs` | 62 |
| `CreateRoot` | `SceneHierarchyModel` | `SceneHierarchyNode CreateRoot(string name)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 153 |
| `CreateRuntimeGameLoop` | `PieIntegration` | `RuntimeGameLoop CreateRuntimeGameLoop(IRenderDevice renderDevice, RuntimeLoopOptions? options = null)` | `YamaEngine/Editor/PieIntegration.cs` | 446 |
| `CreateSnapshot` | `EditorCameraController` | `EditorCameraSnapshot CreateSnapshot()` | `YamaEngine/Editor/EditorCameraController.cs` | 922 |
| `CreateViewportSwapChain` | `EditorEngineBridge` | `RHISwapChain? CreateViewportSwapChain(IntPtr hwnd, int width, int height)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 363 |
| `Ctrl` | `EditorShortcut` | `readonly bool Ctrl` | `YamaEngine/Editor/EditorShortcuts.cs` | 45 |
| `Current` | `EditorThemeManager` | `EditorTheme Current` | `YamaEngine/Editor/EditorUI.cs` | 180 |
| `CurrentBackendType` | `EditorAudioBridge` | `AudioBackendType? CurrentBackendType` | `YamaEngine/Editor/EditorAudioBridge.cs` | 215 |
| `CurrentMode` | `UnifiedEditorModeSystem` | `EditorMode CurrentMode` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 89 |
| `CurrentModeInfo` | `UnifiedEditorModeSystem` | `ModeInfo CurrentModeInfo` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 199 |
| `CurrentScene` | `EditorEngineBridge` | `EditorScene CurrentScene` | `YamaEngine/Editor/EditorEngineBridge.cs` | 205 |
| `CurrentSceneName` | `EditorSceneController` | `string CurrentSceneName` | `YamaEngine/Editor/EditorSceneController.cs` | 113 |
| `CurrentSceneName` | `EditorSceneManager` | `string CurrentSceneName = "Untitled"` | `YamaEngine/Editor/EditorWorld.cs` | 786 |
| `CurrentScenePath` | `EditorSceneController` | `string? CurrentScenePath` | `YamaEngine/Editor/EditorSceneController.cs` | 110 |
| `CurrentScenePath` | `EditorSceneManager` | `string CurrentScenePath = ""` | `YamaEngine/Editor/EditorWorld.cs` | 784 |
| `CurrentVolume` | `AudioSourceGizmoInfo` | `float CurrentVolume` | `YamaEngine/Editor/EditorAudioBridge.cs` | 42 |
| `Cut` | `EditorClipboard` | `void Cut(IEnumerable<SceneObject> selection)` | `YamaEngine/Editor/EditorWorld.cs` | 303 |
| `Cut` | `EditorWorld` | `void Cut()` | `YamaEngine/Editor/EditorWorld.cs` | 987 |
| `CylinderSegments` | `TransformGizmo` | `const int CylinderSegments = 8` | `YamaEngine/Editor/GizmoSystem.cs` | 292 |
| `DSV` | `ViewportRenderTarget` | `RHIDescriptorHandle DSV` | `YamaEngine/Editor/EditorViewport.cs` | 104 |
| `Decompose` | `TransformGizmo` | `static void Decompose(Matrix4x4 m, out Vector3 translation, out Quaternion rotation, out Vector3 scale)` | `YamaEngine/Editor/GizmoSystem.cs` | 1311 |
| `DefaultFormat` | `EditorSceneController` | `SceneFormat DefaultFormat` | `YamaEngine/Editor/EditorSceneController.cs` | 128 |
| `Delete` | `EditorWorld` | `void Delete()` | `YamaEngine/Editor/EditorWorld.cs` | 1011 |
| `DeleteActor` | `EditorEngineBridge` | `void DeleteActor(Guid actorId)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 751 |
| `DeleteObjectCommand` | `DeleteObjectCommand` | `DeleteObjectCommand(AssetDatabase assets, SceneObject target)` | `YamaEngine/Editor/EditorCommands.cs` | 105 |
| `DeleteObjects` | `EditorSceneManager` | `void DeleteObjects(IEnumerable<SceneObject> objects)` | `YamaEngine/Editor/EditorWorld.cs` | 868 |
| `DeltaTime` | `EditorContext` | `float DeltaTime` | `YamaEngine/Editor/EditorUI.cs` | 389 |
| `DeltaTime` | `EditorWorld` | `float DeltaTime` | `YamaEngine/Editor/EditorWorld.cs` | 919 |
| `DepthTexture` | `ViewportRenderTarget` | `RHITexture DepthTexture` | `YamaEngine/Editor/EditorViewport.cs` | 102 |
| `Description` | `BatchTransformCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 362 |
| `Description` | `CommandRegistry` | `string Description` | `YamaEngine/Editor/EditorUI.cs` | 513 |
| `Description` | `CreateObjectCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 60 |
| `Description` | `DeleteObjectCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 103 |
| `Description` | `DuplicateObjectCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 281 |
| `Description` | `EditorShortcut` | `readonly string Description` | `YamaEngine/Editor/EditorShortcuts.cs` | 48 |
| `Description` | `ModeContext` | `string Description = string.Empty` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 58 |
| `Description` | `ModeInfo` | `string Description = string.Empty` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 291 |
| `Description` | `MoveObjectCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 136 |
| `Description` | `RotateObjectCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 212 |
| `Description` | `ScaleObjectCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 246 |
| `Description` | `SetObjectPropertyCommand` | `string Description` | `YamaEngine/Editor/EditorCommands.cs` | 172 |
| `Deselect` | `SelectionSystem` | `void Deselect(SceneObject obj)` | `YamaEngine/Editor/EditorWorld.cs` | 233 |
| `Detach` | `SceneHierarchyNode` | `bool Detach(EditorObjectId childId)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 129 |
| `Device` | `EditorWorld` | `readonly RHIDevice? Device` | `YamaEngine/Editor/EditorWorld.cs` | 891 |
| `Direction` | `Ray` | `Vector3 Direction` | `YamaEngine/Editor/EditorViewport.cs` | 394 |
| `Dispatch` | `EditorCommandRouter` | `bool Dispatch(EditorWorkspace workspace, string commandLine)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 326 |
| `DisplayString` | `EditorShortcut` | `string DisplayString` | `YamaEngine/Editor/EditorShortcuts.cs` | 68 |
| `Dispose` | `AutoSaveSystem` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 701 |
| `Dispose` | `EditorAudioBridge` | `void Dispose()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 126 |
| `Dispose` | `EditorCameraController` | `void Dispose()` | `YamaEngine/Editor/EditorCameraController.cs` | 964 |
| `Dispose` | `EditorClipboard` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 278 |
| `Dispose` | `EditorEngineBridge` | `void Dispose()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1372 |
| `Dispose` | `EditorPlayModeController` | `void Dispose()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 159 |
| `Dispose` | `EditorSceneController` | `void Dispose()` | `YamaEngine/Editor/EditorSceneController.cs` | 151 |
| `Dispose` | `EditorSceneManager` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 779 |
| `Dispose` | `EditorViewport` | `void Dispose()` | `YamaEngine/Editor/EditorViewport.cs` | 1270 |
| `Dispose` | `EditorWorld` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 1031 |
| `Dispose` | `MainEditorWindow` | `void Dispose()` | `YamaEngine/Editor/MainEditorWindow.cs` | 1310 |
| `Dispose` | `PieIntegration` | `void Dispose()` | `YamaEngine/Editor/PieIntegration.cs` | 536 |
| `Dispose` | `PieStateMachine` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 546 |
| `Dispose` | `PrefabEditMode` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 368 |
| `Dispose` | `SelectionSystem` | `void Dispose()` | `YamaEngine/Editor/EditorWorld.cs` | 148 |
| `Dispose` | `TransformGizmo` | `void Dispose()` | `YamaEngine/Editor/GizmoSystem.cs` | 1328 |
| `Dispose` | `ViewportRenderTarget` | `void Dispose()` | `YamaEngine/Editor/EditorViewport.cs` | 181 |
| `DistributeX` | `TransformTools` | `static void DistributeX(SelectionSystem selection, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 488 |
| `Dock` | `DockSpace` | `void Dock(IEditorPanel panel, DockNode target, DockDirection dir)` | `YamaEngine/Editor/EditorUI.cs` | 313 |
| `DockSpace` | `DockSpace` | `DockSpace(Vector2 size)` | `YamaEngine/Editor/EditorUI.cs` | 285 |
| `DockSpace` | `MainEditorWindow` | `DockSpace DockSpace` | `YamaEngine/Editor/MainEditorWindow.cs` | 84 |
| `DragStartMousePos` | `GizmoState` | `Vector2 DragStartMousePos` | `YamaEngine/Editor/GizmoSystem.cs` | 111 |
| `DragStartObjectPosition` | `GizmoState` | `Vector3 DragStartObjectPosition` | `YamaEngine/Editor/GizmoSystem.cs` | 117 |
| `DragStartObjectRotation` | `GizmoState` | `Quaternion DragStartObjectRotation` | `YamaEngine/Editor/GizmoSystem.cs` | 120 |
| `DragStartObjectScale` | `GizmoState` | `Vector3 DragStartObjectScale` | `YamaEngine/Editor/GizmoSystem.cs` | 123 |
| `DragStartObjectTransform` | `GizmoState` | `Matrix4x4 DragStartObjectTransform` | `YamaEngine/Editor/GizmoSystem.cs` | 114 |
| `DragStartWorldPos` | `GizmoState` | `Vector3 DragStartWorldPos` | `YamaEngine/Editor/GizmoSystem.cs` | 108 |
| `Dragging` | `GizmoState` | `bool Dragging` | `YamaEngine/Editor/GizmoSystem.cs` | 105 |
| `DrawImGui` | `EditorViewport` | `void DrawImGui()` | `YamaEngine/Editor/EditorViewport.cs` | 1248 |
| `DrawModeStatusBar` | `UnifiedEditorModeSystem` | `void DrawModeStatusBar()` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 245 |
| `DrawModeToolbar` | `UnifiedEditorModeSystem` | `void DrawModeToolbar()` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 204 |
| `Duplicate` | `EditorWorld` | `void Duplicate()` | `YamaEngine/Editor/EditorWorld.cs` | 990 |
| `DuplicateActor` | `EditorEngineBridge` | `Guid DuplicateActor(Guid actorId)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 786 |
| `DuplicateObjectCommand` | `DuplicateObjectCommand` | `DuplicateObjectCommand(AssetDatabase assets, SceneObject source, Vector3 offset = default)` | `YamaEngine/Editor/EditorCommands.cs` | 283 |
| `ECS` | `EditorEngineBridge` | `EntityComponentSystem ECS` | `YamaEngine/Editor/EditorEngineBridge.cs` | 115 |
| `Ecs` | `EditorContext` | `readonly EntityComponentSystem Ecs` | `YamaEngine/Editor/EditorUI.cs` | 383 |
| `Ecs` | `EditorWorld` | `readonly EntityComponentSystem Ecs` | `YamaEngine/Editor/EditorWorld.cs` | 895 |
| `EditingInstance` | `PrefabEditMode` | `SceneObject? EditingInstance` | `YamaEngine/Editor/EditorWorld.cs` | 372 |
| `Editor` | `EditorContext` | `MainEditorWindow? Editor` | `YamaEngine/Editor/EditorUI.cs` | 387 |
| `EditorAudioBridge` | `EditorAudioBridge` | `EditorAudioBridge(AdvancedAudioEngine audioEngine)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 121 |
| `EditorCameraController` | `EditorCameraController` | `EditorCameraController()` | `YamaEngine/Editor/EditorCameraController.cs` | 292 |
| `EditorCameraController` | `EditorCameraController` | `EditorCameraController(EditorCamera camera)` | `YamaEngine/Editor/EditorCameraController.cs` | 309 |
| `EditorClipboard` | `EditorClipboard` | `EditorClipboard(AssetDatabase assets, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 285 |
| `EditorContext` | `EditorContext` | `EditorContext(EditorWorld world, AssetDatabase assets, EntityComponentSystem ecs,` | `YamaEngine/Editor/EditorUI.cs` | 393 |
| `EditorEngineBridge` | `EditorEngineBridge` | `EditorEngineBridge(string projectPath)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 230 |
| `EditorGizmo` | `EditorGizmo` | `EditorGizmo(GizmoSystem gizmo, AssetDatabase assets, EditorCommandStack undo)` | `YamaEngine/Editor/EditorGizmo.cs` | 80 |
| `EditorLayer` | `EditorLayer` | `EditorLayer(int index, string name)` | `YamaEngine/Editor/EditorWorld.cs` | 60 |
| `EditorPanel` | `EditorPanel` | `EditorPanel(string title, string? id = null)` | `YamaEngine/Editor/EditorUI.cs` | 446 |
| `EditorPlayModeController` | `EditorPlayModeController` | `EditorPlayModeController(` | `YamaEngine/Editor/EditorPlayModeController.cs` | 146 |
| `EditorSceneController` | `EditorSceneController` | `EditorSceneController(` | `YamaEngine/Editor/EditorSceneController.cs` | 141 |
| `EditorSceneManager` | `EditorSceneManager` | `EditorSceneManager(AssetDatabase assets, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 795 |
| `EditorShortcut` | `EditorShortcut` | `EditorShortcut(InputKey key, bool ctrl, bool shift, bool alt,` | `YamaEngine/Editor/EditorShortcuts.cs` | 52 |
| `EditorThemeManager` | `EditorThemeManager` | `EditorThemeManager()` | `YamaEngine/Editor/EditorUI.cs` | 182 |
| `EditorViewport` | `EditorViewport` | `EditorViewport(RHIDevice device, IRenderDevice renderDevice,` | `YamaEngine/Editor/EditorViewport.cs` | 810 |
| `EditorWorld` | `EditorWorld` | `EditorWorld(RHIDevice device, IRenderDevice renderDevice,` | `YamaEngine/Editor/EditorWorld.cs` | 922 |
| `EditorWorld` | `EditorWorld` | `EditorWorld(EntityComponentSystem ecs, AssetDatabase assets, YamaEngine.Core.EngineSystems engineSystems)` | `YamaEngine/Editor/EditorWorld.cs` | 948 |
| `EditorWorld` | `PieIntegration` | `EditorWorld EditorWorld` | `YamaEngine/Editor/PieIntegration.cs` | 106 |
| `ElapsedTime` | `EditorContext` | `float ElapsedTime` | `YamaEngine/Editor/EditorUI.cs` | 390 |
| `ElapsedTime` | `EditorWorld` | `float ElapsedTime` | `YamaEngine/Editor/EditorWorld.cs` | 920 |
| `Enabled` | `ViewportOverlay` | `bool Enabled = true` | `YamaEngine/Editor/EditorViewport.cs` | 562 |
| `Enabled` | `ViewportPostProcessPreview` | `bool Enabled = true` | `YamaEngine/Editor/EditorViewport.cs` | 644 |
| `EndDrag` | `GizmoSystem` | `void EndDrag()` | `YamaEngine/Editor/EditorViewport.cs` | 498 |
| `EndDrag` | `TransformGizmo` | `void EndDrag()` | `YamaEngine/Editor/GizmoSystem.cs` | 1133 |
| `Enter` | `PrefabEditMode` | `void Enter(SceneObject instance)` | `YamaEngine/Editor/EditorWorld.cs` | 381 |
| `EnterTime` | `ModeContext` | `DateTime EnterTime` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 57 |
| `EntityCount` | `SceneLoadResult` | `int EntityCount` | `YamaEngine/Editor/EditorSceneController.cs` | 53 |
| `Equals` | `TextureHandle` | `bool Equals(TextureHandle other)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 93 |
| `Equals` | `TextureHandle` | `override bool Equals(object? obj)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 94 |
| `ErrorMessage` | `SceneLoadResult` | `string? ErrorMessage` | `YamaEngine/Editor/EditorSceneController.cs` | 62 |
| `Execute` | `BatchTransformCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 401 |
| `Execute` | `BatchTransformCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 432 |
| `Execute` | `CommandRegistry` | `bool Execute(string line, EditorContext ctx)` | `YamaEngine/Editor/EditorUI.cs` | 532 |
| `Execute` | `CreateObjectCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 70 |
| `Execute` | `CreateObjectCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 94 |
| `Execute` | `DeleteObjectCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 111 |
| `Execute` | `DeleteObjectCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 126 |
| `Execute` | `DuplicateObjectCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 290 |
| `Execute` | `DuplicateObjectCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 346 |
| `Execute` | `EditorCommandStack` | `void Execute(IEditorCommand command)` | `YamaEngine/Editor/EditorCommands.cs` | 19 |
| `Execute` | `EditorUndoStack` | `void Execute(EditorWorkspace workspace, IEditorCommand command)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 66 |
| `Execute` | `MoveObjectCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 145 |
| `Execute` | `MoveObjectCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 159 |
| `Execute` | `RenameNodeCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 303 |
| `Execute` | `RotateObjectCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 221 |
| `Execute` | `RotateObjectCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 235 |
| `Execute` | `ScaleObjectCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 255 |
| `Execute` | `ScaleObjectCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 269 |
| `Execute` | `SetObjectPropertyCommand` | `void Execute()` | `YamaEngine/Editor/EditorCommands.cs` | 189 |
| `Execute` | `SetObjectPropertyCommand` | `void Execute(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 201 |
| `Exit` | `PrefabEditMode` | `void Exit()` | `YamaEngine/Editor/EditorWorld.cs` | 388 |
| `ExportToYaml` | `EditorSceneController` | `bool ExportToYaml(string path)` | `YamaEngine/Editor/EditorSceneController.cs` | 344 |
| `ExtractEulerAnglesFromForward` | `EditorCamera` | `void ExtractEulerAnglesFromForward()` | `YamaEngine/Editor/EditorCameraController.cs` | 164 |
| `ExtractForwardFromEuler` | `EditorCamera` | `void ExtractForwardFromEuler()` | `YamaEngine/Editor/EditorCameraController.cs` | 176 |
| `FarClip` | `EditorCamera` | `float FarClip = 10000.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 95 |
| `FarClip` | `EditorCameraController` | `float FarClip` | `YamaEngine/Editor/EditorCameraController.cs` | 239 |
| `FarClip` | `EditorCameraSnapshot` | `float FarClip` | `YamaEngine/Editor/EditorCameraController.cs` | 987 |
| `FarClip` | `ViewportCamera` | `float FarClip = 2000.0f` | `YamaEngine/Editor/EditorViewport.cs` | 209 |
| `FieldOfView` | `EditorCamera` | `float FieldOfView = 60.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 89 |
| `FieldOfView` | `EditorCameraController` | `float FieldOfView` | `YamaEngine/Editor/EditorCameraController.cs` | 237 |
| `FieldOfView` | `EditorCameraSnapshot` | `float FieldOfView` | `YamaEngine/Editor/EditorCameraController.cs` | 985 |
| `FieldOfView` | `ViewportCamera` | `float FieldOfView = 60.0f` | `YamaEngine/Editor/EditorViewport.cs` | 205 |
| `FieldValues` | `ScriptComponentRef` | `Dictionary<string, object?> FieldValues` | `YamaEngine/Editor/PieIntegration.cs` | 582 |
| `FilePath` | `EditorScene` | `string FilePath` | `YamaEngine/Editor/EditorEngineBridge.cs` | 63 |
| `FindActor` | `EditorEngineBridge` | `SceneObject? FindActor(Guid actorId)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1236 |
| `FindObject` | `EditorSceneManager` | `SceneObject? FindObject(string name)` | `YamaEngine/Editor/EditorWorld.cs` | 876 |
| `FixedDeltaTime` | `EditorPlayModeController` | `float FixedDeltaTime` | `YamaEngine/Editor/EditorPlayModeController.cs` | 137 |
| `FlyForward` | `EditorCameraController` | `void FlyForward(float amount)` | `YamaEngine/Editor/EditorCameraController.cs` | 410 |
| `FlyStrafe` | `EditorCameraController` | `void FlyStrafe(float amount)` | `YamaEngine/Editor/EditorCameraController.cs` | 420 |
| `FlyVertical` | `EditorCameraController` | `void FlyVertical(float amount)` | `YamaEngine/Editor/EditorCameraController.cs` | 430 |
| `FocusOn` | `EditorCameraController` | `void FocusOn(Vector3 target)` | `YamaEngine/Editor/EditorCameraController.cs` | 441 |
| `FocusOnBounds` | `EditorCameraController` | `void FocusOnBounds(Vector3 center, float size)` | `YamaEngine/Editor/EditorCameraController.cs` | 468 |
| `FocusSelection` | `EditorEngineBridge` | `void FocusSelection()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1337 |
| `Forward` | `EditorMatrixExtensions` | `static Vector3 Forward(this Matrix4x4 m)` | `YamaEngine/Editor/EditorWorld.cs` | 1051 |
| `Forward` | `OrthoView` | `Vector3 Forward` | `YamaEngine/Editor/EditorViewport.cs` | 232 |
| `Fps` | `EditorContext` | `float Fps` | `YamaEngine/Editor/EditorUI.cs` | 391 |
| `FrameBounds` | `OrthoView` | `void FrameBounds(BoundingBox bounds)` | `YamaEngine/Editor/EditorViewport.cs` | 380 |
| `FrameSelection` | `EditorViewport` | `void FrameSelection()` | `YamaEngine/Editor/EditorViewport.cs` | 1257 |
| `FrameSelection` | `EditorWorld` | `void FrameSelection()` | `YamaEngine/Editor/EditorWorld.cs` | 1017 |
| `FromEuler` | `EditorMathExtensions` | `static Quaternion FromEuler(Vector3 e)` | `YamaEngine/Editor/EditorUI.cs` | 618 |
| `FromEulerDegrees` | `EditorMathExtensions` | `static Quaternion FromEulerDegrees(Vector3 deg)` | `YamaEngine/Editor/EditorUI.cs` | 631 |
| `Get` | `EditorThemeManager` | `EditorTheme? Get(string name)` | `YamaEngine/Editor/EditorUI.cs` | 202 |
| `GetActiveSourceGizmos` | `EditorAudioBridge` | `List<AudioSourceGizmoInfo> GetActiveSourceGizmos()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 274 |
| `GetActorEntityId` | `EditorEngineBridge` | `int GetActorEntityId(Guid actorId)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1258 |
| `GetActorTransform` | `EditorEngineBridge` | `(Vector3 pos, Quaternion rot, Vector3 scale) GetActorTransform(Guid actorId)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 864 |
| `GetAllActorNames` | `EditorEngineBridge` | `List<(Guid id, string name)> GetAllActorNames()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1277 |
| `GetAllActors` | `EditorEngineBridge` | `List<Guid> GetAllActors()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1266 |
| `GetAxisColor` | `GizmoColors` | `static Vector4 GetAxisColor(GizmoAxisHit axis, bool highlight = false)` | `YamaEngine/Editor/GizmoSystem.cs` | 191 |
| `GetAxisDirection` | `GizmoColors` | `static Vector3 GetAxisDirection(GizmoAxisHit axis)` | `YamaEngine/Editor/GizmoSystem.cs` | 207 |
| `GetBackendDisplayName` | `EditorAudioBridge` | `static string GetBackendDisplayName(AudioBackendType type)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 238 |
| `GetByCategory` | `EditorShortcutManager` | `IEnumerable<IGrouping<string, EditorShortcut>> GetByCategory()` | `YamaEngine/Editor/EditorShortcuts.cs` | 319 |
| `GetCommandNames` | `CommandRegistry` | `IEnumerable<string> GetCommandNames()` | `YamaEngine/Editor/EditorUI.cs` | 525 |
| `GetCommands` | `CommandRegistry` | `IEnumerable<(string Name, string Desc)> GetCommands()` | `YamaEngine/Editor/EditorUI.cs` | 526 |
| `GetCurrentScene` | `EditorEngineBridge` | `EditorScene GetCurrentScene()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 653 |
| `GetCurrentSpeed` | `EditorCameraController` | `float GetCurrentSpeed()` | `YamaEngine/Editor/EditorCameraController.cs` | 913 |
| `GetCvar` | `CommandRegistry` | `string GetCvar(string name, string def = "")` | `YamaEngine/Editor/EditorUI.cs` | 529 |
| `GetCvars` | `CommandRegistry` | `IEnumerable<KeyValuePair<string, string>> GetCvars()` | `YamaEngine/Editor/EditorUI.cs` | 530 |
| `GetDragPlaneNormal` | `TransformGizmo` | `Vector3 GetDragPlaneNormal(GizmoAxisHit axis, Vector3 cameraForward, Quaternion gizmoRotation)` | `YamaEngine/Editor/GizmoSystem.cs` | 1161 |
| `GetGizmoPosition` | `EditorGizmo` | `Vector3 GetGizmoPosition(List<SceneObject> selection, ViewportCamera cam)` | `YamaEngine/Editor/EditorGizmo.cs` | 397 |
| `GetGizmoPosition` | `GizmoSystem` | `Vector3 GetGizmoPosition(List<SceneObject> selection, ViewportCamera cam)` | `YamaEngine/Editor/EditorViewport.cs` | 420 |
| `GetGizmoRotation` | `TransformGizmo` | `Quaternion GetGizmoRotation(Matrix4x4 objectWorldMatrix)` | `YamaEngine/Editor/GizmoSystem.cs` | 1013 |
| `GetGizmoTransform` | `TransformGizmo` | `Matrix4x4 GetGizmoTransform(Matrix4x4 objectWorldMatrix)` | `YamaEngine/Editor/GizmoSystem.cs` | 994 |
| `GetHashCode` | `TextureHandle` | `override int GetHashCode()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 95 |
| `GetLayer` | `LayerSystem` | `EditorLayer? GetLayer(string name)` | `YamaEngine/Editor/EditorWorld.cs` | 100 |
| `GetLayer` | `LayerSystem` | `EditorLayer? GetLayer(int index)` | `YamaEngine/Editor/EditorWorld.cs` | 104 |
| `GetModeInfo` | `UnifiedEditorModeSystem` | `static ModeInfo GetModeInfo(EditorMode mode)` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 195 |
| `GetMultiSelectCenter` | `EditorGizmo` | `Vector3 GetMultiSelectCenter(List<SceneObject> selection)` | `YamaEngine/Editor/EditorGizmo.cs` | 379 |
| `GetPanel` | `DockSpace` | `IEditorPanel GetPanel(string id)` | `YamaEngine/Editor/EditorUI.cs` | 304 |
| `GetSelectedActors` | `EditorEngineBridge` | `List<Guid> GetSelectedActors()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 680 |
| `GetSoundClassVolume` | `EditorAudioBridge` | `float GetSoundClassVolume(string soundClassName)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 305 |
| `GetStats` | `EditorAudioBridge` | `AudioDebugStats GetStats()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 258 |
| `GetWindowFlags` | `EditorPanel` | `virtual ImGuiWindowFlags GetWindowFlags()` | `YamaEngine/Editor/EditorUI.cs` | 458 |
| `GizmoManager` | `MainEditorWindow` | `EditorGizmo GizmoManager` | `YamaEngine/Editor/MainEditorWindow.cs` | 83 |
| `GizmoVertex` | `GizmoVertex` | `GizmoVertex(Vector3 position, Vector4 color)` | `YamaEngine/Editor/GizmoSystem.cs` | 233 |
| `GridHalfExtent` | `ViewportOverlay` | `int GridHalfExtent = 50` | `YamaEngine/Editor/EditorViewport.cs` | 570 |
| `GridSize` | `ViewportOverlay` | `float GridSize = 1.0f` | `YamaEngine/Editor/EditorViewport.cs` | 568 |
| `HandleDropAsset` | `EditorViewport` | `void HandleDropAsset(string assetPath, Vector2 dropPos)` | `YamaEngine/Editor/EditorViewport.cs` | 1231 |
| `HandlePick` | `EditorViewport` | `SceneObject HandlePick(Vector2 screenPx, bool additive)` | `YamaEngine/Editor/EditorViewport.cs` | 1220 |
| `HandleShortcuts` | `UnifiedEditorModeSystem` | `void HandleShortcuts(` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 261 |
| `Handler` | `CommandRegistry` | `CommandHandler Handler` | `YamaEngine/Editor/EditorUI.cs` | 514 |
| `Handler` | `EditorShortcut` | `readonly Action<EditorContext> Handler` | `YamaEngine/Editor/EditorShortcuts.cs` | 50 |
| `HasModifier` | `EditorShortcut` | `bool HasModifier` | `YamaEngine/Editor/EditorShortcuts.cs` | 65 |
| `HeadLength` | `TransformGizmo` | `const float HeadLength = 0.25f` | `YamaEngine/Editor/GizmoSystem.cs` | 286 |
| `HeadRadius` | `TransformGizmo` | `const float HeadRadius = 0.08f` | `YamaEngine/Editor/GizmoSystem.cs` | 289 |
| `Height` | `RectangleF` | `float X, Y, Width, Height` | `YamaEngine/Editor/EditorUI.cs` | 256 |
| `Height` | `ViewportRenderTarget` | `int Height` | `YamaEngine/Editor/EditorViewport.cs` | 106 |
| `Hierarchy` | `EditorWorkspace` | `SceneHierarchyModel Hierarchy` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 272 |
| `History` | `EditorSelectionSet` | `IReadOnlyList<EditorSelectionChanged> History` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 22 |
| `HistoryCount` | `UnifiedEditorModeSystem` | `int HistoryCount` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 95 |
| `HitTest` | `EditorGizmo` | `GizmoAxis HitTest(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | `YamaEngine/Editor/EditorGizmo.cs` | 391 |
| `HitTest` | `GizmoSystem` | `GizmoAxis HitTest(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | `YamaEngine/Editor/EditorViewport.cs` | 510 |
| `HitTest` | `TransformGizmo` | `GizmoAxisHit HitTest(` | `YamaEngine/Editor/GizmoSystem.cs` | 364 |
| `HitTolerance` | `TransformGizmo` | `const float HitTolerance = 8.0f` | `YamaEngine/Editor/GizmoSystem.cs` | 298 |
| `HotReloadScriptsFromDisk` | `PieIntegration` | `CompileResult? HotReloadScriptsFromDisk()` | `YamaEngine/Editor/PieIntegration.cs` | 426 |
| `HoverAxis` | `GizmoState` | `GizmoAxisHit HoverAxis` | `YamaEngine/Editor/GizmoSystem.cs` | 102 |
| `Icon` | `ModeInfo` | `string Icon = string.Empty` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 285 |
| `Id` | `EditorPanel` | `string Id` | `YamaEngine/Editor/EditorUI.cs` | 435 |
| `Id` | `PieStateMachine` | `Guid Id` | `YamaEngine/Editor/EditorWorld.cs` | 635 |
| `Id` | `SceneHierarchyNode` | `EditorObjectId Id` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 101 |
| `ImportFromYaml` | `EditorSceneController` | `bool ImportFromYaml(string path)` | `YamaEngine/Editor/EditorSceneController.cs` | 363 |
| `ImportModel` | `EditorEngineBridge` | `Guid ImportModel(string path)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1022 |
| `ImportModelAsync` | `EditorEngineBridge` | `async Task<bool> ImportModelAsync(string filePath)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1121 |
| `ImportTexture` | `EditorEngineBridge` | `TextureHandle ImportTexture(string path)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1089 |
| `Index` | `EditorLayer` | `int Index` | `YamaEngine/Editor/EditorWorld.cs` | 50 |
| `Initialize` | `EditorEngineBridge` | `void Initialize(RHIDevice? device = null)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 275 |
| `Initialize` | `EditorPanel` | `virtual void Initialize(EditorContext ctx)` | `YamaEngine/Editor/EditorUI.cs` | 452 |
| `Initialize` | `EditorShortcutManager` | `void Initialize(EditorContext ctx)` | `YamaEngine/Editor/EditorShortcuts.cs` | 127 |
| `Initialize` | `MainEditorWindow` | `void Initialize()` | `YamaEngine/Editor/MainEditorWindow.cs` | 177 |
| `Initialize` | `PieIntegration` | `void Initialize()` | `YamaEngine/Editor/PieIntegration.cs` | 150 |
| `InitializeBackend` | `EditorAudioBridge` | `bool InitializeBackend(AudioBackendType backendType)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 232 |
| `Input` | `EditorContext` | `readonly InputSystem Input` | `YamaEngine/Editor/EditorUI.cs` | 384 |
| `Input` | `EditorEngineBridge` | `InputSystem Input` | `YamaEngine/Editor/EditorEngineBridge.cs` | 133 |
| `Inspector` | `EditorWorkspace` | `InspectorSession Inspector` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 274 |
| `Inspector` | `MainEditorWindow` | `InspectorPanel Inspector` | `YamaEngine/Editor/MainEditorWindow.cs` | 60 |
| `InspectorProperty` | `InspectorProperty` | `InspectorProperty(string path, Type valueType, object? value)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 217 |
| `Instantiate` | `EditorClipboard` | `SceneObject Instantiate(SceneObject prefabSource, Vector3 position)` | `YamaEngine/Editor/EditorWorld.cs` | 322 |
| `IntervalSeconds` | `AutoSaveSystem` | `float IntervalSeconds = 300f` | `YamaEngine/Editor/EditorWorld.cs` | 707 |
| `InverseProjectionMatrix` | `EditorCameraController` | `Matrix4x4 InverseProjectionMatrix` | `YamaEngine/Editor/EditorCameraController.cs` | 619 |
| `InverseViewMatrix` | `EditorCameraController` | `Matrix4x4 InverseViewMatrix` | `YamaEngine/Editor/EditorCameraController.cs` | 631 |
| `Invert` | `SelectionSystem` | `void Invert()` | `YamaEngine/Editor/EditorWorld.cs` | 222 |
| `Is3D` | `AudioSourceGizmoInfo` | `bool Is3D` | `YamaEngine/Editor/EditorAudioBridge.cs` | 54 |
| `IsActive` | `EditorScene` | `bool IsActive` | `YamaEngine/Editor/EditorEngineBridge.cs` | 57 |
| `IsActive` | `PrefabEditMode` | `bool IsActive` | `YamaEngine/Editor/EditorWorld.cs` | 374 |
| `IsBackendInitialized` | `EditorAudioBridge` | `bool IsBackendInitialized` | `YamaEngine/Editor/EditorAudioBridge.cs` | 218 |
| `IsClosed` | `EditorPanel` | `bool IsClosed` | `YamaEngine/Editor/EditorUI.cs` | 437 |
| `IsDirty` | `EditorSceneController` | `bool IsDirty` | `YamaEngine/Editor/EditorSceneController.cs` | 116 |
| `IsDirty` | `EditorSceneManager` | `bool IsDirty` | `YamaEngine/Editor/EditorWorld.cs` | 788 |
| `IsDirty` | `InspectorProperty` | `bool IsDirty` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 215 |
| `IsDisposed` | `EditorEngineBridge` | `bool IsDisposed` | `YamaEngine/Editor/EditorEngineBridge.cs` | 217 |
| `IsDragging` | `EditorGizmo` | `bool IsDragging` | `YamaEngine/Editor/EditorGizmo.cs` | 73 |
| `IsDragging` | `GizmoSystem` | `bool IsDragging` | `YamaEngine/Editor/EditorViewport.cs` | 409 |
| `IsFocused` | `EditorViewport` | `bool IsFocused` | `YamaEngine/Editor/EditorViewport.cs` | 803 |
| `IsGpuAvailable` | `EditorEngineBridge` | `bool IsGpuAvailable` | `YamaEngine/Editor/EditorEngineBridge.cs` | 147 |
| `IsInPlayMode` | `EditorPlayModeController` | `bool IsInPlayMode` | `YamaEngine/Editor/EditorPlayModeController.cs` | 122 |
| `IsInPlayMode` | `PieIntegration` | `bool IsInPlayMode` | `YamaEngine/Editor/PieIntegration.cs` | 85 |
| `IsLooping` | `AudioSourceGizmoInfo` | `bool IsLooping` | `YamaEngine/Editor/EditorAudioBridge.cs` | 51 |
| `IsMouseOverGizmo` | `EditorGizmo` | `bool IsMouseOverGizmo(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, List<SceneObject> selection)` | `YamaEngine/Editor/EditorGizmo.cs` | 405 |
| `IsMuted` | `AudioDebugStats` | `bool IsMuted` | `YamaEngine/Editor/EditorAudioBridge.cs` | 339 |
| `IsMuted` | `EditorAudioBridge` | `bool IsMuted` | `YamaEngine/Editor/EditorAudioBridge.cs` | 105 |
| `IsOrthographic` | `EditorCamera` | `bool IsOrthographic = false` | `YamaEngine/Editor/EditorCameraController.cs` | 101 |
| `IsOrthographic` | `EditorCameraSnapshot` | `bool IsOrthographic` | `YamaEngine/Editor/EditorCameraController.cs` | 988 |
| `IsPaused` | `EditorPlayModeController` | `bool IsPaused` | `YamaEngine/Editor/EditorPlayModeController.cs` | 128 |
| `IsPaused` | `PieIntegration` | `bool IsPaused` | `YamaEngine/Editor/PieIntegration.cs` | 91 |
| `IsPaused` | `PieStateMachine` | `bool IsPaused` | `YamaEngine/Editor/EditorWorld.cs` | 562 |
| `IsPickable` | `EditorLayer` | `bool IsPickable = true` | `YamaEngine/Editor/EditorWorld.cs` | 56 |
| `IsPlaying` | `AudioSourceGizmoInfo` | `bool IsPlaying` | `YamaEngine/Editor/EditorAudioBridge.cs` | 45 |
| `IsPlaying` | `EditorPlayModeController` | `bool IsPlaying` | `YamaEngine/Editor/EditorPlayModeController.cs` | 125 |
| `IsPlaying` | `PieIntegration` | `bool IsPlaying` | `YamaEngine/Editor/PieIntegration.cs` | 88 |
| `IsPlaying` | `PieStateMachine` | `bool IsPlaying` | `YamaEngine/Editor/EditorWorld.cs` | 560 |
| `IsPostProcessEnabled` | `EditorEngineBridge` | `bool IsPostProcessEnabled` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1359 |
| `IsRecording` | `ViewportCapture` | `bool IsRecording` | `YamaEngine/Editor/EditorViewport.cs` | 734 |
| `IsValid` | `TextureHandle` | `bool IsValid` | `YamaEngine/Editor/EditorEngineBridge.cs` | 85 |
| `IsVisible` | `EditorLayer` | `bool IsVisible = true` | `YamaEngine/Editor/EditorWorld.cs` | 54 |
| `IsVisible` | `EditorPanel` | `bool IsVisible` | `YamaEngine/Editor/EditorUI.cs` | 436 |
| `IsVisible` | `PieStateMachine` | `bool IsVisible` | `YamaEngine/Editor/EditorWorld.cs` | 645 |
| `IsVisible` | `RuntimeObject` | `bool IsVisible` | `YamaEngine/Editor/PieIntegration.cs` | 570 |
| `Items` | `EditorSelectionSet` | `IReadOnlyList<EditorObjectId> Items` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 21 |
| `Key` | `EditorShortcut` | `readonly InputKey Key` | `YamaEngine/Editor/EditorShortcuts.cs` | 44 |
| `LastDragWorldPos` | `GizmoState` | `Vector3 LastDragWorldPos` | `YamaEngine/Editor/GizmoSystem.cs` | 126 |
| `LastSaveTime` | `AutoSaveSystem` | `DateTime LastSaveTime` | `YamaEngine/Editor/EditorWorld.cs` | 711 |
| `LastTriggered` | `EditorShortcutManager` | `string LastTriggered` | `YamaEngine/Editor/EditorShortcuts.cs` | 121 |
| `Layer` | `PieStateMachine` | `int Layer` | `YamaEngine/Editor/EditorWorld.cs` | 644 |
| `LayerSystem` | `LayerSystem` | `LayerSystem()` | `YamaEngine/Editor/EditorWorld.cs` | 79 |
| `Layers` | `EditorContext` | `LayerSystem? Layers` | `YamaEngine/Editor/EditorUI.cs` | 407 |
| `Layers` | `EditorEngineBridge` | `LayerSystem Layers` | `YamaEngine/Editor/EditorEngineBridge.cs` | 130 |
| `Layers` | `LayerSystem` | `IReadOnlyList<EditorLayer> Layers` | `YamaEngine/Editor/EditorWorld.cs` | 77 |
| `Layout` | `EditorViewport` | `ViewportLayout Layout = ViewportLayout.SinglePerspective` | `YamaEngine/Editor/EditorViewport.cs` | 799 |
| `Lerp` | `EditorMathExtensions` | `static float Lerp(float a, float b, float t)` | `YamaEngine/Editor/EditorUI.cs` | 634 |
| `Level` | `ConsoleLogEntry` | `LogLevel Level` | `YamaEngine/Editor/EditorUI.cs` | 221 |
| `ListAutoSaves` | `EditorSceneController` | `string[] ListAutoSaves()` | `YamaEngine/Editor/EditorSceneController.cs` | 392 |
| `ListBackups` | `AutoSaveSystem` | `List<string> ListBackups()` | `YamaEngine/Editor/EditorWorld.cs` | 763 |
| `LoadFromFile` | `EditorTheme` | `static EditorTheme? LoadFromFile(string path)` | `YamaEngine/Editor/EditorUI.cs` | 170 |
| `LoadFromJson` | `EditorTheme` | `static EditorTheme? LoadFromJson(string json)` | `YamaEngine/Editor/EditorUI.cs` | 157 |
| `LoadLayout` | `DockSpace` | `void LoadLayout(string path)` | `YamaEngine/Editor/EditorUI.cs` | 352 |
| `LoadLayout` | `MainEditorWindow` | `void LoadLayout()` | `YamaEngine/Editor/MainEditorWindow.cs` | 1040 |
| `LoadScene` | `EditorEngineBridge` | `void LoadScene(string path)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 903 |
| `LoadScene` | `EditorSceneController` | `SceneLoadResult LoadScene(string path)` | `YamaEngine/Editor/EditorSceneController.cs` | 229 |
| `LoadScene` | `EditorSceneManager` | `bool LoadScene(string path)` | `YamaEngine/Editor/EditorWorld.cs` | 826 |
| `LocalPosition` | `SceneHierarchyNode` | `Vector3 LocalPosition` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 104 |
| `LocalRotation` | `SceneHierarchyNode` | `Quaternion LocalRotation` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 105 |
| `LocalScale` | `SceneHierarchyNode` | `Vector3 LocalScale` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 106 |
| `LookAt` | `EditorCameraController` | `void LookAt(Vector3 target)` | `YamaEngine/Editor/EditorCameraController.cs` | 488 |
| `LookSensitivity` | `ViewportCamera` | `float LookSensitivity = 0.25f` | `YamaEngine/Editor/EditorViewport.cs` | 222 |
| `MainEditorWindow` | `MainEditorWindow` | `MainEditorWindow(EditorWorld world, InputSystem input)` | `YamaEngine/Editor/MainEditorWindow.cs` | 113 |
| `MarkDirty` | `EditorSceneController` | `void MarkDirty()` | `YamaEngine/Editor/EditorSceneController.cs` | 475 |
| `MarkDirty` | `EditorSceneManager` | `void MarkDirty()` | `YamaEngine/Editor/EditorWorld.cs` | 803 |
| `MarkOverride` | `PrefabEditMode` | `void MarkOverride(string propertyName)` | `YamaEngine/Editor/EditorWorld.cs` | 391 |
| `MasterPeakLevel` | `AudioDebugStats` | `float MasterPeakLevel` | `YamaEngine/Editor/EditorAudioBridge.cs` | 333 |
| `MasterVolume` | `AudioDebugStats` | `float MasterVolume` | `YamaEngine/Editor/EditorAudioBridge.cs` | 336 |
| `MasterVolume` | `EditorAudioBridge` | `float MasterVolume` | `YamaEngine/Editor/EditorAudioBridge.cs` | 91 |
| `Matches` | `EditorShortcut` | `bool Matches(InputSystem input)` | `YamaEngine/Editor/EditorShortcuts.cs` | 81 |
| `MaterialPath` | `RuntimeObject` | `string? MaterialPath` | `YamaEngine/Editor/PieIntegration.cs` | 569 |
| `MaxBackups` | `AutoSaveSystem` | `int MaxBackups = 10` | `YamaEngine/Editor/EditorWorld.cs` | 709 |
| `MaxDistance` | `AudioSourceGizmoInfo` | `float MaxDistance` | `YamaEngine/Editor/EditorAudioBridge.cs` | 39 |
| `MaxFixedStepsPerFrame` | `EditorPlayModeController` | `int MaxFixedStepsPerFrame` | `YamaEngine/Editor/EditorPlayModeController.cs` | 140 |
| `MaxLayers` | `LayerSystem` | `const int MaxLayers = 32` | `YamaEngine/Editor/EditorWorld.cs` | 75 |
| `MeshAssetPath` | `PieStateMachine` | `string MeshAssetPath` | `YamaEngine/Editor/EditorWorld.cs` | 640 |
| `MeshPath` | `RuntimeObject` | `string? MeshPath` | `YamaEngine/Editor/PieIntegration.cs` | 568 |
| `Message` | `ConsoleLogEntry` | `string Message = string.Empty` | `YamaEngine/Editor/EditorUI.cs` | 222 |
| `Metallic` | `PieStateMachine` | `float Metallic` | `YamaEngine/Editor/EditorWorld.cs` | 642 |
| `MinDistance` | `AudioSourceGizmoInfo` | `float MinDistance` | `YamaEngine/Editor/EditorAudioBridge.cs` | 36 |
| `MinSize` | `EditorPanel` | `Vector2 MinSize` | `YamaEngine/Editor/EditorUI.cs` | 439 |
| `MissingAssets` | `SceneLoadResult` | `string[] MissingAssets` | `YamaEngine/Editor/EditorSceneController.cs` | 59 |
| `Mode` | `EditorCameraController` | `CameraMode Mode` | `YamaEngine/Editor/EditorCameraController.cs` | 259 |
| `Mode` | `EditorCameraSnapshot` | `CameraMode Mode` | `YamaEngine/Editor/EditorCameraController.cs` | 992 |
| `Mode` | `EditorGizmo` | `GizmoMode Mode` | `YamaEngine/Editor/EditorGizmo.cs` | 60 |
| `Mode` | `GizmoSystem` | `GizmoMode Mode = GizmoMode.Move` | `YamaEngine/Editor/EditorViewport.cs` | 405 |
| `Mode` | `ModeContext` | `EditorMode Mode` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 50 |
| `Mode` | `TransformGizmo` | `GizmoTransformMode Mode = GizmoTransformMode.Translate` | `YamaEngine/Editor/GizmoSystem.cs` | 306 |
| `Mode` | `ViewportCamera` | `ViewportCameraMode Mode = ViewportCameraMode.Orbit` | `YamaEngine/Editor/EditorViewport.cs` | 213 |
| `ModeSystem` | `MainEditorWindow` | `UnifiedEditorModeSystem ModeSystem` | `YamaEngine/Editor/MainEditorWindow.cs` | 76 |
| `ModelingTool` | `MainEditorWindow` | `ModelingPanel ModelingTool` | `YamaEngine/Editor/MainEditorWindow.cs` | 67 |
| `MoveObjectCommand` | `MoveObjectCommand` | `MoveObjectCommand(SceneObject target, Vector3 after)` | `YamaEngine/Editor/EditorCommands.cs` | 138 |
| `MoveSpeed` | `EditorCamera` | `float MoveSpeed = 10.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 106 |
| `MoveSpeed` | `EditorCameraController` | `float MoveSpeed` | `YamaEngine/Editor/EditorCameraController.cs` | 240 |
| `MoveSpeed` | `ViewportCamera` | `float MoveSpeed = 8.0f` | `YamaEngine/Editor/EditorViewport.cs` | 218 |
| `MuteSoundClass` | `EditorAudioBridge` | `void MuteSoundClass(string soundClassName, bool muted)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 312 |
| `Name` | `AudioSourceGizmoInfo` | `string Name` | `YamaEngine/Editor/EditorAudioBridge.cs` | 48 |
| `Name` | `BatchTransformCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 430 |
| `Name` | `CommandRegistry` | `string Name` | `YamaEngine/Editor/EditorUI.cs` | 512 |
| `Name` | `CreateObjectCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 92 |
| `Name` | `DeleteObjectCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 124 |
| `Name` | `DuplicateObjectCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 344 |
| `Name` | `EditorLayer` | `string Name` | `YamaEngine/Editor/EditorWorld.cs` | 52 |
| `Name` | `EditorScene` | `string Name` | `YamaEngine/Editor/EditorEngineBridge.cs` | 54 |
| `Name` | `EditorTheme` | `string Name = "Dark"` | `YamaEngine/Editor/EditorUI.cs` | 41 |
| `Name` | `ModeInfo` | `string Name = string.Empty` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 281 |
| `Name` | `MoveObjectCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 157 |
| `Name` | `PieStateMachine` | `string Name` | `YamaEngine/Editor/EditorWorld.cs` | 636 |
| `Name` | `RenameNodeCommand` | `string Name` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 293 |
| `Name` | `RotateObjectCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 233 |
| `Name` | `RuntimeObject` | `string Name` | `YamaEngine/Editor/PieIntegration.cs` | 564 |
| `Name` | `ScaleObjectCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 267 |
| `Name` | `SceneHierarchyNode` | `string Name` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 102 |
| `Name` | `SetObjectPropertyCommand` | `string Name` | `YamaEngine/Editor/EditorCommands.cs` | 199 |
| `NearClip` | `EditorCamera` | `float NearClip = 0.1f` | `YamaEngine/Editor/EditorCameraController.cs` | 92 |
| `NearClip` | `EditorCameraController` | `float NearClip` | `YamaEngine/Editor/EditorCameraController.cs` | 238 |
| `NearClip` | `EditorCameraSnapshot` | `float NearClip` | `YamaEngine/Editor/EditorCameraController.cs` | 986 |
| `NearClip` | `ViewportCamera` | `float NearClip = 0.1f` | `YamaEngine/Editor/EditorViewport.cs` | 207 |
| `NewId` | `struct` | `static EditorObjectId NewId()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 11 |
| `NewScene` | `EditorSceneController` | `void NewScene(string name = "Untitled")` | `YamaEngine/Editor/EditorSceneController.cs` | 291 |
| `NewScene` | `EditorSceneManager` | `void NewScene(string name = "Untitled")` | `YamaEngine/Editor/EditorWorld.cs` | 815 |
| `Nodes` | `SceneHierarchyModel` | `IReadOnlyCollection<SceneHierarchyNode> Nodes` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 151 |
| `ObjectCount` | `EditorScene` | `int ObjectCount` | `YamaEngine/Editor/EditorEngineBridge.cs` | 60 |
| `Objects` | `RuntimeWorld` | `List<RuntimeObject> Objects` | `YamaEngine/Editor/PieIntegration.cs` | 559 |
| `OnDirtyChanged` | `EditorSceneController` | `event Action<bool>? OnDirtyChanged` | `YamaEngine/Editor/EditorSceneController.cs` | 102 |
| `OnDirtyChanged` | `EditorSceneManager` | `event Action<bool>? OnDirtyChanged` | `YamaEngine/Editor/EditorWorld.cs` | 793 |
| `OnDraw` | `EditorPanel` | `abstract void OnDraw(EditorContext ctx)` | `YamaEngine/Editor/EditorUI.cs` | 455 |
| `OnError` | `EditorSceneController` | `event Action<string>? OnError` | `YamaEngine/Editor/EditorSceneController.cs` | 99 |
| `OnHotReloadCompleted` | `EditorPlayModeController` | `event Action? OnHotReloadCompleted` | `YamaEngine/Editor/EditorPlayModeController.cs` | 114 |
| `OnHotReloadCompleted` | `PieIntegration` | `event Action? OnHotReloadCompleted` | `YamaEngine/Editor/PieIntegration.cs` | 77 |
| `OnHotReloadRequested` | `EditorPlayModeController` | `event Action<ScriptStateSnapshot>? OnHotReloadRequested` | `YamaEngine/Editor/EditorPlayModeController.cs` | 364 |
| `OnHotReloadRequested` | `PieIntegration` | `event Action<ScriptStateSnapshot>? OnHotReloadRequested` | `YamaEngine/Editor/PieIntegration.cs` | 74 |
| `OnImGuiOverlay` | `EditorViewport` | `Action<Vector2> OnImGuiOverlay` | `YamaEngine/Editor/EditorViewport.cs` | 805 |
| `OnLog` | `EditorPlayModeController` | `event Action<string, LogLevel>? OnLog` | `YamaEngine/Editor/EditorPlayModeController.cs` | 108 |
| `OnLogMessage` | `EditorEngineBridge` | `event Action<string>? OnLogMessage` | `YamaEngine/Editor/EditorEngineBridge.cs` | 220 |
| `OnMasterVolumeChanged` | `EditorAudioBridge` | `event Action<float>? OnMasterVolumeChanged` | `YamaEngine/Editor/EditorAudioBridge.cs` | 80 |
| `OnModeChanged` | `UnifiedEditorModeSystem` | `event Action<EditorMode, EditorMode> OnModeChanged` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 81 |
| `OnModeChanging` | `UnifiedEditorModeSystem` | `event Func<EditorMode, EditorMode, bool> OnModeChanging` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 84 |
| `OnMuteChanged` | `EditorAudioBridge` | `event Action<bool>? OnMuteChanged` | `YamaEngine/Editor/EditorAudioBridge.cs` | 83 |
| `OnPieLog` | `PieIntegration` | `event Action<string, LogLevel>? OnPieLog` | `YamaEngine/Editor/PieIntegration.cs` | 71 |
| `OnPieStateChanged` | `PieIntegration` | `event Action<PlayModeState, PlayModeState>? OnPieStateChanged` | `YamaEngine/Editor/PieIntegration.cs` | 68 |
| `OnSceneChanged` | `EditorSceneManager` | `event Action? OnSceneChanged` | `YamaEngine/Editor/EditorWorld.cs` | 791 |
| `OnSceneLoaded` | `EditorSceneController` | `event Action<string, SceneLoadResult>? OnSceneLoaded` | `YamaEngine/Editor/EditorSceneController.cs` | 93 |
| `OnSceneNew` | `EditorSceneController` | `event Action<string>? OnSceneNew` | `YamaEngine/Editor/EditorSceneController.cs` | 96 |
| `OnSceneSaved` | `EditorSceneController` | `event Action<string, SceneFormat>? OnSceneSaved` | `YamaEngine/Editor/EditorSceneController.cs` | 90 |
| `OnSelectionChanged` | `SelectionSystem` | `event Action<IReadOnlyList<SceneObject>>? OnSelectionChanged` | `YamaEngine/Editor/EditorWorld.cs` | 156 |
| `OnStateChanged` | `EditorPlayModeController` | `event Action<PlayModeState, PlayModeState>? OnStateChanged` | `YamaEngine/Editor/EditorPlayModeController.cs` | 111 |
| `OnStateChanged` | `PieStateMachine` | `event Action<PieState, PieState>? OnStateChanged` | `YamaEngine/Editor/EditorWorld.cs` | 551 |
| `OrbitDistance` | `EditorCamera` | `float OrbitDistance = 12.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 123 |
| `OrbitDistance` | `EditorCameraSnapshot` | `float OrbitDistance` | `YamaEngine/Editor/EditorCameraController.cs` | 991 |
| `OrbitDistance` | `ViewportCamera` | `float OrbitDistance = 12.0f` | `YamaEngine/Editor/EditorViewport.cs` | 203 |
| `OrbitFocus` | `ViewportCamera` | `Vector3 OrbitFocus = Vector3.Zero` | `YamaEngine/Editor/EditorViewport.cs` | 201 |
| `OrbitRotate` | `EditorCameraController` | `void OrbitRotate(float deltaX, float deltaY)` | `YamaEngine/Editor/EditorCameraController.cs` | 334 |
| `OrbitTarget` | `EditorCamera` | `Vector3 OrbitTarget = Vector3.Zero` | `YamaEngine/Editor/EditorCameraController.cs` | 120 |
| `OrbitTarget` | `EditorCameraSnapshot` | `Vector3 OrbitTarget` | `YamaEngine/Editor/EditorCameraController.cs` | 990 |
| `Origin` | `Ray` | `Vector3 Origin` | `YamaEngine/Editor/EditorViewport.cs` | 393 |
| `OrthoViewMode` | `ViewportCamera` | `OrthoView OrthoViewMode = OrthoView.Perspective` | `YamaEngine/Editor/EditorViewport.cs` | 215 |
| `OrthographicSize` | `ViewportCamera` | `float OrthographicSize = 10.0f` | `YamaEngine/Editor/EditorViewport.cs` | 211 |
| `OrthographicWidth` | `EditorCamera` | `float OrthographicWidth = 20.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 98 |
| `OrthographicWidth` | `EditorCameraSnapshot` | `float OrthographicWidth` | `YamaEngine/Editor/EditorCameraController.cs` | 989 |
| `Outliner` | `MainEditorWindow` | `OutlinerPanel Outliner` | `YamaEngine/Editor/MainEditorWindow.cs` | 59 |
| `PIE` | `EditorEngineBridge` | `PieStateMachine PIE` | `YamaEngine/Editor/EditorEngineBridge.cs` | 127 |
| `Pan` | `EditorCameraController` | `void Pan(float deltaX, float deltaY)` | `YamaEngine/Editor/EditorCameraController.cs` | 354 |
| `PanelIds` | `DockSpace` | `IEnumerable<string> PanelIds` | `YamaEngine/Editor/EditorUI.cs` | 306 |
| `Panels` | `DockSpace` | `IEnumerable<IEditorPanel> Panels` | `YamaEngine/Editor/EditorUI.cs` | 305 |
| `Parent` | `DockNode` | `DockNode? Parent` | `YamaEngine/Editor/EditorUI.cs` | 266 |
| `Parent` | `SceneHierarchyModel` | `void Parent(EditorObjectId childId, EditorObjectId parentId)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 173 |
| `ParentId` | `SceneHierarchyNode` | `EditorObjectId? ParentId` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 103 |
| `Paste` | `EditorClipboard` | `void Paste(Vector3? position = null)` | `YamaEngine/Editor/EditorWorld.cs` | 311 |
| `Paste` | `EditorWorld` | `void Paste()` | `YamaEngine/Editor/EditorWorld.cs` | 984 |
| `Path` | `InspectorProperty` | `string Path` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 212 |
| `Pause` | `EditorPlayModeController` | `void Pause()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 255 |
| `Pause` | `PieIntegration` | `void Pause()` | `YamaEngine/Editor/PieIntegration.cs` | 257 |
| `Pause` | `PieStateMachine` | `void Pause()` | `YamaEngine/Editor/EditorWorld.cs` | 574 |
| `PauseAll` | `EditorAudioBridge` | `void PauseAll()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 192 |
| `PausePIE` | `EditorEngineBridge` | `void PausePIE()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1007 |
| `Physics` | `EditorEngineBridge` | `IPhysicsWorld? Physics` | `YamaEngine/Editor/EditorEngineBridge.cs` | 118 |
| `PhysicsBridge` | `PieIntegration` | `PhysicsBridge PhysicsBridge` | `YamaEngine/Editor/PieIntegration.cs` | 103 |
| `PhysicsRenderTargetCount` | `EditorEngineBridge` | `int PhysicsRenderTargetCount` | `YamaEngine/Editor/EditorEngineBridge.cs` | 200 |
| `Pick` | `EditorGizmo` | `SceneObject Pick(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize, uint layerMask = 0)` | `YamaEngine/Editor/EditorGizmo.cs` | 120 |
| `Pick` | `RayPicking` | `static SceneObject Pick(AssetDatabase assets, Ray ray, uint layerMask = 0)` | `YamaEngine/Editor/EditorViewport.cs` | 676 |
| `PickAndSelect` | `EditorGizmo` | `SceneObject PickAndSelect(Vector2 screenPx, ViewportCamera cam, Vector2 viewportSize,` | `YamaEngine/Editor/EditorGizmo.cs` | 128 |
| `Pie` | `EditorContext` | `PieStateMachine? Pie` | `YamaEngine/Editor/EditorUI.cs` | 406 |
| `Pie` | `EditorWorld` | `readonly PieStateMachine Pie` | `YamaEngine/Editor/EditorWorld.cs` | 912 |
| `PieIntegration` | `PieIntegration` | `PieIntegration(EngineSystems engineSystems, EntityComponentSystem ecs, AssetDatabase assetDatabase)` | `YamaEngine/Editor/PieIntegration.cs` | 118 |
| `PieStateMachine` | `PieStateMachine` | `PieStateMachine(AssetDatabase assets)` | `YamaEngine/Editor/EditorWorld.cs` | 557 |
| `Pitch` | `EditorCamera` | `float Pitch = -0.45f` | `YamaEngine/Editor/EditorCameraController.cs` | 81 |
| `Pitch` | `EditorCameraSnapshot` | `float Pitch` | `YamaEngine/Editor/EditorCameraController.cs` | 983 |
| `Play` | `EditorPlayModeController` | `void Play()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 176 |
| `Play` | `EditorWorld` | `void Play()` | `YamaEngine/Editor/EditorWorld.cs` | 962 |
| `Play` | `PieIntegration` | `void Play()` | `YamaEngine/Editor/PieIntegration.cs` | 240 |
| `Play` | `PieStateMachine` | `void Play()` | `YamaEngine/Editor/EditorWorld.cs` | 565 |
| `PlayFrameIndex` | `EditorPlayModeController` | `int PlayFrameIndex` | `YamaEngine/Editor/EditorPlayModeController.cs` | 134 |
| `PlayFrameIndex` | `PieIntegration` | `int PlayFrameIndex` | `YamaEngine/Editor/PieIntegration.cs` | 97 |
| `PlayInEditor` | `EditorEngineBridge` | `void PlayInEditor()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 989 |
| `PlayPreview` | `EditorAudioBridge` | `Guid? PlayPreview(string clipName, float volume = 1f)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 139 |
| `PlayPreview3D` | `EditorAudioBridge` | `Guid? PlayPreview3D(string clipName, Vector3 position, float volume = 1f)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 154 |
| `PlayTimeSeconds` | `EditorPlayModeController` | `float PlayTimeSeconds` | `YamaEngine/Editor/EditorPlayModeController.cs` | 131 |
| `PlayTimeSeconds` | `PieIntegration` | `float PlayTimeSeconds` | `YamaEngine/Editor/PieIntegration.cs` | 94 |
| `Pos` | `PieStateMachine` | `float[] Pos` | `YamaEngine/Editor/EditorWorld.cs` | 637 |
| `Position` | `AudioSourceGizmoInfo` | `Vector3 Position` | `YamaEngine/Editor/EditorAudioBridge.cs` | 33 |
| `Position` | `EditorCameraController` | `Vector3 Position` | `YamaEngine/Editor/EditorCameraController.cs` | 236 |
| `Position` | `EditorCameraSnapshot` | `Vector3 Position` | `YamaEngine/Editor/EditorCameraController.cs` | 981 |
| `Position` | `EditorGizmo` | `Vector3 Position` | `YamaEngine/Editor/EditorGizmo.cs` | 53 |
| `Position` | `GizmoVertex` | `Vector3 Position` | `YamaEngine/Editor/GizmoSystem.cs` | 230 |
| `Position` | `RectangleF` | `Vector2 Position` | `YamaEngine/Editor/EditorUI.cs` | 258 |
| `Position` | `RuntimeObject` | `Vector3 Position` | `YamaEngine/Editor/PieIntegration.cs` | 565 |
| `Position` | `TransformSnapshot` | `readonly Vector3 Position` | `YamaEngine/Editor/EditorPlayModeController.cs` | 70 |
| `PositionSnapEnabled` | `EditorGizmo` | `bool PositionSnapEnabled = true` | `YamaEngine/Editor/EditorGizmo.cs` | 37 |
| `PositionSnapEnabled` | `TransformGizmo` | `bool PositionSnapEnabled` | `YamaEngine/Editor/GizmoSystem.cs` | 318 |
| `PositionSnapSize` | `EditorGizmo` | `float PositionSnapSize = 0.25f` | `YamaEngine/Editor/EditorGizmo.cs` | 38 |
| `PositionSnapSize` | `TransformGizmo` | `float PositionSnapSize = 1.0f` | `YamaEngine/Editor/GizmoSystem.cs` | 321 |
| `PostUpdate` | `EditorGizmo` | `void PostUpdate(EditorContext ctx, ViewportCamera cam, Vector2 viewportSize)` | `YamaEngine/Editor/EditorGizmo.cs` | 164 |
| `PrefabEdit` | `EditorWorld` | `readonly PrefabEditMode PrefabEdit` | `YamaEngine/Editor/EditorWorld.cs` | 910 |
| `PrefabEditMode` | `PrefabEditMode` | `PrefabEditMode(AssetDatabase assets)` | `YamaEngine/Editor/EditorWorld.cs` | 378 |
| `Preset` | `EditorTheme` | `EditorThemePreset Preset = EditorThemePreset.Dark` | `YamaEngine/Editor/EditorUI.cs` | 42 |
| `PreviousMode` | `UnifiedEditorModeSystem` | `EditorMode PreviousMode` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 92 |
| `ProjectionMatrix` | `EditorCameraController` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Editor/EditorCameraController.cs` | 589 |
| `ProjectionMatrix` | `OrthoView` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Editor/EditorViewport.cs` | 266 |
| `Properties` | `InspectorSession` | `IReadOnlyDictionary<string, InspectorProperty> Properties` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 244 |
| `QuickSave` | `EditorSceneController` | `bool QuickSave()` | `YamaEngine/Editor/EditorSceneController.cs` | 202 |
| `RTV` | `ViewportRenderTarget` | `RHIDescriptorHandle RTV` | `YamaEngine/Editor/EditorViewport.cs` | 103 |
| `Ray` | `Ray` | `Ray(Vector3 origin, Vector3 dir)` | `YamaEngine/Editor/EditorViewport.cs` | 395 |
| `RayPlaneIntersect` | `TransformGizmo` | `static Vector3 RayPlaneIntersect(` | `YamaEngine/Editor/GizmoSystem.cs` | 1264 |
| `RecalculateVectors` | `EditorCamera` | `void RecalculateVectors()` | `YamaEngine/Editor/EditorCameraController.cs` | 133 |
| `ReceiveShadow` | `RuntimeObject` | `bool ReceiveShadow` | `YamaEngine/Editor/PieIntegration.cs` | 572 |
| `RecoverLastAutoSave` | `EditorSceneController` | `SceneLoadResult RecoverLastAutoSave()` | `YamaEngine/Editor/EditorSceneController.cs` | 402 |
| `Rect` | `DockNode` | `RectangleF Rect` | `YamaEngine/Editor/EditorUI.cs` | 265 |
| `RectangleF` | `RectangleF` | `RectangleF(float x, float y, float w, float h)` | `YamaEngine/Editor/EditorUI.cs` | 257 |
| `Redo` | `EditorCommandStack` | `bool Redo()` | `YamaEngine/Editor/EditorCommands.cs` | 36 |
| `Redo` | `EditorUndoStack` | `bool Redo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 89 |
| `Redo` | `EditorWorld` | `bool Redo()` | `YamaEngine/Editor/EditorWorld.cs` | 978 |
| `RedoCount` | `EditorCommandStack` | `int RedoCount` | `YamaEngine/Editor/EditorCommands.cs` | 15 |
| `RedoCount` | `EditorUndoStack` | `int RedoCount` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 64 |
| `RedoDescription` | `EditorCommandStack` | `string RedoDescription` | `YamaEngine/Editor/EditorCommands.cs` | 17 |
| `Register` | `CommandRegistry` | `void Register(string name, string description, CommandHandler handler)` | `YamaEngine/Editor/EditorUI.cs` | 517 |
| `Register` | `EditorCommandRouter` | `void Register(string name, Action<EditorWorkspace, string[]> handler)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 320 |
| `Register` | `EditorShortcutManager` | `void Register(InputKey key, bool ctrl, bool shift, bool alt,` | `YamaEngine/Editor/EditorShortcuts.cs` | 135 |
| `Register` | `EditorShortcutManager` | `void Register(InputKey key, string description, Action<EditorContext> handler)` | `YamaEngine/Editor/EditorShortcuts.cs` | 148 |
| `Register` | `EditorShortcutManager` | `void Register(InputKey key, string description, string category, Action<EditorContext> handler)` | `YamaEngine/Editor/EditorShortcuts.cs` | 151 |
| `Register` | `EditorThemeManager` | `void Register(string name, EditorTheme theme)` | `YamaEngine/Editor/EditorUI.cs` | 195 |
| `RegisterDefaults` | `EditorShortcutManager` | `void RegisterDefaults(EditorContext ctx)` | `YamaEngine/Editor/EditorShortcuts.cs` | 199 |
| `RegisterPanel` | `DockSpace` | `void RegisterPanel(IEditorPanel panel)` | `YamaEngine/Editor/EditorUI.cs` | 291 |
| `RegisterPhysicsRenderTarget` | `EditorEngineBridge` | `void RegisterPhysicsRenderTarget(int bodyIndex, string sceneObjectId)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 192 |
| `Rename` | `SceneHierarchyNode` | `void Rename(string name)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 115 |
| `RenameNodeCommand` | `RenameNodeCommand` | `RenameNodeCommand(EditorObjectId id, string newName)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 295 |
| `Render` | `DockSpace` | `void Render(EditorContext ctx)` | `YamaEngine/Editor/EditorUI.cs` | 319 |
| `Render` | `EditorPanel` | `void Render(EditorContext ctx)` | `YamaEngine/Editor/EditorUI.cs` | 460 |
| `Render` | `EditorViewport` | `void Render(float dt)` | `YamaEngine/Editor/EditorViewport.cs` | 916 |
| `Render` | `MainEditorWindow` | `void Render(float dt)` | `YamaEngine/Editor/MainEditorWindow.cs` | 216 |
| `RenderDevice` | `EditorWorld` | `readonly IRenderDevice? RenderDevice` | `YamaEngine/Editor/EditorWorld.cs` | 897 |
| `RenderTarget` | `EditorViewport` | `ViewportRenderTarget RenderTarget` | `YamaEngine/Editor/EditorViewport.cs` | 779 |
| `RenderViewportScene` | `EditorEngineBridge` | `void RenderViewportScene()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 507 |
| `Replace` | `EditorSelectionSet` | `EditorSelectionChanged Replace(IEnumerable<EditorObjectId> ids)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 24 |
| `RequestHotReload` | `EditorPlayModeController` | `void RequestHotReload()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 351 |
| `RequestHotReload` | `PieIntegration` | `void RequestHotReload()` | `YamaEngine/Editor/PieIntegration.cs` | 281 |
| `Reset` | `EditorCameraController` | `void Reset()` | `YamaEngine/Editor/EditorCameraController.cs` | 890 |
| `Reset` | `EditorGizmo` | `void Reset()` | `YamaEngine/Editor/EditorGizmo.cs` | 414 |
| `Reset` | `GizmoState` | `void Reset()` | `YamaEngine/Editor/GizmoSystem.cs` | 132 |
| `ResetTransform` | `TransformTools` | `static void ResetTransform(SelectionSystem selection, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 516 |
| `Resize` | `EditorCameraController` | `void Resize(int width, int height)` | `YamaEngine/Editor/EditorCameraController.cs` | 707 |
| `Resize` | `EditorViewport` | `void Resize(int width, int height)` | `YamaEngine/Editor/EditorViewport.cs` | 864 |
| `Resize` | `ViewportRenderTarget` | `void Resize(int width, int height)` | `YamaEngine/Editor/EditorViewport.cs` | 120 |
| `ResizeViewport` | `EditorEngineBridge` | `void ResizeViewport(int width, int height)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 475 |
| `RestoreSnapshot` | `EditorCameraController` | `void RestoreSnapshot(EditorCameraSnapshot snapshot)` | `YamaEngine/Editor/EditorCameraController.cs` | 944 |
| `RestoreStateSnapshot` | `EditorPlayModeController` | `void RestoreStateSnapshot(EditorStateSnapshot snapshot)` | `YamaEngine/Editor/EditorPlayModeController.cs` | 438 |
| `Resume` | `EditorPlayModeController` | `void Resume()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 266 |
| `Resume` | `PieIntegration` | `void Resume()` | `YamaEngine/Editor/PieIntegration.cs` | 263 |
| `Resume` | `PieStateMachine` | `void Resume()` | `YamaEngine/Editor/EditorWorld.cs` | 581 |
| `ResumeAll` | `EditorAudioBridge` | `void ResumeAll()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 198 |
| `RevertOverrides` | `PrefabEditMode` | `void RevertOverrides()` | `YamaEngine/Editor/EditorWorld.cs` | 412 |
| `RhiDevice` | `EditorEngineBridge` | `RHIDevice? RhiDevice` | `YamaEngine/Editor/EditorEngineBridge.cs` | 141 |
| `Right` | `EditorCamera` | `Vector3 Right = Vector3.UnitX` | `YamaEngine/Editor/EditorCameraController.cs` | 73 |
| `Right` | `EditorMatrixExtensions` | `static Vector3 Right(this Matrix4x4 m)` | `YamaEngine/Editor/EditorWorld.cs` | 1055 |
| `Right` | `OrthoView` | `Vector3 Right` | `YamaEngine/Editor/EditorViewport.cs` | 242 |
| `Roll` | `EditorCamera` | `float Roll = 0.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 84 |
| `Roll` | `EditorCameraSnapshot` | `float Roll` | `YamaEngine/Editor/EditorCameraController.cs` | 984 |
| `Root` | `DockSpace` | `DockNode? Root` | `YamaEngine/Editor/EditorUI.cs` | 283 |
| `Roots` | `SceneHierarchyModel` | `IReadOnlyList<SceneHierarchyNode> Roots()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 183 |
| `Rot` | `PieStateMachine` | `float[] Rot` | `YamaEngine/Editor/EditorWorld.cs` | 638 |
| `RotateObjectCommand` | `RotateObjectCommand` | `RotateObjectCommand(SceneObject target, Quaternion after)` | `YamaEngine/Editor/EditorCommands.cs` | 214 |
| `RotateSpeed` | `EditorCamera` | `float RotateSpeed = 2.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 109 |
| `RotateSpeed` | `EditorCameraController` | `float RotateSpeed` | `YamaEngine/Editor/EditorCameraController.cs` | 241 |
| `Rotation` | `EditorGizmo` | `Quaternion Rotation` | `YamaEngine/Editor/EditorGizmo.cs` | 54 |
| `Rotation` | `GizmoDelta` | `Quaternion Rotation` | `YamaEngine/Editor/EditorViewport.cs` | 548 |
| `Rotation` | `RuntimeObject` | `Quaternion Rotation` | `YamaEngine/Editor/PieIntegration.cs` | 566 |
| `Rotation` | `TransformSnapshot` | `readonly Quaternion Rotation` | `YamaEngine/Editor/EditorPlayModeController.cs` | 71 |
| `RotationSnapDegrees` | `EditorGizmo` | `float RotationSnapDegrees = 15.0f` | `YamaEngine/Editor/EditorGizmo.cs` | 40 |
| `RotationSnapDegrees` | `TransformGizmo` | `float RotationSnapDegrees = 15.0f` | `YamaEngine/Editor/GizmoSystem.cs` | 327 |
| `RotationSnapEnabled` | `EditorGizmo` | `bool RotationSnapEnabled = true` | `YamaEngine/Editor/EditorGizmo.cs` | 39 |
| `RotationSnapEnabled` | `TransformGizmo` | `bool RotationSnapEnabled` | `YamaEngine/Editor/GizmoSystem.cs` | 324 |
| `Roughness` | `PieStateMachine` | `float Roughness` | `YamaEngine/Editor/EditorWorld.cs` | 643 |
| `Save` | `AutoSaveSystem` | `void Save()` | `YamaEngine/Editor/EditorWorld.cs` | 735 |
| `SaveLayout` | `DockSpace` | `void SaveLayout(string path)` | `YamaEngine/Editor/EditorUI.cs` | 324 |
| `SaveLayout` | `MainEditorWindow` | `void SaveLayout()` | `YamaEngine/Editor/MainEditorWindow.cs` | 1026 |
| `SaveScene` | `EditorEngineBridge` | `void SaveScene(string path)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 880 |
| `SaveScene` | `EditorSceneController` | `bool SaveScene(string path)` | `YamaEngine/Editor/EditorSceneController.cs` | 164 |
| `SaveScene` | `EditorSceneManager` | `bool SaveScene()` | `YamaEngine/Editor/EditorWorld.cs` | 838 |
| `SaveSceneAs` | `EditorSceneController` | `bool SaveSceneAs(string path, SceneFormat format)` | `YamaEngine/Editor/EditorSceneController.cs` | 215 |
| `SaveSceneAs` | `EditorSceneManager` | `bool SaveSceneAs(string path)` | `YamaEngine/Editor/EditorWorld.cs` | 846 |
| `SaveToFile` | `EditorTheme` | `void SaveToFile(string path)` | `YamaEngine/Editor/EditorUI.cs` | 164 |
| `SaveToJson` | `EditorTheme` | `string SaveToJson()` | `YamaEngine/Editor/EditorUI.cs` | 151 |
| `SavedCameraFov` | `ModeContext` | `float SavedCameraFov` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 56 |
| `SavedCameraPosition` | `ModeContext` | `Vector3 SavedCameraPosition` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 54 |
| `SavedCameraRotation` | `ModeContext` | `Vector3 SavedCameraRotation` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 55 |
| `SavedGizmoMode` | `ModeContext` | `GizmoMode SavedGizmoMode` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 51 |
| `SavedGridVisible` | `ModeContext` | `bool SavedGridVisible` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 53 |
| `SavedRenderMode` | `ModeContext` | `string SavedRenderMode` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 52 |
| `Scale` | `EditorGizmo` | `Vector3 Scale` | `YamaEngine/Editor/EditorGizmo.cs` | 55 |
| `Scale` | `GizmoDelta` | `Vector3 Scale` | `YamaEngine/Editor/EditorViewport.cs` | 547 |
| `Scale` | `RuntimeObject` | `Vector3 Scale` | `YamaEngine/Editor/PieIntegration.cs` | 567 |
| `Scale` | `TransformSnapshot` | `readonly Vector3 Scale` | `YamaEngine/Editor/EditorPlayModeController.cs` | 72 |
| `ScaleObjectCommand` | `ScaleObjectCommand` | `ScaleObjectCommand(SceneObject target, Vector3 after)` | `YamaEngine/Editor/EditorCommands.cs` | 248 |
| `ScaleSnapEnabled` | `EditorGizmo` | `bool ScaleSnapEnabled = false` | `YamaEngine/Editor/EditorGizmo.cs` | 41 |
| `ScaleSnapEnabled` | `TransformGizmo` | `bool ScaleSnapEnabled` | `YamaEngine/Editor/GizmoSystem.cs` | 330 |
| `ScaleSnapSize` | `EditorGizmo` | `float ScaleSnapSize = 0.25f` | `YamaEngine/Editor/EditorGizmo.cs` | 42 |
| `ScaleSnapSize` | `TransformGizmo` | `float ScaleSnapSize = 0.1f` | `YamaEngine/Editor/GizmoSystem.cs` | 333 |
| `SceneHierarchyNode` | `SceneHierarchyNode` | `SceneHierarchyNode(EditorObjectId id, string name)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 109 |
| `SceneManager` | `EditorContext` | `EditorSceneManager? SceneManager` | `YamaEngine/Editor/EditorUI.cs` | 405 |
| `SceneManager` | `EditorSceneController` | `SceneManager SceneManager` | `YamaEngine/Editor/EditorSceneController.cs` | 107 |
| `SceneManager` | `EditorWorld` | `readonly EditorSceneManager SceneManager` | `YamaEngine/Editor/EditorWorld.cs` | 902 |
| `SceneName` | `RuntimeWorld` | `string SceneName` | `YamaEngine/Editor/PieIntegration.cs` | 558 |
| `Scl` | `PieStateMachine` | `float[] Scl` | `YamaEngine/Editor/EditorWorld.cs` | 639 |
| `ScreenSize` | `EditorGizmo` | `float ScreenSize` | `YamaEngine/Editor/EditorGizmo.cs` | 74 |
| `ScreenSize` | `GizmoSystem` | `float ScreenSize = 80.0f` | `YamaEngine/Editor/EditorViewport.cs` | 411 |
| `ScreenSize` | `TransformGizmo` | `float ScreenSize = 80.0f` | `YamaEngine/Editor/GizmoSystem.cs` | 315 |
| `ScreenToWorldRay` | `EditorCameraController` | `(Vector3 Origin, Vector3 Direction) ScreenToWorldRay(` | `YamaEngine/Editor/EditorCameraController.cs` | 666 |
| `ScreenToWorldRay` | `EditorCameraController` | `(Vector3 Origin, Vector3 Direction) ScreenToWorldRay(` | `YamaEngine/Editor/EditorCameraController.cs` | 696 |
| `ScreenToWorldRay` | `OrthoView` | `Ray ScreenToWorldRay(Vector2 screenPx, Vector2 viewportSize)` | `YamaEngine/Editor/EditorViewport.cs` | 362 |
| `ScriptCount` | `SceneLoadResult` | `int ScriptCount` | `YamaEngine/Editor/EditorSceneController.cs` | 56 |
| `ScriptEngine` | `PieIntegration` | `ScriptEngine ScriptEngine` | `YamaEngine/Editor/PieIntegration.cs` | 100 |
| `ScriptFields` | `EditorStateSnapshot` | `Dictionary<int, Dictionary<string, Dictionary<string, object?>>> ScriptFields` | `YamaEngine/Editor/EditorPlayModeController.cs` | 61 |
| `ScriptTypeName` | `ScriptComponentRef` | `string ScriptTypeName` | `YamaEngine/Editor/PieIntegration.cs` | 581 |
| `Select` | `SelectionSystem` | `void Select(SceneObject obj, bool additive = false)` | `YamaEngine/Editor/EditorWorld.cs` | 164 |
| `Select` | `SelectionSystem` | `void Select(IEnumerable<SceneObject> objects, bool additive = false)` | `YamaEngine/Editor/EditorWorld.cs` | 176 |
| `SelectActor` | `EditorEngineBridge` | `void SelectActor(Guid actorId, bool additive = false)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 666 |
| `SelectAll` | `EditorWorld` | `void SelectAll()` | `YamaEngine/Editor/EditorWorld.cs` | 1014 |
| `SelectAll` | `SelectionSystem` | `void SelectAll()` | `YamaEngine/Editor/EditorWorld.cs` | 252 |
| `SelectByLayer` | `SelectionSystem` | `void SelectByLayer(int layerIndex)` | `YamaEngine/Editor/EditorWorld.cs` | 205 |
| `Selected` | `SelectionSystem` | `IReadOnlyList<SceneObject> Selected` | `YamaEngine/Editor/EditorWorld.cs` | 158 |
| `Selection` | `EditorContext` | `SelectionSystem? Selection` | `YamaEngine/Editor/EditorUI.cs` | 403 |
| `Selection` | `EditorEngineBridge` | `SelectionSystem Selection` | `YamaEngine/Editor/EditorEngineBridge.cs` | 124 |
| `Selection` | `EditorWorkspace` | `EditorSelectionSet Selection` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 273 |
| `Selection` | `EditorWorld` | `readonly SelectionSystem Selection` | `YamaEngine/Editor/EditorWorld.cs` | 904 |
| `SelectionSystem` | `SelectionSystem` | `SelectionSystem(AssetDatabase assets)` | `YamaEngine/Editor/EditorWorld.cs` | 161 |
| `Serialize` | `LayerSystem` | `string Serialize()` | `YamaEngine/Editor/EditorWorld.cs` | 131 |
| `Services` | `EditorWorkspace` | `Dictionary<string, object> Services` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 276 |
| `SetActive` | `EditorThemeManager` | `void SetActive(string name)` | `YamaEngine/Editor/EditorUI.cs` | 205 |
| `SetActive` | `TransformGizmo` | `void SetActive(bool active)` | `YamaEngine/Editor/GizmoSystem.cs` | 1147 |
| `SetActorTransform` | `EditorEngineBridge` | `void SetActorTransform(Guid actorId, Vector3 pos, Quaternion rot, Vector3 scale)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 832 |
| `SetAspect` | `OrthoView` | `void SetAspect(float aspect)` | `YamaEngine/Editor/EditorViewport.cs` | 246 |
| `SetCvar` | `CommandRegistry` | `void SetCvar(string name, string value)` | `YamaEngine/Editor/EditorUI.cs` | 528 |
| `SetEulerImmediate` | `EditorCameraController` | `void SetEulerImmediate(float yaw, float pitch, float roll)` | `YamaEngine/Editor/EditorCameraController.cs` | 819 |
| `SetFieldOfViewImmediate` | `EditorCameraController` | `void SetFieldOfViewImmediate(float fovDegrees)` | `YamaEngine/Editor/EditorCameraController.cs` | 845 |
| `SetHoverAxis` | `TransformGizmo` | `void SetHoverAxis(GizmoAxisHit axis)` | `YamaEngine/Editor/GizmoSystem.cs` | 1141 |
| `SetMode` | `EditorGizmo` | `void SetMode(GizmoMode mode)` | `YamaEngine/Editor/EditorGizmo.cs` | 90 |
| `SetObjectPropertyCommand` | `SetObjectPropertyCommand` | `SetObjectPropertyCommand(` | `YamaEngine/Editor/EditorCommands.cs` | 174 |
| `SetOrbitDistanceImmediate` | `EditorCameraController` | `void SetOrbitDistanceImmediate(float distance)` | `YamaEngine/Editor/EditorCameraController.cs` | 838 |
| `SetOrbitTargetImmediate` | `EditorCameraController` | `void SetOrbitTargetImmediate(Vector3 target)` | `YamaEngine/Editor/EditorCameraController.cs` | 831 |
| `SetOrthographicImmediate` | `EditorCameraController` | `void SetOrthographicImmediate(bool orthographic)` | `YamaEngine/Editor/EditorCameraController.cs` | 852 |
| `SetPanelVisible` | `DockSpace` | `void SetPanelVisible(string id, bool visible)` | `YamaEngine/Editor/EditorUI.cs` | 308 |
| `SetPositionImmediate` | `EditorCameraController` | `void SetPositionImmediate(Vector3 position)` | `YamaEngine/Editor/EditorCameraController.cs` | 812 |
| `SetPostProcessBloom` | `EditorEngineBridge` | `void SetPostProcessBloom(float intensity)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1350 |
| `SetPostProcessDOF` | `EditorEngineBridge` | `void SetPostProcessDOF(float focusDistance)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1353 |
| `SetPostProcessEnabled` | `EditorEngineBridge` | `void SetPostProcessEnabled(bool enabled)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1362 |
| `SetSoundClassVolume` | `EditorAudioBridge` | `void SetSoundClassVolume(string soundClassName, float volume)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 299 |
| `SetViewBack` | `EditorCameraController` | `void SetViewBack()` | `YamaEngine/Editor/EditorCameraController.cs` | 535 |
| `SetViewBottom` | `EditorCameraController` | `void SetViewBottom()` | `YamaEngine/Editor/EditorCameraController.cs` | 519 |
| `SetViewFront` | `EditorCameraController` | `void SetViewFront()` | `YamaEngine/Editor/EditorCameraController.cs` | 527 |
| `SetViewLeft` | `EditorCameraController` | `void SetViewLeft()` | `YamaEngine/Editor/EditorCameraController.cs` | 543 |
| `SetViewPerspective` | `EditorCameraController` | `void SetViewPerspective()` | `YamaEngine/Editor/EditorCameraController.cs` | 559 |
| `SetViewRight` | `EditorCameraController` | `void SetViewRight()` | `YamaEngine/Editor/EditorCameraController.cs` | 551 |
| `SetViewTop` | `EditorCameraController` | `void SetViewTop()` | `YamaEngine/Editor/EditorCameraController.cs` | 511 |
| `SetVisible` | `LayerSystem` | `void SetVisible(int index, bool visible)` | `YamaEngine/Editor/EditorWorld.cs` | 108 |
| `ShaftRadius` | `TransformGizmo` | `const float ShaftRadius = 0.03f` | `YamaEngine/Editor/GizmoSystem.cs` | 283 |
| `Shift` | `EditorShortcut` | `readonly bool Shift` | `YamaEngine/Editor/EditorShortcuts.cs` | 46 |
| `ShortName` | `ModeInfo` | `string ShortName = string.Empty` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 283 |
| `Shortcut` | `ModeInfo` | `string Shortcut = string.Empty` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 287 |
| `Shortcuts` | `EditorShortcutManager` | `IReadOnlyList<EditorShortcut> Shortcuts` | `YamaEngine/Editor/EditorShortcuts.cs` | 124 |
| `Shortcuts` | `MainEditorWindow` | `EditorShortcutManager Shortcuts` | `YamaEngine/Editor/MainEditorWindow.cs` | 82 |
| `ShowGrid` | `EditorViewport` | `bool ShowGrid` | `YamaEngine/Editor/EditorViewport.cs` | 787 |
| `ShowGrid` | `ViewportOverlay` | `bool ShowGrid = true` | `YamaEngine/Editor/EditorViewport.cs` | 560 |
| `ShowHistogram` | `ViewportPostProcessPreview` | `bool ShowHistogram = false` | `YamaEngine/Editor/EditorViewport.cs` | 650 |
| `ShowSelectionBounds` | `ViewportOverlay` | `bool ShowSelectionBounds = true` | `YamaEngine/Editor/EditorViewport.cs` | 566 |
| `ShowWorldAxes` | `ViewportOverlay` | `bool ShowWorldAxes = true` | `YamaEngine/Editor/EditorViewport.cs` | 564 |
| `Size` | `DockSpace` | `Vector2 Size` | `YamaEngine/Editor/EditorUI.cs` | 282 |
| `Size` | `RectangleF` | `Vector2 Size` | `YamaEngine/Editor/EditorUI.cs` | 259 |
| `SmoothFactor` | `EditorCamera` | `float SmoothFactor = 8.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 115 |
| `SnapToGrid` | `TransformTools` | `static void SnapToGrid(SelectionSystem selection, float gridSize, EditorCommandStack undo)` | `YamaEngine/Editor/EditorWorld.cs` | 503 |
| `Source` | `ConsoleLogEntry` | `string Source = string.Empty` | `YamaEngine/Editor/EditorUI.cs` | 224 |
| `Space` | `TransformGizmo` | `GizmoCoordinateSpace Space = GizmoCoordinateSpace.World` | `YamaEngine/Editor/GizmoSystem.cs` | 309 |
| `SpawnEntity` | `EditorPlayModeController` | `int SpawnEntity(string name, Vector3 position, Quaternion? rotation = null, Vector3? scale = null)` | `YamaEngine/Editor/EditorPlayModeController.cs` | 481 |
| `SpawnedEntities` | `EditorStateSnapshot` | `List<int> SpawnedEntities` | `YamaEngine/Editor/EditorPlayModeController.cs` | 64 |
| `StartRecording` | `ViewportCapture` | `void StartRecording()` | `YamaEngine/Editor/EditorViewport.cs` | 757 |
| `State` | `EditorPlayModeController` | `PlayModeState State` | `YamaEngine/Editor/EditorPlayModeController.cs` | 119 |
| `State` | `PieIntegration` | `PlayModeState State` | `YamaEngine/Editor/PieIntegration.cs` | 82 |
| `State` | `PieStateMachine` | `PieState State` | `YamaEngine/Editor/EditorWorld.cs` | 549 |
| `State` | `TransformGizmo` | `GizmoState State` | `YamaEngine/Editor/GizmoSystem.cs` | 312 |
| `Stats` | `MainEditorWindow` | `StatsPanel Stats` | `YamaEngine/Editor/MainEditorWindow.cs` | 64 |
| `StatusText` | `AutoSaveSystem` | `string StatusText = ""` | `YamaEngine/Editor/EditorWorld.cs` | 713 |
| `StepFrame` | `PieStateMachine` | `void StepFrame()` | `YamaEngine/Editor/EditorWorld.cs` | 588 |
| `StepSingleFrame` | `EditorPlayModeController` | `void StepSingleFrame(float deltaTime = 1f / 60f)` | `YamaEngine/Editor/EditorPlayModeController.cs` | 525 |
| `StepSingleFrame` | `PieIntegration` | `void StepSingleFrame(float deltaTime = 1f / 60f)` | `YamaEngine/Editor/PieIntegration.cs` | 275 |
| `Stop` | `EditorPlayModeController` | `void Stop()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 217 |
| `Stop` | `EditorWorld` | `void Stop()` | `YamaEngine/Editor/EditorWorld.cs` | 965 |
| `Stop` | `PieIntegration` | `void Stop()` | `YamaEngine/Editor/PieIntegration.cs` | 251 |
| `Stop` | `PieStateMachine` | `void Stop()` | `YamaEngine/Editor/EditorWorld.cs` | 595 |
| `StopAll` | `EditorAudioBridge` | `void StopAll()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 204 |
| `StopAllPreviews` | `EditorAudioBridge` | `void StopAllPreviews()` | `YamaEngine/Editor/EditorAudioBridge.cs` | 174 |
| `StopPIE` | `EditorEngineBridge` | `void StopPIE()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 998 |
| `StopPreview` | `EditorAudioBridge` | `void StopPreview(Guid instanceId)` | `YamaEngine/Editor/EditorAudioBridge.cs` | 167 |
| `StopRecording` | `ViewportCapture` | `string StopRecording()` | `YamaEngine/Editor/EditorViewport.cs` | 760 |
| `Success` | `SceneLoadResult` | `bool Success` | `YamaEngine/Editor/EditorSceneController.cs` | 50 |
| `SwitchBack` | `UnifiedEditorModeSystem` | `bool SwitchBack()` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 186 |
| `SwitchTo` | `UnifiedEditorModeSystem` | `bool SwitchTo(EditorMode mode, string description = "")` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 154 |
| `SyncSnapSettings` | `EditorGizmo` | `void SyncSnapSettings(SnapSettings snap)` | `YamaEngine/Editor/EditorGizmo.cs` | 102 |
| `TargetFps` | `ViewportCapture` | `int TargetFps = 30` | `YamaEngine/Editor/EditorViewport.cs` | 736 |
| `TerrainEditor` | `MainEditorWindow` | `TerrainEditorPanel TerrainEditor` | `YamaEngine/Editor/MainEditorWindow.cs` | 66 |
| `TextureHandle` | `TextureHandle` | `TextureHandle(Guid guid, string assetPath)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 87 |
| `Theme` | `EditorContext` | `EditorTheme Theme` | `YamaEngine/Editor/EditorUI.cs` | 385 |
| `Tick` | `EditorEngineBridge` | `void Tick(float dt)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1155 |
| `Tick` | `EditorPlayModeController` | `void Tick(float deltaTime)` | `YamaEngine/Editor/EditorPlayModeController.cs` | 291 |
| `Tick` | `PieIntegration` | `void Tick(float deltaTime)` | `YamaEngine/Editor/PieIntegration.cs` | 300 |
| `Time` | `ConsoleLogEntry` | `DateTime Time` | `YamaEngine/Editor/EditorUI.cs` | 220 |
| `Title` | `EditorPanel` | `string Title` | `YamaEngine/Editor/EditorUI.cs` | 434 |
| `ToEuler` | `EditorMathExtensions` | `static Vector3 ToEuler(this Quaternion q)` | `YamaEngine/Editor/EditorUI.cs` | 600 |
| `ToEulerDegrees` | `EditorMathExtensions` | `static Vector3 ToEulerDegrees(this Quaternion q)` | `YamaEngine/Editor/EditorUI.cs` | 630 |
| `ToString` | `EditorScene` | `override string ToString()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 65 |
| `ToString` | `TextureHandle` | `override string ToString()` | `YamaEngine/Editor/EditorEngineBridge.cs` | 99 |
| `ToString` | `struct` | `override string ToString()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 12 |
| `Toggle` | `EditorSelectionSet` | `bool Toggle(EditorObjectId id)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 36 |
| `TogglePause` | `EditorPlayModeController` | `void TogglePause()` | `YamaEngine/Editor/EditorPlayModeController.cs` | 277 |
| `TogglePause` | `EditorWorld` | `void TogglePause()` | `YamaEngine/Editor/EditorWorld.cs` | 968 |
| `TogglePause` | `PieIntegration` | `void TogglePause()` | `YamaEngine/Editor/PieIntegration.cs` | 269 |
| `TogglePostProcess` | `EditorEngineBridge` | `void TogglePostProcess(PostProcessEffectType effect)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1356 |
| `ToggleSpace` | `EditorGizmo` | `void ToggleSpace()` | `YamaEngine/Editor/EditorGizmo.cs` | 96 |
| `Tonemap` | `ViewportPostProcessPreview` | `TonemapOperator Tonemap = TonemapOperator.ACES` | `YamaEngine/Editor/EditorViewport.cs` | 648 |
| `Toolbar` | `MainEditorWindow` | `ToolbarPanel Toolbar` | `YamaEngine/Editor/MainEditorWindow.cs` | 62 |
| `TotalClipCount` | `AudioDebugStats` | `int TotalClipCount` | `YamaEngine/Editor/EditorAudioBridge.cs` | 330 |
| `TransformGizmo` | `TransformGizmo` | `TransformGizmo()` | `YamaEngine/Editor/GizmoSystem.cs` | 342 |
| `TransformSnapshot` | `TransformSnapshot` | `TransformSnapshot(Vector3 position, Quaternion rotation, Vector3 scale)` | `YamaEngine/Editor/EditorPlayModeController.cs` | 74 |
| `Transforms` | `EditorStateSnapshot` | `Dictionary<int, TransformSnapshot> Transforms` | `YamaEngine/Editor/EditorPlayModeController.cs` | 58 |
| `Translation` | `EditorMatrixExtensions` | `static Vector3 Translation(this Matrix4x4 m)` | `YamaEngine/Editor/EditorWorld.cs` | 1057 |
| `Translation` | `GizmoDelta` | `Vector3 Translation` | `YamaEngine/Editor/EditorViewport.cs` | 546 |
| `TryGet` | `SceneHierarchyModel` | `bool TryGet(EditorObjectId id, out SceneHierarchyNode node)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 161 |
| `TrySet` | `InspectorProperty` | `bool TrySet(object? value, out string error)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 224 |
| `Type` | `DockNode` | `DockNodeType Type = DockNodeType.Empty` | `YamaEngine/Editor/EditorUI.cs` | 264 |
| `Undo` | `BatchTransformCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 416 |
| `Undo` | `BatchTransformCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 433 |
| `Undo` | `CreateObjectCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 84 |
| `Undo` | `CreateObjectCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 95 |
| `Undo` | `DeleteObjectCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 116 |
| `Undo` | `DeleteObjectCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 127 |
| `Undo` | `DuplicateObjectCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 307 |
| `Undo` | `DuplicateObjectCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 347 |
| `Undo` | `EditorCommandStack` | `bool Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 27 |
| `Undo` | `EditorContext` | `EditorCommandStack? Undo` | `YamaEngine/Editor/EditorUI.cs` | 404 |
| `Undo` | `EditorUndoStack` | `bool Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 81 |
| `Undo` | `EditorWorkspace` | `EditorUndoStack Undo` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 275 |
| `Undo` | `EditorWorld` | `bool Undo()` | `YamaEngine/Editor/EditorWorld.cs` | 975 |
| `Undo` | `MoveObjectCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 151 |
| `Undo` | `MoveObjectCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 160 |
| `Undo` | `RenameNodeCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 310 |
| `Undo` | `RotateObjectCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 227 |
| `Undo` | `RotateObjectCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 236 |
| `Undo` | `ScaleObjectCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 261 |
| `Undo` | `ScaleObjectCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 270 |
| `Undo` | `SetObjectPropertyCommand` | `void Undo()` | `YamaEngine/Editor/EditorCommands.cs` | 194 |
| `Undo` | `SetObjectPropertyCommand` | `void Undo(EditorWorkspace workspace)` | `YamaEngine/Editor/EditorCommands.cs` | 202 |
| `UndoCount` | `EditorCommandStack` | `int UndoCount` | `YamaEngine/Editor/EditorCommands.cs` | 14 |
| `UndoCount` | `EditorUndoStack` | `int UndoCount` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 63 |
| `UndoDescription` | `EditorCommandStack` | `string UndoDescription` | `YamaEngine/Editor/EditorCommands.cs` | 16 |
| `Unregister` | `CommandRegistry` | `bool Unregister(string name)` | `YamaEngine/Editor/EditorUI.cs` | 523 |
| `Unregister` | `EditorShortcutManager` | `bool Unregister(InputKey key, bool ctrl, bool shift, bool alt)` | `YamaEngine/Editor/EditorShortcuts.cs` | 154 |
| `UnregisterPanel` | `DockSpace` | `void UnregisterPanel(string id)` | `YamaEngine/Editor/EditorUI.cs` | 298 |
| `Up` | `EditorCamera` | `Vector3 Up = Vector3.UnitY` | `YamaEngine/Editor/EditorCameraController.cs` | 70 |
| `Up` | `EditorMatrixExtensions` | `static Vector3 Up(this Matrix4x4 m)` | `YamaEngine/Editor/EditorWorld.cs` | 1053 |
| `Up` | `OrthoView` | `Vector3 Up` | `YamaEngine/Editor/EditorViewport.cs` | 243 |
| `Update` | `AutoSaveSystem` | `void Update(float dt)` | `YamaEngine/Editor/EditorWorld.cs` | 723 |
| `Update` | `EditorCameraController` | `void Update(float deltaTime)` | `YamaEngine/Editor/EditorCameraController.cs` | 722 |
| `Update` | `EditorShortcutManager` | `void Update(EditorContext ctx)` | `YamaEngine/Editor/EditorShortcuts.cs` | 166 |
| `Update` | `EditorViewport` | `void Update(InputSystem input, float dt)` | `YamaEngine/Editor/EditorViewport.cs` | 873 |
| `Update` | `EditorWorld` | `void Update(float dt)` | `YamaEngine/Editor/EditorWorld.cs` | 954 |
| `Update` | `OrthoView` | `void Update(InputSystem input, float dt, bool viewportFocused)` | `YamaEngine/Editor/EditorViewport.cs` | 290 |
| `UpdateDrag` | `GizmoSystem` | `GizmoDelta UpdateDrag(Vector2 screenPos, ViewportCamera cam, Vector2 viewportSize)` | `YamaEngine/Editor/EditorViewport.cs` | 446 |
| `UpdateDrag` | `TransformGizmo` | `void UpdateDrag(Vector3 currentWorldPos)` | `YamaEngine/Editor/GizmoSystem.cs` | 1127 |
| `UseWorldSpace` | `EditorGizmo` | `bool UseWorldSpace` | `YamaEngine/Editor/EditorGizmo.cs` | 66 |
| `UseWorldSpace` | `GizmoSystem` | `bool UseWorldSpace = false` | `YamaEngine/Editor/EditorViewport.cs` | 413 |
| `Validate` | `SceneHierarchyModel` | `IReadOnlyList<string> Validate()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 192 |
| `Value` | `InspectorProperty` | `object? Value` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 214 |
| `ValueType` | `InspectorProperty` | `Type ValueType` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 213 |
| `Vector3` | `EditorCamera` | `Vector3 Position = new Vector3(0.0f, 5.0f, 10.0f)` | `YamaEngine/Editor/EditorCameraController.cs` | 64 |
| `Vector3` | `EditorCamera` | `Vector3 Forward = new Vector3(0.0f, -0.45f, -0.89f)` | `YamaEngine/Editor/EditorCameraController.cs` | 67 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 AxisX = new Vector4(1.0f, 0.2f, 0.2f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 158 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 AxisY = new Vector4(0.2f, 1.0f, 0.2f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 161 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 AxisZ = new Vector4(0.2f, 0.4f, 1.0f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 164 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 AxisXHighlight = new Vector4(1.0f, 0.5f, 0.5f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 167 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 AxisYHighlight = new Vector4(0.5f, 1.0f, 0.5f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 170 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 AxisZHighlight = new Vector4(0.5f, 0.6f, 1.0f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 173 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 PlaneXY = new Vector4(0.2f, 0.4f, 1.0f, 0.25f)` | `YamaEngine/Editor/GizmoSystem.cs` | 176 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 PlaneXZ = new Vector4(0.2f, 1.0f, 0.2f, 0.25f)` | `YamaEngine/Editor/GizmoSystem.cs` | 179 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 PlaneYZ = new Vector4(1.0f, 0.2f, 0.2f, 0.25f)` | `YamaEngine/Editor/GizmoSystem.cs` | 182 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 ScreenColor = new Vector4(0.8f, 0.8f, 0.8f, 1.0f)` | `YamaEngine/Editor/GizmoSystem.cs` | 185 |
| `Vector4` | `GizmoColors` | `static readonly Vector4 Inactive = new Vector4(0.5f, 0.5f, 0.5f, 0.6f)` | `YamaEngine/Editor/GizmoSystem.cs` | 188 |
| `ViewMatrix` | `EditorCameraController` | `Matrix4x4 ViewMatrix` | `YamaEngine/Editor/EditorCameraController.cs` | 574 |
| `ViewMatrix` | `OrthoView` | `Matrix4x4 ViewMatrix` | `YamaEngine/Editor/EditorViewport.cs` | 252 |
| `ViewProjection` | `OrthoView` | `Matrix4x4 ViewProjection` | `YamaEngine/Editor/EditorViewport.cs` | 282 |
| `ViewProjectionMatrix` | `EditorCameraController` | `Matrix4x4 ViewProjectionMatrix` | `YamaEngine/Editor/EditorCameraController.cs` | 616 |
| `Viewport` | `MainEditorWindow` | `EditorViewport Viewport` | `YamaEngine/Editor/MainEditorWindow.cs` | 52 |
| `ViewportCapture` | `ViewportCapture` | `ViewportCapture(RHIDevice device, string outputDir)` | `YamaEngine/Editor/EditorViewport.cs` | 738 |
| `ViewportFly` | `EditorEngineBridge` | `void ViewportFly(float forward, float strafe, float vertical)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1328 |
| `ViewportHeight` | `EditorEngineBridge` | `int ViewportHeight` | `YamaEngine/Editor/EditorEngineBridge.cs` | 211 |
| `ViewportMouseDrag` | `EditorEngineBridge` | `void ViewportMouseDrag(float deltaX, float deltaY, bool altHeld, bool middleButton)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1310 |
| `ViewportPan` | `EditorEngineBridge` | `void ViewportPan(float deltaX, float deltaY)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1316 |
| `ViewportRenderTarget` | `ViewportRenderTarget` | `ViewportRenderTarget(RHIDevice device, int width, int height)` | `YamaEngine/Editor/EditorViewport.cs` | 111 |
| `ViewportSwapChain` | `EditorEngineBridge` | `RHISwapChain? ViewportSwapChain` | `YamaEngine/Editor/EditorEngineBridge.cs` | 144 |
| `ViewportWidth` | `EditorEngineBridge` | `int ViewportWidth` | `YamaEngine/Editor/EditorEngineBridge.cs` | 208 |
| `ViewportZoom` | `EditorEngineBridge` | `void ViewportZoom(float delta)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 1322 |
| `WalkDepthFirst` | `SceneHierarchyNode` | `IEnumerable<SceneHierarchyNode> WalkDepthFirst()` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 138 |
| `Width` | `ViewportRenderTarget` | `int Width` | `YamaEngine/Editor/EditorViewport.cs` | 105 |
| `WindowLabel` | `EditorPanel` | `string WindowLabel` | `YamaEngine/Editor/EditorUI.cs` | 442 |
| `World` | `EditorContext` | `readonly EditorWorld World` | `YamaEngine/Editor/EditorUI.cs` | 381 |
| `WorldToNDC` | `EditorCameraController` | `Vector3 WorldToNDC(Vector3 worldPos)` | `YamaEngine/Editor/EditorCameraController.cs` | 651 |
| `WorldToScreen` | `OrthoView` | `Vector3 WorldToScreen(Vector3 world)` | `YamaEngine/Editor/EditorViewport.cs` | 354 |
| `Yaw` | `EditorCamera` | `float Yaw = -0.45f` | `YamaEngine/Editor/EditorCameraController.cs` | 78 |
| `Yaw` | `EditorCameraSnapshot` | `float Yaw` | `YamaEngine/Editor/EditorCameraController.cs` | 982 |
| `Zoom` | `EditorCameraController` | `void Zoom(float delta)` | `YamaEngine/Editor/EditorCameraController.cs` | 380 |
| `ZoomSensitivity` | `ViewportCamera` | `float ZoomSensitivity = 0.1f` | `YamaEngine/Editor/EditorViewport.cs` | 224 |
| `ZoomSpeed` | `EditorCamera` | `float ZoomSpeed = 5.0f` | `YamaEngine/Editor/EditorCameraController.cs` | 112 |
| `ZoomSpeed` | `EditorCameraController` | `float ZoomSpeed` | `YamaEngine/Editor/EditorCameraController.cs` | 242 |
| `class` | `LinqHelper` | `static IEnumerable<T> SelectNotNull<S, T>(this IEnumerable<S> src, Func<S, T?> sel) where T : class` | `YamaEngine/Editor/EditorUI.cs` | 639 |
| `new` | `DockNode` | `readonly List<string> Panels = new()` | `YamaEngine/Editor/EditorUI.cs` | 269 |
| `new` | `EditorTheme` | `Vector4 Background = new(0.10f, 0.10f, 0.12f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 44 |
| `new` | `EditorTheme` | `Vector4 Panel = new(0.16f, 0.16f, 0.19f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 45 |
| `new` | `EditorTheme` | `Vector4 PanelHover = new(0.22f, 0.22f, 0.26f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 46 |
| `new` | `EditorTheme` | `Vector4 PanelActive = new(0.26f, 0.26f, 0.30f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 47 |
| `new` | `EditorTheme` | `Vector4 Text = new(0.90f, 0.90f, 0.92f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 48 |
| `new` | `EditorTheme` | `Vector4 TextDim = new(0.55f, 0.55f, 0.60f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 49 |
| `new` | `EditorTheme` | `Vector4 Accent = new(0.26f, 0.59f, 0.98f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 50 |
| `new` | `EditorTheme` | `Vector4 AccentHover = new(0.35f, 0.66f, 1.00f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 51 |
| `new` | `EditorTheme` | `Vector4 Border = new(0.25f, 0.25f, 0.28f, 0.60f)` | `YamaEngine/Editor/EditorUI.cs` | 52 |
| `new` | `EditorTheme` | `Vector4 Separator = new(0.20f, 0.20f, 0.23f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 53 |
| `new` | `EditorTheme` | `Vector4 Success = new(0.30f, 0.70f, 0.40f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 54 |
| `new` | `EditorTheme` | `Vector4 Warning = new(0.95f, 0.75f, 0.20f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 55 |
| `new` | `EditorTheme` | `Vector4 Error = new(0.90f, 0.30f, 0.30f, 1.00f)` | `YamaEngine/Editor/EditorUI.cs` | 56 |
| `new` | `EditorViewport` | `ViewportCamera Camera = new()` | `YamaEngine/Editor/EditorViewport.cs` | 781 |
| `new` | `EditorViewport` | `GizmoSystem Gizmo = new()` | `YamaEngine/Editor/EditorViewport.cs` | 783 |
| `new` | `EditorViewport` | `ViewportOverlay Overlay = new()` | `YamaEngine/Editor/EditorViewport.cs` | 785 |
| `new` | `EditorViewport` | `ViewportPostProcessPreview PostProcess = new()` | `YamaEngine/Editor/EditorViewport.cs` | 789 |
| `new` | `EditorViewport` | `Vector2 Size = new(800, 600)` | `YamaEngine/Editor/EditorViewport.cs` | 801 |
| `new` | `EditorWorld` | `readonly EditorCommandStack UndoStack = new()` | `YamaEngine/Editor/EditorWorld.cs` | 900 |
| `new` | `EditorWorld` | `readonly LayerSystem Layers = new()` | `YamaEngine/Editor/EditorWorld.cs` | 908 |
| `new` | `GizmoMeshData` | `List<GizmoVertex> Vertices = new()` | `YamaEngine/Editor/GizmoSystem.cs` | 250 |
| `new` | `GizmoMeshData` | `List<uint> Indices = new()` | `YamaEngine/Editor/GizmoSystem.cs` | 253 |
| `new` | `GizmoMeshData` | `List<(int IndexStart, int IndexCount, GizmoAxisHit Axis)> SubMeshes = new()` | `YamaEngine/Editor/GizmoSystem.cs` | 256 |
| `new` | `ModeInfo` | `Vector4 Color = new(0.5f, 0.5f, 0.5f, 1f)` | `YamaEngine/Editor/UnifiedEditorModeSystem.cs` | 289 |
| `new` | `PrefabEditMode` | `readonly Dictionary<string, bool> Overrides = new()` | `YamaEngine/Editor/EditorWorld.cs` | 376 |
| `new` | `ViewportCamera` | `Vector3 Position = new(0, 5, 12)` | `YamaEngine/Editor/EditorViewport.cs` | 197 |
| `new` | `ViewportCamera` | `Vector3 YawPitchRoll = new(-0.4f, 0.6f, 0)` | `YamaEngine/Editor/EditorViewport.cs` | 199 |
| `new` | `ViewportOverlay` | `Vector3 GridColor = new(0.3f, 0.3f, 0.32f)` | `YamaEngine/Editor/EditorViewport.cs` | 572 |
| `new` | `ViewportOverlay` | `Vector3 SelectionColor = new(1.0f, 0.55f, 0.1f)` | `YamaEngine/Editor/EditorViewport.cs` | 574 |
| `new` | `ViewportPostProcessPreview` | `PostProcessingSettings Settings = new()` | `YamaEngine/Editor/EditorViewport.cs` | 646 |
| `new` | `ViewportRenderTarget` | `Vector4 ClearColor = new(0.12f, 0.14f, 0.18f, 1.0f)` | `YamaEngine/Editor/EditorViewport.cs` | 109 |
| `notnull` | `EditorWorkspace` | `T GetOrCreateService<T>(Func<T> factory) where T : notnull` | `YamaEngine/Editor/EditorWorkflowSuite.cs` | 278 |
| `operator` | `TextureHandle` | `static bool operator ==(TextureHandle a, TextureHandle b)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 96 |
| `operator` | `TextureHandle` | `static bool operator !=(TextureHandle a, TextureHandle b)` | `YamaEngine/Editor/EditorEngineBridge.cs` | 97 |
