# 签名倒排索引 · `YamaEngine.Scripting`

> 855 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 855 |
| 不同成员名 | 558 |
| 涉及类型 | 118 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Actor` | `NodeScriptExecutionContext` | `Actor? Actor` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1441 |
| `Actor` | `NodeScriptExecutor` | `Actor? Actor` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1760 |
| `Actor` | `NodeScriptExecutor` | `Actor? Actor` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1767 |
| `AddCase` | `SwitchOnIntNode` | `NodeScriptPin AddCase(int value)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 921 |
| `AddCase` | `SwitchOnStringNode` | `NodeScriptPin AddCase(string value)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 962 |
| `AddDataInput` | `NodeScriptNode` | `NodeScriptPin AddDataInput(string name, NodeScriptDataType type, object? defaultValue = null)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 298 |
| `AddDataOutput` | `NodeScriptNode` | `NodeScriptPin AddDataOutput(string name, NodeScriptDataType type)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 302 |
| `AddExecInput` | `NodeScriptNode` | `NodeScriptPin AddExecInput()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 290 |
| `AddExecOutput` | `NodeScriptNode` | `NodeScriptPin AddExecOutput(string name = "Then")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 294 |
| `AddInput` | `NodeScriptNode` | `NodeScriptPin AddInput(string name, NodeScriptDataType dt, object? defaultValue = null)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 337 |
| `AddNode` | `NodeScriptGraph` | `void AddNode(NodeScriptNode node)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 782 |
| `AddOutput` | `NodeScriptNode` | `NodeScriptPin AddOutput(string name, NodeScriptDataType dt, object? defaultValue = null)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 344 |
| `AddPin` | `NodeScriptNode` | `NodeScriptPin AddPin(string name, PinDirection dir, NodeScriptDataType type, object? defaultValue = null)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 305 |
| `AddScript` | `ScriptRegistry` | `ScriptComponent? AddScript(int entityId, string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 263 |
| `AddScript` | `ScriptRegistry` | `ScriptComponent? AddScript(int entityId, Type type)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 302 |
| `AddScript` | `ScriptRegistry` | `ScriptComponent? AddScript(int entityId, ScriptComponent instance)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 334 |
| `AddVariable` | `NodeScriptAsset` | `void AddVariable(string name, NodeScriptDataType type, object? defaultValue = null)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1806 |
| `AddVariable` | `NodeScriptGraph` | `void AddVariable(NodeScriptVariable variable)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 816 |
| `AdditionalReferences` | `HotReloadOptions` | `List<string> AdditionalReferences` | `YamaEngine/Scripting/ScriptHotReload.cs` | 155 |
| `AffectedTypes` | `ScriptReloadedEventArgs` | `IReadOnlyList<Type> AffectedTypes` | `YamaEngine/Scripting/ScriptHotReload.cs` | 51 |
| `All` | `NodeScriptAssetDatabase` | `static IReadOnlyCollection<NodeScriptAsset> All` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2054 |
| `AllowUnsafe` | `ScriptCompiler` | `bool AllowUnsafe` | `YamaEngine/Scripting/ScriptRuntime.cs` | 58 |
| `AllowUnsafe` | `ScriptEngine` | `bool AllowUnsafe` | `YamaEngine/Scripting/ScriptEngine.cs` | 292 |
| `ApplyInheritance` | `NodeScriptAsset` | `void ApplyInheritance(NodeScriptAsset? parent)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1813 |
| `AreCompatible` | `NodeScriptTypeUtils` | `static bool AreCompatible(NodeScriptDataType from, NodeScriptDataType to)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 97 |
| `AreCompatible` | `NodeScriptTypeUtils` | `static bool AreCompatible(NodeScriptDataType a, NodeScriptDataType b)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 153 |
| `Assembly` | `CompileResult` | `LoadedAssemblyInfo? Assembly` | `YamaEngine/Scripting/ScriptEngine.cs` | 197 |
| `Assembly` | `LoadedAssemblyInfo` | `Assembly Assembly` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 23 |
| `AssemblyBytes` | `CompilationResult` | `byte[]? AssemblyBytes` | `YamaEngine/Scripting/ScriptHotReload.cs` | 167 |
| `AssemblyName` | `AssemblyStateSnapshot` | `string AssemblyName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 115 |
| `AssemblyName` | `CompilationResult` | `string AssemblyName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 166 |
| `AssemblyName` | `CompileResult` | `string AssemblyName` | `YamaEngine/Scripting/ScriptEngine.cs` | 209 |
| `AssemblyName` | `ScriptFileChangedEventArgs` | `string? AssemblyName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 89 |
| `AssemblyName` | `ScriptHotReload` | `string? AssemblyName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 871 |
| `AssemblyName` | `ScriptReloadFailedEventArgs` | `string AssemblyName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 67 |
| `AssemblyName` | `ScriptReloadedEventArgs` | `string AssemblyName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 42 |
| `AssemblyName` | `ScriptSource` | `string AssemblyName` | `YamaEngine/Scripting/ScriptEngine.cs` | 116 |
| `Asset` | `NodeScriptActorComponent` | `NodeScriptAsset? Asset` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1918 |
| `Asset` | `NodeScriptCompiler` | `NodeScriptAsset Asset` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2391 |
| `Asset` | `NodeScriptInstance` | `NodeScriptAsset Asset` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1834 |
| `Audio` | `ScriptRuntimeManager` | `AdvancedAudioEngine? Audio` | `YamaEngine/Scripting/ScriptRuntime.cs` | 643 |
| `AutoRollbackOnFailure` | `HotReloadOptions` | `bool AutoRollbackOnFailure` | `YamaEngine/Scripting/ScriptHotReload.cs` | 143 |
| `AutoStart` | `NodeScriptComponent` | `bool AutoStart` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1891 |
| `Awake` | `ScriptComponent` | `virtual void Awake()` | `YamaEngine/Scripting/ScriptComponent.cs` | 479 |
| `AxisName` | `OnAxisInputNode` | `string AxisName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 597 |
| `BinaryMathNode` | `BinaryMathNode` | `BinaryMathNode(string title)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 556 |
| `BindEngineAPIs` | `ScriptEngine` | `void BindEngineAPIs(object hostEngine)` | `YamaEngine/Scripting/ScriptEngine.cs` | 358 |
| `BindEntity` | `ScriptInstance` | `void BindEntity(int entityId, EntityComponentSystem? ecs)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 481 |
| `BindWorld` | `NodeScriptExecutor` | `void BindWorld(GameplayWorld? world)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1502 |
| `BranchNode` | `BranchNode` | `BranchNode() : base("Branch")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 654 |
| `CachedValue` | `NodeScriptPin` | `object? CachedValue` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 194 |
| `CallFunctionNode` | `CallFunctionNode` | `CallFunctionNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 540 |
| `CallFunctionNode` | `CallFunctionNode` | `CallFunctionNode() : base("Call Function")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1177 |
| `CallMethodNode` | `CallMethodNode` | `CallMethodNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 547 |
| `CallStack` | `NodeScriptExecutionContext` | `Stack<Guid> CallStack` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1450 |
| `CaptureState` | `ScriptRegistry` | `ScriptStateSnapshot CaptureState()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 683 |
| `CaptureStateSnapshot` | `ScriptRegistry` | `ScriptStateSnapshot CaptureStateSnapshot()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 92 |
| `CapturedAt` | `AssemblyStateSnapshot` | `DateTime CapturedAt` | `YamaEngine/Scripting/ScriptHotReload.cs` | 117 |
| `CaseValues` | `SwitchOnIntNode` | `List<int> CaseValues` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 910 |
| `CaseValues` | `SwitchOnStringNode` | `List<string> CaseValues` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 952 |
| `Category` | `NodeScriptNode` | `NodeCategory Category = NodeCategory.Function` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 328 |
| `Category` | `NodeScriptVariable` | `string Category = string.Empty` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 244 |
| `ChangeType` | `ScriptFileChangedEventArgs` | `WatcherChangeTypes ChangeType` | `YamaEngine/Scripting/ScriptHotReload.cs` | 86 |
| `ChangeType` | `ScriptHotReload` | `WatcherChangeTypes ChangeType` | `YamaEngine/Scripting/ScriptHotReload.cs` | 870 |
| `CheckInterval` | `ScriptTemplates` | `float CheckInterval = 0.1f` | `YamaEngine/Scripting/ScriptTemplates.cs` | 179 |
| `Clear` | `NodeScriptAssetDatabase` | `static void Clear()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2047 |
| `Clear` | `NodeScriptRegistry` | `void Clear()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1366 |
| `Clear` | `ScriptEventBus` | `void Clear()` | `YamaEngine/Scripting/ScriptEventBus.cs` | 60 |
| `ClearPureCaches` | `NodeScriptExecutionContext` | `void ClearPureCaches()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 306 |
| `ClearReferenceCache` | `ScriptCompiler` | `void ClearReferenceCache()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 322 |
| `ClearTypes` | `ScriptRegistry` | `void ClearTypes()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 221 |
| `Clone` | `CallFunctionNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 542 |
| `Clone` | `CallMethodNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 549 |
| `Clone` | `DelayNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 645 |
| `Clone` | `DoOnceNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 507 |
| `Clone` | `FlipFlopNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 515 |
| `Clone` | `ForEachNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 491 |
| `Clone` | `ForNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 484 |
| `Clone` | `GetAttributeNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 446 |
| `Clone` | `GetGlobalVariableNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 432 |
| `Clone` | `GetVariableNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 418 |
| `Clone` | `IfNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 470 |
| `Clone` | `NodeScriptNode` | `abstract NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 389 |
| `Clone` | `NodeScriptPin` | `NodeScriptPin Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 218 |
| `Clone` | `NodeScriptVariable` | `NodeScriptVariable Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 266 |
| `Clone` | `SequenceNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 463 |
| `Clone` | `SetAttributeNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 453 |
| `Clone` | `SetGlobalVariableNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 439 |
| `Clone` | `SetTimerNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 708 |
| `Clone` | `SetVariableNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 425 |
| `Clone` | `SwitchNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 499 |
| `Clone` | `TimelineNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 688 |
| `Clone` | `WhileNode` | `override NodeScriptNode Clone()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 477 |
| `CloneInto` | `NodeScriptNode` | `void CloneInto(NodeScriptNode target)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 390 |
| `CollectGarbage` | `ScriptAssemblyLoader` | `void CollectGarbage()` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 316 |
| `Column` | `ScriptDiagnostic` | `int Column` | `YamaEngine/Scripting/ScriptEngine.cs` | 43 |
| `CompilationTime` | `CompilationResult` | `TimeSpan CompilationTime` | `YamaEngine/Scripting/ScriptHotReload.cs` | 170 |
| `Compile` | `NodeScriptBytecodeCompiler` | `NodeScriptBytecode Compile(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 966 |
| `Compile` | `NodeScriptCompiler` | `CompiledNodeScript Compile(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1145 |
| `Compile` | `ScriptCompiler` | `Assembly? Compile(ScriptSource source)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 80 |
| `Compile` | `ScriptEngine` | `CompileResult Compile(ScriptSource source)` | `YamaEngine/Scripting/ScriptEngine.cs` | 369 |
| `CompileAndRegister` | `ScriptRuntimeManager` | `ScriptInstance? CompileAndRegister(ScriptSource source, string typeName, int entityId)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 737 |
| `CompileDirectory` | `ScriptEngine` | `CompileResult CompileDirectory(string directory,` | `YamaEngine/Scripting/ScriptEngine.cs` | 538 |
| `CompileFiles` | `ScriptEngine` | `CompileResult CompileFiles(IEnumerable<string> filePaths,` | `YamaEngine/Scripting/ScriptEngine.cs` | 529 |
| `CompileSource` | `ScriptCompiler` | `Assembly? CompileSource(string sourceCode, string assemblyName = "YamaScript", string filePath = "Script.cs")` | `YamaEngine/Scripting/ScriptRuntime.cs` | 249 |
| `CompileSource` | `ScriptEngine` | `CompileResult CompileSource(string source, string assemblyName = "YamaScripts",` | `YamaEngine/Scripting/ScriptEngine.cs` | 520 |
| `CompileTime` | `CompileResult` | `TimeSpan CompileTime` | `YamaEngine/Scripting/ScriptEngine.cs` | 212 |
| `CompileVersion` | `ScriptEngine` | `int CompileVersion` | `YamaEngine/Scripting/ScriptEngine.cs` | 320 |
| `CompileWithRoslyn` | `NodeScriptCompiler` | `static CompileResult? CompileWithRoslyn(NodeScriptAsset asset, ScriptEngine engine,` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2365 |
| `CompileWithScriptEngine` | `NodeScriptCompiler` | `CompileResult? CompileWithScriptEngine(NodeScriptGraph graph, ScriptEngine engine)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1261 |
| `Compiler` | `ScriptRuntimeManager` | `ScriptCompiler Compiler` | `YamaEngine/Scripting/ScriptRuntime.cs` | 646 |
| `ComponentTypeName` | `GetEntityPropertyNode` | `string ComponentTypeName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1248 |
| `ComponentTypeName` | `SetEntityPropertyNode` | `string ComponentTypeName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1273 |
| `Connect` | `NodeScriptGraph` | `NodeScriptEdge? Connect(Guid fromPinId, Guid toPinId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 798 |
| `Contains` | `NodeScriptRegistry` | `bool Contains(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1363 |
| `Content` | `ScriptFile` | `string Content` | `YamaEngine/Scripting/ScriptEngine.cs` | 84 |
| `Context` | `ScriptAssemblyLoader` | `ScriptLoadContext Context` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 430 |
| `Convert` | `NodeScriptTypeUtils` | `static object? Convert(object? value, NodeScriptDataType target)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 122 |
| `Convert` | `NodeScriptTypeUtils` | `static object? Convert(object? value, Type targetType)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 146 |
| `CoroutineCount` | `ScriptComponent` | `int CoroutineCount` | `YamaEngine/Scripting/ScriptComponent.cs` | 552 |
| `CoroutineYield` | `Coroutine` | `CoroutineYield(Coroutine coroutine)` | `YamaEngine/Scripting/ScriptComponent.cs` | 243 |
| `Count` | `NodeScriptRegistry` | `int Count` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1358 |
| `Count` | `ScriptStateSnapshot` | `int Count` | `YamaEngine/Scripting/ScriptRegistry.cs` | 44 |
| `Create` | `NodeScriptNodeCatalog` | `static NodeScriptNode? Create(string key)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 761 |
| `Create` | `NodeScriptNodeFactory` | `static NodeScriptNode? Create(string factoryName)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2078 |
| `CreateInstanceVariables` | `NodeScriptExecutionSystem` | `static Dictionary<string, object?> CreateInstanceVariables(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1348 |
| `CurrentAssembly` | `ScriptEngine` | `LoadedAssemblyInfo? CurrentAssembly` | `YamaEngine/Scripting/ScriptEngine.cs` | 311 |
| `CurrentInputPin` | `NodeScriptExecutionContext` | `NodeScriptPin? CurrentInputPin` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1456 |
| `CurrentTime` | `TimelineNode` | `float CurrentTime` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 651 |
| `CustomName` | `OnCustomEventNode` | `string CustomName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 563 |
| `DataType` | `NodeScriptPin` | `NodeScriptDataType DataType` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 188 |
| `DataType` | `NodeScriptPin` | `NodeScriptDataType DataType` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 212 |
| `DataType` | `NodeScriptVariable` | `NodeScriptDataType DataType = NodeScriptDataType.Float` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 240 |
| `DebounceMs` | `HotReloadOptions` | `int DebounceMs` | `YamaEngine/Scripting/ScriptHotReload.cs` | 134 |
| `DefaultValue` | `NodeScriptPin` | `object? DefaultValue` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 191 |
| `DefaultValue` | `NodeScriptPin` | `object? DefaultValue` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 214 |
| `DefaultValueText` | `NodeScriptVariable` | `string? DefaultValueText` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 241 |
| `DefaultVariableValues` | `NodeScriptAsset` | `Dictionary<string, object?> DefaultVariableValues` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1803 |
| `DelayNode` | `DelayNode` | `DelayNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 642 |
| `DelayNode` | `DelayNode` | `DelayNode() : base("Delay")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 855 |
| `DeltaTime` | `NodeScriptExecutionContext` | `float DeltaTime` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 292 |
| `DeltaTime` | `NodeScriptExecutionContext` | `float DeltaTime` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1444 |
| `Depth` | `NodeScriptExecutionContext` | `int Depth` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1453 |
| `Description` | `EventNode` | `virtual string Description` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 492 |
| `Description` | `NodeScriptAsset` | `string Description` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1791 |
| `Description` | `NodeScriptFunction` | `string? Description` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 277 |
| `Description` | `NodeScriptGraph` | `string? Description` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 773 |
| `Description` | `NodeScriptVariable` | `string? Description` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 245 |
| `Destroy` | `ScriptComponent` | `void Destroy()` | `YamaEngine/Scripting/ScriptComponent.cs` | 573 |
| `Destroy` | `ScriptRegistry` | `void Destroy(ScriptComponent instance)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 525 |
| `DestroyAllInstances` | `ScriptRegistry` | `void DestroyAllInstances()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 664 |
| `DestroyEntityNode` | `DestroyEntityNode` | `DestroyEntityNode() : base("Destroy Entity")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1326 |
| `Diagnostics` | `CompilationResult` | `List<ScriptDiagnostic> Diagnostics` | `YamaEngine/Scripting/ScriptHotReload.cs` | 169 |
| `Diagnostics` | `CompileResult` | `IReadOnlyList<ScriptDiagnostic> Diagnostics` | `YamaEngine/Scripting/ScriptEngine.cs` | 200 |
| `Diagnostics` | `ScriptReloadFailedEventArgs` | `IReadOnlyList<ScriptDiagnostic> Diagnostics` | `YamaEngine/Scripting/ScriptHotReload.cs` | 70 |
| `Direction` | `NodeScriptPin` | `PinDirection Direction` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 185 |
| `Direction` | `NodeScriptPin` | `PinDirection Direction` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 211 |
| `DisableHotReload` | `ScriptRuntimeManager` | `void DisableHotReload()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 875 |
| `Disconnect` | `NodeScriptGraph` | `bool Disconnect(Guid edgeId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 812 |
| `Dispose` | `ScriptAssemblyLoader` | `void Dispose()` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 419 |
| `Dispose` | `ScriptEngine` | `void Dispose()` | `YamaEngine/Scripting/ScriptEngine.cs` | 899 |
| `Dispose` | `ScriptEventBus` | `void Dispose()` | `YamaEngine/Scripting/ScriptEventBus.cs` | 82 |
| `Dispose` | `ScriptHotReload` | `void Dispose()` | `YamaEngine/Scripting/ScriptHotReload.cs` | 848 |
| `Dispose` | `ScriptInstance` | `void Dispose()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 615 |
| `Dispose` | `ScriptRegistry` | `void Dispose()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 853 |
| `Dispose` | `ScriptRuntimeManager` | `void Dispose()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1004 |
| `DoOnceNode` | `DoOnceNode` | `DoOnceNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 505 |
| `DoOnceNode` | `DoOnceNode` | `DoOnceNode() : base("Do Once")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 880 |
| `Duration` | `TimelineNode` | `float Duration = 5f` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 652 |
| `ECS` | `NodeScriptExecutionContext` | `EntityComponentSystem ECS` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1423 |
| `ECS` | `ScriptComponent` | `EntityComponentSystem ECS` | `YamaEngine/Scripting/ScriptComponent.cs` | 265 |
| `ECS` | `ScriptRuntimeManager` | `EntityComponentSystem ECS` | `YamaEngine/Scripting/ScriptRuntime.cs` | 634 |
| `Ecs` | `NodeScriptExecutionContext` | `EntityComponentSystem Ecs = null!` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 290 |
| `EditorOffset` | `NodeScriptPin` | `Vector2 EditorOffset` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 197 |
| `EditorPosition` | `NodeScriptNode` | `Vector2 EditorPosition` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 274 |
| `ElapsedMs` | `ScriptReloadedEventArgs` | `long ElapsedMs` | `YamaEngine/Scripting/ScriptHotReload.cs` | 60 |
| `Emit` | `NodeScriptBytecode` | `void Emit(NodeScriptInstruction inst)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 954 |
| `EmitContext` | `NodeScriptCompiler` | `EmitContext(NodeScriptAsset asset)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2396 |
| `EmitDebugInfo` | `ScriptCompiler` | `bool EmitDebugInfo` | `YamaEngine/Scripting/ScriptRuntime.cs` | 52 |
| `EmitDebugInfo` | `ScriptEngine` | `bool EmitDebugInfo` | `YamaEngine/Scripting/ScriptEngine.cs` | 275 |
| `EnableConstantFolding` | `NodeScriptCompiler` | `bool EnableConstantFolding = true` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1140 |
| `EnableDeadCodeElimination` | `NodeScriptCompiler` | `bool EnableDeadCodeElimination = true` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1141 |
| `EnableHotReload` | `ScriptRuntimeManager` | `void EnableHotReload(string watchPath, string filePattern = "*.cs")` | `YamaEngine/Scripting/ScriptRuntime.cs` | 849 |
| `EnableIncrementalCompilation` | `HotReloadOptions` | `bool EnableIncrementalCompilation` | `YamaEngine/Scripting/ScriptHotReload.cs` | 140 |
| `Enabled` | `ScriptComponent` | `bool Enabled` | `YamaEngine/Scripting/ScriptComponent.cs` | 297 |
| `Enabled` | `ScriptInstance` | `bool Enabled` | `YamaEngine/Scripting/ScriptRuntime.cs` | 359 |
| `Enabled` | `ScriptInstanceSnapshot` | `bool Enabled` | `YamaEngine/Scripting/ScriptRegistry.cs` | 28 |
| `Engine` | `NodeScriptExecutionContext` | `EngineSystems Engine` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1426 |
| `Engine` | `ScriptComponent` | `EngineSystems Engine` | `YamaEngine/Scripting/ScriptComponent.cs` | 268 |
| `EngineAssemblyReferences` | `HotReloadOptions` | `List<string> EngineAssemblyReferences` | `YamaEngine/Scripting/ScriptHotReload.cs` | 152 |
| `EntityExists` | `ScriptComponent` | `bool EntityExists` | `YamaEngine/Scripting/ScriptComponent.cs` | 471 |
| `EntityId` | `NodeScriptExecutionContext` | `int EntityId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1438 |
| `EntityId` | `NodeScriptExecutor` | `int EntityId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1759 |
| `EntityId` | `NodeScriptExecutor` | `int EntityId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1766 |
| `EntityId` | `ScriptComponent` | `int EntityId` | `YamaEngine/Scripting/ScriptComponent.cs` | 262 |
| `EntityId` | `ScriptInstance` | `int EntityId` | `YamaEngine/Scripting/ScriptRuntime.cs` | 347 |
| `EntityId` | `ScriptInstanceSnapshot` | `int EntityId` | `YamaEngine/Scripting/ScriptRegistry.cs` | 22 |
| `EntityId` | `ScriptInstanceState` | `Guid EntityId` | `YamaEngine/Scripting/ScriptHotReload.cs` | 103 |
| `EntityId` | `ScriptTemplates` | `int EntityId` | `YamaEngine/Scripting/ScriptTemplates.cs` | 184 |
| `EntityName` | `ScriptComponent` | `string EntityName` | `YamaEngine/Scripting/ScriptComponent.cs` | 468 |
| `EntityWithScriptsCount` | `ScriptRegistry` | `int EntityWithScriptsCount` | `YamaEngine/Scripting/ScriptRegistry.cs` | 89 |
| `EntryPointNodeIds` | `NodeScriptGraph` | `List<Guid> EntryPointNodeIds` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 384 |
| `ErrorCount` | `CompileResult` | `int ErrorCount` | `YamaEngine/Scripting/ScriptEngine.cs` | 203 |
| `EvaluateDataPin` | `NodeScriptExecutor` | `object? EvaluateDataPin(NodeScriptPin inputPin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1623 |
| `EvaluateInput` | `NodeScriptNode` | `object? EvaluateInput(string pinName, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 347 |
| `EvaluateOutput` | `EventNode` | `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 502 |
| `EvaluateOutput` | `GetActorNode` | `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1357 |
| `EvaluateOutput` | `GetEntityPropertyNode` | `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1260 |
| `EvaluateOutput` | `GetVariableNode` | `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1009 |
| `EvaluateOutput` | `NodeScriptNode` | `virtual object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 343 |
| `EvaluateOutput` | `OpKind` | `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1071 |
| `EvaluateOutputs` | `BinaryMathNode` | `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 558 |
| `EvaluateOutputs` | `GetAttributeNode` | `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 445 |
| `EvaluateOutputs` | `GetGlobalVariableNode` | `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 431 |
| `EvaluateOutputs` | `GetVariableNode` | `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 408 |
| `EvaluateOutputs` | `NodeScriptNode` | `virtual void EvaluateOutputs(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 359 |
| `EvaluateOutputs` | `UnaryMathNode` | `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 573 |
| `EventArguments` | `NodeScriptExecutionContext` | `Dictionary<string, object?> EventArguments` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1447 |
| `EventName` | `EventNode` | `abstract string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 489 |
| `EventName` | `EventNodeBase` | `string EventName` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 524 |
| `EventName` | `OnAxisInputNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 595 |
| `EventName` | `OnBeginPlayNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 515 |
| `EventName` | `OnCollisionNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 539 |
| `EventName` | `OnCustomEventNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 561 |
| `EventName` | `OnDeathNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 620 |
| `EventName` | `OnEndPlayNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 522 |
| `EventName` | `OnInteractNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 637 |
| `EventName` | `OnKeyPressedNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 572 |
| `EventName` | `OnKeyReleasedNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 584 |
| `EventName` | `OnOverlapNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 551 |
| `EventName` | `OnSpawnNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 630 |
| `EventName` | `OnTakeDamageNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 609 |
| `EventName` | `OnTickNode` | `override string EventName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 529 |
| `EventNode` | `EventNode` | `EventNode(string title) : base(title)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 494 |
| `EventNodeBase` | `EventNodeBase` | `EventNodeBase()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 523 |
| `EventNodes` | `NodeScriptGraph` | `IEnumerable<EventNode> EventNodes` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 464 |
| `Exception` | `CompilationResult` | `Exception? Exception` | `YamaEngine/Scripting/ScriptHotReload.cs` | 172 |
| `Exception` | `ScriptReloadFailedEventArgs` | `Exception? Exception` | `YamaEngine/Scripting/ScriptHotReload.cs` | 73 |
| `ExcludePatterns` | `HotReloadOptions` | `string[] ExcludePatterns` | `YamaEngine/Scripting/ScriptHotReload.cs` | 149 |
| `ExecOutIndex` | `NodeScriptNode` | `int ExecOutIndex(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 382 |
| `Execute` | `BranchNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 662 |
| `Execute` | `CallFunctionNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 541 |
| `Execute` | `CallFunctionNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1187 |
| `Execute` | `CallMethodNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 548 |
| `Execute` | `DelayNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 643 |
| `Execute` | `DelayNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 863 |
| `Execute` | `DestroyEntityNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1334 |
| `Execute` | `DoOnceNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 506 |
| `Execute` | `DoOnceNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 889 |
| `Execute` | `EventNodeBase` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 525 |
| `Execute` | `FlipFlopNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 514 |
| `Execute` | `ForEachLoopNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 787 |
| `Execute` | `ForEachNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 490 |
| `Execute` | `ForLoopNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 748 |
| `Execute` | `ForNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 483 |
| `Execute` | `GateNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 831 |
| `Execute` | `IfNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 469 |
| `Execute` | `NodeScriptNode` | `virtual NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 336 |
| `Execute` | `NodeScriptNode` | `virtual List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 356 |
| `Execute` | `SequenceNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 462 |
| `Execute` | `SequenceNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 689 |
| `Execute` | `SetActorPropertyNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1386 |
| `Execute` | `SetAttributeNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 452 |
| `Execute` | `SetEntityPropertyNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1285 |
| `Execute` | `SetGlobalVariableNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 438 |
| `Execute` | `SetTimerNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 695 |
| `Execute` | `SetVariableNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 424 |
| `Execute` | `SetVariableNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1036 |
| `Execute` | `SpawnEntityNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1310 |
| `Execute` | `SwitchNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 498 |
| `Execute` | `SwitchOnIntNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 928 |
| `Execute` | `SwitchOnStringNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 968 |
| `Execute` | `TimelineNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 657 |
| `Execute` | `WhileLoopNode` | `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 715 |
| `Execute` | `WhileNode` | `override List<int> Execute(NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 476 |
| `ExecuteChain` | `NodeScriptExecutor` | `void ExecuteChain(NodeScriptPin? startOutputExecPin, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1571 |
| `Executor` | `NodeScriptExecutionContext` | `NodeScriptExecutor Executor` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1432 |
| `Executor` | `NodeScriptSystem` | `NodeScriptExecutor Executor` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1972 |
| `ExitSound` | `ScriptTemplates` | `string ExitSound = ""TriggerExit""` | `YamaEngine/Scripting/ScriptTemplates.cs` | 176 |
| `FactoryName` | `NodeScriptNode` | `virtual string FactoryName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 280 |
| `FailedInstanceCount` | `ScriptReloadedEventArgs` | `int FailedInstanceCount` | `YamaEngine/Scripting/ScriptHotReload.cs` | 57 |
| `FieldValues` | `ScriptInstanceSnapshot` | `Dictionary<string, object?> FieldValues` | `YamaEngine/Scripting/ScriptRegistry.cs` | 31 |
| `File` | `ScriptDiagnostic` | `string? File` | `YamaEngine/Scripting/ScriptEngine.cs` | 46 |
| `FilePath` | `ScriptDiagnostic` | `string? FilePath` | `YamaEngine/Scripting/ScriptEngine.cs` | 41 |
| `Files` | `ScriptSource` | `IReadOnlyList<ScriptFile> Files` | `YamaEngine/Scripting/ScriptEngine.cs` | 119 |
| `Find` | `NodeScriptRegistry` | `NodeScriptGraph? Find(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1362 |
| `FindEdgeTo` | `NodeScriptGraph` | `NodeScriptEdge? FindEdgeTo(Guid inputPinId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 795 |
| `FindEdgesFrom` | `NodeScriptGraph` | `List<NodeScriptEdge> FindEdgesFrom(Guid outputPinId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 796 |
| `FindEvent` | `NodeScriptGraph` | `EventNode? FindEvent(string eventName)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 467 |
| `FindInput` | `NodeScriptNode` | `NodeScriptPin? FindInput(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 351 |
| `FindMethod` | `NodeScriptRuntime` | `static MethodInfo? FindMethod(Type type, string methodName, Type[] argTypes)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2161 |
| `FindNode` | `NodeScriptGraph` | `NodeScriptNode? FindNode(Guid id)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 397 |
| `FindNode` | `NodeScriptGraph` | `NodeScriptNode? FindNode(Guid nodeId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 793 |
| `FindNodeByPin` | `NodeScriptGraph` | `NodeScriptNode? FindNodeByPin(Guid pinId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 400 |
| `FindNodeByPin` | `NodeScriptGraph` | `NodeScriptNode? FindNodeByPin(Guid pinId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 794 |
| `FindOutput` | `NodeScriptNode` | `NodeScriptPin? FindOutput(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 352 |
| `FindPin` | `NodeScriptGraph` | `NodeScriptPin? FindPin(Guid pinId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 404 |
| `FindPin` | `NodeScriptNode` | `NodeScriptPin? FindPin(Guid pinId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 353 |
| `FindScriptType` | `ScriptAssemblyLoader` | `Type? FindScriptType(string fullName)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 362 |
| `FindScriptType` | `ScriptEngine` | `Type? FindScriptType(string typeName)` | `YamaEngine/Scripting/ScriptEngine.cs` | 642 |
| `FindType` | `NodeScriptRuntime` | `static Type? FindType(string fullName)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2136 |
| `FindVariable` | `NodeScriptGraph` | `NodeScriptVariable? FindVariable(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 817 |
| `FixedUpdate` | `ScriptComponent` | `virtual void FixedUpdate(float fixedDeltaTime)` | `YamaEngine/Scripting/ScriptComponent.cs` | 497 |
| `FixedUpdate` | `ScriptEngine` | `void FixedUpdate(float fixedDeltaTime)` | `YamaEngine/Scripting/ScriptEngine.cs` | 613 |
| `FixedUpdate` | `ScriptRegistry` | `void FixedUpdate(float fixedDeltaTime)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 587 |
| `FlipFlopNode` | `FlipFlopNode` | `FlipFlopNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 513 |
| `FollowExec` | `NodeScriptInterpreter` | `void FollowExec(NodeScriptExecutionContext ctx, NodeScriptNode node)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 875 |
| `FollowTargetSource` | `ScriptTemplates` | `const string FollowTargetSource =` | `YamaEngine/Scripting/ScriptTemplates.cs` | 271 |
| `ForEachLoopNode` | `ForEachLoopNode` | `ForEachLoopNode() : base("For Each Loop")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 776 |
| `ForEachNode` | `ForEachNode` | `ForEachNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 489 |
| `ForLoopNode` | `ForLoopNode` | `ForLoopNode() : base("For Loop")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 737 |
| `ForNode` | `ForNode` | `ForNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 482 |
| `FormatValue` | `NodeScriptTypeUtils` | `static string FormatValue(object? value)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 169 |
| `Forward` | `ScriptComponent` | `Vector3 Forward` | `YamaEngine/Scripting/ScriptComponent.cs` | 361 |
| `FromDirectory` | `ScriptSource` | `static ScriptSource FromDirectory(string directory,` | `YamaEngine/Scripting/ScriptEngine.cs` | 147 |
| `FromFile` | `ScriptFile` | `static ScriptFile FromFile(string filePath)` | `YamaEngine/Scripting/ScriptEngine.cs` | 95 |
| `FromFiles` | `ScriptSource` | `static ScriptSource FromFiles(IEnumerable<string> filePaths,` | `YamaEngine/Scripting/ScriptEngine.cs` | 168 |
| `FromPinId` | `NodeScriptEdge` | `Guid FromPinId` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 225 |
| `FromString` | `ScriptSource` | `static ScriptSource FromString(string source, string assemblyName = "YamaScripts",` | `YamaEngine/Scripting/ScriptEngine.cs` | 136 |
| `FullName` | `ScriptInstance` | `string FullName` | `YamaEngine/Scripting/ScriptRuntime.cs` | 350 |
| `FullPath` | `ScriptHotReload` | `string FullPath` | `YamaEngine/Scripting/ScriptHotReload.cs` | 868 |
| `GameName` | `GameStartedEvent` | `readonly string GameName` | `YamaEngine/Scripting/ScriptEventBus.cs` | 98 |
| `GamePauseEvent` | `GamePauseEvent` | `GamePauseEvent(bool paused)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 111 |
| `GameStartedEvent` | `GameStartedEvent` | `GameStartedEvent(string gameName, double startTimestamp)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 100 |
| `GateNode` | `GateNode` | `GateNode() : base("Gate")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 820 |
| `GenerateBytecode` | `NodeScriptCompiler` | `bool GenerateBytecode = true` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1143 |
| `GenerateCSharp` | `NodeScriptCompiler` | `bool GenerateCSharp = false` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1142 |
| `GenerateCSharp` | `NodeScriptCompiler` | `static string GenerateCSharp(NodeScriptAsset asset, string className, string ns = "YamaCompiledNodeScripts")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2274 |
| `GenerateRoslynCSharp` | `NodeScriptCompiler` | `string GenerateRoslynCSharp(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1199 |
| `Get` | `NodeScriptAssetDatabase` | `static NodeScriptAsset? Get(string idOrName)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2026 |
| `Get` | `NodeScriptAssetDatabase` | `static NodeScriptAsset? Get(Guid id)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2035 |
| `GetActorNode` | `GetActorNode` | `GetActorNode() : base("Get Actor")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1350 |
| `GetAll` | `NodeScriptRegistry` | `IEnumerable<NodeScriptGraph> GetAll()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1365 |
| `GetAllInstances` | `ScriptRegistry` | `IReadOnlyList<ScriptComponent> GetAllInstances()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 456 |
| `GetAllKeys` | `NodeScriptNodeCatalog` | `static IEnumerable<string> GetAllKeys()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 762 |
| `GetAllNames` | `NodeScriptRegistry` | `IEnumerable<string> GetAllNames()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1364 |
| `GetAllScriptTypes` | `ScriptAssemblyLoader` | `IReadOnlyList<Type> GetAllScriptTypes()` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 348 |
| `GetAllTemplates` | `ScriptTemplates` | `static IReadOnlyDictionary<string, string> GetAllTemplates()` | `YamaEngine/Scripting/ScriptTemplates.cs` | 62 |
| `GetAttributeNode` | `GetAttributeNode` | `GetAttributeNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 444 |
| `GetClrType` | `NodeScriptTypeUtils` | `static Type GetClrType(NodeScriptDataType type)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 79 |
| `GetClrType` | `NodeScriptTypeUtils` | `static Type GetClrType(NodeScriptDataType type)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 104 |
| `GetDefault` | `NodeScriptTypeUtils` | `static object? GetDefault(NodeScriptDataType type)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 61 |
| `GetDefault` | `NodeScriptTypeUtils` | `static object? GetDefault(NodeScriptDataType type)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 89 |
| `GetDefaultValue` | `NodeScriptVariable` | `object? GetDefaultValue()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 248 |
| `GetEntitiesWithScripts` | `ScriptRegistry` | `IReadOnlyList<int> GetEntitiesWithScripts()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 450 |
| `GetEntityProperty` | `NodeScriptRuntime` | `static object? GetEntityProperty(EntityComponentSystem ecs, int entityId, string componentTypeName, string propertyName)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2184 |
| `GetEntityPropertyNode` | `GetEntityPropertyNode` | `GetEntityPropertyNode() : base("Get Entity Property")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1253 |
| `GetErrors` | `CompileResult` | `IEnumerable<ScriptDiagnostic> GetErrors()` | `YamaEngine/Scripting/ScriptEngine.cs` | 220 |
| `GetEventEntries` | `NodeScriptGraph` | `List<EventNodeBase> GetEventEntries()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 813 |
| `GetEventEntries` | `NodeScriptGraph` | `List<EventNodeBase> GetEventEntries(string eventName)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 814 |
| `GetFieldValues` | `ScriptInstance` | `Dictionary<string, object?> GetFieldValues()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 548 |
| `GetForward` | `Transform` | `static Vector3 GetForward(int entity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1196 |
| `GetGlobalVariableNode` | `GetGlobalVariableNode` | `GetGlobalVariableNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 430 |
| `GetGravity` | `Physics` | `static Vector3 GetGravity()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1283 |
| `GetInputExecPin` | `NodeScriptNode` | `NodeScriptPin? GetInputExecPin()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 315 |
| `GetInputPin` | `NodeScriptNode` | `NodeScriptPin? GetInputPin(string name)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 325 |
| `GetInstance` | `NodeScriptExecutor` | `NodeScriptInstance? GetInstance(int entityId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1524 |
| `GetInstances` | `ScriptRuntimeManager` | `IReadOnlyList<ScriptInstance> GetInstances()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 785 |
| `GetKey` | `NodeScriptNodeCatalog` | `static string GetKey(NodeScriptNode node)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 763 |
| `GetLinkedSourcePin` | `NodeScriptGraph` | `NodeScriptPin? GetLinkedSourcePin(NodeScriptPin targetInputPin)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 457 |
| `GetLinkedTargetPin` | `NodeScriptGraph` | `NodeScriptPin? GetLinkedTargetPin(NodeScriptPin sourceOutputPin)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 450 |
| `GetOutputExecPin` | `NodeScriptNode` | `NodeScriptPin? GetOutputExecPin(string name)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 318 |
| `GetOutputPin` | `NodeScriptNode` | `NodeScriptPin? GetOutputPin(string name)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 328 |
| `GetPosition` | `Transform` | `static Vector3 GetPosition(int entity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1139 |
| `GetRegisteredType` | `ScriptRegistry` | `Type? GetRegisteredType(string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 234 |
| `GetRegisteredTypeNames` | `ScriptRegistry` | `IReadOnlyList<string> GetRegisteredTypeNames()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 247 |
| `GetRegisteredTypes` | `ScriptRegistry` | `IReadOnlyList<Type> GetRegisteredTypes()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 241 |
| `GetRight` | `Transform` | `static Vector3 GetRight(int entity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1203 |
| `GetRotation` | `Transform` | `static Quaternion GetRotation(int entity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1155 |
| `GetScale` | `Transform` | `static Vector3 GetScale(int entity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1171 |
| `GetScript` | `ScriptComponent` | `ScriptComponent? GetScript(string typeName)` | `YamaEngine/Scripting/ScriptComponent.cs` | 448 |
| `GetScript` | `ScriptRegistry` | `ScriptComponent? GetScript(int entityId, string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 417 |
| `GetScriptTypeNames` | `ScriptEngine` | `IReadOnlyList<string> GetScriptTypeNames()` | `YamaEngine/Scripting/ScriptEngine.cs` | 636 |
| `GetScriptTypes` | `ScriptEngine` | `IReadOnlyList<Type> GetScriptTypes()` | `YamaEngine/Scripting/ScriptEngine.cs` | 630 |
| `GetScripts` | `ScriptComponent` | `IReadOnlyList<ScriptComponent> GetScripts()` | `YamaEngine/Scripting/ScriptComponent.cs` | 454 |
| `GetScripts` | `ScriptRegistry` | `IReadOnlyList<ScriptComponent> GetScripts(int entityId)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 431 |
| `GetScriptsForEntity` | `ScriptRuntimeManager` | `List<ScriptInstance> GetScriptsForEntity(int entityId)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 790 |
| `GetStateSnapshot` | `ScriptHotReload` | `AssemblyStateSnapshot? GetStateSnapshot(string assemblyName)` | `YamaEngine/Scripting/ScriptHotReload.cs` | 829 |
| `GetSummary` | `CompileResult` | `string GetSummary()` | `YamaEngine/Scripting/ScriptEngine.cs` | 226 |
| `GetTemplate` | `ScriptTemplates` | `static string? GetTemplate(string name)` | `YamaEngine/Scripting/ScriptTemplates.cs` | 54 |
| `GetTemplateNames` | `ScriptTemplates` | `static IEnumerable<string> GetTemplateNames()` | `YamaEngine/Scripting/ScriptTemplates.cs` | 47 |
| `GetTransform` | `ScriptComponent` | `TransformComponent GetTransform()` | `YamaEngine/Scripting/ScriptComponent.cs` | 313 |
| `GetUp` | `Transform` | `static Vector3 GetUp(int entity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1210 |
| `GetVariable` | `NodeScriptInstance` | `object? GetVariable(string name, object? defaultValue = null)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1854 |
| `GetVariable` | `NodeScriptVM` | `object? GetVariable(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1126 |
| `GetVariableNode` | `GetVariableNode` | `GetVariableNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 407 |
| `GetVariableNode` | `GetVariableNode` | `GetVariableNode() : base("Get Variable")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1003 |
| `GetWarnings` | `CompileResult` | `IEnumerable<ScriptDiagnostic> GetWarnings()` | `YamaEngine/Scripting/ScriptEngine.cs` | 223 |
| `GlobalVariables` | `NodeScriptExecutionContext` | `Dictionary<string, object?>? GlobalVariables` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 304 |
| `GlobalVariables` | `NodeScriptVM` | `Dictionary<string, object?> GlobalVariables` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1067 |
| `Graph` | `NodeScriptAsset` | `NodeScriptGraph Graph` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1794 |
| `Graph` | `NodeScriptExecutionContext` | `NodeScriptGraph Graph = null!` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 288 |
| `HasBegun` | `NodeScriptComponent` | `bool HasBegun` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1273 |
| `HasExecPins` | `NodeScriptNode` | `virtual bool HasExecPins` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 334 |
| `HasScript` | `ScriptRegistry` | `bool HasScript(int entityId, string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 462 |
| `HotReload` | `ScriptEngine` | `CompileResult? HotReload()` | `YamaEngine/Scripting/ScriptEngine.cs` | 551 |
| `HotReloadEnabled` | `ScriptEngine` | `bool HotReloadEnabled` | `YamaEngine/Scripting/ScriptEngine.cs` | 350 |
| `HotReloadFromDisk` | `ScriptEngine` | `CompileResult? HotReloadFromDisk()` | `YamaEngine/Scripting/ScriptEngine.cs` | 565 |
| `IComponent` | `ScriptComponent` | `T GetComponent<T>() where T : struct, IComponent` | `YamaEngine/Scripting/ScriptComponent.cs` | 403 |
| `IComponent` | `ScriptComponent` | `bool HasComponent<T>() where T : struct, IComponent` | `YamaEngine/Scripting/ScriptComponent.cs` | 409 |
| `IComponent` | `ScriptComponent` | `T AddComponent<T>(T component) where T : struct, IComponent` | `YamaEngine/Scripting/ScriptComponent.cs` | 415 |
| `IComponent` | `ScriptComponent` | `bool RemoveComponent<T>() where T : struct, IComponent` | `YamaEngine/Scripting/ScriptComponent.cs` | 421 |
| `Id` | `NodeScriptAsset` | `Guid Id` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1785 |
| `Id` | `NodeScriptLink` | `Guid Id` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 224 |
| `Id` | `NodeScriptNode` | `Guid Id` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 259 |
| `Id` | `NodeScriptPin` | `Guid Id` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 179 |
| `Id` | `ScriptDiagnostic` | `string? Id` | `YamaEngine/Scripting/ScriptEngine.cs` | 40 |
| `IfNode` | `IfNode` | `IfNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 468 |
| `IncludePatterns` | `HotReloadOptions` | `string[] IncludePatterns` | `YamaEngine/Scripting/ScriptHotReload.cs` | 146 |
| `Info` | `ScriptAssemblyLoader` | `LoadedAssemblyInfo Info` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 431 |
| `Initialize` | `NodeScriptNodeCatalog` | `static void Initialize()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 720 |
| `Initialize` | `ScriptEngine` | `void Initialize()` | `YamaEngine/Scripting/ScriptEngine.cs` | 353 |
| `Input` | `ScriptRuntimeManager` | `InputSystem Input` | `YamaEngine/Scripting/ScriptRuntime.cs` | 640 |
| `InputPins` | `NodeScriptNode` | `List<NodeScriptPin> InputPins` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 268 |
| `Instance` | `NodeScriptActorComponent` | `NodeScriptInstance? Instance` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1921 |
| `Instance` | `NodeScriptExecutionContext` | `NodeScriptInstance Instance` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1435 |
| `Instance` | `NodeScriptExecutor` | `NodeScriptInstance Instance = null!` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1758 |
| `Instance` | `NodeScriptExecutor` | `NodeScriptInstance Instance = null!` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1765 |
| `Instance` | `ObjectSpawnedEvent` | `readonly object? Instance` | `YamaEngine/Scripting/ScriptEventBus.cs` | 125 |
| `Instance` | `ScriptInstance` | `object Instance` | `YamaEngine/Scripting/ScriptRuntime.cs` | 341 |
| `InstanceCount` | `NodeScriptExecutor` | `int InstanceCount` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1528 |
| `InstanceCount` | `ScriptRegistry` | `int InstanceCount` | `YamaEngine/Scripting/ScriptRegistry.cs` | 86 |
| `InstanceVariables` | `NodeScriptComponent` | `Dictionary<string, object?> InstanceVariables` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1271 |
| `Instances` | `AssemblyStateSnapshot` | `List<ScriptInstanceState> Instances` | `YamaEngine/Scripting/ScriptHotReload.cs` | 116 |
| `Instances` | `ScriptStateSnapshot` | `IReadOnlyList<ScriptInstanceSnapshot> Instances` | `YamaEngine/Scripting/ScriptRegistry.cs` | 41 |
| `InstructionCount` | `NodeScriptBytecode` | `int InstructionCount` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 952 |
| `InstructionPointer` | `NodeScriptVM` | `int InstructionPointer` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1068 |
| `Interpreter` | `NodeScriptExecutionContext` | `NodeScriptInterpreter Interpreter = null!` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 289 |
| `InvalidateReferences` | `ScriptEngine` | `void InvalidateReferences()` | `YamaEngine/Scripting/ScriptEngine.cs` | 653 |
| `IsActive` | `NodeScriptInstance` | `bool IsActive` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1843 |
| `IsCompiled` | `ScriptEngine` | `bool IsCompiled` | `YamaEngine/Scripting/ScriptEngine.cs` | 314 |
| `IsCompiling` | `ScriptHotReload` | `bool IsCompiling` | `YamaEngine/Scripting/ScriptHotReload.cs` | 206 |
| `IsContextAlive` | `ScriptAssemblyLoader` | `bool IsContextAlive(LoadedAssemblyInfo info)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 329 |
| `IsDestroyed` | `ScriptInstance` | `bool IsDestroyed` | `YamaEngine/Scripting/ScriptRuntime.cs` | 356 |
| `IsDisposed` | `ScriptRuntimeManager` | `bool IsDisposed` | `YamaEngine/Scripting/ScriptRuntime.cs` | 657 |
| `IsDone` | `Coroutine` | `bool IsDone` | `YamaEngine/Scripting/ScriptComponent.cs` | 131 |
| `IsEditable` | `NodeScriptVariable` | `bool IsEditable = true` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 242 |
| `IsEnabled` | `NodeScriptComponent` | `bool IsEnabled` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1272 |
| `IsError` | `ScriptDiagnostic` | `bool IsError` | `YamaEngine/Scripting/ScriptEngine.cs` | 52 |
| `IsExec` | `NodeScriptEdge` | `bool IsExec` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 228 |
| `IsExec` | `NodeScriptPin` | `bool IsExec` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 200 |
| `IsExec` | `NodeScriptPin` | `bool IsExec` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 217 |
| `IsInstanced` | `NodeScriptVariable` | `bool IsInstanced = true` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 243 |
| `IsKeyDown` | `Input` | `static bool IsKeyDown(string key)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1064 |
| `IsKeyDown` | `Input` | `static bool IsKeyDown(InputKey key)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1077 |
| `IsKeyPressed` | `Input` | `static bool IsKeyPressed(string key)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1085 |
| `IsKeyReleased` | `Input` | `static bool IsKeyReleased(string key)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1096 |
| `IsNarrowing` | `NodeScriptTypeUtils` | `static bool IsNarrowing(NodeScriptDataType from, NodeScriptDataType to)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 112 |
| `IsPaused` | `ScriptRuntimeManager` | `bool IsPaused` | `YamaEngine/Scripting/ScriptRuntime.cs` | 660 |
| `IsPlaying` | `TimelineNode` | `bool IsPlaying` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 653 |
| `IsPure` | `EventNodeBase` | `override bool IsPure` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 522 |
| `IsPure` | `GetActorNode` | `override bool IsPure` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1348 |
| `IsPure` | `GetEntityPropertyNode` | `override bool IsPure` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1245 |
| `IsPure` | `GetVariableNode` | `override bool IsPure` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 995 |
| `IsPure` | `NodeScriptFunction` | `bool IsPure` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 278 |
| `IsPure` | `NodeScriptNode` | `virtual bool IsPure` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 277 |
| `IsPure` | `NodeScriptNode` | `virtual bool IsPure` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 335 |
| `IsPure` | `OpKind` | `override bool IsPure` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1060 |
| `IsRegistered` | `NodeScriptActorComponent` | `bool IsRegistered` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1924 |
| `IsRegistered` | `NodeScriptExecutor` | `bool IsRegistered(int entityId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1521 |
| `IsRunning` | `Coroutine` | `bool IsRunning` | `YamaEngine/Scripting/ScriptComponent.cs` | 134 |
| `IsStarted` | `ScriptInstance` | `bool IsStarted` | `YamaEngine/Scripting/ScriptRuntime.cs` | 353 |
| `IsStatic` | `CallFunctionNode` | `bool IsStatic` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1172 |
| `IsStepLimitExceeded` | `NodeScriptExecutionContext` | `bool IsStepLimitExceeded` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 301 |
| `IsTypeRegistered` | `ScriptRegistry` | `bool IsTypeRegistered(string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 228 |
| `IsWarning` | `ScriptDiagnostic` | `bool IsWarning` | `YamaEngine/Scripting/ScriptEngine.cs` | 53 |
| `KeepWaiting` | `Coroutine` | `override bool KeepWaiting` | `YamaEngine/Scripting/ScriptComponent.cs` | 244 |
| `KeepWaiting` | `CustomYieldInstruction` | `abstract bool KeepWaiting` | `YamaEngine/Scripting/ScriptComponent.cs` | 98 |
| `KeyName` | `OnKeyPressedNode` | `string KeyName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 574 |
| `KeyName` | `OnKeyReleasedNode` | `string KeyName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 585 |
| `LanguageVersion` | `ScriptEngine` | `LanguageVersion LanguageVersion` | `YamaEngine/Scripting/ScriptEngine.cs` | 287 |
| `LastCompileSucceeded` | `ScriptCompiler` | `bool LastCompileSucceeded` | `YamaEngine/Scripting/ScriptRuntime.cs` | 64 |
| `LastDiagnostics` | `ScriptCompiler` | `IReadOnlyList<ScriptDiagnostic> LastDiagnostics` | `YamaEngine/Scripting/ScriptRuntime.cs` | 61 |
| `LastDiagnostics` | `ScriptEngine` | `IReadOnlyList<ScriptDiagnostic> LastDiagnostics` | `YamaEngine/Scripting/ScriptEngine.cs` | 317 |
| `LastError` | `NodeScriptExecutor` | `string? LastError` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1490 |
| `LastSource` | `ScriptEngine` | `ScriptSource? LastSource` | `YamaEngine/Scripting/ScriptEngine.cs` | 323 |
| `LateUpdate` | `ScriptComponent` | `virtual void LateUpdate(float deltaTime)` | `YamaEngine/Scripting/ScriptComponent.cs` | 500 |
| `LateUpdate` | `ScriptEngine` | `void LateUpdate(float deltaTime)` | `YamaEngine/Scripting/ScriptEngine.cs` | 622 |
| `LateUpdate` | `ScriptRegistry` | `void LateUpdate(float deltaTime)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 605 |
| `Line` | `ScriptDiagnostic` | `int Line` | `YamaEngine/Scripting/ScriptEngine.cs` | 42 |
| `Link` | `NodeScriptGraph` | `NodeScriptLink? Link(Guid sourcePinId, Guid targetPinId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 417 |
| `LinkTo` | `NodeScriptGraph` | `NodeScriptLink? LinkTo(Guid targetPinId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 446 |
| `Links` | `NodeScriptGraph` | `List<NodeScriptLink> Links` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 381 |
| `LinksFrom` | `NodeScriptGraph` | `IEnumerable<NodeScriptLink> LinksFrom(Guid sourcePinId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 442 |
| `Load` | `NodeScriptVM` | `void Load(NodeScriptBytecode bytecode, NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1075 |
| `Load` | `ScriptLoadContext` | `override Assembly? Load(AssemblyName assemblyName)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 97 |
| `LoadAllFromJson` | `NodeScriptRegistry` | `int LoadAllFromJson(string json)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1371 |
| `LoadFromFile` | `ScriptAssemblyLoader` | `LoadedAssemblyInfo LoadFromFile(string assemblyPath, string? pdbPath = null, string? name = null)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 222 |
| `LoadFromJson` | `NodeScriptRegistry` | `string LoadFromJson(string json)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1369 |
| `LoadFromJsonFile` | `NodeScriptRegistry` | `string LoadFromJsonFile(string filePath)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1374 |
| `LoadFromStream` | `ScriptAssemblyLoader` | `LoadedAssemblyInfo LoadFromStream(Stream peStream, Stream? pdbStream, string name)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 165 |
| `LoadUnmanagedDll` | `ScriptLoadContext` | `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 117 |
| `LoadedAssemblies` | `ScriptAssemblyLoader` | `IReadOnlyList<LoadedAssemblyInfo> LoadedAssemblies` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 149 |
| `LoadedAssemblies` | `ScriptHotReload` | `IReadOnlyList<LoadedAssemblyInfo> LoadedAssemblies` | `YamaEngine/Scripting/ScriptHotReload.cs` | 209 |
| `LoadedAt` | `LoadedAssemblyInfo` | `DateTime LoadedAt` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 29 |
| `LoadedCount` | `ScriptAssemblyLoader` | `int LoadedCount` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 140 |
| `Loader` | `ScriptEngine` | `ScriptAssemblyLoader Loader` | `YamaEngine/Scripting/ScriptEngine.cs` | 255 |
| `Log` | `Debug` | `static void Log(object? message)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1364 |
| `Log` | `NodeScriptLog` | `static void Log(string message)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 55 |
| `Log` | `ScriptComponent` | `void Log(string message)` | `YamaEngine/Scripting/ScriptComponent.cs` | 581 |
| `LogError` | `Debug` | `static void LogError(object? message)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1380 |
| `LogError` | `ScriptComponent` | `void LogError(string message)` | `YamaEngine/Scripting/ScriptComponent.cs` | 593 |
| `LogWarning` | `Debug` | `static void LogWarning(object? message)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1372 |
| `LogWarning` | `ScriptComponent` | `void LogWarning(string message)` | `YamaEngine/Scripting/ScriptComponent.cs` | 587 |
| `Loop` | `TimelineNode` | `bool Loop` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 654 |
| `MathOperatorNode` | `OpKind` | `MathOperatorNode() : base("Math")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1063 |
| `MaxDepth` | `NodeScriptExecutor` | `const int MaxDepth = 256` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1471 |
| `MaxExecutionSteps` | `NodeScriptExecutionContext` | `int MaxExecutionSteps = 1_000_000` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 299 |
| `MaxLoopIterations` | `NodeScriptExecutor` | `const int MaxLoopIterations = 1_000_000` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1474 |
| `MaxParallelCompilations` | `HotReloadOptions` | `int MaxParallelCompilations` | `YamaEngine/Scripting/ScriptHotReload.cs` | 137 |
| `Message` | `ScriptDiagnostic` | `string Message` | `YamaEngine/Scripting/ScriptEngine.cs` | 39 |
| `MethodName` | `CallFunctionNode` | `string MethodName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1169 |
| `MigratedInstanceCount` | `ScriptReloadedEventArgs` | `int MigratedInstanceCount` | `YamaEngine/Scripting/ScriptHotReload.cs` | 54 |
| `Name` | `LoadedAssemblyInfo` | `string Name` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 20 |
| `Name` | `NodeScriptAsset` | `string Name` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1788 |
| `Name` | `NodeScriptExecutionSystem` | `string Name` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1278 |
| `Name` | `NodeScriptFunction` | `string Name = string.Empty` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 272 |
| `Name` | `NodeScriptGraph` | `string Name = string.Empty` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 772 |
| `Name` | `NodeScriptPin` | `string Name` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 182 |
| `Name` | `NodeScriptPin` | `string Name = string.Empty` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 210 |
| `Name` | `NodeScriptSystem` | `string Name` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1965 |
| `Name` | `NodeScriptVariable` | `string Name = string.Empty` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 239 |
| `Name` | `ObjectDestroyedEvent` | `readonly string Name` | `YamaEngine/Scripting/ScriptEventBus.cs` | 135 |
| `Name` | `ObjectSpawnedEvent` | `readonly string Name` | `YamaEngine/Scripting/ScriptEventBus.cs` | 124 |
| `NewAssemblyInfo` | `ScriptReloadedEventArgs` | `LoadedAssemblyInfo? NewAssemblyInfo` | `YamaEngine/Scripting/ScriptHotReload.cs` | 45 |
| `NewGuid` | `NodeScriptEdge` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 224 |
| `NewGuid` | `NodeScriptNode` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 326 |
| `NewGuid` | `NodeScriptPin` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 209 |
| `NewGuid` | `NodeScriptVariable` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 238 |
| `NewTemp` | `NodeScriptCompiler` | `string NewTemp(string prefix = "tmp")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2398 |
| `NodeScriptActorComponent` | `NodeScriptActorComponent` | `NodeScriptActorComponent()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1926 |
| `NodeScriptAssetId` | `NodeScriptComponent` | `string NodeScriptAssetId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1888 |
| `NodeScriptComponent` | `NodeScriptComponent` | `NodeScriptComponent(string assetId, bool autoStart = true, bool tickEnabled = true)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1896 |
| `NodeScriptExecutionSystem` | `NodeScriptExecutionSystem` | `NodeScriptExecutionSystem(NodeScriptInterpreter interpreter, NodeScriptRegistry registry)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1285 |
| `NodeScriptExecutor` | `NodeScriptExecutor` | `NodeScriptExecutor(EntityComponentSystem ecs, EngineSystems engine)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1495 |
| `NodeScriptInstance` | `NodeScriptInstance` | `NodeScriptInstance(NodeScriptAsset asset)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1845 |
| `NodeScriptInstruction` | `NodeScriptInstruction` | `NodeScriptInstruction(NodeScriptOpCode op)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 942 |
| `NodeScriptLink` | `NodeScriptLink` | `NodeScriptLink(Guid sourceNodeId, Guid sourcePinId, Guid targetNodeId, Guid targetPinId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 239 |
| `NodeScriptName` | `NodeScriptComponent` | `string NodeScriptName` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1270 |
| `NodeScriptNode` | `NodeScriptGraph` | `T AddNode<T>(T node) where T : NodeScriptNode` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 387 |
| `NodeScriptNode` | `NodeScriptNode` | `NodeScriptNode(string title)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 282 |
| `NodeScriptPin` | `NodeScriptPin` | `NodeScriptPin(string name, PinDirection direction, NodeScriptDataType dataType, object? defaultValue = null)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 203 |
| `NodeScriptSystem` | `NodeScriptSystem` | `NodeScriptSystem(EntityComponentSystem ecs, EngineSystems engine)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1974 |
| `NodeScriptVM` | `NodeScriptVM` | `NodeScriptVM(Dictionary<string, object?>? globalVars = null)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1070 |
| `NodeType` | `NodeScriptNode` | `NodeType NodeType` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 265 |
| `Nodes` | `NodeScriptGraph` | `List<NodeScriptNode> Nodes` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 378 |
| `NotifyDestroyed` | `NodeScriptExecutionSystem` | `void NotifyDestroyed(EntityComponentSystem ecs, int entity)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1346 |
| `ObjectDestroyedEvent` | `ObjectDestroyedEvent` | `ObjectDestroyedEvent(string name)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 136 |
| `ObjectSpawnedEvent` | `ObjectSpawnedEvent` | `ObjectSpawnedEvent(string name, object? instance)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 126 |
| `OldAssemblyInfo` | `ScriptReloadedEventArgs` | `LoadedAssemblyInfo? OldAssemblyInfo` | `YamaEngine/Scripting/ScriptHotReload.cs` | 48 |
| `OldFullPath` | `ScriptHotReload` | `string? OldFullPath` | `YamaEngine/Scripting/ScriptHotReload.cs` | 873 |
| `OnAxisInputNode` | `OnAxisInputNode` | `OnAxisInputNode() : base("Axis Input")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 598 |
| `OnBeginPlay` | `NodeScriptActorComponent` | `override void OnBeginPlay()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1932 |
| `OnBeginPlayNode` | `OnBeginPlayNode` | `OnBeginPlayNode() : base("On Begin Play")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 516 |
| `OnCollisionNode` | `OnCollisionNode` | `OnCollisionNode() : base("On Collision")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 540 |
| `OnCompilationCompleted` | `ScriptHotReload` | `event EventHandler<string>? OnCompilationCompleted` | `YamaEngine/Scripting/ScriptHotReload.cs` | 203 |
| `OnCompilationStarted` | `ScriptHotReload` | `event EventHandler<string>? OnCompilationStarted` | `YamaEngine/Scripting/ScriptHotReload.cs` | 202 |
| `OnCompileFinished` | `ScriptEngine` | `event Action<CompileResult>? OnCompileFinished` | `YamaEngine/Scripting/ScriptEngine.cs` | 300 |
| `OnCompileStarted` | `ScriptEngine` | `event Action<ScriptSource>? OnCompileStarted` | `YamaEngine/Scripting/ScriptEngine.cs` | 297 |
| `OnCustomEventNode` | `OnCustomEventNode` | `OnCustomEventNode() : base("Custom Event")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 564 |
| `OnDeathNode` | `OnDeathNode` | `OnDeathNode() : base("On Death")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 621 |
| `OnDestroy` | `ScriptComponent` | `virtual void OnDestroy()` | `YamaEngine/Scripting/ScriptComponent.cs` | 503 |
| `OnDestroy` | `ScriptInstance` | `void OnDestroy()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 456 |
| `OnDestroy` | `ScriptTemplates` | `void OnDestroy()` | `YamaEngine/Scripting/ScriptTemplates.cs` | 144 |
| `OnDestroy` | `ScriptTemplates` | `void OnDestroy()` | `YamaEngine/Scripting/ScriptTemplates.cs` | 256 |
| `OnDestroy` | `ScriptTemplates` | `void OnDestroy()` | `YamaEngine/Scripting/ScriptTemplates.cs` | 346 |
| `OnDisable` | `ScriptComponent` | `virtual void OnDisable()` | `YamaEngine/Scripting/ScriptComponent.cs` | 485 |
| `OnEnable` | `ScriptComponent` | `virtual void OnEnable()` | `YamaEngine/Scripting/ScriptComponent.cs` | 482 |
| `OnEndPlay` | `NodeScriptActorComponent` | `override void OnEndPlay()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1947 |
| `OnEndPlayNode` | `OnEndPlayNode` | `OnEndPlayNode() : base("On End Play")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 523 |
| `OnFileChanged` | `ScriptHotReload` | `event EventHandler<ScriptFileChangedEventArgs>? OnFileChanged` | `YamaEngine/Scripting/ScriptHotReload.cs` | 199 |
| `OnHotReloadFinished` | `ScriptEngine` | `event Action<CompileResult>? OnHotReloadFinished` | `YamaEngine/Scripting/ScriptEngine.cs` | 306 |
| `OnHotReloadStarted` | `ScriptEngine` | `event Action? OnHotReloadStarted` | `YamaEngine/Scripting/ScriptEngine.cs` | 303 |
| `OnInteractNode` | `OnInteractNode` | `OnInteractNode() : base("On Interact")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 638 |
| `OnKeyPressedNode` | `OnKeyPressedNode` | `OnKeyPressedNode() : base("Key Pressed")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 575 |
| `OnKeyReleasedNode` | `OnKeyReleasedNode` | `OnKeyReleasedNode() : base("Key Released")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 586 |
| `OnLog` | `Debug` | `static event Action<string, LogLevel>? OnLog` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1361 |
| `OnLog` | `NodeScriptLog` | `static Action<string>? OnLog` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 54 |
| `OnNodeError` | `NodeScriptExecutor` | `event Action<NodeScriptInstance, NodeScriptNode, Exception>? OnNodeError` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1493 |
| `OnOverlapNode` | `OnOverlapNode` | `OnOverlapNode() : base("On Overlap")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 552 |
| `OnReloadFailed` | `ScriptHotReload` | `event EventHandler<ScriptReloadFailedEventArgs>? OnReloadFailed` | `YamaEngine/Scripting/ScriptHotReload.cs` | 201 |
| `OnScriptReloaded` | `ScriptHotReload` | `event EventHandler<ScriptReloadedEventArgs>? OnScriptReloaded` | `YamaEngine/Scripting/ScriptHotReload.cs` | 200 |
| `OnSpawnNode` | `OnSpawnNode` | `OnSpawnNode() : base("On Spawn")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 631 |
| `OnStart` | `ScriptInstance` | `void OnStart()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 413 |
| `OnStart` | `ScriptTemplates` | `void OnStart()` | `YamaEngine/Scripting/ScriptTemplates.cs` | 197 |
| `OnTakeDamageNode` | `OnTakeDamageNode` | `OnTakeDamageNode() : base("On Take Damage")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 610 |
| `OnTick` | `NodeScriptActorComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1942 |
| `OnTickNode` | `OnTickNode` | `OnTickNode() : base("Event Tick")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 530 |
| `OnUpdate` | `ScriptInstance` | `void OnUpdate(float deltaTime)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 434 |
| `OnUpdate` | `ScriptTemplates` | `void OnUpdate(float dt)` | `YamaEngine/Scripting/ScriptTemplates.cs` | 133 |
| `OnUpdate` | `ScriptTemplates` | `void OnUpdate(float dt)` | `YamaEngine/Scripting/ScriptTemplates.cs` | 206 |
| `OnUpdate` | `ScriptTemplates` | `void OnUpdate(float dt)` | `YamaEngine/Scripting/ScriptTemplates.cs` | 307 |
| `Op` | `BinaryMathNode` | `abstract float Op(float a, float b)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 557 |
| `Op` | `UnaryMathNode` | `abstract float Op(float a)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 572 |
| `OpCode` | `NodeScriptInstruction` | `NodeScriptOpCode OpCode` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 936 |
| `OperandType` | `NodeScriptInstruction` | `NodeScriptDataType OperandType` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 937 |
| `Operation` | `OpKind` | `OpKind Operation` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1061 |
| `OptimizationLevel` | `ScriptCompiler` | `OptimizationLevel OptimizationLevel` | `YamaEngine/Scripting/ScriptRuntime.cs` | 55 |
| `OptimizationLevel` | `ScriptEngine` | `OptimizationLevel OptimizationLevel` | `YamaEngine/Scripting/ScriptEngine.cs` | 282 |
| `OutputCount` | `SequenceNode` | `int OutputCount` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 678 |
| `OutputExecPins` | `NodeScriptNode` | `IEnumerable<NodeScriptPin> OutputExecPins` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 322 |
| `OutputPath` | `CompilationResult` | `string? OutputPath` | `YamaEngine/Scripting/ScriptHotReload.cs` | 171 |
| `OutputPath` | `HotReloadOptions` | `string OutputPath` | `YamaEngine/Scripting/ScriptHotReload.cs` | 131 |
| `OutputPinId` | `NodeScriptExecutor` | `Guid OutputPinId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1768 |
| `OutputPins` | `NodeScriptNode` | `List<NodeScriptPin> OutputPins` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 271 |
| `OwnerNodeId` | `NodeScriptPin` | `Guid OwnerNodeId` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 213 |
| `ParameterTypes` | `CallFunctionNode` | `List<NodeScriptDataType> ParameterTypes` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1175 |
| `ParentAssetId` | `NodeScriptAsset` | `Guid? ParentAssetId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1800 |
| `ParentNodeScript` | `NodeScriptGraph` | `string? ParentNodeScript` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 774 |
| `ParseVector3` | `NodeScriptTypeUtils` | `static Vector3 ParseVector3(string text)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 158 |
| `Path` | `ScriptFile` | `string Path` | `YamaEngine/Scripting/ScriptEngine.cs` | 81 |
| `Paused` | `GamePauseEvent` | `readonly bool Paused` | `YamaEngine/Scripting/ScriptEventBus.cs` | 110 |
| `PdbBytes` | `CompilationResult` | `byte[]? PdbBytes` | `YamaEngine/Scripting/ScriptHotReload.cs` | 168 |
| `Physics` | `ScriptRuntimeManager` | `PhysicsWorld? Physics` | `YamaEngine/Scripting/ScriptRuntime.cs` | 637 |
| `Play` | `Audio` | `static void Play(string soundName, Vector3 position)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1309 |
| `Play2D` | `Audio` | `static void Play2D(string soundName, float volume = 1f)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1332 |
| `PlayerControllerSource` | `ScriptTemplates` | `const string PlayerControllerSource =` | `YamaEngine/Scripting/ScriptTemplates.cs` | 73 |
| `Position` | `ScriptComponent` | `Vector3 Position` | `YamaEngine/Scripting/ScriptComponent.cs` | 325 |
| `PositionX` | `NodeScriptNode` | `float PositionX` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 329 |
| `PositionY` | `NodeScriptNode` | `float PositionY` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 330 |
| `PreprocessorSymbols` | `ScriptSource` | `IReadOnlyList<string> PreprocessorSymbols` | `YamaEngine/Scripting/ScriptEngine.cs` | 125 |
| `PropertyName` | `GetEntityPropertyNode` | `string PropertyName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1251 |
| `PropertyName` | `SetActorPropertyNode` | `string PropertyName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1375 |
| `PropertyName` | `SetEntityPropertyNode` | `string PropertyName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1274 |
| `PublicFields` | `ScriptInstanceState` | `Dictionary<string, object?> PublicFields` | `YamaEngine/Scripting/ScriptHotReload.cs` | 109 |
| `RangeMax` | `SerializeFieldAttribute` | `float RangeMax` | `YamaEngine/Scripting/ScriptComponent.cs` | 29 |
| `RangeMin` | `SerializeFieldAttribute` | `float RangeMin` | `YamaEngine/Scripting/ScriptComponent.cs` | 26 |
| `Raycast` | `Physics` | `static RaycastHit Raycast(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1228 |
| `RaycastAll` | `Physics` | `static List<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1254 |
| `ReadInput` | `NodeScriptNode` | `object? ReadInput(NodeScriptExecutionContext ctx, string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 361 |
| `ReadInputPin` | `NodeScriptInterpreter` | `object? ReadInputPin(NodeScriptExecutionContext ctx, NodeScriptNode node, NodeScriptPin inputPin)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 898 |
| `RebuildPinIndex` | `NodeScriptGraph` | `void RebuildPinIndex()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 815 |
| `Register` | `NodeScriptAssetDatabase` | `static void Register(NodeScriptAsset asset)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2018 |
| `Register` | `NodeScriptNodeFactory` | `static void Register(string factoryName, Func<NodeScriptNode> creator)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2071 |
| `Register` | `NodeScriptRegistry` | `void Register(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1360 |
| `RegisterAssembly` | `ScriptRegistry` | `int RegisterAssembly(LoadedAssemblyInfo info)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 189 |
| `RegisterInstance` | `NodeScriptExecutor` | `void RegisterInstance(NodeScriptInstance instance, int entityId, Actor? actor = null)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1507 |
| `RegisterScript` | `ScriptRuntimeManager` | `ScriptInstance? RegisterScript(Assembly assembly, string typeName, int entityId)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 707 |
| `RegisterType` | `ScriptRegistry` | `bool RegisterType(Type type)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 158 |
| `RegisteredTypeCount` | `ScriptRegistry` | `int RegisteredTypeCount` | `YamaEngine/Scripting/ScriptRegistry.cs` | 83 |
| `Registry` | `ScriptEngine` | `ScriptRegistry Registry` | `YamaEngine/Scripting/ScriptEngine.cs` | 258 |
| `RelativePath` | `ScriptFileChangedEventArgs` | `string RelativePath` | `YamaEngine/Scripting/ScriptHotReload.cs` | 83 |
| `RelativePath` | `ScriptHotReload` | `string RelativePath` | `YamaEngine/Scripting/ScriptHotReload.cs` | 869 |
| `ReloadAllAsync` | `ScriptHotReload` | `async Task ReloadAllAsync()` | `YamaEngine/Scripting/ScriptHotReload.cs` | 817 |
| `ReloadScript` | `ScriptRuntimeManager` | `bool ReloadScript(string sourcePath, string typeName, string? sourceCode = null)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 898 |
| `RemoveAllScripts` | `ScriptRegistry` | `int RemoveAllScripts(int entityId)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 512 |
| `RemoveLink` | `NodeScriptGraph` | `bool RemoveLink(Guid linkId)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 439 |
| `RemoveNode` | `NodeScriptGraph` | `bool RemoveNode(Guid nodeId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 783 |
| `RemoveNodeWithEdges` | `NodeScriptGraph` | `void RemoveNodeWithEdges(Guid nodeId)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 792 |
| `RemoveScript` | `ScriptRegistry` | `bool RemoveScript(int entityId, string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 480 |
| `ReportError` | `NodeScriptExecutor` | `void ReportError(NodeScriptExecutionContext ctx, NodeScriptNode? node, string message)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1738 |
| `ReportError` | `NodeScriptExecutor` | `void ReportError(NodeScriptExecutionContext ctx, NodeScriptNode? node, Exception ex)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1746 |
| `RequireComponentAttribute` | `RequireComponentAttribute` | `RequireComponentAttribute(Type type)` | `YamaEngine/Scripting/ScriptComponent.cs` | 54 |
| `RequiredType` | `RequireComponentAttribute` | `Type RequiredType` | `YamaEngine/Scripting/ScriptComponent.cs` | 52 |
| `Reset` | `NodeScriptInstance` | `void Reset()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1871 |
| `ResetAllCaches` | `NodeScriptGraph` | `void ResetAllCaches()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 471 |
| `ResetCache` | `NodeScriptPin` | `void ResetCache()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 213 |
| `ResetCaches` | `NodeScriptNode` | `virtual void ResetCaches()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 365 |
| `ResolveType` | `NodeScriptTypeUtils` | `static Type? ResolveType(string typeName)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 179 |
| `ResolvedType` | `NodeScriptEdge` | `NodeScriptDataType ResolvedType = NodeScriptDataType.Object` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 227 |
| `RestoreState` | `ScriptRegistry` | `int RestoreState(ScriptStateSnapshot snapshot)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 730 |
| `RestoreStateSnapshot` | `ScriptRegistry` | `void RestoreStateSnapshot(ScriptStateSnapshot snapshot)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 117 |
| `Right` | `ScriptComponent` | `Vector3 Right` | `YamaEngine/Scripting/ScriptComponent.cs` | 364 |
| `RolledBack` | `ScriptReloadFailedEventArgs` | `bool RolledBack` | `YamaEngine/Scripting/ScriptHotReload.cs` | 76 |
| `Rotate` | `ScriptComponent` | `void Rotate(Quaternion deltaRotation)` | `YamaEngine/Scripting/ScriptComponent.cs` | 382 |
| `Rotate` | `ScriptComponent` | `void Rotate(float yawDegrees, float pitchDegrees, float rollDegrees)` | `YamaEngine/Scripting/ScriptComponent.cs` | 392 |
| `RotatingObjectSource` | `ScriptTemplates` | `const string RotatingObjectSource =` | `YamaEngine/Scripting/ScriptTemplates.cs` | 88 |
| `Rotation` | `ScriptComponent` | `Quaternion Rotation` | `YamaEngine/Scripting/ScriptComponent.cs` | 337 |
| `RunEvent` | `NodeScriptInterpreter` | `void RunEvent(NodeScriptGraph graph, Dictionary<string, object?> instanceVars,` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 846 |
| `RunEvent` | `NodeScriptVM` | `void RunEvent(string eventName, EntityComponentSystem ecs, int entity, float dt, Dictionary<string, object?>? instanceVars = null)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1080 |
| `RunFunction` | `NodeScriptInterpreter` | `object? RunFunction(NodeScriptFunction fn, NodeScriptExecutionContext callerCtx, object? arg0)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 859 |
| `RunOutputChain` | `NodeScriptInterpreter` | `void RunOutputChain(NodeScriptExecutionContext ctx, NodeScriptNode node, int outputIndex)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 891 |
| `SaveAllToJson` | `NodeScriptRegistry` | `string SaveAllToJson()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1370 |
| `SaveToJson` | `NodeScriptRegistry` | `string SaveToJson(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1368 |
| `SaveToJsonFile` | `NodeScriptRegistry` | `bool SaveToJsonFile(string name, string filePath)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1373 |
| `Scale` | `ScriptComponent` | `Vector3 Scale` | `YamaEngine/Scripting/ScriptComponent.cs` | 349 |
| `SceneLoadedEvent` | `SceneLoadedEvent` | `SceneLoadedEvent(string sceneName)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 118 |
| `SceneName` | `SceneLoadedEvent` | `readonly string SceneName` | `YamaEngine/Scripting/ScriptEventBus.cs` | 117 |
| `ScheduleContinuation` | `NodeScriptExecutor` | `void ScheduleContinuation(NodeScriptExecutionContext ctx, Guid outputPinId, float delaySeconds)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1669 |
| `ScriptComponent` | `ScriptComponent` | `T? GetScript<T>() where T : ScriptComponent` | `YamaEngine/Scripting/ScriptComponent.cs` | 442 |
| `ScriptComponent` | `ScriptComponent` | `T? GetScriptOnEntity<T>(int entityId) where T : ScriptComponent` | `YamaEngine/Scripting/ScriptComponent.cs` | 460 |
| `ScriptComponent` | `ScriptRegistry` | `T? AddScript<T>(int entityId) where T : ScriptComponent` | `YamaEngine/Scripting/ScriptRegistry.cs` | 294 |
| `ScriptComponent` | `ScriptRegistry` | `T? GetScript<T>(int entityId) where T : ScriptComponent` | `YamaEngine/Scripting/ScriptRegistry.cs` | 404 |
| `ScriptComponent` | `ScriptRegistry` | `List<T> GetScriptsOfType<T>() where T : ScriptComponent` | `YamaEngine/Scripting/ScriptRegistry.cs` | 439 |
| `ScriptComponent` | `ScriptRegistry` | `bool HasScript<T>(int entityId) where T : ScriptComponent` | `YamaEngine/Scripting/ScriptRegistry.cs` | 468 |
| `ScriptComponent` | `ScriptRegistry` | `bool RemoveScript<T>(int entityId) where T : ScriptComponent` | `YamaEngine/Scripting/ScriptRegistry.cs` | 497 |
| `ScriptEngine` | `ScriptEngine` | `ScriptEngine(EntityComponentSystem ecs, EngineSystems engine)` | `YamaEngine/Scripting/ScriptEngine.cs` | 330 |
| `ScriptEngine` | `ScriptEngine` | `ScriptEngine(ScriptBackend backend)` | `YamaEngine/Scripting/ScriptEngine.cs` | 340 |
| `ScriptFile` | `ScriptFile` | `ScriptFile()` | `YamaEngine/Scripting/ScriptEngine.cs` | 86 |
| `ScriptFile` | `ScriptFile` | `ScriptFile(string path, string content)` | `YamaEngine/Scripting/ScriptEngine.cs` | 88 |
| `ScriptHotReload` | `ScriptHotReload` | `ScriptHotReload(HotReloadOptions options, ScriptAssemblyLoader assemblyLoader, ScriptEngine scriptEngine)` | `YamaEngine/Scripting/ScriptHotReload.cs` | 217 |
| `ScriptInstance` | `ScriptInstance` | `ScriptInstance(Type scriptType, int entityId, EntityComponentSystem? ecs = null)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 383 |
| `ScriptLoadContext` | `ScriptLoadContext` | `ScriptLoadContext(string name, string? mainAssemblyPath = null)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 90 |
| `ScriptProjectRoot` | `HotReloadOptions` | `string ScriptProjectRoot` | `YamaEngine/Scripting/ScriptHotReload.cs` | 128 |
| `ScriptRegistry` | `ScriptRegistry` | `ScriptRegistry(EntityComponentSystem ecs, EngineSystems engine)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 137 |
| `ScriptRegistry` | `ScriptRegistry` | `ScriptRegistry()` | `YamaEngine/Scripting/ScriptRegistry.cs` | 147 |
| `ScriptRuntimeManager` | `ScriptRuntimeManager` | `ScriptRuntimeManager(` | `YamaEngine/Scripting/ScriptRuntime.cs` | 680 |
| `ScriptSource` | `ScriptSource` | `ScriptSource()` | `YamaEngine/Scripting/ScriptEngine.cs` | 127 |
| `ScriptSource` | `ScriptSource` | `ScriptSource(string assemblyName, IEnumerable<ScriptFile> files)` | `YamaEngine/Scripting/ScriptEngine.cs` | 129 |
| `ScriptType` | `ScriptInstance` | `Type ScriptType` | `YamaEngine/Scripting/ScriptRuntime.cs` | 344 |
| `ScriptTypeCount` | `CompileResult` | `int ScriptTypeCount` | `YamaEngine/Scripting/ScriptEngine.cs` | 218 |
| `ScriptTypeCount` | `LoadedAssemblyInfo` | `int ScriptTypeCount` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 32 |
| `ScriptTypes` | `LoadedAssemblyInfo` | `IReadOnlyList<Type> ScriptTypes` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 26 |
| `Seconds` | `WaitForSeconds` | `float Seconds` | `YamaEngine/Scripting/ScriptComponent.cs` | 69 |
| `SelfEntity` | `NodeScriptExecutionContext` | `int SelfEntity` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 291 |
| `SequenceNode` | `SequenceNode` | `SequenceNode() : this(3)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 460 |
| `SequenceNode` | `SequenceNode` | `SequenceNode(int outputs = 3)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 461 |
| `SequenceNode` | `SequenceNode` | `SequenceNode(int outputCount = 4) : base("Sequence")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 680 |
| `SerializeFieldAttribute` | `SerializeFieldAttribute` | `SerializeFieldAttribute()` | `YamaEngine/Scripting/ScriptComponent.cs` | 31 |
| `SerializeFieldAttribute` | `SerializeFieldAttribute` | `SerializeFieldAttribute(string tooltip)` | `YamaEngine/Scripting/ScriptComponent.cs` | 33 |
| `SerializedFields` | `ScriptInstanceState` | `Dictionary<string, object?> SerializedFields` | `YamaEngine/Scripting/ScriptHotReload.cs` | 106 |
| `SetActorPropertyNode` | `SetActorPropertyNode` | `SetActorPropertyNode() : base("Set Actor Property")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1377 |
| `SetAttributeNode` | `SetAttributeNode` | `SetAttributeNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 451 |
| `SetEntityProperty` | `NodeScriptRuntime` | `static void SetEntityProperty(EntityComponentSystem ecs, int entityId, string componentTypeName, string propertyName, object? value)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2203 |
| `SetEntityPropertyNode` | `SetEntityPropertyNode` | `SetEntityPropertyNode() : base("Set Entity Property")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1276 |
| `SetFieldValue` | `ScriptInstance` | `void SetFieldValue(string fieldName, object? value)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 563 |
| `SetGlobalVariableNode` | `SetGlobalVariableNode` | `SetGlobalVariableNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 437 |
| `SetGravity` | `Physics` | `static void SetGravity(Vector3 gravity)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1290 |
| `SetKeys` | `TimelineNode` | `void SetKeys(List<(float t, float v)> keys)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 678 |
| `SetPosition` | `Transform` | `static void SetPosition(int entity, Vector3 position)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1146 |
| `SetRotation` | `Transform` | `static void SetRotation(int entity, Quaternion rotation)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1162 |
| `SetScale` | `Transform` | `static void SetScale(int entity, Vector3 scale)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1178 |
| `SetState` | `NodeScriptInstance` | `void SetState(string key, object? value)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1868 |
| `SetTimerNode` | `SetTimerNode` | `SetTimerNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 694 |
| `SetTransform` | `ScriptComponent` | `void SetTransform(TransformComponent value)` | `YamaEngine/Scripting/ScriptComponent.cs` | 319 |
| `SetVariable` | `NodeScriptInstance` | `void SetVariable(string name, object? value)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1858 |
| `SetVariable` | `NodeScriptVM` | `void SetVariable(string name, object? value)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1127 |
| `SetVariableNode` | `SetVariableNode` | `SetVariableNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 423 |
| `SetVariableNode` | `SetVariableNode` | `SetVariableNode() : base("Set Variable")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1027 |
| `SetWatcherEnabled` | `ScriptHotReload` | `void SetWatcherEnabled(bool enabled)` | `YamaEngine/Scripting/ScriptHotReload.cs` | 838 |
| `Severity` | `ScriptDiagnostic` | `ScriptDiagnosticSeverity Severity` | `YamaEngine/Scripting/ScriptEngine.cs` | 38 |
| `SharedExecutor` | `NodeScriptActorComponent` | `static NodeScriptExecutor? SharedExecutor` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1912 |
| `SharedWorld` | `NodeScriptActorComponent` | `static GameplayWorld? SharedWorld` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1915 |
| `ShouldBreak` | `NodeScriptExecutionContext` | `bool ShouldBreak` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 300 |
| `SourceNodeId` | `NodeScriptLink` | `Guid SourceNodeId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 227 |
| `SourcePath` | `ScriptInstance` | `string SourcePath` | `YamaEngine/Scripting/ScriptRuntime.cs` | 362 |
| `SourcePinId` | `NodeScriptLink` | `Guid SourcePinId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 230 |
| `SpawnEntityNode` | `SpawnEntityNode` | `SpawnEntityNode() : base("Spawn Entity")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1300 |
| `Start` | `ScriptComponent` | `virtual void Start()` | `YamaEngine/Scripting/ScriptComponent.cs` | 491 |
| `StartAll` | `ScriptRuntimeManager` | `void StartAll()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 803 |
| `StartCoroutine` | `ScriptComponent` | `Coroutine StartCoroutine(IEnumerator routine)` | `YamaEngine/Scripting/ScriptComponent.cs` | 513 |
| `StartTimestamp` | `GameStartedEvent` | `readonly double StartTimestamp` | `YamaEngine/Scripting/ScriptEventBus.cs` | 99 |
| `State` | `NodeScriptInstance` | `Dictionary<string, object?> State` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1840 |
| `StepsUsed` | `NodeScriptExecutionContext` | `int StepsUsed` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 298 |
| `StopAllCoroutines` | `ScriptComponent` | `void StopAllCoroutines()` | `YamaEngine/Scripting/ScriptComponent.cs` | 544 |
| `StopCoroutine` | `ScriptComponent` | `void StopCoroutine(Coroutine coroutine)` | `YamaEngine/Scripting/ScriptComponent.cs` | 522 |
| `StopCoroutine` | `ScriptComponent` | `void StopCoroutine(IEnumerator routine)` | `YamaEngine/Scripting/ScriptComponent.cs` | 530 |
| `Subscription` | `ScriptEventBus` | `Subscription(ScriptEventBus bus, Type type, object handler)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 75 |
| `Success` | `CompilationResult` | `bool Success` | `YamaEngine/Scripting/ScriptHotReload.cs` | 165 |
| `Success` | `CompileResult` | `bool Success` | `YamaEngine/Scripting/ScriptEngine.cs` | 194 |
| `Summary` | `LoadedAssemblyInfo` | `string Summary` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 35 |
| `SwitchNode` | `SwitchNode` | `SwitchNode() : this(3)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 496 |
| `SwitchNode` | `SwitchNode` | `SwitchNode(int cases = 3)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 497 |
| `SwitchOnIntNode` | `SwitchOnIntNode` | `SwitchOnIntNode() : base("Switch on Int")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 912 |
| `SwitchOnStringNode` | `SwitchOnStringNode` | `SwitchOnStringNode() : base("Switch on String")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 954 |
| `T` | `ScriptEventBus` | `bool HasSubscribers<T>()` | `YamaEngine/Scripting/ScriptEventBus.cs` | 55 |
| `TargetNodeId` | `NodeScriptLink` | `Guid TargetNodeId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 233 |
| `TargetPinId` | `NodeScriptLink` | `Guid TargetPinId` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 236 |
| `TargetTypeName` | `CallFunctionNode` | `string TargetTypeName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1166 |
| `TempCounter` | `NodeScriptCompiler` | `int TempCounter` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2394 |
| `Tick` | `DelayNode` | `void Tick(float dt, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 644 |
| `Tick` | `ScriptRuntimeManager` | `void Tick(float deltaTime)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 816 |
| `Tick` | `TimelineNode` | `void Tick(float dt, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 662 |
| `TickEnabled` | `NodeScriptComponent` | `bool TickEnabled` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1894 |
| `TimelineNode` | `TimelineNode` | `TimelineNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 656 |
| `Timestamp` | `ScriptHotReload` | `DateTime Timestamp` | `YamaEngine/Scripting/ScriptHotReload.cs` | 872 |
| `Title` | `NodeScriptNode` | `string Title` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 262 |
| `Title` | `NodeScriptNode` | `string Title = string.Empty` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 327 |
| `ToPinId` | `NodeScriptEdge` | `Guid ToPinId` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 226 |
| `ToString` | `NodeScriptInstruction` | `override string ToString()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 943 |
| `ToString` | `ScriptDiagnostic` | `override string ToString()` | `YamaEngine/Scripting/ScriptEngine.cs` | 55 |
| `ToString` | `ScriptInstance` | `override string ToString()` | `YamaEngine/Scripting/ScriptRuntime.cs` | 612 |
| `Tooltip` | `NodeScriptPin` | `string? Tooltip` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 215 |
| `Tooltip` | `SerializeFieldAttribute` | `string? Tooltip` | `YamaEngine/Scripting/ScriptComponent.cs` | 23 |
| `TopologicalSort` | `NodeScriptGraph` | `List<NodeScriptNode> TopologicalSort()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 821 |
| `Translate` | `ScriptComponent` | `void Translate(Vector3 delta)` | `YamaEngine/Scripting/ScriptComponent.cs` | 372 |
| `Translate` | `Transform` | `static void Translate(int entity, Vector3 delta)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 1187 |
| `TriggerEvent` | `NodeScriptExecutionSystem` | `void TriggerEvent(EntityComponentSystem ecs, int entity, string eventName, Dictionary<string, object?>? args = null, float dt = 0f)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1335 |
| `TriggerEvent` | `NodeScriptExecutor` | `void TriggerEvent(NodeScriptInstance instance, string eventName,` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1536 |
| `TriggerReloadAsync` | `ScriptHotReload` | `async Task<bool> TriggerReloadAsync(string assemblyName)` | `YamaEngine/Scripting/ScriptHotReload.cs` | 798 |
| `TriggerTime` | `NodeScriptExecutor` | `double TriggerTime` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1769 |
| `TriggerZoneSource` | `ScriptTemplates` | `const string TriggerZoneSource =` | `YamaEngine/Scripting/ScriptTemplates.cs` | 160 |
| `TryConvert` | `NodeScriptTypeUtils` | `static bool TryConvert(object? value, NodeScriptDataType target, out object? result)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 122 |
| `TypeFullName` | `ScriptInstanceState` | `string TypeFullName` | `YamaEngine/Scripting/ScriptHotReload.cs` | 100 |
| `TypeName` | `ScriptComponent` | `string TypeName` | `YamaEngine/Scripting/ScriptComponent.cs` | 288 |
| `TypeName` | `ScriptInstanceSnapshot` | `string TypeName` | `YamaEngine/Scripting/ScriptRegistry.cs` | 25 |
| `UnaryMathNode` | `UnaryMathNode` | `UnaryMathNode(string title)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 571 |
| `Unload` | `ScriptAssemblyLoader` | `bool Unload(LoadedAssemblyInfo info)` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 273 |
| `UnloadAll` | `ScriptAssemblyLoader` | `void UnloadAll()` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 298 |
| `Unregister` | `NodeScriptAssetDatabase` | `static bool Unregister(string name)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2038 |
| `Unregister` | `NodeScriptRegistry` | `bool Unregister(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1361 |
| `UnregisterInstance` | `NodeScriptExecutor` | `void UnregisterInstance(NodeScriptInstance instance)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1515 |
| `UnregisterScript` | `ScriptRuntimeManager` | `void UnregisterScript(ScriptInstance instance)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 759 |
| `UnregisterScriptsForEntity` | `ScriptRuntimeManager` | `void UnregisterScriptsForEntity(int entityId)` | `YamaEngine/Scripting/ScriptRuntime.cs` | 770 |
| `UnregisterType` | `ScriptRegistry` | `bool UnregisterType(string typeName)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 206 |
| `Up` | `ScriptComponent` | `Vector3 Up` | `YamaEngine/Scripting/ScriptComponent.cs` | 367 |
| `Update` | `NodeScriptExecutionSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1291 |
| `Update` | `NodeScriptExecutor` | `void Update(float dt)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1687 |
| `Update` | `NodeScriptSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1982 |
| `Update` | `ScriptComponent` | `virtual void Update(float deltaTime)` | `YamaEngine/Scripting/ScriptComponent.cs` | 494 |
| `Update` | `ScriptEngine` | `void Update(float deltaTime)` | `YamaEngine/Scripting/ScriptEngine.cs` | 604 |
| `Update` | `ScriptRegistry` | `void Update(float deltaTime)` | `YamaEngine/Scripting/ScriptRegistry.cs` | 550 |
| `ValidateTopology` | `NodeScriptGraph` | `List<string> ValidateTopology()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 818 |
| `VariableDefinitions` | `NodeScriptAsset` | `Dictionary<string, NodeScriptDataType> VariableDefinitions` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1797 |
| `VariableName` | `GetVariableNode` | `string VariableName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 998 |
| `VariableName` | `SetVariableNode` | `string VariableName` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1022 |
| `VariableType` | `GetVariableNode` | `NodeScriptDataType VariableType` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1001 |
| `VariableType` | `SetVariableNode` | `NodeScriptDataType VariableType` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1025 |
| `Variables` | `NodeScriptInstance` | `Dictionary<string, object?> Variables` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1837 |
| `WaitForSeconds` | `WaitForSeconds` | `WaitForSeconds(float seconds)` | `YamaEngine/Scripting/ScriptComponent.cs` | 71 |
| `WarningCount` | `CompileResult` | `int WarningCount` | `YamaEngine/Scripting/ScriptEngine.cs` | 206 |
| `WasHotReload` | `CompileResult` | `bool WasHotReload` | `YamaEngine/Scripting/ScriptEngine.cs` | 215 |
| `WeakRef` | `ScriptAssemblyLoader` | `WeakReference WeakRef` | `YamaEngine/Scripting/ScriptAssemblyLoader.cs` | 432 |
| `WhileLoopNode` | `WhileLoopNode` | `WhileLoopNode() : base("While Loop")` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 706 |
| `WhileNode` | `WhileNode` | `WhileNode()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 475 |
| `World` | `NodeScriptExecutionContext` | `GameplayWorld? World` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1429 |
| `WriteOutput` | `NodeScriptNode` | `void WriteOutput(NodeScriptExecutionContext ctx, string name, object? value)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 376 |
| `ctx` | `NodeScriptNode` | `T? EvaluateInputAs<T>(string pinName, NodeScriptExecutionContext ctx)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 355 |
| `defaultValue` | `NodeScriptInstance` | `T GetState<T>(string key, T defaultValue)` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1861 |
| `eventData` | `ScriptEventBus` | `void Publish<T>(T eventData)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 43 |
| `handler` | `ScriptEventBus` | `IDisposable Subscribe<T>(ScriptEventHandler<T> handler)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 20 |
| `handler` | `ScriptEventBus` | `void Unsubscribe<T>(ScriptEventHandler<T> handler)` | `YamaEngine/Scripting/ScriptEventBus.cs` | 35 |
| `index` | `NodeScriptBytecode` | `NodeScriptInstruction this[int index]` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 955 |
| `index` | `NodeScriptInstruction` | `int OperandA;    // Usually a pin Id hash or variable index` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 938 |
| `metadata` | `NodeScriptInstruction` | `string StringOperand; // For variable names, metadata` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 941 |
| `name` | `NodeScriptNode` | `T ReadInputAs<T>(NodeScriptExecutionContext ctx, string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 368 |
| `name` | `NodeScriptPin` | `string? SubType; // For Enum/Struct: type name` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 216 |
| `new` | `NodeScriptBytecode` | `List<NodeScriptInstruction> Instructions = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 949 |
| `new` | `NodeScriptBytecode` | `Dictionary<string, int> VariableIndices = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 950 |
| `new` | `NodeScriptBytecode` | `Dictionary<string, object?> Constants = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 951 |
| `new` | `NodeScriptCompiler` | `Dictionary<Guid, string> PinExpr = new()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2392 |
| `new` | `NodeScriptCompiler` | `Dictionary<Guid, string> PinTempVar = new()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 2393 |
| `new` | `NodeScriptExecutionContext` | `Dictionary<string, object?> Variables = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 293 |
| `new` | `NodeScriptExecutionContext` | `Dictionary<int, Dictionary<string, object?>> Attributes = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 294 |
| `new` | `NodeScriptExecutionContext` | `Dictionary<Guid, object?> PinCache = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 295 |
| `new` | `NodeScriptExecutionContext` | `HashSet<Guid> Evaluating = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 296 |
| `new` | `NodeScriptExecutionContext` | `Dictionary<string, object?> EventArguments = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 297 |
| `new` | `NodeScriptExecutor` | `Dictionary<string, object?> EventArgs = new()` | `YamaEngine/Scripting/VisualScriptingSystem.cs` | 1770 |
| `new` | `NodeScriptFunction` | `List<NodeScriptVariable> Parameters = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 273 |
| `new` | `NodeScriptFunction` | `List<NodeScriptVariable> Outputs = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 274 |
| `new` | `NodeScriptFunction` | `List<NodeScriptVariable> LocalVariables = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 275 |
| `new` | `NodeScriptFunction` | `NodeScriptGraph Graph = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 276 |
| `new` | `NodeScriptGraph` | `Dictionary<Guid, NodeScriptNode> Nodes = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 775 |
| `new` | `NodeScriptGraph` | `List<NodeScriptEdge> Edges = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 776 |
| `new` | `NodeScriptGraph` | `List<NodeScriptVariable> Variables = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 777 |
| `new` | `NodeScriptGraph` | `List<NodeScriptFunction> Functions = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 778 |
| `new` | `NodeScriptInterpreter` | `Dictionary<int, Dictionary<string, object?>> GlobalAttributes = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 843 |
| `new` | `NodeScriptInterpreter` | `Dictionary<string, object?> GlobalVariables = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 844 |
| `new` | `NodeScriptNode` | `List<NodeScriptPin> InputPins = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 331 |
| `new` | `NodeScriptNode` | `List<NodeScriptPin> OutputPins = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 332 |
| `new` | `NodeScriptNode` | `Dictionary<string, string> Metadata = new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 333 |
| `new` | `NodeScriptNodeCatalog` | `static void Register<T>(string key) where T : NodeScriptNode, new()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 760 |
| `operand` | `NodeScriptInstruction` | `int OperandB;    // Secondary operand` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 939 |
| `support` | `NodeScriptVariable` | `bool IsArray; // Array variable support` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 246 |
| `values` | `NodeScriptInstruction` | `float FloatOperand; // For constant values` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 940 |
