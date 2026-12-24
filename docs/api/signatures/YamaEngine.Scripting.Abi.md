# 签名倒排索引 · `YamaEngine.Scripting.Abi`

> 147 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 147 |
| 不同成员名 | 114 |
| 涉及类型 | 16 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AccumulatorSeconds` | `FixedStepClock` | `double AccumulatorSeconds` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 32 |
| `Advance` | `FixedStepClock` | `int Advance(double frameDeltaSeconds)` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 59 |
| `ApplyTo` | `PropertyBag` | `int ApplyTo(object instance)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 99 |
| `AsBool` | `ScriptVariant` | `bool AsBool(bool fallback = false)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 68 |
| `AsDouble` | `ScriptVariant` | `double AsDouble(double fallback = 0.0)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 79 |
| `AsInt32` | `ScriptVariant` | `int AsInt32(int fallback = 0)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 70 |
| `AsString` | `ScriptVariant` | `string AsString(string fallback = "")` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 88 |
| `Attach` | `YamaScriptHost` | `bool Attach(YamaScriptBindingLoadResult result)` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 68 |
| `AttachDebugSession` | `YamaScriptHost` | `void AttachDebugSession(DebugSession session)` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 89 |
| `AttachedScriptCount` | `YamaScriptHost` | `int AttachedScriptCount` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 46 |
| `Bindings` | `YamaScriptBindingLoadResult` | `IReadOnlyList<ScriptBinding> Bindings` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 26 |
| `Bindings` | `YamaScriptHost` | `IReadOnlyList<ScriptBinding> Bindings` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 57 |
| `CaptureFrom` | `PropertyBag` | `static PropertyBag CaptureFrom(object instance)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 73 |
| `CaptureState` | `ScriptBinding` | `PropertyBag CaptureState()` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 37 |
| `ClampedTicks` | `FixedStepClock` | `long ClampedTicks` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 35 |
| `Clear` | `NodeHandleTable` | `void Clear()` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 48 |
| `Clone` | `PropertyBag` | `PropertyBag Clone()` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 49 |
| `Connect` | `SignalBus` | `SignalSubscription Connect(string signal, Action<IReadOnlyList<ScriptVariant>> handler, bool oneShot = false)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 32 |
| `Count` | `LifecycleDispatcher` | `int Count` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 34 |
| `Count` | `NodeHandleTable` | `int Count` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 47 |
| `Count` | `PropertyBag` | `int Count` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 13 |
| `Count` | `ScriptRegistry` | `int Count` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 44 |
| `Create` | `ScriptRegistry` | `object Create(string typeName, ScriptBinding binding)` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 35 |
| `CreateBinding` | `YamaScriptDeclaration` | `ScriptBinding CreateBinding(NodeHandleTable handles, ScriptRegistry registry,` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 264 |
| `Debug` | `YamaScriptHost` | `DebugSession? Debug` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 62 |
| `DebugPausedFrames` | `YamaScriptHost` | `long DebugPausedFrames` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 55 |
| `DeclarationExtension` | `YamaScriptBindingLoader` | `const string DeclarationExtension = ".yscript"` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 51 |
| `DeclaredSignals` | `YamaScriptDeclaration` | `IReadOnlyList<string> DeclaredSignals` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 39 |
| `DefaultFixedDeltaTime` | `FixedStepClock` | `const double DefaultFixedDeltaTime = 1.0 / 60.0` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 24 |
| `DefaultMaxStepsPerTick` | `FixedStepClock` | `const int DefaultMaxStepsPerTick = 8` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 26 |
| `DefaultScriptsFolder` | `YamaScriptBindingLoader` | `const string DefaultScriptsFolder = "Content/Scripts"` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 52 |
| `DescribeState` | `ScriptBinding` | `IReadOnlyDictionary<string, ScriptVariant> DescribeState()` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 42 |
| `DestroyInvocations` | `YamaScriptHost` | `long DestroyInvocations` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 56 |
| `Detach` | `YamaScriptHost` | `void Detach()` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 142 |
| `DetachDebugSession` | `YamaScriptHost` | `void DetachDebugSession()` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 95 |
| `Disconnect` | `SignalBus` | `bool Disconnect(SignalSubscription subscription)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 50 |
| `DispatchDestroy` | `LifecycleDispatcher` | `int DispatchDestroy()` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 39 |
| `DispatchPhysics` | `LifecycleDispatcher` | `int DispatchPhysics(double deltaSeconds)` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 38 |
| `DispatchProcess` | `LifecycleDispatcher` | `int DispatchProcess(double deltaSeconds)` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 37 |
| `DispatchReady` | `LifecycleDispatcher` | `int DispatchReady()` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 36 |
| `DroppedSeconds` | `FixedStepClock` | `double DroppedSeconds` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 37 |
| `Emit` | `SignalBus` | `int Emit(string signal, params ScriptVariant[] args)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 62 |
| `Equals` | `NodeRef` | `bool Equals(NodeRef other)` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 14 |
| `Equals` | `NodeRef` | `override bool Equals(object? obj)` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 15 |
| `Equals` | `SignalSubscription` | `bool Equals(SignalSubscription other)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 12 |
| `Equals` | `SignalSubscription` | `override bool Equals(object? obj)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 13 |
| `Errors` | `LifecycleDispatcher` | `IReadOnlyList<Exception> Errors` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 41 |
| `Errors` | `SignalBus` | `IReadOnlyList<Exception> Errors` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 81 |
| `Errors` | `YamaScriptBindingLoadResult` | `IReadOnlyList<string> Errors` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 28 |
| `Errors` | `YamaScriptHost` | `IReadOnlyList<string> Errors` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 60 |
| `Factory` | `ScriptDescriptor` | `Func<ScriptBinding, object> Factory` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 9 |
| `Find` | `ScriptRegistry` | `ScriptDescriptor? Find(string typeName)` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 29 |
| `FixedDeltaTime` | `FixedStepClock` | `double FixedDeltaTime` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 30 |
| `FixedStep` | `YamaScriptHost` | `FixedStepClock FixedStep` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 41 |
| `FixedStepClock` | `FixedStepClock` | `FixedStepClock(double fixedDeltaTime = DefaultFixedDeltaTime,` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 42 |
| `FrameLine` | `YamaScriptHost` | `const int FrameLine = 1` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 33 |
| `FramesDriven` | `YamaScriptHost` | `long FramesDriven` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 48 |
| `From` | `ScriptVariant` | `static ScriptVariant From(bool value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 24 |
| `From` | `ScriptVariant` | `static ScriptVariant From(int value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 25 |
| `From` | `ScriptVariant` | `static ScriptVariant From(long value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 26 |
| `From` | `ScriptVariant` | `static ScriptVariant From(float value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 27 |
| `From` | `ScriptVariant` | `static ScriptVariant From(double value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 28 |
| `From` | `ScriptVariant` | `static ScriptVariant From(string value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 29 |
| `From` | `ScriptVariant` | `static ScriptVariant From(System.Numerics.Vector2 value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 30 |
| `From` | `ScriptVariant` | `static ScriptVariant From(System.Numerics.Vector3 value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 31 |
| `From` | `ScriptVariant` | `static ScriptVariant From(System.Numerics.Vector4 value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 32 |
| `From` | `ScriptVariant` | `static ScriptVariant From(NodeRef value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 33 |
| `From` | `ScriptVariant` | `static ScriptVariant From(IReadOnlyList<ScriptVariant> value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 34 |
| `From` | `ScriptVariant` | `static ScriptVariant From(IReadOnlyDictionary<string, ScriptVariant> value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 35 |
| `FromObject` | `ScriptVariant` | `static ScriptVariant FromObject(object? value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 38 |
| `Get` | `PropertyBag` | `ScriptVariant Get(string key, ScriptVariant fallback)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 21 |
| `GetHashCode` | `NodeRef` | `override int GetHashCode()` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 16 |
| `GetHashCode` | `SignalSubscription` | `override int GetHashCode()` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 14 |
| `Handler` | `SignalBus` | `Action<IReadOnlyList<ScriptVariant>> Handler = null!` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 23 |
| `HasDeclaredSignal` | `YamaScriptDeclaration` | `bool HasDeclaredSignal(string name)` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 294 |
| `Id` | `NodeRef` | `ulong Id` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 10 |
| `Id` | `SignalBus` | `ulong Id` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 22 |
| `Id` | `SignalSubscription` | `ulong Id` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 9 |
| `Instances` | `YamaScriptBindingLoadResult` | `IReadOnlyList<object> Instances` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 27 |
| `Instances` | `YamaScriptHost` | `IReadOnlyList<object> Instances` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 58 |
| `Instantiate` | `ScriptBinding` | `object Instantiate()` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 34 |
| `IsAttached` | `YamaScriptHost` | `bool IsAttached` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 45 |
| `IsClean` | `YamaScriptBindingLoadResult` | `bool IsClean` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 33 |
| `IsValid` | `NodeRef` | `bool IsValid` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 11 |
| `Key` | `ScriptSerializeFieldAttribute` | `string Key` | `YamaEngine/Scripting/Abi/ScriptSerializeFieldAttribute.cs` | 9 |
| `Keys` | `PropertyBag` | `IReadOnlyList<string> Keys` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 39 |
| `Kind` | `ScriptVariant` | `ScriptVariantKind Kind` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 15 |
| `Lifecycle` | `ScriptBinding` | `LifecycleDispatcher Lifecycle` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 19 |
| `LifecycleErrors` | `YamaScriptHost` | `IReadOnlyList<Exception> LifecycleErrors` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 61 |
| `LifecycleHooks` | `YamaScriptDeclaration` | `IReadOnlyList<string> LifecycleHooks` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 41 |
| `LoadProject` | `YamaScriptBindingLoader` | `static YamaScriptBindingLoadResult LoadProject(` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 54 |
| `LoadProject` | `YamaScriptBindingLoader` | `static YamaScriptBindingLoadResult LoadProject(` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 64 |
| `LoadedFiles` | `YamaScriptBindingLoadResult` | `IReadOnlyList<string> LoadedFiles` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 29 |
| `MaxStepsPerTick` | `FixedStepClock` | `int MaxStepsPerTick` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 31 |
| `Migrate` | `PropertyBag` | `static int Migrate(PropertyBag previous, PropertyBag current)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 57 |
| `Node` | `ScriptBinding` | `NodeRef Node` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 16 |
| `NodeRef` | `NodeRef` | `NodeRef(ulong id)` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 13 |
| `Note` | `YamaScriptDeclaration` | `string Note` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 43 |
| `OneShot` | `SignalBus` | `bool OneShot` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 24 |
| `PausedFrames` | `YamaScriptHost` | `long PausedFrames` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 54 |
| `PhysicsInvocations` | `YamaScriptHost` | `long PhysicsInvocations` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 51 |
| `PhysicsTicksWithSteps` | `YamaScriptHost` | `long PhysicsTicksWithSteps` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 53 |
| `ProcessInvocations` | `YamaScriptHost` | `long ProcessInvocations` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 49 |
| `Properties` | `ScriptBinding` | `PropertyBag Properties` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 17 |
| `Properties` | `YamaScriptDeclaration` | `IReadOnlyDictionary<string, ScriptVariant> Properties` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 37 |
| `Register` | `LifecycleDispatcher` | `void Register(IScriptLifecycle script)` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 22 |
| `Register` | `NodeHandleTable` | `NodeRef Register(object target)` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 26 |
| `Register` | `ScriptRegistry` | `bool Register(string typeName, Func<ScriptBinding, object> factory)` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 22 |
| `RegisteredLifecycleCount` | `YamaScriptBindingLoadResult` | `int RegisteredLifecycleCount` | `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs` | 30 |
| `RegisteredLifecycleCount` | `YamaScriptHost` | `int RegisteredLifecycleCount` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 47 |
| `RejectedTicks` | `FixedStepClock` | `long RejectedTicks` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 39 |
| `Release` | `NodeHandleTable` | `bool Release(NodeRef node)` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 46 |
| `Remove` | `PropertyBag` | `bool Remove(string key)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 33 |
| `Reset` | `FixedStepClock` | `void Reset()` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 90 |
| `RestoreState` | `ScriptBinding` | `int RestoreState(PropertyBag previous)` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 40 |
| `Schema` | `YamaScriptDeclaration` | `string Schema` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 35 |
| `SchemaId` | `YamaScriptDeclaration` | `const string SchemaId = "yama.script-binding.v1"` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 21 |
| `ScriptBinding` | `ScriptBinding` | `ScriptBinding(string typeName, NodeRef node, NodeHandleTable handles, ScriptRegistry registry)` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 21 |
| `ScriptDescriptor` | `ScriptDescriptor` | `ScriptDescriptor(string typeName, Func<ScriptBinding, object> factory)` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 10 |
| `ScriptSerializeFieldAttribute` | `ScriptSerializeFieldAttribute` | `ScriptSerializeFieldAttribute(string? key = null)` | `YamaEngine/Scripting/Abi/ScriptSerializeFieldAttribute.cs` | 10 |
| `ScriptVariant` | `ScriptVariant` | `static readonly ScriptVariant Null = new ScriptVariant(ScriptVariantKind.Null, null)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 13 |
| `Set` | `PropertyBag` | `void Set(string key, ScriptVariant value)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 15 |
| `Signal` | `SignalSubscription` | `string Signal` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 10 |
| `SignalSubscription` | `SignalSubscription` | `SignalSubscription(ulong id, string signal)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 11 |
| `Signals` | `ScriptBinding` | `SignalBus Signals` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 18 |
| `Snapshot` | `PropertyBag` | `IDictionary<string, ScriptVariant> Snapshot()` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 44 |
| `Sources` | `YamaScriptHost` | `IReadOnlyList<string> Sources` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 59 |
| `SubscriberCount` | `SignalBus` | `int SubscriberCount(string signal)` | `YamaEngine/Scripting/Abi/SignalBus.cs` | 86 |
| `TargetObjectId` | `YamaScriptDeclaration` | `string TargetObjectId` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 48 |
| `TargetObjectName` | `YamaScriptDeclaration` | `string TargetObjectName` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 46 |
| `Tick` | `YamaScriptHost` | `void Tick(double deltaSeconds, bool paused = false)` | `YamaEngine/Scripting/Abi/YamaScriptHost.cs` | 101 |
| `ToString` | `NodeRef` | `override string ToString()` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 17 |
| `ToString` | `ScriptVariant` | `override string ToString()` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 90 |
| `TotalFixedTime` | `FixedStepClock` | `double TotalFixedTime` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 40 |
| `TotalSteps` | `FixedStepClock` | `long TotalSteps` | `YamaEngine/Scripting/Abi/FixedStepClock.cs` | 33 |
| `TryGet` | `PropertyBag` | `bool TryGet(string key, out ScriptVariant value)` | `YamaEngine/Scripting/Abi/PropertyBag.cs` | 27 |
| `TryParse` | `YamaScriptDeclaration` | `static bool TryParse(string json, out YamaScriptDeclaration? declaration,` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 53 |
| `TryRegisterLifecycle` | `YamaScriptDeclaration` | `bool TryRegisterLifecycle(LifecycleDispatcher dispatcher, object instance)` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 282 |
| `TryResolve` | `NodeHandleTable` | `bool TryResolve(NodeRef node, out object? target)` | `YamaEngine/Scripting/Abi/NodeRef.cs` | 35 |
| `TryResolveNode` | `ScriptBinding` | `bool TryResolveNode(out object? target)` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 32 |
| `TypeName` | `ScriptBinding` | `string TypeName` | `YamaEngine/Scripting/Abi/ScriptBinding.cs` | 15 |
| `TypeName` | `ScriptDescriptor` | `string TypeName` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 8 |
| `TypeName` | `YamaScriptDeclaration` | `string TypeName` | `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs` | 36 |
| `TypeNames` | `ScriptRegistry` | `IReadOnlyList<string> TypeNames` | `YamaEngine/Scripting/Abi/ScriptRegistry.cs` | 43 |
| `Unregister` | `LifecycleDispatcher` | `bool Unregister(IScriptLifecycle script)` | `YamaEngine/Scripting/Abi/LifecycleHooks.cs` | 28 |
| `Value` | `ScriptVariant` | `object? Value` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 16 |
| `value` | `ScriptVariant` | `bool TryGet<T>(out T value)` | `YamaEngine/Scripting/Abi/ScriptVariant.cs` | 57 |
