# 深度说明 · VisualScript

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 9 |
| 类型声明 | 100 |
| 公开/受保护成员 | 831 |
| 源码行数 | 12580 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 7 |
| 平均成员/类型 | 8.31 |

---

## 结构画像

本组共 100 个类型声明，类型形态分布：`class` 80、`enum` 19、`interface` 1。
公开/受保护成员 831 个，平均每个类型 8.31 个。
命名空间分布：`YamaEngine.VisualScript` 100。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/VisualScript/NodeGraphSystem.cs` | 2665 | 15 | 179 |
| `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 2501 | 4 | 17 |
| `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1994 | 17 | 195 |
| `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1719 | 9 | 55 |
| `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1285 | 33 | 124 |
| `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 1122 | 11 | 99 |
| `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 1036 | 7 | 123 |
| `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 163 | 3 | 24 |
| `YamaEngine/VisualScript/BlueprintAsset.cs` | 95 | 1 | 15 |

## 行数最高的十个文件

- `YamaEngine/VisualScript/NodeGraphSystem.cs` — 2665 行
- `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` — 2501 行
- `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` — 1994 行
- `YamaEngine/VisualScript/NodeScriptCompiler.cs` — 1719 行
- `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` — 1285 行
- `YamaEngine/VisualScript/ScriptVariableSystem.cs` — 1122 行
- `YamaEngine/VisualScript/StateMachineGraphSystem.cs` — 1036 行
- `YamaEngine/VisualScript/BlueprintClassSystem.cs` — 163 行
- `YamaEngine/VisualScript/BlueprintAsset.cs` — 95 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 100 |
| `System.Linq` | 99 |
| `System.Numerics` | 87 |
| `System.Text.Json` | 79 |
| `System.Text.Json.Serialization` | 19 |
| `YamaEngine.UI` | 15 |
| `System.Text` | 9 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/VisualScript.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AnimPinDataType` | `enum` | 0 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 36 |
| `AnimNodeCategory` | `enum` | 0 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 83 |
| `AnimNodeScriptPin` | `class` | 12 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 119 |
| `AnimNodeScriptConnection` | `class` | 7 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 169 |
| `AnimNodeScriptNode` | `class` | 18 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 197 |
| `AnimBP_EventInitialize` | `class` | 2 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 279 |
| `AnimBP_EventNodeScriptUpdate` | `class` | 2 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 300 |
| `AnimBP_EventPostEvaluate` | `class` | 2 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 323 |
| `AnimBP_GetBoneTransform` | `class` | 2 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 348 |
| `AnimBP_SetBoneTransform` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 376 |
| `AnimBP_GetBoneLocation` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 397 |
| `AnimBP_GetBoneRotation` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 415 |
| `AnimBP_GetCurveValue` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 437 |
| `AnimBP_SetCurveValue` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 455 |
| `AnimBP_GetSocketTransform` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 476 |
| `AnimBP_GetSocketLocation` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 493 |
| `AnimBP_GetSocketRotation` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 510 |
| `AnimBP_GetMeshScale` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 527 |
| `AnimBP_GetOwnerRotation` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 542 |
| `AnimBP_MultiplyFloat` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 561 |
| `AnimBP_ClampFloat` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 578 |
| `AnimBP_LerpFloat` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 596 |
| `AnimBP_TransformBone` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 618 |
| `AnimBP_ForwardSolve` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 642 |
| `AnimBP_TwoBoneIK` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 663 |
| `AnimBP_LookAtIK` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 690 |
| `AnimBP_SpringIK` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 713 |
| `AnimBP_ApplyAdditive` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 740 |
| `AnimBP_BlendPoses` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 759 |
| `AnimBP_LayeredBoneBlend` | `class` | 1 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 778 |
| `AnimNodeScript` | `class` | 23 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 809 |
| `AnimGraphInstance` | `class` | 14 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 964 |
| `AnimBPDebugger` | `class` | 21 | `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs` | 1121 |
| `BlueprintAsset` | `class` | 15 | `YamaEngine/VisualScript/BlueprintAsset.cs` | 18 |
| `BlueprintVariable` | `class` | 6 | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 21 |
| `BlueprintClass` | `class` | 10 | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 51 |
| `BlueprintInstance` | `class` | 8 | `YamaEngine/VisualScript/BlueprintClassSystem.cs` | 105 |
| `GraphPinDirection` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 33 |
| `GraphPinDataType` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 44 |
| `VariableAccessLevel` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 95 |
| `FunctionAccessModifier` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 110 |
| `PinDisplayType` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 127 |
| `CompileOutputFormat` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 144 |
| `GraphPin` | `class` | 22 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 165 |
| `GraphConnection` | `class` | 10 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 287 |
| `GraphNode` | `class` | 34 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 351 |
| `GraphVariable` | `class` | 13 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 856 |
| `GraphEvent` | `class` | 15 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 917 |
| `GraphFunction` | `class` | 21 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1016 |
| `ValidationSeverity` | `enum` | 0 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1139 |
| `GraphValidationMessage` | `class` | 7 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1153 |
| `NodeGraph` | `class` | 57 | `YamaEngine/VisualScript/NodeGraphSystem.cs` | 1185 |
| `IROpCode` | `enum` | 0 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 31 |
| `IRInstruction` | `class` | 21 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 205 |
| `IRGenerator` | `class` | 3 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 427 |
| `IROptimizer` | `class` | 10 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 926 |
| `CSharpCodeGenerator` | `class` | 1 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1174 |
| `CompileMessage` | `class` | 7 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1467 |
| `CompileResult` | `class` | 6 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1494 |
| `NodeScriptCompiler` | `class` | 7 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1519 |
| `INodeScriptScript` | `interface` | 0 | `YamaEngine/VisualScript/NodeScriptCompiler.cs` | 1710 |
| `NodeCategoryType` | `enum` | 0 | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 34 |
| `NodeScriptNodeDescriptor` | `class` | 9 | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 72 |
| `NodeScriptNodeRegistry` | `class` | 7 | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 108 |
| `NodeScriptNodeExecutor` | `class` | 1 | `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs` | 2206 |
| `ScriptVariableScope` | `enum` | 0 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 29 |
| `VariableConstraintType` | `enum` | 0 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 46 |
| `NetworkSyncMode` | `enum` | 0 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 63 |
| `ScriptVariable` | `class` | 27 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 85 |
| `ScriptVariableTable` | `class` | 14 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 342 |
| `WatchEntry` | `class` | 9 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 548 |
| `VariableWatcher` | `class` | 11 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 581 |
| `VariablePersistence` | `class` | 13 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 769 |
| `NetworkSyncState` | `enum` | 0 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 929 |
| `NetworkSyncEntry` | `class` | 9 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 947 |
| `NetworkVariableSync` | `class` | 16 | `YamaEngine/VisualScript/ScriptVariableSystem.cs` | 981 |
| `StateGraphNode` | `class` | 26 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 30 |
| `StateTransitionPin` | `class` | 7 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 170 |
| `TransitionGraphNode` | `class` | 22 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 203 |
| `StateMachineGraph` | `class` | 25 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 337 |
| `StateMachineInstance` | `class` | 17 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 607 |
| `StateTransitionRecord` | `class` | 9 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 820 |
| `StateMachineDebugger` | `class` | 17 | `YamaEngine/VisualScript/StateMachineGraphSystem.cs` | 857 |
| `ConnectionStyle` | `enum` | 0 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 32 |
| `EditorTheme` | `enum` | 0 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 47 |
| `GridDisplayMode` | `enum` | 0 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 62 |
| `EditorPreferences` | `class` | 27 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 76 |
| `NodeCanvas` | `class` | 35 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 188 |
| `ConnectionRenderer` | `class` | 15 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 473 |
| `NodeCommentBox` | `class` | 17 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 583 |
| `NodeGroup` | `class` | 12 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 687 |
| `ContextMenuItem` | `class` | 11 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 752 |
| `NodeContextMenu` | `class` | 10 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 793 |
| `NodeSearchResult` | `class` | 6 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 938 |
| `NodeSearchPopup` | `class` | 16 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 963 |
| `EditorAction` | `class` | 5 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1145 |
| `EditorHistory` | `class` | 10 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1167 |
| `AutoLayoutAlgorithm` | `enum` | 0 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1320 |
| `NodeAutoLayout` | `class` | 1 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1337 |
| `VisualScriptEditor` | `class` | 30 | `YamaEngine/VisualScript/VisualScriptEditorSystem.cs` | 1569 |
