# 签名倒排索引 · `YamaEngine.VisualScript`

> 831 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 831 |
| 不同成员名 | 558 |
| 涉及类型 | 80 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AccessLevel` | `GraphVariable` | `VariableAccessLevel AccessLevel` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 871 |
| `AccessLevel` | `ScriptVariable` | `VariableAccessLevel AccessLevel` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 100 |
| `AccessModifier` | `GraphFunction` | `FunctionAccessModifier AccessModifier` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1031 |
| `ActionGraph` | `TransitionGraphNode` | `NodeGraph? ActionGraph` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 249 |
| `ActionType` | `EditorAction` | `string ActionType` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1151 |
| `ActiveNodeId` | `AnimBPDebugger` | `Guid? ActiveNodeId` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1130 |
| `AddAnimGraphNode` | `AnimNodeScript` | `AnimNodeScriptNode AddAnimGraphNode(AnimNodeScriptNode node)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 877 |
| `AddCommentBox` | `VisualScriptEditor` | `NodeCommentBox AddCommentBox(Vector2 position)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1829 |
| `AddEvent` | `NodeGraph` | `GraphEvent AddEvent(GraphEvent evt)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1506 |
| `AddEventGraphNode` | `AnimNodeScript` | `AnimNodeScriptNode AddEventGraphNode(AnimNodeScriptNode node)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 859 |
| `AddExecInput` | `GraphNode` | `GraphPin AddExecInput(string name = "Exec")` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 465 |
| `AddExecOutput` | `GraphNode` | `GraphPin AddExecOutput(string name = "Then")` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 473 |
| `AddFunction` | `NodeGraph` | `GraphFunction AddFunction(GraphFunction func)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1527 |
| `AddInput` | `AnimNodeScriptNode` | `AnimNodeScriptPin AddInput(string name, AnimPinDataType type, string? defaultValue = null, bool isOptional = false)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 245 |
| `AddInputPin` | `GraphFunction` | `GraphPin AddInputPin(string name, GraphPinDataType dataType, string? defaultValue = null, bool isOptional = false)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1097 |
| `AddInputPin` | `GraphNode` | `GraphPin AddInputPin(string name, GraphPinDataType dataType, string? defaultValue = null, bool isOptional = false)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 442 |
| `AddNode` | `NodeCommentBox` | `void AddNode(Guid nodeId)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 627 |
| `AddNode` | `NodeGraph` | `GraphNode AddNode(GraphNode node)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1367 |
| `AddNode` | `NodeGroup` | `void AddNode(Guid nodeId)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 719 |
| `AddNodeAtPosition` | `VisualScriptEditor` | `GraphNode? AddNodeAtPosition(string nodeType, Vector2 canvasPosition)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1612 |
| `AddOutput` | `AnimNodeScriptNode` | `AnimNodeScriptPin AddOutput(string name, AnimPinDataType type)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 255 |
| `AddOutputPin` | `GraphEvent` | `GraphPin AddOutputPin(string name, GraphPinDataType dataType, string? defaultValue = null)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 981 |
| `AddOutputPin` | `GraphFunction` | `GraphPin AddOutputPin(string name, GraphPinDataType dataType)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1108 |
| `AddOutputPin` | `GraphNode` | `GraphPin AddOutputPin(string name, GraphPinDataType dataType)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 454 |
| `AddRecentNode` | `NodeContextMenu` | `void AddRecentNode(string nodeType)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 816 |
| `AddState` | `StateMachineGraph` | `StateGraphNode AddState(StateGraphNode state)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 372 |
| `AddTransition` | `StateMachineGraph` | `TransitionGraphNode? AddTransition(Guid sourceState, Guid sourcePin, Guid targetState, string name = "Transition")` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 428 |
| `AddTransitionPin` | `StateGraphNode` | `StateTransitionPin AddTransitionPin(string name = "Transition")` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 95 |
| `AddUpdateGraphNode` | `AnimNodeScript` | `AnimNodeScriptNode AddUpdateGraphNode(AnimNodeScriptNode node)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 868 |
| `AddVariable` | `BlueprintClass` | `BlueprintVariable AddVariable(string name, GraphPinDataType type, string defaultValueText = "")` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 83 |
| `AddVariable` | `NodeGraph` | `GraphVariable AddVariable(GraphVariable variable)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1485 |
| `AfterSnapshot` | `EditorAction` | `string AfterSnapshot` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1157 |
| `AlignBottom` | `VisualScriptEditor` | `void AlignBottom()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1815 |
| `AlignLeft` | `VisualScriptEditor` | `void AlignLeft()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1779 |
| `AlignRight` | `VisualScriptEditor` | `void AlignRight()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1791 |
| `AlignTop` | `VisualScriptEditor` | `void AlignTop()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1803 |
| `AllNodes` | `NodeScriptNodeRegistry` | `static IReadOnlyDictionary<string, NodeScriptNodeDescriptor> AllNodes` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 114 |
| `AllPins` | `GraphNode` | `IEnumerable<GraphPin> AllPins` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 418 |
| `AnimBPDebugger` | `AnimBPDebugger` | `AnimBPDebugger(AnimGraphInstance instance)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1162 |
| `AnimBP_ApplyAdditive` | `AnimBP_ApplyAdditive` | `AnimBP_ApplyAdditive()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 742 |
| `AnimBP_BlendPoses` | `AnimBP_BlendPoses` | `AnimBP_BlendPoses()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 761 |
| `AnimBP_ClampFloat` | `AnimBP_ClampFloat` | `AnimBP_ClampFloat()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 580 |
| `AnimBP_EventInitialize` | `AnimBP_EventInitialize` | `AnimBP_EventInitialize()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 281 |
| `AnimBP_EventNodeScriptUpdate` | `AnimBP_EventNodeScriptUpdate` | `AnimBP_EventNodeScriptUpdate()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 302 |
| `AnimBP_EventPostEvaluate` | `AnimBP_EventPostEvaluate` | `AnimBP_EventPostEvaluate()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 325 |
| `AnimBP_ForwardSolve` | `AnimBP_ForwardSolve` | `AnimBP_ForwardSolve()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 644 |
| `AnimBP_GetBoneLocation` | `AnimBP_GetBoneLocation` | `AnimBP_GetBoneLocation()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 399 |
| `AnimBP_GetBoneRotation` | `AnimBP_GetBoneRotation` | `AnimBP_GetBoneRotation()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 417 |
| `AnimBP_GetBoneTransform` | `AnimBP_GetBoneTransform` | `AnimBP_GetBoneTransform()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 350 |
| `AnimBP_GetCurveValue` | `AnimBP_GetCurveValue` | `AnimBP_GetCurveValue()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 439 |
| `AnimBP_GetMeshScale` | `AnimBP_GetMeshScale` | `AnimBP_GetMeshScale()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 529 |
| `AnimBP_GetOwnerRotation` | `AnimBP_GetOwnerRotation` | `AnimBP_GetOwnerRotation()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 544 |
| `AnimBP_GetSocketLocation` | `AnimBP_GetSocketLocation` | `AnimBP_GetSocketLocation()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 495 |
| `AnimBP_GetSocketRotation` | `AnimBP_GetSocketRotation` | `AnimBP_GetSocketRotation()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 512 |
| `AnimBP_GetSocketTransform` | `AnimBP_GetSocketTransform` | `AnimBP_GetSocketTransform()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 478 |
| `AnimBP_LayeredBoneBlend` | `AnimBP_LayeredBoneBlend` | `AnimBP_LayeredBoneBlend()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 780 |
| `AnimBP_LerpFloat` | `AnimBP_LerpFloat` | `AnimBP_LerpFloat()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 598 |
| `AnimBP_LookAtIK` | `AnimBP_LookAtIK` | `AnimBP_LookAtIK()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 692 |
| `AnimBP_MultiplyFloat` | `AnimBP_MultiplyFloat` | `AnimBP_MultiplyFloat()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 563 |
| `AnimBP_SetBoneTransform` | `AnimBP_SetBoneTransform` | `AnimBP_SetBoneTransform()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 378 |
| `AnimBP_SetCurveValue` | `AnimBP_SetCurveValue` | `AnimBP_SetCurveValue()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 457 |
| `AnimBP_SpringIK` | `AnimBP_SpringIK` | `AnimBP_SpringIK()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 715 |
| `AnimBP_TransformBone` | `AnimBP_TransformBone` | `AnimBP_TransformBone()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 620 |
| `AnimBP_TwoBoneIK` | `AnimBP_TwoBoneIK` | `AnimBP_TwoBoneIK()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 665 |
| `AnimGraphConnections` | `AnimNodeScript` | `List<AnimNodeScriptConnection> AnimGraphConnections` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 842 |
| `AnimGraphInstance` | `AnimGraphInstance` | `AnimGraphInstance(AnimNodeScript nodescript)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 992 |
| `AnimGraphNodes` | `AnimNodeScript` | `List<AnimNodeScriptNode> AnimGraphNodes` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 839 |
| `AnyStateId` | `StateMachineGraph` | `Guid? AnyStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 361 |
| `AreTypesCompatible` | `NodeGraph` | `static bool AreTypesCompatible(GraphPinDataType source, GraphPinDataType target)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2521 |
| `ArrayElementType` | `GraphPin` | `GraphPinDataType ArrayElementType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 198 |
| `ArrayElementType` | `GraphVariable` | `GraphPinDataType ArrayElementType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 880 |
| `ArrayElementType` | `ScriptVariable` | `GraphPinDataType ArrayElementType` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 128 |
| `AssetPath` | `BlueprintAsset` | `string AssetPath` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 30 |
| `AssetPath` | `BlueprintAsset` | `string AssetPath` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 90 |
| `AssociatedNodeIds` | `NodeCommentBox` | `List<Guid> AssociatedNodeIds` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 607 |
| `AutoFitToNodes` | `NodeCommentBox` | `void AutoFitToNodes(NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 655 |
| `AutoSaveIntervalSeconds` | `EditorPreferences` | `int AutoSaveIntervalSeconds` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 165 |
| `AutoUpdate` | `VariableWatcher` | `bool AutoUpdate` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 596 |
| `BeforeSnapshot` | `EditorAction` | `string BeforeSnapshot` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1154 |
| `BeginAction` | `EditorHistory` | `void BeginAction(string description, string actionType, NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1195 |
| `BeginPlay` | `BlueprintInstance` | `void BeginPlay()` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 146 |
| `BeginSelection` | `NodeCanvas` | `void BeginSelection(Vector2 canvasPos)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 298 |
| `BezierTension` | `ConnectionRenderer` | `float BezierTension` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 479 |
| `BezierTension` | `EditorPreferences` | `float BezierTension` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 88 |
| `BinaryOp` | `IRInstruction` | `static IRInstruction BinaryOp(IROpCode op, string dest, string src1, string src2, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 261 |
| `Blueprint` | `BlueprintInstance` | `BlueprintClass Blueprint` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 110 |
| `BlueprintInstance` | `BlueprintInstance` | `BlueprintInstance(BlueprintClass blueprint)` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 121 |
| `BoneTransforms` | `AnimBPDebugger` | `Dictionary<string, string> BoneTransforms` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1142 |
| `BranchInst` | `IRInstruction` | `static IRInstruction BranchInst(string condition, string trueLabel, string falseLabel, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 290 |
| `BreakOnChange` | `WatchEntry` | `bool BreakOnChange` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 575 |
| `BreakOnTransition` | `StateMachineDebugger` | `bool BreakOnTransition` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 887 |
| `BrokenConnectionColor` | `ConnectionRenderer` | `string BrokenConnectionColor` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 497 |
| `BrokenDashInterval` | `ConnectionRenderer` | `float BrokenDashInterval` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 500 |
| `BuildDefaultMenu` | `NodeContextMenu` | `void BuildDefaultMenu(VisualScriptEditor editor)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 829 |
| `CSECount` | `IROptimizer` | `int CSECount` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 931 |
| `CalculateAlignmentGuides` | `NodeCanvas` | `void CalculateAlignmentGuides(NodeGraph graph, Vector2 draggingPosition)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 371 |
| `CallInst` | `IRInstruction` | `static IRInstruction CallInst(string functionName, string dest, string[] args, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 317 |
| `CanRedo` | `EditorHistory` | `bool CanRedo` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1184 |
| `CanUndo` | `EditorHistory` | `bool CanUndo` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1180 |
| `Canvas` | `VisualScriptEditor` | `NodeCanvas Canvas` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1575 |
| `CanvasBackgroundColor` | `EditorPreferences` | `string CanvasBackgroundColor` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 133 |
| `CanvasToScreen` | `NodeCanvas` | `Vector2 CanvasToScreen(Vector2 canvasPos)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 290 |
| `Category` | `AnimNodeScriptNode` | `AnimNodeCategory Category` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 209 |
| `Category` | `GraphEvent` | `string Category` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 926 |
| `Category` | `GraphNode` | `string Category` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 366 |
| `Category` | `NodeScriptNodeDescriptor` | `NodeCategoryType Category` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 81 |
| `Category` | `NodeSearchResult` | `string Category` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 947 |
| `Category` | `ScriptVariable` | `string? Category` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 137 |
| `CategoryFilter` | `NodeSearchPopup` | `NodeCategoryType? CategoryFilter` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 981 |
| `Children` | `ContextMenuItem` | `List<ContextMenuItem> Children` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 767 |
| `Class` | `BlueprintAsset` | `BlueprintClass Class` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 34 |
| `Clear` | `AnimBPDebugger` | `void Clear()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1275 |
| `Clear` | `EditorHistory` | `void Clear()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1286 |
| `Clear` | `NodeGraph` | `void Clear()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2646 |
| `Clear` | `ScriptVariableTable` | `void Clear()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 532 |
| `ClearLog` | `StateMachineDebugger` | `void ClearLog()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 1028 |
| `CollapsedSize` | `NodeGroup` | `Vector2 CollapsedSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 708 |
| `ColorHex` | `AnimNodeScriptConnection` | `string ColorHex` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 187 |
| `ColorHex` | `AnimNodeScriptNode` | `string ColorHex` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 221 |
| `ColorHex` | `GraphConnection` | `string ColorHex` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 305 |
| `ColorHex` | `GraphEvent` | `string ColorHex` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 947 |
| `ColorHex` | `GraphFunction` | `string ColorHex` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1058 |
| `ColorHex` | `GraphNode` | `string ColorHex` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 375 |
| `ColorHex` | `NodeCommentBox` | `string ColorHex` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 601 |
| `ColorHex` | `NodeGroup` | `string ColorHex` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 699 |
| `ColorHex` | `NodeScriptNodeDescriptor` | `string ColorHex` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 93 |
| `ColorHex` | `NodeSearchResult` | `string ColorHex` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 953 |
| `ColorHex` | `StateGraphNode` | `string ColorHex` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 51 |
| `ColorHex` | `TransitionGraphNode` | `string ColorHex` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 221 |
| `Comment` | `GraphEvent` | `string? Comment` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 950 |
| `Comment` | `GraphFunction` | `string? Comment` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1064 |
| `Comment` | `GraphNode` | `string? Comment` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 390 |
| `Comment` | `GraphVariable` | `string? Comment` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 886 |
| `Comment` | `IRInstruction` | `string? Comment` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 238 |
| `Comment` | `StateGraphNode` | `string? Comment` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 66 |
| `Comment` | `TransitionGraphNode` | `string? Comment` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 252 |
| `CommentBoxes` | `VisualScriptEditor` | `List<NodeCommentBox> CommentBoxes` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1590 |
| `CommonSubexpressionElimination` | `IROptimizer` | `List<IRInstruction> CommonSubexpressionElimination(List<IRInstruction> instructions)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1065 |
| `Compile` | `NodeGraph` | `string Compile(CompileOutputFormat format = CompileOutputFormat.CSharp)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1676 |
| `Compile` | `NodeScriptCompiler` | `CompileResult Compile(NodeGraph graph, CompileOutputFormat format = CompileOutputFormat.CSharp)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1545 |
| `Compressed` | `NetworkSyncEntry` | `bool Compressed` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 974 |
| `ConditionExpression` | `WatchEntry` | `string? ConditionExpression` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 569 |
| `ConditionGraph` | `TransitionGraphNode` | `NodeGraph? ConditionGraph` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 246 |
| `ConfirmSelection` | `NodeSearchPopup` | `NodeSearchResult? ConfirmSelection()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1105 |
| `Connect` | `AnimNodeScript` | `AnimNodeScriptConnection? Connect(` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 886 |
| `Connect` | `NodeGraph` | `GraphConnection? Connect(Guid sourceNode, Guid sourcePin, Guid targetNode, Guid targetPin)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1415 |
| `ConnectingSourcePinId` | `NodeCanvas` | `Guid? ConnectingSourcePinId` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 242 |
| `ConnectionFlowSpeed` | `EditorPreferences` | `float ConnectionFlowSpeed` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 121 |
| `ConnectionId` | `GraphValidationMessage` | `Guid? ConnectionId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1165 |
| `ConnectionIds` | `AnimNodeScriptPin` | `List<Guid> ConnectionIds` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 140 |
| `ConnectionIds` | `GraphPin` | `List<Guid> ConnectionIds` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 186 |
| `ConnectionRenderer` | `VisualScriptEditor` | `ConnectionRenderer ConnectionRenderer` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1578 |
| `ConnectionStyle` | `EditorPreferences` | `ConnectionStyle ConnectionStyle` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 85 |
| `ConnectionThickness` | `EditorPreferences` | `float ConnectionThickness` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 91 |
| `Connections` | `NodeGraph` | `List<GraphConnection> Connections` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1209 |
| `ConstDataType` | `IRInstruction` | `GraphPinDataType ConstDataType` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 226 |
| `ConstantFoldCount` | `IROptimizer` | `int ConstantFoldCount` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 929 |
| `ConstantFolding` | `IROptimizer` | `List<IRInstruction> ConstantFolding(List<IRInstruction> instructions)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 968 |
| `ConstantValue` | `IRInstruction` | `string? ConstantValue` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 223 |
| `ConstraintMax` | `ScriptVariable` | `string? ConstraintMax` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 149 |
| `ConstraintMin` | `ScriptVariable` | `string? ConstraintMin` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 146 |
| `ConstraintType` | `ScriptVariable` | `VariableConstraintType ConstraintType` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 143 |
| `ContainsPoint` | `NodeCommentBox` | `bool ContainsPoint(Vector2 point)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 646 |
| `ContainsPoint` | `StateGraphNode` | `bool ContainsPoint(Vector2 point)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 127 |
| `Content` | `NodeCommentBox` | `string Content` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 592 |
| `Context` | `StateMachineInstance` | `Dictionary<Guid, object?> Context` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 631 |
| `ContextMenu` | `VisualScriptEditor` | `NodeContextMenu ContextMenu` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1581 |
| `CopySelected` | `VisualScriptEditor` | `void CopySelected()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1657 |
| `CopySelectedNodes` | `VisualScriptEditor` | `void CopySelectedNodes()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1675 |
| `Count` | `ScriptVariableTable` | `int Count` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 354 |
| `Create` | `BlueprintAsset` | `static BlueprintAsset Create(string name, string assetPath = "")` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 37 |
| `Create` | `GraphConnection` | `static GraphConnection Create(Guid sourceNode, Guid sourcePin, Guid targetNode, Guid targetPin, string colorHex = "#FFFFFF")` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 313 |
| `Create` | `GraphEvent` | `static GraphEvent Create(string eventName, string category = "Custom", Vector2 position = default)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 955 |
| `Create` | `GraphFunction` | `static GraphFunction Create(string functionName, FunctionAccessModifier access = FunctionAccessModifier.Public, Vector2 position = default)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1069 |
| `Create` | `ScriptVariable` | `static ScriptVariable Create(string name, GraphPinDataType type, ScriptVariableScope scope = ScriptVariableScope.Member,` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 302 |
| `Create` | `ScriptVariableTable` | `ScriptVariable Create(string name, GraphPinDataType type, ScriptVariableScope scope,` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 359 |
| `Create` | `StateGraphNode` | `static StateGraphNode Create(string stateName, Vector2 position = default, bool isInitial = false)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 136 |
| `Create` | `TransitionGraphNode` | `static TransitionGraphNode Create(Guid sourceState, Guid sourcePin, Guid targetState, string name = "Transition")` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 301 |
| `CreateExecInput` | `GraphPin` | `static GraphPin CreateExecInput(string name = "Exec", int orderIndex = 0)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 249 |
| `CreateExecOutput` | `GraphPin` | `static GraphPin CreateExecOutput(string name = "Then", int orderIndex = 0)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 257 |
| `CreateInput` | `AnimNodeScriptPin` | `static AnimNodeScriptPin CreateInput(string name, AnimPinDataType type, string? defaultValue = null, int order = 0)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 153 |
| `CreateInput` | `GraphPin` | `static GraphPin CreateInput(string name, GraphPinDataType dataType, string? defaultValue = null, int orderIndex = 0)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 220 |
| `CreateNode` | `NodeScriptNodeRegistry` | `static GraphNode? CreateNode(string nodeType)` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 153 |
| `CreateOutput` | `AnimNodeScriptPin` | `static AnimNodeScriptPin CreateOutput(string name, AnimPinDataType type, int order = 0)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 159 |
| `CreateOutput` | `GraphPin` | `static GraphPin CreateOutput(string name, GraphPinDataType dataType, int orderIndex = 0)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 235 |
| `CreatedAt` | `GraphNode` | `DateTime CreatedAt` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 411 |
| `CurrentGraph` | `VisualScriptEditor` | `NodeGraph? CurrentGraph` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1596 |
| `CurrentStateId` | `StateMachineInstance` | `Guid CurrentStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 613 |
| `CurrentStateTime` | `StateMachineInstance` | `float CurrentStateTime` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 625 |
| `CurrentValue` | `WatchEntry` | `string CurrentValue` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 560 |
| `CurveValues` | `AnimBPDebugger` | `Dictionary<string, float> CurveValues` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1139 |
| `CustomConstraint` | `ScriptVariable` | `Func<object?, bool>? CustomConstraint` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 155 |
| `Data` | `StateTransitionRecord` | `Dictionary<string, string> Data` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 844 |
| `DataType` | `AnimNodeScriptConnection` | `AnimPinDataType DataType` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 190 |
| `DataType` | `AnimNodeScriptPin` | `AnimPinDataType DataType` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 131 |
| `DataType` | `GraphPin` | `GraphPinDataType DataType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 177 |
| `DataType` | `GraphVariable` | `GraphPinDataType DataType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 865 |
| `DataType` | `ScriptVariable` | `GraphPinDataType DataType` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 94 |
| `DataType` | `WatchEntry` | `GraphPinDataType DataType` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 557 |
| `DataTypeColors` | `ConnectionRenderer` | `Dictionary<GraphPinDataType, string> DataTypeColors` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 503 |
| `DataTypeToCSharpType` | `NodeGraph` | `static string DataTypeToCSharpType(GraphPinDataType type)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2545 |
| `DeadCodeCount` | `IROptimizer` | `int DeadCodeCount` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 930 |
| `DeadCodeElimination` | `IROptimizer` | `List<IRInstruction> DeadCodeElimination(List<IRInstruction> instructions)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1014 |
| `DebugLog` | `AnimBPDebugger` | `List<string> DebugLog` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1145 |
| `DebugLog` | `StateMachineDebugger` | `List<string> DebugLog` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 866 |
| `DefaultThickness` | `ConnectionRenderer` | `float DefaultThickness` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 482 |
| `DefaultValue` | `AnimNodeScriptPin` | `string? DefaultValue` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 137 |
| `DefaultValue` | `GraphPin` | `string? DefaultValue` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 183 |
| `DefaultValue` | `GraphVariable` | `string? DefaultValue` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 868 |
| `DefaultValue` | `ScriptVariable` | `string? DefaultValue` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 103 |
| `DefaultValueText` | `BlueprintVariable` | `string DefaultValueText` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 30 |
| `Delete` | `ScriptVariableTable` | `bool Delete(Guid id)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 382 |
| `DeleteSelected` | `VisualScriptEditor` | `void DeleteSelected()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1633 |
| `DeltaTime` | `AnimGraphInstance` | `float DeltaTime` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 979 |
| `Description` | `AnimNodeScript` | `string? Description` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 821 |
| `Description` | `AnimNodeScriptNode` | `string? Description` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 212 |
| `Description` | `EditorAction` | `string Description` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1148 |
| `Description` | `GraphEvent` | `string? Description` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 929 |
| `Description` | `GraphFunction` | `string? Description` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1028 |
| `Description` | `NodeGraph` | `string? Description` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1197 |
| `Description` | `NodeGroup` | `string Description` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 696 |
| `Description` | `NodeScriptNodeDescriptor` | `string Description` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 90 |
| `Description` | `NodeSearchResult` | `string Description` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 950 |
| `Description` | `ScriptVariable` | `string? Description` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 134 |
| `Description` | `StateGraphNode` | `string? Description` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 42 |
| `Description` | `StateMachineGraph` | `string? Description` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 349 |
| `Description` | `TransitionGraphNode` | `string? Description` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 212 |
| `DeselectAll` | `NodeCanvas` | `void DeselectAll()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 360 |
| `DeserializeFromJson` | `AnimNodeScript` | `static AnimNodeScript? DeserializeFromJson(string json)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 934 |
| `DeserializeFromJson` | `BlueprintAsset` | `static BlueprintAsset? DeserializeFromJson(string json)` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 65 |
| `DeserializeFromJson` | `NodeGraph` | `static NodeGraph? DeserializeFromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2446 |
| `DeserializeFromJson` | `ScriptVariableTable` | `void DeserializeFromJson(string json)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 486 |
| `DeserializeFromJson` | `StateMachineGraph` | `static StateMachineGraph? DeserializeFromJson(string json)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 577 |
| `Destination` | `IRInstruction` | `string Destination` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 211 |
| `Direction` | `AnimNodeScriptPin` | `GraphPinDirection Direction` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 128 |
| `Direction` | `GraphPin` | `GraphPinDirection Direction` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 174 |
| `Disconnect` | `NodeGraph` | `bool Disconnect(Guid connectionId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1445 |
| `DisplayName` | `AnimNodeScript` | `string DisplayName` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 818 |
| `DisplayName` | `BlueprintAsset` | `string DisplayName` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 27 |
| `DisplayName` | `BlueprintAsset` | `string DisplayName` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 89 |
| `DisplayName` | `BlueprintClass` | `string DisplayName` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 57 |
| `DisplayName` | `GraphFunction` | `string DisplayName` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1025 |
| `DisplayName` | `NodeGraph` | `string DisplayName` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1194 |
| `DisplayName` | `StateGraphNode` | `string DisplayName` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 39 |
| `DisplayName` | `StateMachineGraph` | `string DisplayName` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 346 |
| `DisplayType` | `GraphPin` | `PinDisplayType DisplayType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 189 |
| `DuplicateSelected` | `VisualScriptEditor` | `void DuplicateSelected()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1708 |
| `ElapsedMs` | `CompileResult` | `long ElapsedMs` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1509 |
| `EnableLivePreview` | `AnimBPDebugger` | `bool EnableLivePreview` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1151 |
| `EnableNodeTracing` | `AnimBPDebugger` | `bool EnableNodeTracing` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1154 |
| `EnableOptimization` | `NodeScriptCompiler` | `bool EnableOptimization` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1531 |
| `EndAction` | `EditorHistory` | `void EndAction(NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1212 |
| `EndSelection` | `NodeCanvas` | `List<Guid> EndSelection(NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 317 |
| `EnsureInitialized` | `NodeScriptNodeRegistry` | `static void EnsureInitialized()` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 126 |
| `EnterPinCount` | `StateGraphNode` | `int EnterPinCount` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 82 |
| `EntryNodeId` | `GraphFunction` | `Guid EntryNodeId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1046 |
| `EnumValues` | `ScriptVariable` | `List<string> EnumValues` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 152 |
| `Evaluate` | `AnimGraphInstance` | `void Evaluate(float deltaTime)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1044 |
| `Evaluate` | `NodeScriptNodeExecutor` | `static Dictionary<string, object?> Evaluate(GraphNode node, Dictionary<string, object?> inputs)` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 2211 |
| `EvaluateCondition` | `TransitionGraphNode` | `bool EvaluateCondition(Dictionary<Guid, object?> context)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 261 |
| `EventGraph` | `BlueprintClass` | `NodeGraph EventGraph` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 64 |
| `EventGraphConnections` | `AnimNodeScript` | `List<AnimNodeScriptConnection> EventGraphConnections` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 830 |
| `EventGraphJson` | `BlueprintAsset` | `string EventGraphJson` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 93 |
| `EventGraphJson` | `BlueprintClass` | `string EventGraphJson` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 72 |
| `EventGraphNodes` | `AnimNodeScript` | `List<AnimNodeScriptNode> EventGraphNodes` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 827 |
| `EventName` | `GraphEvent` | `string EventName` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 923 |
| `Events` | `NodeGraph` | `List<GraphEvent> Events` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1215 |
| `Execute` | `AnimBP_EventInitialize` | `override void Execute(Dictionary<string, object?> context)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 292 |
| `Execute` | `AnimBP_EventNodeScriptUpdate` | `override void Execute(Dictionary<string, object?> context)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 315 |
| `Execute` | `AnimBP_EventPostEvaluate` | `override void Execute(Dictionary<string, object?> context)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 336 |
| `Execute` | `AnimNodeScriptNode` | `virtual void Execute(Dictionary<string, object?> context)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 264 |
| `Execute` | `GraphNode` | `virtual void Execute(Dictionary<Guid, object?> context)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 490 |
| `ExecuteAction` | `TransitionGraphNode` | `void ExecuteAction(Dictionary<Guid, object?> context)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 285 |
| `ExecuteFromEvent` | `NodeGraph` | `void ExecuteFromEvent(string eventName, Dictionary<Guid, object?> context)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1567 |
| `ExecuteGraph` | `NodeGraph` | `void ExecuteGraph(Dictionary<Guid, object?> context)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1551 |
| `ExecutedCount` | `BlueprintInstance` | `int ExecutedCount` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 119 |
| `Exists` | `ScriptVariableTable` | `bool Exists(string name)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 463 |
| `ExitPinCount` | `StateGraphNode` | `int ExitPinCount` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 90 |
| `Factory` | `NodeScriptNodeDescriptor` | `Func<GraphNode>? Factory` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 102 |
| `FavoriteNodes` | `NodeContextMenu` | `List<string> FavoriteNodes` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 808 |
| `FindNodesByType` | `NodeGraph` | `List<GraphNode> FindNodesByType(string nodeType)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1394 |
| `FitView` | `NodeCanvas` | `void FitView(NodeGraph graph, float padding = 50)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 405 |
| `FlowSpeed` | `ConnectionRenderer` | `float FlowSpeed` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 491 |
| `FontColorHex` | `NodeCommentBox` | `string FontColorHex` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 604 |
| `FontSize` | `EditorPreferences` | `float FontSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 171 |
| `FontSize` | `NodeCommentBox` | `float FontSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 613 |
| `ForceTransition` | `StateMachineInstance` | `bool ForceTransition(Guid targetStateId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 700 |
| `FromJson` | `BlueprintVariable` | `static BlueprintVariable? FromJson(string json)` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 43 |
| `FromJson` | `GraphConnection` | `static GraphConnection? FromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 336 |
| `FromJson` | `GraphEvent` | `static GraphEvent? FromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1001 |
| `FromJson` | `GraphFunction` | `static GraphFunction? FromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1126 |
| `FromJson` | `GraphNode` | `static GraphNode? FromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 842 |
| `FromJson` | `GraphPin` | `static GraphPin? FromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 273 |
| `FromJson` | `GraphVariable` | `static GraphVariable? FromJson(string json)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 902 |
| `FromJson` | `ScriptVariable` | `static ScriptVariable? FromJson(string json)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 328 |
| `FromJson` | `StateGraphNode` | `static StateGraphNode? FromJson(string json)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 160 |
| `FromJson` | `TransitionGraphNode` | `static TransitionGraphNode? FromJson(string json)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 323 |
| `FunctionName` | `GraphFunction` | `string FunctionName` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1022 |
| `Functions` | `AnimNodeScript` | `List<GraphFunction> Functions` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 848 |
| `Functions` | `NodeGraph` | `List<GraphFunction> Functions` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1218 |
| `Generate` | `CSharpCodeGenerator` | `string Generate(string className, string namespaceName,` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1183 |
| `Generate` | `IRGenerator` | `List<IRInstruction> Generate(NodeGraph graph)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 450 |
| `GenerateIR` | `NodeScriptCompiler` | `List<IRInstruction> GenerateIR(NodeGraph graph)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1681 |
| `Get` | `ScriptVariableTable` | `ScriptVariable? Get(string name)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 398 |
| `Get` | `ScriptVariableTable` | `ScriptVariable? Get(Guid id)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 410 |
| `GetActiveExecOutputs` | `GraphNode` | `IEnumerable<GraphPin> GetActiveExecOutputs()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 730 |
| `GetBezierControlPoints` | `ConnectionRenderer` | `(Vector2 cp1, Vector2 cp2) GetBezierControlPoints(Vector2 start, Vector2 end)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 530 |
| `GetByScope` | `ScriptVariableTable` | `List<ScriptVariable> GetByScope(ScriptVariableScope scope)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 418 |
| `GetConnection` | `NodeGraph` | `GraphConnection? GetConnection(Guid connectionId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1471 |
| `GetConnectionColor` | `ConnectionRenderer` | `string GetConnectionColor(GraphPinDataType dataType)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 522 |
| `GetConnectionsForPin` | `NodeGraph` | `List<GraphConnection> GetConnectionsForPin(Guid pinId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1477 |
| `GetCurrentState` | `StateMachineInstance` | `StateGraphNode? GetCurrentState()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 721 |
| `GetCurrentStateInfo` | `StateMachineDebugger` | `string GetCurrentStateInfo()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 905 |
| `GetCurrentStateName` | `StateMachineInstance` | `string GetCurrentStateName()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 729 |
| `GetDataTypeColorHex` | `NodeGraph` | `static string GetDataTypeColorHex(GraphPinDataType type)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2488 |
| `GetDebugPanelData` | `AnimBPDebugger` | `Dictionary<string, object> GetDebugPanelData()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1238 |
| `GetDebugPanelData` | `StateMachineDebugger` | `Dictionary<string, object> GetDebugPanelData()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 959 |
| `GetDefaultValue` | `BlueprintVariable` | `object? GetDefaultValue()` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 33 |
| `GetEvent` | `NodeGraph` | `GraphEvent? GetEvent(string eventName)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1519 |
| `GetFlowOffset` | `ConnectionRenderer` | `float GetFlowOffset(float time)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 569 |
| `GetFunction` | `NodeGraph` | `GraphFunction? GetFunction(string functionName)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1540 |
| `GetFunctionsPanelData` | `VisualScriptEditor` | `List<Dictionary<string, object>> GetFunctionsPanelData()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1979 |
| `GetInputPin` | `GraphNode` | `GraphPin? GetInputPin(string name)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 428 |
| `GetInputValue` | `GraphNode` | `object? GetInputValue(string pinName, NodeGraph? graph, Dictionary<Guid, object?> context)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 740 |
| `GetNode` | `NodeGraph` | `GraphNode? GetNode(Guid nodeId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1388 |
| `GetNodeDescriptor` | `NodeScriptNodeRegistry` | `static NodeScriptNodeDescriptor? GetNodeDescriptor(string nodeType)` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 144 |
| `GetNodesByCategory` | `NodeScriptNodeRegistry` | `static List<NodeScriptNodeDescriptor> GetNodesByCategory(NodeCategoryType category)` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 186 |
| `GetOrthogonalPoints` | `ConnectionRenderer` | `Vector2[] GetOrthogonalPoints(Vector2 start, Vector2 end)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 554 |
| `GetOutputPin` | `GraphNode` | `GraphPin? GetOutputPin(string name)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 434 |
| `GetOutputValue` | `AnimBP_GetBoneTransform` | `override object? GetOutputValue(string pinName, Dictionary<string, object?> context)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 363 |
| `GetOutputValue` | `AnimNodeScriptNode` | `virtual object? GetOutputValue(string pinName, Dictionary<string, object?> context)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 267 |
| `GetPerformanceStats` | `AnimBPDebugger` | `string GetPerformanceStats()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1257 |
| `GetPin` | `AnimNodeScriptNode` | `AnimNodeScriptPin? GetPin(Guid pinId)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 239 |
| `GetPin` | `GraphNode` | `GraphPin? GetPin(Guid pinId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 421 |
| `GetPinValue` | `NodeGraph` | `object? GetPinValue(Guid pinId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1272 |
| `GetSelectedNodeProperties` | `VisualScriptEditor` | `Dictionary<string, object> GetSelectedNodeProperties()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1932 |
| `GetState` | `StateMachineGraph` | `StateGraphNode? GetState(Guid stateId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 404 |
| `GetStateByName` | `StateMachineGraph` | `StateGraphNode? GetStateByName(string name)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 410 |
| `GetStateDurationStats` | `StateMachineDebugger` | `string GetStateDurationStats()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 941 |
| `GetStatistics` | `NetworkVariableSync` | `string GetStatistics()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1117 |
| `GetStatistics` | `NodeGraph` | `string GetStatistics()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2660 |
| `GetStatistics` | `ScriptVariableTable` | `string GetStatistics()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 515 |
| `GetStepPoints` | `ConnectionRenderer` | `Vector2[] GetStepPoints(Vector2 start, Vector2 end)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 539 |
| `GetSyncPanelData` | `NetworkVariableSync` | `List<Dictionary<string, object>> GetSyncPanelData()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1101 |
| `GetTransition` | `StateMachineGraph` | `TransitionGraphNode? GetTransition(Guid transitionId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 461 |
| `GetTransitionHistoryText` | `StateMachineDebugger` | `string GetTransitionHistoryText(int maxEntries = 50)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 916 |
| `GetTransitionPin` | `StateGraphNode` | `StateTransitionPin? GetTransitionPin(Guid pinId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 119 |
| `GetTransitionsFromState` | `StateMachineGraph` | `List<TransitionGraphNode> GetTransitionsFromState(Guid stateId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 467 |
| `GetTransitionsToState` | `StateMachineGraph` | `List<TransitionGraphNode> GetTransitionsToState(Guid stateId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 473 |
| `GetValueHistory` | `VariableWatcher` | `List<string> GetValueHistory(string variableName)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 687 |
| `GetVariable` | `BlueprintClass` | `BlueprintVariable? GetVariable(string name)` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 91 |
| `GetVariable` | `BlueprintInstance` | `object? GetVariable(string name)` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 159 |
| `GetVariable` | `NodeGraph` | `GraphVariable? GetVariable(string name)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1498 |
| `GetVariableValue` | `NodeGraph` | `object? GetVariableValue(string name)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1284 |
| `GetVariablesPanelData` | `VisualScriptEditor` | `List<Dictionary<string, object>> GetVariablesPanelData()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1961 |
| `GetWatchPanelData` | `VariableWatcher` | `List<Dictionary<string, object>> GetWatchPanelData()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 672 |
| `Graph` | `BlueprintInstance` | `NodeGraph Graph` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 113 |
| `Graph` | `StateMachineInstance` | `StateMachineGraph Graph` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 610 |
| `GraphType` | `NodeGraph` | `string GraphType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1200 |
| `GridDisplayMode` | `EditorPreferences` | `GridDisplayMode GridDisplayMode` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 97 |
| `GridLineColor` | `EditorPreferences` | `string GridLineColor` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 136 |
| `GridSize` | `EditorPreferences` | `float GridSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 79 |
| `Groups` | `VisualScriptEditor` | `List<NodeGroup> Groups` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1593 |
| `HandleIncomingSync` | `NetworkVariableSync` | `void HandleIncomingSync(string variableName, object? value)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1084 |
| `HasChanged` | `WatchEntry` | `bool HasChanged` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 566 |
| `HasChildren` | `ContextMenuItem` | `bool HasChildren` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 786 |
| `HasDefaultValue` | `GraphPin` | `bool HasDefaultValue` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 215 |
| `HasFired` | `TransitionGraphNode` | `bool HasFired` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 243 |
| `HasUnsavedChanges` | `VariablePersistence` | `bool HasUnsavedChanges` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 778 |
| `Height` | `NodeCanvas` | `float Height` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 200 |
| `Hide` | `NodeContextMenu` | `void Hide()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 924 |
| `HighlightedStates` | `StateMachineDebugger` | `HashSet<Guid> HighlightedStates` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 872 |
| `HighlightedTransitions` | `StateMachineDebugger` | `HashSet<Guid> HighlightedTransitions` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 875 |
| `History` | `VisualScriptEditor` | `EditorHistory History` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1587 |
| `HistoryViewIndex` | `StateMachineDebugger` | `int HistoryViewIndex` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 881 |
| `HorizontalGuides` | `NodeCanvas` | `List<float> HorizontalGuides` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 248 |
| `HoverHighlightColor` | `EditorPreferences` | `string HoverHighlightColor` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 130 |
| `HoveredNodeId` | `NodeCanvas` | `Guid? HoveredNodeId` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 227 |
| `HoveredPinId` | `NodeCanvas` | `Guid? HoveredPinId` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 230 |
| `Icon` | `ContextMenuItem` | `string? Icon` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 761 |
| `Id` | `AnimNodeScript` | `Guid Id` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 812 |
| `Id` | `AnimNodeScriptConnection` | `Guid Id` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 172 |
| `Id` | `AnimNodeScriptNode` | `Guid Id` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 200 |
| `Id` | `AnimNodeScriptPin` | `Guid Id` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 122 |
| `Id` | `BlueprintAsset` | `Guid Id` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 21 |
| `Id` | `BlueprintAsset` | `Guid Id` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 87 |
| `Id` | `ContextMenuItem` | `string Id` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 755 |
| `Id` | `GraphConnection` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 290 |
| `Id` | `GraphEvent` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 920 |
| `Id` | `GraphFunction` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1019 |
| `Id` | `GraphNode` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 354 |
| `Id` | `GraphPin` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 168 |
| `Id` | `GraphVariable` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 859 |
| `Id` | `NodeCommentBox` | `Guid Id` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 586 |
| `Id` | `NodeGraph` | `Guid Id` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1188 |
| `Id` | `NodeGroup` | `Guid Id` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 690 |
| `Id` | `ScriptVariable` | `Guid Id` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 88 |
| `Id` | `StateGraphNode` | `Guid Id` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 33 |
| `Id` | `StateMachineGraph` | `Guid Id` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 340 |
| `Id` | `StateTransitionPin` | `Guid Id` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 173 |
| `Id` | `TransitionGraphNode` | `Guid Id` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 206 |
| `IncrementalCompile` | `NodeScriptCompiler` | `CompileResult IncrementalCompile(NodeGraph graph)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1646 |
| `Index` | `IRInstruction` | `int Index` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 241 |
| `InitialStateId` | `StateMachineGraph` | `Guid InitialStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 358 |
| `Initialize` | `AnimGraphInstance` | `void Initialize()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1006 |
| `InitializeToDefault` | `ScriptVariable` | `void InitializeToDefault()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 251 |
| `InnerConnections` | `GraphFunction` | `List<GraphConnection> InnerConnections` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1052 |
| `InnerNodes` | `GraphFunction` | `List<GraphNode> InnerNodes` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1049 |
| `InputPins` | `AnimNodeScriptNode` | `List<AnimNodeScriptPin> InputPins` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 230 |
| `InputPins` | `GraphFunction` | `List<GraphPin> InputPins` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1040 |
| `InputPins` | `GraphNode` | `List<GraphPin> InputPins` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 393 |
| `Instance` | `AnimBPDebugger` | `AnimGraphInstance Instance` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1124 |
| `Instance` | `StateMachineDebugger` | `StateMachineInstance Instance` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 860 |
| `InstanceId` | `GraphVariable` | `Guid InstanceId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 883 |
| `Instantiate` | `BlueprintClass` | `BlueprintInstance Instantiate()` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 97 |
| `InstructionIndex` | `CompileMessage` | `int? InstructionIndex` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1476 |
| `Instructions` | `CompileResult` | `List<IRInstruction> Instructions` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1503 |
| `Instructions` | `IRGenerator` | `List<IRInstruction> Instructions` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 430 |
| `IsAdvanced` | `GraphNode` | `bool IsAdvanced` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 387 |
| `IsAdvanced` | `NodeScriptNodeDescriptor` | `bool IsAdvanced` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 99 |
| `IsAnyState` | `StateGraphNode` | `bool IsAnyState` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 57 |
| `IsArray` | `GraphPin` | `bool IsArray` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 195 |
| `IsArray` | `GraphVariable` | `bool IsArray` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 877 |
| `IsArray` | `ScriptVariable` | `bool IsArray` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 125 |
| `IsChecked` | `ContextMenuItem` | `bool IsChecked` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 782 |
| `IsCollapsed` | `AnimNodeScriptNode` | `bool IsCollapsed` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 227 |
| `IsCollapsed` | `GraphEvent` | `bool IsCollapsed` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 944 |
| `IsCollapsed` | `GraphFunction` | `bool IsCollapsed` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1061 |
| `IsCollapsed` | `GraphNode` | `bool IsCollapsed` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 384 |
| `IsCollapsed` | `NodeCommentBox` | `bool IsCollapsed` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 619 |
| `IsCollapsed` | `NodeGroup` | `bool IsCollapsed` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 705 |
| `IsCollapsed` | `StateGraphNode` | `bool IsCollapsed` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 60 |
| `IsCompilable` | `GraphNode` | `bool IsCompilable` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 378 |
| `IsConnected` | `AnimNodeScriptPin` | `bool IsConnected` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 150 |
| `IsConnected` | `GraphPin` | `bool IsConnected` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 211 |
| `IsConnected` | `StateTransitionPin` | `bool IsConnected` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 192 |
| `IsConnecting` | `NodeCanvas` | `bool IsConnecting` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 239 |
| `IsCustomEvent` | `GraphEvent` | `bool IsCustomEvent` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 941 |
| `IsDirty` | `VisualScriptEditor` | `bool IsDirty` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1599 |
| `IsDraggingNodes` | `NodeCanvas` | `bool IsDraggingNodes` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 233 |
| `IsEnabled` | `AnimBPDebugger` | `bool IsEnabled` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1127 |
| `IsEnabled` | `AnimNodeScriptNode` | `bool IsEnabled` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 224 |
| `IsEnabled` | `ContextMenuItem` | `bool IsEnabled` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 773 |
| `IsEnabled` | `GraphConnection` | `bool IsEnabled` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 308 |
| `IsEnabled` | `GraphNode` | `bool IsEnabled` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 381 |
| `IsEnabled` | `NetworkVariableSync` | `bool IsEnabled` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 990 |
| `IsEnabled` | `StateGraphNode` | `bool IsEnabled` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 63 |
| `IsEnabled` | `StateMachineDebugger` | `bool IsEnabled` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 863 |
| `IsEnabled` | `TransitionGraphNode` | `bool IsEnabled` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 239 |
| `IsInitialState` | `StateGraphNode` | `bool IsInitialState` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 54 |
| `IsInitialized` | `AnimGraphInstance` | `bool IsInitialized` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 973 |
| `IsLocked` | `NodeCommentBox` | `bool IsLocked` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 610 |
| `IsLocked` | `NodeGroup` | `bool IsLocked` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 714 |
| `IsOneShot` | `TransitionGraphNode` | `bool IsOneShot` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 236 |
| `IsOptional` | `AnimNodeScriptPin` | `bool IsOptional` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 146 |
| `IsOptional` | `GraphPin` | `bool IsOptional` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 192 |
| `IsPanning` | `NodeCanvas` | `bool IsPanning` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 236 |
| `IsPure` | `GraphFunction` | `bool IsPure` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1034 |
| `IsPure` | `NodeScriptNodeDescriptor` | `bool IsPure` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 96 |
| `IsReadOnly` | `NodeGraph` | `bool IsReadOnly` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1221 |
| `IsRunning` | `StateMachineInstance` | `bool IsRunning` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 619 |
| `IsSelecting` | `NodeCanvas` | `bool IsSelecting` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 218 |
| `IsSeparator` | `ContextMenuItem` | `bool IsSeparator` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 779 |
| `IsSerializable` | `GraphVariable` | `bool IsSerializable` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 874 |
| `IsSerializable` | `ScriptVariable` | `bool IsSerializable` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 131 |
| `IsVisible` | `ContextMenuItem` | `bool IsVisible` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 776 |
| `IsVisible` | `NodeCommentBox` | `bool IsVisible` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 616 |
| `IsVisible` | `NodeContextMenu` | `bool IsVisible` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 796 |
| `IsVisible` | `NodeSearchPopup` | `bool IsVisible` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 966 |
| `ItemHeight` | `NodeSearchPopup` | `float ItemHeight` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 996 |
| `KeyBindings` | `EditorPreferences` | `Dictionary<string, string> KeyBindings` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 142 |
| `LICMCount` | `IROptimizer` | `int LICMCount` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 933 |
| `Label` | `ContextMenuItem` | `string Label` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 758 |
| `Label` | `IRInstruction` | `string? Label` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 235 |
| `LabelInst` | `IRInstruction` | `static IRInstruction LabelInst(string label)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 305 |
| `LastConditionValues` | `StateMachineDebugger` | `Dictionary<Guid, bool> LastConditionValues` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 878 |
| `LastModifiedTime` | `ScriptVariable` | `DateTime LastModifiedTime` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 158 |
| `LastSaveTime` | `VariablePersistence` | `DateTime? LastSaveTime` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 781 |
| `LastSyncTime` | `NetworkSyncEntry` | `DateTime LastSyncTime` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 962 |
| `LastSyncedValue` | `NetworkSyncEntry` | `string? LastSyncedValue` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 965 |
| `Layout` | `NodeAutoLayout` | `static void Layout(NodeGraph graph, AutoLayoutAlgorithm algorithm, float horizontalSpacing = 300f, float verticalSpacing = 150f)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1342 |
| `LineNumber` | `CompileMessage` | `int? LineNumber` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1485 |
| `Load` | `VariablePersistence` | `void Load()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 828 |
| `LoadConstant` | `IRInstruction` | `static IRInstruction LoadConstant(string dest, string value, GraphPinDataType type, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 246 |
| `LoadEventGraphJson` | `BlueprintClass` | `void LoadEventGraphJson(string json)` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 75 |
| `LoadFromFile` | `AnimNodeScript` | `static AnimNodeScript? LoadFromFile(string filePath)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 951 |
| `LoadFromFile` | `NodeGraph` | `static NodeGraph? LoadFromFile(string filePath)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2477 |
| `LoadFromFile` | `StateMachineGraph` | `static StateMachineGraph? LoadFromFile(string filePath)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 594 |
| `LoadFromFile` | `VariablePersistence` | `void LoadFromFile(string filePath)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 885 |
| `LoadVarInst` | `IRInstruction` | `static IRInstruction LoadVarInst(string varName, string dest, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 335 |
| `Log` | `AnimBPDebugger` | `void Log(string message)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1226 |
| `MarkDirty` | `NodeScriptCompiler` | `void MarkDirty(Guid nodeId)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1638 |
| `MarkDirty` | `VariablePersistence` | `void MarkDirty()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 901 |
| `MatchScore` | `NodeSearchResult` | `float MatchScore` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 956 |
| `MaxDisplayResults` | `NodeSearchPopup` | `int MaxDisplayResults` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 990 |
| `MaxHistoryPerVariable` | `VariableWatcher` | `int MaxHistoryPerVariable` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 593 |
| `MaxHistorySize` | `EditorHistory` | `int MaxHistorySize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1176 |
| `MaxLogEntries` | `AnimBPDebugger` | `int MaxLogEntries` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1148 |
| `MaxLogEntries` | `StateMachineDebugger` | `int MaxLogEntries` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 869 |
| `MaxRecentNodes` | `NodeContextMenu` | `int MaxRecentNodes` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 811 |
| `MaxUndoSteps` | `EditorPreferences` | `int MaxUndoSteps` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 168 |
| `MaxZoom` | `NodeCanvas` | `float MaxZoom` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 206 |
| `Message` | `CompileMessage` | `string Message` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1479 |
| `Message` | `GraphValidationMessage` | `string Message` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1168 |
| `Messages` | `CompileResult` | `List<CompileMessage> Messages` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1506 |
| `Messages` | `IRGenerator` | `List<GraphValidationMessage> Messages` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 433 |
| `Metadata` | `AnimNodeScript` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 854 |
| `Metadata` | `AnimNodeScriptNode` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 236 |
| `Metadata` | `GraphNode` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 399 |
| `Metadata` | `GraphVariable` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 889 |
| `Metadata` | `NodeGraph` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1227 |
| `Metadata` | `ScriptVariable` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 167 |
| `Metadata` | `StateMachineGraph` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 364 |
| `Metadata` | `TransitionGraphNode` | `Dictionary<string, string> Metadata` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 255 |
| `MinZoom` | `NodeCanvas` | `float MinZoom` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 203 |
| `MinimapPosition` | `EditorPreferences` | `int MinimapPosition` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 112 |
| `MinimapScale` | `EditorPreferences` | `float MinimapScale` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 115 |
| `Mode` | `NetworkSyncEntry` | `NetworkSyncMode Mode` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 956 |
| `ModifiedAt` | `GraphNode` | `DateTime ModifiedAt` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 414 |
| `MouseCanvasPosition` | `NodeCanvas` | `Vector2 MouseCanvasPosition` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 245 |
| `Name` | `AnimNodeScript` | `string Name` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 815 |
| `Name` | `AnimNodeScriptPin` | `string Name` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 134 |
| `Name` | `BlueprintAsset` | `string Name` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 24 |
| `Name` | `BlueprintAsset` | `string Name` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 88 |
| `Name` | `BlueprintClass` | `string Name` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 54 |
| `Name` | `BlueprintVariable` | `string Name` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 24 |
| `Name` | `GraphPin` | `string Name` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 180 |
| `Name` | `GraphVariable` | `string Name` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 862 |
| `Name` | `NodeGraph` | `string Name` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1191 |
| `Name` | `NodeGroup` | `string Name` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 693 |
| `Name` | `ScriptVariable` | `string Name` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 91 |
| `Name` | `StateMachineGraph` | `string Name` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 343 |
| `Name` | `StateTransitionPin` | `string Name` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 179 |
| `NetworkSync` | `ScriptVariable` | `NetworkSyncMode NetworkSync` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 161 |
| `NetworkSyncInterval` | `ScriptVariable` | `float NetworkSyncInterval` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 164 |
| `NetworkVariableSync` | `NetworkVariableSync` | `NetworkVariableSync(ScriptVariableTable table)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1007 |
| `NewGraph` | `VisualScriptEditor` | `NodeGraph NewGraph(string name = "Untitled")` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1920 |
| `NodeExecutionCounts` | `AnimBPDebugger` | `Dictionary<Guid, int> NodeExecutionCounts` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1136 |
| `NodeExecutionTimes` | `AnimBPDebugger` | `Dictionary<Guid, double> NodeExecutionTimes` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1133 |
| `NodeId` | `CompileMessage` | `Guid? NodeId` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1473 |
| `NodeId` | `GraphEvent` | `Guid NodeId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 935 |
| `NodeId` | `GraphValidationMessage` | `Guid? NodeId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1159 |
| `NodeIds` | `NodeGroup` | `List<Guid> NodeIds` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 702 |
| `NodeScript` | `AnimGraphInstance` | `AnimNodeScript NodeScript` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 967 |
| `NodeTitleFontSize` | `EditorPreferences` | `float NodeTitleFontSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 174 |
| `NodeType` | `AnimNodeScriptNode` | `string NodeType` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 203 |
| `NodeType` | `GraphNode` | `string NodeType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 357 |
| `NodeType` | `NodeScriptNodeDescriptor` | `string NodeType` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 75 |
| `NodeType` | `NodeSearchResult` | `string NodeType` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 941 |
| `Nodes` | `NodeGraph` | `List<GraphNode> Nodes` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1206 |
| `OnClick` | `ContextMenuItem` | `Action? OnClick` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 770 |
| `OnConditionMet` | `WatchEntry` | `Action<string, object?>? OnConditionMet` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 572 |
| `OnConditionTriggered` | `VariableWatcher` | `event Action<string, object?>? OnConditionTriggered` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 599 |
| `OnEnterGraph` | `StateGraphNode` | `NodeGraph? OnEnterGraph` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 72 |
| `OnExitGraph` | `StateGraphNode` | `NodeGraph? OnExitGraph` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 78 |
| `OnInitialized` | `AnimGraphInstance` | `event Action? OnInitialized` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 985 |
| `OnLoaded` | `VariablePersistence` | `event Action? OnLoaded` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 785 |
| `OnPostEvaluated` | `AnimGraphInstance` | `event Action? OnPostEvaluated` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 987 |
| `OnReset` | `VariablePersistence` | `event Action? OnReset` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 786 |
| `OnSaved` | `VariablePersistence` | `event Action? OnSaved` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 784 |
| `OnStateChanged` | `StateMachineInstance` | `event Action<Guid, Guid>? OnStateChanged` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 634 |
| `OnSyncCompleted` | `NetworkVariableSync` | `event Action<NetworkSyncEntry>? OnSyncCompleted` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1002 |
| `OnSyncRequested` | `NetworkVariableSync` | `event Action<NetworkSyncEntry, object?>? OnSyncRequested` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 999 |
| `OnTransition` | `StateMachineInstance` | `event Action<StateTransitionRecord>? OnTransition` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 637 |
| `OnUpdateGraph` | `StateGraphNode` | `NodeGraph? OnUpdateGraph` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 75 |
| `OnUpdated` | `AnimGraphInstance` | `event Action<float>? OnUpdated` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 986 |
| `OnValueChanged` | `ScriptVariable` | `Action<ScriptVariable, object?, object?>? OnValueChanged` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 140 |
| `OpCode` | `IRInstruction` | `IROpCode OpCode` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 208 |
| `OpenGraph` | `VisualScriptEditor` | `void OpenGraph(NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1908 |
| `Operand1` | `IRInstruction` | `string Operand1` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 214 |
| `Operand2` | `IRInstruction` | `string Operand2` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 217 |
| `Operand3` | `IRInstruction` | `string Operand3` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 220 |
| `OptimizationStats` | `CompileResult` | `string OptimizationStats` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1512 |
| `Optimize` | `IROptimizer` | `List<IRInstruction> Optimize(List<IRInstruction> instructions)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 938 |
| `OptimizeIR` | `NodeScriptCompiler` | `List<IRInstruction> OptimizeIR(List<IRInstruction> ir)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1689 |
| `OrderIndex` | `AnimNodeScriptPin` | `int OrderIndex` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 143 |
| `OrderIndex` | `GraphPin` | `int OrderIndex` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 201 |
| `OrderIndex` | `StateTransitionPin` | `int OrderIndex` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 182 |
| `OutputCode` | `CompileResult` | `string OutputCode` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1500 |
| `OutputPins` | `AnimNodeScriptNode` | `List<AnimNodeScriptPin> OutputPins` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 233 |
| `OutputPins` | `GraphEvent` | `List<GraphPin> OutputPins` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 932 |
| `OutputPins` | `GraphFunction` | `List<GraphPin> OutputPins` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1043 |
| `OutputPins` | `GraphNode` | `List<GraphPin> OutputPins` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 396 |
| `OwnerAssetPath` | `NodeGraph` | `string? OwnerAssetPath` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1203 |
| `OwnerGraph` | `GraphNode` | `NodeGraph? OwnerGraph` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 403 |
| `OwnerNodeId` | `AnimNodeScriptPin` | `Guid OwnerNodeId` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 125 |
| `OwnerNodeId` | `GraphPin` | `Guid OwnerNodeId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 171 |
| `OwnerStateId` | `StateTransitionPin` | `Guid OwnerStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 176 |
| `Pan` | `NodeCanvas` | `void Pan(Vector2 delta)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 274 |
| `PanOffset` | `NodeCanvas` | `Vector2 PanOffset` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 191 |
| `ParentClass` | `BlueprintAsset` | `string ParentClass` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 91 |
| `ParentClass` | `BlueprintClass` | `string ParentClass` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 60 |
| `ParseDefaultValue` | `NodeGraph` | `static object? ParseDefaultValue(string? text, GraphPinDataType type)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1303 |
| `PasteNodes` | `VisualScriptEditor` | `void PasteNodes(Vector2 position)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1680 |
| `PinFontSize` | `EditorPreferences` | `float PinFontSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 177 |
| `PinId` | `GraphValidationMessage` | `Guid? PinId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1162 |
| `PopupWidth` | `NodeSearchPopup` | `float PopupWidth` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 993 |
| `Position` | `AnimNodeScriptNode` | `Vector2 Position` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 215 |
| `Position` | `GraphEvent` | `Vector2 Position` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 938 |
| `Position` | `GraphFunction` | `Vector2 Position` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1055 |
| `Position` | `GraphNode` | `Vector2 Position` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 369 |
| `Position` | `NodeCommentBox` | `Vector2 Position` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 595 |
| `Position` | `NodeContextMenu` | `Vector2 Position` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 799 |
| `Position` | `NodeSearchPopup` | `Vector2 Position` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 969 |
| `Position` | `StateGraphNode` | `Vector2 Position` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 45 |
| `Position` | `TransitionGraphNode` | `Vector2 Position` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 215 |
| `Preferences` | `VisualScriptEditor` | `EditorPreferences Preferences` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1572 |
| `PreviewFrameRate` | `AnimBPDebugger` | `int PreviewFrameRate` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1157 |
| `PreviousStateId` | `StateMachineInstance` | `Guid PreviousStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 616 |
| `PreviousValue` | `WatchEntry` | `string PreviousValue` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 563 |
| `Priority` | `StateTransitionRecord` | `int Priority` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 835 |
| `Priority` | `TransitionGraphNode` | `int Priority` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 233 |
| `RecentlyUsed` | `NodeSearchPopup` | `List<string> RecentlyUsed` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 987 |
| `RecentlyUsedNodes` | `NodeContextMenu` | `List<string> RecentlyUsedNodes` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 805 |
| `RecordBoneTransform` | `AnimBPDebugger` | `void RecordBoneTransform(string boneName, string transformStr)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1218 |
| `RecordCurveValue` | `AnimBPDebugger` | `void RecordCurveValue(string curveName, float value)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1210 |
| `RecordNodeExecution` | `AnimBPDebugger` | `void RecordNodeExecution(Guid nodeId, double executionTimeMs)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1184 |
| `Redo` | `EditorHistory` | `bool Redo(NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1261 |
| `Redo` | `VisualScriptEditor` | `void Redo()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1769 |
| `RedoCount` | `EditorHistory` | `int RedoCount` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1192 |
| `RegisterNode` | `NodeScriptNodeRegistry` | `static void RegisterNode(NodeScriptNodeDescriptor descriptor)` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 136 |
| `RegisterSync` | `NetworkVariableSync` | `NetworkSyncEntry RegisterSync(string variableName, NetworkSyncMode mode,` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1015 |
| `Reliable` | `NetworkSyncEntry` | `bool Reliable` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 971 |
| `RemoveEvent` | `NodeGraph` | `bool RemoveEvent(Guid eventId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1513 |
| `RemoveFunction` | `NodeGraph` | `bool RemoveFunction(Guid functionId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1534 |
| `RemoveNode` | `NodeCommentBox` | `void RemoveNode(Guid nodeId)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 638 |
| `RemoveNode` | `NodeGraph` | `bool RemoveNode(Guid nodeId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1375 |
| `RemoveNode` | `NodeGroup` | `void RemoveNode(Guid nodeId)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 730 |
| `RemoveNodeConnections` | `NodeGraph` | `void RemoveNodeConnections(Guid nodeId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1461 |
| `RemovePin` | `GraphNode` | `bool RemovePin(Guid pinId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 481 |
| `RemoveState` | `StateMachineGraph` | `bool RemoveState(Guid stateId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 383 |
| `RemoveTransition` | `StateMachineGraph` | `bool RemoveTransition(Guid transitionId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 446 |
| `RemoveTransitionPin` | `StateGraphNode` | `bool RemoveTransitionPin(Guid pinId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 111 |
| `RemoveVariable` | `NodeGraph` | `bool RemoveVariable(Guid variableId)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1492 |
| `RequestSync` | `NetworkVariableSync` | `void RequestSync(NetworkSyncEntry entry, object? value)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1056 |
| `Reset` | `VariablePersistence` | `void Reset()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 856 |
| `ResetRuntime` | `NodeGraph` | `void ResetRuntime()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1260 |
| `Results` | `NodeSearchPopup` | `List<NodeSearchResult> Results` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 975 |
| `ReturnType` | `GraphFunction` | `GraphPinDataType? ReturnType` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1037 |
| `RootItems` | `NodeContextMenu` | `List<ContextMenuItem> RootItems` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 802 |
| `RuntimeFrame` | `NodeGraph` | `int RuntimeFrame` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1257 |
| `RuntimeLog` | `BlueprintInstance` | `IReadOnlyList<string> RuntimeLog` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 116 |
| `RuntimeLog` | `NodeGraph` | `List<string> RuntimeLog` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1241 |
| `RuntimePinValues` | `NodeGraph` | `Dictionary<Guid, object?> RuntimePinValues` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1233 |
| `RuntimeVariableValues` | `NodeGraph` | `Dictionary<Guid, object?> RuntimeVariableValues` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1237 |
| `Save` | `VariablePersistence` | `void Save()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 799 |
| `SaveToFile` | `AnimNodeScript` | `void SaveToFile(string filePath)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 945 |
| `SaveToFile` | `NodeGraph` | `void SaveToFile(string filePath)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2468 |
| `SaveToFile` | `StateMachineGraph` | `void SaveToFile(string filePath)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 588 |
| `SaveToFile` | `VariablePersistence` | `void SaveToFile(string filePath)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 874 |
| `Scope` | `ScriptVariable` | `ScriptVariableScope Scope` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 97 |
| `ScreenToCanvas` | `NodeCanvas` | `Vector2 ScreenToCanvas(Vector2 screenPos)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 282 |
| `Search` | `NodeSearchPopup` | `void Search()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1001 |
| `Search` | `ScriptVariableTable` | `List<ScriptVariable> Search(string keyword)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 429 |
| `SearchNodes` | `NodeGraph` | `List<GraphNode> SearchNodes(string keyword)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1400 |
| `SearchNodes` | `NodeScriptNodeRegistry` | `static List<NodeScriptNodeDescriptor> SearchNodes(string keyword, NodeCategoryType? categoryFilter = null)` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 166 |
| `SearchPopup` | `VisualScriptEditor` | `NodeSearchPopup SearchPopup` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1584 |
| `SearchQuery` | `NodeSearchPopup` | `string SearchQuery` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 972 |
| `SelectNext` | `NodeSearchPopup` | `void SelectNext()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1087 |
| `SelectNode` | `NodeCanvas` | `void SelectNode(Guid nodeId, bool addToSelection = false)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 347 |
| `SelectPrevious` | `NodeSearchPopup` | `void SelectPrevious()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1096 |
| `SelectedConnectionIds` | `NodeCanvas` | `HashSet<Guid> SelectedConnectionIds` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 224 |
| `SelectedIndex` | `NodeSearchPopup` | `int SelectedIndex` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 978 |
| `SelectedNodeIds` | `NodeCanvas` | `HashSet<Guid> SelectedNodeIds` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 221 |
| `SelectedThickness` | `ConnectionRenderer` | `float SelectedThickness` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 485 |
| `SelectionEnd` | `NodeCanvas` | `Vector2? SelectionEnd` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 215 |
| `SelectionHighlightColor` | `EditorPreferences` | `string SelectionHighlightColor` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 127 |
| `SelectionStart` | `NodeCanvas` | `Vector2? SelectionStart` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 212 |
| `SerializeToJson` | `AnimNodeScript` | `string SerializeToJson()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 920 |
| `SerializeToJson` | `BlueprintAsset` | `string SerializeToJson()` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 49 |
| `SerializeToJson` | `NodeGraph` | `string SerializeToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2432 |
| `SerializeToJson` | `ScriptVariableTable` | `string SerializeToJson()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 471 |
| `SerializeToJson` | `StateMachineGraph` | `string SerializeToJson()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 565 |
| `SetInitialState` | `StateMachineGraph` | `void SetInitialState(Guid stateId)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 416 |
| `SetOutput` | `GraphNode` | `void SetOutput(NodeGraph graph, string pinName, object? value)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 778 |
| `SetPinValue` | `NodeGraph` | `void SetPinValue(Guid pinId, object? value)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1278 |
| `SetValue` | `ScriptVariableTable` | `void SetValue(string name, object? value)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 451 |
| `SetVariable` | `BlueprintInstance` | `void SetVariable(string name, object? value)` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 162 |
| `SetVariableValue` | `AnimGraphInstance` | `void SetVariableValue(string name, object? value)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1078 |
| `SetVariableValue` | `NodeGraph` | `void SetVariableValue(string name, object? value)` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1295 |
| `Severity` | `CompileMessage` | `ValidationSeverity Severity` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1470 |
| `Severity` | `GraphValidationMessage` | `ValidationSeverity Severity` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1156 |
| `ShortcutHint` | `ContextMenuItem` | `string? ShortcutHint` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 764 |
| `Show` | `NodeContextMenu` | `void Show(Vector2 position, VisualScriptEditor editor)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 914 |
| `Show` | `NodeSearchPopup` | `void Show(Vector2 position)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1127 |
| `ShowAlignmentGuides` | `EditorPreferences` | `bool ShowAlignmentGuides` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 100 |
| `ShowBrokenConnections` | `ConnectionRenderer` | `bool ShowBrokenConnections` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 494 |
| `ShowBrokenConnections` | `EditorPreferences` | `bool ShowBrokenConnections` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 124 |
| `ShowConnectionFlowAnimation` | `EditorPreferences` | `bool ShowConnectionFlowAnimation` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 118 |
| `ShowFlowAnimation` | `ConnectionRenderer` | `bool ShowFlowAnimation` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 488 |
| `ShowMinimap` | `EditorPreferences` | `bool ShowMinimap` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 109 |
| `Size` | `AnimNodeScriptNode` | `Vector2 Size` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 218 |
| `Size` | `GraphNode` | `Vector2 Size` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 372 |
| `Size` | `NodeCommentBox` | `Vector2 Size` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 598 |
| `Size` | `StateGraphNode` | `Vector2 Size` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 48 |
| `Size` | `TransitionGraphNode` | `Vector2 Size` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 218 |
| `SnapGridSize` | `EditorPreferences` | `float SnapGridSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 106 |
| `SnapToGrid` | `EditorPreferences` | `bool SnapToGrid` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 103 |
| `SourceNodeId` | `AnimNodeScriptConnection` | `Guid SourceNodeId` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 175 |
| `SourceNodeId` | `GraphConnection` | `Guid SourceNodeId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 293 |
| `SourceNodeId` | `IRInstruction` | `Guid SourceNodeId` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 229 |
| `SourcePinId` | `AnimNodeScriptConnection` | `Guid SourcePinId` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 178 |
| `SourcePinId` | `GraphConnection` | `Guid SourcePinId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 296 |
| `SourcePinId` | `IRInstruction` | `Guid SourcePinId` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 232 |
| `SourcePinId` | `TransitionGraphNode` | `Guid SourcePinId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 227 |
| `SourceStateId` | `StateTransitionRecord` | `Guid SourceStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 829 |
| `SourceStateId` | `TransitionGraphNode` | `Guid SourceStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 224 |
| `Start` | `StateMachineInstance` | `void Start()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 652 |
| `State` | `NetworkSyncEntry` | `NetworkSyncState State` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 959 |
| `StateDuration` | `StateTransitionRecord` | `float StateDuration` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 841 |
| `StateDurations` | `StateMachineDebugger` | `Dictionary<Guid, float> StateDurations` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 884 |
| `StateMachineDebugger` | `StateMachineDebugger` | `StateMachineDebugger(StateMachineInstance instance)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 895 |
| `StateMachineInstance` | `StateMachineInstance` | `StateMachineInstance(StateMachineGraph graph)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 642 |
| `StateName` | `StateGraphNode` | `string StateName` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 36 |
| `States` | `StateMachineGraph` | `List<StateGraphNode> States` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 352 |
| `Stop` | `StateMachineInstance` | `void Stop()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 670 |
| `StoreVarInst` | `IRInstruction` | `static IRInstruction StoreVarInst(string varName, string src, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 349 |
| `StrengthReduction` | `IROptimizer` | `List<IRInstruction> StrengthReduction(List<IRInstruction> instructions)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1102 |
| `StrengthReductionCount` | `IROptimizer` | `int StrengthReductionCount` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 932 |
| `Style` | `ConnectionRenderer` | `ConnectionStyle Style` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 476 |
| `SubCategory` | `NodeScriptNodeDescriptor` | `string SubCategory` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 84 |
| `SubGridLineColor` | `EditorPreferences` | `string SubGridLineColor` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 139 |
| `SubGridSize` | `EditorPreferences` | `float SubGridSize` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 82 |
| `SubTypeName` | `GraphPin` | `string? SubTypeName` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 207 |
| `Subtitle` | `GraphNode` | `string? Subtitle` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 363 |
| `Success` | `CompileResult` | `bool Success` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1497 |
| `Suggestion` | `CompileMessage` | `string? Suggestion` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1482 |
| `Suggestion` | `GraphValidationMessage` | `string? Suggestion` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1171 |
| `SyncEntries` | `NetworkVariableSync` | `List<NetworkSyncEntry> SyncEntries` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 987 |
| `SyncInterval` | `NetworkSyncEntry` | `float SyncInterval` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 968 |
| `TargetNamespace` | `NodeScriptCompiler` | `string TargetNamespace` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1534 |
| `TargetNodeId` | `AnimNodeScriptConnection` | `Guid TargetNodeId` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 181 |
| `TargetNodeId` | `GraphConnection` | `Guid TargetNodeId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 299 |
| `TargetPinId` | `AnimNodeScriptConnection` | `Guid TargetPinId` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 184 |
| `TargetPinId` | `GraphConnection` | `Guid TargetPinId` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 302 |
| `TargetSkeleton` | `AnimNodeScript` | `string? TargetSkeleton` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 824 |
| `TargetStateId` | `StateTransitionRecord` | `Guid TargetStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 832 |
| `TargetStateId` | `TransitionGraphNode` | `Guid TargetStateId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 230 |
| `Theme` | `EditorPreferences` | `EditorTheme Theme` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 94 |
| `TidyLayout` | `VisualScriptEditor` | `void TidyLayout(AutoLayoutAlgorithm algorithm = AutoLayoutAlgorithm.ExecutionFlow)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1893 |
| `Timestamp` | `EditorAction` | `DateTime Timestamp` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1160 |
| `Timestamp` | `StateTransitionRecord` | `float Timestamp` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 838 |
| `Title` | `AnimNodeScriptNode` | `string Title` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 206 |
| `Title` | `GraphNode` | `string Title` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 360 |
| `Title` | `NodeCommentBox` | `string Title` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 589 |
| `Title` | `NodeScriptNodeDescriptor` | `string Title` | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 78 |
| `Title` | `NodeSearchResult` | `string Title` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 944 |
| `ToJson` | `BlueprintVariable` | `string ToJson()` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 38 |
| `ToJson` | `GraphConnection` | `string ToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 328 |
| `ToJson` | `GraphEvent` | `string ToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 993 |
| `ToJson` | `GraphFunction` | `string ToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1118 |
| `ToJson` | `GraphNode` | `string ToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 834 |
| `ToJson` | `GraphPin` | `string ToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 265 |
| `ToJson` | `GraphVariable` | `string ToJson()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 894 |
| `ToJson` | `ScriptVariable` | `string ToJson()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 320 |
| `ToJson` | `StateGraphNode` | `string ToJson()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 152 |
| `ToJson` | `TransitionGraphNode` | `string ToJson()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 315 |
| `ToString` | `CompileMessage` | `override string ToString()` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1487 |
| `ToString` | `GraphValidationMessage` | `override string ToString()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1173 |
| `ToString` | `IRInstruction` | `override string ToString()` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 363 |
| `ToString` | `StateTransitionRecord` | `override string ToString()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 846 |
| `ToggleCollapse` | `NodeGroup` | `void ToggleCollapse()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 738 |
| `TopologicalSort` | `NodeGraph` | `List<GraphNode> TopologicalSort()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1619 |
| `TotalBytesReceived` | `NetworkVariableSync` | `long TotalBytesReceived` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 996 |
| `TotalBytesSent` | `NetworkVariableSync` | `long TotalBytesSent` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 995 |
| `TotalSyncErrors` | `NetworkVariableSync` | `int TotalSyncErrors` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 994 |
| `TotalSyncs` | `NetworkVariableSync` | `int TotalSyncs` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 993 |
| `TotalTime` | `AnimGraphInstance` | `float TotalTime` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 976 |
| `TotalTime` | `StateMachineInstance` | `float TotalTime` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 622 |
| `TrackStateDurations` | `StateMachineDebugger` | `bool TrackStateDurations` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 890 |
| `TransitionHistory` | `StateMachineInstance` | `List<StateTransitionRecord> TransitionHistory` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 628 |
| `TransitionId` | `StateTransitionRecord` | `Guid TransitionId` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 826 |
| `TransitionIds` | `StateTransitionPin` | `List<Guid> TransitionIds` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 188 |
| `TransitionName` | `StateTransitionRecord` | `string TransitionName` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 823 |
| `TransitionName` | `TransitionGraphNode` | `string TransitionName` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 209 |
| `TransitionPins` | `StateGraphNode` | `List<StateTransitionPin> TransitionPins` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 69 |
| `Transitions` | `StateMachineGraph` | `List<TransitionGraphNode> Transitions` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 355 |
| `Type` | `BlueprintVariable` | `GraphPinDataType Type` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 27 |
| `UnaryOp` | `IRInstruction` | `static IRInstruction UnaryOp(IROpCode op, string dest, string src, Guid nodeId = default)` | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 276 |
| `Undo` | `EditorHistory` | `bool Undo(NodeGraph graph)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1235 |
| `Undo` | `VisualScriptEditor` | `void Undo()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1761 |
| `UndoCount` | `EditorHistory` | `int UndoCount` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1188 |
| `UnregisterSync` | `NetworkVariableSync` | `bool UnregisterSync(string variableName)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1048 |
| `Unwatch` | `VariableWatcher` | `bool Unwatch(string variableName)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 641 |
| `Update` | `AnimGraphInstance` | `void Update(float deltaTime)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1025 |
| `Update` | `StateMachineInstance` | `void Update(float deltaTime)` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 683 |
| `UpdateAll` | `VariableWatcher` | `void UpdateAll()` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 649 |
| `UpdateDebugInfo` | `AnimBPDebugger` | `void UpdateDebugInfo()` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1170 |
| `UpdateGraphConnections` | `AnimNodeScript` | `List<AnimNodeScriptConnection> UpdateGraphConnections` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 836 |
| `UpdateGraphNodes` | `AnimNodeScript` | `List<AnimNodeScriptNode> UpdateGraphNodes` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 833 |
| `UpdatePinCount` | `StateGraphNode` | `int UpdatePinCount` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 86 |
| `UpdateSelection` | `NodeCanvas` | `void UpdateSelection(Vector2 canvasPos)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 308 |
| `UsageFrequency` | `NodeSearchPopup` | `Dictionary<string, int> UsageFrequency` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 984 |
| `Validate` | `NodeGraph` | `List<GraphValidationMessage> Validate()` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2226 |
| `Validate` | `StateMachineGraph` | `List<GraphValidationMessage> Validate()` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 483 |
| `Value` | `ScriptVariable` | `object? Value` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 109 |
| `VariableId` | `NetworkSyncEntry` | `Guid VariableId` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 950 |
| `VariableId` | `WatchEntry` | `Guid VariableId` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 551 |
| `VariableName` | `NetworkSyncEntry` | `string VariableName` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 953 |
| `VariableName` | `WatchEntry` | `string VariableName` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 554 |
| `VariablePersistence` | `VariablePersistence` | `VariablePersistence(ScriptVariableTable table)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 791 |
| `VariableTable` | `NetworkVariableSync` | `ScriptVariableTable VariableTable` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 984 |
| `VariableTable` | `VariablePersistence` | `ScriptVariableTable VariableTable` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 772 |
| `VariableTable` | `VariableWatcher` | `ScriptVariableTable VariableTable` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 584 |
| `VariableWatcher` | `VariableWatcher` | `VariableWatcher(ScriptVariableTable table)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 604 |
| `Variables` | `AnimGraphInstance` | `Dictionary<string, object?> Variables` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 970 |
| `Variables` | `AnimNodeScript` | `List<ScriptVariable> Variables` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 845 |
| `Variables` | `BlueprintAsset` | `List<BlueprintVariable>? Variables` | `YamaEngine/VisualScript/BlueprintAsset.cs` | 92 |
| `Variables` | `BlueprintClass` | `List<BlueprintVariable> Variables` | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 67 |
| `Variables` | `NodeGraph` | `List<GraphVariable> Variables` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1212 |
| `Version` | `AnimNodeScript` | `int Version` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 851 |
| `Version` | `NodeGraph` | `int Version` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1224 |
| `Version` | `StateMachineGraph` | `int Version` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 367 |
| `VerticalGuides` | `NodeCanvas` | `List<float> VerticalGuides` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 251 |
| `Watch` | `VariableWatcher` | `WatchEntry Watch(string variableName, string? condition = null)` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 612 |
| `WatchEntries` | `VariableWatcher` | `List<WatchEntry> WatchEntries` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 587 |
| `Width` | `NodeCanvas` | `float Width` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 197 |
| `YOffset` | `GraphPin` | `float YOffset` | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 204 |
| `YOffset` | `StateTransitionPin` | `float YOffset` | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 185 |
| `ZOrder` | `NodeCommentBox` | `int ZOrder` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 622 |
| `ZOrder` | `NodeGroup` | `int ZOrder` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 711 |
| `ZoomIn` | `NodeCanvas` | `void ZoomIn()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 264 |
| `ZoomLevel` | `NodeCanvas` | `float ZoomLevel` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 194 |
| `ZoomOut` | `NodeCanvas` | `void ZoomOut()` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 269 |
| `ZoomStep` | `NodeCanvas` | `float ZoomStep` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 209 |
| `ZoomTo` | `NodeCanvas` | `void ZoomTo(float level, Vector2? center = null)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 256 |
| `errors` | `VisualScriptEditor` | `(bool success, string output, List<GraphValidationMessage> errors)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1858 |
| `name` | `AnimGraphInstance` | `T? GetVariableValue<T>(string name)` | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1065 |
| `nodes` | `NodeCanvas` | `(Vector2 minimapOffset, float minimapZoom, List<(Guid id, Vector2 pos, Vector2 size, string color)> nodes)` | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 434 |
| `notnull` | `ScriptVariable` | `T? GetValue<T>() where T : notnull` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 241 |
| `notnull` | `ScriptVariableTable` | `T? GetValue<T>(string name) where T : notnull` | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 442 |
