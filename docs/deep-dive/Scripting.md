# 深度说明 · Scripting

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 23 |
| 类型声明 | 227 |
| 公开/受保护成员 | 1016 |
| 源码行数 | 11028 |
| 命名空间 | 3 |
| 外部 using 命名空间 | 28 |
| 平均成员/类型 | 4.48 |

---

## 结构画像

本组共 227 个类型声明，类型形态分布：`class` 204、`enum` 11、`struct` 10、`interface` 2。
公开/受保护成员 1016 个，平均每个类型 4.48 个。
命名空间分布：`YamaEngine.Scripting` 206、`YamaEngine.Scripting.Abi` 18、`YamaEngine.Scripting.Generated` 3。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2662 | 54 | 252 |
| `YamaEngine/Scripting/NodeScriptSystem.cs` | 1408 | 106 | 247 |
| `YamaEngine/Scripting/ScriptRuntime.cs` | 1390 | 9 | 69 |
| `YamaEngine/Scripting/ScriptEngine.cs` | 914 | 6 | 69 |
| `YamaEngine/Scripting/ScriptHotReload.cs` | 876 | 8 | 58 |
| `YamaEngine/Scripting/ScriptRegistry.cs` | 862 | 3 | 44 |
| `YamaEngine/Scripting/ScriptComponent.cs` | 671 | 10 | 57 |
| `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 435 | 3 | 23 |
| `YamaEngine/Scripting/ScriptTemplates.cs` | 353 | 4 | 31 |
| `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 301 | 1 | 13 |
| `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 181 | 2 | 10 |
| `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 173 | 1 | 23 |
| `YamaEngine/Scripting/Abi/PropertyBag.cs` | 141 | 1 | 11 |
| `YamaEngine/Scripting/ScriptEventBus.cs` | 138 | 6 | 19 |
| `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 99 | 1 | 13 |
| `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 96 | 1 | 22 |
| `YamaEngine/Scripting/Abi/SignalBus.cs` | 91 | 2 | 14 |
| `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 59 | 2 | 8 |
| `YamaEngine/Scripting/Abi/NodeRef.cs` | 50 | 2 | 12 |
| `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 48 | 1 | 11 |
| `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 46 | 2 | 8 |
| `YamaEngine/Scripting/Abi/ScriptVariantKind.cs` | 22 | 1 | 0 |
| `YamaEngine/Scripting/Abi/ScriptSerializeFieldAttribute.cs` | 12 | 1 | 2 |

## 行数最高的十个文件

- `YamaEngine/Scripting/VisualScriptingSystem.cs` — 2662 行
- `YamaEngine/Scripting/NodeScriptSystem.cs` — 1408 行
- `YamaEngine/Scripting/ScriptRuntime.cs` — 1390 行
- `YamaEngine/Scripting/ScriptEngine.cs` — 914 行
- `YamaEngine/Scripting/ScriptHotReload.cs` — 876 行
- `YamaEngine/Scripting/ScriptRegistry.cs` — 862 行
- `YamaEngine/Scripting/ScriptComponent.cs` — 671 行
- `YamaEngine/Scripting/ScriptAssemblyLoader.cs` — 435 行
- `YamaEngine/Scripting/ScriptTemplates.cs` — 353 行
- `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` — 301 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 222 |
| `System.Numerics` | 202 |
| `System.Linq` | 199 |
| `System.Reflection` | 190 |
| `YamaEngine.ECS` | 188 |
| `System.Text` | 168 |
| `System.Globalization` | 162 |
| `System.Diagnostics` | 129 |
| `System.Text.Json` | 107 |
| `System.Text.Json.Nodes` | 106 |
| `YamaEngine.Core` | 73 |
| `YamaEngine.Gameplay` | 54 |
| `System.IO` | 28 |
| `Microsoft.CodeAnalysis` | 23 |
| `Microsoft.CodeAnalysis.CSharp` | 23 |
| `Microsoft.CodeAnalysis.Emit` | 23 |
| `System.Threading` | 21 |
| `System.Runtime.InteropServices` | 15 |
| `Microsoft.CodeAnalysis.Text` | 15 |
| `System.Collections.Concurrent` | 10 |
| `System.Collections` | 10 |
| `YamaEngine.Audio` | 9 |
| `YamaEngine.Input` | 9 |
| `YamaEngine.Physics` | 9 |
| `System.Threading.Tasks` | 8 |
| `System.Runtime.Loader` | 3 |
| `System.Runtime.CompilerServices` | 3 |
| `YamaEngine.CodeEditing` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 51 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Scripting.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `FixedStepClock` | `class` | 13 | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 21 |
| `IScriptLifecycle` | `interface` | 0 | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 7 |
| `LifecycleDispatcher` | `class` | 8 | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 16 |
| `NodeRef` | `struct` | 7 | `YamaEngine/Scripting/Abi/NodeRef.cs` | 8 |
| `NodeHandleTable` | `class` | 5 | `YamaEngine/Scripting/Abi/NodeRef.cs` | 21 |
| `PropertyBag` | `class` | 11 | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 8 |
| `ScriptBinding` | `class` | 11 | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 10 |
| `ScriptDescriptor` | `class` | 3 | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 6 |
| `ScriptRegistry` | `class` | 5 | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 18 |
| `ScriptSerializeFieldAttribute` | `class` | 2 | `YamaEngine/Scripting/Abi/ScriptSerializeFieldAttribute.cs` | 7 |
| `ScriptVariant` | `class` | 22 | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 11 |
| `ScriptVariantKind` | `enum` | 0 | `YamaEngine/Scripting/Abi/ScriptVariantKind.cs` | 4 |
| `SignalSubscription` | `struct` | 6 | `YamaEngine/Scripting/Abi/SignalBus.cs` | 7 |
| `SignalBus` | `class` | 8 | `YamaEngine/Scripting/Abi/SignalBus.cs` | 18 |
| `YamaScriptBindingLoadResult` | `class` | 6 | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 11 |
| `YamaScriptBindingLoader` | `class` | 4 | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 49 |
| `YamaScriptDeclaration` | `class` | 13 | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 19 |
| `YamaScriptHost` | `class` | 23 | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 30 |
| `NodeScriptDataType` | `enum` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 35 |
| `PinDirection` | `enum` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 42 |
| `NodeCategory` | `enum` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 45 |
| `NodeScriptLog` | `class` | 2 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 52 |
| `NodeScriptTypeUtils` | `class` | 9 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 59 |
| `NodeScriptPin` | `class` | 10 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 207 |
| `NodeScriptEdge` | `class` | 5 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 222 |
| `NodeScriptVariable` | `class` | 11 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 236 |
| `NodeScriptFunction` | `class` | 7 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 270 |
| `NodeScriptExecutionContext` | `class` | 16 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 286 |
| `NodeScriptNode` | `class` | 23 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 324 |
| `GetVariableNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 405 |
| `SetVariableNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 421 |
| `GetGlobalVariableNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 428 |
| `SetGlobalVariableNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 435 |
| `GetAttributeNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 442 |
| `SetAttributeNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 449 |
| `SequenceNode` | `class` | 4 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 458 |
| `IfNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 466 |
| `WhileNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 473 |
| `ForNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 480 |
| `ForEachNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 487 |
| `SwitchNode` | `class` | 4 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 494 |
| `DoOnceNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 502 |
| `FlipFlopNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 510 |
| `EventNodeBase` | `class` | 4 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 520 |
| `OnBeginNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 528 |
| `OnTickNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 529 |
| `OnCollisionNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 530 |
| `OnTriggerNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 531 |
| `OnSpawnNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 532 |
| `OnDestroyNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 533 |
| `CustomEventNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 534 |
| `CallFunctionNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 538 |
| `CallMethodNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 545 |
| `BinaryMathNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 554 |
| `AddNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 560 |
| `SubNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 561 |
| `MulNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 562 |
| `DivNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 563 |
| `MinNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 564 |
| `MaxNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 565 |
| `ModNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 566 |
| `AbsNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 567 |
| `UnaryMathNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 569 |
| `SqrtNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 575 |
| `SinNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 576 |
| `CosNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 577 |
| `TanNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 578 |
| `CeilNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 579 |
| `FloorNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 580 |
| `NegateNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 581 |
| `PowNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 583 |
| `DotNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 584 |
| `CrossNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 585 |
| `LerpNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 586 |
| `ClampNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 587 |
| `RandomNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 588 |
| `LerpVectorNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 589 |
| `AndNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 593 |
| `OrNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 594 |
| `NotNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 595 |
| `XorNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 596 |
| `EqualNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 597 |
| `NotEqualNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 598 |
| `GreaterNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 599 |
| `LessNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 600 |
| `GreaterEqualNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 601 |
| `LessEqualNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 602 |
| `MakeVectorNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 606 |
| `BreakVectorNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 607 |
| `NormalizeNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 608 |
| `LengthNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 609 |
| `DistanceNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 610 |
| `ReflectNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 611 |
| `CastNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 615 |
| `ToStringNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 616 |
| `ToFloatNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 617 |
| `ToIntNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 618 |
| `ToBoolNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 619 |
| `SpawnEntityNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 623 |
| `DestroyEntityNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 624 |
| `GetEntityNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 625 |
| `GetComponentNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 626 |
| `SetComponentNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 627 |
| `PrintNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 631 |
| `LogNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 632 |
| `BreakpointNode` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 633 |
| `DelayNode` | `class` | 4 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 638 |
| `TimelineNode` | `class` | 9 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 649 |
| `SetTimerNode` | `class` | 3 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 692 |
| `NodeScriptNodeCatalog` | `class` | 5 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 715 |
| `NodeScriptGraph` | `class` | 23 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 770 |
| `NodeScriptInterpreter` | `class` | 7 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 841 |
| `NodeScriptOpCode` | `enum` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 920 |
| `NodeScriptInstruction` | `struct` | 8 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 934 |
| `NodeScriptBytecode` | `class` | 6 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 947 |
| `NodeScriptBytecodeCompiler` | `class` | 1 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 959 |
| `NodeScriptVM` | `class` | 7 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1055 |
| `NodeScriptDiagnostic` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1134 |
| `CompiledNodeScript` | `class` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1135 |
| `ICompiledNodeScript` | `interface` | 0 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1136 |
| `NodeScriptCompiler` | `class` | 7 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1138 |
| `NodeScriptComponent` | `struct` | 4 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1268 |
| `NodeScriptExecutionSystem` | `class` | 6 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1276 |
| `NodeScriptRegistry` | `class` | 14 | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1355 |
| `LoadedAssemblyInfo` | `class` | 6 | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 17 |
| `ScriptLoadContext` | `class` | 3 | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 50 |
| `ScriptAssemblyLoader` | `class` | 14 | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 133 |
| `SerializeFieldAttribute` | `class` | 5 | `YamaEngine/Scripting/ScriptComponent.cs` | 20 |
| `HideInInspectorAttribute` | `class` | 0 | `YamaEngine/Scripting/ScriptComponent.cs` | 43 |
| `RequireComponentAttribute` | `class` | 2 | `YamaEngine/Scripting/ScriptComponent.cs` | 50 |
| `WaitForSeconds` | `class` | 2 | `YamaEngine/Scripting/ScriptComponent.cs` | 67 |
| `WaitForEndOfFrame` | `class` | 0 | `YamaEngine/Scripting/ScriptComponent.cs` | 81 |
| `WaitForFixedUpdate` | `class` | 0 | `YamaEngine/Scripting/ScriptComponent.cs` | 86 |
| `CustomYieldInstruction` | `class` | 1 | `YamaEngine/Scripting/ScriptComponent.cs` | 92 |
| `CoroutinePhase` | `enum` | 0 | `YamaEngine/Scripting/ScriptComponent.cs` | 108 |
| `Coroutine` | `class` | 4 | `YamaEngine/Scripting/ScriptComponent.cs` | 119 |
| `ScriptComponent` | `class` | 43 | `YamaEngine/Scripting/ScriptComponent.cs` | 257 |
| `ScriptDiagnosticSeverity` | `enum` | 0 | `YamaEngine/Scripting/ScriptEngine.cs` | 25 |
| `ScriptDiagnostic` | `class` | 10 | `YamaEngine/Scripting/ScriptEngine.cs` | 36 |
| `ScriptFile` | `class` | 5 | `YamaEngine/Scripting/ScriptEngine.cs` | 78 |
| `ScriptSource` | `class` | 8 | `YamaEngine/Scripting/ScriptEngine.cs` | 113 |
| `CompileResult` | `class` | 12 | `YamaEngine/Scripting/ScriptEngine.cs` | 191 |
| `ScriptEngine` | `class` | 34 | `YamaEngine/Scripting/ScriptEngine.cs` | 245 |
| `ScriptEventBus` | `class` | 7 | `YamaEngine/Scripting/ScriptEventBus.cs` | 15 |
| `GameStartedEvent` | `struct` | 3 | `YamaEngine/Scripting/ScriptEventBus.cs` | 96 |
| `GamePauseEvent` | `struct` | 2 | `YamaEngine/Scripting/ScriptEventBus.cs` | 108 |
| `SceneLoadedEvent` | `struct` | 2 | `YamaEngine/Scripting/ScriptEventBus.cs` | 115 |
| `ObjectSpawnedEvent` | `struct` | 3 | `YamaEngine/Scripting/ScriptEventBus.cs` | 122 |
| `ObjectDestroyedEvent` | `struct` | 2 | `YamaEngine/Scripting/ScriptEventBus.cs` | 133 |
| `ScriptReloadedEventArgs` | `class` | 7 | `YamaEngine/Scripting/ScriptHotReload.cs` | 39 |
| `ScriptReloadFailedEventArgs` | `class` | 4 | `YamaEngine/Scripting/ScriptHotReload.cs` | 64 |
| `ScriptFileChangedEventArgs` | `class` | 3 | `YamaEngine/Scripting/ScriptHotReload.cs` | 80 |
| `ScriptInstanceState` | `class` | 4 | `YamaEngine/Scripting/ScriptHotReload.cs` | 97 |
| `AssemblyStateSnapshot` | `class` | 3 | `YamaEngine/Scripting/ScriptHotReload.cs` | 113 |
| `HotReloadOptions` | `class` | 10 | `YamaEngine/Scripting/ScriptHotReload.cs` | 125 |
| `CompilationResult` | `class` | 8 | `YamaEngine/Scripting/ScriptHotReload.cs` | 163 |
| `ScriptHotReload` | `class` | 19 | `YamaEngine/Scripting/ScriptHotReload.cs` | 183 |
| `ScriptInstanceSnapshot` | `class` | 4 | `YamaEngine/Scripting/ScriptRegistry.cs` | 19 |
| `ScriptStateSnapshot` | `class` | 2 | `YamaEngine/Scripting/ScriptRegistry.cs` | 38 |
| `ScriptRegistry` | `class` | 38 | `YamaEngine/Scripting/ScriptRegistry.cs` | 56 |
| `ScriptCompiler` | `class` | 8 | `YamaEngine/Scripting/ScriptRuntime.cs` | 47 |
| `ScriptInstance` | `class` | 17 | `YamaEngine/Scripting/ScriptRuntime.cs` | 336 |
| `ScriptRuntimeManager` | `class` | 20 | `YamaEngine/Scripting/ScriptRuntime.cs` | 629 |
| `ScriptAPI` | `class` | 0 | `YamaEngine/Scripting/ScriptRuntime.cs` | 1029 |
| `Input` | `class` | 4 | `YamaEngine/Scripting/ScriptRuntime.cs` | 1058 |
| `Transform` | `class` | 10 | `YamaEngine/Scripting/ScriptRuntime.cs` | 1136 |
| `Physics` | `class` | 4 | `YamaEngine/Scripting/ScriptRuntime.cs` | 1222 |
| `Audio` | `class` | 2 | `YamaEngine/Scripting/ScriptRuntime.cs` | 1302 |
| `Debug` | `class` | 4 | `YamaEngine/Scripting/ScriptRuntime.cs` | 1358 |
| `ScriptTemplates` | `class` | 5 | `YamaEngine/Scripting/ScriptTemplates.cs` | 27 |
| `RotatingObject` | `class` | 8 | `YamaEngine/Scripting/ScriptTemplates.cs` | 93 |
| `TriggerZone` | `class` | 9 | `YamaEngine/Scripting/ScriptTemplates.cs` | 165 |
| `FollowTarget` | `class` | 9 | `YamaEngine/Scripting/ScriptTemplates.cs` | 276 |
| `NodeScriptDataType` | `enum` | 0 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 34 |
| `PinDirection` | `enum` | 0 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 57 |
| `NodeType` | `enum` | 0 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 66 |
| `NodeScriptTypeUtils` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 86 |
| `NodeScriptPin` | `class` | 10 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 176 |
| `NodeScriptLink` | `class` | 6 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 221 |
| `NodeScriptNode` | `class` | 24 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 256 |
| `NodeScriptGraph` | `class` | 16 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 375 |
| `EventNode` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 486 |
| `OnBeginPlayNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 513 |
| `OnEndPlayNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 520 |
| `OnTickNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 527 |
| `OnCollisionNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 537 |
| `OnOverlapNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 549 |
| `OnCustomEventNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 559 |
| `OnKeyPressedNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 570 |
| `OnKeyReleasedNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 582 |
| `OnAxisInputNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 593 |
| `OnTakeDamageNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 607 |
| `OnDeathNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 618 |
| `OnSpawnNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 628 |
| `OnInteractNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 635 |
| `BranchNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 652 |
| `SequenceNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 676 |
| `WhileLoopNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 704 |
| `ForLoopNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 735 |
| `ForEachLoopNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 774 |
| `GateNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 818 |
| `DelayNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 853 |
| `DoOnceNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 878 |
| `SwitchOnIntNode` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 907 |
| `SwitchOnStringNode` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 950 |
| `GetVariableNode` | `class` | 5 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 993 |
| `SetVariableNode` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1019 |
| `MathOperatorNode` | `class` | 0 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1050 |
| `OpKind` | `enum` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1053 |
| `CallFunctionNode` | `class` | 6 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1163 |
| `GetEntityPropertyNode` | `class` | 5 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1243 |
| `SetEntityPropertyNode` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1271 |
| `SpawnEntityNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1298 |
| `DestroyEntityNode` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1324 |
| `GetActorNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1346 |
| `SetActorPropertyNode` | `class` | 3 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1372 |
| `NodeScriptExecutionContext` | `class` | 12 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1420 |
| `NodeScriptExecutor` | `class` | 27 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1468 |
| `NodeScriptAsset` | `class` | 9 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1782 |
| `NodeScriptInstance` | `class` | 10 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1831 |
| `NodeScriptComponent` | `struct` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1885 |
| `NodeScriptActorComponent` | `class` | 9 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1909 |
| `NodeScriptSystem` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1962 |
| `NodeScriptAssetDatabase` | `class` | 6 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2012 |
| `NodeScriptNodeFactory` | `class` | 2 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2061 |
| `NodeScriptRuntime` | `class` | 4 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2133 |
| `NodeScriptCompiler` | `class` | 8 | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2266 |
